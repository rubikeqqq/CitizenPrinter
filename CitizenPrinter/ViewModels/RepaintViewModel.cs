using CitizenPrinter.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;

namespace CitizenPrinter.ViewModels
{
    public partial class RepaintViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<SqlCodeModel>? _historyRes = new ObservableCollection<SqlCodeModel>();

        [ObservableProperty]
        private SqlCodeModel? _selectedHistoryRes;

        [ObservableProperty]
        private DateTime? _startTime = DateTime.Now;

        [ObservableProperty]
        private DateTime? _endTime = DateTime.Now;

        /// <summary>
        /// 查询
        /// </summary>
        [RelayCommand]
        private void Query()
        {
            QueryHistoryRes(StartTime!.Value, EndTime!.Value);
        }

        /// <summary>
        /// 只补打条码
        /// </summary>
        [RelayCommand]
        private void CodePrint()
        {
            if (SelectedHistoryRes == null)
            {
                MessageBox.Show("请先选择要补打的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var time = SelectedHistoryRes!.Time;
            var sn = SelectedHistoryRes!.SN;
            var gys = SelectedHistoryRes!.GYS;
            var ljh = SelectedHistoryRes!.LJH;
            var scpch = SelectedHistoryRes!.SCPCH;
            var scxlh = SelectedHistoryRes!.SCXLH;

            var printer = App.ServiceProvider?.GetRequiredService<PrinterHelper>();
            var sysconfig = App.ServiceProvider?.GetRequiredService<SysConfig>();

            printer?.PrintCode(sysconfig?.CodePrinterUsb ?? "USB001", new CodeModel()
            {
                GYS = gys,
                LJH = ljh,
                SCXLH = scxlh
            });
        }

        /// <summary>
        /// 条码/铭牌都打
        /// </summary>
        [RelayCommand]
        private void AllPrint()
        {
            if (SelectedHistoryRes == null)
            {
                MessageBox.Show("请先选择要补打的记录", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var time = SelectedHistoryRes!.Time;
            var sn = SelectedHistoryRes!.SN;
            var gys = SelectedHistoryRes!.GYS;
            var ljh = SelectedHistoryRes!.LJH;
            var scpch = SelectedHistoryRes!.SCPCH;
            var scxlh = SelectedHistoryRes!.SCXLH;

            var printer = App.ServiceProvider?.GetRequiredService<PrinterHelper>();
            var sysconfig = App.ServiceProvider?.GetRequiredService<SysConfig>();

            printer?.PrintCode(sysconfig?.CodePrinterUsb ?? "USB001", new CodeModel()
            {
                GYS = gys,
                LJH = ljh,
                SCXLH = scxlh
            });

            printer?.PrintLabel(sysconfig?.CodePrinterUsb ?? "USB002", new NameplateModel()
            {
                GYS = gys,
                LJH = ljh,
                SCPCH = scpch
            });
        }

        private void QueryHistoryRes(DateTime time1, DateTime time2)
        {
            var sql = App.ServiceProvider?.GetRequiredService<SqlServer>();
            string SqlQueryDmm = $"SELECT * FROM [Printer].[dbo].[Printer_Data] WHERE  [Time] Between'{time1}' and '{time2}'";
            DataTable data = sql!.ExecuteQuery(SqlQueryDmm);
            HistoryRes!.Clear(); // 清除旧数据

            foreach (DataRow row in data.Rows)
            {
                string sn = row["SN"].ToString() ?? string.Empty;
                DateTime time = (DateTime)row["Time"];
                var gys = row["GYS"].ToString() ?? string.Empty;
                var ljh = row["LJH"].ToString() ?? string.Empty;
                var scpch = row["SCPCH"].ToString() ?? string.Empty;
                var scxlh = row["SCXLH"].ToString() ?? string.Empty;
                // Add to ListView or other UI elements
                HistoryRes.Add(new SqlCodeModel { SN = sn, Time = time, GYS = gys, LJH = ljh, SCPCH = scpch, SCXLH = scxlh });
            }
        }

    }
}
