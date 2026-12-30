#if CRYSTAL_GOLDENS
using System;
using System.Windows;
using Crystal.UI.Demo;
using Crystal.UI.Demo.ViewModels;
using Crystal.UI.Demo.Views;
using Crystal.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using ShowMeTheXAML;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>Round-22 F22-QA-07: the demo shell itself (MainWindow chrome, navigation
/// drawer and content host) rendered in Light and Dark at 1160 px - the first screen
/// every evaluator sees, previously reachable only indirectly through hosted pages.
/// The window is created the way App.OnStartup creates it (view model assigned,
/// ShowMeTheXAML initialized for the demo assembly) and shown offscreen.</summary>
public class DemoShellGoldenTests
{
    /// <summary>The baseline file names of the shell goldens, without the extension.</summary>
    public static readonly string[] Baselines = ["mainwindow-dark", "mainwindow-light"];

    [Fact]
    public void MainWindow_light_matches_baseline() => AssertShellMatches(CrystalThemeVariant.Light, "mainwindow-light");

    [Fact]
    public void MainWindow_dark_matches_baseline() => AssertShellMatches(CrystalThemeVariant.Dark, "mainwindow-dark");

    private static void AssertShellMatches(CrystalThemeVariant variant, string baseline)
    {
        byte[]? png = null;

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                XamlDisplay.Init(typeof(HomeView).Assembly);
                VisualTestHost.UseTheme(new CrystalTheme(variant, includeControls: true));
                Application.Current!.Resources.MergedDictionaries.Add(new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Crystal.UI.Demo;component/Themes/Generic.xaml", UriKind.Absolute),
                });

                // The App registers MainWindow + MainWindowViewModel in DI; the view model
                // only uses the provider lazily (ActivatorUtilities creates the pages), so
                // an empty provider constructs the same shell.
                using var services = new ServiceCollection().BuildServiceProvider();
                var window = new MainWindow
                {
                    DataContext = new MainWindowViewModel(services),
                    Width = 1160,
                    Height = 900,
                };
                window.Show();
                window.Activate();
                try
                {
                    StaRunner.PumpUntil(() => window.IsLoaded, "the demo shell is loaded");
                    StaRunner.PumpBackgroundPasses(2);
                    var bitmap = VisualTestHost.Render(window, 96);
                    png = VisualTestHost.EncodePng(bitmap);
                }
                finally
                {
                    window.Close();
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(VisualBaseline.FolderDir("shell"), baseline, png!);
    }
}
#endif
