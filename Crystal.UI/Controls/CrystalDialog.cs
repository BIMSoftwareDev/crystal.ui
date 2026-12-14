using Crystal.UI.Theming;
using Crystal.UI.Windows.Options;
using System.Windows;

namespace Crystal.UI.Controls
{
    public class CrystalDialog : CrystalDialogBase
    {
        static CrystalDialog()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalDialog),
                new FrameworkPropertyMetadata(typeof(CrystalDialog)));
        }

        public CrystalDialog()
        {
            CrystalThemeFallback.EnsureTheme(this);
        }

        public CrystalDialog(string message) : this()
        {
            Message = message;
        }

        public CrystalDialog(string title, string message) : this()
        {
            Title = title;
            Message = message;
        }

        public CrystalDialog(string title, string message, string additionalMessage) : this()
        {
            Title = title;
            Message = message;
            AdditionalMessage = additionalMessage;
        }

        public CrystalDialog(string title, string message, DialogLevelType levelType) : this()
        {
            Title = title;
            Message = message;
            DialogLevelType = levelType;
        }

        public CrystalDialog(string title, string message, string additionalMessage, DialogLevelType levelType) : this()
        {
            Title = title;
            Message = message;
            AdditionalMessage = additionalMessage;
            DialogLevelType = levelType;
        }

        public CrystalDialog(Action<CrystalDialogOptions>? options) : base(options)
        {
            CrystalThemeFallback.EnsureTheme(this);
        }
    }
}