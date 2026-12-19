using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Crystal.UI.Converters;

namespace Crystal.UI.Controls
{
    /// <summary>Container of the <c>DialogHost</c> elements of a window; it forwards the corner radius of the window to the dialogs it holds.</summary>
    public sealed class DialogHosts : ItemsControl
    {
        private static readonly DependencyPropertyKey _parentWindowPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(ParentWindow),
                typeof(CrystalWindow),
                typeof(DialogHosts),
                new PropertyMetadata(null));

        /// <summary>Identifies the read-only <c>ParentWindow</c> dependency property.</summary>
        public static readonly DependencyProperty ParentWindowProperty = _parentWindowPropertyKey.DependencyProperty;

        static DialogHosts()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(DialogHosts),
                new FrameworkPropertyMetadata(typeof(DialogHosts)));
        }

        /// <summary>Window that owns this set of dialog hosts, resolved from the visual tree when the control is attached.</summary>
        public CrystalWindow? ParentWindow
        {
            get => (CrystalWindow?)GetValue(ParentWindowProperty);
            internal set => SetValue(_parentWindowPropertyKey, value);
        }

        /// <summary>
        /// Finds a nested <see cref="DialogHost"/> by its <c>Identifier</c>.
        /// </summary>
        /// <param name="identifier">The identifier of the dialog host to find.</param>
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

        /// <summary>Returns <c>true</c> when the item of the collection is already a <c>DialogHost</c> container.</summary>
        /// <param name="item">The item of the collection to test.</param>
        protected override bool IsItemItsOwnContainerOverride(object item) => item is DialogHost;

        /// <summary>Creates the <c>DialogHost</c> container for an item of the collection.</summary>
        protected override DependencyObject GetContainerForItemOverride() => new DialogHost();

        /// <summary>Binds the corner radius of a dialog host to the uniform corner radius of the parent window, unless the item sets its own.</summary>
        /// <param name="element">The container created for the item.</param>
        /// <param name="item">The item of the collection that the container shows.</param>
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

        /// <summary>Removes the corner radius binding that was added to a dialog host container.</summary>
        /// <param name="element">The container that is being cleared.</param>
        /// <param name="item">The item of the collection that the container showed.</param>
        protected override void ClearContainerForItemOverride(DependencyObject element, object item)
        {
            if (element is DialogHost dialogHost &&
                BindingOperations.IsDataBound(dialogHost, DialogHost.CornerRadiusProperty))
            {
                BindingOperations.ClearBinding(dialogHost, DialogHost.CornerRadiusProperty);
            }

            base.ClearContainerForItemOverride(element, item);
        }

        /// <summary>Resolves the parent window from the visual tree when the control is moved to another parent.</summary>
        /// <param name="oldParent">The previous visual parent of the control.</param>
        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);

            if (LogicalTreeHelper.GetParent(this) is not CrystalWindow)
                ParentWindow = Window.GetWindow(this) as CrystalWindow;
        }
    }
}