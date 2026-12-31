using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using System.Xml;
using Expression = System.Linq.Expressions.Expression;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties, commands and events for the ComboBox drop-down: its size, geometry and interactive brushes.</summary>
    public static partial class ComboBoxAssist
    {
        #region Size & Geometry

        /// <summary>Identifies the <c>Size</c> attached property.</summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ComboBoxSize),
                typeof(ComboBoxAssist),
                new PropertyMetadata(ComboBoxSize.Md));

        /// <summary>Sets the value of the <c>Size</c> attached property, the size of the drop-down field.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSize(DependencyObject element, ComboBoxSize value) => element.SetValue(SizeProperty, value);
        /// <summary>Gets the value of the <c>Size</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ComboBoxSize GetSize(DependencyObject element) => (ComboBoxSize)element.GetValue(SizeProperty);

        // Round-24 F24-CMP-01: the field minimum feeds MinHeight in the template;
        // negative or non-finite values reject at set time.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        /// <summary>Identifies the <c>FieldMinHeight</c> attached property.</summary>
        public static readonly DependencyProperty FieldMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "FieldMinHeight",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(32.0),
                IsValidNonNegativeDouble);

        /// <summary>Sets the value of the <c>FieldMinHeight</c> attached property, the minimum height of the field.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetFieldMinHeight(DependencyObject element, double value) => element.SetValue(FieldMinHeightProperty, value);
        /// <summary>Gets the value of the <c>FieldMinHeight</c> attached property for the specified element; 32 by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static double GetFieldMinHeight(DependencyObject element) => (double)element.GetValue(FieldMinHeightProperty);

        /// <summary>Identifies the <c>CornerRadius</c> attached property of the drop-down field surface.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new CornerRadius(6.0)));

        /// <summary>Sets the value of the <c>CornerRadius</c> attached property, the corner radius of the field surface.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);
        /// <summary>Gets the value of the <c>CornerRadius</c> attached property for the specified element; 6 by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        #endregion Size & Geometry
        #region Interactive Brushes & Focus Ring

        /// <summary>Identifies the <c>HoverBackground</c> attached property.</summary>
        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>HoverBackground</c> attached property, the background painted while the pointer is over the field.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);
        /// <summary>Gets the value of the <c>HoverBackground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        /// <summary>Identifies the <c>HoverBorderBrush</c> attached property.</summary>
        public static readonly DependencyProperty HoverBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "HoverBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>HoverBorderBrush</c> attached property, the border painted while the pointer is over the field.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHoverBorderBrush(DependencyObject element, Brush? value) => element.SetValue(HoverBorderBrushProperty, value);
        /// <summary>Gets the value of the <c>HoverBorderBrush</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHoverBorderBrush(DependencyObject element) => (Brush?)element.GetValue(HoverBorderBrushProperty);

        /// <summary>Identifies the <c>FocusedBackground</c> attached property.</summary>
        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>FocusedBackground</c> attached property, the background painted while the field has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetFocusedBackground(DependencyObject element, Brush? value) => element.SetValue(FocusedBackgroundProperty, value);
        /// <summary>Gets the value of the <c>FocusedBackground</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetFocusedBackground(DependencyObject element) => (Brush?)element.GetValue(FocusedBackgroundProperty);

        /// <summary>Identifies the <c>FocusedBorderBrush</c> attached property.</summary>
        public static readonly DependencyProperty FocusedBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>FocusedBorderBrush</c> attached property, the border painted while the field has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetFocusedBorderBrush(DependencyObject element, Brush? value) => element.SetValue(FocusedBorderBrushProperty, value);
        /// <summary>Gets the value of the <c>FocusedBorderBrush</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetFocusedBorderBrush(DependencyObject element) => (Brush?)element.GetValue(FocusedBorderBrushProperty);

        /// <summary>Identifies the <c>ShowFocusRing</c> attached property.</summary>
        public static readonly DependencyProperty ShowFocusRingProperty =
            DependencyProperty.RegisterAttached(
                "ShowFocusRing",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        /// <summary>Sets the value of the <c>ShowFocusRing</c> attached property, whether the field draws the focus ring.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetShowFocusRing(DependencyObject element, bool value) => element.SetValue(ShowFocusRingProperty, value);
        /// <summary>Gets the value of the <c>ShowFocusRing</c> attached property for the specified element; <c>true</c> by default.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowFocusRing(DependencyObject element) => (bool)element.GetValue(ShowFocusRingProperty);

        #endregion Interactive Brushes & Focus Ring
    }
}
