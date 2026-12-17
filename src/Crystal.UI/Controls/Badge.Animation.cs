using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Crystal.UI.Controls
{
    public partial class Badge : Control
    {
        #region Animation & Events

        public static readonly DependencyProperty AnimateOnChangeProperty =
            DependencyProperty.Register(
                nameof(AnimateOnChange),
                typeof(bool),
                typeof(Badge),
                new PropertyMetadata(true));

        public bool AnimateOnChange
        {
            get => (bool)GetValue(AnimateOnChangeProperty);
            set => SetValue(AnimateOnChangeProperty, value);
        }

        public static readonly DependencyProperty ValueChangedStoryboardProperty =
            DependencyProperty.Register(
                nameof(ValueChangedStoryboard),
                typeof(Storyboard),
                typeof(Badge),
                new PropertyMetadata(null));

        public Storyboard? ValueChangedStoryboard
        {
            get => (Storyboard?)GetValue(ValueChangedStoryboardProperty);
            set => SetValue(ValueChangedStoryboardProperty, value);
        }

        public static readonly RoutedEvent ValueChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(ValueChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<object?>),
                typeof(Badge));

        public event RoutedPropertyChangedEventHandler<object?> ValueChanged
        {
            add => AddHandler(ValueChangedEvent, value);
            remove => RemoveHandler(ValueChangedEvent, value);
        }

        #endregion Animation & Events
    }
}
