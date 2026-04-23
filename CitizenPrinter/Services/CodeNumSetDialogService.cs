using CitizenPrinter.ViewModels;
using CitizenPrinter.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace CitizenPrinter.Services
{
    public class CodeNumSetDialogService : INumDialogService
    {
        private readonly IServiceProvider _serviceProvider;

        public CodeNumSetDialogService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public int? ShowDialog(string sn)
        {
            if (Application.Current?.Dispatcher is null)
            {
                return null;
            }

            return Application.Current.Dispatcher.Invoke<int?>(() =>
            {
                var viewModel = _serviceProvider.GetRequiredService<CodeNumSetViewModel>();
                viewModel.SerialNumber = sn;
                viewModel.InputPrintNumText = "1";

                var view = new CodeNumSetView
                {
                    Owner = Application.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    DataContext = viewModel
                };

                viewModel.CloseAction = success => view.DialogResult = success;

                return view.ShowDialog() == true ? viewModel.ConfirmedPrintNum : null;
            });
        }
    }
}
