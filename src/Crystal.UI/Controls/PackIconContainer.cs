using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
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

    public enum PackIconContainerColor
    {
        Neutral,
        Primary,
        Success,
        Warning,
        Destructive,
        Done,
        Orange,
        Pink,
        Coral
    }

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

    public enum PackIconContainerShape
    {
        Rounded,
        Circle,
        Square
    }

    [TemplatePart(Name = SurfacePartName, Type = typeof(PackIconContainerSurface))]
    [TemplatePart(Name = IconPartName, Type = typeof(PackIcon))]
    public partial class PackIconContainer : Control
    {
        public const string SurfacePartName = "PART_Surface";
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

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            UpdateExplicitForegroundState();
        }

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

        protected override AutomationPeer OnCreateAutomationPeer()
            => new PackIconContainerAutomationPeer(this);
    }

}