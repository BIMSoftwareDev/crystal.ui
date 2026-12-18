using Crystal.UI.Theming;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>Crystal styled window: overlay layer of the window that hosts dialogs, a drawer, snackbar and banner messages.</summary>
    public partial class CrystalWindow
    {
        #region Overlays & State

        /// <summary>Identifies the <c>Disabled</c> dependency property.</summary>
        public static readonly DependencyProperty DisabledProperty
            = DependencyProperty.Register(
                nameof(Disabled),
                typeof(bool),
                typeof(CrystalWindow),
                new PropertyMetadata(BooleanBoxes.FalseBox));

        /// <summary>
        /// Gets or sets a value indicating whether the window content is disabled and covered by the modal veil;
        /// <c>false</c> by default.
        /// </summary>
        public bool Disabled
        {
            get => (bool)GetValue(DisabledProperty);
            set => SetValue(DisabledProperty, BooleanBoxes.Box(value));
        }

        /// <summary>Identifies the <c>DialogIdentifier</c> dependency property.</summary>
        public static readonly DependencyProperty DialogIdentifierProperty
            = DependencyProperty.Register(
                nameof(DialogIdentifier),
                typeof(object),
                typeof(CrystalWindow),
                new PropertyMetadata(null));

        /// <summary>Gets or sets the identifier the dialog host of the window is registered under; a new GUID string is assigned in the constructor.</summary>
        public object? DialogIdentifier
        {
            get => GetValue(DialogIdentifierProperty);
            set => SetValue(DialogIdentifierProperty, value);
        }

        /// <summary>Identifies the <c>InnerDrawerHost</c> dependency property.</summary>
        public static readonly DependencyProperty InnerDrawerHostProperty
            = DependencyProperty.Register(
                nameof(InnerDrawerHost),
                typeof(DrawerHost),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        /// <summary>Gets or sets the drawer host laid over the window content; an empty host is created by default.</summary>
        public DrawerHost? InnerDrawerHost
        {
            get => (DrawerHost?)GetValue(InnerDrawerHostProperty);
            set => SetValue(InnerDrawerHostProperty, value);
        }

        /// <summary>Identifies the <c>DialogHosts</c> dependency property.</summary>
        public static readonly DependencyProperty DialogHostsProperty
            = DependencyProperty.Register(
                nameof(DialogHosts),
                typeof(DialogHosts),
                typeof(CrystalWindow),
                new PropertyMetadata(null, UpdateLogicalChilds));

        /// <summary>Gets or sets the registry of the dialog hosts this window belongs to; an empty registry is created by default.</summary>
        public DialogHosts? DialogHosts
        {
            get => (DialogHosts?)GetValue(DialogHostsProperty);
            set => SetValue(DialogHostsProperty, value);
        }

        #endregion Overlays & State
    }
}
