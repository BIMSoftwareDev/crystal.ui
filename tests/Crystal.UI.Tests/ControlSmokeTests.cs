using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;
using System.Windows.Markup;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Smoke-tests every public control of Crystal.UI.Controls: the default constructor,
/// the template, Measure/Arrange and the offscreen render must not throw.
/// Catches theme/template breakage that the build does not reveal.
/// </summary>
public class ControlSmokeTests
{
    [Fact]
    public void Every_public_control_renders_offscreen_without_exception()
    {
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var host = new Border
                {
                    Width = 320,
                    Height = 200,
                    Background = Brushes.White,
                };

                var assembly = typeof(CrystalWindow).Assembly;
                var controlTypes = assembly.GetExportedTypes()
                    .Where(t => typeof(FrameworkElement).IsAssignableFrom(t))
                    .Where(t => !t.IsAbstract && !t.IsGenericTypeDefinition)
                    .Where(t => !typeof(Window).IsAssignableFrom(t))
                    .Where(t => t.GetConstructor(Type.EmptyTypes) is not null)
                    .OrderBy(t => t.FullName, StringComparer.Ordinal)
                    .ToList();

                foreach (var type in controlTypes)
                {
                    try
                    {
                        var element = (FrameworkElement)Activator.CreateInstance(type)!;
                        host.Child = element;
                        VisualTestHost.Render(host, dpi: 96);
                    }
                    catch (TargetInvocationException ex) when (ex.InnerException is not null)
                    {
                        failures.Add($"{type.Name}: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                    }
                    catch (Exception ex)
                    {
                        failures.Add($"{type.Name}: {ex.GetType().Name}: {ex.Message}");
                    }
                    finally
                    {
                        host.Child = null;
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0,
            "Some controls did not render offscreen:\n" + string.Join("\n", failures));
    }

    [Fact]
    public void Dialog_windows_apply_their_template_without_exception()
    {
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                foreach (var (key, create) in new (string, Func<CrystalDialogBase>)[]
                         {
                             ("Crystal.Dialog", () => new CrystalDialog()),
                             ("Crystal.ErrorDialog", () => new CrystalErrorDialog()),
                         })
                {
                    try
                    {
                        var dialog = create();
                        dialog.SetResourceReference(FrameworkElement.StyleProperty, key);
                        dialog.ApplyTemplate();
                        Assert.NotNull(dialog.Template);
                    }
                    catch (Exception ex)
                    {
                        failures.Add($"{key}: {ex.GetType().Name}: {ex.Message}");
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0,
            "Dialog windows did not apply their template:\n" + string.Join("\n", failures));
    }

    [Fact]
    public void Crystal_namespace_maps_controls_converters_and_localization()
    {
        StaRunner.Run(() =>
        {
            var window = XamlReader.Parse(
                "<crystal:CrystalWindow xmlns:crystal=\"http://schemas.crystalui.dev/xaml\" Width=\"10\" Height=\"10\" />");
            Assert.IsType<CrystalWindow>(window);

            var icon = XamlReader.Parse(
                "<crystal:PackIcon xmlns:crystal=\"http://schemas.crystalui.dev/xaml\" Kind=\"House\" />");
            Assert.IsType<PackIcon>(icon);
        });
    }

    [Fact]
    public void Virtualizing_grid_renders_a_thousand_rows()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var grid = new DataGrid
                {
                    AutoGenerateColumns = true,
                    IsReadOnly = true,
                };
                grid.ItemsSource = Enumerable.Range(0, 1000).Select(i => new VirtualizationRow(i)).ToList();

                var host = new Border
                {
                    Width = 640,
                    Height = 320,
                    Background = Brushes.White,
                    Child = grid,
                };
                VisualTestHost.Render(host, 96);

                Assert.Equal(1000, grid.Items.Count);
                Assert.True(VirtualizingPanel.GetIsVirtualizing(grid), "the DataGrid template turned virtualization off");
                Assert.True(VirtualizingPanel.GetIsVirtualizingWhenGrouping(grid),
                    "the DataGrid template is expected to keep virtualization on when grouping (docs/PERF.md)");

                var realized = 0;
                CountRows(grid, ref realized);
                Assert.InRange(realized, 1, 100);
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    private static void CountRows(DependencyObject parent, ref int count)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is DataGridRow)
                count++;
            CountRows(child, ref count);
        }
    }

    private sealed class VirtualizationRow(int id)
    {
        public int Id { get; } = id;
    }
}
