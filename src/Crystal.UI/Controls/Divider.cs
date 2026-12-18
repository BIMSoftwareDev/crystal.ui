using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Position of the header relative to the <see cref="Divider"/> line.
    /// </summary>
    public enum DividerHeaderPlacement
    {
        /// <summary>Centered in the gap of the line.</summary>
        Center,

        /// <summary>On the left, in the gap of the line (for Vertical — on top).</summary>
        Left,

        /// <summary>On the right, in the gap of the line (for Vertical — below).</summary>
        Right,

        /// <summary>On the left, below the line (default).</summary>
        LeftBottom,

        /// <summary>Centered below the line.</summary>
        CenterBottom,

        /// <summary>On the right, below the line.</summary>
        RightBottom,

        /// <summary>On the left, above the line (section header).</summary>
        LeftTop,

        /// <summary>Centered above the line.</summary>
        CenterTop,

        /// <summary>On the right, above the line.</summary>
        RightTop
    }

    /// <summary>
    /// Stroke style of the <see cref="Divider"/> line.
    /// </summary>
    public enum DividerLineStyle
    {
        Solid,
        Dashed,
        Dotted
    }

    /// <summary>
    /// Universal horizontal or vertical divider with header, icon and stroke variant support.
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
