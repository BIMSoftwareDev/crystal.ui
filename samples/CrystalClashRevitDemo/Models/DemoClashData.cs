namespace CrystalClashRevitDemo.Models;

/// <summary>A demo clash row — in a real plugin the Revit clash test result goes here.</summary>
public sealed class ClashRow
{
    public required string Id { get; init; }
    public required string Severity { get; init; }
    public required string ElementA { get; init; }
    public required string ElementB { get; init; }
    public required string Level { get; init; }
    public required string Depth { get; init; }
    public required string Status { get; init; }
}

/// <summary>The same data as in the preview/ screenshots — so the windows show a meaningful result without the plugin.</summary>
public static class DemoClashData
{
    public static IReadOnlyList<ClashRow> Rows { get; } =
    [
        new() { Id = "C-012", Severity = "Critical", ElementA = "Cast-in-place wall 300", ElementB = "Drainage pipe Ø 110", Level = "Level 3", Depth = "42 mm", Status = "New" },
        new() { Id = "C-007", Severity = "Critical", ElementA = "Beam B-3 · 300 × 600", ElementB = "Duct 400 × 200", Level = "Level 3", Depth = "18 mm", Status = "New" },
        new() { Id = "C-021", Severity = "Needs review", ElementA = "Floor S-1", ElementB = "Cable tray 200 × 50", Level = "Level 2", Depth = "clearance 4 mm", Status = "In progress" },
        new() { Id = "C-003", Severity = "Critical", ElementA = "Column K-7 · 400 × 400", ElementB = "Heating pipe Ø 57", Level = "Level 1", Depth = "31 mm", Status = "In progress" },
        new() { Id = "C-034", Severity = "Needs review", ElementA = "Cast-in-place wall 200", ElementB = "Duct Ø 250", Level = "Level 3", Depth = "clearance 7 mm", Status = "In progress" },
        new() { Id = "C-041", Severity = "Needs review", ElementA = "Beam B-5 · 250 × 500", ElementB = "Water supply pipe Ø 40", Level = "Level 2", Depth = "clearance 2 mm", Status = "New" },
        new() { Id = "C-009", Severity = "Needs review", ElementA = "Floor S-2", ElementB = "Drainage pipe Ø 110", Level = "Level 1", Depth = "—", Status = "Resolved" },
    ];
}
