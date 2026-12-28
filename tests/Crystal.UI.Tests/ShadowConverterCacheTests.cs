using System.Windows.Media;
using System.Windows.Media.Effects;
using Crystal.UI.Converters;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Bounded clone cache facts (round-14 F14-ARCH-07): the value-keyed clone cache caps
/// at 64 entries FIFO, mirroring the shadow-mask cache bound.
/// </summary>
public class ShadowConverterCacheTests
{
    private static DropShadowEffect Effect(double blurRadius) => new()
    {
        BlurRadius = blurRadius,
        ShadowDepth = 1,
        Direction = 270,
        Opacity = 0.4,
        Color = Colors.Black,
    };

    [Fact]
    public void Clone_cache_is_bounded_and_evicts_oldest_first()
    {
        var first = Effect(0.5);
        var clonedFirst = ShadowConverter.GetOrCreateClone(first);
        Assert.Equal(first.BlurRadius, clonedFirst.BlurRadius);

        for (var i = 1; i <= 80; i++)
        {
            _ = ShadowConverter.GetOrCreateClone(Effect(i + 0.5));
        }

        Assert.True(ShadowConverter.CachedCloneCount <= 64, $"clone cache grew to {ShadowConverter.CachedCloneCount} entries");

        // The evicted first entry clones correctly again (a fresh frozen instance).
        var recloned = ShadowConverter.GetOrCreateClone(first);
        Assert.Equal(first.BlurRadius, recloned.BlurRadius);
        Assert.NotSame(clonedFirst, recloned);
    }

    /// <summary>Round-19 F19-PERF-05: mask sizes are quantized to whole device pixels, so
    /// sub-pixel drag frames (100.2 vs 100.4) share one cached brush while a size rounding
    /// to a different pixel (100.6) builds its own.</summary>
    [Fact]
    public void Mask_cache_quantizes_sizes_to_device_pixels()
    {
        StaRunner.Run(() =>
        {
            ShadowOpacityMaskConverter.ClearMaskCache();
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            var first = ShadowOpacityMaskConverter.Instance.Convert(
                new object[] { 100.2, 50.2, Crystal.UI.Controls.Elevation.Medium }, typeof(System.Windows.Media.Brush), new object(), culture);
            var sameBucket = ShadowOpacityMaskConverter.Instance.Convert(
                new object[] { 100.4, 50.4, Crystal.UI.Controls.Elevation.Medium }, typeof(System.Windows.Media.Brush), new object(), culture);
            Assert.Same(first, sameBucket);

            var otherBucket = ShadowOpacityMaskConverter.Instance.Convert(
                new object[] { 100.6, 50.2, Crystal.UI.Controls.Elevation.Medium }, typeof(System.Windows.Media.Brush), new object(), culture);
            Assert.NotSame(first, otherBucket);
        });
    }
}
