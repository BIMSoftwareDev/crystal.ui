using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Crystal.UI.Controls;
using Crystal.UI.Theming;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Сцены для визуальных эталонов: фиксированный набор контролов Crystal.UI,
/// собранный в коде (без XAML) так, чтобы рендер был детерминированным.
/// </summary>
internal static class VisualScene
{
    public const double ShowcaseWidth = 640;
    public const double ShowcaseHeight = 360;

    public static FrameworkElement BuildShowcase(CrystalTheme theme)
    {
        var root = new Border
        {
            Width = ShowcaseWidth,
            Height = ShowcaseHeight,
            Padding = new Thickness(20),
        };
        root.Resources.MergedDictionaries.Add(theme);
        root.SetResourceReference(Border.BackgroundProperty, CrystalThemeKeys.Brushes.Background);

        var stack = new StackPanel { Orientation = Orientation.Vertical };
        root.Child = stack;

        var heading = new TextBlock { Text = "Crystal.UI — visual baseline" };
        heading.SetResourceReference(FrameworkElement.StyleProperty, "Crystal.TextBlock.Heading");
        stack.Children.Add(heading);

        // Кнопки — все основные варианты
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

        // TextBox с подписью и подсказкой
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
}
