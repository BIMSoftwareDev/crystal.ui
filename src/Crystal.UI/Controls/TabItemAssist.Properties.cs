using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties of a <c>TabItem</c> that mirror the variant, the size and the hover look of the tab
    /// and say when its close button is visible.
    /// </summary>
    public static partial class TabItemAssist
    {
        #region Synchronized Variant, Size, Hover & CloseButtonDisplay

        /// <summary>Identifies the attached property that holds the visual variant of the tab. Default is <c>Underlined</c>.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTabVariant),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(CrystalTabVariant.Underlined));

        /// <summary>Gets the visual variant of the tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalTabVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabVariant)element.GetValue(VariantProperty);
        }

        /// <summary>Sets the visual variant of the tab.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVariant(DependencyObject element, CrystalTabVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        /// <summary>Identifies the attached property that holds the size of the tab. Default is <c>Md</c>.</summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTabSize),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(CrystalTabSize.Md));

        /// <summary>Gets the size of the tab.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalTabSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTabSize)element.GetValue(SizeProperty);
        }

        /// <summary>Sets the size of the tab.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSize(DependencyObject element, CrystalTabSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        /// <summary>Identifies the attached property that says whether the tab shows a hover highlight. The default is <c>true</c>.</summary>
        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabAssist.BooleanBoxes.TrueBox));

        /// <summary>Gets whether the tab shows a hover highlight.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        /// <summary>Sets whether the tab shows a hover highlight.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, TabAssist.BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the attached property that holds the background brush of the tab while the pointer is over it.</summary>
        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets the background brush of the tab while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHoverBackground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverBackgroundProperty);
        }

        /// <summary>Sets the background brush of the tab while the pointer is over it.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHoverBackground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverBackgroundProperty, value);
        }

        /// <summary>Identifies the attached property that says when the close button of the tab is visible. Default is <c>Always</c>.</summary>
        public static readonly DependencyProperty CloseButtonDisplayProperty =
            DependencyProperty.RegisterAttached(
                "CloseButtonDisplay",
                typeof(TabCloseButtonDisplay),
                typeof(TabItemAssist),
                new FrameworkPropertyMetadata(TabCloseButtonDisplay.Always));

        /// <summary>Gets when the close button of the tab is visible.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static TabCloseButtonDisplay GetCloseButtonDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TabCloseButtonDisplay)element.GetValue(CloseButtonDisplayProperty);
        }

        /// <summary>Sets when the close button of the tab is visible.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCloseButtonDisplay(DependencyObject element, TabCloseButtonDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CloseButtonDisplayProperty, value);
        }

        #endregion Synchronized Variant, Size, Hover & CloseButtonDisplay
    }
}
