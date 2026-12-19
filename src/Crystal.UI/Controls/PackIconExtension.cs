using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    /// <summary>
    /// Markup extension that creates a <c>PackIcon</c> in XAML from an icon kind and optional size,
    /// foreground brush, flip, rotation and spin settings.
    /// </summary>
    [MarkupExtensionReturnType(typeof(PackIcon))]
    public class PackIconExtension : MarkupExtension
    {
        /// <summary>Gets or sets the kind of icon to show.</summary>
        [ConstructorArgument("kind")]
        public PackIconKind Kind { get; set; }

        /// <summary>Gets or sets the size of the icon in device-independent units; the inherited default size is used when not set.</summary>
        [ConstructorArgument("size")]
        public double? Size { get; set; }

        /// <summary>Gets or sets the brush that paints the icon geometry.</summary>
        public Brush? Foreground { get; set; }

        /// <summary>Gets or sets the flip applied to the icon geometry. Default is <c>PackIconFlipOrientation.None</c>.</summary>
        public PackIconFlipOrientation Flip { get; set; } = PackIconFlipOrientation.None;

        /// <summary>Gets or sets the rotation of the icon in degrees.</summary>
        public double Rotation { get; set; }

        /// <summary>Gets or sets whether the icon spins continuously.</summary>
        public bool Spin { get; set; }

        /// <summary>Gets or sets the duration of one full spin in seconds.</summary>
        public double? SpinDuration { get; set; }

        /// <summary>Gets or sets the margin around the icon.</summary>
        public Thickness? Margin { get; set; }

        /// <summary>Initializes a new instance of the <c>PackIconExtension</c> class.</summary>
        public PackIconExtension()
        {
        }

        /// <summary>Initializes a new instance of the <c>PackIconExtension</c> class for the given icon kind.</summary>
        /// <param name="kind">The icon kind of the icon to create.</param>
        public PackIconExtension(PackIconKind kind)
        {
            Kind = kind;
        }

        /// <summary>Initializes a new instance of the <c>PackIconExtension</c> class for the given icon kind and size.</summary>
        /// <param name="kind">The icon kind of the icon to create.</param>
        /// <param name="size">The size of the icon to create.</param>
        public PackIconExtension(PackIconKind kind, double size)
        {
            Kind = kind;
            Size = size;
        }

        /// <summary>Creates the <c>PackIcon</c> element with the values that were set on the extension.</summary>
        /// <param name="serviceProvider">The service provider of the markup extension.</param>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var result = new PackIcon { Kind = Kind };

            if (Size.HasValue)
                result.Size = Size.Value;

            if (Foreground is not null)
                result.Foreground = Foreground;

            if (Flip != PackIconFlipOrientation.None)
                result.Flip = Flip;

            if (Math.Abs(Rotation) > 0.0001)
                result.Rotation = Rotation;

            if (Spin)
                result.Spin = true;

            if (SpinDuration.HasValue)
                result.SpinDuration = SpinDuration.Value;

            if (Margin.HasValue)
                result.Margin = Margin.Value;

            return result;
        }
    }

    /// <summary>
    /// Returns a frozen <see cref="ImageSource"/> from <see cref="PackIconKind"/> (for example, for <c>Window.Icon</c>).
    /// </summary>
    [MarkupExtensionReturnType(typeof(ImageSource))]
    public class PackIconImageExtension : MarkupExtension
    {
        /// <summary>Gets or sets the kind of icon to render as an image.</summary>
        [ConstructorArgument("kind")]
        public PackIconKind Kind { get; set; }

        /// <summary>Gets or sets the brush that paints the icon geometry.</summary>
        public Brush? Brush { get; set; }

        /// <summary>Gets or sets the padding around the icon as a fraction of its size. Default is <c>0.08</c>.</summary>
        public double PaddingRatio { get; set; } = 0.08;

        /// <summary>Initializes a new instance of the <c>PackIconImageExtension</c> class.</summary>
        public PackIconImageExtension()
        {
        }

        /// <summary>Initializes a new instance of the <c>PackIconImageExtension</c> class for the given icon kind.</summary>
        /// <param name="kind">The icon kind of the icon to create.</param>
        public PackIconImageExtension(PackIconKind kind)
        {
            Kind = kind;
        }

        /// <summary>Returns the frozen image source of the icon.</summary>
        /// <param name="serviceProvider">The service provider of the markup extension.</param>
        public override object? ProvideValue(IServiceProvider serviceProvider)
            => Kind.ToImageSource(Brush, PaddingRatio);
    }
}