using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Attached properties of a <c>TreeViewItem</c>: its corner radius, variant, size, the parts it shows and its depth and focus state.
    /// </summary>
    public static partial class TreeViewItemAssist
    {
        #region Synchronized Properties & Geometry

        /// <summary>
        /// Corner radius of the row of the tree view item, which also rounds the hover and selection backgrounds.
        /// </summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(_cornerRadiusDefault));

        /// <summary>
        /// Gets the value of the <c>CornerRadius</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CornerRadius)element.GetValue(CornerRadiusProperty);
        }

        /// <summary>
        /// Sets the value of the <c>CornerRadius</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerRadiusProperty, value);
        }

        /// <summary>
        /// Visual variant of the tree view item, which picks its hover, selection and text colors. Subtle by default.
        /// </summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(CrystalTreeVariant),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(CrystalTreeVariant.Subtle));

        /// <summary>
        /// Gets the value of the <c>Variant</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalTreeVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeVariant)element.GetValue(VariantProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Variant</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVariant(DependencyObject element, CrystalTreeVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        /// <summary>
        /// Size of the tree view item row, which sets its height and font size. Medium by default.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(CrystalTreeSize),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(CrystalTreeSize.Md));

        /// <summary>
        /// Gets the value of the <c>Size</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CrystalTreeSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (CrystalTreeSize)element.GetValue(SizeProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Size</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSize(DependencyObject element, CrystalTreeSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        /// <summary>
        /// Whether the row shows a hover background while the pointer is over it. <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty ShowHoverProperty =
            DependencyProperty.RegisterAttached(
                "ShowHover",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets the value of the <c>ShowHover</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowHover(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowHoverProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ShowHover</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowHover(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowHoverProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Whether the row shows a selected background while the item is selected. <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty ShowSelectedProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelected",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets the value of the <c>ShowSelected</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowSelected(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectedProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ShowSelected</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowSelected(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectedProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Whether a vertical marker is drawn at the leading edge of the selected row. <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty ShowSelectionIndicatorProperty =
            DependencyProperty.RegisterAttached(
                "ShowSelectionIndicator",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets the value of the <c>ShowSelectionIndicator</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowSelectionIndicator(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowSelectionIndicatorProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ShowSelectionIndicator</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowSelectionIndicator(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowSelectionIndicatorProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Whether the expand and collapse chevron is shown for a node that has children. <c>true</c> by default.
        /// </summary>
        public static readonly DependencyProperty ShowExpanderProperty =
            DependencyProperty.RegisterAttached(
                "ShowExpander",
                typeof(bool),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeViewAssist.BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets the value of the <c>ShowExpander</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowExpander(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(ShowExpanderProperty);
        }

        /// <summary>
        /// Sets the value of the <c>ShowExpander</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowExpander(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ShowExpanderProperty, TreeViewAssist.BooleanBoxes.Box(value));
        }

        /// <summary>
        /// When the trailing content of the row is shown: always or only while hovering or selected. Always by default.
        /// </summary>
        public static readonly DependencyProperty TrailingContentDisplayProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContentDisplay",
                typeof(TreeTrailingContentDisplay),
                typeof(TreeViewItemAssist),
                new PropertyMetadata(TreeTrailingContentDisplay.Always));

        /// <summary>
        /// Gets the value of the <c>TrailingContentDisplay</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static TreeTrailingContentDisplay GetTrailingContentDisplay(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (TreeTrailingContentDisplay)element.GetValue(TrailingContentDisplayProperty);
        }

        /// <summary>
        /// Sets the value of the <c>TrailingContentDisplay</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>
        /// Identifies the <c>Depth</c> attached property.
        /// </summary>
        public static readonly DependencyProperty DepthProperty = _depthPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>Depth</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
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

        /// <summary>
        /// Identifies the <c>IsKeyboardFocusVisible</c> attached property.
        /// </summary>
        public static readonly DependencyProperty IsKeyboardFocusVisibleProperty =
            _isKeyboardFocusVisiblePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the value of the <c>IsKeyboardFocusVisible</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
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
