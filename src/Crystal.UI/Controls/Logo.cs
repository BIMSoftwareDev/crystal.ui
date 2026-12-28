using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Vector logo component with a replaceable icon template and palette state support.
    /// </summary>
    public class Logo : Control
    {
        private static readonly object _trueBox = true;
        private static readonly object _falseBox = false;

        static Logo()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Logo),
                new FrameworkPropertyMetadata(typeof(Logo)));

            FocusableProperty.OverrideMetadata(
                typeof(Logo),
                new FrameworkPropertyMetadata(_falseBox));
        }

        #region IconTemplate

        /// <summary>Identifies the <c>IconTemplate</c> dependency property.</summary>
        public static readonly DependencyProperty IconTemplateProperty =
            DependencyProperty.Register(
                nameof(IconTemplate),
                typeof(DataTemplate),
                typeof(Logo),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Vector icon template rendered inside a Viewbox.
        /// The DataContext inside the template points at the <see cref="Logo"/> instance itself.
        /// </summary>
        public DataTemplate? IconTemplate
        {
            get => (DataTemplate?)GetValue(IconTemplateProperty);
            set => SetValue(IconTemplateProperty, value);
        }

        #endregion IconTemplate

        #region IsActive

        /// <summary>Identifies the <c>IsActive</c> dependency property.</summary>
        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(
                nameof(IsActive),
                typeof(bool),
                typeof(Logo),
                new FrameworkPropertyMetadata(_trueBox));

        /// <summary>
        /// Active state flag (for example, for binding externally to Window.IsActive).
        /// </summary>
        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value ? _trueBox : _falseBox);
        }

        #endregion IsActive

        #region Variant

        /// <summary>Identifies the <c>Variant</c> dependency property.</summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(string),
                typeof(Logo),
                new FrameworkPropertyMetadata(null));

        /// <summary>Gets or sets the name of the variant the logo is rendered in, such as the light or dark form of the mark.</summary>
        public string? Variant
        {
            get => (string?)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        #endregion Variant

        #region Stretch & StretchDirection

        /// <summary>Identifies the <c>Stretch</c> dependency property.</summary>
        public static readonly DependencyProperty StretchProperty =
            Viewbox.StretchProperty.AddOwner(
                typeof(Logo),
                new FrameworkPropertyMetadata(Stretch.Uniform));

        /// <summary>Gets or sets how the logo is scaled to fill the space available to it; uniform by default.</summary>
        public Stretch Stretch
        {
            get => (Stretch)GetValue(StretchProperty);
            set => SetValue(StretchProperty, value);
        }

        /// <summary>Identifies the <c>StretchDirection</c> dependency property.</summary>
        public static readonly DependencyProperty StretchDirectionProperty =
            Viewbox.StretchDirectionProperty.AddOwner(
                typeof(Logo),
                new FrameworkPropertyMetadata(StretchDirection.Both));

        /// <summary>Gets or sets whether the logo may be stretched up, down or both; both by default.</summary>
        public StretchDirection StretchDirection
        {
            get => (StretchDirection)GetValue(StretchDirectionProperty);
            set => SetValue(StretchDirectionProperty, value);
        }

        #endregion Stretch & StretchDirection

        /// <summary>Creates the automation peer that exposes the logo to accessibility tools.</summary>
        protected override AutomationPeer OnCreateAutomationPeer() => new LogoAutomationPeer(this);

        private sealed class LogoAutomationPeer(Logo owner) : FrameworkElementAutomationPeer(owner)
        {
            /// <summary>Returns the class name reported for the logo to accessibility tools.</summary>
            protected override string GetClassNameCore() => nameof(Logo);

            /// <summary>Returns the automation control type of the logo, which is an image.</summary>
            protected override AutomationControlType GetAutomationControlTypeCore() =>
                AutomationControlType.Image;

            /// <summary>Returns false: the logo is a decorative header mark, not a content element.</summary>
            protected override bool IsContentElementCore() => false;

            /// <summary>Returns true only when an explicit automation name is set (round-19 F19-A11Y-01 rule).</summary>
            protected override bool IsControlElementCore() => !string.IsNullOrEmpty(base.GetNameCore());

            /// <summary>Returns the explicitly set automation name, or an empty name when none is set (round-19 F19-A11Y-01 rule).</summary>
            protected override string GetNameCore() => base.GetNameCore() ?? string.Empty;
        }
    }
}