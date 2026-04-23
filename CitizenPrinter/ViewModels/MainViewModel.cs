using CitizenPrinter.Models;
using CitizenPrinter.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows.Media;

namespace CitizenPrinter.ViewModels
{
    public partial class MainViewModel : ObservableRecipient, IRecipient<BoolValueWithTokenModel>
    {
        private readonly ILoginDialogService _loginDialogService;

        public ObservableCollection<MenuItemModel> MenuItems { get; set; }

        public ObservableCollection<StatuViewModel> StatuItems { get; set; }

        [ObservableProperty]
        private MenuItemModel? _selectedMenuItem;

        public MainViewModel(ILoginDialogService loginDialogService)
        {
            _loginDialogService = loginDialogService;

            WeakReferenceMessenger.Default.Register<BoolValueWithTokenModel, string>(this, "ScanStatu");
            IsActive = true;

            // 初始化扫码枪状态
            StatuItems = new ObservableCollection<StatuViewModel>
            {
                new StatuViewModel
                {
                    StatuName = "扫码枪",
                    BackColor = Brushes.Gray
                },
                new StatuViewModel
                {
                    StatuName = "打印机1",
                    BackColor = Brushes.Gray
                },
                new StatuViewModel
                {
                    StatuName = "打印机2",
                    BackColor = Brushes.Gray
                }
            };

            MenuItems = new ObservableCollection<MenuItemModel>
            {
                new MenuItemModel
                {
                    Name = "首页",
                    ViewModel = App.ServiceProvider!.GetRequiredService<HomeViewModel>()
                },
                new MenuItemModel
                {
                    Name = "批次号",
                    ViewModel = App.ServiceProvider!.GetRequiredService<CodeSettingViewModel>()
                },
                new MenuItemModel
                {
                    Name = "供应商代码",
                    ViewModel = App.ServiceProvider!.GetRequiredService<GysViewModel>()
                },
                new MenuItemModel
                {
                    Name = "参数设置",
                    ViewModel = App.ServiceProvider?.GetRequiredService<SettingViewModel>()
                },
                new MenuItemModel
                {
                    Name = "条码补打",
                    ViewModel = App.ServiceProvider?.GetRequiredService<RepaintViewModel>()
                }
            };

            _selectedMenuItem = MenuItems[0];
        }


        public void Receive(BoolValueWithTokenModel message)
        {
            StatuItems[0].BackColor = message.Value ? Brushes.Green : Brushes.Gray;
        }
    }
}
