using Crystal.UI.Windows;
using Crystal.UI.Windows.Options;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Crystal.UI.Controls
{
    public static partial class CrystalWindows
    {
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
    }
}
