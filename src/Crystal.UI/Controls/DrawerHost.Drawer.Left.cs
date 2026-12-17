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
        #region Left Drawer

        private static readonly DependencyPropertyKey _leftDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(LeftDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 1));

        public static readonly DependencyProperty LeftDrawerZIndexProperty = _leftDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualLeftDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualLeftDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualLeftDrawerOpenModeProperty = _actualLeftDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty LeftDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(LeftDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty LeftDrawerContentProperty =
            DependencyProperty.Register(nameof(LeftDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty LeftDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty LeftDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty LeftDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(LeftDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty LeftDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(LeftDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty LeftDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(LeftDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty LeftDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(LeftDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsLeftDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsLeftDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsLeftDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty LeftDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(LeftDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty LeftDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(LeftDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? LeftDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(LeftDrawerOpenModeProperty);
            set => SetValue(LeftDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualLeftDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualLeftDrawerOpenModeProperty);
            private set => SetValue(_actualLeftDrawerOpenModePropertyKey, value);
        }

        public object? LeftDrawerContent
        {
            get => GetValue(LeftDrawerContentProperty);
            set => SetValue(LeftDrawerContentProperty, value);
        }

        public DataTemplate? LeftDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(LeftDrawerContentTemplateProperty);
            set => SetValue(LeftDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? LeftDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(LeftDrawerContentTemplateSelectorProperty);
            set => SetValue(LeftDrawerContentTemplateSelectorProperty, value);
        }

        public string? LeftDrawerContentStringFormat
        {
            get => (string?)GetValue(LeftDrawerContentStringFormatProperty);
            set => SetValue(LeftDrawerContentStringFormatProperty, value);
        }

        public Brush? LeftDrawerBackground
        {
            get => (Brush?)GetValue(LeftDrawerBackgroundProperty);
            set => SetValue(LeftDrawerBackgroundProperty, value);
        }

        public Brush? LeftDrawerBorderBrush
        {
            get => (Brush?)GetValue(LeftDrawerBorderBrushProperty);
            set => SetValue(LeftDrawerBorderBrushProperty, value);
        }

        public Thickness LeftDrawerBorderThickness
        {
            get => (Thickness)GetValue(LeftDrawerBorderThicknessProperty);
            set => SetValue(LeftDrawerBorderThicknessProperty, value);
        }

        public bool IsLeftDrawerOpen
        {
            get => (bool)GetValue(IsLeftDrawerOpenProperty);
            set => SetValue(IsLeftDrawerOpenProperty, value);
        }

        public int LeftDrawerZIndex
        {
            get => (int)GetValue(LeftDrawerZIndexProperty);
            private set => SetValue(_leftDrawerZIndexPropertyKey, value);
        }

        public bool LeftDrawerCloseOnClickAway
        {
            get => (bool)GetValue(LeftDrawerCloseOnClickAwayProperty);
            set => SetValue(LeftDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius LeftDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(LeftDrawerCornerRadiusProperty);
            set => SetValue(LeftDrawerCornerRadiusProperty, value);
        }

        #endregion Left Drawer
    }
}
