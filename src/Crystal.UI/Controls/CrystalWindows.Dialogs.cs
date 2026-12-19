using Crystal.UI.Windows;
using Crystal.UI.Windows.Options;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Crystal.UI.Controls
{
    /// <summary>Dialog helpers of <c>CrystalWindows</c>: show a modal dialog from a message, a title and dialog options.</summary>
    public static partial class CrystalWindows
    {
        #region Dialog (bool?)

        /// <summary>Shows the modal dialog with the given message and returns <c>true</c> when it was accepted.</summary>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
        public static bool? ShowCrystalDialog(string message, Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Message = message;
                    options?.Invoke(opts);
                }).DialogResult;

        /// <summary>Shows the modal dialog with the given title and message and returns <c>true</c> when it was accepted.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
        public static bool? ShowCrystalDialog(string title, string message, Action<CrystalDialogOptions>? options = null)
            => ShowDialogInternal(
                opts =>
                {
                    opts.Title = title;
                    opts.Message = message;
                    options?.Invoke(opts);
                }).DialogResult;

        /// <summary>Shows the modal dialog with the given title, message and severity level and returns <c>true</c> when it was accepted.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="levelType">The severity level of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows the modal dialog with the given title, message and additional message and returns <c>true</c> when it was accepted.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="additionalMessage">The additional text shown below the message.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows the modal dialog with the given title, message, additional message and severity level and returns <c>true</c> when it was accepted.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="additionalMessage">The additional text shown below the message.</param>
        /// <param name="levelType">The severity level of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows the modal dialog configured by the given callback and returns <c>true</c> when it was accepted.</summary>
        /// <param name="options">The callback that configures the dialog options.</param>
        public static bool? ShowCrystalDialog(Action<CrystalDialogOptions> options)
        {
            if (options is null)
                throw new ArgumentNullException(nameof(options));

            return ShowDialogInternal(options).DialogResult;
        }

        #endregion Dialog (bool?)
        #region Dialog (CrystalDialogResult — for the 3 buttons Accept / Reject / Cancel)

        /// <summary>Shows the three button dialog with the given title and message and reports which button was pressed.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows the three button dialog with the given title, message and severity level and reports which button was pressed.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The text of the dialog.</param>
        /// <param name="levelType">The severity level of the dialog.</param>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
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

        /// <summary>Shows the three button dialog configured by the given callback and reports which button was pressed.</summary>
        /// <param name="options">The callback that configures the dialog options.</param>
        public static CrystalDialogResult ShowCrystalDialogResult(Action<CrystalDialogOptions> options)
        {
            if (options is null)
                throw new ArgumentNullException(nameof(options));

            return ShowDialogInternal(options).Result;
        }

        #endregion Dialog (CrystalDialogResult — for the 3 buttons Accept / Reject / Cancel)
    }
}
