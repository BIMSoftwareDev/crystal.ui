using Crystal.UI.Theming;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

namespace Crystal.UI.Demo.ViewModels
{
    public sealed class PaletteSwatchItem : BindableBase
    {
        private Brush _brush = Brushes.Transparent;
        private Brush _labelBrush = Brushes.Black;
        private string _hex = string.Empty;

        public string Key { get; init; } = string.Empty;
        public int Shade { get; init; }

        public Brush Brush
        {
            get => _brush;
            set => SetProperty(ref _brush, value);
        }

        public Brush LabelBrush
        {
            get => _labelBrush;
            set => SetProperty(ref _labelBrush, value);
        }

        public string Hex
        {
            get => _hex;
            set => SetProperty(ref _hex, value);
        }
    }

    public sealed class PaletteScaleGroup
    {
        public string Name { get; init; } = string.Empty;
        public IReadOnlyList<PaletteSwatchItem> Swatches { get; init; } = [];
    }

    public class ColorsViewModel : BindableBase
    {
        private string? _copiedToken;

        public ColorsViewModel()
        {
            BaseScales = BuildBaseScales();
            DisplayScales = BuildDisplayScales();

            CopyKeyCommand = new DelegateCommand<string>(CopyKey);

            ThemeManager.ThemeChanged += OnThemeChanged;
            RefreshSwatches();
        }

        public string? CopiedToken
        {
            get => _copiedToken;
            private set => SetProperty(ref _copiedToken, value);
        }

        public IReadOnlyList<PaletteScaleGroup> BaseScales { get; }
        public IReadOnlyList<PaletteScaleGroup> DisplayScales { get; }

        public DelegateCommand<string> CopyKeyCommand { get; }

        private void OnThemeChanged(object? sender, CrystalThemeChangedEventArgs e)
            => RefreshSwatches();

        private void CopyKey(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return;

            // Round-21 F21-UXW-06: a locked clipboard reports failure instead of throwing.
            try
            {
                Clipboard.SetText(token);
            }
            catch
            {
                CopiedToken = "Copy failed — the clipboard is unavailable right now.";
                return;
            }

            CopiedToken = token;
        }

        private void RefreshSwatches()
        {
            UpdateGroups(BaseScales);
            UpdateGroups(DisplayScales);
        }

        private static void UpdateGroups(IReadOnlyList<PaletteScaleGroup> groups)
        {
            var app = Application.Current;
            if (app is null)
                return;

            foreach (var group in groups)
            {
                foreach (var swatch in group.Swatches)
                {
                    if (app.TryFindResource(swatch.Key) is SolidColorBrush solidBrush)
                    {
                        swatch.Brush = solidBrush;
                        var c = solidBrush.Color;
                        swatch.Hex = $"#{c.R:X2}{c.G:X2}{c.B:X2}";

                        var luminance = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;
                        swatch.LabelBrush = luminance > 0.56 ? Brushes.Black : Brushes.White;
                    }
                }
            }
        }

        private static IReadOnlyList<PaletteScaleGroup> BuildBaseScales()
        {
            var list = new List<PaletteScaleGroup>();
            foreach (var color in Enum.GetValues<CrystalPaletteColor>())
            {
                var maxShade = color == CrystalPaletteColor.Neutral ? 13 : 9;
                var swatches = new List<PaletteSwatchItem>(maxShade + 1);

                for (var shade = 0; shade <= maxShade; shade++)
                {
                    swatches.Add(new PaletteSwatchItem
                    {
                        Shade = shade,
                        Key = CrystalThemeKeys.PaletteBrushes.Get(color, shade)
                    });
                }

                list.Add(new PaletteScaleGroup
                {
                    Name = color.ToString(),
                    Swatches = new ReadOnlyCollection<PaletteSwatchItem>(swatches)
                });
            }

            return list;
        }

        private static IReadOnlyList<PaletteScaleGroup> BuildDisplayScales()
        {
            var list = new List<PaletteScaleGroup>();
            foreach (var color in Enum.GetValues<CrystalDisplayPaletteColor>())
            {
                var swatches = new List<PaletteSwatchItem>(10);
                for (var shade = 0; shade <= 9; shade++)
                {
                    swatches.Add(new PaletteSwatchItem
                    {
                        Shade = shade,
                        Key = CrystalThemeKeys.PaletteBrushes.GetDisplay(color, shade)
                    });
                }

                list.Add(new PaletteScaleGroup
                {
                    Name = color.ToString(),
                    Swatches = new ReadOnlyCollection<PaletteSwatchItem>(swatches)
                });
            }

            return list;
        }
    }
}