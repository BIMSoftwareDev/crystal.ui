using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Round-20 F20-QA-04: CrystalWindow chrome renders - the caption buttons and the pin
/// toggle in both states - plus a focused-button render, none of which the scene or
/// content goldens reach (they render content hosts, never a window template).
/// Hover/pressed button states are deliberately not rendered: WPF offers no supported
/// offscreen way to set IsMouseOver/IsPressed, and a reflection-forced state would pin
/// an artifact of the forcing mechanism rather than the template.
/// </summary>
public class CrystalWindowChromeGoldenTests
{
    public static IEnumerable<object[]> ChromeCases => new[]
    {
        new object[] { "chrome-pin-hidden", false, false },
        new object[] { "chrome-pin-shown", true, true },
    };

    public static string[] CaseNames => ChromeCases
        .Select(c => (string)c[0]).Concat(new[] { "focused-button" }).ToArray();

    [Theory]
    [MemberData(nameof(ChromeCases))]
    public void Chrome_matches_baseline(string name, bool showPinButton, bool topmost)
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                var caption = new TextBlock { Text = "Chrome host" };
                var window = new CrystalWindow
                {
                    Content = caption,
                    Width = 800,
                    Height = 500,
                    ShowPinButton = showPinButton,
                    Topmost = topmost,
                };
                window.Show();
                window.Activate();
                try
                {
                    StaRunner.PumpUntil(() => caption.IsLoaded, "the chrome host content is loaded");
                    var bitmap = VisualTestHost.Render(window, 96);
                    png = VisualTestHost.EncodePng(bitmap);
                }
                finally
                {
                    window.Close();
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(VisualBaseline.FolderDir("chrome"), name, png!);
    }

    [Fact]
    public void Focused_button_matches_baseline()
    {
        byte[]? png = null;

        StaRunner.RunVisual(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
                var button = new Button { Content = "Focused button", Width = 180, Height = 36 };
                var panel = new Border
                {
                    Width = 420,
                    Height = 180,
                    Background = Brushes.White,
                    Child = button,
                };
                var window = new Window
                {
                    Content = panel,
                    Width = 800,
                    Height = 600,
                };
                window.Show();
                window.Activate();
                try
                {
                    StaRunner.PumpUntil(() => panel.IsLoaded && button.IsLoaded, "the panel content is loaded");
                    button.Focus();
                    StaRunner.PumpUntil(() => ReferenceEquals(Keyboard.FocusedElement, button), "the button takes focus");
                    var bitmap = VisualTestHost.Render(panel, 96);
                    png = VisualTestHost.EncodePng(bitmap);
                }
                finally
                {
                    window.Close();
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        VisualBaseline.AssertMatches(VisualBaseline.FolderDir("chrome"), "focused-button", png!);
    }
}
