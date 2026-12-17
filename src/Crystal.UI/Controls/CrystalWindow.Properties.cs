using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public partial class CrystalWindow
    {
        private const double _leftMarginDefault = 16;
        private const double _rightMarginDefault = 16;
        private const double _bottomMarginDefault = 16;
        private static readonly double _uniformCornerRadiusDefault = CrystalTheme.DefaultBaseRadius;

        #region UniformCornerRadius

        public static readonly DependencyProperty UniformCornerRadiusProperty
            = DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_uniformCornerRadiusDefault));

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        #endregion UniformCornerRadius

        #region HeaderHeight

        public static readonly DependencyProperty HeaderHeightProperty
            = DependencyProperty.Register(
                nameof(HeaderHeight),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(0d, OnHeaderHeightChanged));

        public double HeaderHeight
        {
            get => (double)GetValue(HeaderHeightProperty);
            set => SetValue(HeaderHeightProperty, value);
        }

        #endregion HeaderHeight

        #region Margins

        public static readonly DependencyProperty LeftMarginProperty
            = DependencyProperty.Register(
                nameof(LeftMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_leftMarginDefault));

        public double LeftMargin
        {
            get => (double)GetValue(LeftMarginProperty);
            set => SetValue(LeftMarginProperty, value);
        }

        public static readonly DependencyProperty RightMarginProperty
            = DependencyProperty.Register(
                nameof(RightMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_rightMarginDefault));

        public double RightMargin
        {
            get => (double)GetValue(RightMarginProperty);
            set => SetValue(RightMarginProperty, value);
        }

        public static readonly DependencyProperty BottomMarginProperty
            = DependencyProperty.Register(
                nameof(BottomMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_bottomMarginDefault));

        public double BottomMargin
        {
            get => (double)GetValue(BottomMarginProperty);
            set => SetValue(BottomMarginProperty, value);
        }

        #endregion Margins


    }
}