using Crystal.UI.Theming;
using Crystal.UI.Windows;
using Crystal.UI.Windows.Options;
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Shell;
using System.Windows.Threading;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Base class of the Crystal dialog windows: a borderless, themed window with accept, reject, cancel and copy buttons, an Escape handler and a typed <c>CrystalDialogResult</c> outcome.
    /// </summary>
    [TemplatePart(Name = _partAcceptButton, Type = typeof(ButtonBase))]
    [TemplatePart(Name = _partRejectButton, Type = typeof(ButtonBase))]
    [TemplatePart(Name = _partCancelButton, Type = typeof(ButtonBase))]
    [TemplatePart(Name = _partCopyTextButton, Type = typeof(ButtonBase))]
    public abstract partial class CrystalDialogBase : Window
    {
        private const string _partAcceptButton = "PART_AcceptButton";
        private const string _partRejectButton = "PART_RejectButton";
        private const string _partCancelButton = "PART_CancelButton";
        private const string _partCopyTextButton = "PART_CopyTextButton";

        private const double _defaultCaptionHeight = 40d;
        private const double _defaultResizeBorder = 8d;

        static CrystalDialogBase()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalDialogBase),
                new FrameworkPropertyMetadata(typeof(CrystalDialogBase)));
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalDialogBase</c> class with a borderless window, a centered owner start position and the default Crystal window chrome.
        /// </summary>
        protected CrystalDialogBase()
        {
            CrystalThemeFallback.EnsureTheme(this);

            CoerceValue(AcceptButtonLabelProperty);
            CoerceValue(RejectButtonLabelProperty);
            CoerceValue(CancelButtonLabelProperty);

            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            SetCurrentValue(WindowChrome.WindowChromeProperty, new WindowChrome
            {
                CaptionHeight = _defaultCaptionHeight,
                CornerRadius = default,
                GlassFrameThickness = new Thickness(0),
                ResizeBorderThickness = GetResizeBorderThickness(ResizeMode),
                UseAeroCaptionButtons = false
            });

            CommandBindings.Add(new CommandBinding(
                SystemCommands.CloseWindowCommand,
                (_, _) => CloseWithResult(CrystalDialogResult.Canceled, dialogResult: false)));
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalDialogBase</c> class and applies the options filled in by the given callback.
        /// </summary>
        /// <param name="configure">The callback that fills in the options of the dialog; <c>null</c> applies no options.</param>
        protected CrystalDialogBase(Action<CrystalDialogOptions>? configure) : this()
        {
            if (configure is null)
                return;

            var options = new CrystalDialogOptions();
            configure(options);
            ApplyOptions(options);
        }

        private ButtonBase? _acceptButton;
        private ButtonBase? _rejectButton;
        private ButtonBase? _cancelButton;
        private ButtonBase? _copyTextButton;

        private DispatcherTimer? _copyFeedbackTimer;
        private bool _hasPendingResult;
        private CrystalDialogResult _pendingResult;

        /// <summary>
        /// Gets the result the dialog was closed with. It is <c>CrystalDialogResult.Canceled</c> when the dialog is closed without an explicit result.
        /// </summary>
        public CrystalDialogResult Result { get; protected set; } = CrystalDialogResult.Canceled;

        /// <summary>
        /// Binds the accept, reject, cancel and copy buttons of the template, resets their feedback state and synchronizes the window chrome.
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            ResetCopyButtonFeedback();

            RebindButton(ref _acceptButton, _partAcceptButton, OnAcceptClick);
            RebindButton(ref _rejectButton, _partRejectButton, OnRejectClick);
            RebindButton(ref _cancelButton, _partCancelButton, OnCancelClick);
            RebindButton(ref _copyTextButton, _partCopyTextButton, OnCopyTextClick);

            SyncWindowChrome();
        }

        /// <summary>
        /// Pins the measured size of a resizable dialog that sizes to its content and switches <c>SizeToContent</c> to manual, so the window can afterwards be resized freely.
        /// </summary>
        /// <param name="e">The event data for the content-rendered event.</param>
        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);

            // After HwndSource.AutoResized centered the window and fitted the initial height to the text,
            // pin the start sizes and switch the resizable window to Manual — this lifts
            // the initial MaxHeight cap of the log area and lets the window be dragged freely by its corner.
            if (ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip &&
                SizeToContent != SizeToContent.Manual &&
                ActualWidth > 0 &&
                ActualHeight > 0)
            {
                SetCurrentValue(WidthProperty, ActualWidth);
                SetCurrentValue(HeightProperty, ActualHeight);
                SetCurrentValue(SizeToContentProperty, SizeToContent.Manual);
            }
        }

        /// <summary>
        /// Synchronizes the window chrome whenever the resize mode changes.
        /// </summary>
        /// <param name="e">The event data that describes the property that changed.</param>
        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == ResizeModeProperty)
                SyncWindowChrome();
        }

        /// <summary>
        /// Closes the dialog with the canceled result when Escape is pressed, provided that the close or cancel button is shown.
        /// </summary>
        /// <param name="e">The event data that describes the key press.</param>
        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);

            if (e.Handled || e.Key != Key.Escape)
                return;

            // Round-21 F21-CMP-02: a held Escape repeats key-downs; when a Closing
            // handler vetoes, unguarded repeats re-fire CloseWithResult at repeat rate.
            if (e.IsRepeat)
            {
                e.Handled = true;
                return;
            }

            if (ShowCloseButton || ShowCancelButton)
            {
                e.Handled = true;
                CloseWithResult(CrystalDialogResult.Canceled, dialogResult: false);
            }
        }

        /// <summary>
        /// Clears the pending explicit result when a closing handler cancels the close,
        /// so <see cref="Result" /> is never published for a close that did not happen
        /// (round-15 F15-CMP-04).
        /// </summary>
        /// <param name="e">The event data for the closing event.</param>
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);

            if (e.Cancel)
                _hasPendingResult = false;
        }

        /// <summary>
        /// Applies the pending explicit result (or falls back to Canceled when the dialog was closed without one), resets the copy feedback and detaches the template button handlers.
        /// </summary>
        /// <param name="e">The event data for the closed event.</param>
        protected override void OnClosed(EventArgs e)
        {
            // The pending result is applied only here (round-15 F15-CMP-04): a close
            // cancelled in OnClosing cleared it, so a later system close reports
            // Canceled instead of a stale result from the cancelled attempt.
            Result = _hasPendingResult ? _pendingResult : CrystalDialogResult.Canceled;
            _hasPendingResult = false;

            ResetCopyButtonFeedback();

            RebindButton(ref _acceptButton, string.Empty, OnAcceptClick);
            RebindButton(ref _rejectButton, string.Empty, OnRejectClick);
            RebindButton(ref _cancelButton, string.Empty, OnCancelClick);
            RebindButton(ref _copyTextButton, string.Empty, OnCopyTextClick);

            base.OnClosed(e);
        }

        #region Button Handlers & Result

        private void RebindButton(ref ButtonBase? field, string partName, RoutedEventHandler handler)
        {
            if (field is not null)
                field.Click -= handler;

            field = string.IsNullOrEmpty(partName)
                ? null
                : GetTemplateChild(partName) as ButtonBase;

            if (field is not null)
                field.Click += handler;
        }

        private void OnAcceptClick(object sender, RoutedEventArgs e)
            => OnAccept();

        private void OnRejectClick(object sender, RoutedEventArgs e)
            => OnReject();

        private void OnCancelClick(object sender, RoutedEventArgs e)
            => OnCancel();

        /// <summary>
        /// Handles the accept button: closes the dialog with <c>CrystalDialogResult.Accepted</c> and a positive dialog result.
        /// </summary>
        protected virtual void OnAccept()
            => CloseWithResult(CrystalDialogResult.Accepted, dialogResult: true);

        /// <summary>
        /// Handles the reject button: closes the dialog with <c>CrystalDialogResult.Rejected</c> and a negative dialog result.
        /// </summary>
        protected virtual void OnReject()
            => CloseWithResult(CrystalDialogResult.Rejected, dialogResult: false);

        /// <summary>
        /// Handles the cancel button: closes the dialog with <c>CrystalDialogResult.Canceled</c> and a negative dialog result.
        /// </summary>
        protected virtual void OnCancel()
            => CloseWithResult(CrystalDialogResult.Canceled, dialogResult: false);

        /// <summary>
        /// Closes the dialog with the given result. When the window runs in a modal loop the dialog result is assigned, otherwise the window is simply closed.
        /// </summary>
        /// <param name="result">The result the dialog closes with, reported through <c>Result</c>.</param>
        /// <param name="dialogResult">The value assigned to <c>DialogResult</c> when the dialog runs in a modal loop.</param>
        protected void CloseWithResult(CrystalDialogResult result, bool? dialogResult)
        {
            // Pending only (round-15 F15-CMP-04): Result is published in OnClosed, so a
            // vetoed close cannot leave a stale explicit result behind.
            _pendingResult = result;
            _hasPendingResult = true;

            if (ComponentDispatcher.IsThreadModal)
            {
                try
                {
                    DialogResult = dialogResult;
                    return;
                }
                catch (InvalidOperationException)
                {
                    // The window was opened via Show(), with another modal loop opened on top of it
                }
            }

            Close();
        }

        #endregion Button Handlers & Result

        #region Copy Text

#pragma warning disable VSTHRD100 // A WPF click handler has to be async void; the whole body is wrapped in try/catch.
        private async void OnCopyTextClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var text = BuildCopyableText();
                if (string.IsNullOrEmpty(text))
                    return;

                if (await TrySetClipboardTextAsync(text))
                    ShowCopyButtonFeedback();
            }
            catch (Exception ex)
            {
                // async void: an exception in the handler would otherwise crash the whole process.
                System.Diagnostics.Trace.TraceError(ex.ToString());
            }
        }

#pragma warning restore VSTHRD100

        /// <summary>
        /// Builds the plain text the copy button places on the clipboard: the title, the message and the additional message when they are set.
        /// </summary>
        protected virtual string BuildCopyableText()
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(Title))
                sb.AppendLine(Title);

            if (!string.IsNullOrWhiteSpace(Message))
                sb.AppendLine(Message);

            if (!string.IsNullOrWhiteSpace(AdditionalMessage))
            {
                if (sb.Length > 0)
                    sb.AppendLine();

                sb.Append(AdditionalMessage);
            }

            return sb.ToString().Trim();
        }

        private void ShowCopyButtonFeedback()
        {
            SetValue(_isTextCopiedPropertyKey, BooleanBoxes.TrueBox);

            if (_copyFeedbackTimer is null)
            {
                _copyFeedbackTimer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher)
                {
                    Interval = TimeSpan.FromMilliseconds(1500)
                };
                _copyFeedbackTimer.Tick += (_, _) => ResetCopyButtonFeedback();
            }

            _copyFeedbackTimer.Stop();
            _copyFeedbackTimer.Start();
        }

        private void ResetCopyButtonFeedback()
        {
            _copyFeedbackTimer?.Stop();
            SetValue(_isTextCopiedPropertyKey, BooleanBoxes.FalseBox);
        }

        private static async Task<bool> TrySetClipboardTextAsync(string text)
        {
            // One clipboard policy for the whole library (Internal.ClipboardCopy, F7-ARCH-09):
            // retry while another process holds the clipboard, without blocking the UI thread.
            for (var attempt = 0; attempt < 5; attempt++)
            {
                if (Internal.ClipboardCopy.TrySetOnce(text))
                    return true;

                await Task.Delay(20);
            }

            return false;
        }

        #endregion Copy Text

        #region Options & Chrome

        /// <summary>
        /// Applies the size, text, icon and button options to the dialog. Options that are not set keep their current value.
        /// </summary>
        /// <param name="options">The options to apply; <c>null</c> leaves the dialog unchanged.</param>
        protected void ApplyOptions(CrystalDialogOptions? options)
        {
            if (options is null)
                return;

            if (options.Width.HasValue)
                SetCurrentValue(WidthProperty, options.Width.Value);
            if (options.Height.HasValue)
            {
                SetCurrentValue(HeightProperty, options.Height.Value);
                SetCurrentValue(SizeToContentProperty, SizeToContent.Manual);
            }

            if (options.Title is not null)
                SetCurrentValue(TitleProperty, options.Title);
            if (options.Message is not null)
                SetCurrentValue(MessageProperty, options.Message);
            if (options.AdditionalMessage is not null)
                SetCurrentValue(AdditionalMessageProperty, options.AdditionalMessage);
            if (options.IsFontMono.HasValue)
                SetCurrentValue(IsFontMonoProperty, BooleanBoxes.Box(options.IsFontMono.Value));

            if (options.DialogLevelType.HasValue)
                SetCurrentValue(DialogLevelTypeProperty, options.DialogLevelType.Value);
            if (options.IconKind.HasValue)
                SetCurrentValue(IconKindProperty, options.IconKind.Value);
            if (options.IconForeground is not null)
                SetCurrentValue(IconForegroundProperty, options.IconForeground);
            if (options.ShowIcon.HasValue)
                SetCurrentValue(ShowIconProperty, BooleanBoxes.Box(options.ShowIcon.Value));
            if (options.IsIconSolid.HasValue)
                SetCurrentValue(IsIconSolidProperty, BooleanBoxes.Box(options.IsIconSolid.Value));

            if (options.AcceptButtonLabel is not null)
                SetCurrentValue(AcceptButtonLabelProperty, options.AcceptButtonLabel);
            if (options.AcceptButtonType.HasValue)
                SetCurrentValue(AcceptButtonTypeProperty, options.AcceptButtonType.Value);
            if (options.ShowAcceptButton.HasValue)
                SetCurrentValue(ShowAcceptButtonProperty, BooleanBoxes.Box(options.ShowAcceptButton.Value));

            if (options.RejectButtonLabel is not null)
                SetCurrentValue(RejectButtonLabelProperty, options.RejectButtonLabel);
            if (options.ShowRejectButton.HasValue)
                SetCurrentValue(ShowRejectButtonProperty, BooleanBoxes.Box(options.ShowRejectButton.Value));

            if (options.CancelButtonLabel is not null)
                SetCurrentValue(CancelButtonLabelProperty, options.CancelButtonLabel);
            if (options.ShowCancelButton.HasValue)
                SetCurrentValue(ShowCancelButtonProperty, BooleanBoxes.Box(options.ShowCancelButton.Value));

            if (options.ShowCloseButton.HasValue)
                SetCurrentValue(ShowCloseButtonProperty, BooleanBoxes.Box(options.ShowCloseButton.Value));
            if (options.ShowCopyTextButton.HasValue)
                SetCurrentValue(ShowCopyTextButtonProperty, BooleanBoxes.Box(options.ShowCopyTextButton.Value));
        }

        private void SyncWindowChrome()
        {
            var chrome = WindowChrome.GetWindowChrome(this);
            if (chrome is null)
                return;

            if (chrome.IsFrozen)
            {
                chrome = (WindowChrome)chrome.Clone();
                SetCurrentValue(WindowChrome.WindowChromeProperty, chrome);
            }

            chrome.ResizeBorderThickness = GetResizeBorderThickness(ResizeMode);
        }

        private static Thickness GetResizeBorderThickness(ResizeMode mode)
            => mode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip
                ? new Thickness(_defaultResizeBorder)
                : new Thickness(0);

        #endregion Options & Chrome
    }
}