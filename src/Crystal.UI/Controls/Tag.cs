using Crystal.UI.Theming;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Visual variant of the tag / chip.
    /// </summary>
    public enum TagVariant
    {
        /// <summary>Plain surface with a thin border (default).</summary>
        Outline = 0,

        /// <summary>Soft tinted background with a delicate semantic border.</summary>
        Subtle = 1,

        /// <summary>Soft tinted background without a visible border (Secondary Badge style).</summary>
        Soft = 2,

        /// <summary>High-emphasis contrasting accent fill.</summary>
        Filled = 3
    }

    /// <summary>
    /// Semantic or palette color of the tag.
    /// </summary>
    public enum TagColor
    {
        /// <summary>Neutral gray color.</summary>
        Neutral = 0,
        /// <summary>Primary accent color of the theme.</summary>
        Primary = 1,
        /// <summary>Green success color.</summary>
        Success = 2,
        /// <summary>Amber warning color.</summary>
        Warning = 3,
        /// <summary>Red destructive color.</summary>
        Destructive = 4,
        /// <summary>Violet color for a completed state.</summary>
        Done = 5,
        /// <summary>Orange palette color.</summary>
        Orange = 6,
        /// <summary>Pink palette color.</summary>
        Pink = 7,
        /// <summary>Coral palette color.</summary>
        Coral = 8
    }

    /// <summary>
    /// Size scale of the tag.
    /// </summary>
    public enum TagSize
    {
        /// <summary>Small size.</summary>
        Sm = 0,
        /// <summary>Medium size.</summary>
        Md = 1,
        /// <summary>Large size.</summary>
        Lg = 2
    }

    /// <summary>Provides data for the <c>Closing</c> event of a <c>Tag</c>, which a handler can cancel.</summary>
    public sealed class TagClosingEventArgs(RoutedEvent routedEvent, object source)
        : RoutedEventArgs(routedEvent, source)
    {
        /// <summary>Gets or sets a value indicating whether the closing of the tag is cancelled.</summary>
        public bool Cancel { get; set; }
    }

    /// <summary>Represents the method that handles the <c>Closing</c> event of a <c>Tag</c>.</summary>
    public delegate void TagClosingEventHandler(object sender, TagClosingEventArgs e);

    /// <summary>Represents a compact label that can carry a color, a size and, optionally, an interactive, checkable and closable behaviour.</summary>
    [TemplatePart(Name = PartCloseButtonName, Type = typeof(ButtonBase))]
    [StyleTypedProperty(Property = nameof(CloseButtonStyle), StyleTargetType = typeof(ButtonBase))]
    public partial class Tag : ContentControl, ICommandSource
    {
        /// <summary>Name of the template part that draws the close button of the tag.</summary>
        public const string PartCloseButtonName = "PART_CloseButton";

        private static class BooleanBoxes
        {
            internal static readonly object TrueBox = true;
            internal static readonly object FalseBox = false;

            internal static object Box(bool value) => value ? TrueBox : FalseBox;
        }

        private const double _focusRingOffset = 3.0;
        private static readonly CornerRadius _defaultCornerRadius = new(CrystalTheme.DefaultBaseRadius * 0.8);
        private static readonly CornerRadius _defaultFocusCornerRadius = new(CrystalTheme.DefaultBaseRadius * 0.8 + _focusRingOffset);

        private bool _canExecute = true;

        static Tag()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Tag),
                new FrameworkPropertyMetadata(typeof(Tag)));

            BorderThicknessProperty.OverrideMetadata(
                typeof(Tag),
                new FrameworkPropertyMetadata(new Thickness(1.0), OnCornerGeometryFactorChanged));

            CommandManager.RegisterClassCommandBinding(
                typeof(Tag),
                new CommandBinding(DismissCommand, OnDismissExecuted, OnDismissCanExecute));
        }

        #region Routed Commands & Events

        /// <summary>Gets the routed command that closes the tag it is executed on.</summary>
        public static readonly RoutedCommand DismissCommand = new(nameof(DismissCommand), typeof(Tag));

        /// <summary>Identifies the <c>Click</c> routed event.</summary>
        public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent(
            nameof(Click),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        /// <summary>Occurs when the user clicks or activates the tag.</summary>
        public event RoutedEventHandler Click
        {
            add => AddHandler(ClickEvent, value);
            remove => RemoveHandler(ClickEvent, value);
        }

        /// <summary>Identifies the <c>Selected</c> routed event.</summary>
        public static readonly RoutedEvent SelectedEvent = EventManager.RegisterRoutedEvent(
            nameof(Selected),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        /// <summary>Occurs when the tag becomes selected.</summary>
        public event RoutedEventHandler Selected
        {
            add => AddHandler(SelectedEvent, value);
            remove => RemoveHandler(SelectedEvent, value);
        }

        /// <summary>Identifies the <c>Unselected</c> routed event.</summary>
        public static readonly RoutedEvent UnselectedEvent = EventManager.RegisterRoutedEvent(
            nameof(Unselected),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        /// <summary>Occurs when the tag is no longer selected.</summary>
        public event RoutedEventHandler Unselected
        {
            add => AddHandler(UnselectedEvent, value);
            remove => RemoveHandler(UnselectedEvent, value);
        }

        /// <summary>Identifies the <c>Closing</c> routed event.</summary>
        public static readonly RoutedEvent ClosingEvent = EventManager.RegisterRoutedEvent(
            nameof(Closing),
            RoutingStrategy.Bubble,
            typeof(TagClosingEventHandler),
            typeof(Tag));

        /// <summary>Occurs before the tag closes; a handler can cancel the closing.</summary>
        public event TagClosingEventHandler Closing
        {
            add => AddHandler(ClosingEvent, value);
            remove => RemoveHandler(ClosingEvent, value);
        }

        /// <summary>Identifies the <c>Closed</c> routed event.</summary>
        public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
            nameof(Closed),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(Tag));

        /// <summary>Occurs after the tag has closed.</summary>
        public event RoutedEventHandler Closed
        {
            add => AddHandler(ClosedEvent, value);
            remove => RemoveHandler(ClosedEvent, value);
        }

        #endregion Routed Commands & Events



    }

    /// <summary>Exposes a <c>Tag</c> to accessibility tools as a button when the tag is interactive and as text otherwise.</summary>
    public class TagAutomationPeer : FrameworkElementAutomationPeer, IInvokeProvider
    {
        /// <summary>Initializes a new instance of the <c>TagAutomationPeer</c> class for the given tag.</summary>
        /// <param name="owner">The tag the automation peer is created for.</param>
        public TagAutomationPeer(Tag owner)
            : base(owner)
        {
        }

        /// <summary>Returns the class name reported for the tag to accessibility tools.</summary>
        protected override string GetClassNameCore() => nameof(Tag);

        /// <summary>Returns the control type of the tag: a button when the tag is interactive and text otherwise.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore()
            => Owner is Tag { IsInteractive: true }
                ? AutomationControlType.Button
                : AutomationControlType.Text;

        /// <summary>Returns this peer as the Invoke pattern provider for an interactive tag, so automation clients can activate it (round-21 F21-CMP-03).</summary>
        /// <param name="patternInterface">The pattern to provide.</param>
        public override object? GetPattern(PatternInterface patternInterface)
            => patternInterface == PatternInterface.Invoke && Owner is Tag { IsInteractive: true }
                ? this
                : base.GetPattern(patternInterface);

        /// <summary>Raises the tag's click path; a disabled tag throws, per automation peer convention.</summary>
        public void Invoke()
        {
            if (Owner is not Tag tag)
                return;

            if (!tag.IsEnabled)
                throw new ElementNotEnabledException();

            if (tag.IsInteractive && tag.IsVisible)
                tag.RaiseClickFromAutomationPeer();
        }

        /// <summary>Returns the automation name of the tag: the explicitly set name, or the text content of the tag.</summary>
        protected override string GetNameCore()
        {
            var name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
                return name;

            if (Owner is Tag { Content: string text })
                return text;

            // Round-18 F18-CMP-09: a TextBlock content contributes its text, so a tag
            // whose content is an element (not a bare string) still announces its label.
            return Owner is Tag { Content: TextBlock textBlock } ? textBlock.Text : string.Empty;
        }
    }
}
