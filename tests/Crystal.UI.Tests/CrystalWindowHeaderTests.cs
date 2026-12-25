using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls.Primitives;
using Crystal.UI.Controls;
using Crystal.UI.Localization;
using Crystal.UI.Theming;
using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// The header pin toggle: <c>ShowPinButton</c> is on by default and the toggle in the window template
/// is bound to <c>Window.Topmost</c>.
/// </summary>
public class CrystalWindowHeaderTests
{
    [Fact]
    public void ShowPinButton_is_on_by_default_and_can_be_hidden()
    {
        StaRunner.Run(() =>
        {
            var window = new CrystalWindow();
            try
            {
                Assert.True(window.ShowPinButton);

                window.ShowPinButton = false;
                Assert.False(window.ShowPinButton);

                Assert.False(window.Topmost);
                window.Topmost = true;
                Assert.True(window.Topmost);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void PinButton_in_the_template_toggles_Topmost_and_swaps_its_icon_and_tooltip()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            var window = new CrystalWindow();
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                window.ApplyTemplate();

                var toggle = window.Template?.FindName("PinButton", window) as ToggleButton;
                Assert.NotNull(toggle);

                Assert.Equal(Visibility.Visible, toggle!.Visibility);
                Assert.False(toggle.IsChecked ?? false);
                Assert.False(window.Topmost);
                Assert.Equal(CrystalStrings.WindowPinToolTip, toggle.ToolTip);
                Assert.Equal(PackIconKind.Pin, ButtonAssist.GetLeadingIcon(toggle));

                toggle.IsChecked = true;
                Assert.True(window.Topmost);
                Assert.Equal(CrystalStrings.WindowUnpinToolTip, toggle.ToolTip);
                Assert.Equal(PackIconKind.PinOff, ButtonAssist.GetLeadingIcon(toggle));

                toggle.IsChecked = false;
                Assert.False(window.Topmost);
                Assert.Equal(CrystalStrings.WindowPinToolTip, toggle.ToolTip);
                Assert.Equal(PackIconKind.Pin, ButtonAssist.GetLeadingIcon(toggle));

                window.ShowPinButton = false;
                Assert.Equal(Visibility.Collapsed, toggle.Visibility);
            }
            finally
            {
                window.Close();
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-11 F11-I18N-01 / round-12 F12-CMP-12: after a runtime culture switch the
    /// pin toggle's name is re-read from CrystalStrings at the next toggle (the XAML x:Static
    /// trigger values were resolved at template load). The tooltip is owned by the style
    /// trigger (no local write), so it refreshes on template re-apply, not on toggle.</summary>
    [Fact]
    public void PinButton_name_rereads_the_culture_on_toggle()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            var initialCulture = CultureInfo.CurrentUICulture;
            var window = new CrystalWindow();
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                window.ApplyTemplate();

                var toggle = window.Template?.FindName("PinButton", window) as ToggleButton;
                Assert.NotNull(toggle);
                Assert.Equal(CrystalStrings.WindowPinToolTip, AutomationProperties.GetName(toggle));

                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-DE");
                toggle!.IsChecked = true;

                Assert.True(window.Topmost);
                Assert.Equal(CrystalStrings.WindowUnpinToolTip, AutomationProperties.GetName(toggle));
            }
            finally
            {
                CultureInfo.CurrentUICulture = initialCulture;
                window.Close();
                ThemeManager.SetTheme(initial);
            }
        });
    }

}
