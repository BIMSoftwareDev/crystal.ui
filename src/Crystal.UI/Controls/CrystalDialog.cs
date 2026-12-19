using Crystal.UI.Theming;
using Crystal.UI.Windows.Options;
using System.Windows;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Dialog window that shows a title, a message, an optional additional message and a level type
    /// that selects the icon and colour of the dialog.
    /// </summary>
    public class CrystalDialog : CrystalDialogBase
    {
        static CrystalDialog()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalDialog),
                new FrameworkPropertyMetadata(typeof(CrystalDialog)));
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class.</summary>
        public CrystalDialog()
        {
            CrystalThemeFallback.EnsureTheme(this);
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class that shows the given message.</summary>
        /// <param name="message">The message shown as the text of the dialog.</param>
        public CrystalDialog(string message) : this()
        {
            Message = message;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title and message.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown as the text of the dialog.</param>
        public CrystalDialog(string title, string message) : this()
        {
            Title = title;
            Message = message;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title, message and additional message.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown as the text of the dialog.</param>
        /// <param name="additionalMessage">The additional details shown below the message.</param>
        public CrystalDialog(string title, string message, string additionalMessage) : this()
        {
            Title = title;
            Message = message;
            AdditionalMessage = additionalMessage;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title, message and level type.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown as the text of the dialog.</param>
        /// <param name="levelType">The severity level that selects the icon and the accent of the dialog.</param>
        public CrystalDialog(string title, string message, DialogLevelType levelType) : this()
        {
            Title = title;
            Message = message;
            DialogLevelType = levelType;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title, message, additional message and level type.</summary>
        /// <param name="title">The title of the dialog.</param>
        /// <param name="message">The message shown as the text of the dialog.</param>
        /// <param name="additionalMessage">The additional details shown below the message.</param>
        /// <param name="levelType">The severity level that selects the icon and the accent of the dialog.</param>
        public CrystalDialog(string title, string message, string additionalMessage, DialogLevelType levelType) : this()
        {
            Title = title;
            Message = message;
            AdditionalMessage = additionalMessage;
            DialogLevelType = levelType;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class configured by the given options.</summary>
        /// <param name="options">The callback that configures the dialog options, or null for the defaults.</param>
        public CrystalDialog(Action<CrystalDialogOptions>? options) : base(options)
        {
            CrystalThemeFallback.EnsureTheme(this);
        }
    }
}