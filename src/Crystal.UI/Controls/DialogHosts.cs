using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Converters;

namespace Crystal.UI.Controls
{
    public sealed class DialogHosts : ItemsControl
    {
        private static readonly DependencyPropertyKey _parentWindowPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ParentWindow),
                typeof(CrystalWindow),
                typeof(DialogHosts),
                new PropertyMetadata(null));

        public static readonly DependencyProperty ParentWindowProperty = _parentWindowPropertyKey.DependencyProperty;

        static DialogHosts()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DialogHosts),
                new FrameworkPropertyMetadata(typeof(DialogHosts)));
        }

        public CrystalWindow? ParentWindow
        {
            get => (CrystalWindow?)GetValue(ParentWindowProperty);
            internal set => SetValue(_parentWindowPropertyKey, value);
        }

        /// <summary>
        /// Находит вложенный <see cref="DialogHost"/> по его <c>Identifier</c>.
        /// </summary>
        public DialogHost? FindByIdentifier(object? identifier)
        {
            if (identifier is null)
                return null;

            var count = Items.Count;
            for (var i = 0; i < count; i++)
            {
                var host = ItemContainerGenerator.ContainerFromIndex(i) as DialogHost
                           ?? Items[i] as DialogHost;

                if (host is not null && Equals(host.Identifier, identifier))
                    return host;
            }

            return null;
        }

        protected override bool IsItemItsOwnContainerOverride(object item) => item is DialogHost;

        protected override DependencyObject GetContainerForItemOverride() => new DialogHost();

        protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
        {
            base.PrepareContainerForItemOverride(element, item);

            if (element is DialogHost dialogHost &&
                DependencyPropertyHelper.GetValueSource(dialogHost, DialogHost.CornerRadiusProperty).BaseValueSource == BaseValueSource.Default)
            {
                BindingOperations.SetBinding(dialogHost, DialogHost.CornerRadiusProperty, new Binding
                {
                    Path = new PropertyPath("ParentWindow.UniformCornerRadius"),
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DialogHosts), 1),
                    Converter = DoubleToCornerRadiusConverter.Instance,
                    Mode = BindingMode.OneWay
                });
            }
        }

        protected override void ClearContainerForItemOverride(DependencyObject element, object item)
        {
            if (element is DialogHost dialogHost &&
                BindingOperations.IsDataBound(dialogHost, DialogHost.CornerRadiusProperty))
            {
                BindingOperations.ClearBinding(dialogHost, DialogHost.CornerRadiusProperty);
            }

            base.ClearContainerForItemOverride(element, item);
        }

        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);

            if (LogicalTreeHelper.GetParent(this) is not CrystalWindow)
                ParentWindow = Window.GetWindow(this) as CrystalWindow;
        }
    }
}