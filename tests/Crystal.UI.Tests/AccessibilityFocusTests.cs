using System.IO;
using Crystal.UI.Tests.Visual;
using Crystal.UI.Theming;
using System.Windows.Controls;
using System.Windows;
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
            // The ring excuse is per style block (round-8 F8-QA-03): a ring anywhere else in the
            // file does not cover this style. Styles whose TEMPLATE owns the ring (the ring lives
            // in the template, outside the style block) are named in TemplateRingExceptions below.
        // Styles whose template (not the style block) owns the focus ring: file:key, with the
        // reason each is excused here instead of in its block (round-8 F8-QA-03).
        var TemplateRingExceptions = new HashSet<string>(StringComparer.Ordinal)
        {
            "GridSplitter.xaml:Crystal.GridSplitter", // ring lives in the GridSplitter template (PART_FocusRing), outside the style block
        };

            foreach (Match m in _styleBlock.Matches(text))
            {
                var block = m.Value;
                if (!Has(block, "FocusVisualStyle=\"{x:Null}\"")
                    && !Has(block, "Property=\"FocusVisualStyle\" Value=\"{x:Null}\""))
                    continue;

                var tabbable = Has(block, "Property=\"IsTabStop\" Value=\"True\"")
                    || Has(block, "Property=\"Focusable\" Value=\"True\"");
                if (!tabbable)
                    continue;

                var key = _key.Match(block).Groups[1].Value;
                var ownRing = Has(block, "PART_FocusRing")
                    || Has(block, "IsKeyboardFocused")
                    || Has(block, "IsKeyboardFocusWithin")
                    || TemplateRingExceptions.Contains($"{Path.GetFileName(file)}:{(key.Length > 0 ? key : "(implicit)")}");
                if (ownRing)
                    continue;

                offenders.Add($"{Path.GetFileName(file)}: {(key.Length > 0 ? key : "(implicit)")}");
            }
        }

        Assert.True(offenders.Count == 0,
            "Tabbable styles hide the focus visual with no own focus ring:" +
            Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    // Icon-only buttons without text content: a screen reader takes the name only from
    // AutomationProperties.Name — it must be set on the element (or in its style). The candidates are
    // derived from the theme XAML: a button whose content is an icon (a PackIcon, a Path, or a
    // ButtonAssist leading/trailing icon) and no text.
    private static readonly Regex _buttonStart =
        new(@"<(Button|ToggleButton|RepeatButton)\b[^>]*>", RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex _styleRef =
        new(@"Style=""\{(?:Static|Dynamic)Resource\s+([^}]+)\}""", RegexOptions.Compiled);

    private static readonly Regex _targetTypeName =
        new(@"TargetType=""\{x:Type\s+(?:[^}\s:]+:)?([A-Za-z0-9_]+)\}""", RegexOptions.Compiled);

    private static readonly Regex _elementName =
        new(@"x:Name=""([^""]+)""", RegexOptions.Compiled);

    [Fact]
    public void Icon_only_buttons_have_automation_name()
    {
        var missing = new List<string>();

        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);

            var namedStyles = new HashSet<string>(StringComparer.Ordinal);
            foreach (Match style in _styleBlock.Matches(text))
            {
                if (!Has(style.Value, "AutomationProperties.Name"))
                    continue;

                var key = _key.Match(style.Value).Groups[1].Value;
                if (key.Length > 0)
                    namedStyles.Add(key);

                var target = _targetTypeName.Match(style.Value).Groups[1].Value;
                if (target.Length > 0)
                    namedStyles.Add("implicit:" + target);
            }

            foreach (Match m in _buttonStart.Matches(text))
            {
                var startTag = m.Value;
                var inner = "";
                if (!startTag.EndsWith("/>", StringComparison.Ordinal))
                {
                    var close = text.IndexOf("</" + m.Groups[1].Value + ">", m.Index + m.Length, StringComparison.Ordinal);
                    if (close < 0)
                        continue;

                    inner = text.Substring(m.Index + m.Length, close - (m.Index + m.Length));
                }

                var iconOnly = Has(startTag, "LeadingIcon=") || Has(startTag, "TrailingIcon=")
                    || Has(inner, "PackIcon") || Has(inner, "<Path");
                if (!iconOnly)
                    continue;

                // A button whose content is supplied by the consumer, or that carries text, is not icon-only.
                if (Has(inner, "Content=\"{TemplateBinding Content}\"")
                    || Has(startTag, "Content=\"{TemplateBinding"))
                    continue;
                if (!string.IsNullOrWhiteSpace(Regex.Replace(inner, "<[^>]*>", " ")))
                    continue;

                if (Has(startTag, "AutomationProperties.Name") || Has(inner, "AutomationProperties.Name"))
                    continue;

                var styleRef = _styleRef.Match(startTag).Groups[1].Value.Trim();
                if (styleRef.Length > 0 && namedStyles.Contains(styleRef))
                    continue;
                if (namedStyles.Contains("implicit:" + m.Groups[1].Value))
                    continue;

                var line = text.Substring(0, m.Index).Count(c => c == '\n') + 1;
                var name = _elementName.Match(startTag).Groups[1].Value;
                missing.Add($"{Path.GetFileName(file)}:{line} <{m.Groups[1].Value}> {(name.Length > 0 ? name : "(no x:Name)")}");
            }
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

    // Composites and hosts: keyboard focus belongs to their child elements, which carry
    // their own rings; tabbing into the container standalone is not a supported scenario
    // (round-7 F7-QA-02 follow-up — the list is the guard's whole exemption surface).
    private static readonly HashSet<string> _compositeExemptions = new(StringComparer.Ordinal)
    {
        "Crystal.UI.Controls.Badge", "Crystal.UI.Controls.Badged", "Crystal.UI.Controls.Banner",
        "Crystal.UI.Controls.Card", "Crystal.UI.Controls.CrystalDialog", "Crystal.UI.Controls.CrystalErrorDialog",
        "Crystal.UI.Controls.CrystalTabControl", "Crystal.UI.Controls.CrystalTreeView", "Crystal.UI.Controls.CrystalWindow",
        "Crystal.UI.Controls.CrystalWindowCommands", "Crystal.UI.Controls.CrystalWindowCommandsItem",
        "Crystal.UI.Controls.DialogHost", "Crystal.UI.Controls.DialogHostControl", "Crystal.UI.Controls.DialogHosts",
        "Crystal.UI.Controls.Divider", "Crystal.UI.Controls.DrawerHost", "Crystal.UI.Controls.ExpanderHeaderToggleButton",
        "Crystal.UI.Controls.ListSortDirectionIndicator", "Crystal.UI.Controls.Logo", "Crystal.UI.Controls.NavigationRail",
        "Crystal.UI.Controls.PackIcon", "Crystal.UI.Controls.PackIconContainer", "Crystal.UI.Controls.PopupBox",
        "Crystal.UI.Controls.ProgressControl", "Crystal.UI.Controls.SideNavigation", "Crystal.UI.Controls.SmartHint",
        "Crystal.UI.Controls.Snackbar", "Crystal.UI.Controls.SnackbarMessage", "Crystal.UI.Controls.Snackbars",
        "Crystal.UI.Controls.Tag",
    };

    /// <summary>Pins the focus-guard exemption surface (round-7 F7-QA-03): exempting a control from
    /// the built-style focus guard is a reviewed decision, so the set is asserted verbatim.</summary>
    [Fact]
    public void Composite_focus_exemptions_are_pinned()
    {
        var expected = new[]
        {
            "Crystal.UI.Controls.Badge",
            "Crystal.UI.Controls.Badged",
            "Crystal.UI.Controls.Banner",
            "Crystal.UI.Controls.Card",
            "Crystal.UI.Controls.CrystalDialog",
            "Crystal.UI.Controls.CrystalErrorDialog",
            "Crystal.UI.Controls.CrystalTabControl",
            "Crystal.UI.Controls.CrystalTreeView",
            "Crystal.UI.Controls.CrystalWindow",
            "Crystal.UI.Controls.CrystalWindowCommands",
            "Crystal.UI.Controls.CrystalWindowCommandsItem",
            "Crystal.UI.Controls.DialogHost",
            "Crystal.UI.Controls.DialogHostControl",
            "Crystal.UI.Controls.DialogHosts",
            "Crystal.UI.Controls.Divider",
            "Crystal.UI.Controls.DrawerHost",
            "Crystal.UI.Controls.ExpanderHeaderToggleButton",
            "Crystal.UI.Controls.ListSortDirectionIndicator",
            "Crystal.UI.Controls.Logo",
            "Crystal.UI.Controls.NavigationRail",
            "Crystal.UI.Controls.PackIcon",
            "Crystal.UI.Controls.PackIconContainer",
            "Crystal.UI.Controls.PopupBox",
            "Crystal.UI.Controls.ProgressControl",
            "Crystal.UI.Controls.SideNavigation",
            "Crystal.UI.Controls.SmartHint",
            "Crystal.UI.Controls.Snackbar",
            "Crystal.UI.Controls.SnackbarMessage",
            "Crystal.UI.Controls.Snackbars",
            "Crystal.UI.Controls.Tag"
        };
        Assert.Equal(
            expected.OrderBy(n => n, StringComparer.Ordinal).ToArray(),
            _compositeExemptions.OrderBy(n => n, StringComparer.Ordinal).ToArray());

        var assembly = typeof(Crystal.UI.Controls.CrystalWindow).Assembly;
        var missing = _compositeExemptions.Where(n => assembly.GetType(n) is null).ToArray();
        Assert.True(missing.Length == 0, "Composite exemptions that no longer exist: " + string.Join(", ", missing));
    }

    // Framework containers and display-only controls whose keyboard focus is rendered by their
    // items or content (a cell, an item, a header toggle, a menu highlight), or that draw no focus
    // ring in a stock WPF theme either. Exempting is a reviewed decision, pinned by the fact below.
    private static readonly HashSet<string> _bclDelegatingExemptions = new(StringComparer.Ordinal)
    {
        "System.Windows.Controls.ContextMenu", "System.Windows.Controls.DataGrid",
        "System.Windows.Controls.Expander", "System.Windows.Controls.ListView",
        "System.Windows.Controls.Menu", "System.Windows.Controls.MenuItem",
        "System.Windows.Controls.ProgressBar", "System.Windows.Controls.ScrollViewer",
        "System.Windows.Controls.TabControl", "System.Windows.Controls.ToolTip",
        "System.Windows.Controls.TreeView",
        "System.Windows.Controls.Primitives.ResizeGrip", "System.Windows.Controls.Primitives.ScrollBar",
    };

    /// <summary>Pins the BCL delegating exemptions (round-8 F8-QA-03 follow-through): the set is
    /// asserted verbatim and every name must still exist in PresentationFramework.</summary>
    [Fact]
    public void Bcl_delegating_focus_exemptions_are_pinned()
    {
        var expected = new[]
        {
            "System.Windows.Controls.ContextMenu",
            "System.Windows.Controls.DataGrid",
            "System.Windows.Controls.Expander",
            "System.Windows.Controls.ListView",
            "System.Windows.Controls.Menu",
            "System.Windows.Controls.MenuItem",
            "System.Windows.Controls.ProgressBar",
            "System.Windows.Controls.ScrollViewer",
            "System.Windows.Controls.TabControl",
            "System.Windows.Controls.ToolTip",
            "System.Windows.Controls.TreeView",
            "System.Windows.Controls.Primitives.ResizeGrip",
            "System.Windows.Controls.Primitives.ScrollBar"
        };
        Assert.Equal(
            expected.OrderBy(n => n, StringComparer.Ordinal).ToArray(),
            _bclDelegatingExemptions.OrderBy(n => n, StringComparer.Ordinal).ToArray());

        var assembly = typeof(System.Windows.Controls.Button).Assembly;
        var missing = _bclDelegatingExemptions.Where(n => assembly.GetType(n) is null).ToArray();
        Assert.True(missing.Length == 0, "BCL delegating exemptions that no longer exist: " + string.Join(", ", missing));
    }

    [Fact]
    public void Tabbable_controls_have_a_focus_visual_or_own_ring()
    {
        var offenders = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);


                var assembly = typeof(Crystal.UI.Controls.CrystalWindow).Assembly;
                foreach (var type in assembly.GetExportedTypes().OrderBy(t => t.FullName, StringComparer.Ordinal))
                {
                    if (!typeof(Control).IsAssignableFrom(type) || type.IsAbstract || type.ContainsGenericParameters)
                        continue;
                    if (_compositeExemptions.Contains(type.FullName!))
                        continue;
                    if (type.GetConstructor(Type.EmptyTypes) is null)
                        continue;

                    Control control;
                    try
                    {
                        control = (Control)Activator.CreateInstance(type)!;
                    }
                    catch (Exception ex)
                    {
                        offenders.Add(type.FullName + " (cannot create: " + ex.GetType().Name + ")");
                        continue;
                    }

                    if (!control.IsTabStop && !control.Focusable)
                        continue;

                    control.ApplyTemplate();
                    var style = theme[type] as Style ?? control.Style;
                    if (!HasFocusVisual(style) && !HasOwnRing(control, style))
                        offenders.Add(type.FullName!);
                }

                // BCL-typed controls this theme styles (round-8 F8-QA-03): the same check over
                // PresentationFramework types that actually have a Crystal theme style.
                foreach (var type in typeof(System.Windows.Controls.Button).Assembly.GetExportedTypes().OrderBy(t => t.FullName, StringComparer.Ordinal))
                {
                    if (!typeof(Control).IsAssignableFrom(type) || type.IsAbstract || type.ContainsGenericParameters)
                        continue;
                    if (type.GetConstructor(Type.EmptyTypes) is null)
                        continue;
                    if (theme[type] is null)
                        continue;
                    if (_bclDelegatingExemptions.Contains(type.FullName!))
                        continue;

                    Control bclControl;
                    try
                    {
                        bclControl = (Control)Activator.CreateInstance(type)!;
                    }
                    catch (Exception ex)
                    {
                        offenders.Add(type.FullName + " (cannot create: " + ex.GetType().Name + ")");
                        continue;
                    }

                    if (!bclControl.IsTabStop && !bclControl.Focusable)
                        continue;

                    bclControl.ApplyTemplate();
                    var bclStyle = theme[type] as Style ?? bclControl.Style;
                    if (!HasFocusVisual(bclStyle) && !HasOwnRing(bclControl, bclStyle))
                        offenders.Add(type.FullName!);
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(offenders.Count == 0,
            "Tabbable controls with no FocusVisualStyle and no own focus ring:" +
            Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    private static bool HasFocusVisual(Style? style)
    {
        // Effective value: within one style the last setter wins, and a derived style
        // overrides its base — scan derived-to-base, setters back-to-front, and let the
        // first FocusVisualStyle setter found decide (a later {x:Null} negates an earlier
        // visual in the same style; F9-DSGN-01).
        for (var current = style; current is not null; current = current.BasedOn)
        {
            var setters = current.Setters;
            for (var j = setters.Count - 1; j >= 0; j--)
            {
                if (setters[j] is Setter setter && setter.Property == FrameworkElement.FocusVisualStyleProperty)
                    return setter.Value is not null;
            }
        }

        return false;
    }

    private static ControlTemplate? GetStyleTemplate(Style? initialStyle)
    {
        for (var style = initialStyle; style is not null; style = style.BasedOn)
        {
            foreach (var setter in style.Setters)
            {
                if (setter is Setter s && s.Property == Control.TemplateProperty)
                    return s.Value as ControlTemplate;
            }
        }

        return null;
    }

    private static bool HasOwnRing(Control control, Style? style)
    {
        if (control.FindName("PART_FocusRing") is not null)
            return true;

        // FindName does not search template names, so walk the realized template tree.
        if (TreeContainsRingOrFocusTrigger(control))
            return true;

        // The effective template can come from the control itself or from the theme style;
        // check both, including their un-realized content.
        var templates = new[] { control.Template, GetStyleTemplate(style), GetStyleTemplate(control.Style) };
        foreach (var template in templates)
        {
            if (template is null)
                continue;

            foreach (var trigger in template.Triggers)
            {
                if (trigger is Trigger t && t.Property == UIElement.IsKeyboardFocusedProperty)
                    return true;
                if (trigger is MultiTrigger mt && mt.Conditions.Any(c => c.Property == UIElement.IsKeyboardFocusedProperty))
                    return true;
            }

            if (TreeContainsRingOrFocusTrigger(template.LoadContent()))
                return true;
        }

        return false;
    }
    private static bool TreeContainsRingOrFocusTrigger(DependencyObject? root)
    {
        if (root is null)
            return false;

        var pending = new Stack<DependencyObject>();
        pending.Push(root);
        var visited = 0;
        while (pending.Count > 0 && visited < 4096)
        {
            var current = pending.Pop();
            visited++;
            if (current is FrameworkElement element)
            {
                if (element.Name == "PART_FocusRing")
                    return true;

                for (var style = element.Style; style is not null; style = style.BasedOn)
                {
                    foreach (var trigger in style.Triggers)
                    {
                        if (trigger is Trigger t && t.Property == UIElement.IsKeyboardFocusedProperty)
                            return true;
                        if (trigger is DataTrigger dt && (dt.Binding is System.Windows.Data.Binding binding && binding.Path?.Path?.Contains("IsKeyboardFocused") == true))
                            return true;
                        if (trigger is MultiTrigger mt && mt.Conditions.Any(c => c.Property == UIElement.IsKeyboardFocusedProperty))
                            return true;
                    }
                }
            }

            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(current);
            for (var i = 0; i < count; i++)
                pending.Push(System.Windows.Media.VisualTreeHelper.GetChild(current, i));
        }

        return false;
    }
}
