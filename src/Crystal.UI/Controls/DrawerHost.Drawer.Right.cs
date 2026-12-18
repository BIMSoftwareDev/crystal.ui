using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Right drawer of the host: its content, chrome and open state.</summary>
    public partial class DrawerHost
    {
        #region Right Drawer

        private static readonly DependencyPropertyKey _rightDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(RightDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex));

        /// <summary>Identifies the <c>RightDrawerZIndex</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerZIndexProperty = _rightDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualRightDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualRightDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        /// <summary>Identifies the <c>ActualRightDrawerOpenMode</c> dependency property.</summary>
        public static readonly DependencyProperty ActualRightDrawerOpenModeProperty = _actualRightDrawerOpenModePropertyKey.DependencyProperty;

        /// <summary>Identifies the <c>RightDrawerOpenMode</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(RightDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        /// <summary>Identifies the <c>RightDrawerContent</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerContentProperty =
            DependencyProperty.Register(nameof(RightDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        /// <summary>Identifies the <c>RightDrawerContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(RightDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        /// <summary>Identifies the <c>RightDrawerContentTemplateSelector</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(RightDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        /// <summary>Identifies the <c>RightDrawerContentStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(RightDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        /// <summary>Identifies the <c>RightDrawerBackground</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(RightDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>Identifies the <c>RightDrawerBorderBrush</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(RightDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>Identifies the <c>RightDrawerBorderThickness</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(RightDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        /// <summary>Identifies the <c>IsRightDrawerOpen</c> dependency property.</summary>
        public static readonly DependencyProperty IsRightDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsRightDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsRightDrawerOpenPropertyChangedCallback));

        /// <summary>Identifies the <c>RightDrawerCloseOnClickAway</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(RightDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        /// <summary>Identifies the <c>RightDrawerCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty RightDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(RightDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        /// <summary>Open mode requested for the right drawer, or <c>null</c> to use the open mode of the host.</summary>
        public DrawerHostOpenMode? RightDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(RightDrawerOpenModeProperty);
            set => SetValue(RightDrawerOpenModeProperty, value);
        }

        /// <summary>Open mode the right drawer is actually shown with, after the host defaults are applied; read-only.</summary>
        public DrawerHostOpenMode ActualRightDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualRightDrawerOpenModeProperty);
            private set => SetValue(_actualRightDrawerOpenModePropertyKey, value);
        }

        /// <summary>Content of the right drawer.</summary>
        public object? RightDrawerContent
        {
            get => GetValue(RightDrawerContentProperty);
            set => SetValue(RightDrawerContentProperty, value);
        }

        /// <summary>Template used to display <c>RightDrawerContent</c>.</summary>
        public DataTemplate? RightDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(RightDrawerContentTemplateProperty);
            set => SetValue(RightDrawerContentTemplateProperty, value);
        }

        /// <summary>Selector that chooses the template for <c>RightDrawerContent</c>.</summary>
        public DataTemplateSelector? RightDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(RightDrawerContentTemplateSelectorProperty);
            set => SetValue(RightDrawerContentTemplateSelectorProperty, value);
        }

        /// <summary>Format string applied to <c>RightDrawerContent</c> when it is displayed as text.</summary>
        public string? RightDrawerContentStringFormat
        {
            get => (string?)GetValue(RightDrawerContentStringFormatProperty);
            set => SetValue(RightDrawerContentStringFormatProperty, value);
        }

        /// <summary>Background brush of the right drawer panel; when <c>null</c> the theme surface brush is used.</summary>
        public Brush? RightDrawerBackground
        {
            get => (Brush?)GetValue(RightDrawerBackgroundProperty);
            set => SetValue(RightDrawerBackgroundProperty, value);
        }

        /// <summary>Brush of the border of the right drawer panel.</summary>
        public Brush? RightDrawerBorderBrush
        {
            get => (Brush?)GetValue(RightDrawerBorderBrushProperty);
            set => SetValue(RightDrawerBorderBrushProperty, value);
        }

        /// <summary>Thickness of the border of the right drawer panel.</summary>
        public Thickness RightDrawerBorderThickness
        {
            get => (Thickness)GetValue(RightDrawerBorderThicknessProperty);
            set => SetValue(RightDrawerBorderThicknessProperty, value);
        }

        /// <summary>Whether the right drawer is open; two-way bound by default so the view model can drive it.</summary>
        public bool IsRightDrawerOpen
        {
            get => (bool)GetValue(IsRightDrawerOpenProperty);
            set => SetValue(IsRightDrawerOpenProperty, value);
        }

        /// <summary>Z-index the right drawer panel is shown at while it is open; read-only.</summary>
        public int RightDrawerZIndex
        {
            get => (int)GetValue(RightDrawerZIndexProperty);
            private set => SetValue(_rightDrawerZIndexPropertyKey, value);
        }

        /// <summary>Whether clicking the scrim outside the right drawer closes it. <c>true</c> by default.</summary>
        public bool RightDrawerCloseOnClickAway
        {
            get => (bool)GetValue(RightDrawerCloseOnClickAwayProperty);
            set => SetValue(RightDrawerCloseOnClickAwayProperty, value);
        }

        /// <summary>Corner radius of the right drawer panel.</summary>
        public CornerRadius RightDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(RightDrawerCornerRadiusProperty);
            set => SetValue(RightDrawerCornerRadiusProperty, value);
        }

        #endregion Right Drawer
    }
}
