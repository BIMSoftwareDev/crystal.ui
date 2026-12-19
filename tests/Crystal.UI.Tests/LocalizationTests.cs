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

    [Fact]
    public void Russian_and_english_resources_declare_the_same_keys()
    {
        var ru = ReadResx("Strings.resx");
        var en = ReadResx("Strings.en.resx");

        Assert.NotEmpty(ru);
        Assert.Equal(
            ru.Keys.OrderBy(k => k, StringComparer.Ordinal),
            en.Keys.OrderBy(k => k, StringComparer.Ordinal));
        Assert.All(ru, kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), "empty ru value: " + kv.Key));
        Assert.All(en, kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), "empty en value: " + kv.Key));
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
    public void Neutral_resource_is_russian()
    {
        WriteCulture(() =>
        {
            CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
            Assert.Equal("\u041F\u0440\u0438\u043D\u044F\u0442\u044C", CrystalStrings.DialogAccept);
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
    public void Assembly_declares_russian_as_the_neutral_resources_language()
    {
        var attribute = typeof(CrystalStrings).Assembly
            .GetCustomAttribute<System.Resources.NeutralResourcesLanguageAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("ru", attribute!.CultureName);
    }

    [Fact]
    public void Switching_DefaultThreadCurrentUICulture_switches_the_strings()
    {
        var original = CultureInfo.DefaultThreadCurrentUICulture;
        var originalCurrent = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");
            Assert.Equal("Accept", CrystalStrings.DialogAccept);

            CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
            Assert.Equal("\u041F\u0440\u0438\u043D\u044F\u0442\u044C", CrystalStrings.DialogAccept);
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
