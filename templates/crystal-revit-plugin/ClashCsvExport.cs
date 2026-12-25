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
    internal const string SimulatedHeaderLine = "# Simulated results from the template stub — not a model collect.";

    /// <summary>The column header line of every export.</summary>
    internal const string ColumnHeaderLine = "ID,Severity,ElementA,ElementB";

    /// <summary>One report row: the four fields escaped and comma-joined.</summary>
    internal static string EscapeRow(string id, string severity, string elementA, string elementB) =>
        string.Join(",", Escape(id), Escape(severity), Escape(elementA), Escape(elementB));

    /// <summary>Quotes one field for CSV (every field is quoted; embedded quotes double),
    /// with the formula-injection guard applied first.</summary>
    internal static string Escape(string? value)
    {
        // Null fields (unset record members) export as empty fields, never as a crash
        // halfway through the report (round-14 F14-QA-07).
        value ??= string.Empty;

        // Formula-injection guard: a value whose first significant character is =, +, - or @
        // (element names are model-controlled) would execute as a formula when the CSV opens
        // in a spreadsheet; a leading apostrophe forces text interpretation. Leading spaces
        // and tabs are skipped for the detection (spreadsheet parsers skip them too), so a
        // marker hiding behind blanks cannot sneak past; a leading carriage return also
        // triggers the guard.
        var trimmed = value.TrimStart(' ', '\t');
        if (value.Length > 0 && (value[0] == '\r' || (trimmed.Length > 0 && trimmed[0] is '=' or '+' or '-' or '@')))
        {
            value = "'" + value;
        }

        var quote = '"';
        return quote + value.Replace(quote.ToString(), new string(quote, 2)) + quote;
    }
}
