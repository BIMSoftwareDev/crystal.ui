using System.IO;
using System.Text.RegularExpressions;
using Crystal.UI.Controls;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Icon data: Icons.json is embedded in the assembly (EmbeddedResource) and parsed on the first
/// access to PackIcon. The tests verify that the trimming (tools/trim_icons.py) has not lost
/// icons and has not broken the path data.
/// </summary>
public class IconDataTests
{
    private static readonly Regex _fractionDigits = new(@"\.\d{2,}", RegexOptions.Compiled);

    // A build with -p:CrystalUI_IconsJson=<subset> embeds fewer icons on purpose; the full-set checks
    // are about the repository's own Icons.json, so they return early for such a build. The
    // comparison is separator-insensitive and the metadata must exist (round-15 F15-QA-08):
    // a forward-slash default must not flip the full-set checks to vacuous passes.
    internal static bool IsIconSubset()
    {
        var metadata = typeof(PackIconDataFactory).Assembly
            .GetCustomAttributes(typeof(System.Reflection.AssemblyMetadataAttribute), false)
            .Cast<System.Reflection.AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "CrystalUI.IconsJson");

        Assert.NotNull(metadata);
        var value = metadata!.Value.Replace('\\', '/').Trim();
        while (value.StartsWith("./", StringComparison.Ordinal))
            value = value.Substring(2);
        return !string.Equals(value, "Themes/Resources/Icons.json", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Icons_json_coordinates_have_at_most_one_decimal_digit()
    {
        var json = File.ReadAllText(RepoPaths.ThemesFile("Resources/Icons.json"));

        Assert.DoesNotMatch(_fractionDigits, json);
    }

    [Fact]
    public void Every_PackIconKind_except_None_has_path_data()
    {
        if (IsIconSubset())
            return;

        var missing = new List<string>();

        foreach (PackIconKind kind in Enum.GetValues(typeof(PackIconKind)))
        {
            if (kind == PackIconKind.None)
                continue;

            if (!PackIconDataFactory.TryGetPathData(kind, out var data) || string.IsNullOrEmpty(data))
                missing.Add(kind.ToString());
        }

        Assert.Empty(missing);
    }

    [Fact]
    public void Icons_json_covers_all_PackIconKind_values()
    {
        if (IsIconSubset())
            return;

        var data = PackIconDataFactory.CreateIcons();
        var kinds = Enum.GetValues(typeof(PackIconKind)).Length - 1; // excluding None

        Assert.Equal(kinds, data.Count);
    }

    [Fact]
    public void Every_icon_path_parses_into_geometry()
    {
        if (IsIconSubset())
            return;

        StaRunner.Run(() =>
        {
            var broken = new List<string>();

            foreach (PackIconKind kind in Enum.GetValues(typeof(PackIconKind)))
            {
                if (kind == PackIconKind.None)
                    continue;

                if (PackIconDataFactory.GetOrCreateGeometry(kind) is null)
                    broken.Add(kind.ToString());
            }

            Assert.Empty(broken);
        });
    }
}
