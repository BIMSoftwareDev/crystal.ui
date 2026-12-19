using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml.Linq;
using Crystal.UI.Localization;
using Xunit;

namespace Crystal.UI.Tests;

public class LocalizationTests
{
    private static Dictionary<string, string> ReadResx(string fileName)
    {
        var path = Path.Combine(RepoPaths.Root, "src", "Crystal.UI", "Resources", fileName);
        var doc = XDocument.Load(path);
        return doc.Root!
            .Elements("data")
            .ToDictionary(
                e => (string)e.Attribute("name")!,
                e => (string?)e.Element("value") ?? string.Empty,
                StringComparer.Ordinal);
    }

    private static List<string> SatelliteFiles()
    {
        var dir = Path.Combine(RepoPaths.Root, "src", "Crystal.UI", "Resources");
        return Directory
            .EnumerateFiles(dir, "Strings.*.resx")
            .Select(f => Path.GetFileName(f)!)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();
    }

    [Fact]
    public void Every_satellite_declares_the_same_keys_as_the_neutral_resource()
    {
        var neutral = ReadResx("Strings.resx");
        Assert.NotEmpty(neutral);
        Assert.All(neutral, kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), "empty neutral value: " + kv.Key));

        var satellites = SatelliteFiles();
        Assert.NotEmpty(satellites);

        foreach (var satellite in satellites)
        {
            var values = ReadResx(satellite);
            Assert.Equal(
                neutral.Keys.OrderBy(k => k, StringComparer.Ordinal),
                values.Keys.OrderBy(k => k, StringComparer.Ordinal));
            Assert.All(values, kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), "empty value in " + satellite + ": " + kv.Key));
        }
    }

    [Fact]
    public void Supported_languages_are_english_and_its_satellites()
    {
        Assert.Equal(
            new[]
            {
                "Strings.cs.resx", "Strings.da.resx", "Strings.de.resx", "Strings.es.resx", "Strings.fi.resx",
                "Strings.fr.resx", "Strings.hu.resx", "Strings.it.resx", "Strings.ja.resx", "Strings.ko.resx",
                "Strings.nb.resx", "Strings.nl.resx", "Strings.pl.resx", "Strings.pt-BR.resx", "Strings.pt.resx",
                "Strings.ru.resx", "Strings.sv.resx", "Strings.tr.resx", "Strings.zh-Hans.resx", "Strings.zh-Hant.resx",
            },
            SatelliteFiles());
    }

    [Theory]
    [InlineData("de-DE", "Akzeptieren", "Suchen...")]
    [InlineData("fr-FR", "Accepter", "Rechercher...")]
    [InlineData("it-IT", "Accetta", "Cerca...")]
    [InlineData("es-ES", "Aceptar", "Buscar...")]
    [InlineData("pt-PT", "Aceitar", "Pesquisar...")]
    [InlineData("pt-BR", "Aceitar", "Pesquisar...")]
    [InlineData("pl-PL", "Akceptuj", "Szukaj...")]
    [InlineData("cs-CZ", "Přijmout", "Hledat...")]
    [InlineData("hu-HU", "Elfogad", "Keresés...")]
    [InlineData("ja-JP", "承諾", "検索...")]
    [InlineData("ko-KR", "수락", "검색...")]
    [InlineData("zh-Hans", "接受", "搜索...")]
    [InlineData("zh-Hant", "接受", "搜尋...")]
    [InlineData("nl-NL", "Accepteren", "Zoeken...")]
    [InlineData("tr-TR", "Kabul et", "Ara...")]
    [InlineData("sv-SE", "Godkänn", "Sök...")]
    [InlineData("da-DK", "Accepter", "Søg...")]
    [InlineData("nb-NO", "Godta", "Søk...")]
    [InlineData("fi-FI", "Hyväksy", "Hae...")]
    public void Satellite_culture_switches_the_strings(string culture, string accept, string searchHint)
    {
        WriteCulture(() =>
        {
            CultureInfo.CurrentUICulture = new CultureInfo(culture);
            Assert.Equal(accept, CrystalStrings.DialogAccept);
            Assert.Equal(searchHint, CrystalStrings.ComboBoxSearchHint);
        });
    }

    [Fact]
    public void Brazilian_portuguese_overrides_generic_portuguese()
    {
        WriteCulture(() =>
        {
            CultureInfo.CurrentUICulture = new CultureInfo("pt-BR");
            Assert.Equal("Nenhum resultado", CrystalStrings.ComboBoxNotFoundText);

            CultureInfo.CurrentUICulture = new CultureInfo("pt-PT");
            Assert.Equal("Sem resultados", CrystalStrings.ComboBoxNotFoundText);
        });
    }

    [Fact]
    public void CrystalStrings_reads_current_ui_culture()
    {
        WriteCulture(() =>
        {
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            Assert.Equal("Accept", CrystalStrings.DialogAccept);
            Assert.Equal("Search...", CrystalStrings.ComboBoxSearchHint);

            CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
            Assert.Equal("\u041F\u0440\u0438\u043D\u044F\u0442\u044C", CrystalStrings.DialogAccept);
            Assert.Equal("\u041F\u043E\u0438\u0441\u043A...", CrystalStrings.ComboBoxSearchHint);
        });
    }

    [Fact]
    public void Neutral_resource_is_english()
    {
        WriteCulture(() =>
        {
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            Assert.Equal("Accept", CrystalStrings.DialogAccept);
        });
    }

    [Fact]
    public void Every_CrystalStrings_property_returns_a_value()
    {
        var properties = typeof(CrystalStrings)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(p => p.PropertyType == typeof(string))
            .ToList();

        Assert.NotEmpty(properties);

        foreach (var property in properties)
        {
            var value = (string?)property.GetValue(null);
            Assert.False(string.IsNullOrWhiteSpace(value), property.Name + " returned an empty string");
        }
    }

    [Fact]
    public void Assembly_declares_english_as_the_neutral_resources_language()
    {
        var attribute = typeof(CrystalStrings).Assembly
            .GetCustomAttribute<System.Resources.NeutralResourcesLanguageAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("en", attribute!.CultureName);
    }

    [Fact]
    public void Switching_DefaultThreadCurrentUICulture_switches_the_strings()
    {
        var original = CultureInfo.DefaultThreadCurrentUICulture;
        var originalCurrent = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("ru-RU");
            Assert.Equal("\u041F\u0440\u0438\u043D\u044F\u0442\u044C", CrystalStrings.DialogAccept);

            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            Assert.Equal("Accept", CrystalStrings.DialogAccept);
        }
        finally
        {
            CultureInfo.DefaultThreadCurrentUICulture = original;
            CultureInfo.CurrentUICulture = originalCurrent;
        }
    }

    private static void WriteCulture(Action action)
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            action();
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }
}
