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
    /// drift alone is not a visual regression, so renders within this drift are compared over
    /// their shared area only (width is still exact, shared-area pixels still strict).
    /// </summary>
    public const int HeightDrift = 16;

    /// <summary>
    /// Where a failed golden's actual PNG goes: under TestResults/actual-goldens (round-8 F8-QA-05),
    /// NOT beside the baseline — actuals written into the baselines tree made a committed
    /// *.actual.png indistinguishable from a same-run failure artifact, so the inventory could not
    /// forbid them. The CI test-results artifact includes TestResults, so refreshed goldens are
    /// still downloadable from the run.
    /// </summary>
    private static string ActualPathFor(string baselinesDir, string name)
    {
        var marker = "VisualBaselines";
        var idx = baselinesDir.IndexOf(marker, StringComparison.Ordinal);
        var tail = idx >= 0
            ? baselinesDir.Substring(idx + marker.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            : Path.GetFileName(baselinesDir);
        var dir = Path.Combine(RepoPaths.Root, "TestResults", "actual-goldens", tail);
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, name + ".actual.png");
    }

    public static void AssertMatches(string baselinesDir, string name, byte[] actualPng)
    {
        var baselinePath = Path.Combine(baselinesDir, name + ".png");
        Directory.CreateDirectory(baselinesDir);

        if (!File.Exists(baselinePath))
        {
            File.WriteAllBytes(baselinePath, actualPng);
            Assert.Fail(
                "The visual baseline was missing and has been created: " + baselinePath +
                ". Commit it and re-run the tests.");
        }

        var expected = VisualTestHost.DecodePng(File.ReadAllBytes(baselinePath));
        var actual = VisualTestHost.DecodePng(actualPng);

        // A rendered layout may measure a few pixels taller or shorter than the baseline (a line height,
        // a rounding of the text stack) without being a visual regression: the width must be exact and the
        // height may drift by HeightDrift pixels; only the shared top part is compared.
        if (expected.Width != actual.Width || Math.Abs(expected.Height - actual.Height) > HeightDrift)
        {
            var actualPath = ActualPathFor(baselinesDir, name);
            File.WriteAllBytes(actualPath, actualPng);
            Assert.Fail(
                $"The rendered image size {actual.Width}×{actual.Height} does not match the baseline " +
                $"{expected.Width}×{expected.Height} ({name}). Actual PNG: {actualPath}");
        }

        var width = expected.Width;
        var height = Math.Min(expected.Height, actual.Height);
        var expectedPixels = expected.Pixels;
        var actualPixels = actual.Pixels;

        if (expected.Height != actual.Height)
        {
            var length = width * height * 4;
            var expectedHead = new byte[length];
            var actualHead = new byte[length];
            Buffer.BlockCopy(expected.Pixels, 0, expectedHead, 0, length);
            Buffer.BlockCopy(actual.Pixels, 0, actualHead, 0, length);
            expectedPixels = expectedHead;
            actualPixels = actualHead;
        }

        var (diffPixels, maxDelta) = VisualTestHost.Compare(
            expectedPixels, width, height,
            actualPixels, width, height);

        var total = (long)width * height;
        var allowed = (long)(total * VisualTestHost.AllowedDiffFraction);

        if (diffPixels < 0 || diffPixels > allowed)
        {
            var actualPath = ActualPathFor(baselinesDir, name);
            File.WriteAllBytes(actualPath, actualPng);

            Assert.Fail(
                $"The visual image '{name}' differs from the baseline: {diffPixels} pixels out of {total} " +
                $"differ (allowed {allowed}), maximum channel deviation {maxDelta}. " +
                $"If the change is intentional, replace {Path.GetFileName(baselinePath)} with {Path.GetFileName(actualPath)} " +
                $"and describe the change in CHANGELOG.");
        }
    }
}
