using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

        Assert.True(VisualBaseline.HeightDriftAllowedFor("views/treeview"));
        Assert.True(VisualBaseline.HeightDriftAllowedFor("views-dark/treeview"));
        Assert.True(VisualBaseline.HeightDriftAllowedFor("net10/views/treeview"));
        Assert.True(VisualBaseline.HeightDriftAllowedFor("net10/views-dark/treeview"));
        Assert.Equal(10, VisualBaseline.DriftAllowanceFor("views/treeview"));
        Assert.Equal(0, VisualBaseline.DriftAllowanceFor("views/button"));
        Assert.False(VisualBaseline.HeightDriftAllowedFor("treeview"));
        Assert.False(VisualBaseline.HeightDriftAllowedFor("scenes/treeview"));
        Assert.False(VisualBaseline.HeightDriftAllowedFor("views/button"));
        Assert.False(VisualBaseline.HeightDriftAllowedFor("treeview2"));

        var allowed = VisualBaseline.CompareFor("views/treeview", expected, 2, 20, actual, 19);
        Assert.Equal(0, allowed.DiffPixels);

        var denied = VisualBaseline.CompareFor("views/button", expected, 2, 20, actual, 19);
        Assert.True(denied.DiffPixels > 0, $"expected a strict mismatch, got {denied.DiffPixels} ({denied.Alignment})");
    }

    [Fact]
    public void Equal_heights_compare_strictly_even_for_allowlisted_cases()
    {
        var expected = RowRamp(20, 0);
        var actual = RowRamp(20, 1);

        var result = VisualBaseline.CompareFor("views/treeview", expected, 2, 20, actual, 20);
        Assert.True(result.DiffPixels > 0);
        Assert.Contains("strict", result.Alignment);
    }

    [Fact]
    public void Height_drift_allowlist_is_exactly_the_treeview_view_cases()
    {
        // The allowlist must stay minimal (round-19 F19-QA-05): scanning every committed
        // views/views-dark baseline id, exactly the two treeview cases may opt into the
        // height-drift alignment search - a third entry is a deliberate edit here.
        var root = Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines");
        var allowed = new List<string>();
        foreach (var folder in new[] { "views", "views-dark", "net10/views", "net10/views-dark" })
        {
            var directory = Path.Combine(root, folder);
            foreach (var file in Directory.GetFiles(directory, "*.png"))
            {
                var id = folder + "/" + Path.GetFileNameWithoutExtension(file);
                if (VisualBaseline.HeightDriftAllowedFor(id))
                {
                    allowed.Add(id);
                }
            }
        }

        Assert.Equal(
            new[] { "net10/views-dark/treeview", "net10/views/treeview", "views-dark/treeview", "views/treeview" },
            allowed.OrderBy(n => n, StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void Non_treeview_trailing_rows_beyond_the_shared_area_count_as_differing()
    {
        // Round-15 F15-QA-01: the strict path used to trim both images to the shared area, so a
        // change confined to the trailing rows of the taller image was never compared. The
        // trailing row now counts as differing pixels (width 2 x 1 row).
        var expected = RowRamp(20, 0);
        var actual = RowRamp(19, 0);

        var result = VisualBaseline.CompareFor("views/button", expected, 2, 20, actual, 19);
        Assert.Equal(2, result.DiffPixels);
        Assert.Equal(38, result.ComparedPixels);
    }

    [Fact]
    public void Treeview_drift_change_near_the_bottom_is_examined()
    {
        // Round-15 F15-QA-01 kept the bottom band compared (exclusion = observed delta);
        // round-16 F16-QA-02 removed the trailing-crop candidate outright, so the full
        // shared height - row 35 included - is compared at shift 0 and every shift.
        var expected = RowRampDistinct(40);
        var actual = RowRampDistinct(41);
        for (var i = 0; i < 8; i++)
            actual[(35 * 8) + i] = (byte)(actual[(35 * 8) + i] + 16);

        var result = VisualBaseline.CompareFor("views/treeview", expected, 2, 40, actual, 41);
        Assert.True(result.DiffPixels > 0, $"expected the changed row 35 to be examined, got {result.DiffPixels} ({result.Alignment})");
    }

    [Fact]
    public void Treeview_drift_change_confined_to_the_last_shared_rows_is_examined()
    {
        // Round-16 F16-QA-02: with the trailing-crop candidate gone, a change confined to the
        // last shared rows (the band the crop used to exclude from both images) must still
        // surface as differing pixels at every candidate alignment.
        var expected = RowRampDistinct(40);
        var actual = RowRampDistinct(41);
        for (var i = 0; i < 8; i++)
            actual[(39 * 8) + i] = (byte)(actual[(39 * 8) + i] + 16);

        var result = VisualBaseline.CompareFor("views/treeview", expected, 2, 40, actual, 41);
        Assert.True(result.DiffPixels > 0, $"expected the changed last shared row to be examined, got {result.DiffPixels} ({result.Alignment})");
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
