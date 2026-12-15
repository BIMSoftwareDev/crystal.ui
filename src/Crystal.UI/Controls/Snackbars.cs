using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public class Snackbars : ItemsControl
    {
        private static readonly DependencyPropertyKey _parentWindowPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ParentWindow),
                typeof(CrystalWindow),
                typeof(Snackbars),
                new PropertyMetadata(null));

        public static readonly DependencyProperty ParentWindowProperty = _parentWindowPropertyKey.DependencyProperty;

        static Snackbars()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(Snackbars),
                new FrameworkPropertyMetadata(typeof(Snackbars)));
        }

        public CrystalWindow? ParentWindow
        {
            get => (CrystalWindow?)GetValue(ParentWindowProperty);
            internal set => SetValue(_parentWindowPropertyKey, value);
        }

        protected override bool IsItemItsOwnContainerOverride(object item) => item is Snackbar;

        protected override DependencyObject GetContainerForItemOverride() => new Snackbar();

        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            ParentWindow ??= Window.GetWindow(this) as CrystalWindow;
        }
    }
}