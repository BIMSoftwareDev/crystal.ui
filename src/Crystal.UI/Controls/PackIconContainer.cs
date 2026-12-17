using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public enum PackIconContainerVariant
    {
        /// <summary>Поверхность карточки с рамкой 1px (по умолчанию).</summary>
        Outline,

        /// <summary>Мягкая тональная подложка с приглушённой рамкой 1px.</summary>
        Subtle,

        /// <summary>Мягкая тональная подложка без рамки (Material 3 Tonal / Tailwind Soft).</summary>
        Soft,

        /// <summary>Акцентная сплошная заливка с контрастной иконкой.</summary>
        Filled,

        /// <summary>Прозрачный контейнер без рамки и фона.</summary>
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
        /// <summary>24×24, иконка 12px, радиус 4px.</summary>
        Xs,

        /// <summary>28×28, иконка 16px, радиус 6px (по умолчанию).</summary>
        Sm,

        /// <summary>32×32, иконка 16px, радиус 6px.</summary>
        Md,

        /// <summary>36×36, иконка 20px, радиус 8px.</summary>
        Lg,

        /// <summary>44×44, иконка 24px, радиус 10px.</summary>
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