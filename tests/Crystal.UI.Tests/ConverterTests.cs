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

    // Round-18 F18-I18N-04: operands that do not parse as finite numbers degrade
    // to Binding.DoNothing instead of throwing out of Convert.

    // Round-18 F18-I18N-01: WPF passes the element Language culture to converters,
    // so the same bound string parses per element language, not per thread culture.

    // The CountToVisibility/BooleanAnd/BooleanOr converter tests were removed with their
    // obsoletion (round-7 F7-ARCH-06): those APIs are removal-bound, and the public-api
    // snapshot keeps guarding that they still exist until 2.0.

}
