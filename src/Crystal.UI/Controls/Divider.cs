using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Позиция заголовка относительно линии <see cref="Divider"/>.
    /// </summary>
    public enum DividerHeaderPlacement
    {
        /// <summary>По центру в разрыве линии.</summary>
        Center,

        /// <summary>Слева в разрыве линии (для Vertical — сверху).</summary>
        Left,

        /// <summary>Справа в разрыве линии (для Vertical — снизу).</summary>
        Right,

        /// <summary>Слева под линией (по умолчанию).</summary>
        LeftBottom,

        /// <summary>По центру под линией.</summary>
        CenterBottom,

        /// <summary>Справа под линией.</summary>
        RightBottom,

        /// <summary>Слева над линией (заголовок секции).</summary>
        LeftTop,

        /// <summary>По центру над линией.</summary>
        CenterTop,

        /// <summary>Справа над линией.</summary>
        RightTop
    }

    /// <summary>
    /// Стиль начертания линии <see cref="Divider"/>.
    /// </summary>
    public enum DividerLineStyle
    {
        Solid,
        Dashed,
        Dotted
    }

    /// <summary>
    /// Универсальный горизонтальный или вертикальный разделитель с поддержкой заголовка, иконки и вариантов начертания.
    /// </summary>
    [ContentProperty(nameof(Header))]
    [TemplatePart(Name = PrimaryLinePartName, Type = typeof(DividerLine))]
    [TemplatePart(Name = SecondaryLinePartName, Type = typeof(DividerLine))]
    public partial class Divider : Control
    {
        public const string PrimaryLinePartName = "PART_PrimaryLine";
        public const string SecondaryLinePartName = "PART_SecondaryLine";

        static Divider()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Divider),
                new FrameworkPropertyMetadata(typeof(Divider)));
        }

        #region Header & Templates

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(object),
                typeof(Divider),
                new FrameworkPropertyMetadata(null, OnHeaderChanged));

        public object? Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplate),
                typeof(DataTemplate),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public DataTemplate? HeaderTemplate
        {
            get => (DataTemplate?)GetValue(HeaderTemplateProperty);
            set => SetValue(HeaderTemplateProperty, value);
        }

        public static readonly DependencyProperty HeaderTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public DataTemplateSelector? HeaderTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(HeaderTemplateSelectorProperty);
            set => SetValue(HeaderTemplateSelectorProperty, value);
        }

        public static readonly DependencyProperty HeaderStringFormatProperty =
            DependencyProperty.Register(
                nameof(HeaderStringFormat),
                typeof(string),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        public string? HeaderStringFormat
        {
            get => (string?)GetValue(HeaderStringFormatProperty);
            set => SetValue(HeaderStringFormatProperty, value);
        }

        public static readonly DependencyProperty HeaderPlacementProperty =
            DependencyProperty.Register(
                nameof(HeaderPlacement),
                typeof(DividerHeaderPlacement),
                typeof(Divider),
                new FrameworkPropertyMetadata(DividerHeaderPlacement.LeftBottom));

        public DividerHeaderPlacement HeaderPlacement
        {
            get => (DividerHeaderPlacement)GetValue(HeaderPlacementProperty);
            set => SetValue(HeaderPlacementProperty, value);
        }

        private static readonly DependencyPropertyKey _hasHeaderContentPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHeaderContent),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderContentProperty =
            _hasHeaderContentPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasHeaderContent => (bool)GetValue(HasHeaderContentProperty);

        private static readonly DependencyPropertyKey _hasHeaderPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHeader),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        public static readonly DependencyProperty HasHeaderProperty =
            _hasHeaderPropertyKey.DependencyProperty;

        [Browsable(false)]
        public bool HasHeader => (bool)GetValue(HasHeaderProperty);

        private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Divider divider)
                divider.UpdateHeaderStates();
        }

        private void UpdateHeaderStates()
        {
            var header = Header;
            var hasContent = header is not null && (header is not string text || text.Length > 0);
            SetValue(_hasHeaderContentPropertyKey, BooleanBoxes.Box(hasContent));
            SetValue(_hasHeaderPropertyKey, BooleanBoxes.Box(hasContent || HasIcon));
        }

        #endregion Header & Templates


        private static bool IsValidNonNegativeDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        protected override AutomationPeer OnCreateAutomationPeer()
            => new DividerAutomationPeer(this);
    }
}
