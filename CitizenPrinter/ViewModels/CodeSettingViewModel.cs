using CitizenPrinter.Models;
using CitizenPrinter.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

namespace CitizenPrinter.ViewModels
{
    public partial class CodeSettingViewModel : ObservableObject
    {
        [ObservableProperty]
        private SettingCodeAndLabelModel _settingCodeAndLabelModel = new SettingCodeAndLabelModel();

        private readonly ILoginDialogService _loginDialogService;

        public CodeSettingViewModel(ILoginDialogService loginDialogService)
        {
            _loginDialogService = loginDialogService;
        }

        [RelayCommand]
        private void Save()
        {

            if(_loginDialogService.ShowDialog())
            {
                //不需要持久化存储 只是给当前界面使用
                var start = SettingCodeAndLabelModel.XLH;
                var batch = SettingCodeAndLabelModel.PCH;

                WeakReferenceMessenger.Default.Send(new SettingCodeAndLabelModel { XLH = start, PCH = batch });
            }
        }
    }
}
