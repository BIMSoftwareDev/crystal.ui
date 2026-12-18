using System.IO;
using System.Text.RegularExpressions;
using Crystal.UI.Controls;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Данные иконок: Icons.json вшит в сборку (EmbeddedResource) и разбирается при первом
/// обращении к PackIcon. Тесты следят, что тримминг (tools/trim_icons.py) не потерял
/// иконки и не сломал path data.
/// </summary>
public class IconDataTests
{
    private static readonly Regex _fractionDigits = new(@"\.\d{2,}", RegexOptions.Compiled);

    [Fact]
    public void Icons_json_coordinates_have_at_most_one_decimal_digit()
    {
        var json = File.ReadAllText(RepoPaths.ThemesFile("Resources/Icons.json"));

        Assert.DoesNotMatch(_fractionDigits, json);
    }

    [Fact]
    public void Every_PackIconKind_except_None_has_path_data()
    {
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
        var data = PackIconDataFactory.CreateIcons();
        var kinds = Enum.GetValues(typeof(PackIconKind)).Length - 1; // без None

        Assert.Equal(kinds, data.Count);
    }

    [Fact]
    public void Every_icon_path_parses_into_geometry()
    {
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
