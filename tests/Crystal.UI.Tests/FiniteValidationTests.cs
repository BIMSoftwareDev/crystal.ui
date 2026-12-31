using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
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

    [Fact]
    public void CrystalWindow_header_height_and_margins_reject_negative_and_infinite()
    {
        StaRunner.Run(() =>
        {
            var window = new CrystalWindow();
            Assert.Throws<ArgumentException>(() => window.HeaderHeight = -1);
            Assert.Throws<ArgumentException>(() => window.HeaderHeight = double.PositiveInfinity);
            // NaN rejected too: the WindowChrome sync cannot consume it.
            Assert.Throws<ArgumentException>(() => window.HeaderHeight = double.NaN);
            window.HeaderHeight = 24;
            Assert.Equal(24, window.HeaderHeight);
            Assert.Throws<ArgumentException>(() => window.LeftMargin = -1);
            Assert.Throws<ArgumentException>(() => window.RightMargin = double.NegativeInfinity);
            Assert.Throws<ArgumentException>(() => window.BottomMargin = -0.5);
            window.LeftMargin = double.NaN;
            Assert.True(double.IsNaN(window.LeftMargin));
        });
    }

    [Fact]
    public void CheckBoxAssist_indicator_and_thumb_sizes_reject_invalid_values()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() => CheckBoxAssist.SetIndicatorWidth(element, -1));
            Assert.Throws<ArgumentException>(() => CheckBoxAssist.SetIndicatorWidth(element, double.PositiveInfinity));
            // Width/Height NaN = auto stays accepted for the indicator host.
            CheckBoxAssist.SetIndicatorWidth(element, double.NaN);
            Assert.True(double.IsNaN(CheckBoxAssist.GetIndicatorWidth(element)));
            Assert.Throws<ArgumentException>(() => CheckBoxAssist.SetIndicatorHeight(element, -1));
            CheckBoxAssist.SetIndicatorHeight(element, 20);
            Assert.Equal(20, CheckBoxAssist.GetIndicatorHeight(element));
            Assert.Throws<ArgumentException>(() => CheckBoxAssist.SetThumbSize(element, -1));
            Assert.Throws<ArgumentException>(() => CheckBoxAssist.SetThumbSize(element, double.NaN));
            Assert.Throws<ArgumentException>(() => CheckBoxAssist.SetThumbSize(element, double.PositiveInfinity));
            CheckBoxAssist.SetThumbSize(element, 10);
            Assert.Equal(10, CheckBoxAssist.GetThumbSize(element));
        });
    }

    [Fact]
    public void RadioButtonAssist_indicator_and_dot_sizes_reject_invalid_values()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() => RadioButtonAssist.SetIndicatorSize(element, -1));
            Assert.Throws<ArgumentException>(() => RadioButtonAssist.SetIndicatorSize(element, double.PositiveInfinity));
            // Width/Height NaN = auto stays accepted for the indicator host (F23-CMP-01).
            RadioButtonAssist.SetIndicatorSize(element, double.NaN);
            Assert.True(double.IsNaN(RadioButtonAssist.GetIndicatorSize(element)));
            RadioButtonAssist.SetIndicatorSize(element, 20);
            Assert.Equal(20, RadioButtonAssist.GetIndicatorSize(element));
            Assert.Throws<ArgumentException>(() => RadioButtonAssist.SetDotSize(element, -1));
            Assert.Throws<ArgumentException>(() => RadioButtonAssist.SetDotSize(element, double.PositiveInfinity));
            RadioButtonAssist.SetDotSize(element, double.NaN);
            Assert.True(double.IsNaN(RadioButtonAssist.GetDotSize(element)));
            RadioButtonAssist.SetDotSize(element, 6);
            Assert.Equal(6, RadioButtonAssist.GetDotSize(element));
        });
    }

    [Fact]
    public void ScrollBarThumbThicknessConverter_clamps_non_finite_inputs()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            // Round-24 F24-CMP-01: ThumbMinLength feeds the thumb MinHeight/MinWidth.
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbMinLength(element, -1));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbMinLength(element, double.NaN));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbMinLength(element, double.PositiveInfinity));
            ScrollBarAssist.SetThumbMinLength(element, 30);
            Assert.Equal(30, ScrollBarAssist.GetThumbMinLength(element));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbThickness(element, -1));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbThickness(element, double.NaN));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbThickness(element, double.PositiveInfinity));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbHoverThickness(element, -1));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbHoverThickness(element, double.NaN));
            Assert.Throws<ArgumentException>(() => ScrollBarAssist.SetThumbHoverThickness(element, double.PositiveInfinity));
            ScrollBarAssist.SetThumbThickness(element, 5);
            Assert.Equal(5, ScrollBarAssist.GetThumbThickness(element));
        });

        var converter = ScrollBarThumbThicknessConverter.Instance;
        object Convert(double b, double h, double p)
            => converter.Convert(new object[] { b, h, p, true }, typeof(double), null, CultureInfo.InvariantCulture);
        Assert.Equal(4d, Convert(double.PositiveInfinity, 8d, 0d));
        Assert.Equal(4d, Convert(4d, double.PositiveInfinity, 1d));
        Assert.Equal(4d, Convert(4d, 8d, double.NaN));
        Assert.Equal(6d, Convert(4d, 8d, 0.5d));
    }

    [Fact]
    public void ComboBoxAssist_field_min_height_and_max_drop_down_width_reject_invalid_values()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            // Round-24 F24-CMP-01: FieldMinHeight feeds MinHeight; MaxDropDownWidth feeds MaxWidth.
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetFieldMinHeight(element, -1));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetFieldMinHeight(element, double.NaN));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetFieldMinHeight(element, double.PositiveInfinity));
            ComboBoxAssist.SetFieldMinHeight(element, 32);
            Assert.Equal(32, ComboBoxAssist.GetFieldMinHeight(element));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetMaxDropDownWidth(element, -1));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetMaxDropDownWidth(element, double.NaN));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetMaxDropDownWidth(element, double.NegativeInfinity));
            // Positive infinity stays the unbounded sentinel.
            ComboBoxAssist.SetMaxDropDownWidth(element, double.PositiveInfinity);
            Assert.Equal(double.PositiveInfinity, ComboBoxAssist.GetMaxDropDownWidth(element));
            ComboBoxAssist.SetMaxDropDownWidth(element, 400);
            Assert.Equal(400, ComboBoxAssist.GetMaxDropDownWidth(element));
        });
    }

    [Fact]
    public void TextBoxAssist_field_min_height_rejects_invalid_values()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            // Round-24 F24-CMP-01: FieldMinHeight feeds MinHeight and the resize clamp.
            Assert.Throws<ArgumentException>(() => TextBoxAssist.SetFieldMinHeight(element, -1));
            Assert.Throws<ArgumentException>(() => TextBoxAssist.SetFieldMinHeight(element, double.NaN));
            Assert.Throws<ArgumentException>(() => TextBoxAssist.SetFieldMinHeight(element, double.PositiveInfinity));
            TextBoxAssist.SetFieldMinHeight(element, 32);
            Assert.Equal(32, TextBoxAssist.GetFieldMinHeight(element));
        });
    }

    [Fact]
    public void ScrollBarAssist_every_public_dp_is_bound_in_the_template()
    {
        StaRunner.Run(() =>
        {
            var xaml = File.ReadAllText(Path.Combine(RepoPaths.Root, "src", "Crystal.UI", "Themes", "ScrollBar.xaml"));
            var missing = typeof(ScrollBarAssist)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.FieldType == typeof(DependencyProperty))
                .Select(f => f.Name.EndsWith("Property", StringComparison.Ordinal)
                    ? f.Name.Substring(0, f.Name.Length - "Property".Length)
                    : f.Name)
                .Where(name => !xaml.Contains("(controls:ScrollBarAssist." + name + ")"))
                .ToArray();
            Assert.True(missing.Length == 0,
                "ScrollBarAssist DPs not bound in ScrollBar.xaml: " + string.Join(", ", missing));
        });
    }

    [Fact]
    public void Snackbar_min_and_max_toast_width_reconcile_at_set_time()
    {
        StaRunner.Run(() =>
        {
            var snackbar = new Snackbar();
            Assert.Equal(280, snackbar.MinToastWidth);
            Assert.Equal(420, snackbar.MaxToastWidth);
            // Round-22 F22-CMP-04: Min above Max clamps to Max; Max below Min raises to Min.
            snackbar.MinToastWidth = 500;
            Assert.Equal(420, snackbar.MinToastWidth);
            snackbar.MaxToastWidth = 100;
            Assert.Equal(420, snackbar.MaxToastWidth);
            snackbar.MinToastWidth = 200;
            Assert.Equal(200, snackbar.MinToastWidth);
            snackbar.MaxToastWidth = 100;
            Assert.Equal(200, snackbar.MaxToastWidth);
            snackbar.MaxToastWidth = 300;
            snackbar.MinToastWidth = 250;
            Assert.Equal(250, snackbar.MinToastWidth);
            Assert.Equal(300, snackbar.MaxToastWidth);
        });
    }
}
