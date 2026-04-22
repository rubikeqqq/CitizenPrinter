using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CitizenPrinter.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        public Action<bool>? CloseAction { get; set; }

        public ICommand SubmitLoginCommand { get; }

        public LoginViewModel()
        {
            SubmitLoginCommand = new RelayCommand<PasswordBox?>(SubmitLogin);
        }

        private void SubmitLogin(PasswordBox? passwordBox)
        {
            var password = passwordBox?.Password;

            if (string.Equals(password, "YAZAKI", StringComparison.Ordinal))
            {
                CloseAction?.Invoke(true);
                return;
            }

            MessageBox.Show("密码验证失败", "登录验证", MessageBoxButton.OK, MessageBoxImage.Warning);
            passwordBox?.Clear();
            passwordBox?.Focus();
        }
    }
}
