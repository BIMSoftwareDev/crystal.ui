using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TabItemAssist
    {
        #region Synchronized Variant, Size, Hover & CloseButtonDisplay

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTabVariant),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(CrystalTabVariant.Underlined));

        public static CrystalTabVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTabVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTabSize),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(CrystalTabSize.Md));

        public static CrystalTabSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTabSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.BooleanBoxes.TrueBox));

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, TabAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(null));

        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        public static readonly DependencyProperty CloseButtonDisplayProperty =
            DependencyProperty.RegisterAttached(
                "CloseButtonDisplay",
                typeof(TabCloseButtonDisplay),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabCloseButtonDisplay.Always));

        public static TabCloseButtonDisplay GetCloseButtonDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TabCloseButtonDisplay)element.GetValue(CloseButtonDisplayProperty);
        }

        public static void SetCloseButtonDisplay(DependencyObject element, TabCloseButtonDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseButtonDisplayProperty, value);
        }

        #endregion Synchronized Variant, Size, Hover & CloseButtonDisplay
    }
}
