using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;

namespace Crystal.UI.Controls
{
    [MarkupExtensionReturnType(typeof(PackIcon))]
    public class PackIconExtension : MarkupExtension
    {
        [ConstructorArgument("kind")]
        public PackIconKind Kind { get; set; }

        [ConstructorArgument("size")]
        public double? Size { get; set; }

        public Brush? Foreground { get; set; }

        public PackIconFlipOrientation Flip { get; set; } = PackIconFlipOrientation.None;

        public double Rotation { get; set; }

        public bool Spin { get; set; }

        public double? SpinDuration { get; set; }

        public Thickness? Margin { get; set; }

        public PackIconExtension()
        {
        }

        public PackIconExtension(PackIconKind kind)
        {
            Kind = kind;
        }

        public PackIconExtension(PackIconKind kind, double size)
        {
            Kind = kind;
            Size = size;
        }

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
    /// Возвращает замороженный <see cref="ImageSource"/> из <see cref="PackIconKind"/> (например, для <c>Window.Icon</c>).
    /// </summary>
    [MarkupExtensionReturnType(typeof(ImageSource))]
    public class PackIconImageExtension : MarkupExtension
    {
        [ConstructorArgument("kind")]
        public PackIconKind Kind { get; set; }

        public Brush? Brush { get; set; }

        public double PaddingRatio { get; set; } = 0.08;

        public PackIconImageExtension()
        {
        }

        public PackIconImageExtension(PackIconKind kind)
        {
            Kind = kind;
        }

        public override object? ProvideValue(IServiceProvider serviceProvider)
            => Kind.ToImageSource(Brush, PaddingRatio);
    }
}