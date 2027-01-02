using System.Collections;
using System.IO;
using System.Reflection;
using System.Xml.Linq;
using Crystal.UI.Tests.Visual;
using Crystal.UI.Theming;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows;
using Crystal.UI.Controls;
using Crystal.UI.Converters;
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
    private static readonly XNamespace _xamlNs = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml");

    private static readonly Regex _styleBlock =
        new(@"<Style\b[^>]*>.*?</Style>", RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex _key = new(@"x:Key=""([^""]+)""", RegexOptions.Compiled);

    private static bool Has(string text, string value) => text.IndexOf(value, StringComparison.Ordinal) >= 0;

    [Fact]
    public void Input_helper_text_string_propagates_to_automation_help_text()
    {
        StaRunner.Run(() =>
        {
            // Round-26 F26-A11Y-02: string helper text becomes the focused element's
            // HelpText description (like CheckBox/RadioButton); element content does not.
            VisualTestHost.UseTheme(new CrystalTheme(CrystalThemeVariant.Light, includeControls: true));
            var textBox = new TextBox();
            textBox.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.TextBox.Outline");
            TextBoxAssist.SetHelperText(textBox, "Your name, as on the card");
            var host = new Border { Width = 400, Height = 200, Child = textBox };
            host.Measure(new Size(400, 200));
            host.Arrange(new Rect(0, 0, 400, 200));
            textBox.ApplyTemplate();

            Assert.Equal("Your name, as on the card", AutomationProperties.GetHelpText(textBox));

            TextBoxAssist.SetHelperText(textBox, new Border());
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(textBox)),
                $"element helper content must not leak a type name into HelpText, got '{AutomationProperties.GetHelpText(textBox)}'");
            // Round-27 F27-CMP-03: a whitespace-only helper carries no description,
            // exactly like the string-family assists (CheckBox/RadioButton).
            TextBoxAssist.SetHelperText(textBox, " ");
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(textBox)),
                $"whitespace-only helper text must not become a HelpText description, got '{AutomationProperties.GetHelpText(textBox)}'");

            // Round-27 F27-A11Y-02: the same realized pin for the other two new setters.
            // PasswordBox borrows TextBoxAssist.HelperText but is a different control and
            // style; ComboBox uses its own ComboBoxAssist.HelperText DP.
            var passwordBox = new PasswordBox();
            passwordBox.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.PasswordBox.Outline");
            TextBoxAssist.SetHelperText(passwordBox, "Eight or more characters");
            var passwordHost = new Border { Width = 400, Height = 200, Child = passwordBox };
            passwordHost.Measure(new Size(400, 200));
            passwordHost.Arrange(new Rect(0, 0, 400, 200));
            passwordBox.ApplyTemplate();
            Assert.Equal("Eight or more characters", AutomationProperties.GetHelpText(passwordBox));
            TextBoxAssist.SetHelperText(passwordBox, new Border());
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(passwordBox)),
                $"element helper content must not leak a type name into PasswordBox HelpText, got '{AutomationProperties.GetHelpText(passwordBox)}'");
            // Round-29 F29-A11Y-03: the whitespace sub-case is realized-pinned here too,
            // not only through the shared converter's TextBox template path.
            TextBoxAssist.SetHelperText(passwordBox, " ");
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(passwordBox)),
                $"whitespace-only helper text must not become a PasswordBox HelpText description, got '{AutomationProperties.GetHelpText(passwordBox)}'");

            var comboBox = new ComboBox();
            comboBox.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.ComboBox.Outline");
            ComboBoxAssist.SetHelperText(comboBox, "Pick a project");
            var comboHost = new Border { Width = 400, Height = 200, Child = comboBox };
            comboHost.Measure(new Size(400, 200));
            comboHost.Arrange(new Rect(0, 0, 400, 200));
            comboBox.ApplyTemplate();
            Assert.Equal("Pick a project", AutomationProperties.GetHelpText(comboBox));
            ComboBoxAssist.SetHelperText(comboBox, new Border());
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(comboBox)),
                $"element helper content must not leak a type name into ComboBox HelpText, got '{AutomationProperties.GetHelpText(comboBox)}'");
            ComboBoxAssist.SetHelperText(comboBox, " ");
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(comboBox)),
                $"whitespace-only helper text must not become a ComboBox HelpText description, got '{AutomationProperties.GetHelpText(comboBox)}'");

            // Round-28 F28-A11Y-02 / round-29 F29-A11Y-01: the check/radio setters bind
            // the string assists directly (no converter, no DP coerce) - each assist DP
            // registers a changed callback that stores null for a whitespace-only string
            // (CheckBoxAssist.Content / RadioButtonAssist.Content), so whitespace-only
            // helper text carries no description there either. The converter route and a
            // coerce callback were both tried and reverted in round 28 (they flagged PATCH
            // theme-key value changes); the templates stay unchanged on purpose.
            var checkBox = new CheckBox();
            checkBox.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.CheckBox");
            CheckBoxAssist.SetHelperText(checkBox, "Agree to continue");
            var checkHost = new Border { Width = 400, Height = 200, Child = checkBox };
            checkHost.Measure(new Size(400, 200));
            checkHost.Arrange(new Rect(0, 0, 400, 200));
            checkBox.ApplyTemplate();
            Assert.Equal("Agree to continue", AutomationProperties.GetHelpText(checkBox));
            CheckBoxAssist.SetHelperText(checkBox, " ");
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(checkBox)),
                $"whitespace-only helper text must not become a CheckBox HelpText description, got '{AutomationProperties.GetHelpText(checkBox)}'");
            // Round-29 F29-A11Y-01: the bound path normalizes the same way (the changed
            // callback stores null when the binding pushes a whitespace-only string).
            checkBox.SetBinding(CheckBoxAssist.HelperTextProperty,
                new System.Windows.Data.Binding("Text") { Source = new { Text = " " } });
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(checkBox)),
                $"bound whitespace-only helper text must not become a CheckBox HelpText description, got '{AutomationProperties.GetHelpText(checkBox)}'");

            var radioButton = new RadioButton();
            radioButton.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.RadioButton");
            RadioButtonAssist.SetHelperText(radioButton, "Pick this one");
            var radioHost = new Border { Width = 400, Height = 200, Child = radioButton };
            radioHost.Measure(new Size(400, 200));
            radioHost.Arrange(new Rect(0, 0, 400, 200));
            radioButton.ApplyTemplate();
            Assert.Equal("Pick this one", AutomationProperties.GetHelpText(radioButton));
            RadioButtonAssist.SetHelperText(radioButton, " ");
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(radioButton)),
                $"whitespace-only helper text must not become a RadioButton HelpText description, got '{AutomationProperties.GetHelpText(radioButton)}'");

            var cardRadioButton = new RadioButton();
            cardRadioButton.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.CardRadioButton");
            RadioButtonAssist.SetHelperText(cardRadioButton, "Pick the card");
            var cardRadioHost = new Border { Width = 400, Height = 200, Child = cardRadioButton };
            cardRadioHost.Measure(new Size(400, 200));
            cardRadioHost.Arrange(new Rect(0, 0, 400, 200));
            cardRadioButton.ApplyTemplate();
            Assert.Equal("Pick the card", AutomationProperties.GetHelpText(cardRadioButton));
            RadioButtonAssist.SetHelperText(cardRadioButton, " ");
            Assert.True(string.IsNullOrEmpty(AutomationProperties.GetHelpText(cardRadioButton)),
                $"whitespace-only helper text must not become a CardRadioButton HelpText description, got '{AutomationProperties.GetHelpText(cardRadioButton)}'");
        });
    }

    [Fact]
    public void Whitespace_only_text_collapses_in_object_visibility_converter()
    {
        var converter = ObjectNotNullOrEmptyToVisibilityConverter.Instance;
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        // Round-27 F27-CMP-03: whitespace-only slots collapse like the empty string on
        // the visual side too, matching the string-family helper visibility.
        Assert.Equal(Visibility.Collapsed, converter.Convert(" ", typeof(Visibility), null, culture));
        Assert.Equal(Visibility.Collapsed, converter.Convert("", typeof(Visibility), null, culture));
        Assert.Equal(Visibility.Collapsed, converter.Convert(null, typeof(Visibility), null, culture));
        Assert.Equal(Visibility.Visible, converter.Convert(" x ", typeof(Visibility), null, culture));
        Assert.Equal(Visibility.Visible, converter.Convert(new object(), typeof(Visibility), null, culture));
        // Round-28 F28-CMP-01: the shipped text-visibility converter collapses
        // whitespace-only text too, so the visibility family agrees on one input class.
        var textVisibility = new TextVisibilityConverter();
        Assert.Equal(Visibility.Collapsed, textVisibility.Convert(" ", typeof(Visibility), null, culture));
        Assert.Equal(Visibility.Collapsed, textVisibility.Convert("", typeof(Visibility), null, culture));
        Assert.Equal(Visibility.Collapsed, textVisibility.Convert(null, typeof(Visibility), null, culture));
        Assert.Equal(Visibility.Visible, textVisibility.Convert(" x ", typeof(Visibility), null, culture));
    }

    [Fact]
    public void Whitespace_only_description_and_counter_disable_their_presenters()
    {
        StaRunner.RunVisual(() =>
        {
            // Round-28 F28-CMP-03: whitespace-only Description/Counter strings count
            // as absent on all four Has* derivations, like the empty string.
            var groupBox = new GroupBox();
            GroupBoxAssist.SetDescription(groupBox, " ");
            Assert.False(GroupBoxAssist.GetHasDescription(groupBox));
            GroupBoxAssist.SetDescription(groupBox, "Details");
            Assert.True(GroupBoxAssist.GetHasDescription(groupBox));

            var expander = new Expander();
            ExpanderAssist.SetDescription(expander, " ");
            Assert.False(ExpanderAssist.GetHasDescription(expander));

            var tabItem = new TabItem();
            TabItemAssist.SetCounter(tabItem, " ");
            Assert.False(TabItemAssist.GetHasCounter(tabItem));
            TabItemAssist.SetCounter(tabItem, "3");
            Assert.True(TabItemAssist.GetHasCounter(tabItem));

            var treeItem = new TreeViewItem();
            TreeViewItemAssist.SetCounter(treeItem, " ");
            Assert.False(TreeViewItemAssist.GetHasCounter(treeItem));
            TreeViewItemAssist.SetCounter(treeItem, "3");
            Assert.True(TreeViewItemAssist.GetHasCounter(treeItem));
        });
    }

    [Fact]
    public void No_tabbable_style_hides_the_focus_visual_without_own_focus_ring()
    {
        // Structural guard (F9-QA-03): the themes are parsed as XML instead of substring-matched.
        // Each style's BasedOn chain is resolved, tabbability follows the effective setters with
        // WPF type defaults as the fallback, and a template ring excuses a style only when a
        // trigger drives the named PART_FocusRing element from IsKeyboardFocused /
        // IsKeyboardFocusWithin. TemplateRingExceptions name styles whose ring is driven in a
        // template shape this guard does not model; every entry must match an evaluated style.
        var xamlNs = XNamespace.Get("http://schemas.microsoft.com/winfx/2006/xaml");
        var documents = new List<(string Path, XDocument Document)>();
        var byKey = new Dictionary<string, XElement>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories)
                     .OrderBy(p => p, StringComparer.Ordinal))
        {
            var document = XDocument.Load(file);
            documents.Add((file, document));
            foreach (var element in document.Descendants())
            {
                var key = XamlKey(element);
                if (key is not null && !byKey.ContainsKey(key))
                {
                    byKey[key] = element;
                }
            }
        }

        string? XamlKey(XElement element) => (string?)element.Attribute(xamlNs + "Key");

        string? TargetLocalName(XElement style)
        {
            var raw = (string?)style.Attribute("TargetType");
            if (raw is null)
            {
                return null;
            }

            var value = raw.Trim();
            if (value.StartsWith("{x:Type ", StringComparison.Ordinal))
            {
                value = value.Substring("{x:Type ".Length).TrimEnd('}').Trim();
            }

            var colon = value.LastIndexOf(':');
            if (colon >= 0)
            {
                value = value.Substring(colon + 1);
            }

            return value.Length == 0 ? null : value;
        }

        (bool Found, string? Value) EffectiveSetter(List<XElement> chain, string property)
        {
            foreach (var style in chain)
            {
                var setters = style.Elements()
                    .Where(e => e.Name.LocalName == "Setter" && (string?)e.Attribute("Property") == property)
                    .ToList();
                if (setters.Count > 0)
                {
                    return (true, (string?)setters[setters.Count - 1].Attribute("Value"));
                }
            }

            return (false, null);
        }

        bool? EffectiveBool(List<XElement> chain, string property)
        {
            var (found, value) = EffectiveSetter(chain, property);
            return found && value is not null && bool.TryParse(value, out var parsed) ? parsed : null;
        }

        bool HidesFocusVisual(List<XElement> chain)
        {
            var (found, value) = EffectiveSetter(chain, "FocusVisualStyle");
            return found && value == "{x:Null}";
        }

        var typeCache = new Dictionary<string, Type?>(StringComparer.Ordinal);

        Type? ResolveType(string name)
        {
            if (typeCache.TryGetValue(name, out var cached))
            {
                return cached;
            }

            Type? found = null;
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (System.Reflection.ReflectionTypeLoadException ex)
                {
                    types = ex.Types.Where(t => t is not null).ToArray()!;
                }

                foreach (var type in types)
                {
                    if (type.Name == name && type.Namespace is not null
                        && (type.Namespace.StartsWith("System.Windows", StringComparison.Ordinal)
                            || type.Namespace.StartsWith("Crystal.UI", StringComparison.Ordinal)))
                    {
                        found = type;
                        break;
                    }
                }

                if (found is not null)
                {
                    break;
                }
            }

            typeCache[name] = found;
            return found;
        }

        bool TabbableByDefault(string? target)
        {
            if (target is null)
            {
                return true;
            }

            var type = ResolveType(target);
            if (type is null)
            {
                return true;
            }

            if (!typeof(Control).IsAssignableFrom(type))
            {
                return false;
            }

            return type.FullName is not ("System.Windows.Controls.ScrollBar"
                or "System.Windows.Controls.ScrollViewer"
                or "System.Windows.Controls.Primitives.Thumb"
                or "System.Windows.Controls.ItemsControl");
        }

        bool IsTabbable(List<XElement> chain, string? target)
        {
            if (EffectiveBool(chain, "Focusable") == false)
            {
                return false;
            }

            var tabStop = EffectiveBool(chain, "IsTabStop");
            if (tabStop == true)
            {
                return true;
            }

            if (tabStop == false)
            {
                return false;
            }

            return TabbableByDefault(target);
        }

        List<XElement> ChainFor(XElement style, Dictionary<string, XElement> implicitByTarget)
        {
            var result = new List<XElement>();
            var seen = new HashSet<XElement>();
            var current = style;
            while (current is not null && seen.Add(current))
            {
                result.Add(current);
                XElement? next = null;
                var basedOn = (string?)current.Attribute("BasedOn");
                if (basedOn is not null)
                {
                    var token = basedOn.Trim().Trim('{', '}').Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    var key = token.Length > 0 ? token[token.Length - 1] : null;
                    if (key is not null && byKey.TryGetValue(key, out var found))
                    {
                        next = found;
                    }
                }
                else if (ReferenceEquals(current, style))
                {
                    var target = TargetLocalName(style);
                    if (target is not null && implicitByTarget.TryGetValue(target, out var implicitStyle)
                        && !ReferenceEquals(implicitStyle, style))
                    {
                        next = implicitStyle;
                    }
                }

                current = next;
            }

            return result;
        }

        XElement? FindTemplate(XElement style)
        {
            var propertyElement = style.Elements()
                .FirstOrDefault(e => e.Name.LocalName.EndsWith(".Template", StringComparison.Ordinal));
            if (propertyElement is not null)
            {
                var direct = propertyElement.Elements().FirstOrDefault(e => e.Name.LocalName == "ControlTemplate");
                if (direct is not null)
                {
                    return direct;
                }
            }

            foreach (var setter in style.Elements().Where(e => e.Name.LocalName == "Setter" && (string?)e.Attribute("Property") == "Template"))
            {
                var valueAttr = (string?)setter.Attribute("Value");
                if (valueAttr is not null)
                {
                    var token = valueAttr.Trim().Trim('{', '}').Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    var key = token.Length > 0 ? token[token.Length - 1] : null;
                    if (key is not null && byKey.TryGetValue(key, out var resolved) && resolved.Name.LocalName == "ControlTemplate")
                    {
                        return resolved;
                    }

                    continue;
                }

                var nested = setter.Descendants().FirstOrDefault(e => e.Name.LocalName == "ControlTemplate");
                if (nested is not null)
                {
                    return nested;
                }
            }

            return null;
        }


        bool HasOwnRing(List<XElement> chain)
        {
            var effectiveTemplateEvaluated = false;
            foreach (var style in chain)
            {
                var template = FindTemplate(style);
                if (template is null)
                {
                    continue;
                }

                // Only the first template in the chain is effective: a ring in a base template
                // does not excuse a derived style whose own template dropped it.
                if (effectiveTemplateEvaluated)
                {
                    break;
                }

                effectiveTemplateEvaluated = true;

                var namedElements = new HashSet<string>(
                    template.Descendants()
                        .Select(e => (string?)e.Attribute(xamlNs + "Name"))
                        .OfType<string>(),
                    StringComparer.Ordinal);

                var container = template.Elements().FirstOrDefault(e => e.Name.LocalName == "ControlTemplate.Triggers");
                if (container is not null)
                {
                    foreach (var trigger in container.Elements())
                    {
                        if (!ConditionShowsKeyboardFocus(trigger))
                        {
                            continue;
                        }

                        if (RingSetter(trigger, "PART_FocusRing", template, style))
                        {
                            return true;
                        }

                        // A focus trigger that restyles a named template element (the DataGrid
                        // cell border, for example) is the element drawing its own focus state.
                        foreach (var setter in SettersOf(trigger))
                        {
                            var target = (string?)setter.Attribute("TargetName");
                            var prop = (string?)setter.Attribute("Property");
                            if (target is not null && namedElements.Contains(target)
                                && (prop == "Visibility" || prop == "Opacity" || prop == "BorderBrush")
                                && (prop == "BorderBrush"
                                    ? HasPositiveThickness(trigger, template, target, style)
                                    : HasPaintEvidence(trigger, template, target, style))
                                && ShowsValue(prop, (string?)setter.Attribute("Value")))
                            {
                                return true;
                            }
                        }
                    }
                }

                foreach (var element in template.Descendants().Where(e => (string?)e.Attribute(xamlNs + "Name") is not null))
                {
                    foreach (var elementStyle in element.Descendants().Where(e => e.Name.LocalName == "Style"))
                    {
                        var triggers = elementStyle.Elements().FirstOrDefault(e => e.Name.LocalName == "Style.Triggers");
                        if (triggers is null)
                        {
                            continue;
                        }

                        foreach (var trigger in triggers.Elements())
                        {
                            if (ConditionShowsKeyboardFocus(trigger) && RingSetter(trigger, null, template, style))
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        var offenders = new List<string>();
        var evaluated = new HashSet<string>(StringComparer.Ordinal);
        var templateRingExceptions = new HashSet<string>(StringComparer.Ordinal)
        {
            "GridSplitter.xaml:Crystal.GridSplitter", // ring lives in the GridSplitter template (PART_FocusRing), outside the style block
            "GridSplitter.xaml:Crystal.GridSplitter.Handle", // ring lives in the Handle template
            "GridSplitter.xaml:Crystal.GridSplitter.Line", // ring lives in the Line template
            "GridSplitter.xaml:(implicit)", // drag thumb inside the GridSplitter template; the splitter owns PART_FocusRing
            "DataGrid.Cells.xaml:Crystal.DataGrid.TextBox", // cell editor: the host cell draws the focus border
            "DataGrid.Cells.xaml:Crystal.DataGrid.TextBox.Multiline", // BasedOn Crystal.DataGrid.TextBox above
            "ComboBox.Parts.xaml:Crystal.ComboBox.InnerTextBox", // inner editor: the ComboBox chrome draws the focus ring
            "PasswordBox.Parts.xaml:Crystal.PasswordBox.InnerRevealTextBox", // inner editor: the PasswordBox chrome draws the focus ring
        };

        // Delegating containers and internal hosts: focus is drawn by a child/item (the selected
        // cell, the highlighted menu item) or by the host's own chrome, never by the container
        // itself (mirrors the built-style guard's delegating set).
        var delegatingTargetTypes = new HashSet<string>(StringComparer.Ordinal)
        {
            "System.Windows.Controls.DataGrid",
            "System.Windows.Controls.Menu",
            "System.Windows.Controls.MenuItem",
            "Crystal.UI.Controls.DialogHost",
            "Crystal.UI.Controls.DrawerHost",
        };

        foreach (var entry in documents)
        {
            var implicitByTarget = new Dictionary<string, XElement>(StringComparer.Ordinal);
            foreach (var style in entry.Document.Descendants().Where(e => e.Name.LocalName == "Style"))
            {
                if (XamlKey(style) is null)
                {
                    var target = TargetLocalName(style);
                    if (target is not null && !implicitByTarget.ContainsKey(target))
                    {
                        implicitByTarget[target] = style;
                    }
                }
            }

            foreach (var style in entry.Document.Descendants().Where(e => e.Name.LocalName == "Style"))
            {
                var chain = ChainFor(style, implicitByTarget);
                if (!HidesFocusVisual(chain) || !IsTabbable(chain, TargetLocalName(style)))
                {
                    continue;
                }

                var targetName = TargetLocalName(style);
                var targetType = targetName is null ? null : ResolveType(targetName);
                if (targetType is not null && delegatingTargetTypes.Contains(targetType.FullName ?? ""))
                {
                    continue;
                }

                var id = $"{Path.GetFileName(entry.Path)}:{XamlKey(style) ?? "(implicit)"}";
                evaluated.Add(id);
                if (templateRingExceptions.Contains(id))
                {
                    continue;
                }

                if (!HasOwnRing(chain))
                {
                    offenders.Add(id);
                }
            }
        }

        var stale = templateRingExceptions.Except(evaluated).ToArray();
        Assert.True(stale.Length == 0,
            "Template ring exceptions that matched no evaluated style (stale entries):"
            + Environment.NewLine + string.Join(Environment.NewLine, stale));

        Assert.True(offenders.Count == 0,
            "Tabbable styles hide the focus visual with no own focus ring:"
            + Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    // Icon-only buttons without text content: a screen reader takes the name only from
    // AutomationProperties.Name — it must be set on the element (or in its style). The candidates are
    // derived from the theme XAML: a button whose content is an icon (a PackIcon, a Path, or a
    // ButtonAssist leading/trailing icon) and no text.
    // ExpanderHeaderToggleButton joins the candidate set (round-15 F15-A11Y-09): the
    // Expander header is a real toggle whose content is the consumer Header binding, so
    // the TemplateBinding exemption in the fact applies to it exactly as to buttons.
    // MenuItem stays out: its screen-reader name is its Header via the menu peer, not an
    // icon-content shape this text scan can judge.
    private static readonly Regex _buttonStart =
        new(@"<(Button|ToggleButton|RepeatButton|ExpanderHeaderToggleButton)\b[^>]*>", RegexOptions.Singleline | RegexOptions.Compiled);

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
        var themeFiles = Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories).ToArray();
        Assert.True(themeFiles.Length == 83, $"Theme enumeration drift: {themeFiles.Length} theme files, pinned 83 - update the pin deliberately (round-21 F21-QA-08)");

        foreach (var file in themeFiles)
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

                // The PopupBox toggle is named in code (PopupBox.ApplyToggleAutomationName);
                // the by-default name is pinned by PopupBox_toggle_has_automation_name_by_default.
                if (Has(startTag, "x:Name=\"PART_Toggle\""))
                    continue;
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
        var themeFiles = Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories).ToArray();
        Assert.True(themeFiles.Length == 83, $"Theme enumeration drift: {themeFiles.Length} theme files, pinned 83 - update the pin deliberately (round-21 F21-QA-08)");

        foreach (var file in themeFiles)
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
    // Justification (round-15 F15-A11Y-07): every entry is a composite or host control
    // (badge/banner/card/dialog chrome, tab/tree/window hosts, DialogHost/DrawerHost,
    // navigation hosts, PopupBox, ProgressControl, Snackbar, Tag) whose own surface is
    // not itself tabbable — focus lands on a child part that draws its own ring, or the
    // control is display-only. The set is pinned verbatim by
    // Composite_focus_exemptions_are_pinned, so adding an entry is a reviewed decision,
    // never a silent skip; unstyled BCL controls are disclosed as unsupported-by-theme
    // in docs/A11Y-FOCUS.md.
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

    /// <summary>Per-type pin for composite focus exemptions (round-13 F13-A11Y-04): every
    /// exemption above carries its own case, so adding one cannot hide inside the set diff.</summary>
    [Theory]
    [InlineData("Crystal.UI.Controls.Badge")]
    [InlineData("Crystal.UI.Controls.Badged")]
    [InlineData("Crystal.UI.Controls.Banner")]
    [InlineData("Crystal.UI.Controls.Card")]
    [InlineData("Crystal.UI.Controls.CrystalDialog")]
    [InlineData("Crystal.UI.Controls.CrystalErrorDialog")]
    [InlineData("Crystal.UI.Controls.CrystalTabControl")]
    [InlineData("Crystal.UI.Controls.CrystalTreeView")]
    [InlineData("Crystal.UI.Controls.CrystalWindow")]
    [InlineData("Crystal.UI.Controls.CrystalWindowCommands")]
    [InlineData("Crystal.UI.Controls.CrystalWindowCommandsItem")]
    [InlineData("Crystal.UI.Controls.DialogHost")]
    [InlineData("Crystal.UI.Controls.DialogHostControl")]
    [InlineData("Crystal.UI.Controls.DialogHosts")]
    [InlineData("Crystal.UI.Controls.Divider")]
    [InlineData("Crystal.UI.Controls.DrawerHost")]
    [InlineData("Crystal.UI.Controls.ExpanderHeaderToggleButton")]
    [InlineData("Crystal.UI.Controls.ListSortDirectionIndicator")]
    [InlineData("Crystal.UI.Controls.Logo")]
    [InlineData("Crystal.UI.Controls.NavigationRail")]
    [InlineData("Crystal.UI.Controls.PackIcon")]
    [InlineData("Crystal.UI.Controls.PackIconContainer")]
    [InlineData("Crystal.UI.Controls.PopupBox")]
    [InlineData("Crystal.UI.Controls.ProgressControl")]
    [InlineData("Crystal.UI.Controls.SideNavigation")]
    [InlineData("Crystal.UI.Controls.SmartHint")]
    [InlineData("Crystal.UI.Controls.Snackbar")]
    [InlineData("Crystal.UI.Controls.SnackbarMessage")]
    [InlineData("Crystal.UI.Controls.Snackbars")]
    [InlineData("Crystal.UI.Controls.Tag")]
    public void Composite_focus_exemption_type_exists(string fullName)
    {
        Assert.Contains(fullName, _compositeExemptions);
        Assert.NotNull(typeof(Crystal.UI.Controls.CrystalWindow).Assembly.GetType(fullName));
    }

    [Fact]
    public void Divider_peer_names_only_string_or_explicitly_named_headers()
    {
        StaRunner.Run(() =>
        {
            var textHeader = new Crystal.UI.Controls.Divider { Header = "Section" };
            Assert.Equal("Section", new Crystal.UI.Controls.DividerAutomationPeer(textHeader).GetName());

            var elementHeader = new Crystal.UI.Controls.Divider { Header = new TextBlock { Text = "Section" } };
            Assert.Equal(string.Empty, new Crystal.UI.Controls.DividerAutomationPeer(elementHeader).GetName());

            var namedElement = new TextBlock();
            System.Windows.Automation.AutomationProperties.SetName(namedElement, "Named header");
            var namedHeader = new Crystal.UI.Controls.Divider { Header = namedElement };
            Assert.Equal("Named header", new Crystal.UI.Controls.DividerAutomationPeer(namedHeader).GetName());
        });
    }

    // Framework containers and display-only controls whose keyboard focus is rendered by their
    // items or content (a cell, an item, a header toggle, a menu highlight), or that draw no focus
    // ring in a stock WPF theme either. Exempting is a reviewed decision, pinned by the fact below.
    // Round-14: the six custom-key BCL styles added below (DataGridRow, the column/row headers,
    // RepeatButton, Thumb, Separator) are evaluated by the text guard over the theme XAML; the
    // built guard cannot resolve their DynamicResource paint/thickness in an unconnected
    // LoadContent tree, so it delegates those types to the text guard instead of false-failing.
    // Justification (round-15 F15-A11Y-07): every entry is a BCL container or
    // delegating type whose focus visual belongs to its items/content parts (or to
    // the text guard for the custom-key styles above); none is skipped silently —
    // the set is pinned verbatim by the fact below and unstyled BCL controls are
    // disclosed as unsupported-by-theme in docs/A11Y-FOCUS.md.
    private static readonly HashSet<string> _bclDelegatingExemptions = new(StringComparer.Ordinal)
    {
        "System.Windows.Controls.ContextMenu", "System.Windows.Controls.DataGrid",
        "System.Windows.Controls.Expander", "System.Windows.Controls.ListView",
        "System.Windows.Controls.Menu", "System.Windows.Controls.MenuItem",
        "System.Windows.Controls.ProgressBar", "System.Windows.Controls.ScrollViewer",
        "System.Windows.Controls.TabControl", "System.Windows.Controls.ToolTip",
        "System.Windows.Controls.TreeView",
        "System.Windows.Controls.DataGridRow",
        "System.Windows.Controls.Primitives.DataGridRowHeader",
        "System.Windows.Controls.Primitives.RepeatButton",
        "System.Windows.Controls.Primitives.Thumb",
        "System.Windows.Controls.Separator",
        "System.Windows.Controls.Primitives.ResizeGrip", "System.Windows.Controls.Primitives.ScrollBar",
    };

    // Skip sets of the built focus guard (round-11 F11-QA-10): types that silently exit the
    // guard because they have no parameterless constructor (Crystal and BCL loops) or no
    // Crystal theme style (BCL loop). The pins are the union across TFMs; the guard asserts
    // every actual skip is pinned, so a newly skipping type fails CI instead of quietly
    // leaving the guard's coverage.
    private static readonly HashSet<string> _crystalCtorlessPins = new(StringComparer.Ordinal)
    {
    };

    private static readonly HashSet<string> _bclCtorlessPins = new(StringComparer.Ordinal)
    {
        "System.Windows.Controls.StickyNoteControl",
    };

    private static readonly HashSet<string> _bclNoStylePins = new(StringComparer.Ordinal)
    {
        "System.Windows.Controls.Calendar",
        "System.Windows.Controls.ContentControl",
        "System.Windows.Controls.Control",
        "System.Windows.Controls.DataGridCell",
        "System.Windows.Controls.DataGridRow",
        "System.Windows.Controls.DatePicker",
        "System.Windows.Controls.DocumentViewer",
        "System.Windows.Controls.FlowDocumentPageViewer",
        "System.Windows.Controls.FlowDocumentReader",
        "System.Windows.Controls.FlowDocumentScrollViewer",
        "System.Windows.Controls.Frame",
        "System.Windows.Controls.GroupItem",
        "System.Windows.Controls.HeaderedContentControl",
        "System.Windows.Controls.HeaderedItemsControl",
        "System.Windows.Controls.ItemsControl",
        "System.Windows.Controls.Label",
        "System.Windows.Controls.Primitives.CalendarButton",
        "System.Windows.Controls.Primitives.CalendarDayButton",
        "System.Windows.Controls.Primitives.CalendarItem",
        "System.Windows.Controls.Primitives.DataGridCellsPresenter",
        "System.Windows.Controls.Primitives.DataGridColumnHeader",
        "System.Windows.Controls.Primitives.DataGridColumnHeadersPresenter",
        "System.Windows.Controls.Primitives.DataGridRowHeader",
        "System.Windows.Controls.Primitives.DatePickerTextBox",
        "System.Windows.Controls.Primitives.RepeatButton",
        "System.Windows.Controls.Primitives.StatusBar",
        "System.Windows.Controls.Primitives.StatusBarItem",
        "System.Windows.Controls.Primitives.Thumb",
        "System.Windows.Controls.RichTextBox",
        "System.Windows.Controls.Separator",
        "System.Windows.Controls.ToolBar",
        "System.Windows.Controls.UserControl",
        "System.Windows.Navigation.NavigationWindow",
        "System.Windows.Window",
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
            "System.Windows.Controls.DataGridRow",
            "System.Windows.Controls.Primitives.DataGridRowHeader",
            "System.Windows.Controls.Primitives.RepeatButton",
            "System.Windows.Controls.Primitives.Thumb",
            "System.Windows.Controls.Separator",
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
        var crystalCtorless = new List<string>();
        var bclCtorless = new List<string>();
        var bclNoStyle = new List<string>();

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
                    {
                        crystalCtorless.Add(type.FullName!);
                        continue;
                    }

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
                    var style = FindThemeStyle(theme, type) ?? control.Style;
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
                    {
                        bclCtorless.Add(type.FullName!);
                        continue;
                    }
                    // The base Control style (TargetType=Control under a string key) is a
                    // BasedOn ancestor for concrete controls, not a concrete theme for the
                    // Control type itself (round-14 F14-A11Y-01 residual).
                    if (type == typeof(System.Windows.Controls.Control) || FindThemeStyle(theme, type) is null)
                    {
                        bclNoStyle.Add(type.FullName!);
                        continue;
                    }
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
                    var bclStyle = FindThemeStyle(theme, type) ?? bclControl.Style;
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

        AssertUnpinned(crystalCtorless, _crystalCtorlessPins, "Crystal controls without a parameterless constructor");
        AssertUnpinned(bclCtorless, _bclCtorlessPins, "BCL controls without a parameterless constructor");
        AssertUnpinned(bclNoStyle, _bclNoStylePins, "BCL controls with no Crystal theme style");
    }

    // Shared theme-style lookup (round-14 F14-A11Y-01): probe the theme's actual entries,
    // including string keys, not only theme[type] / theme[type.Name] — a type styled only
    // under a custom string key must not classify as "no style" in any guard.
    private static Style? FindThemeStyle(ResourceDictionary theme, Type type)
    {
        Style? FindIn(ResourceDictionary dictionary, HashSet<ResourceDictionary> visited)
        {
            if (!visited.Add(dictionary))
            {
                return null;
            }

            if (dictionary[type] as Style is { } byType)
            {
                return byType;
            }

            if (dictionary[type.Name] as Style is { } byName)
            {
                return byName;
            }

            foreach (DictionaryEntry entry in dictionary)
            {
                if (entry.Value is Style styled && styled.TargetType == type)
                {
                    return styled;
                }
            }

            foreach (ResourceDictionary merged in dictionary.MergedDictionaries)
            {
                if (FindIn(merged, visited) is { } found)
                {
                    return found;
                }
            }

            return null;
        }

        return FindIn(theme, new HashSet<ResourceDictionary>());
    }

    private static void AssertUnpinned(List<string> actual, HashSet<string> pins, string label)
    {
        var unexpected = actual.Where(n => !pins.Contains(n)).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(unexpected.Length == 0,
            label + " skipped by the built focus guard but not pinned: " + string.Join(", ", unexpected) +
            " (pin them in AccessibilityFocusTests if the skip is intended)");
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

    /// <summary>Negative self-tests for the focus-guard helpers (round-13 F13-A11Y-03): an
    /// inverted focus value, a thickness-less BorderBrush ring and a setter-less focus
    /// trigger must not count as focus treatment.</summary>
    [Fact]
    public void Focus_guard_helpers_reject_inverted_values_and_thicknessless_rings()
    {
        const string ns = "xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"";
        var inverted = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"False\"><Setter Property=\"Visibility\" Value=\"Visible\" TargetName=\"PART_FocusRing\" /></Trigger>");
        Assert.False(ConditionShowsKeyboardFocus(inverted));

        var upright = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"True\"><Setter Property=\"Visibility\" Value=\"Visible\" TargetName=\"PART_FocusRing\" /></Trigger>");
        Assert.True(ConditionShowsKeyboardFocus(upright));

        var multiInverted = XElement.Parse($"<MultiTrigger {ns}><MultiTrigger.Conditions><Condition Property=\"IsKeyboardFocused\" Value=\"False\" /><Condition Property=\"IsMouseOver\" Value=\"True\" /></MultiTrigger.Conditions><Setter Property=\"Opacity\" Value=\"1\" TargetName=\"PART_FocusRing\" /></MultiTrigger>");
        Assert.False(ConditionShowsKeyboardFocus(multiInverted));

        var setterless = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"True\" />");
        Assert.False(RingSetter(setterless, "PART_FocusRing"));

        var templateZero = XElement.Parse($"<ControlTemplate {ns}><Border x:Name=\"PART_FocusRing\" BorderThickness=\"0\" /></ControlTemplate>");
        var brushOnly = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"True\"><Setter Property=\"BorderBrush\" Value=\"Red\" TargetName=\"PART_FocusRing\" /></Trigger>");
        Assert.False(RingSetter(brushOnly, "PART_FocusRing", templateZero));

        var templateOne = XElement.Parse($"<ControlTemplate {ns}><Border x:Name=\"PART_FocusRing\" BorderThickness=\"1.5\" /></ControlTemplate>");
        Assert.True(RingSetter(brushOnly, "PART_FocusRing", templateOne));

        var triggerThickness = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"True\"><Setter Property=\"BorderBrush\" Value=\"Red\" TargetName=\"PART_FocusRing\" /><Setter Property=\"BorderThickness\" Value=\"2\" TargetName=\"PART_FocusRing\" /></Trigger>");
        Assert.True(RingSetter(triggerThickness, "PART_FocusRing", templateZero));

        // Round-14 F14-A11Y-02: a MultiTrigger needing the mouse does not excuse a ring;
        // one needing only keyboard-satisfiable state still does.
        var multiMouse = XElement.Parse($"<MultiTrigger {ns}><MultiTrigger.Conditions><Condition Property=\"IsKeyboardFocused\" Value=\"True\" /><Condition Property=\"IsMouseOver\" Value=\"True\" /></MultiTrigger.Conditions><Setter Property=\"Visibility\" Value=\"Visible\" TargetName=\"PART_FocusRing\" /></MultiTrigger>");
        Assert.False(ConditionShowsKeyboardFocus(multiMouse));

        var multiEnabled = XElement.Parse($"<MultiTrigger {ns}><MultiTrigger.Conditions><Condition Property=\"IsKeyboardFocused\" Value=\"True\" /><Condition Property=\"IsEnabled\" Value=\"True\" /></MultiTrigger.Conditions><Setter Property=\"Visibility\" Value=\"Visible\" TargetName=\"PART_FocusRing\" /></MultiTrigger>");
        Assert.True(ConditionShowsKeyboardFocus(multiEnabled));

        // Round-14 F14-A11Y-03: a style-wide (root) thickness setter does not count for the
        // named ring element, and a zero-valued thickness token is not positive evidence.
        var styleWideThickness = XElement.Parse($"<Style {ns}><Setter Property=\"BorderThickness\" Value=\"2\" /></Style>");
        Assert.False(RingSetter(brushOnly, "PART_FocusRing", templateZero, styleWideThickness));

        var markupZeroThickness = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"True\"><Setter Property=\"BorderBrush\" Value=\"Red\" TargetName=\"PART_FocusRing\" /><Setter Property=\"BorderThickness\" Value=\"{{DynamicResource Crystal.BorderThickness.Zero}}\" TargetName=\"PART_FocusRing\" /></Trigger>");
        Assert.False(RingSetter(markupZeroThickness, "PART_FocusRing", templateZero));

        var markupTokenThickness = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"True\"><Setter Property=\"BorderBrush\" Value=\"Red\" TargetName=\"PART_FocusRing\" /><Setter Property=\"BorderThickness\" Value=\"{{DynamicResource Crystal.FocusRing.Thickness}}\" TargetName=\"PART_FocusRing\" /></Trigger>");
        Assert.True(RingSetter(markupTokenThickness, "PART_FocusRing", templateZero));

        // Round-14 F14-A11Y-03: Visibility alone on a brush-less element proves nothing;
        // the same reveal with template paint evidence counts.
        var visibilityOnly = XElement.Parse($"<Trigger {ns} Property=\"IsKeyboardFocused\" Value=\"True\"><Setter Property=\"Visibility\" Value=\"Visible\" TargetName=\"PART_FocusRing\" /></Trigger>");
        var templateNoPaint = XElement.Parse($"<ControlTemplate {ns}><Border x:Name=\"PART_FocusRing\" BorderThickness=\"1.5\" /></ControlTemplate>");
        Assert.False(RingSetter(visibilityOnly, "PART_FocusRing", templateNoPaint));

        var templatePainted = XElement.Parse($"<ControlTemplate {ns}><Border x:Name=\"PART_FocusRing\" BorderThickness=\"1.5\" BorderBrush=\"Red\" /></ControlTemplate>");
        Assert.True(RingSetter(visibilityOnly, "PART_FocusRing", templatePainted));

        // Round-14 F14-A11Y-01: the shared lookup finds a style registered only under a
        // custom string key.
        var scratchTheme = new System.Windows.ResourceDictionary();
        var customKeyStyle = new System.Windows.Style(typeof(System.Windows.Controls.ListBox));
        scratchTheme["Crystal.MyListBox"] = customKeyStyle;
        Assert.Same(customKeyStyle, FindThemeStyle(scratchTheme, typeof(System.Windows.Controls.ListBox)));
    }

    // IsFocusVisible / IsKeyboardFocusVisible are assist-property translations of keyboard
    // focus: the check-box, switch and tree-view templates drive PART_FocusRing from them
    // instead of IsKeyboardFocused directly. Exact names only (plus assist-qualified
    // forms), so a property that merely contains the substring does not qualify.
    private static bool MentionsKeyboardFocus(string? value) =>
        value is not null && (value is "IsKeyboardFocused" or "IsKeyboardFocusWithin" or "IsFocusVisible" or "IsKeyboardFocusVisible"
            || value.EndsWith(".IsFocusVisible", StringComparison.Ordinal)
            || value.EndsWith(".IsKeyboardFocusVisible", StringComparison.Ordinal));

    private static bool IsTrueString(string? value) =>
        string.Equals(value, "True", StringComparison.OrdinalIgnoreCase);

    // A MultiTrigger condition a keyboard-only user can satisfy: True-valued, on a focus or
    // enabled-state property (or the TextBox focus-ring opt-in). Mouse/hover/checked-state
    // conditions are not keyboard-satisfiable and cannot excuse a missing ring.
    private static bool IsKeyboardSatisfiableCondition(XElement condition)
    {
        var property = (string?)condition.Attribute("Property");
        if (property is null || !IsTrueString((string?)condition.Attribute("Value")))
        {
            return false;
        }

        var localName = property.Substring(property.LastIndexOf('.') + 1);
        return localName is "IsEnabled" or "IsFocused" or "IsKeyboardFocused" or "IsKeyboardFocusWithin"
            or "IsFocusVisible" or "IsKeyboardFocusVisible" or "ShowFocusRing";
    }

    // Round-13 F13-A11Y-03: a focus condition counts only with the correctly-valued (True)
    // form — IsKeyboardFocused="False" showing a ring is an inverted trigger, not evidence.
    // Round-14 F14-A11Y-02: MultiTrigger semantics are AND, so a MultiTrigger excuses a
    // style only when a correctly-valued focus condition is present AND every other
    // condition is itself True-valued and satisfiable by keyboard-only operation.
    private static bool ConditionShowsKeyboardFocus(XElement trigger)
    {
        if (trigger.Name.LocalName == "MultiTrigger")
        {
            var conditions = trigger.Descendants()
                .Where(e => e.Name.LocalName == "Condition")
                .ToList();
            return conditions.Any(e => MentionsKeyboardFocus((string?)e.Attribute("Property"))
                    && IsTrueString((string?)e.Attribute("Value")))
                && conditions.All(IsKeyboardSatisfiableCondition);
        }

        if (!IsTrueString((string?)trigger.Attribute("Value")))
        {
            return false;
        }

        if (trigger.Name.LocalName == "Trigger"
            && MentionsKeyboardFocus((string?)trigger.Attribute("Property")))
        {
            return true;
        }

        if (trigger.Name.LocalName == "DataTrigger")
        {
            if (MentionsKeyboardFocus((string?)trigger.Attribute("Binding")))
            {
                return true;
            }

            if (trigger.Descendants().Any(e => e.Name.LocalName == "Binding"
                && MentionsKeyboardFocus((string?)e.Attribute("Path"))))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<XElement> SettersOf(XElement trigger) =>
        trigger.Descendants().Where(e => e.Name.LocalName == "Setter");

    private static bool ShowsValue(string? prop, string? value) => prop switch
    {
        "Visibility" => string.Equals(value, "Visible", StringComparison.OrdinalIgnoreCase),
        "Opacity" => double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var opacity) && opacity > 0,
        "BorderBrush" => value is null || (!string.Equals(value, "Transparent", StringComparison.OrdinalIgnoreCase) && value != "{x:Null}"),
        _ => false,
    };

    private static bool IsPositiveThicknessValue(string? value)
    {
        if (value is null)
        {
            return false;
        }

        var trimmed = value.Trim();
        if (trimmed.StartsWith("{", StringComparison.Ordinal))
        {
            // Round-14 F14-A11Y-03: only a known positive thickness resource token counts
            // as thickness evidence; a zero token, an unknown key or a binding does not.
            if (trimmed.StartsWith("{DynamicResource ", StringComparison.Ordinal) ||
                trimmed.StartsWith("{StaticResource ", StringComparison.Ordinal))
            {
                var key = trimmed.Substring(trimmed.IndexOf(' ') + 1).TrimEnd('}').Trim();
                return key.Contains("Thickness") && !key.Contains("Zero");
            }

            return false;
        }

        return trimmed.Split(',').Any(part =>
            double.TryParse(part.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var thickness) && thickness > 0);
    }

    // Round-13 F13-A11Y-03: a BorderBrush only draws a ring with a positive thickness
    // somewhere it can take effect — the trigger itself, the style chain, or the named
    // template element's own BorderThickness.
    private static bool HasPositiveThickness(XElement trigger, XElement? template, string? targetName, XElement? style)
    {
        foreach (var setter in SettersOf(trigger))
        {
            if ((string?)setter.Attribute("Property") == "BorderThickness"
                && (string?)setter.Attribute("TargetName") == targetName
                && IsPositiveThicknessValue((string?)setter.Attribute("Value")))
            {
                return true;
            }
        }

        if (style is not null)
        {
            foreach (var setter in style.Descendants().Where(e => e.Name.LocalName == "Setter" && (string?)e.Attribute("Property") == "BorderThickness"))
            {
                // Scoped to the ring element (round-14 F14-A11Y-03): a root/layout thickness
                // setter in the style does not excuse a thickness-less ring element.
                if ((string?)setter.Attribute("TargetName") == targetName &&
                    IsPositiveThicknessValue((string?)setter.Attribute("Value")))
                {
                    return true;
                }
            }
        }

        if (template is not null && targetName is not null)
        {
            var element = template.Descendants().FirstOrDefault(e => (string?)e.Attribute(_xamlNs + "Name") == targetName);
            var elementThickness = (string?)element?.Attribute("BorderThickness")?.Value;
            if (IsPositiveThicknessValue(elementThickness))
            {
                return true;
            }

            // TemplateBinding thickness (round-14 F14-A11Y-03): the element inherits the
            // templated control's BorderThickness, so a positive root style setter counts
            // (the DataGridCell border binds the cell style's BorderThickness this way).
            if (elementThickness is not null &&
                elementThickness.StartsWith("{TemplateBinding", StringComparison.Ordinal) &&
                elementThickness.Contains("BorderThickness") &&
                style is not null)
            {
                foreach (var setter in style.Descendants().Where(e => e.Name.LocalName == "Setter" && (string?)e.Attribute("Property") == "BorderThickness"))
                {
                    if ((string?)setter.Attribute("TargetName") is null &&
                        IsPositiveThicknessValue((string?)setter.Attribute("Value")))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private static bool RingSetter(XElement trigger, string? targetName, XElement? template = null, XElement? style = null)
    {
        foreach (var setter in SettersOf(trigger))
        {
            var prop = (string?)setter.Attribute("Property");
            if (prop is not ("Visibility" or "Opacity" or "BorderBrush"))
            {
                continue;
            }

            // A ring setter must name its element: a setter without TargetName targets the
            // templated control itself and cannot show a child ring. For the named-element
            // pass (targetName null) an absent TargetName is the root-level restyle.
            var setterTarget = (string?)setter.Attribute("TargetName");
            if (targetName is not null ? setterTarget != targetName : setterTarget is not null)
            {
                continue;
            }

            // BorderBrush credit additionally requires a positive thickness (round-13
            // F13-A11Y-03); Visibility/Opacity reveal credit additionally requires paint
            // evidence scoped to the same element (round-14 F14-A11Y-03).
            var shows = prop == "BorderBrush"
                ? ShowsValue(prop, (string?)setter.Attribute("Value")) && HasPositiveThickness(trigger, template, setterTarget, style)
                : ShowsValue(prop, (string?)setter.Attribute("Value")) && HasPaintEvidence(trigger, template, setterTarget, style);
            if (shows)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsPaintTextValue(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        value != "{x:Null}" &&
        !string.Equals(value, "Transparent", StringComparison.OrdinalIgnoreCase);

    // Paint evidence scoped to one element (round-14 F14-A11Y-03): a Background paint setter
    // in the same trigger on the same target, a BorderBrush setter there with scoped positive
    // thickness, or the template element's own brush/background with thickness where a border
    // draws the ring. Visibility alone on a brush-less, thickness-less element proves nothing.
    private static bool HasPaintEvidence(XElement trigger, XElement? template, string? targetName, XElement? style)
    {
        foreach (var setter in SettersOf(trigger))
        {
            if ((string?)setter.Attribute("TargetName") != targetName)
            {
                continue;
            }

            var prop = (string?)setter.Attribute("Property");
            var value = (string?)setter.Attribute("Value");
            if (prop == "Background" && IsPaintTextValue(value))
            {
                return true;
            }

            if (prop == "BorderBrush" && IsPaintTextValue(value) &&
                HasPositiveThickness(trigger, template, targetName, style))
            {
                return true;
            }
        }

        if (template is not null && targetName is not null)
        {
            var element = template.Descendants().FirstOrDefault(e => (string?)e.Attribute(_xamlNs + "Name") == targetName);
            if (element is not null)
            {
                if (IsPaintTextValue((string?)element.Attribute("Background")?.Value))
                {
                    return true;
                }

                return IsPaintTextValue((string?)element.Attribute("BorderBrush")?.Value) &&
                    HasPositiveThickness(trigger, template, targetName, style);
            }
        }

        return false;
    }

    private static bool IsFocusTriggerProperty(DependencyProperty property) =>
        property == UIElement.IsKeyboardFocusedProperty
        || property == UIElement.IsKeyboardFocusWithinProperty
        || property == Crystal.UI.Controls.CheckBoxAssist.IsFocusVisibleProperty
        || property == Crystal.UI.Controls.TreeViewItemAssist.IsKeyboardFocusVisibleProperty
        || property == Crystal.UI.Controls.RadioButtonAssist.IsFocusVisibleProperty;

    private static bool MentionsFocusPath(string path) =>
        path is "IsKeyboardFocused" or "IsKeyboardFocusWithin" or "IsFocusVisible" or "IsKeyboardFocusVisible"
        || path.EndsWith(".IsFocusVisible", StringComparison.Ordinal)
        || path.EndsWith(".IsKeyboardFocusVisible", StringComparison.Ordinal);

    private static bool TriggerShowsFocusTreatment(TriggerBase trigger, ControlTemplate? template = null, Style? templateStyle = null) =>
        TriggerShowsTreatment(trigger, IsFocusTriggerProperty, allowSelfSetter: false, requireKeyboardSatisfiableConditions: true, requirePaintEvidence: true, template: template, templateStyle: templateStyle);

    private static DependencyProperty? DataTriggerProperty(string path)
    {
        if (MentionsFocusPath(path))
            return UIElement.IsKeyboardFocusedProperty;
        if (path is "IsSelected" || path.EndsWith(".IsSelected", StringComparison.Ordinal))
            return System.Windows.Controls.Primitives.Selector.IsSelectedProperty;
        if (path is "IsHighlighted" || path.EndsWith(".IsHighlighted", StringComparison.Ordinal))
            return System.Windows.Controls.MenuItem.IsHighlightedProperty;
        return null;
    }

    // Setter evidence for a trigger (round-11 F11-QA-09, round-13 F13-A11Y-03): the trigger
    // must match the caller's condition predicate with a correctly-valued (True) condition
    // present \u2014 for MultiTrigger that means a correctly-valued matching condition among its
    // conditions (Any in that sense only, DataTrigger paths mapped) \u2014 and a setter must
    // actually draw the treatment: Visibility/Opacity on a named element (the PART_FocusRing /
    // GridSplitter pattern), a Background fill, or a BorderBrush together with a positive
    // BorderThickness setter in the same trigger; or, when allowSelfSetter is set (item
    // styles), on the element itself.
    // Tokenized thickness (round-15 F15-DSGN-02): a {DynamicResource Crystal.BorderThickness}
    // setter holds a resource-reference expression until a theme resolves it; its token
    // value is a uniform 1 (Crystal.FocusVisual.FrameThickness is 3), so it counts as
    // positive paint evidence exactly like the literal it replaced.
    private static bool IsPositiveThicknessSetterValue(object? value)
    {
        if (value is Thickness thickness)
        {
            return thickness.Left > 0 || thickness.Top > 0 || thickness.Right > 0 || thickness.Bottom > 0;
        }

        // Tokenized thickness (round-15 F15-DSGN-02): a {DynamicResource Crystal.BorderThickness}
        // setter holds a deferred resource-reference expression until a theme resolves it.
        // Hunt the token key wherever the expression carries it (property/field values or
        // its text form) and resolve it against the Metrics token values, so a tokenized
        // ring counts exactly like the literal it replaced.
        foreach (var key in CandidateResourceKeys(value))
        {
            if (TokenThicknesses.Value.TryGetValue(key, out var tokenThickness)
                && (tokenThickness.Left > 0 || tokenThickness.Top > 0 || tokenThickness.Right > 0 || tokenThickness.Bottom > 0))
            {
                return true;
            }
        }

        return false;
    }

    private static System.Collections.Generic.IEnumerable<string> CandidateResourceKeys(object? value)
    {
        if (value is null)
        {
            yield break;
        }

        var type = value.GetType();
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        foreach (var property in type.GetProperties(flags))
        {
            if (property.GetIndexParameters().Length == 0
                && property.GetValue(value)?.ToString() is { } keyText
                && keyText.StartsWith("Crystal.", StringComparison.Ordinal))
            {
                yield return keyText;
            }
        }

        foreach (var field in type.GetFields(flags))
        {
            if (field.GetValue(value)?.ToString() is { } keyText
                && keyText.StartsWith("Crystal.", StringComparison.Ordinal))
            {
                yield return keyText;
            }
        }

        var text = value.ToString();
        if (text is not null)
        {
            foreach (Match match in Regex.Matches(text, @"Crystal\.[A-Za-z0-9_.]+"))
            {
                yield return match.Value;
            }
        }
    }

    private static readonly Lazy<IReadOnlyDictionary<string, Thickness>> TokenThicknesses = new(() =>
    {
        var map = new Dictionary<string, Thickness>(StringComparer.Ordinal);
        var metricsPath = Path.Combine(RepoPaths.Root, "src", "Crystal.UI", "Themes", "Tokens", "Metrics.xaml");
        foreach (Match match in Regex.Matches(File.ReadAllText(metricsPath), "<Thickness\\s+x:Key=\"(Crystal\\.[^\"]+)\"[^>]*>\\s*([^<]+?)\\s*</Thickness>"))
        {
            var parts = match.Groups[2].Value.Trim().Split(',');
            if (parts.Length == 1
                && double.TryParse(parts[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var uniform))
            {
                map[match.Groups[1].Value] = new Thickness(uniform);
            }
            else if (parts.Length == 4
                     && double.TryParse(parts[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var left)
                     && double.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var top)
                     && double.TryParse(parts[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var right)
                     && double.TryParse(parts[3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var bottom))
            {
                map[match.Groups[1].Value] = new Thickness(left, top, right, bottom);
            }
        }

        return map;
    });


    private static bool IsTrueValue(object? value) =>
        value is true || string.Equals(value?.ToString(), "True", StringComparison.OrdinalIgnoreCase);

    private static bool TriggerShowsTreatment(TriggerBase trigger, Func<DependencyProperty, bool> conditionMatches, bool allowSelfSetter, bool requireKeyboardSatisfiableConditions = false, bool requirePaintEvidence = false, ControlTemplate? template = null, Style? templateStyle = null)
    {
        var matched = trigger switch
        {
            Trigger t => conditionMatches(t.Property) && IsTrueValue(t.Value),
            MultiTrigger mt => mt.Conditions.Any(c => conditionMatches(c.Property) && IsTrueValue(c.Value))
                && (!requireKeyboardSatisfiableConditions || mt.Conditions.All(c => IsKeyboardSatisfiableCondition(c.Property, c.Value))),
            DataTrigger dt => dt.Binding is System.Windows.Data.Binding binding && binding.Path?.Path is { } path
                && DataTriggerProperty(path) is { } property && conditionMatches(property) && IsTrueValue(dt.Value),
            _ => false,
        };
        if (!matched)
            return false;

        var setters = trigger switch
        {
            Trigger t => (System.Collections.Generic.IEnumerable<SetterBase>)t.Setters,
            MultiTrigger mt => (System.Collections.Generic.IEnumerable<SetterBase>)mt.Setters,
            DataTrigger dt => (System.Collections.Generic.IEnumerable<SetterBase>)dt.Setters,
            _ => null,
        };
        if (setters is null)
            return false;

        // Round-13 F13-A11Y-03: BorderBrush credit requires a positive BorderThickness
        // setter in the same trigger (a ring collapsed to thickness 0 draws nothing).
        var hasPositiveThickness = setters.OfType<Setter>().Any(s =>
            s.Property.Name == "BorderThickness" &&
            IsPositiveThicknessSetterValue(s.Value))
            || StyleHasPositiveThickness(templateStyle);

        foreach (var setter in setters)
        {
            if (setter is Setter s && (allowSelfSetter || s.TargetName is { Length: > 0 }))
            {
                if (s.Property == FrameworkElement.VisibilityProperty
                    && string.Equals(s.Value?.ToString(), "Visible", StringComparison.OrdinalIgnoreCase))
                {
                    // Round-14 F14-A11Y-03: revealing an element counts only with paint
                    // evidence scoped to that element (same-trigger paint or the template
                    // element's own brush/background with thickness where a border).
                    if (!requirePaintEvidence || HasBuiltPaintEvidence(setters, s.TargetName, template, allowSelfSetter, hasPositiveThickness))
                    {
                        return true;
                    }
                }

                if (s.Property == UIElement.OpacityProperty
                    && double.TryParse(s.Value?.ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var opacity)
                    && opacity > 0)
                {
                    if (!requirePaintEvidence || HasBuiltPaintEvidence(setters, s.TargetName, template, allowSelfSetter, hasPositiveThickness))
                    {
                        return true;
                    }
                }

                if ((s.Property.Name == "Background"
                        || (s.Property.Name == "BorderBrush" && (hasPositiveThickness || TemplateElementHasPositiveThickness(template, s.TargetName))))
                    && s.Value is not null
                    && !string.Equals(s.Value.ToString(), "Transparent", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsKeyboardSatisfiableCondition(DependencyProperty property, object? value)
    {
        if (!IsTrueValue(value))
        {
            return false;
        }

        return property == UIElement.IsEnabledProperty
            || property == UIElement.IsFocusedProperty
            || IsFocusTriggerProperty(property)
            || property == Crystal.UI.Controls.TextBoxAssist.ShowFocusRingProperty;
    }

    // Root style thickness counts for a BorderBrush ring whose template element binds the
    // templated control's BorderThickness (round-14 F14-A11Y-03, DataGridCell pattern); the
    // text guard enforces the scoped TemplateBinding form on the XAML source.
    private static bool StyleHasPositiveThickness(Style? style)
    {
        for (var current = style; current is not null; current = current.BasedOn)
        {
            foreach (var setter in current.Setters.OfType<Setter>())
            {
                if (setter.Property.Name == "BorderThickness" &&
                    string.IsNullOrEmpty(setter.TargetName) &&
                    IsPositiveThicknessSetterValue(setter.Value))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsPaintValue(object? value)
    {
        if (value is null)
        {
            return false;
        }

        if (value is System.Windows.Media.Brush brush)
        {
            return brush.Opacity > 0 &&
                !(brush is System.Windows.Media.SolidColorBrush solid && solid.Color.A == 0);
        }

        var text = value.ToString();
        return !string.Equals(text, "Transparent", StringComparison.OrdinalIgnoreCase) && text != "{x:Null}";
    }

    private static bool HasBuiltPaintEvidence(System.Collections.Generic.IEnumerable<SetterBase> setters, string? targetName, ControlTemplate? template, bool allowSelfSetter, bool hasPositiveThickness)
    {
        foreach (var other in setters.OfType<Setter>())
        {
            if (allowSelfSetter)
            {
                if (other.TargetName is not null && other.TargetName != targetName)
                {
                    continue;
                }
            }
            else if (other.TargetName != targetName)
            {
                continue;
            }

            if (other.Property.Name == "Background" && IsPaintValue(other.Value))
            {
                return true;
            }

            if (other.Property.Name == "BorderBrush" && IsPaintValue(other.Value) && hasPositiveThickness)
            {
                return true;
            }
        }

        if (template is null || targetName is null)
        {
            return false;
        }

        // A named template Border is built-level paint evidence: LoadContent cannot resolve
        // DynamicResource/TemplateBinding paint or thickness, and the text guard enforces
        // paint+thickness on the XAML source (round-14 F14-A11Y-03 layering).
        return FindNamedTemplateElement(template, targetName) is Border;
    }

    private static FrameworkElement? FindNamedTemplateElement(ControlTemplate template, string name)
    {
        DependencyObject? root;
        try
        {
            root = template.LoadContent() as DependencyObject;
        }
        catch (Exception)
        {
            return null;
        }

        if (root is null)
        {
            return null;
        }

        var pending = new Stack<DependencyObject>();
        pending.Push(root);
        var visited = 0;
        while (pending.Count > 0 && visited < 4096)
        {
            var current = pending.Pop();
            visited++;
            if (current is FrameworkElement element && element.Name == name)
            {
                return element;
            }

            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(current);
            for (var i = 0; i < count; i++)
            {
                pending.Push(System.Windows.Media.VisualTreeHelper.GetChild(current, i));
            }
        }

        return null;
    }

    private static bool TemplateElementHasPositiveThickness(ControlTemplate? template, string? targetName)
    {
        if (template is null || targetName is null)
        {
            return false;
        }

        if (FindNamedTemplateElement(template, targetName) is Border border)
        {
            var thickness = border.BorderThickness;
            return thickness.Left > 0 || thickness.Top > 0 || thickness.Right > 0 || thickness.Bottom > 0;
        }

        return false;
    }

    private static bool StyleHidesFocusVisual(Style? style)
    {
        for (var current = style; current is not null; current = current.BasedOn)
        {
            var setters = current.Setters;
            for (var j = setters.Count - 1; j >= 0; j--)
            {
                if (setters[j] is Setter setter && setter.Property == FrameworkElement.FocusVisualStyleProperty)
                    return setter.Value is null;
            }
        }

        return false;
    }

    /// <summary>The PopupBox toggle is named even when ToggleAutomationName is never set
    /// (round-10 F10-A11Y-06): the localized default applies, and an explicit name wins.</summary>
    [Fact]
    public void PopupBox_toggle_has_automation_name_by_default()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                System.Windows.Controls.Primitives.ToggleButton? FindToggle(DependencyObject root)
                {
                    for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); i++)
                    {
                        var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                        if (child is FrameworkElement element && element.Name == "PART_Toggle")
                            return element as System.Windows.Controls.Primitives.ToggleButton;
                        var found = FindToggle(child);
                        if (found is not null)
                            return found;
                    }

                    return null;
                }

                var popupBox = new Crystal.UI.Controls.PopupBox();
                popupBox.Style = theme[typeof(Crystal.UI.Controls.PopupBox)] as Style;
                popupBox.ApplyTemplate();
                var toggle = FindToggle(popupBox);
                Assert.NotNull(toggle);
                Assert.Equal(Crystal.UI.Localization.CrystalStrings.PopupBoxMoreActions,
                    System.Windows.Automation.AutomationProperties.GetName(toggle));

                popupBox.ToggleAutomationName = "Custom name";
                Assert.Equal("Custom name", System.Windows.Automation.AutomationProperties.GetName(toggle));
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }


    /// <summary>Round-11 CMP-06: visible toggle text outranks the localized default name
    /// (WCAG Label-in-Name) — a text-bearing PopupBox toggle is not renamed to "More actions".</summary>
    [Fact]
    public void PopupBox_toggle_visible_text_wins_over_the_localized_default()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var popupBox = new Crystal.UI.Controls.PopupBox { ToggleContent = "Actions" };
                popupBox.Style = theme[typeof(Crystal.UI.Controls.PopupBox)] as Style;
                popupBox.ApplyTemplate();

                var toggle = FindNamedToggle(popupBox);
                Assert.NotNull(toggle);
                // No generic name is applied: the peer falls back to the visible
                // content (GetName reports null or empty depending on the peer).
                Assert.True(string.IsNullOrWhiteSpace(
                    System.Windows.Automation.AutomationProperties.GetName(toggle)));
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-14 F14-CMP-07: the toggle name follows ToggleContent changes without
    /// waiting for the popup to open — text outranks the default, and removing the text
    /// restores the localized default immediately; a TextBlock toggle content also counts
    /// as visible text (Label-in-Name).</summary>
    [Fact]
    public void PopupBox_toggle_name_follows_ToggleContent_changes()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var popupBox = new Crystal.UI.Controls.PopupBox { ToggleContent = "Settings" };
                popupBox.Style = theme[typeof(Crystal.UI.Controls.PopupBox)] as Style;
                popupBox.ApplyTemplate();

                var toggle = FindNamedToggle(popupBox);
                Assert.NotNull(toggle);
                Assert.True(string.IsNullOrWhiteSpace(
                    System.Windows.Automation.AutomationProperties.GetName(toggle)));

                popupBox.ToggleContent = null;
                StaRunner.PumpBackgroundPasses(1);
                StaRunner.PumpBackgroundPasses(1);
                Assert.Equal(Crystal.UI.Localization.CrystalStrings.PopupBoxMoreActions,
                    System.Windows.Automation.AutomationProperties.GetName(toggle));

                popupBox.ToggleContent = new System.Windows.Controls.TextBlock { Text = "Export" };
                StaRunner.PumpBackgroundPasses(1);
                StaRunner.PumpBackgroundPasses(1);
                Assert.True(string.IsNullOrWhiteSpace(
                    System.Windows.Automation.AutomationProperties.GetName(toggle)));
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });
    }

    /// <summary>Round-11 F11-I18N-01: the toggle name is re-read from CrystalStrings when the
    /// popup opens (the opened handler calls the same apply method invoked here), so a runtime
    /// culture switch is picked up instead of freezing the apply-time language.</summary>
    [Fact]
    public void PopupBox_toggle_name_is_reread_on_open_after_a_culture_switch()
    {
        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            var initialCulture = System.Globalization.CultureInfo.CurrentUICulture;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var popupBox = new Crystal.UI.Controls.PopupBox();
                popupBox.Style = theme[typeof(Crystal.UI.Controls.PopupBox)] as Style;
                popupBox.ApplyTemplate();

                var toggle = FindNamedToggle(popupBox);
                Assert.NotNull(toggle);
                var englishName = System.Windows.Automation.AutomationProperties.GetName(toggle);
                Assert.Equal(Crystal.UI.Localization.CrystalStrings.PopupBoxMoreActions, englishName);

                System.Globalization.CultureInfo.CurrentUICulture =
                    System.Globalization.CultureInfo.GetCultureInfo("de-DE");

                var apply = typeof(Crystal.UI.Controls.PopupBox).GetMethod(
                    "ApplyToggleAutomationName", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(apply);
                apply!.Invoke(popupBox, null);

                var germanName = System.Windows.Automation.AutomationProperties.GetName(toggle);
                Assert.Equal(Crystal.UI.Localization.CrystalStrings.PopupBoxMoreActions, germanName);
                Assert.NotEqual(englishName, germanName);
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentUICulture = initialCulture;
                ThemeManager.SetTheme(initial);
            }
        });
    }

    private static System.Windows.Controls.Primitives.ToggleButton? FindNamedToggle(DependencyObject root)
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if (child is FrameworkElement element && element.Name == "PART_Toggle")
                return element as System.Windows.Controls.Primitives.ToggleButton;
            var found = FindNamedToggle(child);
            if (found is not null)
                return found;
        }

        return null;
    }

    /// <summary>A delegating exemption is only valid while the host actually delegates:
    /// its theme style hides the host focus visual or keeps the host out of the tab order,
    /// or its items/headers draw focus themselves (round-10 F10-A11Y-05).</summary>
    [Fact]
    public void Delegating_focus_exemptions_hide_the_host_visual()
    {
        var itemByHost = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["System.Windows.Controls.ContextMenu"] = "System.Windows.Controls.MenuItem",
            ["System.Windows.Controls.DataGrid"] = "System.Windows.Controls.DataGridCell",
            ["System.Windows.Controls.Expander"] = "System.Windows.Controls.Primitives.ToggleButton",
            ["System.Windows.Controls.ListView"] = "System.Windows.Controls.ListViewItem",
            ["System.Windows.Controls.Menu"] = "System.Windows.Controls.MenuItem",
            ["System.Windows.Controls.TabControl"] = "System.Windows.Controls.TabItem",
            ["System.Windows.Controls.TreeView"] = "System.Windows.Controls.TreeViewItem",
            ["Crystal.UI.Controls.DialogHost"] = "System.Windows.Controls.Button",
            ["Crystal.UI.Controls.DrawerHost"] = "System.Windows.Controls.Button",
        };
        var failures = new List<string>();

        StaRunner.Run(() =>
        {
            var initial = ThemeManager.Theme;
            try
            {
                var theme = new CrystalTheme(CrystalThemeVariant.Light, includeControls: true);
                VisualTestHost.UseTheme(theme);

                var assembly = typeof(Crystal.UI.Controls.CrystalWindow).Assembly;
                Type? Resolve(string fullName) =>
                    typeof(System.Windows.Controls.Button).Assembly.GetType(fullName) ?? assembly.GetType(fullName);

                Style? ThemeStyleOf(Type type) => FindThemeStyle(theme, type);

                bool StyleSets(Style? style, DependencyProperty property, object? value)
                {
                    // Effective value (round-13 F13-A11Y-04): walk derived-first and take the
                    // first setter for the property (last setter wins within a style) \u2014 a base
                    // IsTabStop=False overridden to True derived-side no longer exempts the host.
                    for (var current = style; current is not null; current = current.BasedOn)
                    {
                        var setters = current.Setters;
                        for (var j = setters.Count - 1; j >= 0; j--)
                        {
                            if (setters[j] is Setter s && s.Property == property)
                            {
                                return Equals(s.Value, value);
                            }
                        }
                    }

                    return false;
                }

                bool ItemDrawsFocus(Type hostType)
                {
                    if (!itemByHost.TryGetValue(hostType.FullName!, out var itemName))
                        return false;

                    var itemType = Resolve(itemName);
                    if (itemType is null)
                        return false;

                    var itemStyle = ThemeStyleOf(itemType);
                    if (HasFocusVisual(itemStyle))
                        return true;

                    var itemTemplate = GetStyleTemplate(itemStyle);
                    if (itemTemplate is null)
                        return false;

                    // Same setter evidence as the host guard (round-11 F11-QA-09): a highlighted,
                    // selected or keyboard-focused trigger must actually draw something — a
                    // visible/opacity/border/background setter on a named element or on the item
                    // itself — over ALL MultiTrigger conditions, not just the first.
                    foreach (var trigger in itemTemplate.Triggers)
                    {
                        if (TriggerShowsTreatment(trigger,
                                p => p == System.Windows.Controls.MenuItem.IsHighlightedProperty
                                    || p == System.Windows.Controls.Primitives.Selector.IsSelectedProperty
                                    || IsFocusTriggerProperty(p),
                                allowSelfSetter: true))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                foreach (var name in _bclDelegatingExemptions.Concat(new[] { "Crystal.UI.Controls.DialogHost", "Crystal.UI.Controls.DrawerHost" }))
                {
                    var type = Resolve(name);
                    if (type is null)
                    {
                        failures.Add(name + ": type not found");
                        continue;
                    }

                    var style = ThemeStyleOf(type);
                    // Effective-value justification (round-13 F13-A11Y-04): StyleSets reads the
                    // derived-first effective value and ItemDrawsFocus requires the
                    // value-checked treatment, so no base-setter or inverted-trigger residue
                    // can satisfy this disjunction anymore.
                    var delegates =
                        StyleHidesFocusVisual(style)
                        || StyleSets(style, Control.IsTabStopProperty, false)
                        || StyleSets(style, UIElement.FocusableProperty, false)
                        || ItemDrawsFocus(type);

                    if (!delegates)
                    {
                        try
                        {
                            if (Activator.CreateInstance(type) is Control host)
                            {
                                if (style is not null)
                                    host.Style = style;
                                host.ApplyTemplate();
                                delegates = !host.IsTabStop || !host.Focusable;
                            }
                        }
                        catch
                        {
                            // Instantiation failure keeps the failure recorded below.
                        }
                    }

                    if (!delegates)
                    {
                        failures.Add(name + ": no delegating justification (style hides no host visual, host stays tabbable, items draw no focus)");
                    }
                }
            }
            finally
            {
                ThemeManager.SetTheme(initial);
            }
        });

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    /// <summary>A nameless PackIcon is decoration and leaves the automation tree
    /// (round-10 F10-A11Y-10); an explicitly named one keeps its peer and name.</summary>
    [Fact]
    public void Nameless_pack_icon_leaves_the_automation_tree()
    {
        StaRunner.Run(() =>
        {
            var icon = new Crystal.UI.Controls.PackIcon { Kind = Crystal.UI.Controls.PackIconKind.AArrowDown };
            var createPeer = typeof(Crystal.UI.Controls.PackIcon).GetMethod(
                "OnCreateAutomationPeer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.NotNull(createPeer);
            Assert.Null(createPeer!.Invoke(icon, null));

            System.Windows.Automation.AutomationProperties.SetName(icon, "Home icon");
            var peer = createPeer.Invoke(icon, null) as System.Windows.Automation.Peers.AutomationPeer;
            Assert.NotNull(peer);
            Assert.Equal("Home icon", peer!.GetName());
        });
    }

    private static bool HasOwnRing(Control control, Style? style)
    {
        // FindName does not search template names, so walk the realized template tree. A
        // PART_FocusRing element alone does not count: some trigger must actually show it
        // (setter evidence via TriggerShowsFocusTreatment, also for descendant element
        // styles — round-11 F11-QA-09 removed the any-focus-trigger short-circuit),
        // otherwise a permanently collapsed ring would pass.
        if (TreeShowsFocusTreatment(control))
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
                if (TriggerShowsFocusTreatment(trigger, template, style))
                    return true;
            }

            if (TreeShowsFocusTreatment(template.LoadContent()))
                return true;
        }

        return false;
    }
    // Descendant-element variant of the setter check (round-11 F11-QA-09): walks the tree and
    // requires TriggerShowsFocusTreatment evidence from some element's style — the removed
    // any-focus-trigger predicate let an unrelated IsKeyboardFocused setter (e.g. Opacity=0)
    // satisfy the built guard.
    private static bool TreeShowsFocusTreatment(DependencyObject? root)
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
                for (var style = element.Style; style is not null; style = style.BasedOn)
                {
                    foreach (var trigger in style.Triggers)
                    {
                        if (TriggerShowsFocusTreatment(trigger, GetStyleTemplate(style), style))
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
    [Fact]
    public void Sample_readme_names_the_real_controls()
    {
        // The sample README narrates its windows by control name (round-9 F9-UXW-03):
        // the names must stay the names the sample XAML actually gives those controls.
        var readme = File.ReadAllText(Path.Combine(RepoPaths.Root, "samples", "CrystalClashRevitDemo", "README.md"));
        Assert.Contains("Run clash search", readme);
        Assert.Contains("Rule settings", readme);
        Assert.Contains("Edit rules", readme);
        Assert.DoesNotContain("Run check", readme);
        // Round-29 F29-A11Y-02: ear item 8 (docs/A11Y-FOCUS.md) names the two Input demo
        // helper fields - pin their UniqueKeys, visible labels and helper forms so the
        // manual pass fixtures cannot silently rot.
        var inputView = File.ReadAllText(Path.Combine(RepoPaths.Root, "src", "Crystal.UI.Demo", "Views", "InputView.xaml"));
        Assert.Contains("UniqueKey=\"TextBox_HelperElement\"", inputView);
        Assert.Contains("UniqueKey=\"TextBox_HelperWhitespace\"", inputView);
        Assert.Contains("TextBoxAssist.Label=\"Element helper\"", inputView);
        Assert.Contains("TextBoxAssist.Label=\"Whitespace helper\"", inputView);
        Assert.Contains("<controls:TextBoxAssist.HelperText>", inputView);
        Assert.Contains("controls:TextBoxAssist.HelperText=\" \"", inputView);
    }
}
