namespace CrystalRevitPlugin;

/// <summary>
/// CSV report composition for the clash results window, extracted from its code-behind
/// so the escaping rules run in the plain-net8.0 logic suite
/// (<c>tests/Crystal.UI.LogicTests</c>) on any OS. Behavior is byte-identical to the
/// previous private helper in <c>ClashResultsWindow</c>.
/// </summary>
internal static class ClashCsvExport
{
    /// <summary>First line of every export: the simulated-results disclosure travels with
    /// the CSV itself, so nobody mistakes the rows for a real collect.</summary>
    internal const string SimulatedHeaderLine = "# Simulated results \u2014 replace ClashScanService with a real collect";

    /// <summary>The column header line of every export.</summary>
    internal const string ColumnHeaderLine = "ID,Severity,ElementA,ElementB";

    /// <summary>One report row: the four fields escaped and comma-joined.</summary>
    internal static string EscapeRow(string id, string severity, string elementA, string elementB) =>
        string.Join(",", Escape(id), Escape(severity), Escape(elementA), Escape(elementB));

    /// <summary>Quotes one field for CSV (every field is quoted; embedded quotes double),
    /// with the formula-injection guard applied first.</summary>
    internal static string Escape(string value)
    {
        // Formula-injection guard: a value opening with =, +, - or @ (element names are
        // model-controlled) would execute as a formula when the CSV opens in a spreadsheet;
        // a leading apostrophe forces text interpretation.
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            value = "'" + value;
        }

        var quote = '"';
        return quote + value.Replace(quote.ToString(), new string(quote, 2)) + quote;
    }
}
