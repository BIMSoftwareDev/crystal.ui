using Crystal.UI.Theming;
using Crystal.UI.Windows.Options;
using System.Globalization;
using System.Text;
using System.Windows;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Dialog that reports an error: a message, optional technical details and a copy button.
    /// </summary>
    public class CrystalErrorDialog : CrystalDialogBase
    {
        static CrystalErrorDialog()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalErrorDialog),
                new FrameworkPropertyMetadata(typeof(CrystalErrorDialog)));

            // Window.Title is validated against null, so the default stays the empty string and the
            // localized title is coerced when the dialog is created.
            TitleProperty.OverrideMetadata(
                typeof(CrystalErrorDialog),
                new FrameworkPropertyMetadata(string.Empty, null, CoerceTitle));

            AcceptButtonLabelProperty.OverrideMetadata(
                typeof(CrystalErrorDialog),
                new FrameworkPropertyMetadata(null, null, CoerceAcceptButtonLabel));
        }

        private static object? CoerceTitle(DependencyObject d, object? baseValue)
            => string.IsNullOrWhiteSpace(baseValue as string) ? CrystalStrings.DialogErrorTitle : baseValue;

        private static object? CoerceAcceptButtonLabel(DependencyObject d, object? baseValue)
            => baseValue ?? CrystalStrings.DialogClose;

        /// <summary>
        /// Initializes a new instance of the <c>CrystalErrorDialog</c> class.
        /// </summary>
        public CrystalErrorDialog()
        {
            CrystalThemeFallback.EnsureTheme(this);

            CoerceValue(TitleProperty);
            CoerceValue(AcceptButtonLabelProperty);
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalErrorDialog</c> class with the given message.
        /// </summary>
        /// <param name="message">The error message shown as the text of the dialog.</param>
        public CrystalErrorDialog(string message) : this()
        {
            Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalErrorDialog</c> class with the given title and message.
        /// </summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The error message shown as the text of the dialog.</param>
        public CrystalErrorDialog(string title, string message) : this()
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = title;

            Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalErrorDialog</c> class with the given title, message and additional details.
        /// </summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The error message shown as the text of the dialog.</param>
        /// <param name="additionalMessage">The additional details shown below the message, or null for none.</param>
        public CrystalErrorDialog(string title, string message, string? additionalMessage) : this()
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = title;

            Message = message;
            AdditionalMessage = additionalMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalErrorDialog</c> class from an exception: its message becomes the text and its details the additional message.
        /// </summary>
        /// <param name="exception">The exception whose message and details are shown.</param>
        public CrystalErrorDialog(Exception exception) : this()
        {
            if (exception is null)
                throw new ArgumentNullException(nameof(exception));

            Message = exception.Message;
            AdditionalMessage = FormatExceptionDetails(exception);
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalErrorDialog</c> class from an exception, overriding the title when one is given.
        /// </summary>
        /// <param name="title">The title of the dialog, or null to keep the one derived from the exception.</param>
        /// <param name="exception">The exception whose message and details are shown.</param>
        public CrystalErrorDialog(string title, Exception exception) : this(exception)
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = title;
        }

        /// <summary>
        /// Initializes a new instance of the <c>CrystalErrorDialog</c> class with an options callback.
        /// </summary>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
        public CrystalErrorDialog(Action<CrystalDialogOptions>? options) : base(options)
        {
            CrystalThemeFallback.EnsureTheme(this);
        }

        internal static string FormatExceptionDetails(Exception exception)
        {
            if (exception is AggregateException aggregate)
                exception = aggregate.Flatten();

            var sb = new StringBuilder();
            var current = exception;
            var depth = 0;

            while (current is not null)
            {
                if (depth > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine(CrystalStrings.DialogInnerExceptionSeparator);
                }

                sb.Append(current.GetType().FullName).Append(": ").AppendLine(current.Message);

                if (!string.IsNullOrWhiteSpace(current.StackTrace))
                    sb.AppendLine(current.StackTrace.Trim());

                if (current is AggregateException agg && agg.InnerExceptions.Count > 1)
                {
                    for (var i = 1; i < agg.InnerExceptions.Count; i++)
                    {
                        sb.AppendLine();
                        sb.Append(string.Format(CultureInfo.CurrentCulture, CrystalStrings.DialogInnerExceptionSeparatorIndexed, i)).AppendLine();
                        sb.AppendLine(agg.InnerExceptions[i].ToString().Trim());
                    }
                }

                current = current.InnerException;
                depth++;
            }

            return sb.ToString().Trim();
        }
    }
}