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
        #region Dialog (CrystalDialogResult — for the 3 buttons Accept / Reject / Cancel)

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

        #endregion Dialog (CrystalDialogResult — for the 3 buttons Accept / Reject / Cancel)
    }
}
