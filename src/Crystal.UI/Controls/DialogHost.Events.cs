using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// DialogHost part that declares the dialog opened, closing and closed routed events, their attached
    /// handlers and callback properties.
    /// </summary>
    public partial class DialogHost : ContentControl
    {
        #region Events & Attached Callbacks

        /// <summary>The routed event raised when a hosted dialog has been opened.</summary>
        public static readonly RoutedEvent DialogOpenedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogOpened),
                RoutingStrategy.Bubble,
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost));

        /// <summary>Occurs when a hosted dialog has been opened.</summary>
        public event DialogOpenedEventHandler DialogOpened
        {
            add => AddHandler(DialogOpenedEvent, value);
            remove => RemoveHandler(DialogOpenedEvent, value);
        }

        /// <summary>Identifies the attached property that carries the dialog opened handler of the element that opens a dialog.</summary>
        public static readonly DependencyProperty DialogOpenedAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogOpenedAttached",
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>DialogOpenedAttached</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDialogOpenedAttached(DependencyObject element, DialogOpenedEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogOpenedAttachedProperty, value);
        }

        /// <summary>Gets the value of the <c>DialogOpenedAttached</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static DialogOpenedEventHandler? GetDialogOpenedAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogOpenedEventHandler?)element.GetValue(DialogOpenedAttachedProperty);
        }

        /// <summary>Identifies the <c>DialogOpenedCallback</c> dependency property.</summary>
        public static readonly DependencyProperty DialogOpenedCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogOpenedCallback),
                typeof(DialogOpenedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the handler called directly on the host when a dialog has been opened.</summary>
        public DialogOpenedEventHandler? DialogOpenedCallback
        {
            get => (DialogOpenedEventHandler?)GetValue(DialogOpenedCallbackProperty);
            set => SetValue(DialogOpenedCallbackProperty, value);
        }

        /// <summary>Raises the <c>DialogOpened</c> routed event.</summary>
        /// <param name="eventArgs">The event arguments that carry the session of the dialog that opened.</param>
        protected virtual void OnDialogOpened(DialogOpenedEventArgs eventArgs) => RaiseEvent(eventArgs);

        /// <summary>The routed event raised when a hosted dialog is about to close; a handler may cancel the close.</summary>
        public static readonly RoutedEvent DialogClosingEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogClosing),
                RoutingStrategy.Bubble,
                typeof(DialogClosingEventHandler),
                typeof(DialogHost));

        /// <summary>Occurs when a hosted dialog is about to close; a handler may cancel the close.</summary>
        public event DialogClosingEventHandler DialogClosing
        {
            add => AddHandler(DialogClosingEvent, value);
            remove => RemoveHandler(DialogClosingEvent, value);
        }

        /// <summary>Identifies the attached property that carries the dialog closing handler of the element that opens a dialog.</summary>
        public static readonly DependencyProperty DialogClosingAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogClosingAttached",
                typeof(DialogClosingEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>DialogClosingAttached</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDialogClosingAttached(DependencyObject element, DialogClosingEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogClosingAttachedProperty, value);
        }

        /// <summary>Gets the value of the <c>DialogClosingAttached</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static DialogClosingEventHandler? GetDialogClosingAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogClosingEventHandler?)element.GetValue(DialogClosingAttachedProperty);
        }

        /// <summary>Identifies the <c>DialogClosingCallback</c> dependency property.</summary>
        public static readonly DependencyProperty DialogClosingCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogClosingCallback),
                typeof(DialogClosingEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the handler called directly on the host when a dialog is about to close; it may cancel the close.</summary>
        public DialogClosingEventHandler? DialogClosingCallback
        {
            get => (DialogClosingEventHandler?)GetValue(DialogClosingCallbackProperty);
            set => SetValue(DialogClosingCallbackProperty, value);
        }

        /// <summary>Raises the <c>DialogClosing</c> routed event.</summary>
        /// <param name="eventArgs">The event arguments that carry the session being closed.</param>
        protected virtual void OnDialogClosing(DialogClosingEventArgs eventArgs) => RaiseEvent(eventArgs);

        /// <summary>The routed event raised after a hosted dialog has been closed.</summary>
        public static readonly RoutedEvent DialogClosedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(DialogClosed),
                RoutingStrategy.Bubble,
                typeof(DialogClosedEventHandler),
                typeof(DialogHost));

        /// <summary>Occurs after a hosted dialog has been closed.</summary>
        public event DialogClosedEventHandler DialogClosed
        {
            add => AddHandler(DialogClosedEvent, value);
            remove => RemoveHandler(DialogClosedEvent, value);
        }

        /// <summary>Identifies the attached property that carries the dialog closed handler of the element that opens a dialog.</summary>
        public static readonly DependencyProperty DialogClosedAttachedProperty =
            DependencyProperty.RegisterAttached(
                "DialogClosedAttached",
                typeof(DialogClosedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Sets the value of the <c>DialogClosedAttached</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is set.</param>
        /// <param name="value">The value to set.</param>
        public static void SetDialogClosedAttached(DependencyObject element, DialogClosedEventHandler? value)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            element.SetValue(DialogClosedAttachedProperty, value);
        }

        /// <summary>Gets the value of the <c>DialogClosedAttached</c> attached property for the specified element.</summary>
        /// <param name="element">The element whose attached property value is read.</param>
        public static DialogClosedEventHandler? GetDialogClosedAttached(DependencyObject element)
        {
            if (element is null) throw new ArgumentNullException(nameof(element));
            return (DialogClosedEventHandler?)element.GetValue(DialogClosedAttachedProperty);
        }

        /// <summary>Identifies the <c>DialogClosedCallback</c> dependency property.</summary>
        public static readonly DependencyProperty DialogClosedCallbackProperty =
            DependencyProperty.Register(
                nameof(DialogClosedCallback),
                typeof(DialogClosedEventHandler),
                typeof(DialogHost),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the handler called directly on the host after a dialog has been closed.</summary>
        public DialogClosedEventHandler? DialogClosedCallback
        {
            get => (DialogClosedEventHandler?)GetValue(DialogClosedCallbackProperty);
            set => SetValue(DialogClosedCallbackProperty, value);
        }

        /// <summary>Raises the <c>DialogClosed</c> routed event.</summary>
        /// <param name="eventArgs">The event arguments that carry the session of the dialog that closed.</param>
        protected virtual void OnDialogClosed(DialogClosedEventArgs eventArgs) => RaiseEvent(eventArgs);

        #endregion Events & Attached Callbacks
    }
}
