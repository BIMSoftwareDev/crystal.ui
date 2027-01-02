using System;
using System.Linq;
using System.Reflection;
using System.Windows;
using Crystal.UI.Controls;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>Round-21 slice 21-B (F21-CMP-04..08, F21-ARCH-04): the remaining
/// numeric surfaces reject invalid input at set time instead of failing late
/// inside a binding, a consumer guard or a detached completion.</summary>
public class Slice21NumericValidationTests
{
    [Fact]
    public void ShadowAssist_negative_duration_throws_at_set_time()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() =>
                ShadowAssist.SetShadowAnimationDuration(element, TimeSpan.FromMilliseconds(-1)));

            ShadowAssist.SetShadowAnimationDuration(element, TimeSpan.Zero);
            ShadowAssist.SetShadowAnimationDuration(element, TimeSpan.FromMilliseconds(180));
            Assert.Equal(TimeSpan.FromMilliseconds(180), ShadowAssist.GetShadowAnimationDuration(element));
        });
    }

    [Fact]
    public void DrawerHost_open_duration_rejects_negative_but_allows_automatic_and_zero()
    {
        StaRunner.Run(() =>
        {
            var host = new DrawerHost();
            Assert.Throws<ArgumentException>(() =>
                host.OpenDuration = new Duration(TimeSpan.FromMilliseconds(-1)));

            host.OpenDuration = Duration.Automatic;
            Assert.False(host.OpenDuration.HasTimeSpan);

            host.OpenDuration = new Duration(TimeSpan.Zero);
            Assert.Equal(TimeSpan.Zero, host.OpenDuration.TimeSpan);
        });
    }

    [Fact]
    public void DrawerHost_close_duration_rejects_negative_but_allows_automatic_and_zero()
    {
        StaRunner.Run(() =>
        {
            var host = new DrawerHost();
            Assert.Throws<ArgumentException>(() =>
                host.CloseDuration = new Duration(TimeSpan.FromMilliseconds(-1)));

            host.CloseDuration = Duration.Automatic;
            Assert.False(host.CloseDuration.HasTimeSpan);

            host.CloseDuration = new Duration(TimeSpan.Zero);
            Assert.Equal(TimeSpan.Zero, host.CloseDuration.TimeSpan);
        });
    }

    [Fact]
    public void ProgressBarAssist_smooth_duration_rejects_negative_but_allows_automatic()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() =>
                ProgressBarAssist.SetSmoothAnimationDuration(element, new Duration(TimeSpan.FromMilliseconds(-1))));

            ProgressBarAssist.SetSmoothAnimationDuration(element, Duration.Automatic);
            Assert.Equal(Duration.Automatic, ProgressBarAssist.GetSmoothAnimationDuration(element));

            ProgressBarAssist.SetSmoothAnimationDuration(element, new Duration(TimeSpan.Zero));
            Assert.Equal(TimeSpan.Zero, ProgressBarAssist.GetSmoothAnimationDuration(element).TimeSpan);
        });
    }

    [Fact]
    public void UniformCornerRadius_four_sites_reject_negative_and_non_finite()
    {
        StaRunner.Run(() =>
        {
            var window = new CrystalWindow();
            Assert.Throws<ArgumentException>(() => window.UniformCornerRadius = -1);
            Assert.Throws<ArgumentException>(() => window.UniformCornerRadius = double.NaN);
            Assert.Throws<ArgumentException>(() => window.UniformCornerRadius = double.PositiveInfinity);
            window.UniformCornerRadius = 4;
            Assert.Equal(4, window.UniformCornerRadius);

            var dialog = new CrystalDialog();
            Assert.Throws<ArgumentException>(() => dialog.UniformCornerRadius = -1);
            Assert.Throws<ArgumentException>(() => dialog.UniformCornerRadius = double.NaN);
            dialog.UniformCornerRadius = 6;
            Assert.Equal(6, dialog.UniformCornerRadius);

            var dialogHost = new DialogHost();
            Assert.Throws<ArgumentException>(() => dialogHost.DialogContentUniformCornerRadius = -1);
            Assert.Throws<ArgumentException>(() => dialogHost.DialogContentUniformCornerRadius = double.PositiveInfinity);
            dialogHost.DialogContentUniformCornerRadius = 8;
            Assert.Equal(8, dialogHost.DialogContentUniformCornerRadius);

            var hostControl = new DialogHostControl();
            Assert.Throws<ArgumentException>(() => hostControl.UniformCornerRadius = double.NaN);
            Assert.Throws<ArgumentException>(() => hostControl.UniformCornerRadius = -2);
            hostControl.UniformCornerRadius = 6;
            Assert.Equal(6, hostControl.UniformCornerRadius);
        });
    }

    [Fact]
    public void Icon_size_family_rejects_negative_and_infinite_but_allows_auto()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();

            Assert.Throws<ArgumentException>(() => ButtonAssist.SetLeadingIconSize(element, -1));
            Assert.Throws<ArgumentException>(() => ButtonAssist.SetTrailingIconSize(element, double.PositiveInfinity));
            ButtonAssist.SetLeadingIconSize(element, double.NaN);
            Assert.True(double.IsNaN(ButtonAssist.GetLeadingIconSize(element)));

            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetLeadingIconSize(element, -1));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetChevronIconSize(element, double.NegativeInfinity));
            Assert.Throws<ArgumentException>(() => ComboBoxAssist.SetIconSize(element, -1));
            ComboBoxAssist.SetIconSize(element, 20);
            Assert.Equal(20, ComboBoxAssist.GetIconSize(element));

            Assert.Throws<ArgumentException>(() => TextBoxAssist.SetLeadingIconSize(element, -1));
            Assert.Throws<ArgumentException>(() => TextBoxAssist.SetTrailingIconSize(element, double.PositiveInfinity));
            TextBoxAssist.SetTrailingIconSize(element, double.NaN);
            Assert.True(double.IsNaN(TextBoxAssist.GetTrailingIconSize(element)));

            Assert.Throws<ArgumentException>(() => TabItemAssist.SetIconSize(element, -1));
            Assert.Throws<ArgumentException>(() => TreeViewItemAssist.SetIconSize(element, double.PositiveInfinity));

            var banner = new Banner();
            Assert.Throws<ArgumentException>(() => banner.IconSize = -1);
            banner.IconSize = double.NaN;
            Assert.True(double.IsNaN(banner.IconSize));

            var tag = new Tag();
            Assert.Throws<ArgumentException>(() => tag.IconSize = -1);
            tag.IconSize = 14;
            Assert.Equal(14, tag.IconSize);
        });
    }

    [Fact]
    public void Snackbar_toast_widths_reject_negative_and_non_finite()
    {
        StaRunner.Run(() =>
        {
            var snackbar = new Snackbar();
            Assert.Throws<ArgumentException>(() => snackbar.MaxToastWidth = -1);
            Assert.Throws<ArgumentException>(() => snackbar.MaxToastWidth = double.NaN);
            Assert.Throws<ArgumentException>(() => snackbar.MinToastWidth = double.PositiveInfinity);
            snackbar.MaxToastWidth = 300;
            snackbar.MinToastWidth = 200;
            Assert.Equal(300, snackbar.MaxToastWidth);
            Assert.Equal(200, snackbar.MinToastWidth);
        });
    }

    [Fact]
    public void MenuAssist_max_drop_down_height_rejects_negative_and_non_finite()
    {
        StaRunner.Run(() =>
        {
            var element = new FrameworkElement();
            Assert.Throws<ArgumentException>(() => MenuAssist.SetMaxDropDownHeight(element, -1));
            Assert.Throws<ArgumentException>(() => MenuAssist.SetMaxDropDownHeight(element, double.NaN));
            Assert.Throws<ArgumentException>(() => MenuAssist.SetMaxDropDownHeight(element, double.PositiveInfinity));

            MenuAssist.SetMaxDropDownHeight(element, 250);
            Assert.Equal(250, MenuAssist.GetMaxDropDownHeight(element));
        });
    }

    [Fact]
    public void DialogHost_overlay_opacity_rejects_out_of_range_and_non_finite()
    {
        StaRunner.Run(() =>
        {
            var host = new DialogHost();
            Assert.Throws<ArgumentException>(() => host.OverlayOpacity = -0.1);
            Assert.Throws<ArgumentException>(() => host.OverlayOpacity = 1.1);
            Assert.Throws<ArgumentException>(() => host.OverlayOpacity = double.NaN);
            Assert.Throws<ArgumentException>(() => host.OverlayOpacity = double.PositiveInfinity);

            host.OverlayOpacity = 0;
            Assert.Equal(0, host.OverlayOpacity);
            host.OverlayOpacity = 1;
            Assert.Equal(1, host.OverlayOpacity);
            host.OverlayOpacity = 0.5;
            Assert.Equal(0.5, host.OverlayOpacity);
        });
    }

    [Fact]
    public void TabStripScrollViewer_scroll_step_rejects_non_positive_and_non_finite()
    {
        StaRunner.Run(() =>
        {
            var viewer = new TabStripScrollViewer();
            Assert.Throws<ArgumentException>(() => viewer.ScrollStep = 0);
            Assert.Throws<ArgumentException>(() => viewer.ScrollStep = -10);
            Assert.Throws<ArgumentException>(() => viewer.ScrollStep = double.NaN);
            Assert.Throws<ArgumentException>(() => viewer.ScrollStep = double.PositiveInfinity);

            viewer.ScrollStep = 160;
            Assert.Equal(160.0, viewer.ScrollStep);
        });
    }

    [Fact]
    public void Actionbar_selection_count_rejects_negative()
    {
        StaRunner.Run(() =>
        {
            var actionbar = new Actionbar();
            Assert.Throws<ArgumentException>(() => actionbar.SelectionCount = -1);

            actionbar.SelectionCount = 0;
            actionbar.SelectionCount = 3;
            Assert.Equal(3, actionbar.SelectionCount);
        });
    }

    [Fact]
    public void Actionbar_malformed_selection_format_falls_back_to_the_localized_default()
    {
        StaRunner.Run(() =>
        {
            // Round-21 F21-I18N-05: a consumer format with an out-of-range placeholder must not
            // throw out of the selection-count change; it traces once and uses the localized line.
            var actionbar = new Actionbar { SelectionStringFormat = "{1}" };
            actionbar.SelectionCount = 2;
            Assert.Equal("Selected: 2", actionbar.FormattedSelectionText);
            // Round-29 F29-CMP-02: a whitespace-only format takes the same plain-count
            // fallback at the consumption site (the coerce stays null-only, so the
            // localized default is NOT substituted here).
            var whitespace = new Actionbar { SelectionStringFormat = " " };
            whitespace.SelectionCount = 2;
            Assert.Equal("2", whitespace.FormattedSelectionText);
        });
    }

    [Fact]
    public void DrawerHost_unload_advances_animation_tokens()
    {
        StaRunner.Run(() =>
        {
            var host = new DrawerHost();
            var window = new Window { Content = host };
            try
            {
                window.Show();
                StaRunner.PumpUntil(() => host.IsLoaded, "DrawerHost loaded after window show");

                var field = typeof(DrawerHost).GetField("_drawerAnimationTokens", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.NotNull(field);
                var before = ((int[])field.GetValue(host)).ToArray();

                window.Close();
                StaRunner.PumpUntil(() => !host.IsLoaded, "DrawerHost unloaded after window close");

                var after = (int[])field.GetValue(host);
                for (var i = 0; i < before.Length; i++)
                    Assert.True(after[i] > before[i], $"dock token {i} must advance on unload ({before[i]} -> {after[i]})");
            }
            finally
            {
                window.Close();
            }
        });
    }
}
