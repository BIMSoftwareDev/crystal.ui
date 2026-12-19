using System.Windows;
using System.Windows.Markup;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Lets you pick a base palette brush directly in XAML with dynamic theme switching support:
    /// Background="{theming:PaletteBrush Blue, Shade=5}"
    /// Foreground="{theming:PaletteBrush Neutral, Shade=11}"
    /// </summary>
    [MarkupExtensionReturnType(typeof(object))]
    public sealed class PaletteBrushExtension : MarkupExtension
    {
        /// <summary>Initializes a new instance of the <c>PaletteBrushExtension</c> class with the default blue palette color.</summary>
        public PaletteBrushExtension()
        { }

        /// <summary>Initializes a new instance of the <c>PaletteBrushExtension</c> class for the given palette color.</summary>
        /// <param name="color">The palette color the brush is taken from.</param>
        public PaletteBrushExtension(CrystalPaletteColor color)
        {
            Color = color;
        }

        /// <summary>Initializes a new instance of the <c>PaletteBrushExtension</c> class for the given palette color and shade.</summary>
        /// <param name="color">The palette color the brush is taken from.</param>
        /// <param name="shade">The shade of the color, from 0 to 9 (0 to 13 for <c>Neutral</c>).</param>
        public PaletteBrushExtension(CrystalPaletteColor color, int shade)
        {
            Color = color;
            Shade = shade;
        }

        /// <summary>Palette color the brush is taken from; defaults to <c>Blue</c>.</summary>
        [ConstructorArgument("color")]
        public CrystalPaletteColor Color { get; set; } = CrystalPaletteColor.Blue;

        /// <summary>Shade of the palette color: 0..9 for every color, 0..13 for <c>Neutral</c>; defaults to 5.</summary>
        [ConstructorArgument("shade")]
        public int Shade { get; set; } = 5;

        /// <summary>Returns a dynamic resource reference to the theme brush of the chosen palette color and shade.</summary>
        /// <param name="serviceProvider">The service provider of the markup extension usage.</param>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var key = CrystalThemeKeys.PaletteBrushes.Get(Color, Shade);
            var dynamicResource = new DynamicResourceExtension(key);
            return dynamicResource.ProvideValue(serviceProvider);
        }
    }

    /// <summary>
    /// Lets you pick a brush from the Display palette directly in XAML with dynamic theme switching support:
    /// Background="{theming:DisplayPaletteBrush Coral, Shade=4}"
    /// </summary>
    [MarkupExtensionReturnType(typeof(object))]
    public sealed class DisplayPaletteBrushExtension : MarkupExtension
    {
        /// <summary>Initializes a new instance of the <c>DisplayPaletteBrushExtension</c> class with the default blue palette color.</summary>
        public DisplayPaletteBrushExtension()
        { }

        /// <summary>Initializes a new instance of the <c>DisplayPaletteBrushExtension</c> class for the given display palette color.</summary>
        /// <param name="color">The display palette color the brush is taken from.</param>
        public DisplayPaletteBrushExtension(CrystalDisplayPaletteColor color)
        {
            Color = color;
        }

        /// <summary>Initializes a new instance of the <c>DisplayPaletteBrushExtension</c> class for the given display palette color and shade.</summary>
        /// <param name="color">The display palette color the brush is taken from.</param>
        /// <param name="shade">The shade of the color, from 0 to 9.</param>
        public DisplayPaletteBrushExtension(CrystalDisplayPaletteColor color, int shade)
        {
            Color = color;
            Shade = shade;
        }

        /// <summary>Display palette color the brush is taken from; defaults to <c>Blue</c>.</summary>
        [ConstructorArgument("color")]
        public CrystalDisplayPaletteColor Color { get; set; } = CrystalDisplayPaletteColor.Blue;

        /// <summary>Shade of the display palette color (0..9); defaults to 5.</summary>
        [ConstructorArgument("shade")]
        public int Shade { get; set; } = 5;

        /// <summary>Returns a dynamic resource reference to the theme brush of the chosen display palette color and shade.</summary>
        /// <param name="serviceProvider">The service provider of the markup extension usage.</param>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var key = CrystalThemeKeys.PaletteBrushes.GetDisplay(Color, Shade);
            var dynamicResource = new DynamicResourceExtension(key);
            return dynamicResource.ProvideValue(serviceProvider);
        }
    }
}