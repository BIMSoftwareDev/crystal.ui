using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class TreeViewItemAssist
    {
        #region Synchronized Properties & Geometry

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(_cornerRadiusDefault));

        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTreeVariant),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(CrystalTreeVariant.Subtle));

        public static CrystalTreeVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, CrystalTreeVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTreeSize),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(CrystalTreeSize.Md));

        public static CrystalTreeSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, CrystalTreeSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowSelectedProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelected",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowSelected(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectedProperty);
        }

        public static void SetShowSelected(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectedProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowExpanderProperty =
            DependencyProperty.RegisterAttached(
                "ShowExpander",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        public static bool GetShowExpander(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowExpanderProperty);
        }

        public static void SetShowExpander(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowExpanderProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TrailingContentDisplayProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentDisplay",
                typeof(TreeTrailingContentDisplay),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeTrailingContentDisplay.Always));

        public static TreeTrailingContentDisplay GetTrailingContentDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TreeTrailingContentDisplay)element.GetValue(TrailingContentDisplayProperty);
        }

        public static void SetTrailingContentDisplay(DependencyObject element, TreeTrailingContentDisplay value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TrailingContentDisplayProperty, value);
        }

        #endregion Synchronized Properties & Geometry
        #region Read-Only State (Depth & Keyboard FocusVisible)

        private static readonly DependencyPropertyKey _depthPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "Depth",
                typeof(int),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(0));

        public static readonly DependencyProperty DepthProperty = _depthPropertyKey.DependencyProperty;

        [Browsable(false)]
        public static int GetDepth(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (int)element.GetValue(DepthProperty);
        }

        internal static void SetDepth(DependencyObject element, int value)
            => element.SetValue(_depthPropertyKey, value);

        private static readonly DependencyPropertyKey _isKeyboardFocusVisiblePropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsKeyboardFocusVisible",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsKeyboardFocusVisibleProperty =
            _isKeyboardFocusVisiblePropertyKey.DependencyProperty;

        [Browsable(false)]
        public static bool GetIsKeyboardFocusVisible(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsKeyboardFocusVisibleProperty);
        }

        internal static void SetIsKeyboardFocusVisible(DependencyObject element, bool value)
            => element.SetValue(_isKeyboardFocusVisiblePropertyKey, TreeViewAssist.BooleanBoxes.Box(value));

        #endregion Read-Only State (Depth & Keyboard FocusVisible)
    }
}
