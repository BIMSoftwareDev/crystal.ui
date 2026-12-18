namespace CrystalClashRevitDemo.Models;

/// <summary>Демонстрационная строка коллизии — в реальном плагине сюда ляжет результат clash-теста Revit.</summary>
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

/// <summary>Те же данные, что на скриншотах preview/ — чтобы окна без плагина показывали осмысленный результат.</summary>
public static class DemoClashData
{
    public static IReadOnlyList<ClashRow> Rows { get; } =
    [
        new() { Id = "C-012", Severity = "Критичная", ElementA = "Стена монолитная 300", ElementB = "Труба канализации Ø110", Level = "Уровень 3", Depth = "42 мм", Status = "Новая" },
        new() { Id = "C-007", Severity = "Критичная", ElementA = "Балка Б-3 · 300×600", ElementB = "Воздуховод 400×200", Level = "Уровень 3", Depth = "18 мм", Status = "Новая" },
        new() { Id = "C-021", Severity = "Внимание", ElementA = "Перекрытие П-1", ElementB = "Кабельный лоток 200×50", Level = "Уровень 2", Depth = "зазор 4 мм", Status = "В работе" },
        new() { Id = "C-003", Severity = "Критичная", ElementA = "Колонна К-7 · 400×400", ElementB = "Труба отопления Ø57", Level = "Уровень 1", Depth = "31 мм", Status = "В работе" },
        new() { Id = "C-034", Severity = "Внимание", ElementA = "Стена монолитная 200", ElementB = "Воздуховод Ø250", Level = "Уровень 3", Depth = "зазор 7 мм", Status = "Подтверждена" },
        new() { Id = "C-041", Severity = "Внимание", ElementA = "Балка Б-5 · 250×500", ElementB = "Труба водопровода Ø40", Level = "Уровень 2", Depth = "зазор 2 мм", Status = "Новая" },
        new() { Id = "C-009", Severity = "Решена", ElementA = "Перекрытие П-2", ElementB = "Труба канализации Ø110", Level = "Уровень 1", Depth = "—", Status = "Решена" },
    ];
}
