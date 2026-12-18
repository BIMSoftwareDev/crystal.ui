using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Represents a themed top level window with its own title bar, caption buttons and optional banner and snackbar areas.</summary>
    public partial class CrystalWindow
    {
        #region Version

        /// <summary>Identifies the <c>Version</c> dependency property.</summary>
        public static readonly DependencyProperty VersionProperty
            = DependencyProperty.Register(
                nameof(Version),
                typeof(string),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the version text shown in the badge of the window header; when it is empty the badge is collapsed.</summary>
        public string? Version
        {
            get => (string?)GetValue(VersionProperty);
            set => SetValue(VersionProperty, value);
        }

        #endregion Version
    }
}
