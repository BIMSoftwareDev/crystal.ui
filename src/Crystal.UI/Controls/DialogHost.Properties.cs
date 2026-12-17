using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class DialogHost
    {
        #region Dependency Properties

        public static readonly DependencyProperty IdentifierProperty =
            DependencyProperty.Register(
                nameof(Identifier),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? Identifier
        {
            get => GetValue(IdentifierProperty);
            set => SetValue(IdentifierProperty, value);
        }

        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(
                nameof(IsOpen),
                typeof(bool),
                typeof(DialogHost),
                new FrameworkPropertyMetadata(
                    BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsOpenPropertyChanged));

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(PlacementMode),
                typeof(DialogHost),
                new PropertyMetadata(PlacementMode.Center));

        public PlacementMode Placement
        {
            get => (PlacementMode)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(DialogHost),
                new PropertyMetadata(default(CornerRadius)));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DialogContentProperty =
            DependencyProperty.Register(
                nameof(DialogContent),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? DialogContent
        {
            get => GetValue(DialogContentProperty);
            set => SetValue(DialogContentProperty, value);
        }

        public static readonly DependencyProperty DialogContentUniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(DialogContentUniformCornerRadius),
                typeof(double),
                typeof(DialogHost),
                new PropertyMetadata(12.0));

        public double DialogContentUniformCornerRadius
        {
            get => (double)GetValue(DialogContentUniformCornerRadiusProperty);
            set => SetValue(DialogContentUniformCornerRadiusProperty, value);
        }

        public static readonly DependencyProperty DialogContentTemplateProperty =
            DependencyProperty.Register(
                nameof(DialogContentTemplate),
                typeof(DataTemplate),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DataTemplate? DialogContentTemplate
        {
            get => (DataTemplate?)GetValue(DialogContentTemplateProperty);
            set => SetValue(DialogContentTemplateProperty, value);
        }

        public static readonly DependencyProperty DialogContentTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(DialogContentTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DataTemplateSelector? DialogContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(DialogContentTemplateSelectorProperty);
            set => SetValue(DialogContentTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty DialogContentStringFormatProperty =
            DependencyProperty.Register(
                nameof(DialogContentStringFormat),
                typeof(string),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public string? DialogContentStringFormat
        {
            get => (string?)GetValue(DialogContentStringFormatProperty);
            set => SetValue(DialogContentStringFormatProperty, value);
        }

        public static readonly DependencyProperty DialogMarginProperty =
            DependencyProperty.Register(
                nameof(DialogMargin),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(16d)));

        public Thickness DialogMargin
        {
            get => (Thickness)GetValue(DialogMarginProperty);
            set => SetValue(DialogMarginProperty, value);
        }

        public static readonly DependencyProperty DialogPaddingProperty =
            DependencyProperty.Register(
                nameof(DialogPadding),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(0.0)));

        public Thickness DialogPadding
        {
            get => (Thickness)GetValue(DialogPaddingProperty);
            set => SetValue(DialogPaddingProperty, value);
        }

        public static readonly DependencyProperty OpenDialogCommandDataContextSourceProperty =
            DependencyProperty.Register(
                nameof(OpenDialogCommandDataContextSource),
                typeof(DialogHostOpenDialogCommandDataContextSource),
                typeof(DialogHost),
                new PropertyMetadata(DialogHostOpenDialogCommandDataContextSource.SenderElement));

        public DialogHostOpenDialogCommandDataContextSource OpenDialogCommandDataContextSource
        {
            get => (DialogHostOpenDialogCommandDataContextSource)GetValue(OpenDialogCommandDataContextSourceProperty);
            set => SetValue(OpenDialogCommandDataContextSourceProperty, value);
        }

        public static readonly DependencyProperty CloseOnClickAwayProperty =
            DependencyProperty.Register(
                nameof(CloseOnClickAway),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool CloseOnClickAway
        {
            get => (bool)GetValue(CloseOnClickAwayProperty);
            set => SetValue(CloseOnClickAwayProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseOnClickAwayParameterProperty =
            DependencyProperty.Register(
                nameof(CloseOnClickAwayParameter),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? CloseOnClickAwayParameter
        {
            get => GetValue(CloseOnClickAwayParameterProperty);
            set => SetValue(CloseOnClickAwayParameterProperty, value);
        }

        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty CloseOnEscapeParameterProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscapeParameter),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public object? CloseOnEscapeParameter
        {
            get => GetValue(CloseOnEscapeParameterProperty);
            set => SetValue(CloseOnEscapeParameterProperty, value);
        }

        public static readonly DependencyProperty AreTransitionsEnabledProperty =
            DependencyProperty.Register(
                nameof(AreTransitionsEnabled),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool AreTransitionsEnabled
        {
            get => (bool)GetValue(AreTransitionsEnabledProperty);
            set => SetValue(AreTransitionsEnabledProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty PopupStyleProperty =
            DependencyProperty.Register(
                nameof(PopupStyle),
                typeof(Style),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Style? PopupStyle
        {
            get => (Style?)GetValue(PopupStyleProperty);
            set => SetValue(PopupStyleProperty, value);
        }

        public static readonly DependencyProperty OverlayBackgroundProperty =
            DependencyProperty.Register(
                nameof(OverlayBackground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(Brushes.Black));

        public Brush? OverlayBackground
        {
            get => (Brush?)GetValue(OverlayBackgroundProperty);
            set => SetValue(OverlayBackgroundProperty, value);
        }

        public static readonly DependencyProperty OverlayOpacityProperty =
            DependencyProperty.Register(
                nameof(OverlayOpacity),
                typeof(double),
                typeof(DialogHost),
                new PropertyMetadata(0.5));

        public double OverlayOpacity
        {
            get => (double)GetValue(OverlayOpacityProperty);
            set => SetValue(OverlayOpacityProperty, value);
        }

        public static readonly DependencyProperty DialogBackgroundProperty =
            DependencyProperty.Register(
                nameof(DialogBackground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Brush? DialogBackground
        {
            get => (Brush?)GetValue(DialogBackgroundProperty);
            set => SetValue(DialogBackgroundProperty, value);
        }

        public static readonly DependencyProperty DialogForegroundProperty =
            DependencyProperty.Register(
                nameof(DialogForeground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Brush? DialogForeground
        {
            get => (Brush?)GetValue(DialogForegroundProperty);
            set => SetValue(DialogForegroundProperty, value);
        }

        public static readonly DependencyProperty DialogBorderBrushProperty =
            DependencyProperty.Register(
                nameof(DialogBorderBrush),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public Brush? DialogBorderBrush
        {
            get => (Brush?)GetValue(DialogBorderBrushProperty);
            set => SetValue(DialogBorderBrushProperty, value);
        }

        public static readonly DependencyProperty DialogBorderThicknessProperty =
            DependencyProperty.Register(
                nameof(DialogBorderThickness),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(1.0)));

        public Thickness DialogBorderThickness
        {
            get => (Thickness)GetValue(DialogBorderThicknessProperty);
            set => SetValue(DialogBorderThicknessProperty, value);
        }

        public DialogSession? CurrentSession { get; private set; }

        #endregion Dependency Properties

        #region RestoreFocus

        public static readonly DependencyProperty RestoreFocusElementProperty =
            DependencyProperty.RegisterAttached(
                "RestoreFocusElement",
                typeof(IInputElement),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetRestoreFocusElement(DependencyObject element, IInputElement? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RestoreFocusElementProperty, value);
        }

        public static IInputElement? GetRestoreFocusElement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (IInputElement?)element.GetValue(RestoreFocusElementProperty);
        }

        public static readonly DependencyProperty IsRestoreFocusDisabledProperty =
            DependencyProperty.Register(
                nameof(IsRestoreFocusDisabled),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool IsRestoreFocusDisabled
        {
            get => (bool)GetValue(IsRestoreFocusDisabledProperty);
            set => SetValue(IsRestoreFocusDisabledProperty, BooleanBoxes.Box(value));
        }

        #endregion RestoreFocus

    }
}
