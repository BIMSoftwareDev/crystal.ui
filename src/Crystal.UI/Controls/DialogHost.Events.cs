using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    public partial class DialogHost : ContentControl
    {
        #region Events & Attached Callbacks

        public static readonly RoutedEvent DialogOpenedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogOpened),
                RoutingStrategy.Bubble,
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost));

        public event DialogOpenedEventHandler DialogOpened
        {
            add => AddHandler(DialogOpenedEvent, value);
            remove => RemoveHandler(DialogOpenedEvent, value);
        }

        public static readonly DependencyProperty DialogOpenedAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogOpenedAttached",
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetDialogOpenedAttached(DependencyObject element, DialogOpenedEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogOpenedAttachedProperty, value);
        }

        public static DialogOpenedEventHandler? GetDialogOpenedAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogOpenedEventHandler?)element.GetValue(DialogOpenedAttachedProperty);
        }

        public static readonly DependencyProperty DialogOpenedCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogOpenedCallback),
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DialogOpenedEventHandler? DialogOpenedCallback
        {
            get => (DialogOpenedEventHandler?)GetValue(DialogOpenedCallbackProperty);
            set => SetValue(DialogOpenedCallbackProperty, value);
        }

        protected virtual void OnDialogOpened(DialogOpenedEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DialogClosingEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogClosing),
                RoutingStrategy.Bubble,
                typeof(DialogClosingEventHandler),
                typeof(DialogHost));

        public event DialogClosingEventHandler DialogClosing
        {
            add => AddHandler(DialogClosingEvent, value);
            remove => RemoveHandler(DialogClosingEvent, value);
        }

        public static readonly DependencyProperty DialogClosingAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogClosingAttached",
                typeof(DialogClosingEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetDialogClosingAttached(DependencyObject element, DialogClosingEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogClosingAttachedProperty, value);
        }

        public static DialogClosingEventHandler? GetDialogClosingAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogClosingEventHandler?)element.GetValue(DialogClosingAttachedProperty);
        }

        public static readonly DependencyProperty DialogClosingCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogClosingCallback),
                typeof(DialogClosingEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DialogClosingEventHandler? DialogClosingCallback
        {
            get => (DialogClosingEventHandler?)GetValue(DialogClosingCallbackProperty);
            set => SetValue(DialogClosingCallbackProperty, value);
        }

        protected virtual void OnDialogClosing(DialogClosingEventArgs eventArgs) => RaiseEvent(eventArgs);

        public static readonly RoutedEvent DialogClosedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogClosed),
                RoutingStrategy.Bubble,
                typeof(DialogClosedEventHandler),
                typeof(DialogHost));

        public event DialogClosedEventHandler DialogClosed
        {
            add => AddHandler(DialogClosedEvent, value);
            remove => RemoveHandler(DialogClosedEvent, value);
        }

        public static readonly DependencyProperty DialogClosedAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogClosedAttached",
                typeof(DialogClosedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public static void SetDialogClosedAttached(DependencyObject element, DialogClosedEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogClosedAttachedProperty, value);
        }

        public static DialogClosedEventHandler? GetDialogClosedAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogClosedEventHandler?)element.GetValue(DialogClosedAttachedProperty);
        }

        public static readonly DependencyProperty DialogClosedCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogClosedCallback),
                typeof(DialogClosedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        public DialogClosedEventHandler? DialogClosedCallback
        {
            get => (DialogClosedEventHandler?)GetValue(DialogClosedCallbackProperty);
            set => SetValue(DialogClosedCallbackProperty, value);
        }

        protected virtual void OnDialogClosed(DialogClosedEventArgs eventArgs) => RaiseEvent(eventArgs);

        #endregion Events & Attached Callbacks
    }
}
