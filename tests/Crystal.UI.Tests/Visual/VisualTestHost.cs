using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Crystal.UI.Theming;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Offscreen rendering of a WPF element to PNG via <see cref="RenderTargetBitmap"/> and
/// a pixel-by-pixel comparison of the bitmaps. No windows and no visible screen — works in CI.
/// </summary>
internal static class VisualTestHost
{
    /// <summary>
    /// Puts the theme into Application.Resources — like App.xaml of the demo application.
    /// Otherwise WPF does not enable implicit style lookup, and a control (Tag, for example) looks
    /// for a ThemeStyle by DefaultStyleKey in Themes/Generic.xaml, where the Style sets
    /// OverridesDefaultStyle — which is forbidden for a theme style.
    /// </summary>
    public static void UseTheme(CrystalTheme theme)
    {
        var app = Application.Current
            ?? throw new InvalidOperationException("Application.Current is null: run through StaRunner.Run.");

        app.Resources.MergedDictionaries.Clear();
        app.Resources.MergedDictionaries.Add(theme);
    }

    /// <summary>Allowed fraction of differing pixels relative to the total.</summary>
    public const double AllowedDiffFraction = 0.001;

    /// <summary>Channel threshold below which a difference counts as anti-aliasing noise.</summary>
    public const int ChannelNoiseThreshold = 4;

    /// <summary>
    /// Mean per-pixel maximum channel deviation cap (round-20 F20-QA-02): the diff-pixel
    /// fraction alone lets a global tint shift at or below <see cref="ChannelNoiseThreshold"/>
    /// (or a broad-area recolor) pass everywhere, so the mean deviation is gated too.
    /// Calibrated 2026-12-28 from CI actuals: the worst observed golden mean was 0.083
    /// (net48 scenes against the net8 baselines); 0.5 keeps a wide margin over runner
    /// anti-aliasing variance while a uniform delta-4 tint (mean 4.0) fails loudly.
    /// </summary>
    public const double MaxMeanDelta = 0.5;

    /// <summary>Per-pixel maximum channel deviation above which a pixel counts as high-delta.</summary>
    public const int HighDeltaThreshold = 64;

    /// <summary>
    /// Allowed fraction of high-delta pixels (round-20 F20-QA-02). Calibrated 2026-12-28
    /// from CI actuals over every committed golden: worst observed fractions were 0.00072
    /// (net8 views/samples) and 0.00059 (net48 scenes); 0.001 keeps roughly a third of
    /// headroom over runner variance while a small control recolored outright trips it.
    /// </summary>
    public const double HighDeltaFraction = 0.001;

    public static BitmapSource Render(FrameworkElement root, int dpi)
    {
        var scale = dpi / 96.0;
        var pixelWidth = Math.Max(1, (int)Math.Round(root.Width * scale));
        var pixelHeight = Math.Max(1, (int)Math.Round(root.Height * scale));

        root.Measure(new Size(root.Width, root.Height));
        root.Arrange(new Rect(0, 0, root.Width, root.Height));
        root.UpdateLayout();

        var bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi, dpi, PixelFormats.Pbgra32);
        bitmap.Render(root);
        bitmap.Freeze();
        return bitmap;
    }

    public static byte[] EncodePng(BitmapSource bitmap)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var ms = new MemoryStream();
        encoder.Save(ms);
        return ms.ToArray();
    }

    public static (int Width, int Height, byte[] Pixels) DecodePng(byte[] png)
    {
        using var ms = new MemoryStream(png);
        var decoder = new PngBitmapDecoder(ms, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        BitmapSource frame = decoder.Frames[0];
        if (frame.Format != PixelFormats.Bgra32)
            frame = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);

        var width = frame.PixelWidth;
        var height = frame.PixelHeight;
        var pixels = new byte[width * height * 4];
        frame.CopyPixels(pixels, width * 4, 0);
        return (width, height, pixels);
    }

    /// <summary>
    /// Returns the number of pixels whose maximum channel deviation is greater than
    /// <see cref="ChannelNoiseThreshold"/>, and the maximum observed deviation.
    /// Returns -1 when the sizes differ.
    /// </summary>
    public static (long DiffPixels, int MaxDelta) Compare(byte[] a, int aw, int ah, byte[] b, int bw, int bh)
    {
        var detailed = CompareDetailed(a, aw, ah, b, bw, bh);
        return (detailed.DiffPixels, detailed.MaxDelta);
    }

    /// <summary>
    /// Compare with delta-magnitude statistics (round-20 F20-QA-02): the diff-pixel count
    /// at <see cref="ChannelNoiseThreshold"/>, the maximum channel deviation, the mean
    /// per-pixel maximum channel deviation, and the count of pixels deviating by more
    /// than <see cref="HighDeltaThreshold"/>. Returns (-1, 255, 255, 0) when sizes differ.
    /// </summary>
    public static (long DiffPixels, int MaxDelta, double MeanDelta, long HighDeltaPixels) CompareDetailed(
        byte[] a, int aw, int ah, byte[] b, int bw, int bh)
    {
        if (aw != bw || ah != bh)
            return (-1, 255, 255.0, 0);

        long diff = 0;
        long high = 0;
        long deltaSum = 0;
        var max = 0;

        for (var i = 0; i < a.Length; i += 4)
        {
            var d0 = Math.Abs(a[i] - b[i]);
            var d1 = Math.Abs(a[i + 1] - b[i + 1]);
            var d2 = Math.Abs(a[i + 2] - b[i + 2]);
            var d3 = Math.Abs(a[i + 3] - b[i + 3]);
            var d = Math.Max(Math.Max(d0, d1), Math.Max(d2, d3));

            if (d > max)
                max = d;
            if (d > ChannelNoiseThreshold)
                diff++;
            if (d > HighDeltaThreshold)
                high++;
            deltaSum += d;
        }

        var pixels = (long)aw * ah;
        var mean = pixels > 0 ? (double)deltaSum / pixels : 0.0;
        return (diff, max, mean, high);
    }
}
