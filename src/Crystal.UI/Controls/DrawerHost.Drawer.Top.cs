using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Host of the four overlay drawers of a window, one at each edge, that slide over its content;
    /// this part holds the top drawer.
    /// </summary>
    public partial class DrawerHost
    {
        #region Top Drawer

        private static readonly DependencyPropertyKey _topDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(TopDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 3));

        /// <summary>Identifies the <c>TopDrawerZIndex</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerZIndexProperty = _topDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualTopDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualTopDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        /// <summary>Identifies the read-only <c>ActualTopDrawerOpenMode</c> dependency property.</summary>
        public static readonly DependencyProperty ActualTopDrawerOpenModeProperty = _actualTopDrawerOpenModePropertyKey.DependencyProperty;

        /// <summary>Identifies the <c>TopDrawerOpenMode</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(TopDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        /// <summary>Identifies the <c>TopDrawerContent</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerContentProperty =
            DependencyProperty.Register(nameof(TopDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        /// <summary>Identifies the <c>TopDrawerContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(TopDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        /// <summary>Identifies the <c>TopDrawerContentTemplateSelector</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(TopDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        /// <summary>Identifies the <c>TopDrawerContentStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(TopDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        /// <summary>Identifies the <c>TopDrawerBackground</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(TopDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>Identifies the <c>TopDrawerBorderBrush</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(TopDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>Identifies the <c>TopDrawerBorderThickness</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(TopDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        /// <summary>Identifies the <c>IsTopDrawerOpen</c> dependency property.</summary>
        public static readonly DependencyProperty IsTopDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsTopDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsTopDrawerOpenPropertyChangedCallback));

        /// <summary>Identifies the <c>TopDrawerCloseOnClickAway</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(TopDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        /// <summary>Identifies the <c>TopDrawerCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty TopDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(TopDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        /// <summary>Gets or sets the open mode of the top drawer; <c>null</c> falls back to the host-wide <c>OpenMode</c>.</summary>
        public DrawerHostOpenMode? TopDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(TopDrawerOpenModeProperty);
            set => SetValue(TopDrawerOpenModeProperty, value);
        }

        /// <summary>Gets the open mode the top drawer is shown with: its own mode, or the host-wide one when it has none.</summary>
        public DrawerHostOpenMode ActualTopDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualTopDrawerOpenModeProperty);
            private set => SetValue(_actualTopDrawerOpenModePropertyKey, value);
        }

        /// <summary>Gets or sets the content of the top drawer.</summary>
        public object? TopDrawerContent
        {
            get => GetValue(TopDrawerContentProperty);
            set => SetValue(TopDrawerContentProperty, value);
        }

        /// <summary>Gets or sets the template that renders the content of the top drawer.</summary>
        public DataTemplate? TopDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(TopDrawerContentTemplateProperty);
            set => SetValue(TopDrawerContentTemplateProperty, value);
        }

        /// <summary>Gets or sets the selector that picks the template of the top drawer content.</summary>
        public DataTemplateSelector? TopDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(TopDrawerContentTemplateSelectorProperty);
            set => SetValue(TopDrawerContentTemplateSelectorProperty, value);
        }

        /// <summary>Gets or sets the format string applied to the content of the top drawer when it is bound to a non-visual value.</summary>
        public string? TopDrawerContentStringFormat
        {
            get => (string?)GetValue(TopDrawerContentStringFormatProperty);
            set => SetValue(TopDrawerContentStringFormatProperty, value);
        }

        /// <summary>Gets or sets the background brush of the top drawer surface.</summary>
        public Brush? TopDrawerBackground
        {
            get => (Brush?)GetValue(TopDrawerBackgroundProperty);
            set => SetValue(TopDrawerBackgroundProperty, value);
        }

        /// <summary>Gets or sets the border brush of the top drawer surface.</summary>
        public Brush? TopDrawerBorderBrush
        {
            get => (Brush?)GetValue(TopDrawerBorderBrushProperty);
            set => SetValue(TopDrawerBorderBrushProperty, value);
        }

        /// <summary>Gets or sets the border thickness of the top drawer surface.</summary>
        public Thickness TopDrawerBorderThickness
        {
            get => (Thickness)GetValue(TopDrawerBorderThicknessProperty);
            set => SetValue(TopDrawerBorderThicknessProperty, value);
        }

        /// <summary>Gets or sets a value indicating whether the top drawer is open; bound two-way by default.</summary>
        public bool IsTopDrawerOpen
        {
            get => (bool)GetValue(IsTopDrawerOpenProperty);
            set => SetValue(IsTopDrawerOpenProperty, value);
        }

        /// <summary>Gets the Z index of the top drawer, set above the other drawers.</summary>
        public int TopDrawerZIndex
        {
            get => (int)GetValue(TopDrawerZIndexProperty);
            private set => SetValue(_topDrawerZIndexPropertyKey, value);
        }

        /// <summary>Gets or sets a value indicating whether the top drawer closes when the user clicks outside it; <c>true</c> by default.</summary>
        public bool TopDrawerCloseOnClickAway
        {
            get => (bool)GetValue(TopDrawerCloseOnClickAwayProperty);
            set => SetValue(TopDrawerCloseOnClickAwayProperty, value);
        }

        /// <summary>Gets or sets the corner radius of the top drawer surface.</summary>
        public CornerRadius TopDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(TopDrawerCornerRadiusProperty);
            set => SetValue(TopDrawerCornerRadiusProperty, value);
        }

        #endregion Top Drawer
    }
}
