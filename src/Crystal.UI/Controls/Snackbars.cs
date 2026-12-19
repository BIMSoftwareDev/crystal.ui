using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    /// <summary>Items control that stacks the snackbar messages shown in a window.</summary>
    public class Snackbars : ItemsControl
    {
        private static readonly DependencyPropertyKey _parentWindowPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ParentWindow),
                typeof(CrystalWindow),
                typeof(Snackbars),
                new PropertyMetadata(null));

        /// <summary>Identifies the read-only <c>ParentWindow</c> dependency property.</summary>
        public static readonly DependencyProperty ParentWindowProperty = _parentWindowPropertyKey.DependencyProperty;

        static Snackbars()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Snackbars),
                new FrameworkPropertyMetadata(typeof(Snackbars)));
        }

        /// <summary>Gets the Crystal window whose snackbars these are, resolved from the visual tree when it has not been set.</summary>
        public CrystalWindow? ParentWindow
        {
            get => (CrystalWindow?)GetValue(ParentWindowProperty);
            internal set => SetValue(_parentWindowPropertyKey, value);
        }

        /// <summary>Returns <c>true</c> when the item is already a <c>Snackbar</c>.</summary>
        /// <param name="item">The item of the collection to test.</param>
        protected override bool IsItemItsOwnContainerOverride(object item) => item is Snackbar;

        /// <summary>Creates a <c>Snackbar</c> container for each message.</summary>
        protected override DependencyObject GetContainerForItemOverride() => new Snackbar();

        /// <summary>Resolves the parent window from the visual tree once the control is attached to one.</summary>
        /// <param name="oldParent">The previous visual parent of the control.</param>
        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            ParentWindow ??= Window.GetWindow(this) as CrystalWindow;
        }
    }
}