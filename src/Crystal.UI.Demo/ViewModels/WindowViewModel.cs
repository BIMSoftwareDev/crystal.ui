using Crystal.UI.Controls;
using Prism.Commands;
using Prism.Mvvm;
using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Demo.ViewModels
{
    public class WindowViewModel : BindableBase
    {
        public WindowViewModel()
        {
            // 1. CrystalWindows (CrystalDialog / CrystalErrorDialog)
            ShowSimpleDialogCommand = new DelegateCommand(ExecuteShowSimpleDialog);
            ShowThreeButtonsDialogCommand = new DelegateCommand(ExecuteShowThreeButtonsDialog);
            ShowDestructiveDialogCommand = new DelegateCommand(ExecuteShowDestructiveDialog);
            ShowErrorDialogCommand = new DelegateCommand(ExecuteShowErrorDialog);

            // 2. DialogHost (Async API in the window)
#pragma warning disable VSTHRD101 // demo command handlers: the async lambdas are fire-and-forget on purpose
            ShowWindowDialogHostCommand = new DelegateCommand(async () => await ExecuteShowWindowDialogHostAsync());
#pragma warning restore VSTHRD101

            // 3. CrystalWindow Built-in Banner
            ShowInfoBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Info, BannerVariant.Subtle));
            ShowWarningBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Warning, BannerVariant.Subtle));
            ShowErrorFilledBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Error, BannerVariant.Filled));
            ShowSuccessBannerCommand = new DelegateCommand(() => ExecuteShowBanner(BannerColor.Success, BannerVariant.Subtle));
            CloseWindowBannerCommand = new DelegateCommand(ExecuteCloseBanner);

            // 4. CrystalWindow Built-in Snackbar & Modal Scope
            ShowSnackbarCommand = new DelegateCommand(ExecuteShowSnackbar);
            ClearSnackbarsCommand = new DelegateCommand(ExecuteClearSnackbars);
#pragma warning disable VSTHRD101 // demo command handlers: the async lambdas are fire-and-forget on purpose
            PreviewModalDimmingCommand = new DelegateCommand(async () => await ExecutePreviewModalDimmingAsync());
#pragma warning restore VSTHRD101
        }

        private string _lastResultText = "Waiting for an action…";

        public string LastResultText
        {
            get => _lastResultText;
            set => SetProperty(ref _lastResultText, value);
        }

        public DelegateCommand ShowSimpleDialogCommand { get; }
        public DelegateCommand ShowThreeButtonsDialogCommand { get; }
        public DelegateCommand ShowDestructiveDialogCommand { get; }
        public DelegateCommand ShowErrorDialogCommand { get; }

        public DelegateCommand ShowWindowDialogHostCommand { get; }

        public DelegateCommand ShowInfoBannerCommand { get; }
        public DelegateCommand ShowWarningBannerCommand { get; }
        public DelegateCommand ShowErrorFilledBannerCommand { get; }
        public DelegateCommand ShowSuccessBannerCommand { get; }
        public DelegateCommand CloseWindowBannerCommand { get; }

        public DelegateCommand ShowSnackbarCommand { get; }
        public DelegateCommand ClearSnackbarsCommand { get; }
        public DelegateCommand PreviewModalDimmingCommand { get; }

        private static CrystalWindow? GetActiveCrystalWindow()
        {
            if (Application.Current is null)
                return null;

            return Application.Current.Windows.OfType<CrystalWindow>().FirstOrDefault(w => w.IsActive)
                ?? Application.Current.MainWindow as CrystalWindow
                ?? Application.Current.Windows.OfType<CrystalWindow>().FirstOrDefault();
        }

        private void ExecuteShowSimpleDialog()
        {
            var result = CrystalWindows.ShowCrystalDialog(
                title: "Configuration update",
                message: "Apply the new display parameters to all open work areas?",
                options: opts =>
                {
                    opts.IconKind = PackIconKind.Info;
                    opts.AcceptButtonLabel = "Apply";
                    opts.CancelButtonLabel = "Cancel";
                    opts.ShowCancelButton = true;
                });

            LastResultText = $"The dialog closed with result {result?.ToString() ?? "none"}.";
        }

        private void ExecuteShowThreeButtonsDialog()
        {
            var result = CrystalWindows.ShowCrystalDialogResult(
                title: "Unsaved changes",
                message: "The document has unsaved changes. Save them before closing the tab?",
                options: opts =>
                {
                    opts.IconKind = PackIconKind.TriangleAlert;
                    opts.ShowAcceptButton = true;
                    opts.AcceptButtonLabel = "Save";
                    opts.ShowRejectButton = true;
                    opts.RejectButtonLabel = "Do not save";
                    opts.ShowCancelButton = true;
                    opts.CancelButtonLabel = "Cancel";
                });

            LastResultText = $"The dialog returned {result}.";
        }

        private void ExecuteShowDestructiveDialog()
        {
            var result = CrystalWindows.ShowCrystalDialog(
                title: "Deleting a project",
                message: "Are you sure you want to permanently delete the selected project and all related artifacts?",
                options: opts =>
                {
                    opts.IconKind = PackIconKind.Trash;
                    opts.AcceptButtonType = AcceptButtonType.Destructive;
                    opts.AcceptButtonLabel = "Delete";
                    opts.CancelButtonLabel = "Cancel";
                    opts.ShowCancelButton = true;
                });

            LastResultText = $"The confirmation dialog closed with result {result?.ToString() ?? "none"}.";
        }

        private void ExecuteShowErrorDialog()
        {
            try
            {
                throw new InvalidOperationException(
                    "Could not connect to the license server (Timeout 30000ms).",
                    new TimeoutException("Socket read operation timed out on endpoint 10.24.0.15:8443."));
            }
            catch (Exception ex)
            {
                var result = CrystalWindows.ShowCrystalErrorDialog(
                    title: "Data synchronization error",
                    exception: ex);

                LastResultText = $"The error dialog was closed (result: {result?.ToString() ?? "none"}).";
            }
        }

        private async Task ExecuteShowWindowDialogHostAsync()
        {
            var window = GetActiveCrystalWindow();
            var identifier = window?.DialogIdentifier;

            var cardContent = new StackPanel { Width = 340, Margin = new Thickness(16) };
            cardContent.Children.Add(new TextBlock
            {
                Text = "Quick action",
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 8)
            });
            cardContent.Children.Add(new TextBlock
            {
                Text = "This dialog is opened over the current CrystalWindow through the built-in PART_DialogHost without creating a separate HWND window.",
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.75,
                Margin = new Thickness(0, 0, 0, 20)
            });

            var buttonsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var cancelBtn = new Button
            {
                Content = "Cancel",
                Command = DialogHost.CloseDialogCommand,
                CommandParameter = "Canceled",
                Margin = new Thickness(0, 0, 8, 0)
            };
            if (Application.Current?.TryFindResource("Crystal.Button.Outline") is Style outlineStyle)
                cancelBtn.Style = outlineStyle;

            var confirmBtn = new Button
            {
                Content = "Confirm",
                Command = DialogHost.CloseDialogCommand,
                CommandParameter = "Confirmed"
            };
            if (Application.Current?.TryFindResource("Crystal.Button.Primary") is Style primaryStyle)
                confirmBtn.Style = primaryStyle;

            buttonsPanel.Children.Add(cancelBtn);
            buttonsPanel.Children.Add(confirmBtn);
            cardContent.Children.Add(buttonsPanel);

            var dialogResult = await DialogHost.Show(cardContent, identifier);
            LastResultText = dialogResult is null ? "The dialog closed without a result." : $"The dialog returned {dialogResult}.";
        }

        private void ExecuteShowBanner(BannerColor color, BannerVariant variant)
        {
            var window = GetActiveCrystalWindow();
            if (window is null)
            {
                LastResultText = "The active window is not a CrystalWindow.";
                return;
            }

            window.ShowBanner(opts =>
            {
                opts.Header = $"System notification ({color} / {variant})";
                opts.Content = "A demonstration of the built-in PART_Banner in the CrystalWindow template.";
                opts.Color = color;
                opts.Variant = variant;
                opts.ShowIcon = true;
                opts.IsClosable = true;
                opts.OnClosed = () => LastResultText = "The window banner was closed by the user.";
            });

            LastResultText = "The window banner was opened.";
        }

        private void ExecuteCloseBanner()
        {
            var window = GetActiveCrystalWindow();
            window?.CloseBanner();
            LastResultText = "The window banner was closed.";
        }

        private void ExecuteShowSnackbar()
        {
            var window = GetActiveCrystalWindow();
            if (window is null)
            {
                LastResultText = "The active window is not a CrystalWindow.";
                return;
            }

            window.ShowSnackbar($"Notification added to the queue at {DateTime.Now:HH:mm:ss}.");
            LastResultText = "The message was added to the notification queue.";
        }

        private void ExecuteClearSnackbars()
        {
            var window = GetActiveCrystalWindow();
            window?.CloseAllSnackbars();
            LastResultText = "All notifications were cleared.";
        }

        private async Task ExecutePreviewModalDimmingAsync()
        {
            var window = GetActiveCrystalWindow();
            if (window is null)
                return;

            LastResultText = "EnterModal() activated for 1.5 sec (IsModalActive = True)…";
            using (window.EnterModal())
            {
                await Task.Delay(1500);
            }
            LastResultText = "The modal scope is finished (IsModalActive = False).";
        }
    }
}