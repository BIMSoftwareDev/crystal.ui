using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Векторный компонент логотипа со сменным шаблоном иконки и поддержкой состояний палитры.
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

        public static readonly DependencyProperty IconTemplateProperty =
            DependencyProperty.Register(
                nameof(IconTemplate),
                typeof(DataTemplate),
                typeof(Logo),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Шаблон векторной иконки, рендерящийся внутри Viewbox.
        /// DataContext внутри шаблона указывает на сам экземпляр <see cref="Logo"/>.
        /// </summary>
        public DataTemplate? IconTemplate
        {
            get => (DataTemplate?)GetValue(IconTemplateProperty);
            set => SetValue(IconTemplateProperty, value);
        }

        #endregion IconTemplate

        #region IsActive

        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(
                nameof(IsActive),
                typeof(bool),
                typeof(Logo),
                new FrameworkPropertyMetadata(_trueBox));

        /// <summary>
        /// Признак активного состояния (например, для внешней привязки к Window.IsActive).
        /// </summary>
        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value ? _trueBox : _falseBox);
        }

        #endregion IsActive

        #region Variant

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                nameof(Variant),
                typeof(string),
                typeof(Logo),
                new FrameworkPropertyMetadata(null));

        public string? Variant
        {
            get => (string?)GetValue(VariantProperty);
            set => SetValue(VariantProperty, value);
        }

        #endregion Variant

        #region Stretch & StretchDirection

        public static readonly DependencyProperty StretchProperty =
            Viewbox.StretchProperty.AddOwner(
                typeof(Logo),
                new FrameworkPropertyMetadata(Stretch.Uniform));

        public Stretch Stretch
        {
            get => (Stretch)GetValue(StretchProperty);
            set => SetValue(StretchProperty, value);
        }

        public static readonly DependencyProperty StretchDirectionProperty =
            Viewbox.StretchDirectionProperty.AddOwner(
                typeof(Logo),
                new FrameworkPropertyMetadata(StretchDirection.Both));

        public StretchDirection StretchDirection
        {
            get => (StretchDirection)GetValue(StretchDirectionProperty);
            set => SetValue(StretchDirectionProperty, value);
        }

        #endregion Stretch & StretchDirection

        protected override AutomationPeer OnCreateAutomationPeer() => new LogoAutomationPeer(this);

        private sealed class LogoAutomationPeer(Logo owner) : FrameworkElementAutomationPeer(owner)
        {
            protected override string GetClassNameCore() => nameof(Logo);

            protected override AutomationControlType GetAutomationControlTypeCore() =>
                AutomationControlType.Image;
        }
    }
}