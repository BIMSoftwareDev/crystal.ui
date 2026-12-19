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
    /// <summary>
    /// Attached properties and mouse handling that let a <c>ResizeGrip</c> resize its parent window or a target element.
    /// </summary>
    public static partial class ResizeGripAssist
    {
        #region Appearance & Layout Properties

        /// <summary>
        /// Identifies the <c>Variant</c> attached property.
        /// Default is <c>ResizeGripVariant.Dots</c>.
        /// </summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(ResizeGripVariant),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripVariant.Dots));

        /// <summary>
        /// Gets the value of the <c>Variant</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ResizeGripVariant GetVariant(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripVariant)element.GetValue(VariantProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Variant</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetVariant(DependencyObject element, ResizeGripVariant value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(VariantProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Size</c> attached property.
        /// Default is <c>ResizeGripSize.Md</c>.
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ResizeGripSize),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripSize.Md));

        /// <summary>
        /// Gets the value of the <c>Size</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ResizeGripSize GetSize(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripSize)element.GetValue(SizeProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Size</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetSize(DependencyObject element, ResizeGripSize value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(SizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Corner</c> attached property.
        /// Default is <c>ResizeGripCorner.BottomRight</c>.
        /// </summary>
        public static readonly DependencyProperty CornerProperty =
            DependencyProperty.RegisterAttached(
                "Corner",
                typeof(ResizeGripCorner),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripCorner.BottomRight));

        /// <summary>
        /// Gets the value of the <c>Corner</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ResizeGripCorner GetCorner(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripCorner)element.GetValue(CornerProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Corner</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetCorner(DependencyObject element, ResizeGripCorner value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(CornerProperty, value);
        }

        /// <summary>
        /// Identifies the attached property that holds the brush of the grip while the pointer is over it.
        /// </summary>
        public static readonly DependencyProperty HoverForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverForeground",
                typeof(Brush),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the brush of the grip while the pointer is over it.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetHoverForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(HoverForegroundProperty);
        }

        /// <summary>
        /// Sets the brush of the grip while the pointer is over it.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetHoverForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(HoverForegroundProperty, value);
        }

        /// <summary>
        /// Identifies the attached property that holds the brush of the grip while it is being dragged.
        /// </summary>
        public static readonly DependencyProperty ActiveForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ActiveForeground",
                typeof(Brush),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the brush of the grip while it is being dragged.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static Brush? GetActiveForeground(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (Brush?)element.GetValue(ActiveForegroundProperty);
        }

        /// <summary>
        /// Sets the brush of the grip while it is being dragged.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetActiveForeground(DependencyObject element, Brush? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ActiveForegroundProperty, value);
        }

        #endregion Appearance & Layout Properties
        #region Behavior & Target Properties

        /// <summary>
        /// Identifies the <c>Mode</c> attached property.
        /// Default is <c>ResizeGripMode.Auto</c>.
        /// </summary>
        public static readonly DependencyProperty ModeProperty =
            DependencyProperty.RegisterAttached(
                "Mode",
                typeof(ResizeGripMode),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripMode.Auto));

        /// <summary>
        /// Gets the value of the <c>Mode</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ResizeGripMode GetMode(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripMode)element.GetValue(ModeProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Mode</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetMode(DependencyObject element, ResizeGripMode value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(ModeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>Direction</c> attached property.
        /// Default is <c>ResizeGripDirection.Both</c>.
        /// </summary>
        public static readonly DependencyProperty DirectionProperty =
            DependencyProperty.RegisterAttached(
                "Direction",
                typeof(ResizeGripDirection),
                typeof(ResizeGripAssist),
                new FrameworkPropertyMetadata(ResizeGripDirection.Both));

        /// <summary>
        /// Gets the value of the <c>Direction</c> attached property for the specified element.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ResizeGripDirection GetDirection(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (ResizeGripDirection)element.GetValue(DirectionProperty);
        }

        /// <summary>
        /// Sets the value of the <c>Direction</c> attached property.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetDirection(DependencyObject element, ResizeGripDirection value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DirectionProperty, value);
        }

        /// <summary>
        /// Target element to resize (for example, a multiline TextBox, a Card, a Border or a Popup).
        /// </summary>
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.RegisterAttached(
                "Target",
                typeof(FrameworkElement),
                typeof(ResizeGripAssist),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets the element the grip resizes.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static FrameworkElement? GetTarget(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (FrameworkElement?)element.GetValue(TargetProperty);
        }

        /// <summary>
        /// Sets the element the grip resizes, for example a multiline text box, a card, a border or a popup.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
        public static void SetTarget(DependencyObject element, FrameworkElement? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(TargetProperty, value);
        }

        /// <summary>
        /// Automatically hides the ResizeGrip when the parent Window is maximized
        /// or does not support resizing (NoResize / CanMinimize).
        /// </summary>
        public static readonly DependencyProperty AutoHideInWindowProperty =
            DependencyProperty.RegisterAttached(
                "AutoHideInWindow",
                typeof(bool),
                typeof(ResizeGripAssist),
                new PropertyMetadata(BooleanBoxes.FalseBox, OnAutoHideInWindowChanged));

        /// <summary>
        /// Gets a value indicating whether the grip hides itself when the parent window is maximized or cannot be resized.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetAutoHideInWindow(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (bool)element.GetValue(AutoHideInWindowProperty);
        }

        /// <summary>
        /// Sets a value indicating whether the grip hides itself when the parent window is maximized or cannot be resized.
        /// </summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set on the attached property.</param>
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

        /// <summary>
        /// Identifies the read-only attached property that says whether resizing of the parent window is suppressed, because the window is maximized or its resize mode does not allow resizing.
        /// </summary>
        public static readonly DependencyProperty IsWindowResizeSuppressedProperty =
            IsWindowResizeSuppressedPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether resizing of the parent window is currently suppressed.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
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

        /// <summary>
        /// Identifies the read-only attached property that says whether a drag resize is in progress.
        /// </summary>
        public static readonly DependencyProperty IsDraggingProperty =
            IsDraggingPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets a value indicating whether the grip is being dragged right now.
        /// </summary>
        /// <param name="element">The element whose attached property value is being read.</param>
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
