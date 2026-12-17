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
        #region Appearance & Cutout

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(CrystalBadgeVariant),
                typeof(Badge),
                new PropertyMetadata(CrystalBadgeVariant.Destructive));

        public CrystalBadgeVariant Variant
        {
            get => (CrystalBadgeVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        public static readonly DependencyProperty IsPillProperty =
            DependencyProperty.Register(
                nameof(IsPill),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(true, OnCornerPropertyChanged));

        public bool IsPill
        {
            get => (bool)GetValue(IsPillProperty);
            set => SetValue(IsPillProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(Badge),
                new FrameworkPropertyMetadata(new CornerRadius(9), OnCornerPropertyChanged));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty ShowCutoutProperty =
            DependencyProperty.Register(
                nameof(ShowCutout),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnCornerPropertyChanged));

        public bool ShowCutout
        {
            get => (bool)GetValue(ShowCutoutProperty);
            set => SetValue(ShowCutoutProperty, value);
        }

        public static readonly DependencyProperty CutoutBrushProperty =
            DependencyProperty.Register(
                nameof(CutoutBrush),
                typeof(Brush),
                typeof(Badge),
                new PropertyMetadata(null));

        public Brush? CutoutBrush
        {
            get => (Brush?)GetValue(CutoutBrushProperty);
            set => SetValue(CutoutBrushProperty, value);
        }

        public static readonly DependencyProperty CutoutThicknessProperty =
            DependencyProperty.Register(
                nameof(CutoutThickness),
                typeof(Thickness),
                typeof(Badge),
                new FrameworkPropertyMetadata(new Thickness(2), OnCornerPropertyChanged));

        public Thickness CutoutThickness
        {
            get => (Thickness)GetValue(CutoutThicknessProperty);
            set => SetValue(CutoutThicknessProperty, value);
        }

        #endregion Appearance & Cutout
    }
}
