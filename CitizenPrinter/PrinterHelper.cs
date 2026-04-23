using CitizenPrinter.Models;
using com.citizen.sdk.LabelPrint;
using Common.Core;

namespace CitizenPrinter
{
    public class PrinterHelper
    {

        LabelPrinter? _printer;

        public PrinterHelper(string address)
        {
            _printer = new LabelPrinter();

            var connectRes = _printer.Connect(3, address);
            if (connectRes != LabelConst.CLS_SUCCESS)
            {
                LogHelper.Error($"连接打印机失败，错误码: {connectRes}");
                return;
            }

            var res = _printer.GetMediaHandling();

            if (res != LabelConst.CLS_MEDIAHANDLING_PEELOFF)
            {
                _printer.SetMediaHandling(LabelConst.CLS_MEDIAHANDLING_PEELOFF);
            }
            LogHelper.Info("当前剥离模式: " + res);
        }

        /// <summary>
        /// 获取所有可用的打印机地址 
        /// </summary>
        /// <returns></returns>
        public static List<string> SearchPrinter()
        {
            // Create an instance of the printer
            LabelPrinter printer = new LabelPrinter();

            //search for printers (optional, can be used to verify if the printer is available)
            var infos = printer.SearchCitizenPrinter(3, 10, out var searchRes);

            return infos.ToList().Select(x => x.deviceName).ToList();
        }

        /// <summary>
        /// 打印铭牌
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public ResInfo PrintLabel(string address,NameplateModel nameplateModel)
        {
            try
            {
                // 连接打印机
                var connectRes = _printer?.Connect(3, address);
                if (connectRes != LabelConst.CLS_SUCCESS)
                    return new ResInfo { Result = false, Error = $"连接失败：{connectRes}" };

                // 设计并打印
                LabelDesign labelDesign = new LabelDesign();
                DesignLabel(labelDesign, nameplateModel);
                var printRes = _printer?.Print(labelDesign, 1);

                if (printRes != LabelConst.CLS_SUCCESS)
                    return new ResInfo { Result = false, Error = $"打印失败：{printRes}" };

                return new ResInfo { Result = true };
            }
            finally
            {
                // 【修复】确保一定断开连接
                _printer?.Disconnect();
            }
        }

        /// <summary>
        /// 打印条码标签
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public ResInfo PrintCode(string address,CodeModel codeModel)
        {
            try
            {
                // 连接打印机
                var connectRes = _printer?.Connect(3, address);
                if (connectRes != LabelConst.CLS_SUCCESS)
                    return new ResInfo { Result = false, Error = $"连接失败：{connectRes}" };

                // 设计并打印
                LabelDesign labelDesign = new LabelDesign();
                DesignCode(labelDesign, codeModel);

                // Print the content
                var printRes = _printer?.Print(labelDesign, 1);
                if (printRes != LabelConst.CLS_SUCCESS)
                {
                    return new ResInfo { Result = false, Error = $"打印失败，错误码: {printRes}" };
                }
                return new ResInfo { Result = true };
            }
            finally
            {
                // Disconnect from the printer
                _printer?.Disconnect();
            }
        }

        /// <summary>
        /// 铭牌设计
        /// </summary>
        /// <param name="design"></param>
        private void DesignLabel(LabelDesign design, NameplateModel nameplateModel)
        {
            // 设计标签内容
            var gys = nameplateModel.GYS;
            var ljh = nameplateModel.LJH;
            var scpch = nameplateModel.SCPCH;

            design.DrawRect(10, 2, 200, 60, 1);
            design.DrawRect(10, 70, 200, 60, 1);
            design.DrawRect(10, 140, 200, 60, 1);
            design.DrawRect(10, 210, 200, 180, 1);
            design.DrawTextPCFont(scpch, "Tahoma", LabelConst.CLS_RT_NORMAL, 100, 100, 6, LabelConst.CLS_FNT_DEFAULT, 15, 25, LabelConst.CLS_PRT_RES_300);
            design.DrawTextPCFont(ljh, "Tahoma", LabelConst.CLS_RT_NORMAL, 100, 100, 6, LabelConst.CLS_FNT_DEFAULT, 15, 95, LabelConst.CLS_PRT_RES_300);
            design.DrawTextPCFont(gys, "Tahoma", LabelConst.CLS_RT_NORMAL, 100, 100, 6, LabelConst.CLS_FNT_DEFAULT, 15, 165, LabelConst.CLS_PRT_RES_300);
        }

        /// <summary>
        /// 条码设计
        /// </summary>
        /// <param name="design"></param>
        private void DesignCode(LabelDesign design, CodeModel codeModel)
        {
            //ALACN210902-09X
            string code128 = $"{codeModel.GYS}{codeModel.LJH}  {codeModel.SCXLH}";
            design.DrawBarCode(code128, LabelConst.CLS_BCS_CODE128, LabelConst.CLS_RT_NORMAL, 1, 2, 15, 8, 15, LabelConst.CLS_BCS_TEXT_HIDE);
            design.DrawTextPCFont(code128, "Tahoma", LabelConst.CLS_RT_NORMAL, 100, 100, 6, LabelConst.CLS_FNT_DEFAULT, 30, 3, LabelConst.CLS_PRT_RES_300);
        }

        /// <summary>
        /// 等待打印机进入剥离状态
        /// </summary>
        public async Task WaitForPeelingAsync(string address, CancellationToken cancellationToken = default)
        {
            try
            {
                var connectRes = _printer?.Connect(3, address);
                if (connectRes != LabelConst.CLS_SUCCESS)
                {
                    throw new InvalidOperationException($"连接打印机失败：{connectRes}");
                }

                _printer?.PrinterCheck();

                while (_printer?.GetWaitingForPeeling() != 1)
                {
                    LogHelper.Info("打印机等待剥离状态...");
                    await Task.Delay(1000, cancellationToken);
                    _printer?.PrinterCheck();
                }
            }
            finally
            {
                _printer?.Disconnect();
            }
        }
    }
}
