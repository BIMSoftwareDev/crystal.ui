using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public static partial class ResizeGripAssist
    {
        #region Appearance & Layout Properties

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(ResizeGripVariant),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripVariant.Dots));

        public static ResizeGripVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, ResizeGripVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ResizeGripSize),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripSize.Md));

        public static ResizeGripSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, ResizeGripSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        public static readonly DependencyProperty CornerProperty =
            DependencyProperty.RegisterAttached(
                "Corner",
                typeof(ResizeGripCorner),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripCorner.BottomRight));

        public static ResizeGripCorner GetCorner(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripCorner)element.GetValue(CornerProperty);
        }

        public static void SetCorner(DependencyObject element, ResizeGripCorner value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerProperty, value);
        }

        public static readonly DependencyProperty HoverForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverForeground",
                typeof(Brush),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        public static Brush? GetHoverForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverForegroundProperty);
        }

        public static void SetHoverForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverForegroundProperty, value);
        }

        public static readonly DependencyProperty ActiveForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ActiveForeground",
                typeof(Brush),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        public static Brush? GetActiveForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ActiveForegroundProperty);
        }

        public static void SetActiveForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ActiveForegroundProperty, value);
        }

        #endregion Appearance & Layout Properties
        #region Behavior & Target Properties

        public static readonly DependencyProperty ModeProperty =
            DependencyProperty.RegisterAttached(
                "Mode",
                typeof(ResizeGripMode),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripMode.Auto));

        public static ResizeGripMode GetMode(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripMode)element.GetValue(ModeProperty);
        }

        public static void SetMode(DependencyObject element, ResizeGripMode value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ModeProperty, value);
        }

        public static readonly DependencyProperty DirectionProperty =
            DependencyProperty.RegisterAttached(
                "Direction",
                typeof(ResizeGripDirection),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripDirection.Both));

        public static ResizeGripDirection GetDirection(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripDirection)element.GetValue(DirectionProperty);
        }

        public static void SetDirection(DependencyObject element, ResizeGripDirection value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DirectionProperty, value);
        }

        /// <summary>
        /// Целевой элемент для изменения размеров (например, многострочный TextBox, Card, Border или Popup).
        /// </summary>
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.RegisterAttached(
                "Target",
                typeof(FrameworkElement),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        public static FrameworkElement? GetTarget(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FrameworkElement?)element.GetValue(TargetProperty);
        }

        public static void SetTarget(DependencyObject element, FrameworkElement? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TargetProperty, value);
        }

        /// <summary>
        /// Автоматически скрывает ResizeGrip, когда родительское Window развёрнуто (Maximized)
        /// или не поддерживает изменение размера (NoResize / CanMinimize).
        /// </summary>
        public static readonly DependencyProperty AutoHideInWindowProperty =
            DependencyProperty.RegisterAttached(
                "AutoHideInWindow",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox, OnAutoHideInWindowChanged));

        public static bool GetAutoHideInWindow(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AutoHideInWindowProperty);
        }

        public static void SetAutoHideInWindow(DependencyObject element, bool value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(AutoHideInWindowProperty, BooleanBoxes.Box(value));
        }

        private static readonly DependencyProperty IsWindowResizeSuppressedInternalProperty =
            DependencyProperty.RegisterAttached(
                "IsWindowResizeSuppressedInternal",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox, OnIsWindowResizeSuppressedInternalChanged));

        private static readonly DependencyPropertyKey IsWindowResizeSuppressedPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsWindowResizeSuppressed",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsWindowResizeSuppressedProperty =
            IsWindowResizeSuppressedPropertyKey.DependencyProperty;

        public static bool GetIsWindowResizeSuppressed(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsWindowResizeSuppressedProperty);
        }

        private static void OnIsWindowResizeSuppressedInternalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            d.SetValue(IsWindowResizeSuppressedPropertyKey, BooleanBoxes.Box(e.NewValue is true));
        }

        private static void OnAutoHideInWindowChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not FrameworkElement element)
            {
                return;
            }

            if (e.NewValue is true)
            {
                var windowSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Window), 1);
                var multiBinding = new MultiBinding
                {
                    Converter = _windowResizeSuppressionConverter
                };
                multiBinding.Bindings.Add(new Binding(nameof(Window.WindowState))
                {
                    RelativeSource = windowSource,
                    FallbackValue = WindowState.Normal
                });
                multiBinding.Bindings.Add(new Binding(nameof(Window.ResizeMode))
                {
                    RelativeSource = windowSource,
                    FallbackValue = ResizeMode.CanResize
                });

                BindingOperations.SetBinding(element, IsWindowResizeSuppressedInternalProperty, multiBinding);
            }
            else
            {
                BindingOperations.ClearBinding(element, IsWindowResizeSuppressedInternalProperty);
                element.SetValue(IsWindowResizeSuppressedPropertyKey, BooleanBoxes.FalseBox);
            }
        }

        private static readonly DependencyPropertyKey IsDraggingPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsDragging",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty IsDraggingProperty =
            IsDraggingPropertyKey.DependencyProperty;

        public static bool GetIsDragging(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(IsDraggingProperty);
        }

        private static readonly DependencyProperty ActiveDragSessionProperty =
            DependencyProperty.RegisterAttached(
                "ActiveDragSession",
                typeof(ElementDragSession),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        #endregion Behavior & Target Properties
    }
}
