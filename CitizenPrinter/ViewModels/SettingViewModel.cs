using CitizenPrinter.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace CitizenPrinter.ViewModels
{
    public partial class SettingViewModel : ObservableObject
    {

        [ObservableProperty]
        private ObservableCollection<string> _codePrinterUsbList = new ObservableCollection<string>();

        [ObservableProperty]
        private ObservableCollection<string> _nameplatePrinterUsbList = new ObservableCollection<string>();

        [ObservableProperty]
        private string? _codePrinterUsb;

        [ObservableProperty]
        private string? _nameplatePrinterUsb;

        [ObservableProperty]
        private string? _scanIp;

        [ObservableProperty]
        private string? _scanPort;

        private readonly ILoginDialogService _loginDialogService;

        [RelayCommand]
        private void Save()
        {
            if (_loginDialogService?.ShowDialog() == true)
            {
                var config = App.ServiceProvider?.GetService<SysConfig>();
                if (config != null)
                {
                    config.CodePrinterUsb = CodePrinterUsb;
                    config.NameplatePrinterUsb = NameplatePrinterUsb;
                    config.ScanIp = ScanIp;
                    config.ScanPort = ScanPort;
                    config.SaveConfig();
                }
            }
        }

        public SettingViewModel(ILoginDialogService loginDialogService)
        {
            _loginDialogService = loginDialogService;
            var config = App.ServiceProvider?.GetService<SysConfig>()?.LoadConfig();
            if (config != null)
            {
                CodePrinterUsb = config.CodePrinterUsb;
                NameplatePrinterUsb = config.NameplatePrinterUsb;
                ScanIp = config.ScanIp;
                ScanPort = config.ScanPort;
            }

            CodePrinterUsbList = new ObservableCollection<string>(PrinterHelper.SearchPrinter());
            NameplatePrinterUsbList = new ObservableCollection<string>(PrinterHelper.SearchPrinter());
        }
    }
}
