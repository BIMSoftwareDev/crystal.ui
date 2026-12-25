using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-15 theme-affinity facts (F15-ARCH-01/02): a registered theme is reused only on
/// its own dispatcher, the fallback insertion declines off the element's dispatcher, and
/// the pack-icon index cannot be mutated through the public <c>Icons</c> view.
/// </summary>
public class ThemeAffinitySlice15Tests
{
    [Fact]
    public void FindCurrentInstanceOnDispatcher_returns_the_registered_theme_for_its_dispatcher()
    {
        StaRunner.Run(() =>
        {
            var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
            VisualTestHost.UseTheme(theme);

            Assert.Same(theme, ThemeManager.FindCurrentInstanceOnDispatcher(Dispatcher.CurrentDispatcher));
        });
    }

    [Fact]
    public void Fallback_insertion_declines_off_the_element_dispatcher()
    {
        StaRunner.Run(() =>
        {
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var element = new FrameworkElement();

            // Remove the application theme temporarily so the early "already themed"
            // return cannot mask the dispatcher decline under test.
            var appResources = Application.Current!.Resources;
            var saved = appResources.MergedDictionaries.ToList();
            var crystalThemes = saved.OfType<CrystalTheme>().ToList();
            foreach (var crystalTheme in crystalThemes)
                appResources.MergedDictionaries.Remove(crystalTheme);

            try
            {
                Task.Run(() => CrystalThemeFallback.EnsureTheme(element)).Wait();

                Assert.False(element.Resources.MergedDictionaries.OfType<CrystalTheme>().Any());
            }
            finally
            {
                foreach (var dictionary in saved)
                {
                    if (!appResources.MergedDictionaries.Contains(dictionary))
                        appResources.MergedDictionaries.Add(dictionary);
                }
            }
        });
    }

    [Fact]
    public void Pack_icon_index_is_exposed_as_a_read_only_view()
    {
        StaRunner.Run(() =>
        {
            Assert.False(PackIconDataFactory.Icons is Dictionary<PackIconKind, string>);
            Assert.True(
                PackIconDataFactory.TryGetPathData(PackIconKind.Accessibility, out var pathData)
                && !string.IsNullOrEmpty(pathData));
        });
    }
}
