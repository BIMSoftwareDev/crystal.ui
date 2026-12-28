using Crystal.UI.Controls;
using Crystal.UI.Demo.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using ShowMeTheXAML;
using System.Windows;

namespace Crystal.UI.Demo
{
    public partial class App
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            // Round-20 F20-I18N-02: the demo is English-only by recorded decision, so
            // pin the culture before any window or control is created (the same recipe
            // docs/LOCALIZATION.md gives consumers); library chrome then matches the
            // authored English text instead of the OS culture.
            var enUs = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = enUs;
            System.Globalization.CultureInfo.CurrentCulture = enUs;
            System.Globalization.CultureInfo.CurrentUICulture = enUs;

            XamlDisplay.Init();
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);

            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.DataContext = _serviceProvider.GetRequiredService<MainWindowViewModel>();

            MainWindow = mainWindow;
            mainWindow.Show();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<MainWindow>();
            services.AddSingleton<CrystalWindow>(sp => sp.GetRequiredService<MainWindow>());

            services.AddSingleton<MainWindowViewModel>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}