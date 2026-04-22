using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CitizenPrinter.ViewModels
{
    public partial class CodeNumSetViewModel:ObservableObject
    {
        public Action<bool>? CloseAction { get; set; }

        [ObservableProperty]
        private string? _sn;

        [ObservableProperty]
        private int _printNum = 1;

        [RelayCommand]
        private void Confirm()
        {
            if(CloseAction != null)
            {
                CloseAction.Invoke(true);
            }
        }
    }
}
