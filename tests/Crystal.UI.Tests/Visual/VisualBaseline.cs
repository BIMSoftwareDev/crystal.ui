using System.IO;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Compares a rendered PNG with the golden file in VisualBaselines and reports what to do about a mismatch:
/// a missing baseline is written and the test fails once, so the new image is committed deliberately.
/// </summary>
internal static class VisualBaseline
{
    /// <summary>
    /// The allowed height drift in pixels between a render and its baseline. Runner images
    /// round accumulated text layout differently by about 1px per affected row (observed 8px
    /// on the TreeView demo page across windows-latest images, 2026-12-25): trailing-height
    /// drift alone is not a visual regression, so renders within this drift are compared at
    /// their best vertical alignment (width is still exact, aligned pixels still strict).
    /// The alignment search is allowlisted to the cases with observed runner drift
    /// (HeightDriftAllowedFor, round-14 F14-QA-02): every other case compares strictly at
    /// shift 0 even when heights differ, so a trailing-edge regression cannot hide behind
    /// self-alignment derived from the actual render.
    /// </summary>
    public const int HeightDrift = 16;

    /// <summary>
    /// Where a failed golden's actual PNG goes: under TestResults/actual-goldens (round-8 F8-QA-05),
    /// NOT beside the baseline — actuals written into the baselines tree made a committed
    /// *.actual.png indistinguishable from a same-run failure artifact, so the inventory could not
    /// forbid them. The CI test-results artifact includes TestResults, so refreshed goldens are
    /// still downloadable from the run.
    /// </summary>
    private static string CaseIdFor(string baselinesDir, string name)
    {
        // Folder-qualified case id (round-16 F16-QA-02): the bare file name ("treeview") is not
        // an identity - the same name in another folder must not inherit the drift allowlist.
        var tail = BaselinesTail(baselinesDir);
        var normalizedName = name.Replace('\\', '/');
        return tail.Length == 0 ? normalizedName : tail + "/" + normalizedName;
    }

    private static string BaselinesTail(string baselinesDir)
    {
        var marker = "VisualBaselines";
        var idx = baselinesDir.IndexOf(marker, StringComparison.Ordinal);
        return idx >= 0
            ? baselinesDir.Substring(idx + marker.Length).Trim(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Replace('\\', '/')
            : Path.GetFileName(baselinesDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)).Replace('\\', '/');
    }

    private static string ActualPathFor(string baselinesDir, string name)
    {
        var dir = Path.Combine(RepoPaths.Root, "TestResults", "actual-goldens", BaselinesTail(baselinesDir).Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, name + ".actual.png");
    }

    public static void AssertMatches(string baselinesDir, string name, byte[] actualPng)
    {
        var baselinePath = Path.Combine(baselinesDir, name + ".png");
        Directory.CreateDirectory(baselinesDir);

        if (!File.Exists(baselinePath))
        {
            // Also write the actual golden (round-19 F19-QA-05): the baseline created
            // in the runner workspace is not part of the uploaded artifacts, so without
            // this copy a missing net10/discabled-error golden cannot be harvested.
            var actualPath = ActualPathFor(baselinesDir, name);
            File.WriteAllBytes(actualPath, actualPng);
            File.WriteAllBytes(baselinePath, actualPng);
            Assert.Fail(
                "The visual baseline was missing and has been created: " + baselinePath +
                ". Commit it and re-run the tests. Actual PNG: " + actualPath);
        }

        var expected = VisualTestHost.DecodePng(File.ReadAllBytes(baselinePath));
        var actual = VisualTestHost.DecodePng(actualPng);

        // A rendered layout may measure a few pixels taller or shorter than the baseline (a line height,
        // a rounding of the text stack) without being a visual regression: the width must be exact and the
        // height may drift by HeightDrift pixels; the comparison then searches the best vertical
        // alignment within that drift instead of trusting the top-aligned shared area alone.
        if (expected.Width != actual.Width || Math.Abs(expected.Height - actual.Height) > HeightDrift)
        {
            var actualPath = ActualPathFor(baselinesDir, name);
            File.WriteAllBytes(actualPath, actualPng);
            Assert.Fail(
                $"The rendered image size {actual.Width}×{actual.Height} does not match the baseline " +
                $"{expected.Width}×{expected.Height} ({name}). Actual PNG: {actualPath}");
        }

        var width = expected.Width;
        var (diffPixels, maxDelta, alignment, comparedPixels) = CompareFor(
            CaseIdFor(baselinesDir, name), expected.Pixels, width, expected.Height,
            actual.Pixels, actual.Height);

        // The allowance is computed from the compared area of the winning candidate, not
        // from the full shared height (round-15 F15-QA-01): rows a candidate does not compare
        // must not inflate the allowance for the pixels it does.
        var total = comparedPixels;
        var allowed = (long)(total * VisualTestHost.AllowedDiffFraction);

        // Always persist the actual render (round-18 F18-QA-01): passing previews used to
        // leave no artifact, so a within-tolerance stale baseline (the input golden) could
        // neither be harvested nor probed from CI. The fail branches below rewrite the same
        // path with the same bytes; writing unconditionally keeps one code path.
        File.WriteAllBytes(ActualPathFor(baselinesDir, name), actualPng);

        if (diffPixels < 0 || diffPixels > allowed)
        {
            var actualPath = ActualPathFor(baselinesDir, name);
            File.WriteAllBytes(actualPath, actualPng);

            Assert.Fail(
                $"The visual image '{name}' differs from the baseline: {diffPixels} pixels out of {total} compared " +
                $"differ (allowed {allowed}), maximum channel deviation {maxDelta}; alignment: {alignment}. " +
                $"If the change is intentional, replace {Path.GetFileName(baselinePath)} with {Path.GetFileName(actualPath)} " +
                $"and describe the change in CHANGELOG.");
        }
    }

    /// <summary>Whether the bounded vertical alignment search may run for this case
    /// (round-14 F14-QA-02, exact-set since round-15 F15-QA-01, folder-qualified since
    /// round-16 F16-QA-02): only the TreeView demo pages ("views/treeview" and
    /// "views-dark/treeview") have observed runner-image height drift (8px on 2026-12-25);
    /// every other case compares strictly top-aligned, and a bare or merely similar name
    /// ("treeview", "scenes/treeview", "treeview2") no longer inherits the search.</summary>
    internal static bool HeightDriftAllowedFor(string caseId)
        => string.Equals(caseId, "views/treeview", StringComparison.Ordinal)
           || string.Equals(caseId, "views-dark/treeview", StringComparison.Ordinal);

    // Pixel comparison with a bounded vertical alignment search (round-13 follow-up,
    // allowlisted since round-14 F14-QA-02): when the
    // heights differ within HeightDrift, accumulated layout rounding can shift trailing content
    // (e.g. a card's bottom border) by the drift amount, so a naive top-aligned compare reports
    // the shifted edges as differences. Equal-height renders always compare strictly at shift 0;
    // only drifted renders search shifts, and a genuine content change matches at no shift.
    internal static (long DiffPixels, int MaxDelta, string Alignment, long ComparedPixels) CompareFor(
        string caseId, byte[] expected, int width, int expectedHeight,
        byte[] actual, int actualHeight)
    {
        var baseHeight = Math.Min(expectedHeight, actualHeight);
        if (expectedHeight == actualHeight || !HeightDriftAllowedFor(caseId))
        {
            // Trim both to the shared top area first: VisualTestHost.Compare loops over the
            // first array, so passing the taller full array against a shorter one would
            // index past its end instead of reporting the strict-top-aligned mismatch.
            var strictLength = baseHeight * width * 4;
            var expectedStrict = new byte[strictLength];
            var actualStrict = new byte[strictLength];
            Buffer.BlockCopy(expected, 0, expectedStrict, 0, strictLength);
            Buffer.BlockCopy(actual, 0, actualStrict, 0, strictLength);
            var (diff, delta) = VisualTestHost.Compare(expectedStrict, width, baseHeight, actualStrict, width, baseHeight);
            // Rows beyond the shared area are examined too (round-15 F15-QA-01): every pixel of
            // the taller image's trailing band counts as differing, so a regression confined to
            // the added/removed bottom rows cannot hide in the trimmed area.
            if (expectedHeight != actualHeight)
                diff += (long)Math.Abs(expectedHeight - actualHeight) * width;
            return (diff, delta, expectedHeight == actualHeight
                ? "strict (equal heights)"
                : "strict top-aligned (height drift not allowlisted for this case; trailing rows counted as differing)",
                (long)width * baseHeight);
        }

        var bestDiff = long.MaxValue;
        var bestDelta = int.MaxValue;
        var bestMode = "none";
        var bestCompared = 0L;
        // No trailing-crop candidate (round-16 F16-QA-02): the old crop excluded the bottom
        // observed-drift rows of BOTH images from comparison, so a regression confined to
        // that band was unexamined. The shift search below includes shift 0, which compares
        // the full shared height top-aligned - bottom-band pixels are examined like every
        // other row.

        for (var shift = -HeightDrift; shift <= HeightDrift; shift++)
        {
            var cmpHeight = baseHeight - Math.Abs(shift);
            if (cmpHeight <= 0)
            {
                continue;
            }

            var length = cmpHeight * width * 4;
            var expectedSlice = new byte[length];
            var actualSlice = new byte[length];
            Buffer.BlockCopy(expected, Math.Max(0, -shift) * width * 4, expectedSlice, 0, length);
            Buffer.BlockCopy(actual, Math.Max(0, shift) * width * 4, actualSlice, 0, length);
            var (diff, delta) = VisualTestHost.Compare(expectedSlice, width, cmpHeight, actualSlice, width, cmpHeight);
            if (diff < bestDiff || (diff == bestDiff && delta < bestDelta))
            {
                bestDiff = diff;
                bestDelta = delta;
                bestMode = $"shift {shift} px";
                bestCompared = (long)width * cmpHeight;
                if (diff == 0)
                {
                    break;
                }
            }
        }

        return (bestDiff, bestDelta, bestMode, bestCompared);
    }
}
