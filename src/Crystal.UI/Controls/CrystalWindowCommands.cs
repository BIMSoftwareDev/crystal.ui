using System.Windows;
using System.Windows.Controls;

namespace Crystal.UI.Controls
{
    public sealed class CrystalWindowCommands : ItemsControl
    {
        private static readonly DependencyPropertyKey _parentWindowPropertyKey
            = DependencyProperty.RegisterReadOnly(
                nameof(ParentWindow),
                typeof(CrystalWindow),
                typeof(CrystalWindowCommands),
                new PropertyMetadata(null));

        public static readonly DependencyProperty ParentWindowProperty = _parentWindowPropertyKey.DependencyProperty;

        static CrystalWindowCommands()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CrystalWindowCommands),
                new FrameworkPropertyMetadata(typeof(CrystalWindowCommands)));
        }

        public CrystalWindow? ParentWindow
        {
            get => (CrystalWindow?)GetValue(ParentWindowProperty);
            internal set => SetValue(_parentWindowPropertyKey, value);
        }

        protected override bool IsItemItsOwnContainerOverride(object item) => item is CrystalWindowCommandsItem;

        protected override DependencyObject GetContainerForItemOverride() => new CrystalWindowCommandsItem();

        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            ParentWindow ??= Window.GetWindow(this) as CrystalWindow;
        }
    }
}