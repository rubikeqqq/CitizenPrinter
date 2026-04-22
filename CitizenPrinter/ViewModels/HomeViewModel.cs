using CitizenPrinter.Models;
using CitizenPrinter.Services;
using CitizenPrinter.Views;
using Common.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Windows;
using System.Windows.Media;

namespace CitizenPrinter.ViewModels
{
    public partial class HomeViewModel : ObservableRecipient,
        IRecipient<SettingCodeAndLabelModel>, IRecipient<StringValueWithTokenModel>
    {
        private readonly ICodeNumSetDialogService _codeNumSetDialogService;

        [ObservableProperty]
        private CodeModel? _codeModel;

        [ObservableProperty]
        private NameplateModel? _nameplateModel;

        private Scan? _scan;

        readonly string GuoBiaoCode = "2109020-09X";//国标
        readonly string MeiBiaoCode = "2109020-09M";//美标

        bool isPrinting = false; // 是否正在打印的标志

        SettingCodeAndLabelModel _settingCodeAndLabelModel = new SettingCodeAndLabelModel();

        GysConfig? _gysConfig;

        SysConfig? _sysConfig;

        /// <summary>
        /// 设置的打印数量
        /// </summary>
        [ObservableProperty]
        private int _printSetNum;

        /// <summary>
        /// 当前打印
        /// </summary>
        [ObservableProperty]
        private PrintStatu? _printStatu;

        /// <summary>
        /// 当前序列号
        /// </summary>
        int _currentXLH = 1;

        /// <summary>
        /// 当前批次号
        /// </summary>
        int _currentPCH = 1;

        /// <summary>
        /// 供应商代码
        /// </summary>
        string? _gys;

        DateTime? _lastDay = DateTime.Today;  //上次检查的日期

        public HomeViewModel(ICodeNumSetDialogService codeNumSetDialogService)
        {
            IsActive = true;

            WeakReferenceMessenger.Default.Register<StringValueWithTokenModel, string>(this, "GYS");

            _codeNumSetDialogService = codeNumSetDialogService;
            LoadData();
            _scan = new Scan(_sysConfig?.ScanIp ?? "192.168.0.164", int.Parse(_sysConfig?.ScanPort ?? "2000"));
            _scan.SendCodeEvent += _scan_SendCodeEvent;
            _scan.Open();

            PrintStatu = new PrintStatu { Statu = "等待扫码 ...", BackColor = Brushes.Yellow };
        }

        /// <summary>
        /// 隔天检查，如果是新的一天则重置序列号和批次号
        /// </summary>
        /// <returns></returns>
        bool CheckIsNextDay()
        {
            var today = DateTime.Today;

            if (_lastDay.HasValue && _lastDay.Value.Date == today)
            {
                return false;
            }

            _lastDay = today;
            return true;
        }

        /// <summary>
        /// 加载配置数据
        /// </summary>
        void LoadData()
        {
            _sysConfig = App.ServiceProvider?.GetService<SysConfig>()?.LoadConfig();
            _gysConfig = App.ServiceProvider?.GetService<GysConfig>()?.LoadConfig();

            _gys = _gysConfig?.SelectedGys;
        }

        private void _scan_SendCodeEvent(object? sender, string e)
        {
            try
            {
                //先判断是否在打印中
                if (isPrinting)
                {
                    return;
                }

                isPrinting = true;

                if (CheckIsNextDay())
                {
                    _currentXLH = 1;
                    _currentPCH = 1;
                    _settingCodeAndLabelModel.XLH = 1;
                    _settingCodeAndLabelModel.PCH = 1;
                }

                //扫描的零件号
                var ljh = GetHJCode(e);

                if (ljh != MeiBiaoCode && ljh != GuoBiaoCode)
                {
                    MessageBox.Show(ljh);
                    return;
                }
                string s = string.Empty;
                if (e.Contains("M2AA0002"))
                {
                    s = "M2AA0002";
                }
                else
                {
                    s = "M2AA0001";
                }

                // 2. 弹窗输入打印数量
                var printNum = _codeNumSetDialogService.ShowDialog(s);

                if (!printNum.HasValue)
                {
                    // 用户取消输入，重置打印状态并退出
                    isPrinting = false;
                    return;
                }

                // 记录打印数量，用于最终提示
                int totalPrint = printNum.Value;
                PrintSetNum = totalPrint;
                PrintStatu = new PrintStatu { Statu = "正在打印 ...", BackColor = Brushes.GreenYellow };

                for (int i = 0; i < totalPrint; i++)
                {
                    //供应商
                    var gys = _gys;

                    //序列号
                    var xlh = _currentXLH.ToString().PadLeft(4, '0');

                    //生产序列号
                    var scxlh = GenSCXLH(xlh);

                    //批次号
                    var pch = _currentPCH.ToString().PadLeft(2, '0');

                    //生产批次号
                    var scpch = GenSCPCH(pch);


                    CodeModel = new CodeModel()
                    {
                        GYS = gys,
                        LJH = ljh,
                        XLH = xlh,
                        SCXLH = scxlh
                    };

                    NameplateModel = new NameplateModel()
                    {
                        GYS = gys,
                        LJH = ljh,
                        PCH = pch,
                        SCPCH = scpch
                    };

                    // 单张打印并等待完成
                    //bool ok = await PrinterWithPeelMonitorAsync();
                    string sn = $"{gys}{ljh}  {scxlh}";
                    //写入数据库
                    AddData(sn, gys!, ljh, scpch, scxlh);


                    // 打印成功，计数+1，序列号自增
                    _currentXLH++;

                    Thread.Sleep(5000);
                }
                // 5. 全部完成提示
                PrintStatu = new PrintStatu { Statu = "当前品番打印完成", BackColor = Brushes.Green };


                //isPrinting = false;
            }
            catch
            {
                PrintStatu = new PrintStatu { Statu = "打印过程中出现错误", BackColor = Brushes.Red };
            }
            finally
            {
                isPrinting = false;
            }
        }

        void Printer(string sn)
        {
            var printer = App.ServiceProvider?.GetService<PrinterHelper>();
            printer?.PrintCode(_sysConfig?.CodePrinterUsb ?? "USB001", CodeModel!);

            printer?.PrintLabel(_sysConfig?.NameplatePrinterUsb ?? "USB002", NameplateModel!);
        }

        /// <summary>
        /// 生成生产序列号
        /// </summary>
        /// <param name="xlh"></param>
        string GenSCXLH(string xlh)
        {
            var year = GetYear(int.Parse(DateTime.Now.ToString("yyyy")));
            var month = GetMonth(int.Parse(DateTime.Now.ToString("MM")));
            var day = GetDay(int.Parse(DateTime.Now.ToString("dd")));
            return $"{year}{month}{day}{xlh}";
        }

        /// <summary>
        /// 生成生产批次号
        /// </summary>
        /// <param name="index"></param>
        string GenSCPCH(string pici)
        {
            var day = DateTime.Now.ToString("yyMM");
            return $"{day}{pici}";
        }

        /// <summary>
        /// 返回国标美标
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        string GetHJCode(string code)
        {
            //国标
            if (code.Contains("M2AA0001"))
            {
                return GuoBiaoCode;
            }
            else if (code.Contains("M2AA0002"))  //美标
            {
                return MeiBiaoCode;
            }
            return "当前码不对，请重新扫码";
        }

        /// <summary>
        /// 获取年份
        /// </summary>
        /// <param name="Year"></param>
        /// <returns></returns>
        string GetYear(int Year)
        {
            string year = string.Empty;
            switch (Year)
            {
                case 2024:
                    year = "R";
                    break;
                case 2025:
                    year = "S";
                    break;
                case 2026:
                    year = "T";
                    break;
                case 2027:
                    year = "V";
                    break;
                case 2028:
                    year = "W";
                    break;
                case 2029:
                    year = "X";
                    break;
                case 2030:
                    year = "Y";
                    break;
                case 2031:
                    year = "1";
                    break;
                case 2032:
                    year = "2";
                    break;
                case 2033:
                    year = "3";
                    break;
                case 2034:
                    year = "4";
                    break;
                case 2035:
                    year = "5";
                    break;
                case 2036:
                    year = "6";
                    break;
                case 2037:
                    year = "7";
                    break;
                case 2038:
                    year = "8";
                    break;
                case 2039:
                    year = "9";
                    break;
                case 2040:
                    year = "A";
                    break;
                case 2041:
                    year = "B";
                    break;
                case 2042:
                    year = "C";
                    break;
                case 2043:
                    year = "D";
                    break;
                case 2044:
                    year = "E";
                    break;
                case 2045:
                    year = "F";
                    break;
                case 2046:
                    year = "G";
                    break;
                case 2047:
                    year = "H";
                    break;
                case 2048:
                    year = "J";
                    break;
                case 2049:
                    year = "K";
                    break;
                default:
                    break;
            }
            return year;
        }

        /// <summary>
        /// 获取月份
        /// </summary>
        /// <param name="month"></param>
        /// <returns></returns>
        string GetMonth(int month)
        {
            string mm = string.Empty;
            switch (month)
            {
                case 1:
                    mm = "1";
                    break;
                case 2:
                    mm = "2";
                    break;
                case 3:
                    mm = "3";
                    break;
                case 4:
                    mm = "4";
                    break;
                case 5:
                    mm = "5";
                    break;
                case 6:
                    mm = "6";
                    break;
                case 7:
                    mm = "7";
                    break;
                case 8:
                    mm = "8";
                    break;
                case 9:
                    mm = "9";
                    break;
                case 10:
                    mm = "A";
                    break;
                case 11:
                    mm = "B";
                    break;
                case 12:
                    mm = "C";
                    break;
                default:
                    break;
            }
            return mm;

        }

        /// <summary>
        /// 获取天
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        string GetDay(int value)
        {
            string day = string.Empty;
            if (value < 10)
            {
                day = "0" + value.ToString();
            }
            else
            {
                day = value.ToString();
            }
            return day;
        }

        public void Receive(SettingCodeAndLabelModel message)
        {
            _settingCodeAndLabelModel = message;
            _currentXLH = _settingCodeAndLabelModel.XLH;
            _currentPCH = _settingCodeAndLabelModel.PCH;
        }

        public void Receive(StringValueWithTokenModel message)
        {
            _gys = message.Value;
        }

        void AddData(string sn, string gys, string ljh, string scpch, string scxlh)
        {
            var sqlserver = App.ServiceProvider?.GetService<SqlServer>();
            if (sqlserver != null)
            {
                if (sn == null)
                {
                    LogHelper.Info("sn为空，不保存数据");
                    return;
                }

                //先查询有没有
                string SqlQuery = $"SELECT [SN] FROM [dbo].[Printer_Data] Where SN='{sn}'";
                DataTable data = sqlserver.ExecuteQuery(SqlQuery);
                string updateSql = string.Empty;
                if (data != null && data.Rows.Count > 0)
                {
                    LogHelper.Info("SN已存在，不保存数据");
                }
                else
                {
                    updateSql = $"INSERT INTO [dbo].[Printer_Data] ([Time],[SN],[GYS],[LJH],[SCPCH],[SCXLH] ) VALUES ('{DateTime.Now.ToString()}' ,'{sn}','{gys}','{ljh}','{scpch}','{scxlh}')";
                    LogHelper.Info("添加SN数据:" + updateSql);
                    var line = sqlserver.ExecuteUpdate(updateSql);
                }
            }

        }
    }
}

