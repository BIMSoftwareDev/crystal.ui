using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Round-20 F20-DSGN-04 pin: C# dependency-property defaults that are literals bypass
/// the BaseRadius scale and the Motion tokens, and sat outside every XAML literal
/// inventory. The inventories below pin them exactly (file=value multisets, sorted):
/// a new literal default, a changed value or a removed site fails here until the
/// design accepts it consciously (resolve from the theme at template-apply time or
/// update these lists). Classification: corner radii are optical defaults like the
/// XAML inventory in CornerRadiusLiteralTests; the motion defaults 250 ms equals the
/// Motion.Slow token value and 200 ms the Motion.Normal value today, retuning a
/// token without touching these literals is a conscious pin update. The DrawerHost
/// static durations are pinned by field (300 ms open has no token; 250 ms close
/// equals Motion.Slow; 40 ms is the shadow fade). Pure filesystem/string checks,
/// any OS.
/// </summary>
public sealed class CSharpLiteralDefaultsTests
{
    [Fact]
    public void CornerRadius_dp_defaults_match_the_pinned_inventory()
    {
        var found = Scan(@"(PropertyMetadata|FrameworkPropertyMetadata)\(new CornerRadius\(([\d.]+)d?\)");
        found.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedCornerRadii, found);
    }

    [Fact]
    public void Motion_dp_defaults_match_the_pinned_inventory()
    {
        var found = Scan(@"PropertyMetadata\((new Duration\()?TimeSpan\.FromMilliseconds\((\d+)\)");
        found.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedMotionDefaults, found);

        // Round-27 F27-DSGN-01: the Crystal.Motion.* token values themselves are
        // pinned next to the DP defaults they claim to equal (200 ms Normal,
        // 250 ms Slow), so retuning a token is a conscious pin update here too.
        var metrics = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml"));
        var byName = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(metrics, "<Duration x:Key=\"Crystal\\.Motion\\.([A-Za-z]+)\">0:0:([\\d.]+)</Duration>"))
        {
            byName[match.Groups[1].Value] = NormalizeMs(match.Groups[2].Value, true);
        }
        Assert.Equal(6, byName.Count);
        Assert.Equal("80", byName["Instant"]);
        Assert.Equal("100", byName["Fast"]);
        Assert.Equal("200", byName["Normal"]);
        Assert.Equal("250", byName["Slow"]);
        Assert.Equal("800", byName["Long"]);
        Assert.Equal("2000", byName["ProgressIndeterminate"]);

        // Round-28 F28-DSGN-01: the Crystal.ToolTip.* timing tokens are pinned
        // against the ApplyDefaultServiceTimings parameter defaults (150/100/12000),
        // so retuning either source alone fails here instead of silently splitting
        // theme-driven tooltips from no-arg host-configured ones.
        var tooltipTimings = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(metrics, "<sys:Int32 x:Key=\"Crystal\\.ToolTip\\.(InitialShowDelay|BetweenShowDelay|ShowDuration)\">(\\d+)</sys:Int32>"))
        {
            tooltipTimings[match.Groups[1].Value] = match.Groups[2].Value;
        }

        Assert.Equal(3, tooltipTimings.Count);
        Assert.Equal("150", tooltipTimings["InitialShowDelay"]);
        Assert.Equal("100", tooltipTimings["BetweenShowDelay"]);
        Assert.Equal("12000", tooltipTimings["ShowDuration"]);
        var assist = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Crystal.UI", "Controls", "ToolTipAssist.Properties.cs"));
        var serviceDefaults = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(assist, "int (initialShowDelay|betweenShowDelay|showDuration) = (\\d+)"))
        {
            serviceDefaults[match.Groups[1].Value] = match.Groups[2].Value;
        }

        Assert.Equal(3, serviceDefaults.Count);
        Assert.Equal(tooltipTimings["InitialShowDelay"], serviceDefaults["initialShowDelay"]);
        Assert.Equal(tooltipTimings["BetweenShowDelay"], serviceDefaults["betweenShowDelay"]);
        Assert.Equal(tooltipTimings["ShowDuration"], serviceDefaults["showDuration"]);

        // Round-28 F28-DSGN-02: the easing tokens are pinned by element type and
        // EasingMode (count 5), so a curve retune cannot silently rename the feel
        // of every storyboard that consumes the token (end-state goldens cannot see it).
        var easings = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(metrics, "<(CubicEase|SineEase|QuadraticEase) x:Key=\"Crystal\\.Easing\\.([A-Za-z]+)\" EasingMode=\"([A-Za-z]+)\" po:Freeze=\"([A-Za-z]+)\""))
        {
            easings[match.Groups[2].Value] = match.Groups[1].Value + "/" + match.Groups[3].Value + "/" + match.Groups[4].Value;
        }

        Assert.Equal(5, easings.Count);
        Assert.Equal("CubicEase/EaseOut/True", easings["Standard"]);
        Assert.Equal("SineEase/EaseOut/True", easings["Decelerate"]);
        Assert.Equal("CubicEase/EaseIn/True", easings["Accelerate"]);
        Assert.Equal("CubicEase/EaseOut/True", easings["SmartHint"]);
        Assert.Equal("QuadraticEase/EaseOut/True", easings["Quadratic"]);
        // freezing inside the pattern above pins po:Freeze="True" on all five easings
        // (round-29 F29-DSGN-05): dropping the attribute stops the regex matching and
        // the count assert above fails.

        // Round-29 F29-DSGN-01/02/03/04: absolute token values pinned (existence,
        // alias equalities and generated docs are not value pins - a groupwise
        // retune that keeps Body=Button or a Spacing/Margin desync passed before).
        var doubles = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(metrics, "<sys:Double x:Key=\"Crystal[.]([^\"]+)\">([^<]+)</sys:Double>"))
        {
            doubles[match.Groups[1].Value] = match.Groups[2].Value;
        }

        var thicknesses = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(metrics, "<Thickness x:Key=\"Crystal[.]([^\"]+)\">([^<]+)</Thickness>"))
        {
            thicknesses[match.Groups[1].Value] = match.Groups[2].Value;
        }

        void Pin(string key, string expected) => Assert.Equal(expected, doubles[key]);
        void PinThickness(string key, string expected) => Assert.Equal(expected, thicknesses[key]);

        // FontSize (14), FontWeight heading alias pinned by member text below.
        Pin("FontSize.Caption", "12");
        Pin("FontSize.Body", "13");
        Pin("FontSize.Title", "15");
        Pin("FontSize.Heading", "20");
        Pin("FontSize.Button", "13");
        Pin("FontSize.Button.Sm", "13");
        Pin("FontSize.Button.Xs", "12");
        Pin("FontSize.Kbd", "11");
        Pin("FontSize.Badge", "11");
        Pin("FontSize.Micro", "9.5");
        Pin("FontSize.Xs", "11");
        Pin("FontSize.Small", "14");
        Pin("FontSize.Large", "16");
        Pin("FontSize.Display", "30");
        Assert.Contains("Crystal.FontWeight.Heading\" Member=\"FontWeights.SemiBold\"", metrics);
        var weights = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(metrics, "<FontWeight x:Key=\"Crystal.FontWeight.([A-Za-z]+)\">([^<]+)</FontWeight>"))
        {
            weights[match.Groups[1].Value] = match.Groups[2].Value;
        }

        Assert.Equal("400", weights["Normal"]);
        Assert.Equal("500", weights["Medium"]);
        Assert.Equal("600", weights["SemiBold"]);
        Assert.Equal("700", weights["Bold"]);
        var families = new Dictionary<string, string>();
        foreach (Match match in Regex.Matches(metrics, "<FontFamily x:Key=\"Crystal[.]([^\"]+)\">[^#]*#([^<]+)</FontFamily>"))
        {
            families[match.Groups[1].Value] = match.Groups[2].Value;
        }

        Assert.Equal("Inter", families["FontFamily.Sans"]);
        Assert.Equal("Comfortaa", families["FontFamily.Heading"]);
        Assert.Equal("Geist Mono", families["FontFamily.Mono"]);

        // Spacing / ControlHeight / Icon.Size scales and the Margin mirror.
        Pin("Spacing.Xs", "4");
        Pin("Spacing.Sm", "8");
        Pin("Spacing.Md", "12");
        Pin("Spacing.Lg", "16");
        Pin("Spacing.Xl", "24");
        Pin("Spacing.Xxl", "32");
        PinThickness("Margin.Xs", "4");
        PinThickness("Margin.Sm", "8");
        PinThickness("Margin.Md", "12");
        PinThickness("Margin.Lg", "16");
        PinThickness("Margin.Xl", "24");
        foreach (var step in new[] { "Xs", "Sm", "Md", "Lg", "Xl" })
        {
            Assert.Equal(doubles["Spacing." + step], thicknesses["Margin." + step]);
        }

        Pin("ControlHeight.Xs", "24");
        Pin("ControlHeight.Sm", "28");
        Pin("ControlHeight.Md", "32");
        Pin("ControlHeight.Lg", "36");
        Pin("Icon.Size", "16");
        Pin("Icon.Size.Sm", "14");
        Pin("Icon.Size.Xs", "12");
        Pin("Icon.Size.Xxs", "11");
        Pin("Icon.Size.Lg", "20");
        Pin("Icon.Size.Xl", "24");

        // Micro geometry/visibility tokens.
        PinThickness("BorderThickness", "1");
        PinThickness("FocusRing.Thickness", "2");
        Pin("Icon.StrokeThickness", "1.5");
        Pin("Icon.StrokeThickness.Thin", "1");
        Pin("Icon.StrokeThickness.Light", "1.35");
        Pin("Icon.StrokeThickness.Medium", "1.4");
        Pin("Icon.StrokeThickness.Strong", "1.6");
        Pin("Icon.StrokeThickness.Bold", "1.75");
        Pin("Icon.StrokeThickness.Heavy", "2");
        Pin("Opacity.Disabled", "0.5");

        // Singleton sizes.
        Pin("ToolTip.MaxWidth", "320");
        Pin("ToolTip.MaxWidth.Rich", "380");
        Pin("Window.HeaderHeight", "53");
        PinThickness("Window.HeaderPadding", "16,0,9,0");
        Pin("Window.LogoSize", "24");
        Pin("Menu.Popup.MinWidth", "168");
    }

    [Fact]
    public void DrawerHost_static_duration_defaults_match_the_pinned_values()
    {
        var text = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Crystal.UI", "Controls", "DrawerHost.cs"));
        Assert.Equal("300", FieldValue(text, "_defaultOpenTimeSpan"));
        Assert.Equal("250", FieldValue(text, "_defaultCloseTimeSpan"));
        Assert.Equal("40", FieldValue(text, "_shadowFadeTimeSpan"));
    }

    [Fact]
    public void Motion_literals_whole_src_census_matches_the_pinned_inventory()
    {
        // Round-21 F21-DSGN-01: classified whole-src census of every numeric
        // TimeSpan.FromMilliseconds/FromSeconds literal. Kinds by file: DP-defaults
        // (ProgressBarAssist, Snackbar.Animation and the DrawerHost static fields;
        // Expander motion is XAML-token driven with no code DP-default),
        // token-fallbacks (Actionbar, ToolTipAssist, TreeItemsCollapseDecorator,
        // PopupBox.Placement), feedback-timers (CrystalDialogBase,
        // DialogHostControlBase.Template) and queue-timers (SnackbarMessageQueue*).
        // A new numeric literal anywhere fails here until it is classified above.
        // Round-22 F22-DSGN-01 expression-shaped kinds join the same census:
        // TimeSpan ctor DP defaults (ShadowAssist 180), bare-double SpinDuration
        // defaults in seconds (PackIcon/PackIconContainer 1.0 = 1000 ms) and the
        // ToolTipAssist Math.Max close floor (60 ms) and the SnackbarHelper milliseconds clamp (0).
        // Round-23 F23-DSGN-02 derived-pacing kinds join the same census: the PopupBox
        // per-index stagger (index * 20) and deferred-end offset (deferredStart + 200.0),
        // the DrawerHost reversal ratio floor (Math.Max(0.25d, ...) inside FromTicks)
        // and the ToolTipAssist close-scale factor (TotalMilliseconds * 0.7).
        // Round-24 F24-DSGN-01 semantic retry intervals join the same census:
        // bare-integer Task.Delay(20) clipboard retry (round-26 F26-DSGN-01: the
        // single ClipboardCopy policy site is the only Task.Delay(20) site since
        // the dialog path delegated to it in F26-CMP-02; the Thread.Sleep kind
        // below is retained as a zero-site forward guard).
        var root = Path.Combine(RepoRoot(), "src", "Crystal.UI");
        var found = new List<string>();
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            var normalized = file.Replace('\\', '/');
            if (normalized.Contains("/obj/") || normalized.Contains("/bin/"))
                continue;

            var text = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(text, @"TimeSpan\.FromMilliseconds\((\d+(?:\.\d+)?)\)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"TimeSpan\.FromSeconds\((\d+(?:\.\d+)?)\)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, true));
            }
            foreach (Match match in Regex.Matches(text, @"new TimeSpan\(0,\s*0,\s*0,\s*0,\s*(\d+(?:\.\d+)?)\)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"TimeSpan\.FromMilliseconds\(Math\.Max\((\d+(?:\.\d+)?),"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"SpinDurationProperty\s*=[\s\S]{0,300}?FrameworkPropertyMetadata\(\s*(\d+(?:\.\d+)?)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, true));
            }
            foreach (Match match in Regex.Matches(text, @"index\s*\*\s*(\d+(?:\.\d+)?)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"deferredStart\s*\+\s*(\d+(?:\.\d+)?)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"FromTicks\([\s\S]{0,80}?Math\.Max\((\d+(?:\.\d+)?)d?,"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"TotalMilliseconds\s*\*\s*(\d+(?:\.\d+)?)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"Task\.Delay\((\d+)\)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
            foreach (Match match in Regex.Matches(text, @"Thread\.Sleep\((\d+)\)"))
            {
                found.Add(Path.GetFileName(file) + "=" + NormalizeMs(match.Groups[1].Value, false));
            }
        }

        found.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedMotionLiterals, found);

    }

    private static string NormalizeMs(string value, bool seconds)
    {
        var ms = double.Parse(value, System.Globalization.CultureInfo.InvariantCulture) * (seconds ? 1000.0 : 1.0);
        return ms.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
    }

    [Fact]
    public void UniformCornerRadius_double_defaults_match_the_pinned_inventory()
    {
        // Round-21 F21-DSGN-02: the double-typed UniformCornerRadius population
        // (validators landed in round-21 slice 21-B) pinned exactly. Classification:
        // 12.0 literal optical exemptions (ButtonAssist matches no BaseRadius scale
        // step at the default base 6 and is consciously pinned here; the two dialog
        // surfaces use the same 12), 8.4 consts coinciding with Crystal.Radius.Xl at
        // base radius 6 (a retune must update them together), 0 unset-sync defaults,
        // double.NaN documented unset sentinels (Tag, ExpanderAssist), and
        // token-linked fields resolved from CrystalTheme.DefaultBaseRadius.
        var found = Scan(@"(?:DialogContentUniformCornerRadius|PopupUniformCornerRadius|UniformCornerRadius)Property\s*=[\s\S]{0,300}?PropertyMetadata\(\s*([^,)\s]+)");
        found.Sort(StringComparer.Ordinal);
        Assert.Equal(ExpectedUniformDefaults, found);

        AssertConst("Card.cs", "_defaultUniformCornerRadius", "8.4");
        AssertConst("DataGridAssist.cs", "_uniformCornerRadiusDefault", "8.4");
        AssertConst("Actionbar.cs", "DefaultUniformCornerRadius", "8.4");
        AssertContains("CrystalWindow.Properties.cs", "_uniformCornerRadiusDefault = CrystalTheme.DefaultBaseRadius");
        AssertContains("CrystalDialogBase.Properties.cs", "_uniformCornerRadiusDefault = CrystalTheme.DefaultBaseRadius");
        AssertContains("ButtonAssist.cs", "_defaultCornerRadius = new(CrystalTheme.DefaultBaseRadius)");
        AssertContains("Tag.cs", "_defaultCornerRadius = new(CrystalTheme.DefaultBaseRadius * 0.8)");
    }

    private static void AssertConst(string fileName, string field, string expected)
    {
        var text = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Crystal.UI", "Controls", fileName));
        var match = Regex.Match(text, Regex.Escape(field) + @"\s*=\s*([\d.]+)");
        Assert.True(match.Success, field + " declaration not found in " + fileName);
        Assert.Equal(expected, match.Groups[1].Value);
    }

    private static void AssertContains(string fileName, string expected)
    {
        var text = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Crystal.UI", "Controls", fileName));
        Assert.Contains(expected, text);
    }

    private static string FieldValue(string text, string field)
    {
        var match = Regex.Match(text, Regex.Escape(field) + @"\s*=\s*TimeSpan\.FromMilliseconds\((\d+)\)");
        Assert.True(match.Success, field + " declaration not found");
        return match.Groups[1].Value;
    }

    private static List<string> Scan(string pattern)
    {
        var root = Path.Combine(RepoRoot(), "src", "Crystal.UI");
        var found = new List<string>();
        foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            var normalized = file.Replace('\\', '/');
            if (normalized.Contains("/obj/") || normalized.Contains("/bin/"))
                continue;

            var text = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(text, pattern))
            {
                var value = match.Groups[match.Groups.Count - 1].Value;
                found.Add(Path.GetFileName(file) + "=" + value);
            }
        }

        return found;
    }

    private static readonly string[] ExpectedCornerRadii =
    [
        "Badge.Appearance.cs=9",
        "Badge.State.cs=9",
        "Badge.State.cs=9",
        "CheckBoxAssist.Properties.cs=4.0",
        "ComboBoxAssist.Chrome.cs=6.0",
        "PackIconContainer.Properties.cs=6.0",
        "ProgressBarAssist.cs=3",
        "ProgressBarAssist.cs=3",
        "RadioButtonAssist.Indicator.cs=8.0",
        "ScrollBarAssist.cs=4",
        "SideNavigation.cs=8",
        "Snackbar.Appearance.cs=8",
        "TextBoxAssist.Properties.cs=0.0",
        "TextBoxAssist.Properties.cs=6.0",
    ];

    private static readonly string[] ExpectedMotionDefaults =
    [
        "ProgressBarAssist.cs=200",
        "Snackbar.Animation.cs=250",
        "Snackbar.Animation.cs=250",
    ];

    private static readonly string[] ExpectedMotionLiterals =
    {
        "Actionbar.cs=150",
        "Actionbar.cs=220",
        "ClipboardCopy.cs=20",
        "CrystalDialogBase.cs=1500",
        "DialogHostControlBase.Template.cs=1500",
        "DrawerHost.Animation.cs=0.25",
        "DrawerHost.Animation.cs=0.25",
        "DrawerHost.Animation.cs=0.25",
        "DrawerHost.Animation.cs=0.25",
        "DrawerHost.cs=250",
        "DrawerHost.cs=300",
        "DrawerHost.cs=40",
        "PackIcon.Spin.cs=1000",
        "PackIconContainer.Properties.cs=1000",
        "PopupBox.Placement.cs=20",
        "PopupBox.Placement.cs=200",
        "PopupBox.Placement.cs=200",
        "ProgressBarAssist.cs=200",
        "ShadowAssist.cs=180",
        "Snackbar.Animation.cs=250",
        "Snackbar.Animation.cs=250",
        "SnackbarHelper.cs=0",
        "SnackbarMessageQueue.Processing.cs=2000",
        "SnackbarMessageQueue.cs=1000",
        "SnackbarMessageQueue.cs=3500",
        "SnackbarMessageQueue.cs=50",
        "ToolTipAssist.Resolution.cs=0.7",
        "ToolTipAssist.Resolution.cs=60",
        "ToolTipAssist.cs=150",
        "ToolTipAssist.cs=200",
        "TreeItemsCollapseDecorator.cs=110",
        "TreeItemsCollapseDecorator.cs=140",
        "TreeItemsCollapseDecorator.cs=140",
        "TreeItemsCollapseDecorator.cs=160",
    };

    private static readonly string[] ExpectedUniformDefaults =
    {
        "Actionbar.Properties.cs=DefaultUniformCornerRadius",
        "ButtonAssist.cs=12.0",
        "Card.cs=_defaultUniformCornerRadius",
        "CrystalDialogBase.Properties.cs=_uniformCornerRadiusDefault",
        "CrystalWindow.Properties.cs=_uniformCornerRadiusDefault",
        "DataGridAssist.Properties.cs=_uniformCornerRadiusDefault",
        "DialogHost.Properties.cs=12.0",
        "DialogHostControlBase.Properties.cs=12.0",
        "ExpanderAssist.Properties.cs=double.NaN",
        "GroupBoxAssist.Properties.cs=0.0",
        "ListViewAssist.cs=0.0",
        "PopupBox.Properties.cs=0d",
        "Tag.Properties.cs=double.NaN",
    };

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "templates", "crystal-revit-plugin")) &&
                File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory}");
    }
}
