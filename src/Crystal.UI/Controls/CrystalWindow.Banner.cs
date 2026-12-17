using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public partial class CrystalWindow
    {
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
    }
}
