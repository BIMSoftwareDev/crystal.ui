using System;
using System.Collections.Generic;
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
    /// Per-case allowed height drift in pixels between a render and its baseline
    /// (round-20 F20-QA-08, replacing the global 16px allowance): runner images round
    /// accumulated text layout differently by about 1px per affected row (observed 8px
    /// on the TreeView demo page across windows-latest images, 2026-12-25), so the two
    /// TreeView demo pages (and their net10 copies) allow 10px - inside the observed
    /// drift, well under the old global bound - and compare at their best vertical
    /// alignment within it (width is still exact, aligned pixels still strict). Every
    /// other case has allowance 0: any height difference fails the size gate outright,
    /// so a trailing-edge regression cannot hide behind self-alignment derived from
    /// the actual render (round-14 F14-QA-02 allowlist semantics, now priced per case).
    /// </summary>
    private static readonly Dictionary<string, int> DriftAllowances = new(StringComparer.Ordinal)
    {
        ["views/treeview"] = 10,
        ["views-dark/treeview"] = 10,
        ["net10/views/treeview"] = 10,
        ["net10/views-dark/treeview"] = 10,
    };

    /// <summary>Whether the bounded vertical alignment search may run for this case.</summary>
    internal static bool HeightDriftAllowedFor(string caseId)
        => DriftAllowances.ContainsKey(caseId);

    /// <summary>The height-drift allowance in pixels for this case (0 when not allowlisted).</summary>
    internal static int DriftAllowanceFor(string caseId)
        => DriftAllowances.TryGetValue(caseId, out var allowance) ? allowance : 0;

    /// <summary>
    /// The baselines directory of a golden folder on this leg (round-20 F20-QA-03):
    /// net10 legs read the net10/ copies, every other leg the shared folder.
    /// </summary>
    internal static string FolderDir(string folder)
        => Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "VisualBaselines",
            Environment.Version.Major >= 10 ? "net10" : "", folder);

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
        // height may drift by the case allowance (round-20 F20-QA-08; 0 for non-allowlisted cases);
        // the comparison then searches the best vertical alignment within that drift instead of
        // trusting the top-aligned shared area alone.
        var caseId = CaseIdFor(baselinesDir, name);
        var driftAllowance = DriftAllowanceFor(caseId);
        if (expected.Width != actual.Width || Math.Abs(expected.Height - actual.Height) > driftAllowance)
        {
            var actualPath = ActualPathFor(baselinesDir, name);
            File.WriteAllBytes(actualPath, actualPng);
            Assert.Fail(
                $"The rendered image size {actual.Width}×{actual.Height} does not match the baseline " +
                $"{expected.Width}×{expected.Height} ({name}). Actual PNG: {actualPath}");
        }

        var width = expected.Width;
        var (diffPixels, maxDelta, meanDelta, highDeltaPixels, alignment, comparedPixels) = CompareFor(
            caseId, expected.Pixels, width, expected.Height,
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

        // Delta-magnitude gate (round-20 F20-QA-02): the diff-pixel count alone lets a
        // global tint shift at or below the noise threshold (or a broad-area recolor with
        // few pixels over the fraction) pass everywhere, so the mean deviation and the
        // high-delta pixel count are gated on the winning alignment too.
        var allowedHighDelta = (long)(total * VisualTestHost.HighDeltaFraction);
        if (meanDelta > VisualTestHost.MaxMeanDelta || highDeltaPixels > allowedHighDelta)
        {
            var actualPath = ActualPathFor(baselinesDir, name);
            File.WriteAllBytes(actualPath, actualPng);

            Assert.Fail(
                $"The visual image '{name}' differs from the baseline beyond the delta-magnitude gate: " +
                $"mean channel deviation {meanDelta:F3} (cap {VisualTestHost.MaxMeanDelta:F3}), " +
                $"{highDeltaPixels} pixels deviate by more than {VisualTestHost.HighDeltaThreshold} (allowed {allowedHighDelta} of {total} compared), " +
                $"maximum channel deviation {maxDelta}; alignment: {alignment}. " +
                $"If the change is intentional, replace {Path.GetFileName(baselinePath)} with {Path.GetFileName(actualPath)} " +
                $"and describe the change in CHANGELOG.");
        }
    }

    // HeightDriftAllowedFor/DriftAllowanceFor live with the allowance table above
    // (round-20 F20-QA-08): folder-qualified since round-16 F16-QA-02, priced per
    // case since round-20, net10 copies included. A bare or merely similar name
    // ("treeview", "scenes/treeview", "treeview2") never inherits an allowance.

    // Pixel comparison with a bounded vertical alignment search (round-13 follow-up,
    // allowlisted since round-14 F14-QA-02): when the
    // heights differ within HeightDrift, accumulated layout rounding can shift trailing content
    // (e.g. a card's bottom border) by the drift amount, so a naive top-aligned compare reports
    // the shifted edges as differences. Equal-height renders always compare strictly at shift 0;
    // only drifted renders search shifts, and a genuine content change matches at no shift.
    internal static (long DiffPixels, int MaxDelta, double MeanDelta, long HighDeltaPixels, string Alignment, long ComparedPixels) CompareFor(
        string caseId, byte[] expected, int width, int expectedHeight,
        byte[] actual, int actualHeight)
    {
        var baseHeight = Math.Min(expectedHeight, actualHeight);
        var allowance = DriftAllowanceFor(caseId);
        if (expectedHeight == actualHeight || allowance == 0)
        {
            // Trim both to the shared top area first: VisualTestHost.Compare loops over the
            // first array, so passing the taller full array against a shorter one would
            // index past its end instead of reporting the strict-top-aligned mismatch.
            var strictLength = baseHeight * width * 4;
            var expectedStrict = new byte[strictLength];
            var actualStrict = new byte[strictLength];
            Buffer.BlockCopy(expected, 0, expectedStrict, 0, strictLength);
            Buffer.BlockCopy(actual, 0, actualStrict, 0, strictLength);
            var (diff, delta, mean, high) = VisualTestHost.CompareDetailed(expectedStrict, width, baseHeight, actualStrict, width, baseHeight);
            // Rows beyond the shared area are examined too (round-15 F15-QA-01): every pixel of
            // the taller image's trailing band counts as differing (and at full deviation for
            // the magnitude statistics), so a regression confined to the added/removed bottom
            // rows cannot hide in the trimmed area.
            if (expectedHeight != actualHeight)
            {
                var trailing = (long)Math.Abs(expectedHeight - actualHeight) * width;
                diff += trailing;
                high += trailing;
                mean = (mean * ((long)width * baseHeight) + 255.0 * trailing) / ((long)width * Math.Max(expectedHeight, actualHeight));
            }
            return (diff, delta, mean, high, expectedHeight == actualHeight
                ? "strict (equal heights)"
                : "strict top-aligned (height drift not allowlisted for this case; trailing rows counted as differing)",
                (long)width * baseHeight);
        }

        var bestPass = false;
        var bestMean = double.MaxValue;
        var bestHighFrac = double.MaxValue;
        var bestDiffFrac = double.MaxValue;
        var bestAbsShift = int.MaxValue;
        var bestDiff = long.MaxValue;
        var bestDelta = int.MaxValue;
        var bestHigh = 0L;
        var bestMode = "none";
        var bestCompared = 0L;
        // Winner selection is normalised (round-21 F21-QA-02): candidates passing the
        // delta caps win first, then lowest mean deviation, high-delta fraction and
        // diff fraction over compared pixels - absolute diff alone structurally favours
        // larger shifts (fewer compared pixels), and an early diff==0 no longer breaks
        // the search before cleaner alignments are tried. Excluded-band pixels count at
        // full deviation for the magnitude statistics (255 mean weight, high-delta) like
        // the strict path, so a shift whose slice excludes a regressed band cannot win
        // by comparing less; the returned diff count stays over compared pixels.
        for (var shift = -allowance; shift <= allowance; shift++)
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
            var (diff, delta, mean, high) = VisualTestHost.CompareDetailed(expectedSlice, width, cmpHeight, actualSlice, width, cmpHeight);
            var compared = (long)width * cmpHeight;
            var excluded = (long)width * (expectedHeight + actualHeight - 2 * cmpHeight);
            var totalHigh = high + excluded;
            var totalMean = (mean * compared + 255.0 * excluded) / (compared + excluded);
            var highFrac = (double)totalHigh / (compared + excluded);
            var diffFrac = (double)diff / compared;
            var passes = totalMean <= VisualTestHost.MaxMeanDelta
                         && totalHigh <= (long)((compared + excluded) * VisualTestHost.HighDeltaFraction);
            var better = (passes && !bestPass)
                         || (passes == bestPass
                             && (totalMean < bestMean
                                 || (totalMean == bestMean
                                     && (highFrac < bestHighFrac
                                         || (highFrac == bestHighFrac
                                             && (diffFrac < bestDiffFrac
                                                 || (diffFrac == bestDiffFrac && Math.Abs(shift) < bestAbsShift)))))));
            if (better)
            {
                bestPass = passes;
                bestMean = totalMean;
                bestHighFrac = highFrac;
                bestDiffFrac = diffFrac;
                bestAbsShift = Math.Abs(shift);
                bestDiff = diff;
                bestDelta = excluded > 0 ? 255 : delta;
                bestHigh = totalHigh;
                bestMode = $"shift {shift} px";
                bestCompared = compared + excluded;
            }
        }

        return (bestDiff, bestDelta, bestMean, bestHigh, bestMode, bestCompared);
    }
}
