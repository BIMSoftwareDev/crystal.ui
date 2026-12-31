#if CRYSTAL_GOLDENS
using System;
using System.IO;
using System.Linq;
using System.Windows;
using Crystal.UI.Demo;
using Crystal.UI.Demo.Models;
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

    // Round-23 F23-UXW-02: the drawer filter matches on the DemoItem title
    // (Home falls back to its name), the selection stays on the underlying item
    // with no SelectedIndex binding left to drift, and an empty filter result
    // surfaces through HasNoMatches. View-model level: the view binding is a
    // plain SelectedItem passthrough.
    [Fact]
    public void Drawer_filter_keeps_selection_on_the_underlying_item()
    {
        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            var settingsDir = Path.Combine(Path.GetTempPath(), "Crystal.UI.Demo.ShellTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(settingsDir);
            MainWindowViewModel.SettingsFilePathOverride = Path.Combine(settingsDir, "settings.json");
            MainWindowViewModel? viewModel = null;
            try
            {
                using var services = new ServiceCollection().BuildServiceProvider();
                viewModel = new MainWindowViewModel(services);
                var home = viewModel.DemoItems[0];
                Assert.Equal("Home", home.Title);
                // Round-24 F24-UXW-01: the production construction path itself selects
                // Home on a fresh start (temp settings -> restored index 0), no forcing.
                Assert.Same(home, viewModel.SelectedItem);
                Assert.Equal(0, viewModel.SelectedIndex);

                viewModel.FilterText = "Home";
                Assert.Contains(home, viewModel.FilteredDemoItems.Cast<DemoItem>());

                viewModel.FilterText = "Card";
                var elementCard = viewModel.DemoItems.First(item => item.Title == "ElementCard");
                Assert.Contains(elementCard, viewModel.FilteredDemoItems.Cast<DemoItem>());
                Assert.DoesNotContain(home, viewModel.FilteredDemoItems.Cast<DemoItem>());

                viewModel.SelectedItem = elementCard;
                Assert.Equal(elementCard, viewModel.SelectedItem);
                Assert.Equal(viewModel.DemoItems.IndexOf(elementCard), viewModel.SelectedIndex);

                viewModel.FilterText = "zzz-no-match";
                Assert.True(viewModel.HasNoMatches);

                // Round-24 F24-UXW-03: pin the drawer ListView wiring at the source so a
                // SelectedIndex binding cannot creep back onto the filtered view.
                var mainWindowXaml = File.ReadAllText(Path.Combine(RepoPaths.Root, "src", "Crystal.UI.Demo", "MainWindow.xaml"));
                var listViewTag = mainWindowXaml.Split("<ListView").FirstOrDefault(segment => segment.Contains("FilteredDemoItems"))?.Split('>')[0] ?? "";
                Assert.Contains("ItemsSource=\"{Binding FilteredDemoItems}\"", listViewTag);
                Assert.Contains("SelectedItem=", listViewTag);
                Assert.DoesNotContain("SelectedIndex=", listViewTag);
            }
            finally
            {
                viewModel?.DetachThemeChanged();
                ThemeManager.SetTheme(initial);
                MainWindowViewModel.SettingsFilePathOverride = null;
                try { Directory.Delete(settingsDir, recursive: true); } catch { }
            }
        });
    }

    private static void AssertShellMatches(CrystalThemeVariant variant, string baseline)
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            ResourceDictionary? genericDictionary = null;
            // Round-23 F23-QA-02: isolate the demo settings file per fact (temp path) so a
            // saved theme/page from a real demo run can never override this golden.
            var settingsDir = Path.Combine(Path.GetTempPath(), "Crystal.UI.Demo.ShellTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(settingsDir);
            MainWindowViewModel.SettingsFilePathOverride = Path.Combine(settingsDir, "settings.json");
            try
            {
                XamlDisplay.Init(typeof(HomeView).Assembly);
                VisualTestHost.UseTheme(new CrystalTheme(variant, includeControls: true));
                // The demo Generic.xaml merge happens after the post-construction re-apply
                // below: UseTheme clears every merged dictionary, and HomeView needs
                // XamlDisplay.Font.Mono from Generic.xaml (round-23 F23-QA-02 fix).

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
                // Round-23 F23-QA-02: construction may have applied a saved theme (the temp
                // seam above makes that impossible today; kept as belt-and-braces) and the
                // selection is forced to Home deterministically, then asserted below.
                VisualTestHost.UseTheme(new CrystalTheme(variant, includeControls: true));
                genericDictionary = new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/Crystal.UI.Demo;component/Themes/Generic.xaml", UriKind.Absolute),
                };
                Application.Current!.Resources.MergedDictionaries.Add(genericDictionary);
                // Round-25 F25-UXW-04: forcing below is for drawer-animation determinism
                // only; the production construction path selecting Home itself is pinned
                // by the drawer fact above (Assert.Same on SelectedItem).
                if (window.DataContext is MainWindowViewModel constructedViewModel && constructedViewModel.DemoItems.Count > 0)
                    constructedViewModel.SelectedItem = constructedViewModel.DemoItems[0];
                // Close the drawer before the first render (round-22 F22-UXW-04
                // first-run-open, then F22-UXW-04 harvest determinism): forcing the
                // toggle after Show() caught the 250 ms close animation mid-flight
                // (a drawer sliver at the left edge, CI run 52722053580).
                if (window.DataContext is MainWindowViewModel preShowViewModel)
                    preShowViewModel.IsDrawerOpen = false;
                window.Show();
                window.Activate();
                try
                {
                    StaRunner.PumpUntil(() => window.IsLoaded, "the demo shell is loaded");
                    // Wait until the selected page (Home) is realized in the content
                    // host - rendering at IsLoaded alone captured an empty content
                    // area (round-22 harvest, first shell run). The drawer stays
                    // closed (the shell's initial state): an open drawer dims the
                    // content under its overlay (harvest actual check).
                    var viewModel = window.DataContext as MainWindowViewModel;
                    // Round-23 F23-QA-02: Home was forced unconditionally after construction
                    // (the constructor's SelectedIndex = 0 equals the backing-field default,
                    // so SetProperty never propagated it to SelectedItem, CI run 52711133316);
                    // assert it instead of trusting a saved or empty selection.
                    Assert.True(viewModel is not null && viewModel.DemoItems.Count > 0
                        && ReferenceEquals(viewModel.SelectedItem, viewModel.DemoItems[0]),
                        $"shell golden must render Home deterministically (selected={viewModel?.SelectedItem?.Name})");
                    _ = viewModel?.SelectedItem?.Content;
                    // The shell opens its drawer on first run (round-22 F22-UXW-04);
                    // the golden pins the closed-drawer shell deterministically.
                    if (window.FindName("MenuToggleButton") is System.Windows.Controls.Primitives.ToggleButton shellToggle)
                        shellToggle.IsChecked = false;
                    // Collapse the content scroller's vertical bar for the render:
                    // its thumb fades on a timer, so back-to-back CI runs alternated
                    // between thumb-present and thumb-absent renders (1517 px diff
                    // at x=1035-1038, runs 52713869212 vs 52715297460) and no baseline
                    // could match both. The page itself is unaffected.
                    if (window.FindName("MainScrollViewer") is System.Windows.Controls.ScrollViewer mainScroller)
                        mainScroller.VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Hidden;
                    StaRunner.PumpUntil(
                        () => FindDescendant<HomeView>(window) is { IsLoaded: true },
                        "the demo shell home page is realized",
                        () =>
                        {
                            var home = FindDescendant<HomeView>(window);
                            var vm = window.DataContext as MainWindowViewModel;
                            return $"selected={vm?.SelectedItem?.Name} content={vm?.SelectedItem?.Content?.GetType().Name} home={(home is null ? "null" : $"loaded={home.IsLoaded} h={home.ActualHeight}")}";
                        });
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
                // Round-23 F23-QA-08: take the demo Generic.xaml back out of the shared
                // Application resources so later tests in this process do not inherit it.
                if (genericDictionary is not null)
                    Application.Current?.Resources.MergedDictionaries.Remove(genericDictionary);
                ThemeManager.SetTheme(initial);
                MainWindowViewModel.SettingsFilePathOverride = null;
                try { Directory.Delete(settingsDir, recursive: true); } catch { }
            }
        });

        VisualBaseline.AssertMatches(VisualBaseline.FolderDir("shell"), baseline, png!);
    }

    private static T? FindDescendant<T>(System.Windows.DependencyObject root)
        where T : System.Windows.DependencyObject
    {
        var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if (child is T match)
                return match;
            if (FindDescendant<T>(child) is { } nested)
                return nested;
        }

        return null;
    }
}
#endif
