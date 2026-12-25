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
}
