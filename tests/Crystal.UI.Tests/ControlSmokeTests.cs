using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Обкуривает каждый публичный контрол из Crystal.UI.Controls: конструктор по умолчанию,
/// шаблон, Measure/Arrange и offscreen-рендер не должны бросать исключений.
/// Ловит поломки тем/шаблонов, которые не видны при сборке.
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

                var host = new Border
                {
                    Width = 320,
                    Height = 200,
                    Background = Brushes.White,
                };
                host.Resources.MergedDictionaries.Add(theme);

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
            "Часть контролов не отрендерилась offscreen:\n" + string.Join("\n", failures));
    }
}
