using CitizenPrinter.ViewModels;
using CitizenPrinter.Views;
using CitizenPrinter.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace CitizenPrinter
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider? ServiceProvider;

        public App()
        {

            var services = new ServiceCollection();
            services.AddScoped<MainViewModel>();
            services.AddScoped<HomeViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<CodeNumSetViewModel>();
            services.AddScoped<CodeSettingViewModel>();
            services.AddScoped<SettingViewModel>();
            services.AddScoped<GysViewModel>();
            services.AddScoped<RepaintViewModel>();
            services.AddTransient<ILoginDialogService, LoginDialogService>();
            services.AddTransient<INumDialogService, CodeNumSetDialogService>();
            services.AddScoped<SqlServer>();
            services.AddSingleton<GysConfig>();
            services.AddSingleton<SysConfig>();
            services.AddSingleton<PrinterHelper>();

            ServiceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = new MainView();
            mainWindow.DataContext = ServiceProvider?.GetRequiredService<MainViewModel>();
            mainWindow.Show();
        }
    }

}
