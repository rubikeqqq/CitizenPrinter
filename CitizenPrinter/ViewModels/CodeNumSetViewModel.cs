using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace CitizenPrinter.ViewModels
{
    public partial class CodeNumSetViewModel : ObservableObject
    {
        public Action<bool>? CloseAction { get; set; }

        [ObservableProperty]
        private string? _serialNumber;

        [ObservableProperty]
        private string _inputPrintNumText = "1";

        public int ConfirmedPrintNum { get; private set; } = 1;

        [RelayCommand]
        private void Confirm()
        {
            if (!int.TryParse(InputPrintNumText, out var printNum))
            {
                MessageBox.Show("请输入有效的数字", "输入错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (printNum <= 0)
            {
                MessageBox.Show("打印数量必须大于0", "输入错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ConfirmedPrintNum = printNum;

            if(CloseAction != null)
            {
                CloseAction.Invoke(true);
            }
        }
    }
}
