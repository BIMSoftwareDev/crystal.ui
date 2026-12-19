using Crystal.UI.Windows;
using Crystal.UI.Windows.Options;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Crystal.UI.Controls
{
    /// <summary>Provides static methods that show standard themed dialogs and message boxes over the windows of the application.</summary>
    public static partial class CrystalWindows
    {
        #region Error

        /// <summary>Shows a modal error dialog with the given message and returns the result of the dialog.</summary>
        /// <param name="message">The error message shown as the text of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
        public static bool? ShowCrystalErrorDialog(string message, Action<CrystalDialogOptions>? options = null)
            => ShowErrorInternal(
                opts =>
                {
                    opts.Message = message;
                    options?.Invoke(opts);
                });

        /// <summary>Shows a modal error dialog with the given title and message and returns the result of the dialog.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The error message shown as the text of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
        public static bool? ShowCrystalErrorDialog(string title, string message, Action<CrystalDialogOptions>? options = null)
            => ShowErrorInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    options?.Invoke(opts);
                });

        /// <summary>Shows a modal error dialog with the given title, message and additional message and returns the result of the dialog.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The error message shown as the text of the dialog.</param>
        /// <param name="additionalMessage">The additional details shown below the message.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows a modal error dialog for the given exception, including the details of the exception as additional message.</summary>
        /// <param name="exception">The exception whose message and details are shown.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows a modal error dialog for the given exception under the given title, including the details of the exception as additional message.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="exception">The exception whose message and details are shown.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows a modal error dialog configured by the given callback and returns the result of the dialog.</summary>
        /// <param name="options">The callback that configures the dialog options.</param>
        public static bool? ShowCrystalErrorDialog(Action<CrystalDialogOptions> options)
        {
            if (options is null)
                throw new ArgumentNullException(nameof(options));

            return ShowErrorInternal(options);
        }

        #endregion Error
    }
}
