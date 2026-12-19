using System.IO;
using Xunit;

namespace Crystal.UI.Tests.Visual;

/// <summary>
/// Compares a rendered PNG with the golden file in VisualBaselines and reports what to do about a mismatch:
/// a missing baseline is written and the test fails once, so the new image is committed deliberately.
/// </summary>
internal static class VisualBaseline
{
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

        if (expected.Width != actual.Width || expected.Height != actual.Height)
        {
            var actualPath = Path.Combine(baselinesDir, name + ".actual.png");
            File.WriteAllBytes(actualPath, actualPng);
            Assert.Fail(
                $"The rendered image size {actual.Width}×{actual.Height} does not match the baseline " +
                $"{expected.Width}×{expected.Height} ({name}). Actual PNG: {actualPath}");
        }

        var (diffPixels, maxDelta) = VisualTestHost.Compare(
            expected.Pixels, expected.Width, expected.Height,
            actual.Pixels, actual.Width, actual.Height);

        var total = (long)actual.Width * actual.Height;
        var allowed = (long)(total * VisualTestHost.AllowedDiffFraction);

        if (diffPixels < 0 || diffPixels > allowed)
        {
            var actualPath = Path.Combine(baselinesDir, name + ".actual.png");
            File.WriteAllBytes(actualPath, actualPng);

            Assert.Fail(
                $"The visual image '{name}' differs from the baseline: {diffPixels} pixels out of {total} " +
                $"differ (allowed {allowed}), maximum channel deviation {maxDelta}. " +
                $"If the change is intentional, replace {Path.GetFileName(baselinePath)} with {Path.GetFileName(actualPath)} " +
                $"and describe the change in CHANGELOG.");
        }
    }
}
