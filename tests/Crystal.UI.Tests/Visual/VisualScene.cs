using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Scenes for the visual baselines: a fixed set of Crystal.UI controls,
/// built in code (no XAML) so that the rendering is deterministic.
/// </summary>
internal static class VisualScene
{
    public const double ShowcaseWidth = 640;
    public const double ShowcaseHeight = 360;

    public static FrameworkElement BuildShowcase()
    {
        var root = new Border
        {
            Width = ShowcaseWidth,
            Height = ShowcaseHeight,
            Padding = new Thickness(20),
        };
        root.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);

        var stack = new StackPanel { Orientation = Orientation.Vertical };
        root.Child = stack;

        var heading = new TextBlock { Text = "Crystal.UI — visual baseline" };
        heading.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.TextBlock.Heading");
        stack.Children.Add(heading);

        // Buttons — all main variants
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
        foreach (var (key, label) in new[]
                 {
                     ("Crystal.Button.Primary", "Primary"),
                     ("Crystal.Button.Secondary", "Secondary"),
                     ("Crystal.Button.Outline", "Outline"),
                     ("Crystal.Button.Ghost", "Ghost"),
                     ("Crystal.Button.Destructive", "Destructive"),
                 })
        {
            buttons.Children.Add(new Button
            {
                Content = label,
                Margin = new Thickness(0, 0, 8, 0),
                Style = (Style)root.FindResource(key),
            });
        }
        stack.Children.Add(buttons);

        // CheckBox / RadioButton
        var toggles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
        toggles.Children.Add(new CheckBox { Content = "Checked", IsChecked = true, Margin = new Thickness(0, 0, 12, 0) });
        toggles.Children.Add(new CheckBox { Content = "Unchecked", IsChecked = false, Margin = new Thickness(0, 0, 12, 0) });
        toggles.Children.Add(new RadioButton { Content = "Option A", IsChecked = true, GroupName = "visual", Margin = new Thickness(0, 0, 12, 0) });
        toggles.Children.Add(new RadioButton { Content = "Option B", GroupName = "visual" });
        stack.Children.Add(toggles);

        // TextBox with a label and a hint
        var textBox = new TextBox
        {
            Width = 240,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            Text = "Clash 001",
        };
        TextBoxAssist.SetLabel(textBox, "Clash ID");
        TextBoxAssist.SetHint(textBox, "Enter clash id...");
        stack.Children.Add(textBox);

        // ComboBox
        var combo = new ComboBox
        {
            Width = 200,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        combo.Items.Add("Revit");
        combo.Items.Add("IFC");
        combo.Items.Add("Navisworks");
        combo.SelectedIndex = 0;
        stack.Children.Add(combo);

        // Badge / Tag / PackIcon / ProgressBar
        var chips = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
        chips.Children.Add(new Badge
        {
            Value = "12",
            Variant = CrystalBadgeVariant.Destructive,
            Margin = new Thickness(0, 0, 10, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        chips.Children.Add(new Badge
        {
            Value = "OK",
            Variant = CrystalBadgeVariant.Success,
            Margin = new Thickness(0, 0, 10, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        chips.Children.Add(new Tag
        {
            Content = "Outline",
            Variant = TagVariant.Outline,
            Margin = new Thickness(0, 0, 8, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        chips.Children.Add(new Tag
        {
            Content = "Soft",
            Variant = TagVariant.Soft,
            Color = TagColor.Primary,
            Margin = new Thickness(0, 0, 8, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        chips.Children.Add(new PackIcon
        {
            Kind = PackIconKind.Search,
            Size = 16,
            Margin = new Thickness(0, 0, 8, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        chips.Children.Add(new ProgressBar
        {
            Value = 60,
            Width = 120,
            VerticalAlignment = VerticalAlignment.Center,
        });
        stack.Children.Add(chips);

        // Expander
        stack.Children.Add(new Expander
        {
            Header = "Expander header",
            IsExpanded = true,
            Margin = new Thickness(0, 12, 0, 0),
            Content = new TextBlock { Text = "Expander content" },
        });

        return root;
    }

    /// <summary>Disabled-controls scene: input, choice and button states with IsEnabled off (round-19 F19-QA-05).</summary>
    public static FrameworkElement BuildDisabled()
    {
        var root = new Border
        {
            Width = DisabledWidth,
            Height = DisabledHeight,
            Padding = new Thickness(20),
        };
        root.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);

        var stack = new StackPanel { Orientation = Orientation.Vertical };
        root.Child = stack;

        var heading = new TextBlock { Text = "Crystal.UI - disabled" };
        heading.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.TextBlock.Heading");
        stack.Children.Add(heading);

        var textBox = new TextBox
        {
            Width = 260,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            Text = "Duct 200",
            IsEnabled = false,
        };
        TextBoxAssist.SetLabel(textBox, "Element name");
        stack.Children.Add(textBox);

        var toggles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
        toggles.Children.Add(new CheckBox
        {
            Content = "Checked",
            IsChecked = true,
            IsEnabled = false,
            Margin = new Thickness(0, 0, 12, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        toggles.Children.Add(new CheckBox
        {
            Content = "Unchecked",
            IsChecked = false,
            IsEnabled = false,
            VerticalAlignment = VerticalAlignment.Center,
        });
        stack.Children.Add(toggles);

        var combo = new ComboBox
        {
            Width = 200,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            IsEnabled = false,
        };
        combo.Items.Add("Revit");
        combo.Items.Add("IFC");
        combo.SelectedIndex = 0;
        stack.Children.Add(combo);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };
        buttons.Children.Add(new Button
        {
            Content = "Apply",
            Style = (Style)root.FindResource("Crystal.Button.Primary"),
            IsEnabled = false,
            Margin = new Thickness(0, 0, 8, 0),
        });
        buttons.Children.Add(new Button
        {
            Content = "Cancel",
            Style = (Style)root.FindResource("Crystal.Button.Primary"),
            IsEnabled = false,
        });
        stack.Children.Add(buttons);

        return root;
    }

    /// <summary>Error-state scene: destructive-accented input border, message and action (round-19 F19-QA-05).</summary>
    public static FrameworkElement BuildError()
    {
        var root = new Border
        {
            Width = ErrorWidth,
            Height = ErrorHeight,
            Padding = new Thickness(20),
        };
        root.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);

        var stack = new StackPanel { Orientation = Orientation.Vertical };
        root.Child = stack;

        var heading = new TextBlock { Text = "Crystal.UI - error" };
        heading.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.TextBlock.Heading");
        stack.Children.Add(heading);

        var textBox = new TextBox
        {
            Width = 260,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            Text = "Duct ##",
            BorderThickness = new Thickness(2),
        };
        TextBoxAssist.SetLabel(textBox, "Element name");
        textBox.SetResourceReference(TextBox.BorderBrushProperty, CrystalThemeKeys.Brushes.Destructive);
        stack.Children.Add(textBox);

        var message = new TextBlock
        {
            Text = "Element name already exists.",
            Margin = new Thickness(0, 6, 0, 0),
        };
        message.SetResourceReference(TextBlock.ForegroundProperty, CrystalThemeKeys.Brushes.Destructive);
        stack.Children.Add(message);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };
        var delete = new Button
        {
            Content = "Delete",
            Style = (Style)root.FindResource("Crystal.Button.Primary"),
            Margin = new Thickness(0, 0, 8, 0),
        };
        delete.SetResourceReference(Button.ForegroundProperty, CrystalThemeKeys.Brushes.Destructive);
        buttons.Children.Add(delete);
        buttons.Children.Add(new Button
        {
            Content = "Cancel",
            Style = (Style)root.FindResource("Crystal.Button.Primary"),
        });
        stack.Children.Add(buttons);

        return root;
    }

    public const double DisabledWidth = 640;
    public const double DisabledHeight = 350;
    public const double ErrorWidth = 640;
    public const double ErrorHeight = 350;

    public const double InputsWidth = 640;
    public const double InputsHeight = 350;
    public const double ContentWidth = 640;
    public const double ContentHeight = 360;

    /// <summary>Input controls scene: TextBox, PasswordBox, switch, CheckBox, ComboBox and a button row.</summary>
    public static FrameworkElement BuildInputs()
    {
        var root = new Border
        {
            Width = InputsWidth,
            Height = InputsHeight,
            Padding = new Thickness(20),
        };
        root.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);

        var stack = new StackPanel { Orientation = Orientation.Vertical };
        root.Child = stack;

        var heading = new TextBlock { Text = "Crystal.UI — inputs" };
        heading.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.TextBlock.Heading");
        stack.Children.Add(heading);

        var textBox = new TextBox
        {
            Width = 260,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            Text = "Duct 200",
        };
        TextBoxAssist.SetLabel(textBox, "Element name");
        TextBoxAssist.SetHint(textBox, "Type to search...");
        stack.Children.Add(textBox);

        var password = new PasswordBox
        {
            Width = 260,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            Password = "Secret2026",
        };
        TextBoxAssist.SetLabel(password, "Password");
        TextBoxAssist.SetHint(password, "Enter a password...");
        stack.Children.Add(password);

        var toggles = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
        toggles.Children.Add(new CheckBox
        {
            Content = "Dark mode",
            IsChecked = true,
            Style = (Style)root.FindResource("Crystal.SwitchCheckBox"),
            Margin = new Thickness(0, 0, 12, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        toggles.Children.Add(new CheckBox
        {
            Content = "Enabled",
            IsChecked = true,
            Margin = new Thickness(0, 0, 12, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        toggles.Children.Add(new CheckBox
        {
            Content = "Disabled",
            IsEnabled = false,
            Margin = new Thickness(0, 0, 12, 0),
            VerticalAlignment = VerticalAlignment.Center,
        });
        stack.Children.Add(toggles);

        var combo = new ComboBox
        {
            Width = 200,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        combo.Items.Add("Revit");
        combo.Items.Add("IFC");
        combo.Items.Add("Navisworks");
        combo.SelectedIndex = 0;
        stack.Children.Add(combo);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };
        buttons.Children.Add(new Button
        {
            Content = "Apply",
            Style = (Style)root.FindResource("Crystal.Button.Primary"),
            Margin = new Thickness(0, 0, 8, 0),
        });
        buttons.Children.Add(new Button
        {
            Content = "Reset",
            Style = (Style)root.FindResource("Crystal.Button.Secondary"),
        });
        stack.Children.Add(buttons);

        return root;
    }

    /// <summary>Content controls scene: Card, TabControl, ListView and a ProgressBar in a two column layout.</summary>
    public static FrameworkElement BuildContent()
    {
        var root = new Border
        {
            Width = ContentWidth,
            Height = ContentHeight,
            Padding = new Thickness(20),
        };
        root.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        root.Child = grid;

        var left = new StackPanel { Orientation = Orientation.Vertical, Margin = new Thickness(0, 0, 12, 0) };
        grid.Children.Add(left);

        var heading = new TextBlock { Text = "Crystal.UI — content" };
        heading.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.TextBlock.Heading");
        left.Children.Add(heading);

        left.Children.Add(new Card
        {
            Header = "Clash summary",
            Content = new TextBlock { Text = "For review: 12 clashes on 3 floors." },
            Footer = "Updated 10:42",
            Margin = new Thickness(0, 12, 0, 0),
        });

        var tabs = new TabControl { Margin = new Thickness(0, 12, 0, 0), Height = 130 };
        tabs.Items.Add(new TabItem { Header = "Overview", Content = new TextBlock { Text = "Summary of the selection." } });
        tabs.Items.Add(new TabItem { Header = "Details", Content = new TextBlock { Text = "Element properties." } });
        tabs.SelectedIndex = 0;
        left.Children.Add(tabs);

        var right = new StackPanel { Orientation = Orientation.Vertical };
        Grid.SetColumn(right, 1);
        grid.Children.Add(right);

        var list = new ListView { Height = 150 };
        list.Items.Add("Wall 200 — Level 1");
        list.Items.Add("Duct 250 — Level 2");
        list.Items.Add("Door 900 — Level 1");
        list.SelectedIndex = 0;
        right.Children.Add(list);

        right.Children.Add(new ProgressBar
        {
            Value = 35,
            Width = 140,
            Margin = new Thickness(0, 12, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
        });

        return root;
    }
}
