using Crystal.UI.Tests.Visual;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// The golden height-drift alignment search is allowlisted to the cases with observed
/// runner-image drift (round-14 F14-QA-02): TreeView demo pages may align within
/// HeightDrift, every other case compares strictly even when heights differ, and
/// equal-height renders always compare strictly.
/// </summary>
public class VisualBaselineDriftTests
{
    private static byte[] RowRamp(int rows, int shift)
    {
        const int width = 2;
        var pixels = new byte[rows * width * 4];
        for (var row = 0; row < rows; row++)
        {
            var sourceRow = row - shift;
            var value = sourceRow < 0 ? (byte)0 : (byte)((sourceRow + 1) * 16);
            for (var i = 0; i < width * 4; i++)
            {
                pixels[(row * width * 4) + i] = value;
            }
        }

        return pixels;
    }

    [Fact]
    public void Drift_search_is_allowlisted_to_treeview_cases()
    {
        var expected = RowRamp(20, 0);
        var actual = RowRamp(19, 1);

        Assert.True(VisualBaseline.HeightDriftAllowedFor("treeview"));
        Assert.False(VisualBaseline.HeightDriftAllowedFor("button"));
        Assert.False(VisualBaseline.HeightDriftAllowedFor("treeview2"));

        var allowed = VisualBaseline.CompareFor("treeview", expected, 2, 20, actual, 19);
        Assert.Equal(0, allowed.DiffPixels);

        var denied = VisualBaseline.CompareFor("button", expected, 2, 20, actual, 19);
        Assert.True(denied.DiffPixels > 0, $"expected a strict mismatch, got {denied.DiffPixels} ({denied.Alignment})");
    }

    [Fact]
    public void Equal_heights_compare_strictly_even_for_allowlisted_cases()
    {
        var expected = RowRamp(20, 0);
        var actual = RowRamp(20, 1);

        var result = VisualBaseline.CompareFor("treeview", expected, 2, 20, actual, 20);
        Assert.True(result.DiffPixels > 0);
        Assert.Contains("strict", result.Alignment);
    }

    [Fact]
    public void Non_treeview_trailing_rows_beyond_the_shared_area_count_as_differing()
    {
        // Round-15 F15-QA-01: the strict path used to trim both images to the shared area, so a
        // change confined to the trailing rows of the taller image was never compared. The
        // trailing row now counts as differing pixels (width 2 x 1 row).
        var expected = RowRamp(20, 0);
        var actual = RowRamp(19, 0);

        var result = VisualBaseline.CompareFor("button", expected, 2, 20, actual, 19);
        Assert.Equal(2, result.DiffPixels);
        Assert.Equal(38, result.ComparedPixels);
    }

    [Fact]
    public void Treeview_drift_crop_excludes_only_the_observed_delta()
    {
        // Round-15 F15-QA-01: the trailing-crop candidate used to exclude a fixed bottom 32 rows
        // even for a 1px drift, so a change at row 35 of a 40-row page passed whenever the top
        // crop matched. The exclusion is now the observed delta (1 row), so row 35 is compared.
        var expected = RowRampDistinct(40);
        var actual = RowRampDistinct(41);
        for (var i = 0; i < 8; i++)
            actual[(35 * 8) + i] = (byte)(actual[(35 * 8) + i] + 16);

        var result = VisualBaseline.CompareFor("treeview", expected, 2, 40, actual, 41);
        Assert.True(result.DiffPixels > 0, $"expected the changed row 35 to be examined, got {result.DiffPixels} ({result.Alignment})");
    }

    private static byte[] RowRampDistinct(int rows)
    {
        const int width = 2;
        var pixels = new byte[rows * width * 4];
        for (var row = 0; row < rows; row++)
        {
            var value = (byte)(row * 53);
            for (var i = 0; i < width * 4; i++)
            {
                pixels[(row * width * 4) + i] = value;
            }
        }

        return pixels;
    }
}
