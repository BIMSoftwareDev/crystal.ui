using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;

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
}
