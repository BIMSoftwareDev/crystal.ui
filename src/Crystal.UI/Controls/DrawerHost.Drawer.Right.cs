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
        #region Right Drawer

        private static readonly DependencyPropertyKey _rightDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(RightDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex));

        public static readonly DependencyProperty RightDrawerZIndexProperty = _rightDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualRightDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualRightDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        public static readonly DependencyProperty ActualRightDrawerOpenModeProperty = _actualRightDrawerOpenModePropertyKey.DependencyProperty;

        public static readonly DependencyProperty RightDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(RightDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        public static readonly DependencyProperty RightDrawerContentProperty =
            DependencyProperty.Register(nameof(RightDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        public static readonly DependencyProperty RightDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(RightDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        public static readonly DependencyProperty RightDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(RightDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        public static readonly DependencyProperty RightDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(RightDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        public static readonly DependencyProperty RightDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(RightDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty RightDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(RightDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        public static readonly DependencyProperty RightDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(RightDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        public static readonly DependencyProperty IsRightDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsRightDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsRightDrawerOpenPropertyChangedCallback));

        public static readonly DependencyProperty RightDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(RightDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        public static readonly DependencyProperty RightDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(RightDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        public DrawerHostOpenMode? RightDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(RightDrawerOpenModeProperty);
            set => SetValue(RightDrawerOpenModeProperty, value);
        }

        public DrawerHostOpenMode ActualRightDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualRightDrawerOpenModeProperty);
            private set => SetValue(_actualRightDrawerOpenModePropertyKey, value);
        }

        public object? RightDrawerContent
        {
            get => GetValue(RightDrawerContentProperty);
            set => SetValue(RightDrawerContentProperty, value);
        }

        public DataTemplate? RightDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(RightDrawerContentTemplateProperty);
            set => SetValue(RightDrawerContentTemplateProperty, value);
        }

        public DataTemplateSelector? RightDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(RightDrawerContentTemplateSelectorProperty);
            set => SetValue(RightDrawerContentTemplateSelectorProperty, value);
        }

        public string? RightDrawerContentStringFormat
        {
            get => (string?)GetValue(RightDrawerContentStringFormatProperty);
            set => SetValue(RightDrawerContentStringFormatProperty, value);
        }

        public Brush? RightDrawerBackground
        {
            get => (Brush?)GetValue(RightDrawerBackgroundProperty);
            set => SetValue(RightDrawerBackgroundProperty, value);
        }

        public Brush? RightDrawerBorderBrush
        {
            get => (Brush?)GetValue(RightDrawerBorderBrushProperty);
            set => SetValue(RightDrawerBorderBrushProperty, value);
        }

        public Thickness RightDrawerBorderThickness
        {
            get => (Thickness)GetValue(RightDrawerBorderThicknessProperty);
            set => SetValue(RightDrawerBorderThicknessProperty, value);
        }

        public bool IsRightDrawerOpen
        {
            get => (bool)GetValue(IsRightDrawerOpenProperty);
            set => SetValue(IsRightDrawerOpenProperty, value);
        }

        public int RightDrawerZIndex
        {
            get => (int)GetValue(RightDrawerZIndexProperty);
            private set => SetValue(_rightDrawerZIndexPropertyKey, value);
        }

        public bool RightDrawerCloseOnClickAway
        {
            get => (bool)GetValue(RightDrawerCloseOnClickAwayProperty);
            set => SetValue(RightDrawerCloseOnClickAwayProperty, value);
        }

        public CornerRadius RightDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(RightDrawerCornerRadiusProperty);
            set => SetValue(RightDrawerCornerRadiusProperty, value);
        }

        #endregion Right Drawer
    }
}
