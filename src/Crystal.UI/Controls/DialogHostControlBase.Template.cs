using System.Runtime.InteropServices;
using System.Diagnostics;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>Base class of the dialog content controls: binds the buttons of the template and closes the dialog that hosts them.</summary>
    public abstract partial class DialogHostControlBase : Control
    {
        #region Template & Interaction

        /// <summary>Finds the copy, accept, reject, cancel and close buttons of the template and hooks their click handlers.</summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            DetachButtonHandlers();

            _copyTextButton = GetTemplateChild(CopyTextButtonPartName) as Button;
            _acceptButton = GetTemplateChild(AcceptButtonPartName) as Button;
            _rejectButton = GetTemplateChild(RejectButtonPartName) as Button;
            _cancelButton = GetTemplateChild(CancelButtonPartName) as Button;
            _closeButton = GetTemplateChild(CloseButtonPartName) as Button;

            if (_copyTextButton is not null) _copyTextButton.Click += OnCopyTextButtonClick;
            if (_acceptButton is not null) _acceptButton.Click += AcceptButtonClick;
            if (_rejectButton is not null) _rejectButton.Click += RejectButtonClick;
            if (_cancelButton is not null) _cancelButton.Click += CancelButtonClick;
            if (_closeButton is not null) _closeButton.Click += CancelButtonClick;
        }

        private void DetachButtonHandlers()
        {
            if (_copyTextButton is not null) _copyTextButton.Click -= OnCopyTextButtonClick;
            if (_acceptButton is not null) _acceptButton.Click -= AcceptButtonClick;
            if (_rejectButton is not null) _rejectButton.Click -= RejectButtonClick;
            if (_cancelButton is not null) _cancelButton.Click -= CancelButtonClick;
            if (_closeButton is not null) _closeButton.Click -= CancelButtonClick;
        }

        private void OnControlUnloaded(object sender, RoutedEventArgs e)
        {
            if (_copyResetTimer is not null)
            {
                _copyResetTimer.Stop();
                _copyResetTimer = null;
            }

            SetValue(IsCopiedPropertyKey, BooleanBoxes.FalseBox);
        }

#pragma warning disable VSTHRD100 // A WPF click handler has to be async void; the whole body is wrapped in try/catch.
        private async void OnCopyTextButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var textToCopy = !string.IsNullOrWhiteSpace(AdditionalMessage)
                    ? AdditionalMessage
                    : Message;

                if (string.IsNullOrEmpty(textToCopy))
                {
                    return;
                }

                // Same retry policy as the dialogs (Internal.ClipboardCopy, F7-ARCH-09),
                // async like the dialog path (round-25 F25-CMP-03) and wrapped in the same
                // trace catch; on failure the copied feedback simply does not show, which
                // is the user-visible signal.
                if (await Internal.ClipboardCopy.TrySetWithRetryAsync(textToCopy))
                {
                    ShowCopiedFeedback();
                }
            }
            catch (Exception ex)
            {
                // async void: an exception in the handler would otherwise crash the whole process.
                Trace.TraceError(ex.ToString());
            }
        }
#pragma warning restore VSTHRD100

        private void ShowCopiedFeedback()
        {
            SetValue(IsCopiedPropertyKey, BooleanBoxes.TrueBox);

            _copyResetTimer ??= new DispatcherTimer(
                TimeSpan.FromSeconds(1.5),
                DispatcherPriority.Background,
                (_, _) =>
                {
                    _copyResetTimer?.Stop();
                    SetValue(IsCopiedPropertyKey, BooleanBoxes.FalseBox);
                },
                Dispatcher);

            _copyResetTimer.Stop();
            _copyResetTimer.Start();
        }

        /// <summary>Runs the accept command, if any, and closes the owning dialog with a <c>true</c> result. A command that cannot execute vetoes the close; the command runs before the host's vetoable closing handlers, so its effects stand even if the close is then vetoed (round-15 F15-CMP-03).</summary>
        /// <param name="sender">The source of the click event.</param>
        /// <param name="args">The routed event data of the click.</param>
        protected virtual void AcceptButtonClick(object sender, RoutedEventArgs args)
        {
            if (AcceptCommand is { } command)
            {
                // Refusal vetoes the close (round-15 F15-CMP-03): closing with a success
                // result the command never agreed to would lie to the awaiter, and the
                // template buttons carry no Command binding that would disable them.
                // A throwing CanExecute is traced and treated as a refusal (round-18
                // F18-CMP-01), so the click handler never strands the dialog open.
                bool canAccept;
                try
                {
                    canAccept = command.CanExecute(null);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: an accept command CanExecute threw: {ex}");
                    return;
                }

                if (!canAccept)
                    return;

                // Ordering contract (F15-CMP-03): the command runs BEFORE the host's
                // vetoable DialogClosing, so AcceptCommand is a pre-close notification
                // whose effects survive a veto (pressing Accept again re-executes it).
                // Commands that must run only on a committed close belong in the
                // DialogClosing/closed handlers or the Show continuation.
                // A throwing command is traced and the close still proceeds
                // (round-16 F16-CMP-01): the awaiter must not strand on a fault.
                try
                {
                    command.Execute(null);
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: an accept command threw: {ex}");
                }
            }

            CloseOwningDialog(true);
        }

        /// <summary>Runs the reject command, if any, and closes the owning dialog with a <c>false</c> result. A command that cannot execute vetoes the close; the command runs before the host's vetoable closing handlers, so its effects stand even if the close is then vetoed (round-15 F15-CMP-03).</summary>
        /// <param name="sender">The source of the click event.</param>
        /// <param name="args">The routed event data of the click.</param>
        protected virtual void RejectButtonClick(object sender, RoutedEventArgs args)
        {
            if (RejectCommand is { } command)
            {
                // Refusal vetoes the close (round-15 F15-CMP-03), as in AcceptButtonClick.
                // A throwing CanExecute is traced and treated as a refusal (round-18
                // F18-CMP-01), as in AcceptButtonClick.
                bool canReject;
                try
                {
                    canReject = command.CanExecute(null);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError($"Crystal.UI: a reject command CanExecute threw: {ex}");
                    return;
                }

                if (!canReject)
                    return;

                // Ordering contract (F15-CMP-03): pre-close notification, executed before
                // the host's vetoable DialogClosing; a veto leaves the dialog open with
                // the command's effects standing. A throwing command is traced and
                // the close still proceeds (round-16 F16-CMP-01), as in Accept.
                try
                {
                    command.Execute(null);
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Crystal.UI: a reject command threw: {ex}");
                }
            }

            CloseOwningDialog(false);
        }

        /// <summary>Closes the owning dialog without a result.</summary>
        /// <param name="sender">The source of the click event.</param>
        /// <param name="args">The routed event data of the click.</param>
        protected virtual void CancelButtonClick(object sender, RoutedEventArgs args)
        {
            CloseOwningDialog(null);
        }

        /// <summary>Closes the dialog host that contains this control with the given result, unless its session has already ended.</summary>
        /// <param name="result">The result the owning dialog is closed with.</param>
        protected void CloseOwningDialog(object? result)
        {
            if (GetDialogHost() is { CurrentSession.IsEnded: false } host)
            {
                DialogHost.CloseDialogCommand.Execute(result, host);
            }
        }

        /// <summary>Walks up the visual and the logical tree and returns the dialog host that contains this control, or <c>null</c>.</summary>
        protected DialogHost? GetDialogHost() => DialogHostResolver.TryFindAncestor(this);

        #endregion Template & Interaction
    }
}
