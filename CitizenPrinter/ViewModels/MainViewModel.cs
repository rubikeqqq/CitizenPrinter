using CitizenPrinter.Models;
using CitizenPrinter.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace CitizenPrinter.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ILoginDialogService _loginDialogService;

        public ObservableCollection<MenuItemModel> MenuItems { get; set; }

        private MenuItemModel? _selectedMenuItem;

        public MenuItemModel? SelectedMenuItem
        {
            get => _selectedMenuItem;
            set
            {
                //如果选择的还是首页 则退出
                if (ReferenceEquals(_selectedMenuItem, value))
                {
                    return;
                }

                if (value is null)
                {
                    SetProperty(ref _selectedMenuItem, null);
                    return;
                }

                if (!IsHomeMenuItem(value) && !_loginDialogService.ShowDialog())
                {
                    OnPropertyChanged(nameof(SelectedMenuItem));
                    return;
                }
                SetProperty(ref _selectedMenuItem, value);
            }
        }

        public MainViewModel(ILoginDialogService loginDialogService)
        {
            _loginDialogService = loginDialogService;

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

        private bool IsHomeMenuItem(MenuItemModel menuItem)
        {
            return ReferenceEquals(menuItem, GetHomeMenuItem());
        }

        private MenuItemModel? GetHomeMenuItem()
        {
            return MenuItems.Count > 0 ? MenuItems[0] : null;
        }
    }
}
