using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    public partial class CrystalWindow
    {
        #region Overlays & State

        public static readonly DependencyProperty DisabledProperty
            = DependencyProperty.Register(
                nameof(Disabled),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        public bool Disabled
        {
            get => (bool)GetValue(DisabledProperty);
            set => SetValue(DisabledProperty, BooleanBoxes.Box(value));
        }

        public static readonly DependencyProperty DialogIdentifierProperty
            = DependencyProperty.Register(
                nameof(DialogIdentifier),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        public object? DialogIdentifier
        {
            get => GetValue(DialogIdentifierProperty);
            set => SetValue(DialogIdentifierProperty, value);
        }

        public static readonly DependencyProperty InnerDrawerHostProperty
            = DependencyProperty.Register(
                nameof(InnerDrawerHost),
                typeof(DrawerHost),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public DrawerHost? InnerDrawerHost
        {
            get => (DrawerHost?)GetValue(InnerDrawerHostProperty);
            set => SetValue(InnerDrawerHostProperty, value);
        }

        public static readonly DependencyProperty DialogHostsProperty
            = DependencyProperty.Register(
                nameof(DialogHosts),
                typeof(DialogHosts),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        public DialogHosts? DialogHosts
        {
            get => (DialogHosts?)GetValue(DialogHostsProperty);
            set => SetValue(DialogHostsProperty, value);
        }

        #endregion Overlays & State
    }
}
