using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a host that shows drawers docked to its edges, either inside its content area or in a modal layer over it.</summary>
    public partial class DrawerHost
    {
        #region Bottom Drawer

        private static readonly DependencyPropertyKey _bottomDrawerZIndexPropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(BottomDrawerZIndex), typeof(int), typeof(DrawerHost), new PropertyMetadata(_modalBaseZIndex + 2));

        /// <summary>Identifies the read only <c>BottomDrawerZIndex</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerZIndexProperty = _bottomDrawerZIndexPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey _actualBottomDrawerOpenModePropertyKey =
            DependencyProperty.RegisterReadOnly(nameof(ActualBottomDrawerOpenMode), typeof(DrawerHostOpenMode), typeof(DrawerHost), new PropertyMetadata(DrawerHostOpenMode.Modal));

        /// <summary>Identifies the read only <c>ActualBottomDrawerOpenMode</c> dependency property.</summary>
        public static readonly DependencyProperty ActualBottomDrawerOpenModeProperty = _actualBottomDrawerOpenModePropertyKey.DependencyProperty;

        /// <summary>Identifies the <c>BottomDrawerOpenMode</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerOpenModeProperty =
            DependencyProperty.Register(nameof(BottomDrawerOpenMode), typeof(DrawerHostOpenMode?), typeof(DrawerHost), new PropertyMetadata(null, OnDrawerSpecificOpenModeChanged));

        /// <summary>Identifies the <c>BottomDrawerContent</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerContentProperty =
            DependencyProperty.Register(nameof(BottomDrawerContent), typeof(object), typeof(DrawerHost), new PropertyMetadata(default(object)));

        /// <summary>Identifies the <c>BottomDrawerContentTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerContentTemplateProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentTemplate), typeof(DataTemplate), typeof(DrawerHost), new PropertyMetadata(default(DataTemplate)));

        /// <summary>Identifies the <c>BottomDrawerContentTemplateSelector</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerContentTemplateSelectorProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentTemplateSelector), typeof(DataTemplateSelector), typeof(DrawerHost), new PropertyMetadata(default(DataTemplateSelector)));

        /// <summary>Identifies the <c>BottomDrawerContentStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerContentStringFormatProperty =
            DependencyProperty.Register(nameof(BottomDrawerContentStringFormat), typeof(string), typeof(DrawerHost), new PropertyMetadata(default(string)));

        /// <summary>Identifies the <c>BottomDrawerBackground</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerBackgroundProperty =
            DependencyProperty.Register(nameof(BottomDrawerBackground), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>Identifies the <c>BottomDrawerBorderBrush</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerBorderBrushProperty =
            DependencyProperty.Register(nameof(BottomDrawerBorderBrush), typeof(Brush), typeof(DrawerHost), new PropertyMetadata(default(Brush)));

        /// <summary>Identifies the <c>BottomDrawerBorderThickness</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerBorderThicknessProperty =
            DependencyProperty.Register(nameof(BottomDrawerBorderThickness), typeof(Thickness), typeof(DrawerHost), new PropertyMetadata(default(Thickness)));

        /// <summary>Identifies the <c>IsBottomDrawerOpen</c> dependency property.</summary>
        public static readonly DependencyProperty IsBottomDrawerOpenProperty =
            DependencyProperty.Register(
                nameof(IsBottomDrawerOpen),
                typeof(bool),
                typeof(DrawerHost),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, IsBottomDrawerOpenPropertyChangedCallback));

        /// <summary>Identifies the <c>BottomDrawerCloseOnClickAway</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerCloseOnClickAwayProperty =
            DependencyProperty.Register(nameof(BottomDrawerCloseOnClickAway), typeof(bool), typeof(DrawerHost), new PropertyMetadata(true));

        /// <summary>Identifies the <c>BottomDrawerCornerRadius</c> dependency property.</summary>
        public static readonly DependencyProperty BottomDrawerCornerRadiusProperty =
            DependencyProperty.Register(nameof(BottomDrawerCornerRadius), typeof(CornerRadius), typeof(DrawerHost), new PropertyMetadata(default(CornerRadius)));

        /// <summary>Gets or sets the open mode of the bottom drawer, or null to use the open mode shared by the whole host.</summary>
        public DrawerHostOpenMode? BottomDrawerOpenMode
        {
            get => (DrawerHostOpenMode?)GetValue(BottomDrawerOpenModeProperty);
            set => SetValue(BottomDrawerOpenModeProperty, value);
        }

        /// <summary>Gets the open mode the bottom drawer actually uses, after the mode of the host and the current state are taken into account; modal by default.</summary>
        public DrawerHostOpenMode ActualBottomDrawerOpenMode
        {
            get => (DrawerHostOpenMode)GetValue(ActualBottomDrawerOpenModeProperty);
            private set => SetValue(_actualBottomDrawerOpenModePropertyKey, value);
        }

        /// <summary>Gets or sets the content shown inside the bottom drawer.</summary>
        public object? BottomDrawerContent
        {
            get => GetValue(BottomDrawerContentProperty);
            set => SetValue(BottomDrawerContentProperty, value);
        }

        /// <summary>Gets or sets the template used to show the content of the bottom drawer.</summary>
        public DataTemplate? BottomDrawerContentTemplate
        {
            get => (DataTemplate?)GetValue(BottomDrawerContentTemplateProperty);
            set => SetValue(BottomDrawerContentTemplateProperty, value);
        }

        /// <summary>Gets or sets the selector that chooses the template of the bottom drawer content by the data object.</summary>
        public DataTemplateSelector? BottomDrawerContentTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(BottomDrawerContentTemplateSelectorProperty);
            set => SetValue(BottomDrawerContentTemplateSelectorProperty, value);
        }

        /// <summary>Gets or sets the format string applied to the bottom drawer content when it is shown as text.</summary>
        public string? BottomDrawerContentStringFormat
        {
            get => (string?)GetValue(BottomDrawerContentStringFormatProperty);
            set => SetValue(BottomDrawerContentStringFormatProperty, value);
        }

        /// <summary>Gets or sets the background brush of the bottom drawer panel.</summary>
        public Brush? BottomDrawerBackground
        {
            get => (Brush?)GetValue(BottomDrawerBackgroundProperty);
            set => SetValue(BottomDrawerBackgroundProperty, value);
        }

        /// <summary>Gets or sets the brush of the border around the bottom drawer panel.</summary>
        public Brush? BottomDrawerBorderBrush
        {
            get => (Brush?)GetValue(BottomDrawerBorderBrushProperty);
            set => SetValue(BottomDrawerBorderBrushProperty, value);
        }

        /// <summary>Gets or sets the thickness of the border around the bottom drawer panel.</summary>
        public Thickness BottomDrawerBorderThickness
        {
            get => (Thickness)GetValue(BottomDrawerBorderThicknessProperty);
            set => SetValue(BottomDrawerBorderThicknessProperty, value);
        }

        /// <summary>Gets or sets a value indicating whether the bottom drawer is open.</summary>
        public bool IsBottomDrawerOpen
        {
            get => (bool)GetValue(IsBottomDrawerOpenProperty);
            set => SetValue(IsBottomDrawerOpenProperty, value);
        }

        /// <summary>Gets the z-index the bottom drawer panel is placed at inside the host.</summary>
        public int BottomDrawerZIndex
        {
            get => (int)GetValue(BottomDrawerZIndexProperty);
            private set => SetValue(_bottomDrawerZIndexPropertyKey, value);
        }

        /// <summary>Gets or sets a value indicating whether the bottom drawer closes when the user clicks the area outside it; enabled by default.</summary>
        public bool BottomDrawerCloseOnClickAway
        {
            get => (bool)GetValue(BottomDrawerCloseOnClickAwayProperty);
            set => SetValue(BottomDrawerCloseOnClickAwayProperty, value);
        }

        /// <summary>Gets or sets the corner radius of the bottom drawer panel.</summary>
        public CornerRadius BottomDrawerCornerRadius
        {
            get => (CornerRadius)GetValue(BottomDrawerCornerRadiusProperty);
            set => SetValue(BottomDrawerCornerRadiusProperty, value);
        }

        #endregion Bottom Drawer
    }
}
