using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public partial class CrystalWindow
    {
        private const double _leftMarginDefault = 16;
        private const double _rightMarginDefault = 16;
        private const double _bottomMarginDefault = 16;
        private static readonly double _uniformCornerRadiusDefault = CrystalTheme.DefaultBaseRadius;

        #region UniformCornerRadius

        public static readonly DependencyProperty UniformCornerRadiusProperty
            = DependencyProperty.Register(
                nameof(UniformCornerRadius),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_uniformCornerRadiusDefault));

        public double UniformCornerRadius
        {
            get => (double)GetValue(UniformCornerRadiusProperty);
            set => SetValue(UniformCornerRadiusProperty, value);
        }

        #endregion UniformCornerRadius

        #region HeaderHeight

        public static readonly DependencyProperty HeaderHeightProperty
            = DependencyProperty.Register(
                nameof(HeaderHeight),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(0d, OnHeaderHeightChanged));

        public double HeaderHeight
        {
            get => (double)GetValue(HeaderHeightProperty);
            set => SetValue(HeaderHeightProperty, value);
        }

        #endregion HeaderHeight

        #region Margins

        public static readonly DependencyProperty LeftMarginProperty
            = DependencyProperty.Register(
                nameof(LeftMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_leftMarginDefault));

        public double LeftMargin
        {
            get => (double)GetValue(LeftMarginProperty);
            set => SetValue(LeftMarginProperty, value);
        }

        public static readonly DependencyProperty RightMarginProperty
            = DependencyProperty.Register(
                nameof(RightMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_rightMarginDefault));

        public double RightMargin
        {
            get => (double)GetValue(RightMarginProperty);
            set => SetValue(RightMarginProperty, value);
        }

        public static readonly DependencyProperty BottomMarginProperty
            = DependencyProperty.Register(
                nameof(BottomMargin),
                typeof(double),
                typeof(CrystalWindow),
                new PropertyMetadata(_bottomMarginDefault));

        public double BottomMargin
        {
            get => (double)GetValue(BottomMarginProperty);
            set => SetValue(BottomMarginProperty, value);
        }

        #endregion Margins

        #region Header & Caption Buttons

        public static readonly DependencyProperty ShowLabelProperty
            = DependencyProperty.Register(
                nameof(ShowLabel),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowLabel
        {
            get => (bool)GetValue(ShowLabelProperty);
            set => SetValue(ShowLabelProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowTitleProperty
            = DependencyProperty.Register(
                nameof(ShowTitle),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowTitle
        {
            get => (bool)GetValue(ShowTitleProperty);
            set => SetValue(ShowTitleProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty TitleFontFamilyProperty
            = DependencyProperty.Register(
                nameof(TitleFontFamily),
                typeof(FontFamily),
                typeof(CrystalWindow),
                new PropertyMetadata(default(FontFamily)));

        public FontFamily? TitleFontFamily
        {
            get => (FontFamily?)GetValue(TitleFontFamilyProperty);
            set => SetValue(TitleFontFamilyProperty, value);
        }

        public static readonly DependencyProperty TitleFontWeightProperty
            = DependencyProperty.Register(
                nameof(TitleFontWeight),
                typeof(FontWeight),
                typeof(CrystalWindow),
                new PropertyMetadata(default(FontWeight)));

        public FontWeight TitleFontWeight
        {
            get => (FontWeight)GetValue(TitleFontWeightProperty);
            set => SetValue(TitleFontWeightProperty, value);
        }

        public static readonly DependencyProperty ShowMaximizeButtonProperty
            = DependencyProperty.Register(
                nameof(ShowMaximizeButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowMaximizeButton
        {
            get => (bool)GetValue(ShowMaximizeButtonProperty);
            set => SetValue(ShowMaximizeButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowMinimizeButtonProperty
            = DependencyProperty.Register(
                nameof(ShowMinimizeButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowMinimizeButton
        {
            get => (bool)GetValue(ShowMinimizeButtonProperty);
            set => SetValue(ShowMinimizeButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowCloseButtonProperty
            = DependencyProperty.Register(
                nameof(ShowCloseButton),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowCloseButton
        {
            get => (bool)GetValue(ShowCloseButtonProperty);
            set => SetValue(ShowCloseButtonProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty LeftCommandsProperty
            = DependencyProperty.Register(
                nameof(LeftCommands),
                typeof(CrystalWindowCommands),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public CrystalWindowCommands? LeftCommands
        {
            get => (CrystalWindowCommands?)GetValue(LeftCommandsProperty);
            set => SetValue(LeftCommandsProperty, value);
        }

        public static readonly DependencyProperty RightCommandsProperty
            = DependencyProperty.Register(
                nameof(RightCommands),
                typeof(CrystalWindowCommands),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public CrystalWindowCommands? RightCommands
        {
            get => (CrystalWindowCommands?)GetValue(RightCommandsProperty);
            set => SetValue(RightCommandsProperty, value);
        }

        #endregion Header & Caption Buttons

        #region Overlays & State

        public static readonly DependencyProperty DisabledProperty
            = DependencyProperty.Register(
                nameof(Disabled),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool Disabled
        {
            get => (bool)GetValue(DisabledProperty);
            set => SetValue(DisabledProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty DialogIdentifierProperty
            = DependencyProperty.Register(
                nameof(DialogIdentifier),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public object? DialogIdentifier
        {
            get => GetValue(DialogIdentifierProperty);
            set => SetValue(DialogIdentifierProperty, value);
        }

        public static readonly DependencyProperty InnerDrawerHostProperty
            = DependencyProperty.Register(
                nameof(InnerDrawerHost),
                typeof(DrawerHost),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public DrawerHost? InnerDrawerHost
        {
            get => (DrawerHost?)GetValue(InnerDrawerHostProperty);
            set => SetValue(InnerDrawerHostProperty, value);
        }

        public static readonly DependencyProperty DialogHostsProperty
            = DependencyProperty.Register(
                nameof(DialogHosts),
                typeof(DialogHosts),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public DialogHosts? DialogHosts
        {
            get => (DialogHosts?)GetValue(DialogHostsProperty);
            set => SetValue(DialogHostsProperty, value);
        }

        #endregion Overlays & State

        #region Built-in Banner Properties

        public static readonly DependencyProperty IsBannerOpenProperty
            = DependencyProperty.Register(
                nameof(IsBannerOpen),
                typeof(bool),
                typeof(CrystalWindow),
                new FrameworkPropertyMetadata(
                    BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public bool IsBannerOpen
        {
            get => (bool)GetValue(IsBannerOpenProperty);
            set => SetValue(IsBannerOpenProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty BannerHeaderProperty
            = DependencyProperty.Register(
                nameof(BannerHeader),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public object? BannerHeader
        {
            get => GetValue(BannerHeaderProperty);
            set => SetValue(BannerHeaderProperty, value);
        }

        public static readonly DependencyProperty BannerContentProperty
            = DependencyProperty.Register(
                nameof(BannerContent),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public object? BannerContent
        {
            get => GetValue(BannerContentProperty);
            set => SetValue(BannerContentProperty, value);
        }

        public static readonly DependencyProperty BannerColorProperty
            = DependencyProperty.Register(
                nameof(BannerColor),
                typeof(BannerColor),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerColor.Info));

        public BannerColor BannerColor
        {
            get => (BannerColor)GetValue(BannerColorProperty);
            set => SetValue(BannerColorProperty, value);
        }

        public static readonly DependencyProperty BannerVariantProperty
            = DependencyProperty.Register(
                nameof(BannerVariant),
                typeof(BannerVariant),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerVariant.Subtle));

        public BannerVariant BannerVariant
        {
            get => (BannerVariant)GetValue(BannerVariantProperty);
            set => SetValue(BannerVariantProperty, value);
        }

        public static readonly DependencyProperty BannerSizeProperty
            = DependencyProperty.Register(
                nameof(BannerSize),
                typeof(BannerSize),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerSize.Default));

        public BannerSize BannerSize
        {
            get => (BannerSize)GetValue(BannerSizeProperty);
            set => SetValue(BannerSizeProperty, value);
        }

        public static readonly DependencyProperty BannerLayoutProperty
            = DependencyProperty.Register(
                nameof(BannerLayout),
                typeof(BannerLayout),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerLayout.Inline));

        public BannerLayout BannerLayout
        {
            get => (BannerLayout)GetValue(BannerLayoutProperty);
            set => SetValue(BannerLayoutProperty, value);
        }

        public static readonly DependencyProperty IsBannerClosableProperty
            = DependencyProperty.Register(
                nameof(IsBannerClosable),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool IsBannerClosable
        {
            get => (bool)GetValue(IsBannerClosableProperty);
            set => SetValue(IsBannerClosableProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty ShowBannerIconProperty
            = DependencyProperty.Register(
                nameof(ShowBannerIcon),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        public bool ShowBannerIcon
        {
            get => (bool)GetValue(ShowBannerIconProperty);
            set => SetValue(ShowBannerIconProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty BannerActionContentProperty
            = DependencyProperty.Register(
                nameof(BannerActionContent),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public object? BannerActionContent
        {
            get => GetValue(BannerActionContentProperty);
            set => SetValue(BannerActionContentProperty, value);
        }

        public static readonly DependencyProperty BannerActionContentTemplateProperty
            = DependencyProperty.Register(
                nameof(BannerActionContentTemplate),
                typeof(DataTemplate),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public DataTemplate? BannerActionContentTemplate
        {
            get => (DataTemplate?)GetValue(BannerActionContentTemplateProperty);
            set => SetValue(BannerActionContentTemplateProperty, value);
        }

        public static readonly DependencyProperty BannerCloseCommandProperty
            = DependencyProperty.Register(
                nameof(BannerCloseCommand),
                typeof(ICommand),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public ICommand? BannerCloseCommand
        {
            get => (ICommand?)GetValue(BannerCloseCommandProperty);
            set => SetValue(BannerCloseCommandProperty, value);
        }

        public static readonly DependencyProperty BannerCloseCommandParameterProperty
            = DependencyProperty.Register(
                nameof(BannerCloseCommandParameter),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public object? BannerCloseCommandParameter
        {
            get => GetValue(BannerCloseCommandParameterProperty);
            set => SetValue(BannerCloseCommandParameterProperty, value);
        }

        #endregion Built-in Banner Properties

        #region Version

        public static readonly DependencyProperty VersionProperty
            = DependencyProperty.Register(
                nameof(Version),
                typeof(string),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public string? Version
        {
            get => (string?)GetValue(VersionProperty);
            set => SetValue(VersionProperty, value);
        }

        #endregion Version
    }
}