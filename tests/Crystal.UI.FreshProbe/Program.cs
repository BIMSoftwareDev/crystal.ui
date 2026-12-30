using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;

// Round-23 F23-PERF-02: cold first-window probe for the Revit add-in scenario the
// warm-process budgets cannot see. Times first icons + first theme + first show in
// this fresh process (cold JIT, embedded resources, first XAML parse) and prints one
// parseable line. Report-only: the spawning fact asserts only that the probe ran and
// produced finite segments; calibration budgets land once a distribution is recorded
// in docs/PERF.md.
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var total = Stopwatch.StartNew();
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };

        var iconsWatch = Stopwatch.StartNew();
        var icons = PackIconDataFactory.CreateIcons();
        iconsWatch.Stop();

        var themeWatch = Stopwatch.StartNew();
        ThemeManager.SetTheme(CrystalThemeVariant.Light);
        themeWatch.Stop();

        var showWatch = Stopwatch.StartNew();
        var window = new CrystalWindow
        {
            Width = 480,
            Height = 320,
            Content = new StackPanel
            {
                Children =
                {
                    new TextBlock { Text = "probe" },
                    new Button { Content = "Probe" },
                },
            },
        };
        window.Show();
        window.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
        window.UpdateLayout();
        var renderTarget = new RenderTargetBitmap((int)window.Width, (int)window.Height, 96, 96, PixelFormats.Pbgra32);
        renderTarget.Render(window.Content as Visual);
        showWatch.Stop();
        window.Close();
        total.Stop();
        app.Shutdown();

        Console.WriteLine(
            $"FRESH-PROCESS icons {iconsWatch.Elapsed.TotalMilliseconds:F1} ms, theme {themeWatch.Elapsed.TotalMilliseconds:F1} ms, show {showWatch.Elapsed.TotalMilliseconds:F1} ms, total {total.Elapsed.TotalMilliseconds:F1} ms (icons={icons.Count})");
    }
}
