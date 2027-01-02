using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Progress indicator with an optional title, message, percentage text, counter and cancel button; it derives
    /// from <c>RangeBase</c>, so <c>Value</c>, <c>Minimum</c> and <c>Maximum</c> drive the progress.
    /// </summary>
    [TemplatePart(Name = PartProgressBarName, Type = typeof(ProgressBar))]
    public class ProgressControl : RangeBase
    {
        /// <summary>Name of the template part that is the inner progress bar.</summary>
        public const string PartProgressBarName = "PART_ProgressBar";

        private const string PartCancelButtonName = "PART_CancelButton";

        private string? _badPercentageFormat;

        private Button? _cancelButton;

        /// <summary>Gets the inner progress bar taken from the template, if the template provides one.</summary>
        public ProgressBar? ProgressBar { get; private set; }

        #region IsIndeterminate

        /// <summary>Identifies the <c>IsIndeterminate</c> dependency property.</summary>
        public static readonly DependencyProperty IsIndeterminateProperty =
            DependencyProperty.Register(
                nameof(IsIndeterminate),
                typeof(bool),
                typeof(ProgressControl),
                new PropertyMetadata(false, OnPercentageSourceChanged));

        /// <summary>Gets or sets whether the progress is indeterminate: the bar animates and no percentage is shown. Default is <c>false</c>.</summary>
        public bool IsIndeterminate
        {
            get => (bool)GetValue(IsIndeterminateProperty);
            set => SetValue(IsIndeterminateProperty, value);
        }

        #endregion IsIndeterminate

        #region Variant & Size & SmoothAnimation

        /// <summary>Identifies the <c>Variant</c> dependency property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(CrystalProgressVariant),
                typeof(ProgressControl),
                new PropertyMetadata(CrystalProgressVariant.Default));

        /// <summary>Gets or sets the visual variant of the progress bar. Default is <c>CrystalProgressVariant.Default</c>.</summary>
        public CrystalProgressVariant Variant
        {
            get => (CrystalProgressVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>Identifies the <c>ProgressSize</c> dependency property.</summary>
        public static readonly DependencyProperty ProgressSizeProperty =
            DependencyProperty.Register(
                nameof(ProgressSize),
                typeof(CrystalProgressSize),
                typeof(ProgressControl),
                new PropertyMetadata(CrystalProgressSize.Md));

        /// <summary>Gets or sets the size of the progress indicator. Default is <c>CrystalProgressSize.Md</c>.</summary>
        public CrystalProgressSize ProgressSize
        {
            get => (CrystalProgressSize)GetValue(ProgressSizeProperty);
            set => SetValue(ProgressSizeProperty, value);
        }

        /// <summary>Identifies the <c>IsSmoothAnimationEnabled</c> dependency property.</summary>
        public static readonly DependencyProperty IsSmoothAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsSmoothAnimationEnabled),
                typeof(bool),
                typeof(ProgressControl),
                new PropertyMetadata(true));

        /// <summary>Gets or sets whether the bar moves smoothly to a new value. The default is <c>true</c>.</summary>
        public bool IsSmoothAnimationEnabled
        {
            get => (bool)GetValue(IsSmoothAnimationEnabledProperty);
            set => SetValue(IsSmoothAnimationEnabledProperty, value);
        }

        #endregion Variant & Size & SmoothAnimation

        #region Title & Message

        /// <summary>Identifies the <c>Title</c> dependency property.</summary>
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the title shown above the progress bar.</summary>
        public object? Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        /// <summary>Identifies the <c>TitleTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty TitleTemplateProperty =
            DependencyProperty.Register(
                nameof(TitleTemplate),
                typeof(DataTemplate),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the template used to display the title.</summary>
        public DataTemplate? TitleTemplate
        {
            get => (DataTemplate?)GetValue(TitleTemplateProperty);
            set => SetValue(TitleTemplateProperty, value);
        }

        /// <summary>Identifies the <c>Message</c> dependency property.</summary>
        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the message shown under the progress bar.</summary>
        public object? Message
        {
            get => GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        /// <summary>Identifies the <c>MessageTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty MessageTemplateProperty =
            DependencyProperty.Register(
                nameof(MessageTemplate),
                typeof(DataTemplate),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the template used to display the message.</summary>
        public DataTemplate? MessageTemplate
        {
            get => (DataTemplate?)GetValue(MessageTemplateProperty);
            set => SetValue(MessageTemplateProperty, value);
        }

        #endregion Title & Message

        #region Percentage & Counter

        /// <summary>Identifies the <c>Percentage</c> dependency property.</summary>
        public static readonly DependencyProperty PercentageProperty =
            DependencyProperty.Register(
                nameof(Percentage),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null, OnPercentageSourceChanged));

        /// <summary>
        /// Custom percentage content (when set, it overrides the automatic calculation).
        /// </summary>
        public object? Percentage
        {
            get => GetValue(PercentageProperty);
            set => SetValue(PercentageProperty, value);
        }

        /// <summary>Identifies the <c>ShowPercentage</c> dependency property.</summary>
        public static readonly DependencyProperty ShowPercentageProperty =
            DependencyProperty.Register(
                nameof(ShowPercentage),
                typeof(bool),
                typeof(ProgressControl),
                new PropertyMetadata(false, OnPercentageSourceChanged));

        /// <summary>
        /// Automatically compute and show the completion percentage (when <c>IsIndeterminate == false</c>),
        /// when the <see cref="Percentage"/> property is not set manually.
        /// </summary>
        public bool ShowPercentage
        {
            get => (bool)GetValue(ShowPercentageProperty);
            set => SetValue(ShowPercentageProperty, value);
        }

        /// <summary>Identifies the <c>PercentageStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty PercentageStringFormatProperty =
            DependencyProperty.Register(
                nameof(PercentageStringFormat),
                typeof(string),
                typeof(ProgressControl),
                new PropertyMetadata(null, OnPercentageSourceChanged));

        /// <summary>Gets or sets the format string of the percentage text. When null or empty, the culture percent pattern (P0) is used. A custom format receives the percentage on a 0–100 scale (42.5, not 0.425).</summary>
        public string PercentageStringFormat
        {
            get => (string)GetValue(PercentageStringFormatProperty);
            set => SetValue(PercentageStringFormatProperty, value);
        }

        private static readonly DependencyPropertyKey ComputedPercentagePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ComputedPercentage),
                typeof(double),
                typeof(ProgressControl),
                new PropertyMetadata(0.0));

        /// <summary>Identifies the <c>ComputedPercentage</c> read-only dependency property.</summary>
        public static readonly DependencyProperty ComputedPercentageProperty =
            ComputedPercentagePropertyKey.DependencyProperty;

        /// <summary>Gets the completion percentage computed from <c>Value</c>, <c>Minimum</c> and <c>Maximum</c>.</summary>
        public double ComputedPercentage
        {
            get => (double)GetValue(ComputedPercentageProperty);
            private set => SetValue(ComputedPercentagePropertyKey, value);
        }

        private static readonly DependencyPropertyKey DisplayPercentagePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(DisplayPercentage),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Identifies the <c>DisplayPercentage</c> read-only dependency property.</summary>
        public static readonly DependencyProperty DisplayPercentageProperty =
            DisplayPercentagePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the content shown as the percentage text: the custom <c>Percentage</c> when it is set, the formatted
        /// computed percentage when <c>ShowPercentage</c> is set, otherwise <c>null</c>.
        /// </summary>
        public object? DisplayPercentage
        {
            get => GetValue(DisplayPercentageProperty);
            private set => SetValue(DisplayPercentagePropertyKey, value);
        }

        /// <summary>Identifies the <c>Counter</c> dependency property.</summary>
        public static readonly DependencyProperty CounterProperty =
            DependencyProperty.Register(
                nameof(Counter),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the counter shown next to the progress bar, such as the count of processed items.</summary>
        public object? Counter
        {
            get => GetValue(CounterProperty);
            set => SetValue(CounterProperty, value);
        }

        #endregion Percentage & Counter

        #region Cancel Button

        /// <summary>Identifies the <c>ShowCancelButton</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCancelButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCancelButton),
                typeof(bool),
                typeof(ProgressControl),
                new PropertyMetadata(false));

        /// <summary>Gets or sets whether the cancel button is shown. Default is <c>false</c>.</summary>
        public bool ShowCancelButton
        {
            get => (bool)GetValue(ShowCancelButtonProperty);
            set => SetValue(ShowCancelButtonProperty, value);
        }

        /// <summary>Identifies the <c>CancelButtonContent</c> dependency property.</summary>
        public static readonly DependencyProperty CancelButtonContentProperty =
            DependencyProperty.Register(
                nameof(CancelButtonContent),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null, OnCancelButtonContentChanged));

        /// <summary>Gets or sets the content of the cancel button; <c>null</c> (the default) shows the localized cancel caption, resolved at the template part so a runtime culture switch is picked up (round-12 F12-CMP-13).</summary>
        public object? CancelButtonContent
        {
            get => GetValue(CancelButtonContentProperty);
            set => SetValue(CancelButtonContentProperty, value);
        }

        /// <summary>Identifies the <c>CancelCommand</c> dependency property.</summary>
        public static readonly DependencyProperty CancelCommandProperty =
            DependencyProperty.Register(
                nameof(CancelCommand),
                typeof(ICommand),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the command executed by the cancel button.</summary>
        public ICommand? CancelCommand
        {
            get => (ICommand?)GetValue(CancelCommandProperty);
            set => SetValue(CancelCommandProperty, value);
        }

        /// <summary>Identifies the <c>CancelCommandParameter</c> dependency property.</summary>
        public static readonly DependencyProperty CancelCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CancelCommandParameter),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the parameter passed to the cancel command.</summary>
        public object? CancelCommandParameter
        {
            get => GetValue(CancelCommandParameterProperty);
            set => SetValue(CancelCommandParameterProperty, value);
        }

        #endregion Cancel Button

        static ProgressControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(ProgressControl),
                new FrameworkPropertyMetadata(typeof(ProgressControl)));

            MinimumProperty.OverrideMetadata(
                typeof(ProgressControl),
                new FrameworkPropertyMetadata(0.0));

            MaximumProperty.OverrideMetadata(
                typeof(ProgressControl),
                new FrameworkPropertyMetadata(100.0));

            FocusableProperty.OverrideMetadata(
                typeof(ProgressControl),
                new FrameworkPropertyMetadata(false));
        }

        /// <summary>Initializes a new instance of the <c>ProgressControl</c> class.</summary>
        public ProgressControl()
        {
            UpdatePercentageState();
        }

        private static void OnCancelButtonContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ProgressControl control)
            {
                control.RefreshCancelButtonContent();
            }
        }

        // The cancel caption is resolved at the template part, not coerced into the DP value
        // (round-12 F12-CMP-13): null means "the localized default", an explicit empty content
        // stays empty, and the caption is re-read on DP change / template apply / progress
        // updates so a runtime culture switch is picked up instead of freezing the
        // construction-time caption.
        private void RefreshCancelButtonContent()
        {
            _cancelButton ??= GetTemplateChild(PartCancelButtonName) as Button;
            if (_cancelButton is not null)
            {
                _cancelButton.Content = CancelButtonContent ?? CrystalStrings.ProgressCancel;
            }
        }

        /// <summary>Applies the template and takes the inner progress bar part.</summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            ProgressBar = GetTemplateChild(PartProgressBarName) as ProgressBar;
            _cancelButton = GetTemplateChild(PartCancelButtonName) as Button;
            RefreshCancelButtonContent();
        }

        /// <summary>Updates the computed percentage after the minimum changed.</summary>
        /// <param name="oldMinimum">The previous minimum value.</param>
        /// <param name="newMinimum">The new minimum value.</param>
        protected override void OnMinimumChanged(double oldMinimum, double newMinimum)
        {
            base.OnMinimumChanged(oldMinimum, newMinimum);
            UpdatePercentageState();
        }

        /// <summary>Updates the computed percentage after the maximum changed.</summary>
        /// <param name="oldMaximum">The previous maximum value.</param>
        /// <param name="newMaximum">The new maximum value.</param>
        protected override void OnMaximumChanged(double oldMaximum, double newMaximum)
        {
            base.OnMaximumChanged(oldMaximum, newMaximum);
            UpdatePercentageState();
        }

        /// <summary>Updates the computed percentage after the value changed.</summary>
        /// <param name="oldValue">The previous value of the range.</param>
        /// <param name="newValue">The new value of the range.</param>
        protected override void OnValueChanged(double oldValue, double newValue)
        {
            base.OnValueChanged(oldValue, newValue);
            UpdatePercentageState();
        }

        private static void OnPercentageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ProgressControl control)
                control.UpdatePercentageState();
        }

        private void UpdatePercentageState()
        {
            var min = Minimum;
            var max = Maximum;
            var val = Value;

            var percent = (max > min && !double.IsNaN(val) && !double.IsInfinity(val))
                ? ((Clamp(val, min, max) - min) / (max - min)) * 100.0
                : 0.0;

            ComputedPercentage = percent;
            RefreshCancelButtonContent();

            if (Percentage is not null)
            {
                DisplayPercentage = Percentage;
            }
            else if (ShowPercentage && !IsIndeterminate)
            {
                // Without a custom format the culture's own percent pattern (P0) applies,
                // so tr-TR renders %50 rather than a literal trailing %.
                DisplayPercentage = string.IsNullOrWhiteSpace(PercentageStringFormat)
                    ? (percent / 100.0).ToString("P0", CultureInfo.CurrentCulture)
                    : FormatPercentage(percent);
            }
            else
            {
                DisplayPercentage = null;
            }
        }

        // A malformed PercentageStringFormat must not throw out of every Value setter
        // (round-12 F12-CMP-15): fall back to the culture percent pattern and trace once
        // per distinct bad format.
        private string FormatPercentage(double percent)
        {
            try
            {
                return string.Format(CultureInfo.CurrentCulture, PercentageStringFormat, percent);
            }
            catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException)
            {
                if (!string.Equals(_badPercentageFormat, PercentageStringFormat, StringComparison.Ordinal))
                {
                    _badPercentageFormat = PercentageStringFormat;
                    System.Diagnostics.Trace.TraceWarning($"Crystal.UI: PercentageStringFormat '{PercentageStringFormat}' is invalid ({ex.Message}); falling back to the culture percent pattern.");
                }

                return (percent / 100.0).ToString("P0", CultureInfo.CurrentCulture);
            }
        }

        private static double Clamp(double value, double min, double max)
            => value < min ? min : (value > max ? max : value);
    }
}