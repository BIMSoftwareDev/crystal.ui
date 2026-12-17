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
