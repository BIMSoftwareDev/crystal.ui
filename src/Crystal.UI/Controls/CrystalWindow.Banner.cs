using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Window that can show a built-in banner across its content area, controlled by the properties in this part of the class.
    /// </summary>
    public partial class CrystalWindow
    {
        #region Built-in Banner Properties

        /// <summary>
        /// Identifies the <c>IsBannerOpen</c> dependency property.
        /// Bound two ways by default.
        /// </summary>
        public static readonly DependencyProperty IsBannerOpenProperty
            = DependencyProperty.Register(
                nameof(IsBannerOpen),
                typeof(bool),
                typeof(CrystalWindow),
                new FrameworkPropertyMetadata(
                    BooleanBoxes.FalseBox,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// Gets or sets a value indicating whether the built-in banner is shown. Default is <c>false</c>.
        /// </summary>
        public bool IsBannerOpen
        {
            get => (bool)GetValue(IsBannerOpenProperty);
            set => SetValue(IsBannerOpenProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>BannerHeader</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerHeaderProperty
            = DependencyProperty.Register(
                nameof(BannerHeader),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the header content of the built-in banner, usually a short title.
        /// </summary>
        public object? BannerHeader
        {
            get => GetValue(BannerHeaderProperty);
            set => SetValue(BannerHeaderProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerContentProperty
            = DependencyProperty.Register(
                nameof(BannerContent),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the message content of the built-in banner.
        /// </summary>
        public object? BannerContent
        {
            get => GetValue(BannerContentProperty);
            set => SetValue(BannerContentProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerColor</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerColorProperty
            = DependencyProperty.Register(
                nameof(BannerColor),
                typeof(BannerColor),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerColor.Info));

        /// <summary>
        /// Gets or sets the status color of the built-in banner. Default is <c>BannerColor.Info</c>.
        /// </summary>
        public BannerColor BannerColor
        {
            get => (BannerColor)GetValue(BannerColorProperty);
            set => SetValue(BannerColorProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerVariant</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerVariantProperty
            = DependencyProperty.Register(
                nameof(BannerVariant),
                typeof(BannerVariant),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerVariant.Subtle));

        /// <summary>
        /// Gets or sets the visual variant of the built-in banner. Default is <c>BannerVariant.Subtle</c>.
        /// </summary>
        public BannerVariant BannerVariant
        {
            get => (BannerVariant)GetValue(BannerVariantProperty);
            set => SetValue(BannerVariantProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerSize</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerSizeProperty
            = DependencyProperty.Register(
                nameof(BannerSize),
                typeof(BannerSize),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerSize.Default));

        /// <summary>
        /// Gets or sets the size of the built-in banner. Default is <c>BannerSize.Default</c>.
        /// </summary>
        public BannerSize BannerSize
        {
            get => (BannerSize)GetValue(BannerSizeProperty);
            set => SetValue(BannerSizeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerLayout</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerLayoutProperty
            = DependencyProperty.Register(
                nameof(BannerLayout),
                typeof(BannerLayout),
                typeof(CrystalWindow),
                new PropertyMetadata(BannerLayout.Inline));

        /// <summary>
        /// Gets or sets how the parts of the built-in banner are arranged. Default is <c>BannerLayout.Inline</c>.
        /// </summary>
        public BannerLayout BannerLayout
        {
            get => (BannerLayout)GetValue(BannerLayoutProperty);
            set => SetValue(BannerLayoutProperty, value);
        }

        /// <summary>
        /// Identifies the <c>IsBannerClosable</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty IsBannerClosableProperty
            = DependencyProperty.Register(
                nameof(IsBannerClosable),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets or sets a value indicating whether the built-in banner shows a close button. Default is <c>true</c>.
        /// </summary>
        public bool IsBannerClosable
        {
            get => (bool)GetValue(IsBannerClosableProperty);
            set => SetValue(IsBannerClosableProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>ShowBannerIcon</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowBannerIconProperty
            = DependencyProperty.Register(
                nameof(ShowBannerIcon),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.TrueBox));

        /// <summary>
        /// Gets or sets a value indicating whether the icon of the built-in banner is shown. Default is <c>true</c>.
        /// </summary>
        public bool ShowBannerIcon
        {
            get => (bool)GetValue(ShowBannerIconProperty);
            set => SetValue(ShowBannerIconProperty, BooleanBoxes.Box(value));
        }

        /// <summary>
        /// Identifies the <c>BannerActionContent</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerActionContentProperty
            = DependencyProperty.Register(
                nameof(BannerActionContent),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the content of the action slot of the built-in banner, usually a button.
        /// </summary>
        public object? BannerActionContent
        {
            get => GetValue(BannerActionContentProperty);
            set => SetValue(BannerActionContentProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerActionContentTemplate</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerActionContentTemplateProperty
            = DependencyProperty.Register(
                nameof(BannerActionContentTemplate),
                typeof(DataTemplate),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the data template used to display <c>BannerActionContent</c>.
        /// </summary>
        public DataTemplate? BannerActionContentTemplate
        {
            get => (DataTemplate?)GetValue(BannerActionContentTemplateProperty);
            set => SetValue(BannerActionContentTemplateProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerCloseCommand</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerCloseCommandProperty
            = DependencyProperty.Register(
                nameof(BannerCloseCommand),
                typeof(ICommand),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the command executed when the user closes the built-in banner.
        /// </summary>
        public ICommand? BannerCloseCommand
        {
            get => (ICommand?)GetValue(BannerCloseCommandProperty);
            set => SetValue(BannerCloseCommandProperty, value);
        }

        /// <summary>
        /// Identifies the <c>BannerCloseCommandParameter</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty BannerCloseCommandParameterProperty
            = DependencyProperty.Register(
                nameof(BannerCloseCommandParameter),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the parameter passed to <c>BannerCloseCommand</c>.
        /// </summary>
        public object? BannerCloseCommandParameter
        {
            get => GetValue(BannerCloseCommandParameterProperty);
            set => SetValue(BannerCloseCommandParameterProperty, value);
        }

        #endregion Built-in Banner Properties
    }
}
