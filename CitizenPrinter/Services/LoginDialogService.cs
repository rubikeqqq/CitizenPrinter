using CitizenPrinter.ViewModels;
using CitizenPrinter.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace CitizenPrinter.Services
{
    public class LoginDialogService : ILoginDialogService
    {
        private readonly IServiceProvider _serviceProvider;

        public LoginDialogService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public bool ShowDialog()
        {
            if (Application.Current?.Dispatcher is null)
            {
                return false;
            }

            return Application.Current.Dispatcher.Invoke(() =>
            {
                var viewModel = _serviceProvider.GetRequiredService<LoginViewModel>();

                var view = new LoginView
                {
                    Owner = Application.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    DataContext = viewModel
                };

                viewModel.CloseAction = success => view.DialogResult = success;

                return view.ShowDialog() == true;
            });
        }
    }
}
