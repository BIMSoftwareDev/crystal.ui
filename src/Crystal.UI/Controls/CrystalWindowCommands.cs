using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Items control that hosts the command buttons shown in the title bar area of a <c>CrystalWindow</c>.
    /// </summary>
    public sealed class CrystalWindowCommands : ItemsControl
    {
        private static readonly DependencyPropertyKey _parentWindowPropertyKey
            = DependencyProperty.RegisterReadOnly(
                nameof(ParentWindow),
                typeof(CrystalWindow),
                typeof(CrystalWindowCommands),
                new PropertyMetadata(null));

        /// <summary>Identifies the <c>ParentWindow</c> read-only dependency property.</summary>
        public static readonly DependencyProperty ParentWindowProperty = _parentWindowPropertyKey.DependencyProperty;

        static CrystalWindowCommands()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalWindowCommands),
                new FrameworkPropertyMetadata(typeof(CrystalWindowCommands)));
        }

        /// <summary>Gets the window that hosts this list of commands; taken from the visual parent when the list is added to one.</summary>
        public CrystalWindow? ParentWindow
        {
            get => (CrystalWindow?)GetValue(ParentWindowProperty);
            internal set => SetValue(_parentWindowPropertyKey, value);
        }

        /// <summary>Returns whether the item is already a <c>CrystalWindowCommandsItem</c> container.</summary>
        /// <param name="item">The item that is checked for being its own container.</param>
        protected override bool IsItemItsOwnContainerOverride(object item) => item is CrystalWindowCommandsItem;

        /// <summary>Creates the container that wraps one command item.</summary>
        protected override DependencyObject GetContainerForItemOverride() => new CrystalWindowCommandsItem();

        /// <summary>Takes the hosting window from the visual tree and stores it in <c>ParentWindow</c> when it is not set yet.</summary>
        /// <param name="oldParent">The previous visual parent of the element.</param>
        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            ParentWindow ??= Window.GetWindow(this) as CrystalWindow;
        }
    }
}