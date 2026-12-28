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
    public string ElementIdA { get; init; } = "";
    public string CategoryA { get; init; } = "";
    public string ElementIdB { get; init; } = "";
    public string CategoryB { get; init; } = "";
}

/// <summary>The same data as in the preview/ screenshots — so the windows show a meaningful result without the plugin.</summary>
public static class DemoClashData
{
    public static IReadOnlyList<ClashRow> Rows { get; } =
    [
        new() { Id = "C-012", ElementIdA = "812340", CategoryA = "Walls", ElementIdB = "918207", CategoryB = "Pipes", Severity = "Critical", ElementA = "Cast-in-place wall 300", ElementB = "Drainage pipe Ø 110", Level = "Level 3", Depth = "42 mm", Status = "New" },
        new() { Id = "C-007", ElementIdA = "812115", CategoryA = "Structure", ElementIdB = "918340", CategoryB = "HVAC", Severity = "Critical", ElementA = "Beam B-3 · 300 × 600", ElementB = "Duct 400 × 200", Level = "Level 3", Depth = "18 mm", Status = "New" },
        new() { Id = "C-021", ElementIdA = "812402", CategoryA = "Floors", ElementIdB = "918512", CategoryB = "Electrical", Severity = "Minor", ElementA = "Floor S-1", ElementB = "Cable tray 200 × 50", Level = "Level 2", Depth = "clearance 4 mm", Status = "In progress" },
        new() { Id = "C-003", ElementIdA = "811980", CategoryA = "Structure", ElementIdB = "918226", CategoryB = "Plumbing", Severity = "Critical", ElementA = "Column K-7 · 400 × 400", ElementB = "Heating pipe Ø 57", Level = "Level 1", Depth = "31 mm", Status = "In progress" },
        new() { Id = "C-034", ElementIdA = "812287", CategoryA = "Walls", ElementIdB = "918301", CategoryB = "HVAC", Severity = "Minor", ElementA = "Cast-in-place wall 200", ElementB = "Duct Ø 250", Level = "Level 3", Depth = "clearance 7 mm", Status = "In progress" },
        new() { Id = "C-041", ElementIdA = "812355", CategoryA = "Walls", ElementIdB = "918244", CategoryB = "Plumbing", Severity = "Minor", ElementA = "Beam B-5 · 250 × 500", ElementB = "Water supply pipe Ø 40", Level = "Level 2", Depth = "clearance 2 mm", Status = "New" },
        new() { Id = "C-009", ElementIdA = "812410", CategoryA = "Floors", ElementIdB = "918198", CategoryB = "Plumbing", Severity = "Minor", ElementA = "Floor S-2", ElementB = "Drainage pipe Ø 110", Level = "Level 1", Depth = "—", Status = "Resolved" },
    ];
}
