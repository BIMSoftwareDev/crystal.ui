using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Converters;
using Xunit;

namespace Crystal.UI.Tests;

public class ConverterTests
{
    private static readonly CultureInfo _culture = CultureInfo.InvariantCulture;

    [Theory]
    [InlineData(true, Visibility.Visible)]
    [InlineData(false, Visibility.Collapsed)]
    [InlineData(null, Visibility.Collapsed)]
    public void BooleanToVisibilityConverter_maps_bool_to_visibility(object? value, Visibility expected)
    {
        var converter = new Crystal.UI.Converters.BooleanToVisibilityConverter();

        var actual = converter.Convert(value, typeof(Visibility), null, _culture);

        Assert.Equal(expected, Assert.IsType<Visibility>(actual));
    }

    // Round-17 F17-I18N-01: converter parameters are XAML-authored and parse
    // invariantly, even when the binding culture uses a comma decimal separator.

    [Fact]
    public void MathConverter_parameter_is_parsed_invariantly_under_comma_culture()
    {
        var culture = CultureInfo.GetCultureInfo("de-DE");
#pragma warning disable CS0618 // MathConverter is obsolete by design (removal-bound API).
        var converter = new MathConverter { Operation = MathOperation.Multiply };
        var result = converter.Convert(2.0, typeof(double), "0.5", culture);
#pragma warning restore CS0618

        Assert.Equal(1.0, Assert.IsType<double>(result));
    }

    [Fact]
    public void MathConverter_bound_value_keeps_the_binding_culture()
    {
        var culture = CultureInfo.GetCultureInfo("de-DE");
#pragma warning disable CS0618
        var converter = new MathConverter { Operation = MathOperation.Add };
        var result = converter.Convert("1,5", typeof(double), "0.5", culture);
#pragma warning restore CS0618

        Assert.Equal(2.0, Assert.IsType<double>(result));
    }

    [Fact]
    public void BrushOpacityConverter_parameter_is_parsed_invariantly_under_comma_culture()
    {
        var culture = CultureInfo.GetCultureInfo("de-DE");
#pragma warning disable CS0618 // BrushOpacityConverter is obsolete by design (removal-bound API).
        var converter = new BrushOpacityConverter();
        var result = converter.Convert(System.Windows.Media.Brushes.Red, typeof(System.Windows.Media.Brush), "0.5", culture);
#pragma warning restore CS0618

        var brush = Assert.IsType<System.Windows.Media.SolidColorBrush>(result);
        Assert.Equal(0.5, brush.Opacity);
    }

    // Round-18 F18-I18N-04: operands that do not parse as finite numbers degrade
    // to Binding.DoNothing instead of throwing out of Convert.

    [Fact]
    public void MathConverter_overflow_parameter_returns_DoNothing()
    {
#pragma warning disable CS0618 // MathConverter is obsolete by design (removal-bound API).
        var converter = new MathConverter { Operation = MathOperation.Multiply };
        var result = converter.Convert(2.0, typeof(double), "1e999", _culture);
#pragma warning restore CS0618

        Assert.Same(Binding.DoNothing, result);
    }

    [Fact]
    public void MathConverter_non_numeric_value_returns_DoNothing()
    {
#pragma warning disable CS0618
        var converter = new MathConverter { Operation = MathOperation.Add };
        var result = converter.Convert("abc", typeof(double), "0.5", _culture);
#pragma warning restore CS0618

        Assert.Same(Binding.DoNothing, result);
    }

    [Fact]
    public void MathConverter_null_parameter_returns_DoNothing()
    {
#pragma warning disable CS0618
        var converter = new MathConverter { Operation = MathOperation.Add };
        var result = converter.Convert(2.0, typeof(double), null, _culture);
#pragma warning restore CS0618

        Assert.Same(Binding.DoNothing, result);
    }

    [Fact]
    public void BrushOpacityConverter_non_numeric_parameter_returns_DoNothing()
    {
#pragma warning disable CS0618 // BrushOpacityConverter is obsolete by design (removal-bound API).
        var converter = new BrushOpacityConverter();
        var result = converter.Convert(System.Windows.Media.Brushes.Red, typeof(System.Windows.Media.Brush), "abc", _culture);
#pragma warning restore CS0618

        Assert.Same(Binding.DoNothing, result);
    }

    [Fact]
    public void BrushOpacityConverter_null_parameter_returns_DoNothing()
    {
#pragma warning disable CS0618
        var converter = new BrushOpacityConverter();
        var result = converter.Convert(System.Windows.Media.Brushes.Red, typeof(System.Windows.Media.Brush), null, _culture);
#pragma warning restore CS0618

        Assert.Same(Binding.DoNothing, result);
    }

    // Round-18 F18-I18N-01: WPF passes the element Language culture to converters,
    // so the same bound string parses per element language, not per thread culture.
    [Fact]
    public void MathConverter_bound_string_follows_the_element_Language()
    {
        StaRunner.Run(() =>
        {
            var blocks = new List<TextBlock>();
            var window = new Window { Width = 220, Height = 90 };
            try
            {
                var panel = new StackPanel();
                window.Content = panel;
#pragma warning disable CS0618 // MathConverter is obsolete by design (removal-bound API).
                var converter = new MathConverter { Operation = MathOperation.Add };
                foreach (var language in new[] { "de-DE", "en-US" })
                {
                    var block = new TextBlock { Language = System.Windows.Markup.XmlLanguage.GetLanguage(language) };
                    block.SetBinding(
                        TextBlock.TextProperty,
                        new Binding
                        {
                            Source = "1,5",
                            Converter = converter,
                            ConverterParameter = "0.5",
                            StringFormat = "{0}",
                        });
                    panel.Children.Add(block);
                    blocks.Add(block);
                }
#pragma warning restore CS0618

                window.Show();
                window.Activate();
                Pump();

                // de-DE: "1,5" is one and a half, plus the invariant 0.5 parameter = 2.
                Assert.Equal("2", blocks[0].Text);
                // en-US: "1,5" reads as a thousands group (15), plus 0.5 = 15.5.
                Assert.Equal("15.5", blocks[1].Text);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static void Pump()
    {
        var frame = new System.Windows.Threading.DispatcherFrame();
        System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(
            System.Windows.Threading.DispatcherPriority.Background,
            new Action(() => frame.Continue = false));
        System.Windows.Threading.Dispatcher.PushFrame(frame);
    }

    // The CountToVisibility/BooleanAnd/BooleanOr converter tests were removed with their
    // obsoletion (round-7 F7-ARCH-06): those APIs are removal-bound, and the public-api
    // snapshot keeps guarding that they still exist until 2.0.

}
