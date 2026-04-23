using CitizenPrinter.Models;
using CitizenPrinter.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace CitizenPrinter.ViewModels
{
    public partial class GysViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<string> _gysList = new ObservableCollection<string>();

        [ObservableProperty]
        private string _selectedGys = string.Empty;

        [ObservableProperty]
        private string _addOnes = string.Empty;

        private readonly ILoginDialogService _loginDialogService;

        [RelayCommand]
        private void AddGys()
        {
            if (!string.IsNullOrWhiteSpace(AddOnes))
            {
                GysList.Add(AddOnes);
                AddOnes = string.Empty; // 清空输入框
            }
        }

        [RelayCommand]
        private void RemoveGys()
        {
            if (GysList.Contains(SelectedGys))
            {
                GysList.Remove(SelectedGys);
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (_loginDialogService.ShowDialog())
            {
                var config = App.ServiceProvider?.GetService<GysConfig>();
                if (config != null)
                {
                    config.GysList = GysList.ToList();
                    config.SelectedGys = SelectedGys;
                    config.SaveConfig();
                    StringValueWithTokenModel model = new StringValueWithTokenModel(SelectedGys)
                    {
                        Token = "GYS"
                    };
                    WeakReferenceMessenger.Default.Send(model, model.Token); // 发送配置保存成功的消息
                }
            }
        }

        public GysViewModel(ILoginDialogService loginDialogService)
        {
            _loginDialogService = loginDialogService;
            var config = App.ServiceProvider?.GetService<GysConfig>()?.LoadConfig();
            GysList = new ObservableCollection<string>(config!.GysList ?? new List<string>());
            SelectedGys = config.SelectedGys;
        }
    }
}
