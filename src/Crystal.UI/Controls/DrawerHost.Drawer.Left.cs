using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Left drawer of the host: its content, chrome and open state.
    /// </summary>
    public partial class DrawerHost
    {
        #region Left Drawer

        private static readonly DependencyPropertyKey _leftDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(LeftDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 1));

        /// <summary>
        /// Identifies the <c>LeftDrawerZIndex</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerZIndexProperty = _leftDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualLeftDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualLeftDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        /// <summary>
        /// Identifies the <c>ActualLeftDrawerOpenMode</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ActualLeftDrawerOpenModeProperty = _actualLeftDrawerOpenModePropertyKey.DependencyProperty;

        /// <summary>
        /// Identifies the <c>LeftDrawerOpenMode</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(LeftDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        /// <summary>
        /// Identifies the <c>LeftDrawerContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerContentProperty =
            DependencyProperty.Register(nameof(LeftDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        /// <summary>
        /// Identifies the <c>LeftDrawerContentTemplate</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        /// <summary>
        /// Identifies the <c>LeftDrawerContentTemplateSelector</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        /// <summary>
        /// Identifies the <c>LeftDrawerContentStringFormat</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        /// <summary>
        /// Identifies the <c>LeftDrawerBackground</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(LeftDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>
        /// Identifies the <c>LeftDrawerBorderBrush</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(LeftDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>
        /// Identifies the <c>LeftDrawerBorderThickness</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(LeftDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        /// <summary>
        /// Identifies the <c>IsLeftDrawerOpen</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsLeftDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsLeftDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsLeftDrawerOpenPropertyChangedCallback));

        /// <summary>
        /// Identifies the <c>LeftDrawerCloseOnClickAway</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(LeftDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        /// <summary>
        /// Identifies the <c>LeftDrawerCornerRadius</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty LeftDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(LeftDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        /// <summary>
        /// Open mode requested for the left drawer, or <c>null</c> to use the open mode of the host.
        /// </summary>
        public DrawerHostOpenMode? LeftDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(LeftDrawerOpenModeProperty);
            set => SetValue(LeftDrawerOpenModeProperty, value);
        }

        /// <summary>
        /// Open mode the left drawer is actually shown with, after the host defaults are applied; read-only.
        /// </summary>
        public DrawerHostOpenMode ActualLeftDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualLeftDrawerOpenModeProperty);
            private set => SetValue(_actualLeftDrawerOpenModePropertyKey, value);
        }

        /// <summary>
        /// Content of the left drawer.
        /// </summary>
        public object? LeftDrawerContent
        {
            get => GetValue(LeftDrawerContentProperty);
            set => SetValue(LeftDrawerContentProperty, value);
        }

        /// <summary>
        /// Template used to display <c>LeftDrawerContent</c>.
        /// </summary>
        public DataTemplate? LeftDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(LeftDrawerContentTemplateProperty);
            set => SetValue(LeftDrawerContentTemplateProperty, value);
        }

        /// <summary>
        /// Selector that chooses the template for <c>LeftDrawerContent</c>.
        /// </summary>
        public DataTemplateSelector? LeftDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(LeftDrawerContentTemplateSelectorProperty);
            set => SetValue(LeftDrawerContentTemplateSelectorProperty, value);
        }

        /// <summary>
        /// Format string applied to <c>LeftDrawerContent</c> when it is displayed as text.
        /// </summary>
        public string? LeftDrawerContentStringFormat
        {
            get => (string?)GetValue(LeftDrawerContentStringFormatProperty);
            set => SetValue(LeftDrawerContentStringFormatProperty, value);
        }

        /// <summary>
        /// Background brush of the left drawer panel; when <c>null</c> the theme surface brush is used.
        /// </summary>
        public Brush? LeftDrawerBackground
        {
            get => (Brush?)GetValue(LeftDrawerBackgroundProperty);
            set => SetValue(LeftDrawerBackgroundProperty, value);
        }

        /// <summary>
        /// Brush of the border of the left drawer panel.
        /// </summary>
        public Brush? LeftDrawerBorderBrush
        {
            get => (Brush?)GetValue(LeftDrawerBorderBrushProperty);
            set => SetValue(LeftDrawerBorderBrushProperty, value);
        }

        /// <summary>
        /// Thickness of the border of the left drawer panel.
        /// </summary>
        public Thickness LeftDrawerBorderThickness
        {
            get => (Thickness)GetValue(LeftDrawerBorderThicknessProperty);
            set => SetValue(LeftDrawerBorderThicknessProperty, value);
        }

        /// <summary>
        /// Whether the left drawer is open; two-way bound by default so the view model can drive it.
        /// </summary>
        public bool IsLeftDrawerOpen
        {
            get => (bool)GetValue(IsLeftDrawerOpenProperty);
            set => SetValue(IsLeftDrawerOpenProperty, value);
        }

        /// <summary>
        /// Z-index the left drawer panel is shown at while it is open; read-only.
        /// </summary>
        public int LeftDrawerZIndex
        {
            get => (int)GetValue(LeftDrawerZIndexProperty);
            private set => SetValue(_leftDrawerZIndexPropertyKey, value);
        }

        /// <summary>
        /// Whether clicking the scrim outside the left drawer closes it. <c>true</c> by default.
        /// </summary>
        public bool LeftDrawerCloseOnClickAway
        {
            get => (bool)GetValue(LeftDrawerCloseOnClickAwayProperty);
            set => SetValue(LeftDrawerCloseOnClickAwayProperty, value);
        }

        /// <summary>
        /// Corner radius of the left drawer panel.
        /// </summary>
        public CornerRadius LeftDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(LeftDrawerCornerRadiusProperty);
            set => SetValue(LeftDrawerCornerRadiusProperty, value);
        }

        #endregion Left Drawer
    }
}
