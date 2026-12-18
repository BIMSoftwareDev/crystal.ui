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
        public CrystalDialog(string message) : this()
        {
            Message = message;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title and message.</summary>
        public CrystalDialog(string title, string message) : this()
        {
            Title = title;
            Message = message;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title, message and additional message.</summary>
        public CrystalDialog(string title, string message, string additionalMessage) : this()
        {
            Title = title;
            Message = message;
            AdditionalMessage = additionalMessage;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title, message and level type.</summary>
        public CrystalDialog(string title, string message, DialogLevelType levelType) : this()
        {
            Title = title;
            Message = message;
            DialogLevelType = levelType;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class with the given title, message, additional message and level type.</summary>
        public CrystalDialog(string title, string message, string additionalMessage, DialogLevelType levelType) : this()
        {
            Title = title;
            Message = message;
            AdditionalMessage = additionalMessage;
            DialogLevelType = levelType;
        }

        /// <summary>Initializes a new instance of the <c>CrystalDialog</c> class configured by the given options.</summary>
        public CrystalDialog(Action<CrystalDialogOptions>? options) : base(options)
        {
            CrystalThemeFallback.EnsureTheme(this);
        }
    }
}