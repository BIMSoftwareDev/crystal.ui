using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Controls
{
    public sealed class PropertyChangeNotifier : DependencyObject, IDisposable
    {
        private readonly WeakReference _propertySource;

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(object), typeof(PropertyChangeNotifier), new FrameworkPropertyMetadata(null, OnPropertyChanged));
        public bool RaiseValueChanged { get; set; } = true;

        public event EventHandler? ValueChanged;

        public PropertyChangeNotifier(DependencyObject propertySource, string path) : this(propertySource, new PropertyPath(path))
        { }

        public PropertyChangeNotifier(DependencyObject propertySource, DependencyProperty property) : this(propertySource, new PropertyPath(property))
        { }

        public PropertyChangeNotifier(DependencyObject propertySource, PropertyPath property)
        {
            if (propertySource == null)
                throw new ArgumentNullException(nameof(propertySource));

            if (property == null)
                throw new ArgumentNullException(nameof(property));

            _propertySource = new WeakReference(propertySource);
            BindingOperations.SetBinding(this, ValueProperty, new Binding()
            {
                Path = property,
                Mode = BindingMode.OneWay,
                Source = propertySource
            });
        }

        public DependencyObject? PropertySource
        {
            get
            {
                try
                {
                    return _propertySource.IsAlive ? _propertySource.Target as DependencyObject : null;
                }
                catch
                {
                    return null;
                }
            }
        }

        [Description("Returns/sets the value of the property")]
        [Category("Behavior")]
        [Bindable(true)]
        public object Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public void Dispose() => BindingOperations.ClearBinding(this, ValueProperty);

        private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var propertyChangeNotifier = (PropertyChangeNotifier)d;
            if (!propertyChangeNotifier.RaiseValueChanged)
            {
                return;
            }

            propertyChangeNotifier.ValueChanged?.Invoke(propertyChangeNotifier.PropertySource, EventArgs.Empty);
        }
    }
}