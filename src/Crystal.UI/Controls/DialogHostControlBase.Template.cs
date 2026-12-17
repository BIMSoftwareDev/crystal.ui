using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public abstract partial class DialogHostControlBase : Control
    {
        #region Template & Interaction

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

        private void OnCopyTextButtonClick(object sender, RoutedEventArgs e)
        {
            var textToCopy = !string.IsNullOrWhiteSpace(AdditionalMessage)
                ? AdditionalMessage
                : Message;

            if (string.IsNullOrEmpty(textToCopy))
            {
                return;
            }

            try
            {
                Clipboard.SetDataObject(textToCopy, copy: true);
                ShowCopiedFeedback();
            }
            catch (ExternalException)
            {
                // Буфер обмена может быть кратковременно заблокирован RDP или сторонним менеджером буфера
            }
        }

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

        protected virtual void AcceptButtonClick(object sender, RoutedEventArgs args)
        {
            if (AcceptCommand is { } command && command.CanExecute(null))
            {
                command.Execute(null);
            }

            CloseOwningDialog(true);
        }

        protected virtual void RejectButtonClick(object sender, RoutedEventArgs args)
        {
            if (RejectCommand is { } command && command.CanExecute(null))
            {
                command.Execute(null);
            }

            CloseOwningDialog(false);
        }

        protected virtual void CancelButtonClick(object sender, RoutedEventArgs args)
        {
            CloseOwningDialog(null);
        }

        protected void CloseOwningDialog(object? result)
        {
            if (GetDialogHost() is { CurrentSession.IsEnded: false } host)
            {
                DialogHost.CloseDialogCommand.Execute(result, host);
            }
        }

        protected DialogHost? GetDialogHost()
        {
            DependencyObject? current = this;
            while (current is not null)
            {
                if (current is DialogHost dialogHost)
                {
                    return dialogHost;
                }

                var visualParent = current is Visual ? VisualTreeHelper.GetParent(current) : null;
                current = visualParent ?? LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        #endregion Template & Interaction
    }
}
