using System.Globalization;

namespace CrystalRevitPlugin;

/// <summary>
/// Pure tolerance parsing for the clash search pane, shared by input validation
/// and the collect step (<c>CaptureInput</c>). Kept free of WPF and Revit types so the
/// rules run in the plain-net8.0 logic suite (<c>tests/Crystal.UI.LogicTests</c>) on any
/// OS. The finite check is spelled out with <c>IsNaN</c>/<c>IsInfinity</c> because the
/// net48 template has no <c>double.IsFinite</c> — and the condition is a rejection
/// condition: NaN and Infinity fail, every finite non-negative value passes.
/// </summary>
internal static class ToleranceValidation
{
    /// <summary>Parses an invariant-culture tolerance; only finite, non-negative values pass.</summary>
    internal static bool TryParseTolerance(string? text, out double tolerance)
    {
        tolerance = 0;
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
        {
            return false;
        }

        if (parsed < 0 || double.IsNaN(parsed) || double.IsInfinity(parsed))
        {
            return false;
        }

        tolerance = parsed;
        return true;
    }

    /// <summary>Formats a validated tolerance back in invariant form ("0.###"), so the pane
    /// never silently searches with a different tolerance than the one displayed.</summary>
    internal static string FormatTolerance(double tolerance)
        => tolerance.ToString("0.###", CultureInfo.InvariantCulture);
}
