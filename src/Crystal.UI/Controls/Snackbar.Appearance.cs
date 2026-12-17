using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class Snackbar : Control
    {
        #region Kind, Appearance, Placement, SlideDirection & Geometry

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(SnackbarKind),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarKind.Default));

        public SnackbarKind Kind
        {
            get => (SnackbarKind)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public static readonly DependencyProperty AppearanceProperty =
            DependencyProperty.Register(
                nameof(Appearance),
                typeof(SnackbarAppearance),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarAppearance.Surface));

        public SnackbarAppearance Appearance
        {
            get => (SnackbarAppearance)GetValue(AppearanceProperty);
            set => SetValue(AppearanceProperty, value);
        }

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(SnackbarPlacement),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarPlacement.BottomCenter));

        public SnackbarPlacement Placement
        {
            get => (SnackbarPlacement)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        public static readonly DependencyProperty SlideDirectionProperty =
            DependencyProperty.Register(
                nameof(SlideDirection),
                typeof(SnackbarSlideDirection),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarSlideDirection.Auto));

        public SnackbarSlideDirection SlideDirection
        {
            get => (SnackbarSlideDirection)GetValue(SlideDirectionProperty);
            set => SetValue(SlideDirectionProperty, value);
        }

        /// <summary>
        /// Дистанция скольжения в пикселях при проявлении/растворении (по умолчанию 36).
        /// Если задать <see cref="double.NaN"/>, карточка выезжает на полную собственную ширину/высоту из-за края.
        /// Если задать 0 — работает только чистый плавный Opacity без сдвига.
        /// </summary>
        public static readonly DependencyProperty SlideOffsetProperty =
            DependencyProperty.Register(
                nameof(SlideOffset),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(_defaultSlideOffset));

        public double SlideOffset
        {
            get => (double)GetValue(SlideOffsetProperty);
            set => SetValue(SlideOffsetProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(Snackbar),
                new PropertyMetadata(new CornerRadius(8)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty MaxToastWidthProperty =
            DependencyProperty.Register(
                nameof(MaxToastWidth),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(420d));

        public double MaxToastWidth
        {
            get => (double)GetValue(MaxToastWidthProperty);
            set => SetValue(MaxToastWidthProperty, value);
        }

        public static readonly DependencyProperty MinToastWidthProperty =
            DependencyProperty.Register(
                nameof(MinToastWidth),
                typeof(double),
                typeof(Snackbar),
                new PropertyMetadata(280d));

        public double MinToastWidth
        {
            get => (double)GetValue(MinToastWidthProperty);
            set => SetValue(MinToastWidthProperty, value);
        }

        #endregion Kind, Appearance, Placement, SlideDirection & Geometry
        #region Buttons, Icons & Behavior

        public static readonly DependencyProperty ActionButtonStyleProperty =
            DependencyProperty.Register(
                nameof(ActionButtonStyle),
                typeof(Style),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public Style? ActionButtonStyle
        {
            get => (Style?)GetValue(ActionButtonStyleProperty);
            set => SetValue(ActionButtonStyleProperty, value);
        }

        public static readonly DependencyProperty ActionButtonPlacementProperty =
            DependencyProperty.Register(
                nameof(ActionButtonPlacement),
                typeof(SnackbarActionButtonPlacementMode),
                typeof(Snackbar),
                new PropertyMetadata(SnackbarActionButtonPlacementMode.Auto));

        public SnackbarActionButtonPlacementMode ActionButtonPlacement
        {
            get => (SnackbarActionButtonPlacementMode)GetValue(ActionButtonPlacementProperty);
            set => SetValue(ActionButtonPlacementProperty, value);
        }

        public static readonly DependencyProperty IsClosableProperty =
            DependencyProperty.Register(
                nameof(IsClosable),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false));

        public bool IsClosable
        {
            get => (bool)GetValue(IsClosableProperty);
            set => SetValue(IsClosableProperty, value);
        }

        public static readonly DependencyProperty CloseButtonCommandProperty =
            DependencyProperty.Register(
                nameof(CloseButtonCommand),
                typeof(ICommand),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public ICommand? CloseButtonCommand
        {
            get => (ICommand?)GetValue(CloseButtonCommandProperty);
            set => SetValue(CloseButtonCommandProperty, value);
        }

        public static readonly DependencyProperty CloseButtonCommandParameterProperty =
            DependencyProperty.Register(
                nameof(CloseButtonCommandParameter),
                typeof(object),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public object? CloseButtonCommandParameter
        {
            get => GetValue(CloseButtonCommandParameterProperty);
            set => SetValue(CloseButtonCommandParameterProperty, value);
        }

        public static readonly DependencyProperty CloseButtonStyleProperty =
            DependencyProperty.Register(
                nameof(CloseButtonStyle),
                typeof(Style),
                typeof(Snackbar),
                new PropertyMetadata(null));

        public Style? CloseButtonStyle
        {
            get => (Style?)GetValue(CloseButtonStyleProperty);
            set => SetValue(CloseButtonStyleProperty, value);
        }

        public static readonly DependencyProperty ShowIconProperty =
            DependencyProperty.Register(
                nameof(ShowIcon),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(true));

        public bool ShowIcon
        {
            get => (bool)GetValue(ShowIconProperty);
            set => SetValue(ShowIconProperty, value);
        }

        public static readonly DependencyProperty FadeBackgroundProperty =
            DependencyProperty.Register(
                nameof(FadeBackground),
                typeof(bool),
                typeof(Snackbar),
                new PropertyMetadata(false));

        public bool FadeBackground
        {
            get => (bool)GetValue(FadeBackgroundProperty);
            set => SetValue(FadeBackgroundProperty, value);
        }

        #endregion Buttons, Icons & Behavior
    }
}
