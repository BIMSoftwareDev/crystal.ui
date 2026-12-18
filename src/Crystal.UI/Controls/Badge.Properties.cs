using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>Dependency properties of the <c>Badge</c> control: the displayed value and how it is formatted.</summary>
    public partial class Badge : Control
    {
        #region Value & Formatting

        /// <summary>Identifies the <c>Value</c> dependency property.</summary>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(object),
                typeof(Badge),
                new FrameworkPropertyMetadata(null, OnValueChanged));

        /// <summary>Value displayed by the badge: a number is shown as a count, a string as text, and any other object as it is.</summary>
        public object? Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>Identifies the <c>ValueTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty ValueTemplateProperty =
            DependencyProperty.Register(
                nameof(ValueTemplate),
                typeof(DataTemplate),
                typeof(Badge),
                new PropertyMetadata(null));

        /// <summary>Template that renders the <c>Value</c>, used instead of the text produced by the default formatting.</summary>
        public DataTemplate? ValueTemplate
        {
            get => (DataTemplate?)GetValue(ValueTemplateProperty);
            set => SetValue(ValueTemplateProperty, value);
        }

        /// <summary>Identifies the <c>ValueStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty ValueStringFormatProperty =
            DependencyProperty.Register(
                nameof(ValueStringFormat),
                typeof(string),
                typeof(Badge),
                new PropertyMetadata(null));

        /// <summary>Format string applied to the <c>Value</c> when the badge is bound to a template or a format source.</summary>
        public string? ValueStringFormat
        {
            get => (string?)GetValue(ValueStringFormatProperty);
            set => SetValue(ValueStringFormatProperty, value);
        }

        /// <summary>Identifies the <c>MaxValue</c> dependency property.</summary>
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

        /// <summary>Identifies the <c>ShowZero</c> dependency property.</summary>
        public static readonly DependencyProperty ShowZeroProperty =
            DependencyProperty.Register(
                nameof(ShowZero),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnFormattingPropertyChanged));

        /// <summary>Whether the badge stays visible when its numeric value is zero; by default a zero count hides it.</summary>
        public bool ShowZero
        {
            get => (bool)GetValue(ShowZeroProperty);
            set => SetValue(ShowZeroProperty, value);
        }

        /// <summary>Identifies the <c>IsDot</c> dependency property.</summary>
        public static readonly DependencyProperty IsDotProperty =
            DependencyProperty.Register(
                nameof(IsDot),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnFormattingPropertyChanged));

        /// <summary>Whether the badge is drawn as a small dot without showing any value.</summary>
        public bool IsDot
        {
            get => (bool)GetValue(IsDotProperty);
            set => SetValue(IsDotProperty, value);
        }

        #endregion Value & Formatting
    }
}
