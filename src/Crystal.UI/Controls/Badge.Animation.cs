using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Small status indicator that displays a short value, such as a count or a status word, on top of another element.
    /// </summary>
    public partial class Badge : Control
    {
        #region Animation & Events

        /// <summary>
        /// Identifies the <c>AnimateOnChange</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty AnimateOnChangeProperty =
            DependencyProperty.Register(
                nameof(AnimateOnChange),
                typeof(bool),
                typeof(Badge),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets a value indicating whether the change animation is played when <c>Value</c> changes. Default is <c>true</c>.
        /// </summary>
        public bool AnimateOnChange
        {
            get => (bool)GetValue(AnimateOnChangeProperty);
            set => SetValue(AnimateOnChangeProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ValueChangedStoryboard</c> dependency property.
        /// </summary>
        public static readonly DependencyProperty ValueChangedStoryboardProperty =
            DependencyProperty.Register(
                nameof(ValueChangedStoryboard),
                typeof(Storyboard),
                typeof(Badge),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the storyboard started on the root element after <c>Value</c> changes. It is skipped when <c>AnimateOnChange</c> is <c>false</c>, when the badge is not loaded or when client area animations are disabled in the system settings.
        /// </summary>
        public Storyboard? ValueChangedStoryboard
        {
            get => (Storyboard?)GetValue(ValueChangedStoryboardProperty);
            set => SetValue(ValueChangedStoryboardProperty, value);
        }

        /// <summary>
        /// Identifies the <c>ValueChanged</c> routed event.
        /// </summary>
        public static readonly RoutedEvent ValueChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(ValueChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<object?>),
                typeof(Badge));

        /// <summary>
        /// Occurs when <c>Value</c> changes. A bubbling routed event that carries the old and the new value.
        /// </summary>
        public event RoutedPropertyChangedEventHandler<object?> ValueChanged
        {
            add => AddHandler(ValueChangedEvent, value);
            remove => RemoveHandler(ValueChangedEvent, value);
        }

        #endregion Animation & Events
    }
}
