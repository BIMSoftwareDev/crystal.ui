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

    private static void Pump()
    {
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, () => { });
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
            Pump();
            Assert.Equal("Custom", cancelButton.Content);

            control.CancelButtonContent = null;
            Pump();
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
        });
    }
}
