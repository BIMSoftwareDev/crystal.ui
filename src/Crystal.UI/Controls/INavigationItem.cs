using System.ComponentModel;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Item of a navigation control: whether it takes part in selection and the callback raised when it is selected.
    /// </summary>
    public interface INavigationItem : INotifyPropertyChanged
    {
        /// <summary>
        /// Whether the item can be selected by the user.
        /// </summary>
        bool IsSelectable { get; set; }
        /// <summary>
        /// Whether the item is currently selected. Setting this directly is reconciled by the
        /// owning navigation host into its selection (round-11 CMP-04): selecting an item adopts
        /// it as the host's selection, deselecting the selected item clears the selection.
        /// </summary>
        bool IsSelected { get; set; }
        /// <summary>
        /// Callback raised when the item is selected; the navigation control handles the actual selection.
        /// </summary>
        NavigationItemSelectedCallback? NavigationItemSelectedCallback { get; set; }
    }

    /// <summary>
    /// Callback raised when a navigation item is selected; it receives the item and may return a value for the caller.
    /// </summary>
    public delegate object NavigationItemSelectedCallback(INavigationItem navigationItem);
}