using CrystalRevitPlugin;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// The CSV escaping rules of the template results window, executed on any OS:
/// the formula-injection prefix guard, always-quote fields with doubled embedded
/// quotes, the row shape and the two header lines are all pinned here
/// (round-11 slice 11-D follow-up; the helper lives in the template).
/// </summary>
public sealed class ClashCsvExportTests
{
    [Fact]
    public void Escape_plain_field_is_quoted_verbatim() =>
        Assert.Equal("\"C-012\"", ClashCsvExport.Escape("C-012"));

    [Fact]
    public void Escape_empty_field_is_empty_quotes() =>
        Assert.Equal("\"\"", ClashCsvExport.Escape(string.Empty));

    [Fact]
    public void Escape_doubles_embedded_quotes_and_keeps_commas_and_newlines_inside_quotes() =>
        Assert.Equal("\"a,\"\"b\"\"\nc\"", ClashCsvExport.Escape("a,\"b\"\nc"));

    [Theory]
    [InlineData("=1+1")]
    [InlineData("+SUM(A1)")]
    [InlineData("-2+3")]
    [InlineData("@IMPORTXML(A1)")]
    [InlineData("\t=x")]
    [InlineData("\rx")]
    public void Escape_formula_opening_fields_get_a_leading_apostrophe(string value) =>
        Assert.Equal("\"'" + value + "\"", ClashCsvExport.Escape(value));

    [Fact]
    public void EscapeRow_joins_the_four_escaped_fields() =>
        Assert.Equal(
            "\"C-007\",\"Critical\",\"Beam B-3 · 300×600\",\"Duct 400×200\"",
            ClashCsvExport.EscapeRow("C-007", "Critical", "Beam B-3 · 300×600", "Duct 400×200"));

    [Fact]
    public void Header_lines_travel_with_every_export() =>
        Assert.Equal(
            "# Simulated results \u2014 replace ClashScanService with a real collect",
            ClashCsvExport.SimulatedHeaderLine);

    [Fact]
    public void Column_header_line_is_pinned() =>
        Assert.Equal("ID,Severity,ElementA,ElementB", ClashCsvExport.ColumnHeaderLine);
}
