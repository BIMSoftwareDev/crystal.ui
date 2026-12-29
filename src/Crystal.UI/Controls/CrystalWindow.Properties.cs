using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a themed top level window with its own title bar, caption buttons and optional banner and snackbar areas.</summary>
    public partial class CrystalWindow
    {
        private const double _leftMarginDefault = 16;
        private const double _rightMarginDefault = 16;
        private const double _bottomMarginDefault = 16;
        private static readonly double _uniformCornerRadiusDefault = CrystalTheme.DefaultBaseRadius;

        #region UniformCornerRadius

        /// <summary>Identifies the <c>UniformCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty UniformCornerRadiusProperty
            = DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_uniformCornerRadiusDefault),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the corner radius of the window frame; the theme sets it to the window radius token of the theme.</summary>
        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }
        // Round-21 F21-CMP-06: the shared finite non-negative radius validator,
        // matching ButtonAssist/Card/PopupBox instead of silently zeroing in the binding.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        // Round-22 F22-CMP-03: margin lengths bind GridLength targets where NaN
        // carries the framework auto meaning, so NaN stays accepted there;
        // HeaderHeight itself rejects NaN (its chrome sync cannot consume it).
        private static bool IsValidLengthOrAuto(object value)
        {
            var v = (double)value;
            return !double.IsInfinity(v) && (double.IsNaN(v) || v >= 0.0);
        }

        #endregion UniformCornerRadius

        #region HeaderHeight

        /// <summary>Identifies the <c>HeaderHeight</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderHeightProperty
            = DependencyProperty.Register(
                nameof(HeaderHeight),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(0d, OnHeaderHeightChanged),
                IsValidNonNegativeDouble);

        /// <summary>Gets or sets the height of the window header, which is also the height of the caption area that can be dragged to move the window.</summary>
        public double HeaderHeight
        {
            get => (double)GetValue(HeaderHeightProperty);
            set => SetValue(HeaderHeightProperty, value);
        }

        #endregion HeaderHeight

        #region Margins

        /// <summary>Identifies the <c>LeftMargin</c> dependency property.</summary>
        public static readonly DependencyProperty LeftMarginProperty
            = DependencyProperty.Register(
                nameof(LeftMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_leftMarginDefault),
                IsValidLengthOrAuto);

        /// <summary>Gets or sets the width of the free space kept between the left edge of the window frame and its content.</summary>
        public double LeftMargin
        {
            get => (double)GetValue(LeftMarginProperty);
            set => SetValue(LeftMarginProperty, value);
        }

        /// <summary>Identifies the <c>RightMargin</c> dependency property.</summary>
        public static readonly DependencyProperty RightMarginProperty
            = DependencyProperty.Register(
                nameof(RightMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_rightMarginDefault),
                IsValidLengthOrAuto);

        /// <summary>Gets or sets the width of the free space kept between the right edge of the window frame and its content.</summary>
        public double RightMargin
        {
            get => (double)GetValue(RightMarginProperty);
            set => SetValue(RightMarginProperty, value);
        }

        /// <summary>Identifies the <c>BottomMargin</c> dependency property.</summary>
        public static readonly DependencyProperty BottomMarginProperty
            = DependencyProperty.Register(
                nameof(BottomMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_bottomMarginDefault),
                IsValidLengthOrAuto);

        /// <summary>Gets or sets the height of the free space kept between the bottom edge of the window frame and its content.</summary>
        public double BottomMargin
        {
            get => (double)GetValue(BottomMarginProperty);
            set => SetValue(BottomMarginProperty, value);
        }

        #endregion Margins


    }
}