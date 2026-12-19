#if NET8_0_OR_GREATER
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Crystal.UI.Demo.ViewModels;
using Crystal.UI.Demo.Views;
using Crystal.UI.Theming;
using ShowMeTheXAML;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// The pages of the demo application (src/Crystal.UI.Demo) as visual scenes. A page is created the way
/// MainWindowViewModel creates it — the view plus its view model — themed like App.xaml themes the demo
/// window and laid out at the width of the demo content area. One golden per page catches a layout or
/// style regression inside a single page, which the scene-level baselines do not cover.
/// </summary>
internal static class DemoViewScene
{
    /// <summary>
    /// Width of the demo content area: the page content is capped at 1120 px by the views themselves,
    /// and the demo window wraps it in a ContentControl with a 20 px margin on both sides.
    /// </summary>
    public const double HostWidth = 1160;

    private const double ContentMargin = 20;

    private static readonly Dictionary<string, Func<FrameworkElement>> _factories = new(StringComparer.Ordinal)
    {
        ["Actionbar"] = () => new ActionbarView(),
        ["Badge"] = () => new BadgeView { DataContext = new BadgeViewModel() },
        ["Banner"] = () => new BannerView { DataContext = new BannerViewModel() },
        ["Button"] = () => new ButtonView(),
        ["Card"] = () => new CardView(),
        ["Colors"] = () => new ColorsView { DataContext = new ColorsViewModel() },
        ["DataGrid"] = () => new DataGridView { DataContext = new DataGridViewModel() },
        ["DialogHost"] = () => new DialogHostView { DataContext = new DialogHostViewModel() },
        ["Divider"] = () => new DividerView(),
        ["DrawerHost"] = () => new DrawerHostView(),
        ["ElementCard"] = () => new ElementCardView(),
        ["Expander"] = () => new ExpanderView(),
        ["GroupBox"] = () => new GroupBoxView(),
        ["Home"] = () => new HomeView(),
        ["Input"] = () => new InputView(),
        ["ListView"] = () => new ListViewView { DataContext = new ListViewViewModel() },
        ["Menu"] = () => new MenuView(),
        ["ModelBrowser"] = () => new ModelBrowserView { DataContext = new ModelBrowserViewModel() },
        ["PackIcon"] = () => new PackIconView { DataContext = new PackIconViewModel() },
        ["ProgressBar"] = () => new ProgressBarView { DataContext = new ProgressBarViewModel() },
        ["RulesEditor"] = () => new RulesEditorView { DataContext = new RulesEditorViewModel() },
        ["ScrollViewer"] = () => new ScrollViewerView(),
        ["Snackbar"] = () => new SnackbarView { DataContext = new SnackbarViewModel() },
        ["Tab"] = () => new TabView { DataContext = new TabViewModel() },
        ["Tag"] = () => new TagView(),
        ["Tokens"] = () => new TokensView { DataContext = new TokensViewModel() },
        ["Toggle"] = () => new ToggleView(),
        ["ToolTip"] = () => new ToolTipView(),
        ["TreeView"] = () => new TreeViewView { DataContext = new TreeViewViewModel() },
        ["Window"] = () => new WindowView { DataContext = new WindowViewModel() },
    };

    /// <summary>Names of the pages that have a golden image; the same names are the baseline file names.</summary>
    public static IReadOnlyList<string> Names { get; } = [.. _factories.Keys];

    private static string BaselinesDir =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines", "views");

    public static string BaselinePath(string name) => Path.Combine(BaselinesDir, name.ToLowerInvariant() + ".png");

    /// <summary>Builds the page hosted in a fixed-width border, with the height the page asks for.</summary>
    public static FrameworkElement Build(string name, CrystalThemeVariant variant)
    {
        // App.OnStartup calls it for the entry assembly; in the test host the entry assembly is the test
        // host itself, so the demo assembly that carries the generated XAML dictionary is passed in.
        XamlDisplay.Init(typeof(HomeView).Assembly);

        VisualTestHost.UseTheme(new CrystalTheme(variant, includeControls: true));

        // What App.xaml merges on top of the theme: the demo's own styles (XamlDisplay templates, code editor).
        Application.Current!.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Crystal.UI.Demo;component/Themes/Generic.xaml", UriKind.Absolute),
        });

        var host = new Border { Width = HostWidth };
        host.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);
        host.Child = new ContentControl
        {
            Content = _factories[name](),
            Margin = new Thickness(ContentMargin),
        };

        host.Measure(new Size(HostWidth, double.PositiveInfinity));
        host.Height = Math.Ceiling(host.DesiredSize.Height);

        return host;
    }
}
#endif
