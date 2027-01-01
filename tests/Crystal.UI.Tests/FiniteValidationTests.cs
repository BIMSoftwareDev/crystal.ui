using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using Crystal.UI.Controls;
using Crystal.UI.Converters;
using Crystal.UI.Theming;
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
    public void TreeViewIndentPresenter_geometry_rejects_non_finite_and_negative()
    {
        StaRunner.Run(() =>
        {
            var presenter = new TreeViewIndentPresenter();
            // Round-25 F25-CMP-01: consumers only clamp with Math.Max, which propagates NaN.
            Assert.Throws<ArgumentException>(() => presenter.IndentSize = -1);
            Assert.Throws<ArgumentException>(() => presenter.IndentSize = double.NaN);
            Assert.Throws<ArgumentException>(() => presenter.IndentSize = double.PositiveInfinity);
            Assert.Throws<ArgumentException>(() => presenter.IndentGuideThickness = -1);
            Assert.Throws<ArgumentException>(() => presenter.IndentGuideThickness = double.NaN);
            Assert.Throws<ArgumentException>(() => presenter.IndentGuideThickness = double.PositiveInfinity);
            Assert.Throws<ArgumentException>(() => presenter.ExpanderColumnWidth = -1);
            Assert.Throws<ArgumentException>(() => presenter.ExpanderColumnWidth = double.NaN);
            Assert.Throws<ArgumentException>(() => presenter.ExpanderColumnWidth = double.PositiveInfinity);
            presenter.IndentSize = 20;
            presenter.IndentGuideThickness = 2;
            presenter.ExpanderColumnWidth = 22;
            Assert.Equal(20, presenter.IndentSize);
            Assert.Equal(2, presenter.IndentGuideThickness);
            Assert.Equal(22, presenter.ExpanderColumnWidth);
        });
    }

    [Fact]
    public void CrystalTabStripPanel_item_spacing_rejects_non_finite_and_negative()
    {
        StaRunner.Run(() =>
        {
            var panel = new CrystalTabStripPanel();
            Assert.Throws<ArgumentException>(() => panel.ItemSpacing = -1);
            Assert.Throws<ArgumentException>(() => panel.ItemSpacing = double.NaN);
            Assert.Throws<ArgumentException>(() => panel.ItemSpacing = double.PositiveInfinity);
            panel.ItemSpacing = 8;
            Assert.Equal(8, panel.ItemSpacing);
        });
    }

    [Fact]
    public void DividerPanel_header_gap_and_edge_line_length_reject_non_finite_and_negative()
    {
        StaRunner.Run(() =>
        {
            var panel = new DividerPanel();
            Assert.Throws<ArgumentException>(() => panel.HeaderGap = -1);
            Assert.Throws<ArgumentException>(() => panel.HeaderGap = double.NaN);
            Assert.Throws<ArgumentException>(() => panel.HeaderGap = double.PositiveInfinity);
            Assert.Throws<ArgumentException>(() => panel.EdgeLineLength = -1);
            Assert.Throws<ArgumentException>(() => panel.EdgeLineLength = double.NaN);
            Assert.Throws<ArgumentException>(() => panel.EdgeLineLength = double.PositiveInfinity);
            panel.HeaderGap = 12;
            panel.EdgeLineLength = 4;
            Assert.Equal(12, panel.HeaderGap);
            Assert.Equal(4, panel.EdgeLineLength);
        });
    }

    [Fact]
    public void DividerPanel_inset_rejects_non_finite_components_but_allows_negative()
    {
        StaRunner.Run(() =>
        {
            var panel = new DividerPanel();
            // Round-26 F26-CMP-03: NaN/Infinity components reject at set time instead of
            // propagating through the Math.Max(0, ...) layout clamps into measure/arrange.
            Assert.Throws<ArgumentException>(() => panel.Inset = new Thickness(double.NaN, 0, 0, 0));
            Assert.Throws<ArgumentException>(() => panel.Inset = new Thickness(0, double.PositiveInfinity, 0, 0));
            Assert.Throws<ArgumentException>(() => panel.Inset = new Thickness(0, 0, double.NegativeInfinity, 0));
            Assert.Throws<ArgumentException>(() => panel.Inset = new Thickness(0, 0, 0, double.NaN));
            panel.Inset = new Thickness(-1, 0, 0, 0);
            Assert.Equal(new Thickness(-1, 0, 0, 0), panel.Inset);
        });
    }

    [Fact]
    public void Divider_inset_wrapper_rejects_non_finite_components_but_allows_negative()
    {
        StaRunner.RunWithTimeout(() =>
        {
            var divider = new Divider();
            // Round-27 F27-CMP-02: the public Divider.Inset wrapper validates like the panel
            // twin (round-26 F26-CMP-03), so a non-finite set rejects at set time instead of
            // surfacing later as a template-binding error with a disagreeing getter.
            Assert.Throws<ArgumentException>(() => divider.Inset = new Thickness(double.NaN, 0, 0, 0));
            Assert.Throws<ArgumentException>(() => divider.Inset = new Thickness(0, double.PositiveInfinity, 0, 0));
            Assert.Throws<ArgumentException>(() => divider.Inset = new Thickness(0, 0, double.NegativeInfinity, 0));
            Assert.Throws<ArgumentException>(() => divider.Inset = new Thickness(0, 0, 0, double.NaN));
            divider.Inset = new Thickness(-1, 0, 0, 0);
            Assert.Equal(new Thickness(-1, 0, 0, 0), divider.Inset);
        }, TimeSpan.FromSeconds(30));
    }

    [Fact]
    public void PopupBox_offsets_reject_non_finite_but_allow_negative()
    {
        StaRunner.Run(() =>
        {
            var popup = new PopupBox();
            // Round-25 F25-CMP-01: offsets multiply raw into placement; negatives stay legal.
            Assert.Throws<ArgumentException>(() => popup.SideOffset = double.NaN);
            Assert.Throws<ArgumentException>(() => popup.SideOffset = double.PositiveInfinity);
            Assert.Throws<ArgumentException>(() => popup.SideOffset = double.NegativeInfinity);
            Assert.Throws<ArgumentException>(() => popup.PopupHorizontalOffset = double.NaN);
            Assert.Throws<ArgumentException>(() => popup.PopupHorizontalOffset = double.PositiveInfinity);
            Assert.Throws<ArgumentException>(() => popup.PopupVerticalOffset = double.NaN);
            Assert.Throws<ArgumentException>(() => popup.PopupVerticalOffset = double.NegativeInfinity);
            popup.SideOffset = -2;
            popup.PopupHorizontalOffset = -4;
            popup.PopupVerticalOffset = 6;
            Assert.Equal(-2, popup.SideOffset);
            Assert.Equal(-4, popup.PopupHorizontalOffset);
            Assert.Equal(6, popup.PopupVerticalOffset);
        });
    }

    [Fact]
    public void ComboBoxAssist_drop_down_vertical_offset_rejects_non_finite_but_allows_negative()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetDropDownVerticalOffset(element, double.NaN));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetDropDownVerticalOffset(element, double.PositiveInfinity));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetDropDownVerticalOffset(element, double.NegativeInfinity));
            ComboBoxAssist.SetDropDownVerticalOffset(element, -3);
            Assert.Equal(-3, ComboBoxAssist.GetDropDownVerticalOffset(element));
            ComboBoxAssist.SetDropDownVerticalOffset(element, 5);
            Assert.Equal(5, ComboBoxAssist.GetDropDownVerticalOffset(element));
        });
    }

    [Fact]
    public void Snackbar_slide_offset_rejects_infinity_but_keeps_nan_sentinel()
    {
        StaRunner.Run(() =>
        {
            var snackbar = new Snackbar();
            // Round-25 F25-CMP-01: NaN is the documented full-edge-slide sentinel and
            // finite negatives clamp in the consumer; only infinities reject.
            Assert.Throws<ArgumentException>(() => snackbar.SlideOffset = double.PositiveInfinity);
            Assert.Throws<ArgumentException>(() => snackbar.SlideOffset = double.NegativeInfinity);
            snackbar.SlideOffset = double.NaN;
            Assert.True(double.IsNaN(snackbar.SlideOffset));
            snackbar.SlideOffset = -5;
            Assert.Equal(-5, snackbar.SlideOffset);
            snackbar.SlideOffset = 48;
            Assert.Equal(48, snackbar.SlideOffset);
        });
    }

    [Fact]
    public void AddCornerRadiusConverter_clamps_non_finite_offset_to_default()
    {
        var converter = new AddCornerRadiusConverter();
        // Round-25 F25-CMP-05: non-finite parameters collapse to the default offset 2.
        Assert.Equal(new CornerRadius(6), converter.Convert(new CornerRadius(4), typeof(CornerRadius), double.PositiveInfinity, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(6), converter.Convert(new CornerRadius(4), typeof(CornerRadius), double.NaN, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(6), converter.Convert(new CornerRadius(4), typeof(CornerRadius), "Infinity", CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(7), converter.Convert(new CornerRadius(4), typeof(CornerRadius), 3d, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(3, 4, 5, 6), converter.Convert(new CornerRadius(1, 2, 3, 4), typeof(CornerRadius), 2d, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(0, 3, 3, 3), converter.Convert(new CornerRadius(double.NaN, 1, 1, 1), typeof(CornerRadius), 2d, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(2), converter.Convert(null, typeof(CornerRadius), null, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ElevationRadiusConverter_clamps_non_finite_multiplier_to_one()
    {
        var converter = new ElevationRadiusConverter();
        var blur = ElevationInfo.GetDropShadow((int)Elevation.Medium)?.BlurRadius ?? 0;
        Assert.True(blur > 0);
        // Round-25 F25-CMP-05: a non-finite Multiplier collapses to the neutral factor 1.
        converter.Multiplier = double.NaN;
        Assert.Equal(blur, converter.Convert(Elevation.Medium, typeof(double), null, CultureInfo.InvariantCulture));
        converter.Multiplier = double.PositiveInfinity;
        Assert.Equal(blur, converter.Convert(Elevation.Medium, typeof(double), null, CultureInfo.InvariantCulture));
        converter.Multiplier = 2;
        Assert.Equal(blur * 2, converter.Convert(Elevation.Medium, typeof(double), null, CultureInfo.InvariantCulture));
        Assert.Equal(0, converter.Convert(Elevation.None, typeof(double), null, CultureInfo.InvariantCulture));
    }
    [Fact]
    public void PopupShadowOffsetConverter_collapses_non_finite_parameter_and_inset_to_zero()
    {
        var horizontal = PopupShadowOffsetConverter.Horizontal;
        var vertical = PopupShadowOffsetConverter.Vertical;
        // Round-26 F26-CMP-01: non-finite parameters (double or parsed string) collapse to 0.
        Assert.Equal(-2.0, (double)horizontal.Convert(new Thickness(2, 0, 0, 0), typeof(double), double.NaN, CultureInfo.InvariantCulture));
        Assert.Equal(-2.0, (double)horizontal.Convert(new Thickness(2, 0, 0, 0), typeof(double), double.PositiveInfinity, CultureInfo.InvariantCulture));
        Assert.Equal(-2.0, (double)horizontal.Convert(new Thickness(2, 0, 0, 0), typeof(double), "Infinity", CultureInfo.InvariantCulture));
        Assert.Equal(-2.0, (double)horizontal.Convert(new Thickness(2, 0, 0, 0), typeof(double), "NaN", CultureInfo.InvariantCulture));
        // Finite parameters still offset: -inset + extra (double and numeric string); a collapsed
        // non-finite parameter above leaves -inset + 0 = -2 for the inset-2 margin.
        Assert.Equal(2.0, (double)horizontal.Convert(new Thickness(2, 0, 0, 0), typeof(double), 4.0, CultureInfo.InvariantCulture));
        Assert.Equal(6.0, (double)horizontal.Convert(new Thickness(2, 0, 0, 0), typeof(double), "8", CultureInfo.InvariantCulture));
        // Non-finite margin components collapse to a 0 inset; the parameter still applies.
        Assert.Equal(4.0, (double)horizontal.Convert(new Thickness(double.NaN, 0, 0, 0), typeof(double), 4.0, CultureInfo.InvariantCulture));
        Assert.Equal(4.0, (double)vertical.Convert(new Thickness(0, double.PositiveInfinity, 0, 0), typeof(double), 4.0, CultureInfo.InvariantCulture));
        // No margin value: a non-finite parameter still collapses instead of propagating.
        Assert.Equal(0.0, (double)horizontal.Convert(null, typeof(double), double.NaN, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void HalfToCornerRadiusConverter_collapses_non_finite_offset_to_zero()
    {
        var converter = HalfToCornerRadiusConverter.Instance;
        // Round-27 F27-CMP-01: non-finite offsets (double or parsed string) collapse to the
        // neutral 0, so a size of 8 yields 4 (half) with no offset contribution.
        Assert.Equal(new CornerRadius(4), converter.Convert(8d, typeof(CornerRadius), double.NaN, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(4), converter.Convert(8d, typeof(CornerRadius), double.PositiveInfinity, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(4), converter.Convert(8d, typeof(CornerRadius), "Infinity", CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(4), converter.Convert(8d, typeof(CornerRadius), "NaN", CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(6), converter.Convert(8d, typeof(CornerRadius), 2d, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(6), converter.Convert(8d, typeof(CornerRadius), "2", CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(3), converter.Convert(null, typeof(CornerRadius), 3d, CultureInfo.InvariantCulture));
        Assert.Equal(new CornerRadius(0), converter.Convert(null, typeof(CornerRadius), double.NaN, CultureInfo.InvariantCulture));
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
