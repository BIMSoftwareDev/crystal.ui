using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Keyboard focus audit. A style must not hide the focus adorner
/// (<c>FocusVisualStyle={x:Null}</c>) on an element that stays in the tab order
/// (<c>Focusable</c> / <c>IsTabStop</c> = True) and does not draw focus itself
/// (PART_FocusRing + an IsKeyboardFocused / IsKeyboardFocusWithin trigger) — otherwise
/// keyboard focus is invisible. The exception is elements outside the tab order
/// (IsTabStop/Focusable = False) and internal hosts (DialogHost, DrawerHost, WindowCommands).
/// </summary>
public class AccessibilityFocusTests
{
    private static readonly Regex _styleBlock =
        new(@"<Style\b[^>]*>.*?</Style>", RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex _key = new(@"x:Key=""([^""]+)""", RegexOptions.Compiled);

    private static bool Has(string text, string value) => text.IndexOf(value, StringComparison.Ordinal) >= 0;

    [Fact]
    public void No_tabbable_style_hides_the_focus_visual_without_own_focus_ring()
    {
        var offenders = new List<string>();

        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            foreach (Match m in _styleBlock.Matches(text))
            {
                var block = m.Value;
                if (!Has(block, "FocusVisualStyle=\"{x:Null}\""))
                    continue;

                var tabbable = Has(block, "Property=\"IsTabStop\" Value=\"True\"")
                    || Has(block, "Property=\"Focusable\" Value=\"True\"");
                if (!tabbable)
                    continue;

                var ownRing = Has(block, "PART_FocusRing")
                    || Has(block, "IsKeyboardFocused")
                    || Has(block, "IsKeyboardFocusWithin");
                if (ownRing)
                    continue;

                var key = _key.Match(block).Groups[1].Value;
                offenders.Add($"{Path.GetFileName(file)}: {(key.Length > 0 ? key : "(implicit)")}");
            }
        }

        Assert.True(offenders.Count == 0,
            "Tabbable styles hide the focus visual with no own focus ring:" +
            Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    // Icon-only buttons without text content: a screen reader takes the name only from
    // AutomationProperties.Name — it must be set on the element (or in its style).
    private static readonly (string File, string Part)[] _iconButtons =
    {
        ("Actionbar.xaml", "PART_CloseButton"),
        ("ComboBox.Template.xaml", "PART_ClearButton"),
        ("ComboBox.Template.xaml", "PART_SearchClearButton"),
        ("DialogHost.Control.xaml", "PART_CloseButton"),
        ("DialogHost.Control.xaml", "PART_CopyTextButton"),
        ("PasswordBox.Template.xaml", "PART_ClearButton"),
        ("PasswordBox.Template.xaml", "PART_RevealButton"),
        ("Snackbar.Message.xaml", "PART_CloseButton"),
        ("Tab.Item.Template.xaml", "PART_CloseButton"),
        ("Tab.xaml", "PART_ScrollBackButton"),
        ("Tab.xaml", "PART_ScrollForwardButton"),
        ("Tab.xaml", "PART_AddTabButton"),
        ("TextBox.Template.xaml", "PART_ClearButton"),
        ("Window.xaml", "PinButton"),
        ("Window.xaml", "MinimizeButton"),
        ("Window.xaml", "MaximizeButton"),
        ("Window.xaml", "RestoreButton"),
        ("Window.xaml", "CloseButton"),
    };

    [Fact]
    public void Icon_only_buttons_have_automation_name()
    {
        var missing = new List<string>();

        foreach (var (file, part) in _iconButtons)
        {
            var path = Path.Combine(RepoPaths.ThemesDir, file);
            var lines = File.ReadAllLines(path);
            var start = Array.FindIndex(lines, l => Has(l, $"x:Name=\"{part}\""));
            if (start < 0)
            {
                missing.Add($"{file}: {part} (element not found)");
                continue;
            }

            var end = Math.Min(lines.Length, start + 30);
            var hasName = false;
            for (var i = start; i < end; i++)
            {
                if (Has(lines[i], "AutomationProperties.Name"))
                {
                    hasName = true;
                    break;
                }
            }
            if (!hasName)
                missing.Add($"{file}: {part}");
        }

        Assert.True(missing.Count == 0,
            "Icon-only buttons without AutomationProperties.Name:" +
            Environment.NewLine + string.Join(Environment.NewLine, missing));
    }

    private static readonly Regex _nameAttribute = new(
        @"AutomationProperties\.Name=""(?<value>[^""]*)""|Property=""AutomationProperties\.Name"" Value=""(?<value2>[^""]*)""",
        RegexOptions.Compiled);

    // A screen-reader name typed as an English literal in a theme is a name a Russian (or German,
    // or Japanese) user never hears translated. Every name must come from CrystalStrings
    // (x:Static loc:CrystalStrings.*) or from a control's own localized property (TemplateBinding).
    [Fact]
    public void Screen_reader_names_come_from_CrystalStrings_not_literals()
    {
        var offenders = new List<string>();

        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            foreach (Match m in _nameAttribute.Matches(text))
            {
                var value = m.Groups["value"].Success ? m.Groups["value"].Value : m.Groups["value2"].Value;
                if (value.StartsWith("{", StringComparison.Ordinal))
                    continue;

                var line = text.Substring(0, m.Index).Count(c => c == '\n') + 1;
                offenders.Add($"{Path.GetFileName(file)}:{line} = \"{value}\"");
            }
        }

        Assert.True(offenders.Count == 0,
            "AutomationProperties.Name literal in a theme (use x:Static loc:CrystalStrings.* instead):" +
            Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }
}
