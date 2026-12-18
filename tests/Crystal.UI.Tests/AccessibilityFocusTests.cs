using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Аудит клавиатурного фокуса. Стиль не должен скрывать адорнер фокуса
/// (<c>FocusVisualStyle={x:Null}</c>) у элемента, который остаётся в tab-порядке
/// (<c>Focusable</c> / <c>IsTabStop</c> = True) и не рисует фокус сам
/// (PART_FocusRing + триггер IsKeyboardFocused / IsKeyboardFocusWithin) — иначе
/// фокус с клавиатуры невидим. Исключение — элементы вне tab-порядка
/// (IsTabStop/Focusable = False) и внутренние хосты (DialogHost, DrawerHost, WindowCommands).
/// </summary>
public class AccessibilityFocusTests
{
    private static readonly Regex _styleBlock =
        new(@"<Style\b[^>]*>.*?</Style>", RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex _key = new(@"x:Key=""([^""]+)""", RegexOptions.Compiled);

    [Fact]
    public void No_tabbable_style_hides_the_focus_visual_without_own_focus_ring()
    {
        var offenders = new List<string>();

        foreach (var file in Directory.EnumerateFiles(RepoPaths.ThemesDir, "*.xaml", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            foreach (Match m in _styleBlock.Matches(text))
            {
                var block = m.Value;
                if (!block.Contains("FocusVisualStyle=\"{x:Null}\"", StringComparison.Ordinal))
                    continue;

                var tabbable = block.Contains("Property=\"IsTabStop\" Value=\"True\"", StringComparison.Ordinal)
                    || block.Contains("Property=\"Focusable\" Value=\"True\"", StringComparison.Ordinal);
                if (!tabbable)
                    continue;

                var ownRing = block.Contains("PART_FocusRing", StringComparison.Ordinal)
                    || block.Contains("IsKeyboardFocused", StringComparison.Ordinal)
                    || block.Contains("IsKeyboardFocusWithin", StringComparison.Ordinal);
                if (ownRing)
                    continue;

                var key = _key.Match(block).Groups[1].Value;
                offenders.Add($"{Path.GetFileName(file)}: {(key.Length > 0 ? key : "(implicit)")}");
            }
        }

        Assert.True(offenders.Count == 0,
            "Tabbable styles hide the focus visual with no own focus ring:" +
            Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }
}
