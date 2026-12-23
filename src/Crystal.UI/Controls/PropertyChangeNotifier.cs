using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace Crystal.UI.Controls
{
    /// <summary>Watches one property of another object through a one-way binding and raises <c>ValueChanged</c> when it changes.</summary>
    public sealed class PropertyChangeNotifier : DependencyObject, IDisposable
    {
        private readonly WeakReference _propertySource;

        /// <summary>Identifies the <c>Value</c> dependency property that carries the watched value.</summary>
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(object), typeof(PropertyChangeNotifier), new FrameworkPropertyMetadata(null, OnPropertyChanged));
        /// <summary>Gets or sets a value indicating whether a change of the watched value raises <c>ValueChanged</c>; <c>true</c> by default.</summary>
        public bool RaiseValueChanged { get; set; } = true;

        /// <summary>Occurs when the watched value changes; the sender is the watched object while it is still alive.</summary>
        public event EventHandler? ValueChanged;

        /// <summary>Initializes a new instance of the <c>PropertyChangeNotifier</c> class for the property found at the given path.</summary>
        /// <param name="propertySource">The object that exposes the watched property.</param>
        /// <param name="path">The path of the property to watch.</param>
        public PropertyChangeNotifier(DependencyObject propertySource, string path) : this(propertySource, new PropertyPath(path))
        { }

        /// <summary>Initializes a new instance of the <c>PropertyChangeNotifier</c> class that watches the given dependency property.</summary>
        /// <param name="propertySource">The object that exposes the watched property.</param>
        /// <param name="property">The dependency property to watch.</param>
        public PropertyChangeNotifier(DependencyObject propertySource, DependencyProperty property) : this(propertySource, new PropertyPath(property))
        { }

        /// <summary>
        /// Initializes a new instance of the <c>PropertyChangeNotifier</c> class and binds it to the given property
        /// path of the source object, which is held weakly.
        /// </summary>
        /// <param name="propertySource">The object that exposes the watched property.</param>
        /// <param name="property">The path of the property to watch.</param>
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

        /// <summary>Gets the watched object, or <c>null</c> once it has been collected.</summary>
        public DependencyObject? PropertySource
        {
            get
            {
                try
                {
                    return _propertySource.IsAlive ? _propertySource.Target as DependencyObject : null;
                }
                catch (InvalidOperationException)
                {
                    // The weak source died between IsAlive and Target: treat as collected (F7-ARCH-09).
                    return null;
                }
            }
        }

        /// <summary>Gets or sets the current value of the watched property.</summary>
        [Description("Returns/sets the value of the property")]
        [Category("Behavior")]
        [Bindable(true)]
        public object Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>Clears the binding that watches the property.</summary>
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