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

    [Theory]
    [InlineData(5, Visibility.Visible)]
    [InlineData(0, Visibility.Collapsed)]
    [InlineData(null, Visibility.Collapsed)]
    public void CountToVisibilityConverter_shows_positive_counts_only(object? value, Visibility expected)
    {
        var converter = new CountToVisibilityConverter();

        var actual = converter.Convert(value, typeof(Visibility), null, _culture);

        Assert.Equal(expected, Assert.IsType<Visibility>(actual));
    }

    [Fact]
    public void BooleanAndConverter_returns_true_only_when_all_values_are_true()
    {
        var converter = new BooleanAndConverter();

        Assert.Equal(true, converter.Convert([true, true], typeof(bool), null, _culture));
        Assert.Equal(false, converter.Convert([true, false], typeof(bool), null, _culture));
        Assert.Equal(false, converter.Convert([], typeof(bool), null, _culture));
    }

    [Fact]
    public void BooleanOrConverter_returns_true_when_any_value_is_true()
    {
        var converter = new BooleanOrConverter();

        Assert.Equal(true, converter.Convert([false, true], typeof(bool), null, _culture));
        Assert.Equal(false, converter.Convert([false, false], typeof(bool), null, _culture));
    }
}
