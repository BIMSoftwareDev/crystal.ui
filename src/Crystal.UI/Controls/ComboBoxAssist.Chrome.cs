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
    public static partial class ComboBoxAssist
    {
        #region Size & Geometry

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ComboBoxSize),
                typeof(ComboBoxAssist),
                new PropertyMetadata(ComboBoxSize.Md));

        public static void SetSize(DependencyObject element, ComboBoxSize value) => element.SetValue(SizeProperty, value);
        public static ComboBoxSize GetSize(DependencyObject element) => (ComboBoxSize)element.GetValue(SizeProperty);

        public static readonly DependencyProperty FieldMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "FieldMinHeight",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(32.0));

        public static void SetFieldMinHeight(DependencyObject element, double value) => element.SetValue(FieldMinHeightProperty, value);
        public static double GetFieldMinHeight(DependencyObject element) => (double)element.GetValue(FieldMinHeightProperty);

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ComboBoxAssist),
                new PropertyMetadata(new CornerRadius(6.0)));

        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);
        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        #endregion Size & Geometry
        #region Interactive Brushes & Focus Ring

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);
        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        public static readonly DependencyProperty HoverBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "HoverBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBorderBrush(DependencyObject element, Brush? value) => element.SetValue(HoverBorderBrushProperty, value);
        public static Brush? GetHoverBorderBrush(DependencyObject element) => (Brush?)element.GetValue(HoverBorderBrushProperty);

        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBackground",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBackground(DependencyObject element, Brush? value) => element.SetValue(FocusedBackgroundProperty, value);
        public static Brush? GetFocusedBackground(DependencyObject element) => (Brush?)element.GetValue(FocusedBackgroundProperty);

        public static readonly DependencyProperty FocusedBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBorderBrush",
                typeof(Brush),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBorderBrush(DependencyObject element, Brush? value) => element.SetValue(FocusedBorderBrushProperty, value);
        public static Brush? GetFocusedBorderBrush(DependencyObject element) => (Brush?)element.GetValue(FocusedBorderBrushProperty);

        public static readonly DependencyProperty ShowFocusRingProperty =
            DependencyProperty.RegisterAttached(
                "ShowFocusRing",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowFocusRing(DependencyObject element, bool value) => element.SetValue(ShowFocusRingProperty, value);
        public static bool GetShowFocusRing(DependencyObject element) => (bool)element.GetValue(ShowFocusRingProperty);

        #endregion Interactive Brushes & Focus Ring
    }
}
