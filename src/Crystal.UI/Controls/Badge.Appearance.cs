using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a small status or count indicator that can be shown on its own or anchored to another element.</summary>
    public partial class Badge : Control
    {
        #region Appearance & Cutout

        /// <summary>Identifies the <c>Variant</c> dependency property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(CrystalBadgeVariant),
                typeof(Badge),
                new PropertyMetadata(CrystalBadgeVariant.Destructive));

        /// <summary>Gets or sets the color variant of the badge.</summary>
        public CrystalBadgeVariant Variant
        {
            get => (CrystalBadgeVariant)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        /// <summary>Identifies the <c>IsPill</c> dependency property.</summary>
        public static readonly DependencyProperty IsPillProperty =
            DependencyProperty.Register(
                nameof(IsPill),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(true, OnCornerPropertyChanged));

        /// <summary>Gets or sets a value indicating whether the badge is rendered as a pill, with fully rounded ends.</summary>
        public bool IsPill
        {
            get => (bool)GetValue(IsPillProperty);
            set => SetValue(IsPillProperty, value);
        }

        /// <summary>Identifies the <c>CornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(Badge),
                new FrameworkPropertyMetadata(new CornerRadius(9), OnCornerPropertyChanged, CoerceCornerRadius));

        /// <summary>Gets or sets the corner radius of the badge, used when the badge is not a pill.</summary>
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        private static object CoerceCornerRadius(DependencyObject d, object baseValue)
        {
            // Round-19 F19-CMP-04: a negative, NaN or infinite component would
            // otherwise flow verbatim into EffectiveCornerRadius on the
            // non-pill path.
            var radius = (CornerRadius)baseValue;
            return new CornerRadius(
                SanitizeCorner(radius.TopLeft),
                SanitizeCorner(radius.TopRight),
                SanitizeCorner(radius.BottomRight),
                SanitizeCorner(radius.BottomLeft));
        }

        private static double SanitizeCorner(double value)
            => double.IsNaN(value) || double.IsInfinity(value) || value < 0.0 ? 0.0 : value;

        /// <summary>Identifies the <c>ShowCutout</c> dependency property.</summary>
        public static readonly DependencyProperty ShowCutoutProperty =
            DependencyProperty.Register(
                nameof(ShowCutout),
                typeof(bool),
                typeof(Badge),
                new FrameworkPropertyMetadata(false, OnCornerPropertyChanged));

        /// <summary>Gets or sets a value indicating whether a cutout ring is drawn around the badge so that it stands apart from the surface behind it.</summary>
        public bool ShowCutout
        {
            get => (bool)GetValue(ShowCutoutProperty);
            set => SetValue(ShowCutoutProperty, value);
        }

        /// <summary>Identifies the <c>CutoutBrush</c> dependency property.</summary>
        public static readonly DependencyProperty CutoutBrushProperty =
            DependencyProperty.Register(
                nameof(CutoutBrush),
                typeof(Brush),
                typeof(Badge),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the brush that paints the cutout ring around the badge. The theme sets it to the background brush of the surface.</summary>
        public Brush? CutoutBrush
        {
            get => (Brush?)GetValue(CutoutBrushProperty);
            set => SetValue(CutoutBrushProperty, value);
        }

        /// <summary>Identifies the <c>CutoutThickness</c> dependency property.</summary>
        public static readonly DependencyProperty CutoutThicknessProperty =
            DependencyProperty.Register(
                nameof(CutoutThickness),
                typeof(Thickness),
                typeof(Badge),
                new FrameworkPropertyMetadata(new Thickness(2), OnCornerPropertyChanged));

        /// <summary>Gets or sets the thickness of the cutout ring around the badge, two device independent pixels by default.</summary>
        public Thickness CutoutThickness
        {
            get => (Thickness)GetValue(CutoutThicknessProperty);
            set => SetValue(CutoutThicknessProperty, value);
        }

        #endregion Appearance & Cutout
    }
}
