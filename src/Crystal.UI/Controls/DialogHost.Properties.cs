using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Content control that shows modal dialogs in a popup above its content area, with an optional cover behind the dialog.
    /// </summary>
    public partial class DialogHost
    {
        #region Dependency Properties

        /// <summary>Identifies the <c>Identifier</c> dependency property.</summary>
        public static readonly DependencyProperty IdentifierProperty =
            DependencyProperty.Register(
                nameof(Identifier),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Identifier of the host, used by the static dialog API to find the host that opens a dialog.</summary>
        public object? Identifier
        {
            get => GetValue(IdentifierProperty);
            set => SetValue(IdentifierProperty, value);
        }

        /// <summary>Identifies the <c>IsOpen</c> dependency property.</summary>
        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(
                nameof(IsOpen),
                typeof(bool),
                typeof(DialogHost),
                new FrameworkPropertyMetadata(
                    BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsOpenPropertyChanged));

        /// <summary>Whether the dialog of the host is open; binds two-way by default.</summary>
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>Placement</c> dependency property.</summary>
        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(
                nameof(Placement),
                typeof(PlacementMode),
                typeof(DialogHost),
                new PropertyMetadata(PlacementMode.Center));

        /// <summary>Placement of the dialog popup relative to the host; centered by default.</summary>
        public PlacementMode Placement
        {
            get => (PlacementMode)GetValue(PlacementProperty);
            set => SetValue(PlacementProperty, value);
        }

        /// <summary>Identifies the <c>CornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(DialogHost),
                new PropertyMetadata(default(CornerRadius)));

        /// <summary>Corner radius of the surface the dialog is shown on.</summary>
        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        /// <summary>Identifies the <c>DialogContent</c> dependency property.</summary>
        public static readonly DependencyProperty DialogContentProperty =
            DependencyProperty.Register(
                nameof(DialogContent),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Content shown inside the dialog of the host.</summary>
        public object? DialogContent
        {
            get => GetValue(DialogContentProperty);
            set => SetValue(DialogContentProperty, value);
        }

        /// <summary>Identifies the <c>DialogContentUniformCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty DialogContentUniformCornerRadiusProperty =
            DependencyProperty.Register(
                nameof(DialogContentUniformCornerRadius),
                typeof(double),
                typeof(DialogHost),
                new PropertyMetadata(12.0),
                IsValidNonNegativeDouble);

        /// <summary>Corner radius applied to all four corners of the dialog content; defaults to 12.</summary>
        public double DialogContentUniformCornerRadius
        {
            get => (double)GetValue(DialogContentUniformCornerRadiusProperty);
            set => SetValue(DialogContentUniformCornerRadiusProperty, value);
        }

        /// <summary>Identifies the <c>DialogContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty DialogContentTemplateProperty =
            DependencyProperty.Register(
                nameof(DialogContentTemplate),
                typeof(DataTemplate),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Template that renders the <c>DialogContent</c> of the host.</summary>
        public DataTemplate? DialogContentTemplate
        {
            get => (DataTemplate?)GetValue(DialogContentTemplateProperty);
            set => SetValue(DialogContentTemplateProperty, value);
        }

        /// <summary>Identifies the <c>DialogContentTemplateSelector</c> dependency property.</summary>
        public static readonly DependencyProperty DialogContentTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(DialogContentTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Selector that chooses the template of the dialog content at run time.</summary>
        public DataTemplateSelector? DialogContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(DialogContentTemplateSelectorProperty);
            set => SetValue(DialogContentTemplateSelectorProperty, value);
        }

        /// <summary>Identifies the <c>DialogContentStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty DialogContentStringFormatProperty =
            DependencyProperty.Register(
                nameof(DialogContentStringFormat),
                typeof(string),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Format string applied when the dialog content is shown as text.</summary>
        public string? DialogContentStringFormat
        {
            get => (string?)GetValue(DialogContentStringFormatProperty);
            set => SetValue(DialogContentStringFormatProperty, value);
        }

        /// <summary>Identifies the <c>DialogMargin</c> dependency property.</summary>
        public static readonly DependencyProperty DialogMarginProperty =
            DependencyProperty.Register(
                nameof(DialogMargin),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(16d)));

        /// <summary>Margin around the dialog; 16 units on every side by default.</summary>
        public Thickness DialogMargin
        {
            get => (Thickness)GetValue(DialogMarginProperty);
            set => SetValue(DialogMarginProperty, value);
        }

        /// <summary>Identifies the <c>DialogPadding</c> dependency property.</summary>
        public static readonly DependencyProperty DialogPaddingProperty =
            DependencyProperty.Register(
                nameof(DialogPadding),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(0.0)));

        /// <summary>Padding inside the dialog surface; zero by default.</summary>
        public Thickness DialogPadding
        {
            get => (Thickness)GetValue(DialogPaddingProperty);
            set => SetValue(DialogPaddingProperty, value);
        }

        /// <summary>Identifies the <c>OpenDialogCommandDataContextSource</c> dependency property.</summary>
        public static readonly DependencyProperty OpenDialogCommandDataContextSourceProperty =
            DependencyProperty.Register(
                nameof(OpenDialogCommandDataContextSource),
                typeof(DialogHostOpenDialogCommandDataContextSource),
                typeof(DialogHost),
                new PropertyMetadata(DialogHostOpenDialogCommandDataContextSource.SenderElement));

        /// <summary>Where the dialog opened by a command takes its data context from: the sender element, the host, or nowhere; the sender element by default.</summary>
        public DialogHostOpenDialogCommandDataContextSource OpenDialogCommandDataContextSource
        {
            get => (DialogHostOpenDialogCommandDataContextSource)GetValue(OpenDialogCommandDataContextSourceProperty);
            set => SetValue(OpenDialogCommandDataContextSourceProperty, value);
        }

        /// <summary>Identifies the <c>CloseOnClickAway</c> dependency property.</summary>
        public static readonly DependencyProperty CloseOnClickAwayProperty =
            DependencyProperty.Register(
                nameof(CloseOnClickAway),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Whether a click on the cover behind the dialog closes it; off by default.</summary>
        public bool CloseOnClickAway
        {
            get => (bool)GetValue(CloseOnClickAwayProperty);
            set => SetValue(CloseOnClickAwayProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>CloseOnClickAwayParameter</c> dependency property.</summary>
        public static readonly DependencyProperty CloseOnClickAwayParameterProperty =
            DependencyProperty.Register(
                nameof(CloseOnClickAwayParameter),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Result passed to the dialog when it is closed by a click on the cover.</summary>
        public object? CloseOnClickAwayParameter
        {
            get => GetValue(CloseOnClickAwayParameterProperty);
            set => SetValue(CloseOnClickAwayParameterProperty, value);
        }

        /// <summary>Identifies the <c>CloseOnEscape</c> dependency property.</summary>
        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscape),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Whether the Escape key closes the dialog; on by default.</summary>
        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>CloseOnEscapeParameter</c> dependency property.</summary>
        public static readonly DependencyProperty CloseOnEscapeParameterProperty =
            DependencyProperty.Register(
                nameof(CloseOnEscapeParameter),
                typeof(object),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Result passed to the dialog when it is closed by the Escape key.</summary>
        public object? CloseOnEscapeParameter
        {
            get => GetValue(CloseOnEscapeParameterProperty);
            set => SetValue(CloseOnEscapeParameterProperty, value);
        }

        /// <summary>Identifies the <c>AreTransitionsEnabled</c> dependency property.</summary>
        public static readonly DependencyProperty AreTransitionsEnabledProperty =
            DependencyProperty.Register(
                nameof(AreTransitionsEnabled),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>Whether the open and close transitions of the dialog are animated; on by default.</summary>
        public bool AreTransitionsEnabled
        {
            get => (bool)GetValue(AreTransitionsEnabledProperty);
            set => SetValue(AreTransitionsEnabledProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>PopupStyle</c> dependency property.</summary>
        public static readonly DependencyProperty PopupStyleProperty =
            DependencyProperty.Register(
                nameof(PopupStyle),
                typeof(Style),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Style applied to the popup that hosts the dialog.</summary>
        public Style? PopupStyle
        {
            get => (Style?)GetValue(PopupStyleProperty);
            set => SetValue(PopupStyleProperty, value);
        }

        /// <summary>Identifies the <c>OverlayBackground</c> dependency property.</summary>
        public static readonly DependencyProperty OverlayBackgroundProperty =
            DependencyProperty.Register(
                nameof(OverlayBackground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(Brushes.Black));

        /// <summary>Brush painted over the content behind the dialog; black by default.</summary>
        public Brush? OverlayBackground
        {
            get => (Brush?)GetValue(OverlayBackgroundProperty);
            set => SetValue(OverlayBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>OverlayOpacity</c> dependency property.</summary>
        public static readonly DependencyProperty OverlayOpacityProperty =
            DependencyProperty.Register(
                nameof(OverlayOpacity),
                typeof(double),
                typeof(DialogHost),
                new PropertyMetadata(0.5),
                IsValidOpacity);

        /// <summary>Opacity of the cover behind the dialog; 0.5 by default.</summary>
        public double OverlayOpacity
        {
            get => (double)GetValue(OverlayOpacityProperty);
            set => SetValue(OverlayOpacityProperty, value);
        }
        // Round-21 F21-CMP-06/08: the dialog content radius and the overlay opacity
        // reject at set time what consumers previously clamped or failed on silently.
        private static bool IsValidNonNegativeDouble(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0;
        }

        private static bool IsValidOpacity(object value)
        {
            var v = (double)value;
            return !double.IsNaN(v) && !double.IsInfinity(v) && v >= 0.0 && v <= 1.0;
        }

        /// <summary>Identifies the <c>DialogBackground</c> dependency property.</summary>
        public static readonly DependencyProperty DialogBackgroundProperty =
            DependencyProperty.Register(
                nameof(DialogBackground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Background brush of the dialog surface.</summary>
        public Brush? DialogBackground
        {
            get => (Brush?)GetValue(DialogBackgroundProperty);
            set => SetValue(DialogBackgroundProperty, value);
        }

        /// <summary>Identifies the <c>DialogForeground</c> dependency property.</summary>
        public static readonly DependencyProperty DialogForegroundProperty =
            DependencyProperty.Register(
                nameof(DialogForeground),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Foreground brush of the dialog surface.</summary>
        public Brush? DialogForeground
        {
            get => (Brush?)GetValue(DialogForegroundProperty);
            set => SetValue(DialogForegroundProperty, value);
        }

        /// <summary>Identifies the <c>DialogBorderBrush</c> dependency property.</summary>
        public static readonly DependencyProperty DialogBorderBrushProperty =
            DependencyProperty.Register(
                nameof(DialogBorderBrush),
                typeof(Brush),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Brush of the border around the dialog surface.</summary>
        public Brush? DialogBorderBrush
        {
            get => (Brush?)GetValue(DialogBorderBrushProperty);
            set => SetValue(DialogBorderBrushProperty, value);
        }

        /// <summary>Identifies the <c>DialogBorderThickness</c> dependency property.</summary>
        public static readonly DependencyProperty DialogBorderThicknessProperty =
            DependencyProperty.Register(
                nameof(DialogBorderThickness),
                typeof(Thickness),
                typeof(DialogHost),
                new PropertyMetadata(new Thickness(1.0)));

        /// <summary>Thickness of the border around the dialog surface; one unit by default.</summary>
        public Thickness DialogBorderThickness
        {
            get => (Thickness)GetValue(DialogBorderThicknessProperty);
            set => SetValue(DialogBorderThicknessProperty, value);
        }

        /// <summary>Session of the dialog currently shown by the host, or <c>null</c> when no dialog is open.</summary>
        public DialogSession? CurrentSession { get; private set; }

        #endregion Dependency Properties

        #region RestoreFocus

        /// <summary>Identifies the <c>RestoreFocusElement</c> attached property.</summary>
        public static readonly DependencyProperty RestoreFocusElementProperty =
            DependencyProperty.RegisterAttached(
                "RestoreFocusElement",
                typeof(IInputElement),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Sets the element that receives keyboard focus when the dialog closes.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetRestoreFocusElement(DependencyObject element, IInputElement? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(RestoreFocusElementProperty, value);
        }

        /// <summary>Gets the element that receives keyboard focus when the dialog closes, or <c>null</c> when focus goes back to the previously focused element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static IInputElement? GetRestoreFocusElement(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (IInputElement?)element.GetValue(RestoreFocusElementProperty);
        }

        /// <summary>Identifies the <c>IsRestoreFocusDisabled</c> dependency property.</summary>
        public static readonly DependencyProperty IsRestoreFocusDisabledProperty =
            DependencyProperty.Register(
                nameof(IsRestoreFocusDisabled),
                typeof(bool),
                typeof(DialogHost),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Whether the host skips restoring keyboard focus to the element that had it before the dialog opened.</summary>
        public bool IsRestoreFocusDisabled
        {
            get => (bool)GetValue(IsRestoreFocusDisabledProperty);
            set => SetValue(IsRestoreFocusDisabledProperty, BooleanBoxes.Box(value));
        }

        #endregion RestoreFocus

    }
}
