using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Attached properties that control the behavior of a text field: validation state, focus ring, clear button, select all on focus and the resize grip.</summary>
    public static partial class TextBoxAssist
    {
        #region Behavior & States

        /// <summary>Identifies the <c>State</c> attached property.</summary>
        public static readonly DependencyProperty StateProperty =
            DependencyProperty.RegisterAttached(
                "State",
                typeof(TextBoxState),
                typeof(TextBoxAssist),
                new PropertyMetadata(TextBoxState.None));

        /// <summary>Sets the validation state of the field: none, error, warning or success.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetState(DependencyObject element, TextBoxState value) => element.SetValue(StateProperty, value);

        /// <summary>Gets the validation state of the field for the specified element; the default is <c>None</c>.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static TextBoxState GetState(DependencyObject element) => (TextBoxState)element.GetValue(StateProperty);

        /// <summary>Identifies the <c>ShowFocusRing</c> attached property.</summary>
        public static readonly DependencyProperty ShowFocusRingProperty =
            DependencyProperty.RegisterAttached(
                "ShowFocusRing",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(true));

        /// <summary>Sets whether the field draws its focus ring while it has keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetShowFocusRing(DependencyObject element, bool value) => element.SetValue(ShowFocusRingProperty, value);

        /// <summary>Gets whether the field draws its focus ring; the default is <c>true</c>.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetShowFocusRing(DependencyObject element) => (bool)element.GetValue(ShowFocusRingProperty);

        /// <summary>Identifies the <c>HasClearButton</c> attached property.</summary>
        public static readonly DependencyProperty HasClearButtonProperty =
            DependencyProperty.RegisterAttached(
                "HasClearButton",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        /// <summary>Sets whether the field shows the button that clears its text.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetHasClearButton(DependencyObject element, bool value) => element.SetValue(HasClearButtonProperty, value);

        /// <summary>Gets whether the field shows the clear text button; the default is <c>false</c>.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetHasClearButton(DependencyObject element) => (bool)element.GetValue(HasClearButtonProperty);

        /// <summary>Identifies the <c>SelectAllOnFocus</c> attached property.</summary>
        public static readonly DependencyProperty SelectAllOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "SelectAllOnFocus",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        /// <summary>Sets whether the whole text of the field is selected when it receives keyboard focus.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetSelectAllOnFocus(DependencyObject element, bool value) => element.SetValue(SelectAllOnFocusProperty, value);

        /// <summary>Gets whether the whole text is selected on focus; the default is <c>false</c>.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static bool GetSelectAllOnFocus(DependencyObject element) => (bool)element.GetValue(SelectAllOnFocusProperty);

        /// <summary>Identifies the <c>ResizeDirection</c> attached property.</summary>
        public static readonly DependencyProperty ResizeDirectionProperty =
            DependencyProperty.RegisterAttached(
                "ResizeDirection",
                typeof(ResizeDirection),
                typeof(TextBoxAssist),
                new FrameworkPropertyMetadata(ResizeDirection.None));

        /// <summary>Sets the axis the resize grip of the field changes: none, horizontal, vertical or both.</summary>
        /// <param name="element">The element whose attached property value is being set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetResizeDirection(DependencyObject element, ResizeDirection value) => element.SetValue(ResizeDirectionProperty, value);

        /// <summary>Gets the resize direction of the field for the specified element; the default is <c>None</c>.</summary>
        /// <param name="element">The element whose attached property value is being read.</param>
        public static ResizeDirection GetResizeDirection(DependencyObject element) => (ResizeDirection)element.GetValue(ResizeDirectionProperty);

        #endregion Behavior & States
        #region Class Event & Command Handlers

        private static void OnClearCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = sender is TextBox { IsEnabled: true, IsReadOnly: false, Text.Length: > 0 };
        }

        private static void OnClearCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is not TextBox { IsEnabled: true, IsReadOnly: false } textBox)
                return;

            textBox.SetCurrentValue(TextBox.TextProperty, string.Empty);
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            textBox.Focus();
        }

        private static void OnResizeThumbDragDelta(object sender, DragDeltaEventArgs e)
        {
            if (sender is not TextBox textBox ||
                e.OriginalSource is not Thumb { Name: ResizeThumbPartName } thumb ||
                !ReferenceEquals(thumb.TemplatedParent, textBox))
            {
                return;
            }

            var direction = GetResizeDirection(textBox);
            if (direction == ResizeDirection.None)
                return;

            if (direction is ResizeDirection.Both or ResizeDirection.Horizontal)
            {
                if (textBox.HorizontalAlignment == HorizontalAlignment.Stretch)
                    textBox.SetCurrentValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);

                var minWidth = Math.Max(48.0, textBox.MinWidth);
                var nextWidth = ClampDimension(textBox.ActualWidth + e.HorizontalChange, minWidth, textBox.MaxWidth);
                textBox.SetCurrentValue(FrameworkElement.WidthProperty, nextWidth);
            }

            if (direction is ResizeDirection.Both or ResizeDirection.Vertical)
            {
                if (textBox.VerticalAlignment == VerticalAlignment.Stretch)
                    textBox.SetCurrentValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Top);

                var fieldRoot = textBox.Template?.FindName(FieldRootPartName, textBox) as FrameworkElement;
                var chromeHeight = fieldRoot is not null
                    ? Math.Max(0.0, textBox.ActualHeight - fieldRoot.ActualHeight)
                    : 0.0;

                var minFieldHeight = Math.Max(24.0, GetFieldMinHeight(textBox));
                var minHeight = Math.Max(textBox.MinHeight, chromeHeight + minFieldHeight);
                var nextHeight = ClampDimension(textBox.ActualHeight + e.VerticalChange, minHeight, textBox.MaxHeight);
                textBox.SetCurrentValue(FrameworkElement.HeightProperty, nextHeight);
            }

            e.Handled = true;
        }

        private static void OnTextBoxGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is TextBox textBox && GetSelectAllOnFocus(textBox))
                textBox.SelectAll();
        }

        private static void OnTextBoxPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not TextBox textBox || !GetSelectAllOnFocus(textBox) || textBox.IsKeyboardFocusWithin)
                return;

            if (IsDescendantOfButtonBase(e.OriginalSource as DependencyObject, textBox))
                return;

            textBox.Focus();
            e.Handled = true;
        }

        private static bool IsDescendantOfButtonBase(DependencyObject? current, DependencyObject stopAt)
        {
            while (current is not null && !ReferenceEquals(current, stopAt))
            {
                if (current is ButtonBase or Thumb)
                    return true;

                current = current is Visual or System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        private static double ClampDimension(double value, double min, double max)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return min;

            var clamped = Math.Max(value, double.IsNaN(min) ? 0.0 : min);
            if (!double.IsNaN(max) && !double.IsPositiveInfinity(max))
                clamped = Math.Min(clamped, max);

            return clamped;
        }

        #endregion Class Event & Command Handlers
    }
}
