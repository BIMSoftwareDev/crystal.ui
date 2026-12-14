using Crystal.UI.Windows;
using Crystal.UI.Windows.Options;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Crystal.UI.Controls
{
    public static class CrystalWindows
    {
        #region Dialog (bool?)

        public static bool? ShowCrystalDialog(string message, Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Message = message;
                    options?.Invoke(opts);
                }).DialogResult;

        public static bool? ShowCrystalDialog(string title, string message, Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    options?.Invoke(opts);
                }).DialogResult;

        public static bool? ShowCrystalDialog(
            string title,
            string message,
            DialogLevelType levelType,
            Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    opts.DialogLevelType = levelType;
                    options?.Invoke(opts);
                }).DialogResult;

        public static bool? ShowCrystalDialog(
            string title,
            string message,
            string additionalMessage,
            Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    opts.AdditionalMessage = additionalMessage;
                    options?.Invoke(opts);
                }).DialogResult;

        public static bool? ShowCrystalDialog(
            string title,
            string message,
            string additionalMessage,
            DialogLevelType levelType,
            Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    opts.AdditionalMessage = additionalMessage;
                    opts.DialogLevelType = levelType;
                    options?.Invoke(opts);
                }).DialogResult;

        public static bool? ShowCrystalDialog(Action<CrystalDialogOptions> options)
        {
            if (options is null)
                throw new ArgumentNullException(nameof(options));

            return ShowDialogInternal(options).DialogResult;
        }

        #endregion Dialog (bool?)

        #region Dialog (CrystalDialogResult — для 3 кнопок Accept / Reject / Cancel)

        public static CrystalDialogResult ShowCrystalDialogResult(
            string title,
            string message,
            Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    options?.Invoke(opts);
                }).Result;

        public static CrystalDialogResult ShowCrystalDialogResult(
            string title,
            string message,
            DialogLevelType levelType,
            Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    opts.DialogLevelType = levelType;
                    options?.Invoke(opts);
                }).Result;

        public static CrystalDialogResult ShowCrystalDialogResult(Action<CrystalDialogOptions> options)
        {
            if (options is null)
                throw new ArgumentNullException(nameof(options));

            return ShowDialogInternal(options).Result;
        }

        #endregion Dialog (CrystalDialogResult — для 3 кнопок Accept / Reject / Cancel)

        #region Error

        public static bool? ShowCrystalErrorDialog(string message, Action<CrystalDialogOptions>? options = null)
            => ShowErrorInternal(
                opts =>
                {
                    opts.Message = message;
                    options?.Invoke(opts);
                });

        public static bool? ShowCrystalErrorDialog(string title, string message, Action<CrystalDialogOptions>? options = null)
            => ShowErrorInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    options?.Invoke(opts);
                });

        public static bool? ShowCrystalErrorDialog(
            string title,
            string message,
            string additionalMessage,
            Action<CrystalDialogOptions>? options = null)
            => ShowErrorInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    opts.AdditionalMessage = additionalMessage;
                    options?.Invoke(opts);
                });

        public static bool? ShowCrystalErrorDialog(Exception exception, Action<CrystalDialogOptions>? options = null)
        {
            if (exception is null)
                throw new ArgumentNullException(nameof(exception));

            return ShowErrorInternal(
                opts =>
                {
                    opts.Message = exception.Message;
                    opts.AdditionalMessage = CrystalErrorDialog.FormatExceptionDetails(exception);
                    options?.Invoke(opts);
                });
        }

        public static bool? ShowCrystalErrorDialog(
            string title,
            Exception exception,
            Action<CrystalDialogOptions>? options = null)
        {
            if (exception is null)
                throw new ArgumentNullException(nameof(exception));

            return ShowErrorInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = exception.Message;
                    opts.AdditionalMessage = CrystalErrorDialog.FormatExceptionDetails(exception);
                    options?.Invoke(opts);
                });
        }

        public static bool? ShowCrystalErrorDialog(Action<CrystalDialogOptions> options)
        {
            if (options is null)
                throw new ArgumentNullException(nameof(options));

            return ShowErrorInternal(options);
        }

        #endregion Error

        #region Core Hosting & Win32 Interop

        private static (bool? DialogResult, CrystalDialogResult Result) ShowDialogInternal(Action<CrystalDialogOptions> configure)
        {
            return InvokeOnUiThread<(bool? DialogResult, CrystalDialogResult Result)>(() =>
            {
                var captured = new CrystalDialogOptions();
                configure(captured);

                var dialog = new CrystalDialog(_ => ApplyCaptured(captured, _));
                var dialogResult = ShowCore(dialog, captured.Owner, captured.OwnerHandle);
                return (dialogResult, dialog.Result);
            });
        }

        private static bool? ShowErrorInternal(Action<CrystalDialogOptions> configure)
        {
            return InvokeOnUiThread(() =>
            {
                var captured = new CrystalDialogOptions();
                configure(captured);

                var dialog = new CrystalErrorDialog(_ => ApplyCaptured(captured, _));
                return ShowCore(dialog, captured.Owner, captured.OwnerHandle);
            });
        }

        private static void ApplyCaptured(CrystalDialogOptions source, CrystalDialogOptions target)
        {
            target.Owner = source.Owner;
            target.OwnerHandle = source.OwnerHandle;
            target.Width = source.Width;
            target.Height = source.Height;
            target.Title = source.Title;
            target.Message = source.Message;
            target.AdditionalMessage = source.AdditionalMessage;
            target.AdditionalMessage = source.AdditionalMessage;
            target.IsFontMono = source.IsFontMono;
            target.IconKind = source.IconKind;
            target.IconForeground = source.IconForeground;
            target.ShowIcon = source.ShowIcon;
            target.IsIconSolid = source.IsIconSolid;
            target.DialogLevelType = source.DialogLevelType;
            target.AcceptButtonLabel = source.AcceptButtonLabel;
            target.AcceptButtonType = source.AcceptButtonType;
            target.ShowAcceptButton = source.ShowAcceptButton;
            target.RejectButtonLabel = source.RejectButtonLabel;
            target.ShowRejectButton = source.ShowRejectButton;
            target.CancelButtonLabel = source.CancelButtonLabel;
            target.ShowCancelButton = source.ShowCancelButton;
            target.ShowCloseButton = source.ShowCloseButton;
            target.ShowCopyTextButton = source.ShowCopyTextButton;
        }

        public static bool? ShowModal(Window dialog, Window? explicitOwner = null, IntPtr explicitOwnerHandle = default)
        {
            if (dialog is null)
                throw new ArgumentNullException(nameof(dialog));

            return InvokeOnUiThread(() => ShowCore(dialog, explicitOwner, explicitOwnerHandle));
        }

        private static bool? ShowCore(Window dialog, Window? explicitOwner, IntPtr explicitOwnerHandle)
        {
            var wpfOwner = ResolveWpfOwner(dialog, explicitOwner);

            if (wpfOwner is CrystalWindow crystalOwner)
                return crystalOwner.ShowNestedWindow(dialog);

            if (wpfOwner is not null)
            {
                dialog.Owner = wpfOwner;
                dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                return dialog.ShowDialog();
            }

            var nativeOwner = ResolveNativeOwnerHandle(explicitOwnerHandle);
            if (nativeOwner != IntPtr.Zero)
            {
                _ = new WindowInteropHelper(dialog) { Owner = nativeOwner };
                dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            return dialog.ShowDialog();
        }

        private static Window? ResolveWpfOwner(Window dialog, Window? explicitOwner)
        {
            if (IsEligibleOwner(explicitOwner, dialog))
                return explicitOwner;

            var windows = Application.Current?.Windows.OfType<Window>().ToList();
            if (windows is { Count: > 0 })
            {
                // 1. Активное окно текущего приложения
                var active = windows.FirstOrDefault(w => w.IsActive && IsEligibleOwner(w, dialog));
                if (active is not null)
                    return active;

                // 2. Если приложение в фоне (Alt+Tab) — последнее открытое видимое CrystalWindow
                var lastCrystal = windows.OfType<CrystalWindow>().LastOrDefault(w => IsEligibleOwner(w, dialog));
                if (lastCrystal is not null)
                    return lastCrystal;

                // 3. Любое последнее видимое окно приложения
                var lastVisible = windows.LastOrDefault(w => IsEligibleOwner(w, dialog));
                if (lastVisible is not null)
                    return lastVisible;
            }

            var mainWindow = Application.Current?.MainWindow;
            return IsEligibleOwner(mainWindow, dialog) ? mainWindow : null;
        }

        private static bool IsEligibleOwner(Window? candidate, Window dialog)
            => candidate is { IsLoaded: true, IsVisible: true }
               && candidate.WindowState != WindowState.Minimized
               && !ReferenceEquals(candidate, dialog)
               && candidate.ActualWidth > 0
               && candidate.ActualHeight > 0;

        private static IntPtr ResolveNativeOwnerHandle(IntPtr explicitHandle)
        {
            if (explicitHandle != IntPtr.Zero && IsWindow(explicitHandle))
                return explicitHandle;

            // GetActiveWindow возвращает активный HWND строго текущего потока (безопасно при Alt+Tab в другой процесс)
            var activeThreadHwnd = GetActiveWindow();
            if (activeThreadHwnd != IntPtr.Zero && IsWindowVisible(activeThreadHwnd))
                return activeThreadHwnd;

            try
            {
                using var currentProcess = Process.GetCurrentProcess();
                var mainHwnd = currentProcess.MainWindowHandle;
                if (mainHwnd != IntPtr.Zero && IsWindowVisible(mainHwnd))
                    return mainHwnd;
            }
            catch
            {
                // Игнорируем ограничения доступа к процессу в песочнице
            }

            return IntPtr.Zero;
        }

        private static T InvokeOnUiThread<T>(Func<T> func)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher is null || dispatcher.CheckAccess())
                return func();

            return dispatcher.Invoke(func);
        }

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        #endregion Core Hosting & Win32 Interop
    }
}