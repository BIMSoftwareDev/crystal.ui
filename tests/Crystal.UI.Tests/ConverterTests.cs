using System.Globalization;
using System.Windows;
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
        var converter = new BooleanToVisibilityConverter();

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

    // The CountToVisibility/BooleanAnd/BooleanOr converter tests were removed with their
    // obsoletion (round-7 F7-ARCH-06): those APIs are removal-bound, and the public-api
    // snapshot keeps guarding that they still exist until 2.0.

}
