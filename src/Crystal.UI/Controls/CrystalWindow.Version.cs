using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public partial class CrystalWindow
    {
        #region Version

        public static readonly DependencyProperty VersionProperty
            = DependencyProperty.Register(
                nameof(Version),
                typeof(string),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public string? Version
        {
            get => (string?)GetValue(VersionProperty);
            set => SetValue(VersionProperty, value);
        }

        #endregion Version
    }
}
