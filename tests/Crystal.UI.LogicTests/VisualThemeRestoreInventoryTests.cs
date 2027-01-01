using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>Round-22 F22-QA-10: a visual golden file that applies a theme must restore
/// it in a finally block (SetTheme(initial)), so a forgotten restore cannot
/// misattribute later golden failures to the wrong theme. Round-23 F23-QA-06 strengthens
/// the check from two file-wide substrings to brace tracking: the restore must sit inside
/// a finally block of the comment/string-stripped text. The definition site
/// (VisualTestHost.UseTheme) and the scene builder (DemoViewScene.Build, whose callers
/// restore) are the two pinned exclusions; they must stay present so a rename cannot
/// silently drop a file out of the inventory. Round-24 F24-QA-05 scope: visual golden
/// surfaces (Visual/ plus VisualRegressionTests.cs) plus the one pinned non-visual
/// themed file, StartupPerformanceTests.cs; other non-visual theme-setting tests stay
/// deliberately out of scope (no golden-pollution risk); the out-of-scope census is
/// pinned exactly in the first fact (round-25 F25-QA-04). Round-24 F24-QA-04: the
/// RunVisual adoption inventory below shares the visual enumeration.</summary>
public sealed class VisualThemeRestoreInventoryTests
{
    private static readonly string[] ExcludedFiles = ["DemoViewScene.cs", "VisualTestHost.cs"];

    [Fact]
    public void Visual_files_that_apply_a_theme_restore_it_in_finally()
    {
        var root = RepoRoot();
        var files = Directory.EnumerateFiles(Path.Combine(root, "tests", "Crystal.UI.Tests", "Visual"), "*.cs", SearchOption.AllDirectories)
            .Concat(new[]
            {
                Path.Combine(root, "tests", "Crystal.UI.Tests", "VisualRegressionTests.cs"),
                Path.Combine(root, "tests", "Crystal.UI.Tests", "StartupPerformanceTests.cs"),
            })
            .Where(File.Exists)
            .ToArray();

        // Round-26 F26-QA-03: the theme-call probe is stripped and whitespace-tolerant,
        // like the RunVisual detector below (spaced/newline forms count, strings do not).
        Assert.True(ContainsThemeCall("ThemeManager.SetTheme (initial);"));
        Assert.True(ContainsThemeCall("ThemeManager.SetTheme\n(initial);"));
        Assert.False(ContainsThemeCall("var s = \"SetTheme(\";"));
        Assert.False(ContainsThemeCall("// SetTheme(\nvar x = 1;"));
        var offenders = new List<string>();
        var themed = 0;
        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            if (ExcludedFiles.Contains(name, StringComparer.Ordinal))
                continue;

            var text = File.ReadAllText(file);
            if (!ContainsThemeCall(text))
                continue;

            themed++;
            if (!RestoresThemeInFinally(text))
                offenders.Add(name);
        }

        Assert.True(files.Length == 11,
            $"Theme-restore scan enumerated only {files.Length} visual files - the census is pinned exactly (round-27 F27-QA-07)");
        Assert.True(themed >= 5,
            $"Theme-restore scan enumerated only {themed} themed visual files - an emptied or moved tree must fail loud, not pass vacuously (round-22 F22-QA-10)");
        Assert.True(offenders.Count == 0,
            "Visual files apply a theme without a SetTheme(initial) restore inside a finally block: " + string.Join(", ", offenders));
        foreach (var excluded in ExcludedFiles)
        {
            Assert.Contains(files, f => string.Equals(Path.GetFileName(f), excluded, StringComparison.Ordinal));
        }

        // Round-24 F24-QA-05: the pinned non-visual themed file must stay enumerated.
        Assert.Contains(files, f => string.Equals(Path.GetFileName(f), "StartupPerformanceTests.cs", StringComparison.Ordinal));
        // Round-25 F25-QA-04: the out-of-scope census is pinned exactly - a new themed
        // root test file must join the list deliberately or this fact fails, so the
        // scope boundary cannot silently grow (the rationale stays no golden risk).
        var inScopeRoot = new HashSet<string>(StringComparer.Ordinal) { "StartupPerformanceTests.cs", "VisualRegressionTests.cs" };
        var outOfScopeThemed = new List<string>();
        var themedRoot = Path.Combine(root, "tests", "Crystal.UI.Tests");
        foreach (var file in Directory.EnumerateFiles(themedRoot, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Any(segment => segment is "bin" or "obj"))
            {
                continue;
            }

            // Round-28 F28-QA-04: the census walks the whole root tree recursively
            // (a themed Helpers/*.cs can no longer escape it), keyed by path
            // relative to the test root; the Visual subtree keeps its own exact
            // census above, so it stays out of this out-of-scope list.
            var relative = Path.GetRelativePath(themedRoot, file).Replace('\\', '/');
            if (relative.StartsWith("Visual/", StringComparison.Ordinal) || inScopeRoot.Contains(relative))
                continue;
            var text = File.ReadAllText(file);
            if (ContainsThemeCall(text))
                outOfScopeThemed.Add(relative);
        }

        outOfScopeThemed.Sort(StringComparer.Ordinal);
        Assert.Equal(new[]
        {
            "AccessibilityFocusTests.cs",
            "CloseSemanticsSlice15Tests.cs",
            "ComboBoxAssistSearchTests.cs",
            "ControlSmokeTests.cs",
            "CrystalWindowHeaderTests.cs",
            "DialogEntryPointsTests.cs",
            "DialogHostResolverTests.cs",
            "DialogHostSlice12BTests.cs",
            "DrawerHostFocusTests.cs",
            "DrawerHostSlice15Tests.cs",
            "NavigationFunnelTests.cs",
            "Slice12BControlTests.cs",
            "Slice15DComponentTests.cs",
            "Slice16ComponentTests.cs",
            "Slice21AnnouncementTests.cs",
            "Slice21InputFocusTests.cs",
            "SnackbarQueueTests.cs",
            "ThemeAffinitySlice15Tests.cs",
            "ThemeManagerTests.cs",
            "ThemeResourceReferenceTests.cs",
            "TreeViewSelectionTests.cs",
        }, outOfScopeThemed);
    }

    [Fact]
    public void RunVisual_adopted_at_every_visual_choke_point()
    {
        // Detector self-checks (round-24 F24-QA-04): bare Run( counts, RunVisual and
        // RunWithTimeout do not, and neither counts inside strings or comments.
        Assert.True(ContainsBareStaRun("StaRunner.Run(() => { });"));
        Assert.False(ContainsBareStaRun("StaRunner.RunVisual(() => { });"));
        Assert.False(ContainsBareStaRun("StaRunner.RunWithTimeout(() => { }, TimeSpan.FromSeconds(30));"));
        Assert.False(ContainsBareStaRun("var s = \"StaRunner.Run(\";"));
        Assert.False(ContainsBareStaRun("// StaRunner.Run(\nvar x = 1;"));
        // Round-25 F25-QA-03: a newline (or CRLF) before the '(' must not evade the detector.
        Assert.True(ContainsBareStaRun("StaRunner.Run\n(() => { });"));
        Assert.True(ContainsBareStaRun("StaRunner.Run\r\n(() => { });"));
        Assert.Equal(2, CountBareStaRuns("StaRunner.Run\n(() => { }); StaRunner.Run (x);"));

        var root = RepoRoot();
        var files = Directory.EnumerateFiles(Path.Combine(root, "tests", "Crystal.UI.Tests", "Visual"), "*.cs", SearchOption.AllDirectories)
            .Concat(new[] { Path.Combine(root, "tests", "Crystal.UI.Tests", "VisualRegressionTests.cs") })
            .Where(File.Exists)
            .ToArray();
        Assert.True(files.Length == 10,
            $"RunVisual scan enumerated only {files.Length} visual files - the census is pinned exactly (round-27 F27-QA-07)");

        var offenders = new List<string>();
        var runVisualCount = 0;
        foreach (var file in files)
        {
            var text = File.ReadAllText(file);
            if (ContainsBareStaRun(text))
                offenders.Add(Path.GetFileName(file));
            runVisualCount += CountOccurrences(StripCommentsAndStrings(text), "StaRunner.RunVisual");
        }

        Assert.True(runVisualCount == 16,
            $"RunVisual scan found {runVisualCount} call sites - the adoption count is pinned exactly (round-27 F27-QA-07)");
        Assert.True(offenders.Count == 0,
            "Visual files use unbounded StaRunner.Run( instead of RunVisual at a visual choke point: " + string.Join(", ", offenders));

        // Round-27 F27-QA-07: the bare StaRunner.Run( census over the root test files
        // is a ratchet ceiling (343 after the StartupPerformanceTests conversion) -
        // a new unbounded call site must adopt RunVisual/RunWithTimeout instead.
        var bareRunCount = 0;
        foreach (var file in Directory.EnumerateFiles(Path.Combine(root, "tests", "Crystal.UI.Tests"), "*.cs", SearchOption.AllDirectories)
            .Where(candidate => !candidate.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Any(segment => segment is "bin" or "obj")))
        {
            bareRunCount += CountBareStaRuns(File.ReadAllText(file));
        }

        Assert.True(bareRunCount <= 343,
            $"Bare StaRunner.Run( census grew to {bareRunCount} in the recursive root test tree - convert the new call site to RunVisual/RunWithTimeout instead (round-27 F27-QA-07; round-28 F28-QA-04: whitespace-tolerant probe, recursive scope)");

        // Round-25 F25-QA-03: the wrapper body itself is pinned - RunVisual must
        // delegate to the 30 s RunWithTimeout, not degrade to the unbounded Run.
        var staText = StripCommentsAndStrings(File.ReadAllText(
            Path.Combine(root, "tests", "Crystal.UI.Tests", "StaRunner.cs")));
        var bodyAt = staText.IndexOf("public static void RunVisual", StringComparison.Ordinal);
        Assert.True(bodyAt >= 0, "StaRunner.RunVisual declaration not found (round-25 F25-QA-03)");
        var body = staText.Substring(bodyAt, Math.Min(200, staText.Length - bodyAt));
        Assert.Contains("RunWithTimeout(action, TimeSpan.FromSeconds(30), caller)", body);
    }

    [Fact]
    public void Restore_inside_finally_counts()
        => Assert.True(RestoresThemeInFinally("try { UseTheme(v); } finally { ThemeManager.SetTheme(initial); }"));

    [Fact]
    public void Restore_outside_finally_does_not_count()
        => Assert.False(RestoresThemeInFinally("try { ThemeManager.SetTheme(initial); } finally { window.Close(); }"));

    [Fact]
    public void Restore_inside_a_string_does_not_count()
        => Assert.False(RestoresThemeInFinally("try { } finally { var s = \"SetTheme(initial)\"; }"));

    /// <summary>True when some finally block (brace-matched over the stripped text)
    /// contains the restore call. A restore elsewhere in the file, or one that only
    /// appears inside a comment or string literal, never counts (round-23 F23-QA-06).</summary>
    internal static bool RestoresThemeInFinally(string source)
    {
        var text = StripCommentsAndStrings(source);
        var index = 0;
        while (index < text.Length)
        {
            var at = text.IndexOf("finally", index, StringComparison.Ordinal);
            if (at < 0)
                return false;

            var after = at + "finally".Length;
            var beforeOk = at == 0 || !(char.IsLetterOrDigit(text[at - 1]) || text[at - 1] == '_');
            var afterOk = after >= text.Length || !(char.IsLetterOrDigit(text[after]) || text[after] == '_');
            if (!beforeOk || !afterOk)
            {
                index = at + 1;
                continue;
            }

            var open = text.IndexOf('{', after);
            if (open < 0)
                return false;

            var depth = 0;
            var end = -1;
            for (var i = open; i < text.Length; i++)
            {
                if (text[i] == '{')
                    depth++;
                else if (text[i] == '}' && --depth == 0)
                {
                    end = i;
                    break;
                }
            }

            if (end < 0)
                return false;

            if (text.Substring(open, end - open + 1).Contains("SetTheme(initial)"))
                return true;

            index = end + 1;
        }

        return false;
    }

    /// <summary>True when the comment/string-stripped text calls StaRunner.Run( directly
    /// (not RunVisual/RunWithTimeout). Visual golden facts must use RunVisual so a hang
    /// fails loud with a named timeout instead of stalling the leg (round-24 F24-QA-04).</summary>
    internal static bool ContainsBareStaRun(string source) => CountBareStaRuns(source) > 0;

    /// <summary>Round-28 F28-QA-04: counts direct StaRunner.Run( call sites through
    /// the same whitespace-tolerant, comment/string-stripped probe as the Visual
    /// detector, so the bare census cannot be evaded by formatting (a newline or
    /// spaces before the parenthesis counts exactly like the tight form).</summary>
    internal static int CountBareStaRuns(string source)
    {
        var text = StripCommentsAndStrings(source);
        var count = 0;
        var index = 0;
        while (index < text.Length)
        {
            var at = text.IndexOf("StaRunner.Run", index, StringComparison.Ordinal);
            if (at < 0)
                break;

            var probe = at + "StaRunner.Run".Length;
            while (probe < text.Length && (text[probe] == ' ' || text[probe] == '\t' || text[probe] == '\r' || text[probe] == '\n'))
                probe++;
            if (probe < text.Length && text[probe] == '(')
            {
                count++;
                index = probe + 1;
            }
            else
            {
                index = at + "StaRunner.Run".Length;
            }
        }

        return count;
    }

    /// <summary>True when the comment/string-stripped text calls SetTheme or UseTheme,
    /// tolerating whitespace (incl. newlines) before the parenthesis (round-26 F26-QA-03).</summary>
    internal static bool ContainsThemeCall(string source)
        => Regex.IsMatch(StripCommentsAndStrings(source), @"\b(SetTheme|UseTheme)\s*\(");

    private static int CountOccurrences(string text, string needle)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }

    // Removes C# comments and string/char literals (replaced by a space, newlines inside
    // block comments preserved) so braces inside prose or literals cannot disturb the
    // finally matching. Interpolation holes are tracked so a nested string inside a hole
    // cannot end the outer literal early; hole contents are dropped with the literal.
    internal static string StripCommentsAndStrings(string text)
    {
        var result = new StringBuilder(text.Length);
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == '/' && i + 1 < text.Length && text[i + 1] == '/')
            {
                while (i < text.Length && text[i] != '\n')
                    i++;
                result.Append(' ');
                continue;
            }

            if (text[i] == '/' && i + 1 < text.Length && text[i + 1] == '*')
            {
                i += 2;
                while (i + 1 < text.Length && !(text[i] == '*' && text[i + 1] == '/'))
                {
                    if (text[i] == '\n')
                        result.Append('\n');
                    i++;
                }

                i = Math.Min(i + 2, text.Length);
                result.Append(' ');
                continue;
            }

            var stringEnd = SkipStringLiteral(text, i);
            if (stringEnd > i)
            {
                i = stringEnd;
                result.Append(' ');
                continue;
            }

            if (text[i] == '\'')
            {
                var charEnd = SkipCharLiteral(text, i);
                if (charEnd > i)
                {
                    i = charEnd;
                    result.Append(' ');
                    continue;
                }
            }

            result.Append(text[i]);
            i++;
        }

        return result.ToString();
    }

    // Returns the index just past a string literal starting at i (with optional $/@
    // prefixes), or -1 when no string starts there. Raw strings are not used in the
    // scanned corpus and are treated as ordinary quotes.
    private static int SkipStringLiteral(string text, int i)
    {
        var j = i;
        var dollars = 0;
        var verbatim = false;
        while (j < text.Length && j - i < 3 && (text[j] == '$' || text[j] == '@'))
        {
            if (text[j] == '@')
                verbatim = true;
            else
                dollars++;
            j++;
        }

        if (j >= text.Length || text[j] != '"')
            return -1;

        j++;
        var holeDepth = 0;
        while (j < text.Length)
        {
            var c = text[j];
            if (holeDepth > 0)
            {
                if (c == '{')
                {
                    holeDepth++;
                    j++;
                    continue;
                }

                if (c == '}')
                {
                    holeDepth--;
                    j++;
                    continue;
                }

                var nested = SkipStringLiteral(text, j);
                if (nested > j)
                {
                    j = nested;
                    continue;
                }

                if (c == '/' && j + 1 < text.Length && (text[j + 1] == '/' || text[j + 1] == '*'))
                {
                    j = SkipComment(text, j);
                    continue;
                }

                if (c == '\'')
                {
                    var charEnd = SkipCharLiteral(text, j);
                    if (charEnd > j)
                    {
                        j = charEnd;
                        continue;
                    }
                }

                j++;
                continue;
            }

            if (!verbatim && c == '\\')
            {
                j += 2;
                continue;
            }

            if (c == '"')
            {
                if (verbatim && j + 1 < text.Length && text[j + 1] == '"')
                {
                    j += 2;
                    continue;
                }

                return j + 1;
            }

            if (dollars > 0 && c == '{')
            {
                if (j + 1 < text.Length && text[j + 1] == '{')
                {
                    j += 2;
                    continue;
                }

                holeDepth = 1;
                j++;
                continue;
            }

            j++;
        }

        return -1;
    }

    private static int SkipComment(string text, int i)
    {
        if (text[i + 1] == '/')
        {
            var j = i + 2;
            while (j < text.Length && text[j] != '\n')
                j++;
            return j;
        }

        var k = i + 2;
        while (k + 1 < text.Length && !(text[k] == '*' && text[k + 1] == '/'))
            k++;
        return Math.Min(k + 2, text.Length);
    }

    private static int SkipCharLiteral(string text, int i)
    {
        var j = i + 1;
        while (j < text.Length)
        {
            if (text[j] == '\\')
            {
                j += 2;
                continue;
            }

            if (text[j] == '\'')
                return j + 1;
            if (text[j] == '\n')
                return -1;
            j++;
        }

        return -1;
    }

    private static string RepoRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            while (dir is not null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }
        }

        throw new DirectoryNotFoundException("Crystal.UI.slnx not found above the test host directory");
    }
}
