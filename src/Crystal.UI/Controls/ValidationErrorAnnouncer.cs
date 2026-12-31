using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Announces validation errors through the Polite live region on
    /// <c>PART_ValidationError</c> (round-21 F21-A11Y-01): the error presenter
    /// changes from Collapsed to Visible with unchanged text, which screen
    /// readers do not reliably announce, so the cycle empties the bound error
    /// text and restores it on a Background tick (the ComboBox/DataGrid
    /// empty-state pattern). Registered once from the TextBox, PasswordBox and
    /// ComboBox assist static constructors: the Validation.Error routed event
    /// (raised when an error is added or removed) schedules the cycle, and a
    /// Loaded control that already carries an error announces once.
    /// A presenter hidden by ShowValidationError stays silent because the
    /// cycle only runs while the presenter is visible.
    /// </summary>
    internal static class ValidationErrorAnnouncer
    {
        internal const string ValidationErrorPartName = "PART_ValidationError";

        internal static void RegisterTextBox()
        {
            RegisterFor(typeof(TextBox));
        }

        internal static void RegisterPasswordBox()
        {
            RegisterFor(typeof(PasswordBox));
        }

        internal static void RegisterComboBox()
        {
            RegisterFor(typeof(ComboBox));
        }

        private static void RegisterFor(Type controlType)
        {
            EventManager.RegisterClassHandler(
                controlType,
                Validation.ErrorEvent,
                new RoutedEventHandler(OnValidationError));
            EventManager.RegisterClassHandler(
                controlType,
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnElementLoaded));
        }

        private static void OnValidationError(object sender, RoutedEventArgs e)
        {
            if (sender is DependencyObject control)
            {
                AnnounceValidationError(control);
            }
        }

        private static void OnElementLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is DependencyObject control && Validation.GetHasError(control))
            {
                AnnounceValidationError(control);
            }
        }

        internal static void AnnounceValidationError(DependencyObject control)
        {
            // Deferred so the binding and the visibility trigger have settled
            // before the presenter is looked up and emptied.
            control.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(() => CycleValidationError(control)));
        }

        private static ContentPresenter? FindValidationPresenter(DependencyObject root)
        {
            // Template.FindName does not reliably search this dictionary-loaded
            // template namescope (the same reason the accessibility facts walk
            // the realized tree), so walk the visual tree instead.
            var pending = new Stack<DependencyObject>();
            pending.Push(root);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                var count = VisualTreeHelper.GetChildrenCount(current);
                for (var i = 0; i < count; i++)
                {
                    var child = VisualTreeHelper.GetChild(current, i);
                    if (child is ContentPresenter candidate && candidate.Name == ValidationErrorPartName)
                    {
                        return candidate;
                    }

                    pending.Push(child);
                }
            }

            return null;
        }

        private static void CycleValidationError(DependencyObject control)
        {
            if (control is not Control templated
                || !templated.IsLoaded
                || FindValidationPresenter(templated) is not { } presenter
                || presenter.Visibility != Visibility.Visible)
            {
                return;
            }

            var content = presenter.Content;
            if (content is null || (content is string text && text.Length == 0))
            {
                return;
            }

            var binding = presenter.GetBindingExpression(ContentPresenter.ContentProperty);
            presenter.SetCurrentValue(ContentPresenter.ContentProperty, null);
            presenter.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(() =>
                {
                    if (binding is not null)
                    {
                        try
                        {
                            binding.UpdateTarget();
                        }
                        catch (InvalidOperationException)
                        {
                            // The binding detached with the element; the captured fallback below applies.
                        }
                    }

                    if (presenter.Content is null && presenter.IsLoaded && presenter.Visibility == Visibility.Visible)
                    {
                        presenter.SetCurrentValue(ContentPresenter.ContentProperty, content);
                    }
                }));
        }
    }
}
