using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum TextBoxState
    {
        None,
        Error,
        Warning,
        Success
    }

    public enum TextBoxSize
    {
        Xs,
        Sm,
        Md,
        Lg
    }

    public enum ResizeDirection
    {
        None,
        Horizontal,
        Vertical,
        Both
    }

    public static class TextBoxAssist
    {
        internal const string FieldRootPartName = "PART_FieldRoot";
        internal const string ResizeThumbPartName = "PART_ResizeThumb";

        public static readonly RoutedUICommand ClearCommand = new("Clear", nameof(ClearCommand), typeof(TextBoxAssist));

        static TextBoxAssist()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(TextBox),
                new CommandBinding(ClearCommand, OnClearCommandExecuted, OnClearCommandCanExecute));

            EventManager.RegisterClassHandler(
                typeof(TextBox),
                Thumb.DragDeltaEvent,
                new DragDeltaEventHandler(OnResizeThumbDragDelta));

            EventManager.RegisterClassHandler(
                typeof(TextBox),
                UIElement.GotKeyboardFocusEvent,
                new KeyboardFocusChangedEventHandler(OnTextBoxGotKeyboardFocus));

            EventManager.RegisterClassHandler(
                typeof(TextBox),
                UIElement.PreviewMouseLeftButtonDownEvent,
                new MouseButtonEventHandler(OnTextBoxPreviewMouseLeftButtonDown));
        }

        #region Size & Geometry

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(TextBoxSize),
                typeof(TextBoxAssist),
                new PropertyMetadata(TextBoxSize.Md));

        public static void SetSize(DependencyObject element, TextBoxSize value) => element.SetValue(SizeProperty, value);

        public static TextBoxSize GetSize(DependencyObject element) => (TextBoxSize)element.GetValue(SizeProperty);

        public static readonly DependencyProperty FieldMinHeightProperty =
            DependencyProperty.RegisterAttached(
                "FieldMinHeight",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(32.0));

        public static void SetFieldMinHeight(DependencyObject element, double value) => element.SetValue(FieldMinHeightProperty, value);

        public static double GetFieldMinHeight(DependencyObject element) => (double)element.GetValue(FieldMinHeightProperty);

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(TextBoxAssist),
                new PropertyMetadata(new CornerRadius(6.0)));

        public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);

        public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);

        /// <summary>
        /// Сохранено для обратной совместимости: синхронизируется с <see cref="CornerRadiusProperty"/>.
        /// </summary>
        public static readonly DependencyProperty TextFieldCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "TextFieldCornerRadius",
                typeof(CornerRadius),
                typeof(TextBoxAssist),
                new PropertyMetadata(new CornerRadius(0.0), OnTextFieldCornerRadiusChanged));

        public static void SetTextFieldCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(TextFieldCornerRadiusProperty, value);

        public static CornerRadius GetTextFieldCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(TextFieldCornerRadiusProperty);

        private static void OnTextFieldCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => SetCornerRadius(d, (CornerRadius)e.NewValue);

        #endregion Size & Geometry

        #region Interactive Brushes

        public static readonly DependencyProperty HoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HoverBackground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBackground(DependencyObject element, Brush? value) => element.SetValue(HoverBackgroundProperty, value);

        public static Brush? GetHoverBackground(DependencyObject element) => (Brush?)element.GetValue(HoverBackgroundProperty);

        public static readonly DependencyProperty HoverBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "HoverBorderBrush",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHoverBorderBrush(DependencyObject element, Brush? value) => element.SetValue(HoverBorderBrushProperty, value);

        public static Brush? GetHoverBorderBrush(DependencyObject element) => (Brush?)element.GetValue(HoverBorderBrushProperty);

        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBackground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBackground(DependencyObject element, Brush? value) => element.SetValue(FocusedBackgroundProperty, value);

        public static Brush? GetFocusedBackground(DependencyObject element) => (Brush?)element.GetValue(FocusedBackgroundProperty);

        public static readonly DependencyProperty FocusedBorderBrushProperty =
            DependencyProperty.RegisterAttached(
                "FocusedBorderBrush",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetFocusedBorderBrush(DependencyObject element, Brush? value) => element.SetValue(FocusedBorderBrushProperty, value);

        public static Brush? GetFocusedBorderBrush(DependencyObject element) => (Brush?)element.GetValue(FocusedBorderBrushProperty);

        #endregion Interactive Brushes

        #region Header (Label, IsRequired, HeaderTrailingContent)

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.RegisterAttached(
                "Label",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetLabel(DependencyObject element, object? value) => element.SetValue(LabelProperty, value);

        public static object? GetLabel(DependencyObject element) => element.GetValue(LabelProperty);

        public static readonly DependencyProperty IsRequiredProperty =
            DependencyProperty.RegisterAttached(
                "IsRequired",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetIsRequired(DependencyObject element, bool value) => element.SetValue(IsRequiredProperty, value);

        public static bool GetIsRequired(DependencyObject element) => (bool)element.GetValue(IsRequiredProperty);

        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "HeaderTrailingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHeaderTrailingContent(DependencyObject element, object? value) => element.SetValue(HeaderTrailingContentProperty, value);

        public static object? GetHeaderTrailingContent(DependencyObject element) => element.GetValue(HeaderTrailingContentProperty);

        public static readonly DependencyProperty LabelMarginProperty =
            DependencyProperty.RegisterAttached(
                "LabelMargin",
                typeof(Thickness),
                typeof(TextBoxAssist),
                new PropertyMetadata(new Thickness(0, 0, 0, 6)));

        public static void SetLabelMargin(DependencyObject element, Thickness value) => element.SetValue(LabelMarginProperty, value);

        public static Thickness GetLabelMargin(DependencyObject element) => (Thickness)element.GetValue(LabelMarginProperty);

        public static readonly DependencyProperty LabelFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "LabelFontWeight",
                typeof(FontWeight),
                typeof(TextBoxAssist),
                new PropertyMetadata(FontWeights.Medium));

        public static void SetLabelFontWeight(DependencyObject element, FontWeight value) => element.SetValue(LabelFontWeightProperty, value);

        public static FontWeight GetLabelFontWeight(DependencyObject element) => (FontWeight)element.GetValue(LabelFontWeightProperty);

        #endregion Header (Label, IsRequired, HeaderTrailingContent)

        #region Hint (Placeholder)

        public static readonly DependencyProperty HintProperty =
            DependencyProperty.RegisterAttached(
                "Hint",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHint(DependencyObject element, object? value) => element.SetValue(HintProperty, value);

        public static object? GetHint(DependencyObject element) => element.GetValue(HintProperty);

        public static readonly DependencyProperty HintTemplateProperty =
            DependencyProperty.RegisterAttached(
                "HintTemplate",
                typeof(DataTemplate),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintTemplate(DependencyObject element, DataTemplate? value) => element.SetValue(HintTemplateProperty, value);

        public static DataTemplate? GetHintTemplate(DependencyObject element) => (DataTemplate?)element.GetValue(HintTemplateProperty);

        public static readonly DependencyProperty HintForegroundProperty =
            DependencyProperty.RegisterAttached(
                "HintForeground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHintForeground(DependencyObject element, Brush? value) => element.SetValue(HintForegroundProperty, value);

        public static Brush? GetHintForeground(DependencyObject element) => (Brush?)element.GetValue(HintForegroundProperty);

        public static readonly DependencyProperty HintOpacityProperty =
            DependencyProperty.RegisterAttached(
                "HintOpacity",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(1.0));

        public static void SetHintOpacity(DependencyObject element, double value) => element.SetValue(HintOpacityProperty, value);

        public static double GetHintOpacity(DependencyObject element) => (double)element.GetValue(HintOpacityProperty);

        public static readonly DependencyProperty HideHintOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "HideHintOnFocus",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetHideHintOnFocus(DependencyObject element, bool value) => element.SetValue(HideHintOnFocusProperty, value);

        public static bool GetHideHintOnFocus(DependencyObject element) => (bool)element.GetValue(HideHintOnFocusProperty);

        #endregion Hint (Placeholder)

        #region Icons, Prefix/Suffix & Custom Addons

        public static readonly DependencyProperty HasLeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasLeadingIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasLeadingIcon(DependencyObject element, bool value) => element.SetValue(HasLeadingIconProperty, value);

        public static bool GetHasLeadingIcon(DependencyObject element) => (bool)element.GetValue(HasLeadingIconProperty);

        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnLeadingIconChanged));

        public static void SetLeadingIcon(DependencyObject element, PackIconKind value) => element.SetValue(LeadingIconProperty, value);

        public static PackIconKind GetLeadingIcon(DependencyObject element) => (PackIconKind)element.GetValue(LeadingIconProperty);

        private static void OnLeadingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasLeadingIconProperty) == DependencyProperty.UnsetValue)
                SetHasLeadingIcon(d, true);
        }

        public static readonly DependencyProperty LeadingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIconSize",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(16.0));

        public static void SetLeadingIconSize(DependencyObject element, double value) => element.SetValue(LeadingIconSizeProperty, value);

        public static double GetLeadingIconSize(DependencyObject element) => (double)element.GetValue(LeadingIconSizeProperty);

        public static readonly DependencyProperty HasTrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "HasTrailingIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasTrailingIcon(DependencyObject element, bool value) => element.SetValue(HasTrailingIconProperty, value);

        public static bool GetHasTrailingIcon(DependencyObject element) => (bool)element.GetValue(HasTrailingIconProperty);

        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(default(PackIconKind), OnTrailingIconChanged));

        public static void SetTrailingIcon(DependencyObject element, PackIconKind value) => element.SetValue(TrailingIconProperty, value);

        public static PackIconKind GetTrailingIcon(DependencyObject element) => (PackIconKind)element.GetValue(TrailingIconProperty);

        private static void OnTrailingIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d.ReadLocalValue(HasTrailingIconProperty) == DependencyProperty.UnsetValue)
                SetHasTrailingIcon(d, true);
        }

        public static readonly DependencyProperty TrailingIconSizeProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIconSize",
                typeof(double),
                typeof(TextBoxAssist),
                new PropertyMetadata(16.0));

        public static void SetTrailingIconSize(DependencyObject element, double value) => element.SetValue(TrailingIconSizeProperty, value);

        public static double GetTrailingIconSize(DependencyObject element) => (double)element.GetValue(TrailingIconSizeProperty);

        public static readonly DependencyProperty IconForegroundProperty =
            DependencyProperty.RegisterAttached(
                "IconForeground",
                typeof(Brush),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetIconForeground(DependencyObject element, Brush? value) => element.SetValue(IconForegroundProperty, value);

        public static Brush? GetIconForeground(DependencyObject element) => (Brush?)element.GetValue(IconForegroundProperty);

        public static readonly DependencyProperty PrefixTextProperty =
            DependencyProperty.RegisterAttached(
                "PrefixText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetPrefixText(DependencyObject element, string? value) => element.SetValue(PrefixTextProperty, value);

        public static string? GetPrefixText(DependencyObject element) => (string?)element.GetValue(PrefixTextProperty);

        public static readonly DependencyProperty SuffixTextProperty =
            DependencyProperty.RegisterAttached(
                "SuffixText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetSuffixText(DependencyObject element, string? value) => element.SetValue(SuffixTextProperty, value);

        public static string? GetSuffixText(DependencyObject element) => (string?)element.GetValue(SuffixTextProperty);

        public static readonly DependencyProperty LeadingContentProperty =
            DependencyProperty.RegisterAttached(
                "LeadingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetLeadingContent(DependencyObject element, object? value) => element.SetValue(LeadingContentProperty, value);

        public static object? GetLeadingContent(DependencyObject element) => element.GetValue(LeadingContentProperty);

        public static readonly DependencyProperty TrailingContentProperty =
            DependencyProperty.RegisterAttached(
                "TrailingContent",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetTrailingContent(DependencyObject element, object? value) => element.SetValue(TrailingContentProperty, value);

        public static object? GetTrailingContent(DependencyObject element) => element.GetValue(TrailingContentProperty);

        #endregion Icons, Prefix/Suffix & Custom Addons

        #region Footer (HelperText, Validation, CharacterCounter)

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(object),
                typeof(TextBoxAssist),
                new PropertyMetadata(null));

        public static void SetHelperText(DependencyObject element, object? value) => element.SetValue(HelperTextProperty, value);

        public static object? GetHelperText(DependencyObject element) => element.GetValue(HelperTextProperty);

        public static readonly DependencyProperty HelperTextMarginProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextMargin",
                typeof(Thickness),
                typeof(TextBoxAssist),
                new PropertyMetadata(new Thickness(0, 6, 0, 0)));

        public static void SetHelperTextMargin(DependencyObject element, Thickness value) => element.SetValue(HelperTextMarginProperty, value);

        public static Thickness GetHelperTextMargin(DependencyObject element) => (Thickness)element.GetValue(HelperTextMarginProperty);

        public static readonly DependencyProperty HelperTextFontWeightProperty =
            DependencyProperty.RegisterAttached(
                "HelperTextFontWeight",
                typeof(FontWeight),
                typeof(TextBoxAssist),
                new PropertyMetadata(FontWeights.Regular));

        public static void SetHelperTextFontWeight(DependencyObject element, FontWeight value) => element.SetValue(HelperTextFontWeightProperty, value);

        public static FontWeight GetHelperTextFontWeight(DependencyObject element) => (FontWeight)element.GetValue(HelperTextFontWeightProperty);

        public static readonly DependencyProperty CharacterCounterVisibilityProperty =
            DependencyProperty.RegisterAttached(
                "CharacterCounterVisibility",
                typeof(Visibility),
                typeof(TextBoxAssist),
                new PropertyMetadata(Visibility.Collapsed));

        public static void SetCharacterCounterVisibility(DependencyObject element, Visibility value) => element.SetValue(CharacterCounterVisibilityProperty, value);

        public static Visibility GetCharacterCounterVisibility(DependencyObject element) => (Visibility)element.GetValue(CharacterCounterVisibilityProperty);

        public static readonly DependencyProperty ShowValidationErrorProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationError",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowValidationError(DependencyObject element, bool value) => element.SetValue(ShowValidationErrorProperty, value);

        public static bool GetShowValidationError(DependencyObject element) => (bool)element.GetValue(ShowValidationErrorProperty);

        public static readonly DependencyProperty ShowValidationIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowValidationIcon",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetShowValidationIcon(DependencyObject element, bool value) => element.SetValue(ShowValidationIconProperty, value);

        public static bool GetShowValidationIcon(DependencyObject element) => (bool)element.GetValue(ShowValidationIconProperty);

        #endregion Footer (HelperText, Validation, CharacterCounter)

        #region Behavior & States

        public static readonly DependencyProperty StateProperty =
            DependencyProperty.RegisterAttached(
                "State",
                typeof(TextBoxState),
                typeof(TextBoxAssist),
                new PropertyMetadata(TextBoxState.None));

        public static void SetState(DependencyObject element, TextBoxState value) => element.SetValue(StateProperty, value);

        public static TextBoxState GetState(DependencyObject element) => (TextBoxState)element.GetValue(StateProperty);

        public static readonly DependencyProperty ShowFocusRingProperty =
            DependencyProperty.RegisterAttached(
                "ShowFocusRing",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(true));

        public static void SetShowFocusRing(DependencyObject element, bool value) => element.SetValue(ShowFocusRingProperty, value);

        public static bool GetShowFocusRing(DependencyObject element) => (bool)element.GetValue(ShowFocusRingProperty);

        public static readonly DependencyProperty HasClearButtonProperty =
            DependencyProperty.RegisterAttached(
                "HasClearButton",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetHasClearButton(DependencyObject element, bool value) => element.SetValue(HasClearButtonProperty, value);

        public static bool GetHasClearButton(DependencyObject element) => (bool)element.GetValue(HasClearButtonProperty);

        public static readonly DependencyProperty SelectAllOnFocusProperty =
            DependencyProperty.RegisterAttached(
                "SelectAllOnFocus",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static void SetSelectAllOnFocus(DependencyObject element, bool value) => element.SetValue(SelectAllOnFocusProperty, value);

        public static bool GetSelectAllOnFocus(DependencyObject element) => (bool)element.GetValue(SelectAllOnFocusProperty);

        public static readonly DependencyProperty ResizeDirectionProperty =
            DependencyProperty.RegisterAttached(
                "ResizeDirection",
                typeof(ResizeDirection),
                typeof(TextBoxAssist),
                new FrameworkPropertyMetadata(ResizeDirection.None));

        public static void SetResizeDirection(DependencyObject element, ResizeDirection value) => element.SetValue(ResizeDirectionProperty, value);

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

    #region Lightweight Singleton Converters

    public sealed class ObjectNotNullOrEmptyToVisibilityConverter : IValueConverter
    {
        public static readonly ObjectNotNullOrEmptyToVisibilityConverter Instance = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is null)
                return Visibility.Collapsed;

            if (value is string text && string.IsNullOrEmpty(text))
                return Visibility.Collapsed;

            return Visibility.Visible;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    public sealed class ContentToElementVerticalAlignmentConverter : IValueConverter
    {
        public static readonly ContentToElementVerticalAlignmentConverter Instance = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is VerticalAlignment alignment && alignment != VerticalAlignment.Stretch
                ? alignment
                : VerticalAlignment.Center;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    public sealed class CornerRadiusOffsetConverter : IValueConverter
    {
        public static readonly CornerRadiusOffsetConverter Instance = new();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not CornerRadius radius)
                return new CornerRadius(0);

            var offset = 3.0;
            if (parameter is double d)
                offset = d;
            else if (parameter is string s && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                offset = parsed;

            return new CornerRadius(
                Math.Max(0, radius.TopLeft + offset),
                Math.Max(0, radius.TopRight + offset),
                Math.Max(0, radius.BottomRight + offset),
                Math.Max(0, radius.BottomLeft + offset));
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }

    public sealed class TextBoxCharacterCounterConverter : IMultiValueConverter
    {
        public static readonly TextBoxCharacterCounterConverter Instance = new();

        public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
        {
            var length = values.Length > 0
                ? values[0] switch
                {
                    string text => text.Length,
                    int count => count,
                    _ => 0
                }
                : 0;

            var maxLength = values.Length > 1 && values[1] is int max ? max : 0;

            return maxLength > 0
                ? $"{length} / {maxLength}"
                : length.ToString(CultureInfo.InvariantCulture);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    public sealed class FirstValidationErrorConverter : IMultiValueConverter
    {
        public static readonly FirstValidationErrorConverter Instance = new();

        public object? Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] is not true)
                return null;

            return values[1] is IList<ValidationError> { Count: > 0 } errors
                ? errors[0].ErrorContent
                : null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    #endregion Lightweight Singleton Converters
}