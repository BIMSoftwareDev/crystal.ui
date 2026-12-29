using System.Globalization;
using Crystal.UI.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using System.IO;
using System.Reflection;
using System.Xml;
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
    public void Get_throws_for_whitespace_and_missing_keys()
    {
        // Round-16 F16-I18N-03: a missing or whitespace key is a programming error and
        // must fail loud instead of silently returning the key as its own translation.
        Assert.Throws<ArgumentException>(() => CrystalStrings.Get("  "));
        Assert.Throws<ArgumentException>(() => CrystalStrings.Get(null!));

        var missing = Assert.Throws<InvalidOperationException>(() => CrystalStrings.Get("Crystal.UI.Does.Not.Exist"));
        Assert.Contains("Crystal.UI.Does.Not.Exist", missing.Message);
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
    [InlineData("de-DE", "Akzeptieren", "Suchen…")]
    [InlineData("fr-FR", "Accepter", "Rechercher…")]
    [InlineData("it-IT", "Accetta", "Cerca…")]
    [InlineData("es-ES", "Aceptar", "Buscar…")]
    [InlineData("pt-PT", "Aceitar", "Pesquisar…")]
    [InlineData("pt-AO", "Aceitar", "Pesquisar…")]
    [InlineData("pt-BR", "Aceitar", "Pesquisar…")]
    [InlineData("pl-PL", "Akceptuj", "Szukaj…")]
    [InlineData("cs-CZ", "Přijmout", "Hledat…")]
    [InlineData("hu-HU", "Elfogad", "Keresés…")]
    [InlineData("ja-JP", "承認", "検索…")]
    [InlineData("ko-KR", "수락", "검색…")]
    [InlineData("zh-Hans", "接受", "搜索…")]
    [InlineData("zh-Hant", "接受", "搜尋…")]
    [InlineData("zh-CN", "接受", "搜索…")]
    [InlineData("zh-TW", "接受", "搜尋…")]
    [InlineData("zh-SG", "接受", "搜索…")]
    [InlineData("zh-HK", "接受", "搜尋…")]
    [InlineData("nl-NL", "Accepteren", "Zoeken…")]
    [InlineData("tr-TR", "Kabul et", "Ara…")]
    [InlineData("sv-SE", "Godkänn", "Sök…")]
    [InlineData("da-DK", "Accepter", "Søg…")]
    [InlineData("nb-NO", "Godta", "Søk…")]
    [InlineData("fi-FI", "Hyväksy", "Hae…")]
    [InlineData("nn-NO", "Accept", "Search…")]
    [InlineData("en-GB", "Accept", "Search…")]
    [InlineData("en-AU", "Accept", "Search…")]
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
        // Eight pt/pt-BR differing keys pinned both ways (round-14 F14-I18N-02; count corrected
        // in round-15 F15-I18N-05): a pt-BR slide back to PT-PT wording (aba -> separador,
        // senha -> palavra-passe, pin verbs) fails here instead of passing the parity guards.
        // Window.UnpinToolTip is identical in both cultures and DataGrid.EmptyText is the one
        // deliberately shared sentence; both are pinned identical here too.
        WriteCulture(() =>
        {
            CultureInfo.CurrentUICulture = new CultureInfo("pt-BR");
            Assert.Equal("Nenhum resultado encontrado.", CrystalStrings.ComboBoxNotFoundText);
            Assert.Equal("Mostrar senha", CrystalStrings.PasswordBoxShowPassword);
            Assert.Equal("Ocultar senha", CrystalStrings.PasswordBoxHidePassword);
            Assert.Equal("Fechar aba", CrystalStrings.TabCloseTab);
            Assert.Equal("Nova aba", CrystalStrings.TabNewTab);
            Assert.Equal("Rolar abas para trás", CrystalStrings.TabScrollBackward);
            Assert.Equal("Rolar abas para frente", CrystalStrings.TabScrollForward);
            Assert.Equal("Manter sempre na frente", CrystalStrings.WindowPinToolTip);
            Assert.Equal("Remover da frente", CrystalStrings.WindowUnpinToolTip);
            Assert.Equal("Nenhum dado para exibir.", CrystalStrings.DataGridEmptyText);

            CultureInfo.CurrentUICulture = new CultureInfo("pt-PT");
            Assert.Equal("Não foram encontrados resultados.", CrystalStrings.ComboBoxNotFoundText);
            Assert.Equal("Mostrar palavra-passe", CrystalStrings.PasswordBoxShowPassword);
            Assert.Equal("Ocultar palavra-passe", CrystalStrings.PasswordBoxHidePassword);
            Assert.Equal("Fechar separador", CrystalStrings.TabCloseTab);
            Assert.Equal("Novo separador", CrystalStrings.TabNewTab);
            Assert.Equal("Deslocar separadores para trás", CrystalStrings.TabScrollBackward);
            Assert.Equal("Deslocar separadores para a frente", CrystalStrings.TabScrollForward);
            Assert.Equal("Manter sempre à frente", CrystalStrings.WindowPinToolTip);
            Assert.Equal("Remover da frente", CrystalStrings.WindowUnpinToolTip);
            Assert.Equal("Nenhum dado para exibir.", CrystalStrings.DataGridEmptyText);
        });
    }

    [Fact]
    public void CrystalStrings_values_never_fall_back_to_key_names()
    {
        // Round-15 F15-I18N-06: a missing neutral key must never surface as the key name
        // itself. Every public string property is read under en-US and a satellite culture
        // and must be non-empty and different from every neutral key name.
        var neutral = ReadResx("Strings.resx");
        var keyNames = new HashSet<string>(neutral.Keys, StringComparer.Ordinal);
        var properties = typeof(CrystalStrings)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(p => p.PropertyType == typeof(string))
            .OrderBy(p => p.Name, StringComparer.Ordinal)
            .ToList();
        Assert.NotEmpty(properties);
        WriteCulture(() =>
        {
            foreach (var culture in new[] { "en-US", "de-DE" })
            {
                CultureInfo.CurrentUICulture = new CultureInfo(culture);
                foreach (var property in properties)
                {
                    var value = (string)property.GetValue(null)!;
                    Assert.False(string.IsNullOrWhiteSpace(value), $"{culture} {property.Name} is empty");
                    Assert.False(keyNames.Contains(value), $"{culture} {property.Name} leaked the resource key '{value}'");
                }
            }
        });
    }

    [Fact]
    public void CrystalStrings_reads_current_ui_culture()
    {
        WriteCulture(() =>
        {
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            Assert.Equal("Accept", CrystalStrings.DialogAccept);
            Assert.Equal("Search…", CrystalStrings.ComboBoxSearchHint);

            CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
            Assert.Equal("\u041F\u0440\u0438\u043D\u044F\u0442\u044C", CrystalStrings.DialogAccept);
            Assert.Equal("\u041F\u043E\u0438\u0441\u043A…", CrystalStrings.ComboBoxSearchHint);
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

    [Fact]
    public void Satellite_placeholders_match_the_neutral_resource()
    {
        // Placeholder guard (round-14 F14-I18N-09): positional reordering is legitimate for
        // translators, but every index must keep the neutral format specifier - a satellite
        // that swaps formats between indices (or drops/duplicates an index) corrupts numbers
        // silently because both rail arguments are ints. Compare index->format maps and
        // token counts, not bare index sets.
        var neutral = ReadResx("Strings.resx");
        var mismatches = new List<string>();
        foreach (var satellite in SatelliteFiles())
        {
            var values = ReadResx(satellite);
            foreach (var pair in neutral)
            {
                var expected = Placeholders(pair.Value);
                var actual = Placeholders(values[pair.Key]);
                var expectedFormats = PlaceholderFormats(expected);
                var actualFormats = PlaceholderFormats(actual);
                var sameFormats = expectedFormats.Count == actualFormats.Count &&
                    expectedFormats.All(kv => actualFormats.TryGetValue(kv.Key, out var format) && format == kv.Value);
                if (!sameFormats || expected.Count != actual.Count)
                {
                    mismatches.Add(
                        satellite + " " + pair.Key + ": [" + string.Join(",", expected.Select(t => t.Index + ":" + t.Format)) +
                        "] != [" + string.Join(",", actual.Select(t => t.Index + ":" + t.Format)) + "]");
                }
            }
        }

        Assert.True(mismatches.Count == 0,
            "Placeholder mismatches:" + Environment.NewLine + string.Join(Environment.NewLine, mismatches));
    }

    private static List<(string Index, string Format)> Placeholders(string value) =>
        Regex.Matches(value, @"\{(\d+)(?:\:([^{}]*))?\}")
            .Cast<Match>()
            .Select(m => (m.Groups[1].Value, m.Groups[2].Success ? m.Groups[2].Value : string.Empty))
            .ToList();

    private static Dictionary<string, string> PlaceholderFormats(List<(string Index, string Format)> tokens)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (index, format) in tokens)
        {
            map[index] = format;
        }

        return map;
    }


    [Fact]
    public void Rail_item_generic_name_uses_the_localized_positional_template()
    {
        // Wiring pin (round-14 F14-I18N-09): a rail item with no authored name falls back to
        // the localized positional template; invoke the synthesis seam directly and compare
        // against the neutral resource text (not the CrystalStrings accessor), so a wrong-key
        // wiring cannot pass tautologically.
        StaRunner.Run(() =>
        {
            var previousCulture = CultureInfo.CurrentCulture;
            var previousUiCulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
                var template = ReadResx("Strings.resx")["Navigation.RailItem"];
                var item = new FirstLevelNavigationItem();
                var toggle = new System.Windows.Controls.Primitives.ToggleButton();
                var method = typeof(NavigationRail).GetMethod(
                    "SynthesizeRailItemName",
                    BindingFlags.NonPublic | BindingFlags.Static);
                Assert.NotNull(method);
                var synthesized = (string)method!.Invoke(null, new object[] { item, toggle, 2, 7 })!;
                Assert.Equal(string.Format(CultureInfo.CurrentCulture, template, 3, 7), synthesized);
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
                CultureInfo.CurrentUICulture = previousUiCulture;
            }
        });
    }

    [Fact]
    public void Satellites_do_not_copy_the_neutral_english_text()
    {
        // Correct translations that are spelled exactly like the English neutral text.
        var allowList = new HashSet<string>(StringComparer.Ordinal)
        {
            "es:Dialog.Reject",
            "es:Dialog.ErrorTitle",
            "it:Dialog.Reject",
            // Language-invariant numeric format pattern "{0} / {1}" (round-15 F15-I18N-04):
            // identical in every satellite by design, not an untranslated copy.
            "cs:TextBox.CharacterCounterFormat",
            "da:TextBox.CharacterCounterFormat",
            "de:TextBox.CharacterCounterFormat",
            "es:TextBox.CharacterCounterFormat",
            "fi:TextBox.CharacterCounterFormat",
            "fr:TextBox.CharacterCounterFormat",
            "hu:TextBox.CharacterCounterFormat",
            "it:TextBox.CharacterCounterFormat",
            "ja:TextBox.CharacterCounterFormat",
            "ko:TextBox.CharacterCounterFormat",
            "nb:TextBox.CharacterCounterFormat",
            "nl:TextBox.CharacterCounterFormat",
            "pl:TextBox.CharacterCounterFormat",
            "pt:TextBox.CharacterCounterFormat",
            "pt-BR:TextBox.CharacterCounterFormat",
            "ru:TextBox.CharacterCounterFormat",
            "sv:TextBox.CharacterCounterFormat",
            "tr:TextBox.CharacterCounterFormat",
            "zh-Hans:TextBox.CharacterCounterFormat",
            "zh-Hant:TextBox.CharacterCounterFormat",
            // Punctuation-only banner name format "{0}: {1}" (round-19 F19-I18N-03):
            // identical in these cultures by design; fr/ja/zh carry their own
            // colon typography and are not copies.
            "cs:Banner.NameFormat",
            "da:Banner.NameFormat",
            "de:Banner.NameFormat",
            "es:Banner.NameFormat",
            "fi:Banner.NameFormat",
            "hu:Banner.NameFormat",
            "it:Banner.NameFormat",
            "ko:Banner.NameFormat",
            "nb:Banner.NameFormat",
            "nl:Banner.NameFormat",
            "pl:Banner.NameFormat",
            "pt-BR:Banner.NameFormat",
            "pt:Banner.NameFormat",
            "ru:Banner.NameFormat",
            "sv:Banner.NameFormat",
            "tr:Banner.NameFormat",
        };
        var neutral = ReadResx("Strings.resx");
        var copies = new List<string>();
        var exercised = new HashSet<string>(StringComparer.Ordinal);
        var satellites = SatelliteFiles();
        foreach (var satellite in satellites)
        {
            var culture = satellite.Substring(
                "Strings.".Length,
                satellite.Length - "Strings.".Length - ".resx".Length);
            foreach (var pair in ReadResx(satellite))
            {
                var entry = culture + ":" + pair.Key;
                if (pair.Value == neutral[pair.Key] && allowList.Contains(entry))
                    exercised.Add(entry);
                else if (pair.Value == neutral[pair.Key])
                    copies.Add(satellite + " " + pair.Key);
            }
        }

        Assert.True(copies.Count == 0,
            "Untranslated copies of the neutral text:" + Environment.NewLine + string.Join(Environment.NewLine, copies));

        // Round-16 F16-I18N-04: every allowlist entry must be exercised by an actual
        // copy, so a stale exemption cannot silently widen the untranslated surface;
        // the invariant-format entries must track the satellite count exactly.
        var stale = allowList.Except(exercised).OrderBy(e => e, StringComparer.Ordinal).ToList();
        Assert.True(stale.Count == 0,
            "Allowlist entries no satellite copy exercises anymore:" + Environment.NewLine + string.Join(Environment.NewLine, stale));
        Assert.Equal(
            satellites.Count,
            allowList.Count(e => e.EndsWith(":TextBox.CharacterCounterFormat", StringComparison.Ordinal)));
    }

    [Fact]
    public void Template_strings_follow_a_culture_switch()
    {
        StaRunner.Run(() =>
        {
            var previous = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-DE");
                var button = (Button)XamlReader.Load(XmlReader.Create(new StringReader(
                    "<Button xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" " +
                    "xmlns:loc=\"clr-namespace:Crystal.UI.Localization;assembly=Crystal.UI\" " +
                    "AutomationProperties.Name=\"{x:Static loc:CrystalStrings.WindowMinimize}\" />")));
                Assert.Equal("Minimieren", AutomationProperties.GetName(button));
            }
            finally
            {
                CultureInfo.CurrentUICulture = previous;
            }
        });
    }

    [Fact]
    public void Spot_fix_translations_stay_pinned()
    {
        // Spot fixes that the parity/no-copy guards cannot see (round-8 F8-I18N-07, round-9
        // F9-I18N-07/08): the pt password pair and Tab terminology, the hu caption verbs and
        // the tr password pair revert silently if the satellites drift.
        StaRunner.Run(() =>
        {
            var previousUiCulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("pt-PT");
                Assert.Equal("Mostrar palavra-passe", CrystalStrings.PasswordBoxShowPassword);
                Assert.Equal("Ocultar palavra-passe", CrystalStrings.PasswordBoxHidePassword);

                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("hu-HU");
                Assert.Equal("Kisebbítés", CrystalStrings.WindowMinimize);
                Assert.Equal("Nagyobbítás", CrystalStrings.WindowMaximize);

                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("pt-PT");
                Assert.Equal("Fechar separador", CrystalStrings.TabCloseTab);
                Assert.Equal("Deslocar separadores para a frente", CrystalStrings.TabScrollForward);
                Assert.Equal("Deslocar separadores para trás", CrystalStrings.TabScrollBackward);
                Assert.Equal("Novo separador", CrystalStrings.TabNewTab);
                Assert.Equal("Nenhum dado para exibir.", CrystalStrings.DataGridEmptyText);
                Assert.Equal("Manter sempre à frente", CrystalStrings.WindowPinToolTip);
                Assert.Equal("Remover da frente", CrystalStrings.WindowUnpinToolTip);

                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
                Assert.Equal("Şifreyi göster", CrystalStrings.PasswordBoxShowPassword);
                Assert.Equal("Şifreyi gizle", CrystalStrings.PasswordBoxHidePassword);

                // Round-21 F21-I18N-01: the selection line stays number-invariant for a count of 1
                // in the eight reworded satellites (plural participles read wrong for one item).
                AssertSelectionFormat("es-ES", "Selección: {0}");
                AssertSelectionFormat("it-IT", "Selezione: {0}");
                AssertSelectionFormat("pt-PT", "Seleção: {0}");
                AssertSelectionFormat("pt-BR", "Seleção: {0}");
                AssertSelectionFormat("tr-TR", "Seçim: {0}");
                AssertSelectionFormat("da-DK", "Valg: {0}");
                AssertSelectionFormat("nb-NO", "Valg: {0}");
                AssertSelectionFormat("sv-SE", "Val: {0}");
            }
            finally
            {
                CultureInfo.CurrentUICulture = previousUiCulture;
            }
        });
    }

    private static void AssertSelectionFormat(string culture, string expected)
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        Assert.Equal(expected, CrystalStrings.ActionbarSelectionFormat);
        Assert.Equal(expected.Replace("{0}", "1"), string.Format(CultureInfo.CurrentCulture, CrystalStrings.ActionbarSelectionFormat, 1));
    }

    [Fact]
    public void Progress_percentage_uses_the_culture_percent_pattern()
    {
        StaRunner.Run(() =>
        {
            var previousCulture = CultureInfo.CurrentCulture;
            var previousUiCulture = CultureInfo.CurrentUICulture;
            try
            {
                var turkish = CultureInfo.GetCultureInfo("tr-TR");
                CultureInfo.CurrentCulture = turkish;
                CultureInfo.CurrentUICulture = turkish;
                var progress = new ProgressControl { Maximum = 100, Value = 50, ShowPercentage = true };
                Assert.Equal("%50", progress.DisplayPercentage);
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
                CultureInfo.CurrentUICulture = previousUiCulture;
            }
        });
    }

    [Fact]
    public void Progress_custom_format_receives_the_0_to_100_scale()
    {
        // The custom-format branch receives the 0-100 percent value, not the 0-1 fraction
        // the default P0 branch formats (round-9 F9-I18N-04; docs/LOCALIZATION.md).
        StaRunner.Run(() =>
        {
            var previousCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                var progress = new ProgressControl { Maximum = 100, Value = 50, ShowPercentage = true, PercentageStringFormat = "{0:0\"%\"}" };
                Assert.Equal("50%", progress.DisplayPercentage);

                progress.PercentageStringFormat = "{0:0.#\"%\"}";
                progress.Value = 42.5;
                Assert.Equal("42.5%", progress.DisplayPercentage);
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
            }
        });
    }

    [Fact]
    public void Character_counter_uses_the_supplied_culture()
    {
        // Both counter branches format with the converter culture (round-9 F9-I18N-09):
        // ar-EG uses Arabic-Indic digits, so an InvariantCulture branch would visibly diverge.
        var arabic = CultureInfo.GetCultureInfo("ar-EG");
        var converter = TextBoxCharacterCounterConverter.Instance;
        // Expectations are built with the same culture instead of hard-coded glyphs: net48/NLS
        // digit shapes for ar-EG differ from modern .NET, but both converter branches must
        // agree with the supplied culture either way.
        Assert.Equal(string.Format(arabic, "{0} / {1}", 3, 5), converter.Convert(new object[] { "abc", 5 }, typeof(string), null, arabic));
        Assert.Equal(3.ToString(arabic), converter.Convert(new object[] { "abc", 0 }, typeof(string), null, arabic));
    }

    [Fact]
    public void CrystalStrings_get_literals_match_the_neutral_resx_keys()
    {
        // Round-21 F21-I18N-03: every Get("...") literal in CrystalStrings.cs is a neutral resx
        // key and every neutral key is read by exactly one literal, so a removed accessor
        // whose key stays behind (or a typo) fails here instead of rotting in 21 files.
        var source = File.ReadAllText(Path.Combine(RepoPaths.Root, "src", "Crystal.UI", "Localization", "CrystalStrings.cs"));
        var literals = new HashSet<string>(StringComparer.Ordinal);
        var at = 0;
        while ((at = source.IndexOf("Get(\"", at, StringComparison.Ordinal)) >= 0)
        {
            at += 5;
            var end = source.IndexOf('"', at);
            literals.Add(source.Substring(at, end - at));
            at = end + 1;
        }
        var neutralKeys = ReadResx("Strings.resx").Keys.ToHashSet(StringComparer.Ordinal);
        Assert.True(literals.SetEquals(neutralKeys),
            "Get literals vs neutral resx keys differ. Only in literals: " + string.Join(", ", literals.Except(neutralKeys))
            + ". Only in resx: " + string.Join(", ", neutralKeys.Except(literals)));
    }

    [Fact]
    public void Window_caption_names_come_from_the_localized_strings()
    {
        // The shipped template binds every caption name via x:Static CrystalStrings (round-7
        // F7-I18N-06): a materialized-window check would depend on which culture parsed the
        // template first in this process, so the guard pins the shipped binding instead —
        // the snippet test above proves the binding follows a culture switch.
        var xaml = File.ReadAllText(RepoPaths.ThemesFile("Window.xaml"));
        Assert.Contains("AutomationProperties.Name=\"{x:Static loc:CrystalStrings.WindowMinimize}\"", xaml);
        Assert.Contains("AutomationProperties.Name=\"{x:Static loc:CrystalStrings.WindowClose}\"", xaml);

        // Every AutomationProperties.Name site in the themes is a localized x:Static binding
        // or one of the allowlisted data/template bindings below (round-9 F9-I18N-05): a plain
        // English literal here would announce English to every culture.
        var allowlisted = new HashSet<string>(StringComparer.Ordinal)
        {
            "{Binding Label}",
            "{TemplateBinding CloseButtonToolTip}",
        };
        var offenders = new List<string>();
        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            foreach (Match match in Regex.Matches(text, "(?:AutomationProperties\\.Name|Property=\"AutomationProperties\\.Name\"\\s+Value)=\"([^\"]+)\""))
            {
                var value = match.Groups[1].Value;
                var localized = value.StartsWith("{x:Static loc:CrystalStrings.", StringComparison.Ordinal)
                    && value.EndsWith("}", StringComparison.Ordinal);
                if (!localized && !allowlisted.Contains(value))
                {
                    offenders.Add($"{Path.GetFileName(file)}: {value}");
                }
            }
        }

        Assert.True(offenders.Count == 0,
            "Non-localized AutomationProperties.Name sites in themes:" + Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }
}
