using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Crystal.UI.Controls;
using Crystal.UI.Localization;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-12 control facts: ProgressControl cancel-caption resolution and invalid-format
/// fallback (F12-CMP-13/F12-CMP-15), vertical Slider ticks (F12-CMP-11).
/// </summary>
public class Slice12BControlTests
{
    private static T Realize<T>(T control)
        where T : Control
    {
        VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
        var host = new Border { Width = 800, Height = 600, Child = control };
        host.Measure(new Size(800, 600));
        host.Arrange(new Rect(0, 0, 800, 600));
        control.ApplyTemplate();
        if (control.Template is null)
        {
            control.SetResourceReference(FrameworkElement.StyleProperty, "Crystal." + typeof(T).Name);
            control.ApplyTemplate();
        }

        host.UpdateLayout();
        return control;
    }

    [Fact]
    public void Cancel_caption_resolves_localized_default_and_explicit_content()
    {
        StaRunner.Run(() =>
        {
            var control = Realize(new ProgressControl { ShowCancelButton = true, Value = 10 });
            var cancelButton = control.Template?.FindName("PART_CancelButton", control) as Button;

            Assert.NotNull(cancelButton);
            Assert.Equal(CrystalStrings.ProgressCancel, cancelButton!.Content);

            control.CancelButtonContent = "Custom";
            StaRunner.PumpBackgroundPasses(1);
            Assert.Equal("Custom", cancelButton.Content);

            control.CancelButtonContent = null;
            StaRunner.PumpBackgroundPasses(1);
            Assert.Equal(CrystalStrings.ProgressCancel, cancelButton.Content);
        });
    }

    [Fact]
    public void Invalid_percentage_format_falls_back_instead_of_throwing()
    {
        StaRunner.Run(() =>
        {
            var control = Realize(new ProgressControl { ShowPercentage = true });

            control.PercentageStringFormat = "{1}";
            control.Value = 50;

            Assert.False(string.IsNullOrEmpty(control.DisplayPercentage?.ToString()));

            // Round-29 F29-CMP-02: a whitespace-only format takes the documented
            // null/empty fallback (the culture percent pattern P0), not a blank label.
            var previousCulture = System.Globalization.CultureInfo.CurrentCulture;
            try
            {
                System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
                control.PercentageStringFormat = " ";
                control.Value = 50;
                Assert.Equal("50%", control.DisplayPercentage?.ToString());
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentCulture = previousCulture;
            }
        });
    }

    [Fact]
    public void Vertical_slider_shows_vertical_ticks()
    {
        StaRunner.Run(() =>
        {
            var slider = Realize(new Slider
            {
                Orientation = Orientation.Vertical,
                TickPlacement = TickPlacement.BottomRight,
                TickFrequency = 10,
                Minimum = 0,
                Maximum = 100,
                Value = 40,
                Height = 200,
            });

            var tickBar = slider.Template?.FindName("PART_TickBar", slider) as TickBar;

            Assert.NotNull(tickBar);
            Assert.Equal(Visibility.Visible, tickBar!.Visibility);
            Assert.Equal("Right", tickBar.Placement.ToString());
            // Round-13 F13-CMP-04: TickBar has no Orientation property \u2014 Left/Right placement
            // is what makes it draw along the height, so the bar must stretch the track row.
            Assert.True(tickBar.ActualHeight > 100, $"vertical tick bar height={tickBar.ActualHeight}");
            Assert.Equal(6, tickBar.ActualWidth);
        });
    }

    [Fact]
    public void Slider_track_repeat_buttons_are_not_tabbable()
    {
        StaRunner.Run(() =>
        {
            var slider = Realize(new Slider { Minimum = 0, Maximum = 100, Value = 40 });

            var track = slider.Template?.FindName("PART_Track", slider) as Track;
            Assert.NotNull(track);
            Assert.NotNull(track!.IncreaseRepeatButton);
            Assert.NotNull(track.DecreaseRepeatButton);
            // Round-22 F22-A11Y-04: the transparent track parts carry the same explicit
            // non-tabbable setters as Crystal.RepeatButton.Transparent in ScrollBar.xaml,
            // so keyboard users land only on the Slider itself.
            Assert.False(track.IncreaseRepeatButton!.Focusable);
            Assert.False(track.IncreaseRepeatButton.IsTabStop);
            Assert.False(track.DecreaseRepeatButton!.Focusable);
            Assert.False(track.DecreaseRepeatButton.IsTabStop);
        });
    }

    [Fact]
    public void ScrollBar_track_repeat_buttons_are_not_tabbable_in_both_orientations()
    {
        StaRunner.Run(() =>
        {
            // Round-25 F25-A11Y-02: twin of the Slider fact above; both ScrollBar
            // templates style the track repeat buttons Crystal.RepeatButton.Transparent,
            // whose setters keep them out of the tab order in either orientation.
            foreach (var orientation in new[] { Orientation.Vertical, Orientation.Horizontal })
            {
                var scrollBar = Realize(new ScrollBar
                {
                    Orientation = orientation,
                    Minimum = 0,
                    Maximum = 100,
                    ViewportSize = 20,
                    Value = 40,
                    Width = 200,
                    Height = 200,
                });

                var track = scrollBar.Template?.FindName("PART_Track", scrollBar) as Track;
                Assert.NotNull(track);
                Assert.NotNull(track!.IncreaseRepeatButton);
                Assert.NotNull(track.DecreaseRepeatButton);
                Assert.False(track.IncreaseRepeatButton!.Focusable);
                Assert.False(track.IncreaseRepeatButton.IsTabStop);
                Assert.False(track.DecreaseRepeatButton!.Focusable);
                Assert.False(track.DecreaseRepeatButton.IsTabStop);
            }
        });
    }
    [Fact]
    public void Empty_DataGrid_announces_its_empty_text_across_a_tick_and_restores_it()
    {
        StaRunner.Run(() =>
        {
            var grid = new DataGrid();
            DataGridAssist.SetShowEmptyWhenNoItems(grid, true);
            Realize(grid);
            StaRunner.PumpBackgroundPasses(1);

            var scrollViewer = grid.Template?.FindName("PART_ScrollViewer", grid) as ScrollViewer;
            Assert.NotNull(scrollViewer);
            Assert.True(DataGridAssist.GetIsEmptyStateVisible(scrollViewer!));

            var emptyText = scrollViewer!.Template?.FindName("PART_EmptyText", scrollViewer!) as TextBlock;
            Assert.NotNull(emptyText);
            Assert.Equal(Visibility.Visible, emptyText!.Visibility);
            // The handler emptied the text on show; the Background-tick restore must have
            // landed by the time the dispatcher drains (round-13 F13-CMP-05/F13-A11Y-02).
            Assert.Equal(CrystalStrings.DataGridEmptyText, emptyText.Text);
        });
    }
}
