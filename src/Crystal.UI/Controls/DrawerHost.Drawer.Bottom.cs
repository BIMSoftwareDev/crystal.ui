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
        #region Bottom Drawer

        private static readonly DependencyPropertyKey _bottomDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(BottomDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 2));

        public static readonly DependencyProperty BottomDrawerZIndexProperty = _bottomDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualBottomDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualBottomDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualBottomDrawerOpenModeProperty = _actualBottomDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty BottomDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(BottomDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty BottomDrawerContentProperty =
            DependencyProperty.Register(nameof(BottomDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty BottomDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty BottomDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty BottomDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty BottomDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(BottomDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty BottomDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(BottomDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty BottomDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(BottomDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsBottomDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsBottomDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsBottomDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty BottomDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(BottomDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty BottomDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(BottomDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? BottomDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(BottomDrawerOpenModeProperty);
            set => SetValue(BottomDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualBottomDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualBottomDrawerOpenModeProperty);
            private set => SetValue(_actualBottomDrawerOpenModePropertyKey, value);
        }

        public object? BottomDrawerContent
        {
            get => GetValue(BottomDrawerContentProperty);
            set => SetValue(BottomDrawerContentProperty, value);
        }

        public DataTemplate? BottomDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(BottomDrawerContentTemplateProperty);
            set => SetValue(BottomDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? BottomDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(BottomDrawerContentTemplateSelectorProperty);
            set => SetValue(BottomDrawerContentTemplateSelectorProperty, value);
        }

        public string? BottomDrawerContentStringFormat
        {
            get => (string?)GetValue(BottomDrawerContentStringFormatProperty);
            set => SetValue(BottomDrawerContentStringFormatProperty, value);
        }

        public Brush? BottomDrawerBackground
        {
            get => (Brush?)GetValue(BottomDrawerBackgroundProperty);
            set => SetValue(BottomDrawerBackgroundProperty, value);
        }

        public Brush? BottomDrawerBorderBrush
        {
            get => (Brush?)GetValue(BottomDrawerBorderBrushProperty);
            set => SetValue(BottomDrawerBorderBrushProperty, value);
        }

        public Thickness BottomDrawerBorderThickness
        {
            get => (Thickness)GetValue(BottomDrawerBorderThicknessProperty);
            set => SetValue(BottomDrawerBorderThicknessProperty, value);
        }

        public bool IsBottomDrawerOpen
        {
            get => (bool)GetValue(IsBottomDrawerOpenProperty);
            set => SetValue(IsBottomDrawerOpenProperty, value);
        }

        public int BottomDrawerZIndex
        {
            get => (int)GetValue(BottomDrawerZIndexProperty);
            private set => SetValue(_bottomDrawerZIndexPropertyKey, value);
        }

        public bool BottomDrawerCloseOnClickAway
        {
            get => (bool)GetValue(BottomDrawerCloseOnClickAwayProperty);
            set => SetValue(BottomDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius BottomDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(BottomDrawerCornerRadiusProperty);
            set => SetValue(BottomDrawerCornerRadiusProperty, value);
        }

        #endregion Bottom Drawer
    }
}
