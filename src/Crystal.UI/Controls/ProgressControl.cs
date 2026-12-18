using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    [TemplatePart(Name = PartProgressBarName, Type = typeof(ProgressBar))]
    public class ProgressControl : RangeBase
    {
        public const string PartProgressBarName = "PART_ProgressBar";

        public ProgressBar? ProgressBar { get; private set; }

        #region IsIndeterminate

        public static readonly DependencyProperty IsIndeterminateProperty =
            DependencyProperty.Register(
                nameof(IsIndeterminate),
                typeof(bool),
                typeof(ProgressControl),
                new PropertyMetadata(false, OnPercentageSourceChanged));

        public bool IsIndeterminate
        {
            get => (bool)GetValue(IsIndeterminateProperty);
            set => SetValue(IsIndeterminateProperty, value);
        }

        #endregion IsIndeterminate

        #region Variant & Size & SmoothAnimation

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(CrystalProgressVariant),
                typeof(ProgressControl),
                new PropertyMetadata(CrystalProgressVariant.Default));

        public CrystalProgressVariant Variant
        {
            get => (CrystalProgressVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty ProgressSizeProperty =
            DependencyProperty.Register(
                nameof(ProgressSize),
                typeof(CrystalProgressSize),
                typeof(ProgressControl),
                new PropertyMetadata(CrystalProgressSize.Md));

        public CrystalProgressSize ProgressSize
        {
            get => (CrystalProgressSize)GetValue(ProgressSizeProperty);
            set => SetValue(ProgressSizeProperty, value);
        }

        public static readonly DependencyProperty IsSmoothAnimationEnabledProperty =
            DependencyProperty.Register(
                nameof(IsSmoothAnimationEnabled),
                typeof(bool),
                typeof(ProgressControl),
                new PropertyMetadata(true));

        public bool IsSmoothAnimationEnabled
        {
            get => (bool)GetValue(IsSmoothAnimationEnabledProperty);
            set => SetValue(IsSmoothAnimationEnabledProperty, value);
        }

        #endregion Variant & Size & SmoothAnimation

        #region Title & Message

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        public object? Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty TitleTemplateProperty =
            DependencyProperty.Register(
                nameof(TitleTemplate),
                typeof(DataTemplate),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        public DataTemplate? TitleTemplate
        {
            get => (DataTemplate?)GetValue(TitleTemplateProperty);
            set => SetValue(TitleTemplateProperty, value);
        }

        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                nameof(Message),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        public object? Message
        {
            get => GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        public static readonly DependencyProperty MessageTemplateProperty =
            DependencyProperty.Register(
                nameof(MessageTemplate),
                typeof(DataTemplate),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        public DataTemplate? MessageTemplate
        {
            get => (DataTemplate?)GetValue(MessageTemplateProperty);
            set => SetValue(MessageTemplateProperty, value);
        }

        #endregion Title & Message

        #region Percentage & Counter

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

        public static readonly DependencyProperty PercentageStringFormatProperty =
            DependencyProperty.Register(
                nameof(PercentageStringFormat),
                typeof(string),
                typeof(ProgressControl),
                new PropertyMetadata("{0:0}%", OnPercentageSourceChanged));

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

        public static readonly DependencyProperty ComputedPercentageProperty =
            ComputedPercentagePropertyKey.DependencyProperty;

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

        public static readonly DependencyProperty DisplayPercentageProperty =
            DisplayPercentagePropertyKey.DependencyProperty;

        public object? DisplayPercentage
        {
            get => GetValue(DisplayPercentageProperty);
            private set => SetValue(DisplayPercentagePropertyKey, value);
        }

        public static readonly DependencyProperty CounterProperty =
            DependencyProperty.Register(
                nameof(Counter),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        public object? Counter
        {
            get => GetValue(CounterProperty);
            set => SetValue(CounterProperty, value);
        }

        #endregion Percentage & Counter

        #region Cancel Button

        public static readonly DependencyProperty ShowCancelButtonProperty =
            DependencyProperty.Register(
                nameof(ShowCancelButton),
                typeof(bool),
                typeof(ProgressControl),
                new PropertyMetadata(false));

        public bool ShowCancelButton
        {
            get => (bool)GetValue(ShowCancelButtonProperty);
            set => SetValue(ShowCancelButtonProperty, value);
        }

        public static readonly DependencyProperty CancelButtonContentProperty =
            DependencyProperty.Register(
                nameof(CancelButtonContent),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(CrystalStrings.ProgressCancel));

        public object? CancelButtonContent
        {
            get => GetValue(CancelButtonContentProperty);
            set => SetValue(CancelButtonContentProperty, value);
        }

        public static readonly DependencyProperty CancelCommandProperty =
            DependencyProperty.Register(
                nameof(CancelCommand),
                typeof(ICommand),
                typeof(ProgressControl),
                new PropertyMetadata(null));

        public ICommand? CancelCommand
        {
            get => (ICommand?)GetValue(CancelCommandProperty);
            set => SetValue(CancelCommandProperty, value);
        }

        public static readonly DependencyProperty CancelCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CancelCommandParameter),
                typeof(object),
                typeof(ProgressControl),
                new PropertyMetadata(null));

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

        public ProgressControl()
        {
            UpdatePercentageState();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            ProgressBar = GetTemplateChild(PartProgressBarName) as ProgressBar;
        }

        protected override void OnMinimumChanged(double oldMinimum, double newMinimum)
        {
            base.OnMinimumChanged(oldMinimum, newMinimum);
            UpdatePercentageState();
        }

        protected override void OnMaximumChanged(double oldMaximum, double newMaximum)
        {
            base.OnMaximumChanged(oldMaximum, newMaximum);
            UpdatePercentageState();
        }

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

            if (Percentage is not null)
            {
                DisplayPercentage = Percentage;
            }
            else if (ShowPercentage && !IsIndeterminate)
            {
                var format = string.IsNullOrEmpty(PercentageStringFormat) ? "{0:0}%" : PercentageStringFormat;
                DisplayPercentage = string.Format(CultureInfo.CurrentCulture, format, percent);
            }
            else
            {
                DisplayPercentage = null;
            }
        }

        private static double Clamp(double value, double min, double max)
            => value < min ? min : (value > max ? max : value);
    }
}