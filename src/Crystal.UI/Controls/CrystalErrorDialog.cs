using Crystal.UI.Theming;
using Crystal.UI.Windows.Options;
using System.Text;
using System.Windows;
using Crystal.UI.Localization;

namespace Crystal.UI.Controls
{
    public class CrystalErrorDialog : CrystalDialogBase
    {
        private static readonly string _titleDefault = CrystalStrings.DialogErrorTitle;

        static CrystalErrorDialog()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalErrorDialog),
                new FrameworkPropertyMetadata(typeof(CrystalErrorDialog)));

            TitleProperty.OverrideMetadata(
                typeof(CrystalErrorDialog),
                new FrameworkPropertyMetadata(_titleDefault));
        }

        public CrystalErrorDialog()
        {
            CrystalThemeFallback.EnsureTheme(this);
        }

        public CrystalErrorDialog(string message) : this()
        {
            Message = message;
        }

        public CrystalErrorDialog(string title, string message) : this()
        {
            if (!string.IsNullOrEmpty(title))
                Title = title;

            Message = message;
        }

        public CrystalErrorDialog(string title, string message, string? additionalMessage) : this()
        {
            if (!string.IsNullOrEmpty(title))
                Title = title;

            Message = message;
            AdditionalMessage = additionalMessage;
        }

        public CrystalErrorDialog(Exception exception) : this()
        {
            if (exception is null)
                throw new ArgumentNullException(nameof(exception));

            Message = exception.Message;
            AdditionalMessage = FormatExceptionDetails(exception);
        }

        public CrystalErrorDialog(string title, Exception exception) : this(exception)
        {
            if (!string.IsNullOrEmpty(title))
                Title = title;
        }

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
                    sb.AppendLine("--- Inner Exception ---");
                }

                sb.Append(current.GetType().FullName).Append(": ").AppendLine(current.Message);

                if (!string.IsNullOrWhiteSpace(current.StackTrace))
                    sb.AppendLine(current.StackTrace.Trim());

                if (current is AggregateException agg && agg.InnerExceptions.Count > 1)
                {
                    for (var i = 1; i < agg.InnerExceptions.Count; i++)
                    {
                        sb.AppendLine();
                        sb.Append($"--- Inner Exception [{i}] ---").AppendLine();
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