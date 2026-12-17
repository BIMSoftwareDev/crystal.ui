using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class DrawerHost
    {
        #region Top Drawer

        private static readonly DependencyPropertyKey _topDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(TopDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 3));

        public static readonly DependencyProperty TopDrawerZIndexProperty = _topDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualTopDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualTopDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualTopDrawerOpenModeProperty = _actualTopDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty TopDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(TopDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty TopDrawerContentProperty =
            DependencyProperty.Register(nameof(TopDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty TopDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(TopDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty TopDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(TopDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty TopDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(TopDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty TopDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(TopDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty TopDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(TopDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty TopDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(TopDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsTopDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsTopDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsTopDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty TopDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(TopDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty TopDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(TopDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? TopDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(TopDrawerOpenModeProperty);
            set => SetValue(TopDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualTopDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualTopDrawerOpenModeProperty);
            private set => SetValue(_actualTopDrawerOpenModePropertyKey, value);
        }

        public object? TopDrawerContent
        {
            get => GetValue(TopDrawerContentProperty);
            set => SetValue(TopDrawerContentProperty, value);
        }

        public DataTemplate? TopDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(TopDrawerContentTemplateProperty);
            set => SetValue(TopDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? TopDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(TopDrawerContentTemplateSelectorProperty);
            set => SetValue(TopDrawerContentTemplateSelectorProperty, value);
        }

        public string? TopDrawerContentStringFormat
        {
            get => (string?)GetValue(TopDrawerContentStringFormatProperty);
            set => SetValue(TopDrawerContentStringFormatProperty, value);
        }

        public Brush? TopDrawerBackground
        {
            get => (Brush?)GetValue(TopDrawerBackgroundProperty);
            set => SetValue(TopDrawerBackgroundProperty, value);
        }

        public Brush? TopDrawerBorderBrush
        {
            get => (Brush?)GetValue(TopDrawerBorderBrushProperty);
            set => SetValue(TopDrawerBorderBrushProperty, value);
        }

        public Thickness TopDrawerBorderThickness
        {
            get => (Thickness)GetValue(TopDrawerBorderThicknessProperty);
            set => SetValue(TopDrawerBorderThicknessProperty, value);
        }

        public bool IsTopDrawerOpen
        {
            get => (bool)GetValue(IsTopDrawerOpenProperty);
            set => SetValue(IsTopDrawerOpenProperty, value);
        }

        public int TopDrawerZIndex
        {
            get => (int)GetValue(TopDrawerZIndexProperty);
            private set => SetValue(_topDrawerZIndexPropertyKey, value);
        }

        public bool TopDrawerCloseOnClickAway
        {
            get => (bool)GetValue(TopDrawerCloseOnClickAwayProperty);
            set => SetValue(TopDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius TopDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(TopDrawerCornerRadiusProperty);
            set => SetValue(TopDrawerCornerRadiusProperty, value);
        }

        #endregion Top Drawer
    }
}
