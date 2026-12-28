using System;
using System.Globalization;
using System.Windows;
using Crystal.UI.Controls;
using Crystal.UI.Converters;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-20 F20-CMP-07: the last unguarded finite-value surfaces reject
/// NaN/infinite/negative input instead of propagating it into layout.</summary>
public class FiniteValidationTests
{
    [Fact]
    public void ButtonAssist_uniform_corner_radius_rejects_non_finite_and_negative()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() => ButtonAssist.SetUniformCornerRadius(element, double.NaN));
            Assert.Throws<ArgumentException>(() => ButtonAssist.SetUniformCornerRadius(element, -1));
            Assert.Throws<ArgumentException>(() => ButtonAssist.SetUniformCornerRadius(element, double.PositiveInfinity));

            ButtonAssist.SetUniformCornerRadius(element, 4);
            Assert.Equal(4, ButtonAssist.GetUniformCornerRadius(element));
        });
    }

    [Fact]
    public void SnackbarMessage_content_max_height_rejects_negative_and_non_finite()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() => SnackbarMessage.SetContentMaxHeight(element, -1));
            Assert.Throws<ArgumentException>(() => SnackbarMessage.SetContentMaxHeight(element, double.NaN));
            Assert.Throws<ArgumentException>(() => SnackbarMessage.SetContentMaxHeight(element, double.PositiveInfinity));

            SnackbarMessage.SetContentMaxHeight(element, 42);
            Assert.Equal(42, SnackbarMessage.GetContentMaxHeight(element));
        });
    }

    [Fact]
    public void Double_to_corner_radius_converter_sanitizes_non_finite_values()
    {
        var converter = DoubleToCornerRadiusConverter.Instance;
        Assert.Equal(new CornerRadius(0), converter.Convert(double.NaN, typeof(CornerRadius), null, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(0), converter.Convert(double.PositiveInfinity, typeof(CornerRadius), null, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(0), converter.Convert(-3d, typeof(CornerRadius), null, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(5), converter.Convert(5d, typeof(CornerRadius), null, CultureInfo.InvariantCulture));
    }
}
