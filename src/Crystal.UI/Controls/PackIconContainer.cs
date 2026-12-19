using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Surface style of the container that holds a pack icon.</summary>
    public enum PackIconContainerVariant
    {
        /// <summary>Card surface with a 1px border (default).</summary>
        Outline,

        /// <summary>Soft tonal background with a muted 1px border.</summary>
        Subtle,

        /// <summary>Soft tonal background without a border (Material 3 Tonal / Tailwind Soft).</summary>
        Soft,

        /// <summary>Accent solid fill with a contrasting icon.</summary>
        Filled,

        /// <summary>Transparent container with no border and no background.</summary>
        Ghost
    }

    /// <summary>Color accent of the icon container.</summary>
    public enum PackIconContainerColor
    {
        /// <summary>Neutral grey accent.</summary>
        Neutral,
        /// <summary>Primary accent color.</summary>
        Primary,
        /// <summary>Success green accent.</summary>
        Success,
        /// <summary>Warning yellow accent.</summary>
        Warning,
        /// <summary>Destructive red accent.</summary>
        Destructive,
        /// <summary>Done blue accent, marking completed work.</summary>
        Done,
        /// <summary>Orange accent.</summary>
        Orange,
        /// <summary>Pink accent.</summary>
        Pink,
        /// <summary>Coral accent.</summary>
        Coral
    }

    /// <summary>Size of the icon container: the box, the icon and the corner radius together.</summary>
    public enum PackIconContainerSize
    {
        /// <summary>24×24, 12px icon, 4px radius.</summary>
        Xs,

        /// <summary>28×28, 16px icon, 6px radius (default).</summary>
        Sm,

        /// <summary>32×32, 16px icon, 6px radius.</summary>
        Md,

        /// <summary>36×36, 20px icon, 8px radius.</summary>
        Lg,

        /// <summary>44×44, 24px icon, 10px radius.</summary>
        Xl
    }

    /// <summary>Shape of the surface of the icon container.</summary>
    public enum PackIconContainerShape
    {
        /// <summary>Rounded rectangle with the corner radius of the size preset.</summary>
        Rounded,
        /// <summary>Fully round shape.</summary>
        Circle,
        /// <summary>Rectangle with square corners.</summary>
        Square
    }

    /// <summary>Pack icon shown on a tinted surface, used as the leading icon of a card, a banner, a dialog or a list item.</summary>
    [TemplatePart(Name = SurfacePartName, Type = typeof(PackIconContainerSurface))]
    [TemplatePart(Name = IconPartName, Type = typeof(PackIcon))]
    public partial class PackIconContainer : Control
    {
        /// <summary>Name of the surface template part (<c>PART_Surface</c>).</summary>
        public const string SurfacePartName = "PART_Surface";
        /// <summary>Name of the icon template part (<c>PART_Icon</c>).</summary>
        public const string IconPartName = "PART_Icon";

        static PackIconContainer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(typeof(PackIconContainer)));

            FocusableProperty.OverrideMetadata(
                typeof(PackIconContainer),
                new FrameworkPropertyMetadata(PackIcon.BooleanBoxes.FalseBox));
        }

        /// <summary>Finds the template parts and refreshes the state of an explicitly set foreground.</summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            UpdateExplicitForegroundState();
        }

        /// <summary>Refreshes the explicit foreground state whenever the foreground brush of the container changes.</summary>
        /// <param name="e">The event data of the property change.</param>
        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == ForegroundProperty)
                UpdateExplicitForegroundState();
        }

        private void UpdateExplicitForegroundState()
        {
            var source = DependencyPropertyHelper.GetValueSource(this, ForegroundProperty).BaseValueSource;
            SetValue(
                _hasExplicitForegroundPropertyKey,
                PackIcon.BooleanBoxes.Box(source > BaseValueSource.DefaultStyleTrigger));
        }

        private static bool IsValidNonNegativeDouble(object value)
        {
            var d = (double)value;
            return !double.IsNaN(d) && !double.IsInfinity(d) && d >= 0.0;
        }

        /// <summary>Creates the automation peer that presents the container as an image.</summary>
        protected override AutomationPeer OnCreateAutomationPeer()
            => new PackIconContainerAutomationPeer(this);
    }

}