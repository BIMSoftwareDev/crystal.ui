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
        /// <summary>Solid line.</summary>
        Solid,
        /// <summary>Dashed line.</summary>
        Dashed,
        /// <summary>Dotted line.</summary>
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
        /// <summary>Name of the template part that draws the first line of the divider, before the header.</summary>
        public const string PrimaryLinePartName = "PART_PrimaryLine";
        /// <summary>Name of the template part that draws the second line of the divider, after the header.</summary>
        public const string SecondaryLinePartName = "PART_SecondaryLine";

        static Divider()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Divider),
                new FrameworkPropertyMetadata(typeof(Divider)));
        }

        #region Header & Templates

        /// <summary>Identifies the <c>Header</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(object),
                typeof(Divider),
                new FrameworkPropertyMetadata(null, OnHeaderChanged));

        /// <summary>Gets or sets the content of the header shown on the divider line.</summary>
        public object? Header
        {
            get => GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        /// <summary>Identifies the <c>HeaderTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderTemplateProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplate),
                typeof(DataTemplate),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets or sets the template used to show the header content.</summary>
        public DataTemplate? HeaderTemplate
        {
            get => (DataTemplate?)GetValue(HeaderTemplateProperty);
            set => SetValue(HeaderTemplateProperty, value);
        }

        /// <summary>Identifies the <c>HeaderTemplateSelector</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderTemplateSelectorProperty =
            DependencyProperty.Register(
                nameof(HeaderTemplateSelector),
                typeof(DataTemplateSelector),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets or sets the selector that chooses the template of the header content by the data object.</summary>
        public DataTemplateSelector? HeaderTemplateSelector
        {
            get => (DataTemplateSelector?)GetValue(HeaderTemplateSelectorProperty);
            set => SetValue(HeaderTemplateSelectorProperty, value);
        }

        /// <summary>Identifies the <c>HeaderStringFormat</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderStringFormatProperty =
            DependencyProperty.Register(
                nameof(HeaderStringFormat),
                typeof(string),
                typeof(Divider),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets or sets the format string applied to the header when it is shown as text.</summary>
        public string? HeaderStringFormat
        {
            get => (string?)GetValue(HeaderStringFormatProperty);
            set => SetValue(HeaderStringFormatProperty, value);
        }

        /// <summary>Identifies the <c>HeaderPlacement</c> dependency property.</summary>
        public static readonly DependencyProperty HeaderPlacementProperty =
            DependencyProperty.Register(
                nameof(HeaderPlacement),
                typeof(DividerHeaderPlacement),
                typeof(Divider),
                new FrameworkPropertyMetadata(DividerHeaderPlacement.LeftBottom));

        /// <summary>Gets or sets where the header is placed relative to the line; on the left below the line by default.</summary>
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

        /// <summary>Identifies the read only <c>HasHeaderContent</c> dependency property.</summary>
        public static readonly DependencyProperty HasHeaderContentProperty =
            _hasHeaderContentPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the header has content to show, that is whether <c>Header</c> is set to a value other than null or an empty string.</summary>
        [Browsable(false)]
        public bool HasHeaderContent => (bool)GetValue(HasHeaderContentProperty);

        private static readonly DependencyPropertyKey _hasHeaderPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(HasHeader),
                typeof(bool),
                typeof(Divider),
                new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>Identifies the read only <c>HasHeader</c> dependency property.</summary>
        public static readonly DependencyProperty HasHeaderProperty =
            _hasHeaderPropertyKey.DependencyProperty;

        /// <summary>Gets a value indicating whether the divider shows a header area, that is whether it has header content or an icon.</summary>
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


        // Round-27 F27-CMP-02: Inset components must stay finite at the public
        // wrapper too; the panel validator alone rejected them only after the
        // template binding carried the value, leaving the getter disagreeing
        // with the rendered inset. Negatives stay allowed: consumers clamp.
        private static bool IsValidThickness(object value)
        {
            var t = (Thickness)value;
            return double.IsFinite(t.Left) && double.IsFinite(t.Top)
                   && double.IsFinite(t.Right) && double.IsFinite(t.Bottom);
        }

        private static bool IsValidNonNegativeDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        /// <summary>Creates the automation peer that exposes the divider to accessibility tools.</summary>
        protected override AutomationPeer OnCreateAutomationPeer()
            => new DividerAutomationPeer(this);
    }
}
