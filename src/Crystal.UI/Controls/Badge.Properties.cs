using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    public partial class Badge : Control
    {
        #region Value & Formatting

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(object),
                typeof(Badge),
                new FrameworkPropertyMetadata(null, OnValueChanged));

        public object? Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly DependencyProperty ValueTemplateProperty =
            DependencyProperty.Register(
                nameof(ValueTemplate),
                typeof(DataTemplate),
                typeof(Badge),
                new PropertyMetadata(null));

        public DataTemplate? ValueTemplate
        {
            get => (DataTemplate?)GetValue(ValueTemplateProperty);
            set => SetValue(ValueTemplateProperty, value);
        }

        public static readonly DependencyProperty ValueStringFormatProperty =
            DependencyProperty.Register(
                nameof(ValueStringFormat),
                typeof(string),
                typeof(Badge),
                new PropertyMetadata(null));

        public string? ValueStringFormat
        {
            get => (string?)GetValue(ValueStringFormatProperty);
            set => SetValue(ValueStringFormatProperty, value);
        }

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(
                nameof(MaxValue),
                typeof(int),
                typeof(Badge),
                new FrameworkPropertyMetadata(99, OnFormattingPropertyChanged));

        /// <summary>
        /// Maximum number before shortening to "{MaxValue}+". A value &lt;= 0 disables the limit.
        /// </summary>
        public int MaxValue
        {
            get => (int)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public static readonly DependencyProperty ShowZeroProperty =
            DependencyProperty.Register(
                nameof(ShowZero),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnFormattingPropertyChanged));

        public bool ShowZero
        {
            get => (bool)GetValue(ShowZeroProperty);
            set => SetValue(ShowZeroProperty, value);
        }

        public static readonly DependencyProperty IsDotProperty =
            DependencyProperty.Register(
                nameof(IsDot),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnFormattingPropertyChanged));

        public bool IsDot
        {
            get => (bool)GetValue(IsDotProperty);
            set => SetValue(IsDotProperty, value);
        }

        #endregion Value & Formatting
    }
}
