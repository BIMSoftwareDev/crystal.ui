using System.Windows;
using System.Windows.Markup;

namespace Crystal.UI.Theming
{
    /// <summary>
    /// Позволяет выбирать кисть базовой палитры напрямую в XAML с поддержкой динамической смены темы:
    /// Background="{theming:PaletteBrush Blue, Shade=5}"
    /// Foreground="{theming:PaletteBrush Neutral, Shade=11}"
    /// </summary>
    [MarkupExtensionReturnType(typeof(object))]
    public sealed class PaletteBrushExtension : MarkupExtension
    {
        public PaletteBrushExtension()
        { }

        public PaletteBrushExtension(CrystalPaletteColor color)
        {
            Color = color;
        }

        public PaletteBrushExtension(CrystalPaletteColor color, int shade)
        {
            Color = color;
            Shade = shade;
        }

        [ConstructorArgument("color")]
        public CrystalPaletteColor Color { get; set; } = CrystalPaletteColor.Blue;

        [ConstructorArgument("shade")]
        public int Shade { get; set; } = 5;

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var key = CrystalThemeKeys.PaletteBrushes.Get(Color, Shade);
            var dynamicResource = new DynamicResourceExtension(key);
            return dynamicResource.ProvideValue(serviceProvider);
        }
    }

    /// <summary>
    /// Позволяет выбирать кисть из Display-палитры напрямую в XAML с поддержкой динамической смены темы:
    /// Background="{theming:DisplayPaletteBrush Coral, Shade=4}"
    /// </summary>
    [MarkupExtensionReturnType(typeof(object))]
    public sealed class DisplayPaletteBrushExtension : MarkupExtension
    {
        public DisplayPaletteBrushExtension()
        { }

        public DisplayPaletteBrushExtension(CrystalDisplayPaletteColor color)
        {
            Color = color;
        }

        public DisplayPaletteBrushExtension(CrystalDisplayPaletteColor color, int shade)
        {
            Color = color;
            Shade = shade;
        }

        [ConstructorArgument("color")]
        public CrystalDisplayPaletteColor Color { get; set; } = CrystalDisplayPaletteColor.Blue;

        [ConstructorArgument("shade")]
        public int Shade { get; set; } = 5;

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var key = CrystalThemeKeys.PaletteBrushes.GetDisplay(Color, Shade);
            var dynamicResource = new DynamicResourceExtension(key);
            return dynamicResource.ProvideValue(serviceProvider);
        }
    }
}