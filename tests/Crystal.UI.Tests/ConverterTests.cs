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

    // The CountToVisibility/BooleanAnd/BooleanOr converter tests were removed with their
    // obsoletion (round-7 F7-ARCH-06): those APIs are removal-bound, and the public-api
    // snapshot keeps guarding that they still exist until 2.0.

}
