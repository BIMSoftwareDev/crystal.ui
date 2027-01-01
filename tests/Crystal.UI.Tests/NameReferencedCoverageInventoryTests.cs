using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Crystal.UI.Theming;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Name-referenced coverage inventory guard (round-14 F14-QA-03, honestly relabelled
/// round-15 F15-QA-02, nested-complete since round-16 F16-QA-01): recomputes the
/// name-reference scan behind docs/EXECUTED-COVERAGE.md from the built assembly and
/// fails when the snapshot-only set drifts from the pinned list, so a new public type
/// cannot silently join the snapshot-only tail. The universe is every exported type
/// including nested ones, keyed by full name; a type counts as referenced by a qualified
/// mention (full name or an Outer.Inner suffix), or - when its simple name is unique
/// in the universe - by the simple name alone. Collision groups (simple names shared by
/// more than one type), the universe/nested counts and the snapshot-only count are
/// pinned in code, so a new nested or colliding type breaks a pin instead of hiding
/// inside a collapsed simple name. The corpus is comment/string-stripped test source: a
/// type named only in a comment or a string literal no longer counts as referenced, and
/// names inside interpolation holes are dropped with the literal. This measures name
/// references, not execution. The snapshot generator and this file are excluded from
/// the scan text, mirroring the inventory doc.
    /// </summary>
public class NameReferencedCoverageInventoryTests
{

    // Universe pins (round-16 F16-QA-01): recomputed from the assembly on every leg.
    // The snapshot-only full count is pins on unreferenced types (unique-simple subset in
    // the doc plus any colliding types); today there are no collision groups, so the doc
    // list and the full count coincide.
    private const int ExpectedExportedTypeCount = 251;
    private const int ExpectedNestedTypeCount = 21;
    // Round-27 27-C: 149 -> 148; the whitespace visibility fact now name-references
    // ObjectNotNullOrEmptyToVisibilityConverter, which leaves the snapshot-only set
    // (CI run 53150581503 computed 148 against the stale pin 149).
    // Round-28 28-A: 148 -> 146; the whitespace facts now name-reference
    // GroupBoxAssist and TextVisibilityConverter (CI run 53180364464 computed 146
    // against the stale pin 148).
    private const int ExpectedSnapshotOnlyTypeCount = 146;
    private static readonly string[] ExpectedCollisionGroups = [];
    private static string RepoRoot()
    {
        // The test host can run from the SDK folder, so walking up from the base
        // directory never reaches the checkout there; the working directory does.
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = new DirectoryInfo(start);
            for (var i = 0; i < 12 && dir is not null; i++, dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")) &&
                    Directory.Exists(Path.Combine(dir.FullName, "tests")))
                {
                    return dir.FullName;
                }
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory} or {Directory.GetCurrentDirectory()}");
    }

    [Fact]
    public void Snapshot_only_public_types_match_the_checked_in_inventory()
    {
        var root = RepoRoot();

        // The XAML-generated internal helper (XamlGeneratedNamespace) is compiler output,
        // not public surface - the public-API snapshot carries no entry for it either
        // (round-16 QA-01 fix after the first CI run: runtime universe 288 vs pinned 287).
        var exportedTypes = typeof(CrystalTheme).Assembly.GetExportedTypes()
            .Where(type => type.Namespace != "XamlGeneratedNamespace");
        var universe = exportedTypes.Select(NormalizeFullName).ToArray();
        var nestedCount = exportedTypes.Count(type => type.IsNested);
        Assert.True(universe.Length == ExpectedExportedTypeCount,
            $"Exported type universe drift: computed {universe.Length}, pinned {ExpectedExportedTypeCount} - a type was added or removed; update the pins and the inventory deliberately");
        Assert.True(nestedCount == ExpectedNestedTypeCount,
            $"Nested exported type count drift: computed {nestedCount}, pinned {ExpectedNestedTypeCount}");

        var simpleNames = universe.Select(FullNameSimpleName).ToArray();
        var collisionGroups = simpleNames.GroupBy(s => s, StringComparer.Ordinal)
            .Where(g => g.Count() > 1).Select(g => g.Key).OrderBy(s => s, StringComparer.Ordinal).ToArray();
        Assert.True(collisionGroups.SequenceEqual(ExpectedCollisionGroups, StringComparer.Ordinal),
            $"Simple-name collision groups drift: computed [{string.Join(", ", collisionGroups)}], pinned [{string.Join(", ", ExpectedCollisionGroups)}]");
        var uniqueSimpleNames = new HashSet<string>(
            simpleNames.GroupBy(s => s, StringComparer.Ordinal).Where(g => g.Count() == 1).Select(g => g.Key),
            StringComparer.Ordinal);

        // TemplateHost product sources never credit references (round-21 F21-QA-07): the
        // host project directory carries no .cs of its own today (its compiled template
        // files live under templates/), and host-only code must not mask snapshot-only
        // surface if that ever changes.
        var texts = Directory.EnumerateFiles(Path.Combine(root, "tests"), "*.cs", SearchOption.AllDirectories)
            .Where(file =>
            {
                // Round-28 F28-QA-06: exclusions are repo-relative paths, not any
                // file that happens to share a name or a path segment somewhere in
                // the tree; bin/obj segments stay excluded as build output.
                var relative = Path.GetRelativePath(root, file).Replace('\\', '/');
                return relative != "tests/Crystal.UI.Tests/PublicApiSnapshotTests.cs" &&
                       relative != "tests/Crystal.UI.Tests/NameReferencedCoverageInventoryTests.cs" &&
                       !relative.StartsWith("tests/Crystal.UI.TemplateHost/", StringComparison.Ordinal) &&
                       !file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                           .Any(segment => segment is "bin" or "obj");
            })
            .Select(file => StripCommentsAndStrings(File.ReadAllText(file)));
        var blob = string.Join("\n", texts);

        var snapshotOnly = universe
            .Where(fullName => !IsReferenced(fullName, blob, uniqueSimpleNames))
            .OrderBy(fullName => fullName, StringComparer.Ordinal)
            .ToArray();
        Assert.True(snapshotOnly.Length == ExpectedSnapshotOnlyTypeCount,
            $"Snapshot-only type count drift: computed {snapshotOnly.Length}, pinned {ExpectedSnapshotOnlyTypeCount}. First snapshot-only: [{string.Join(", ", snapshotOnly.Take(20))}]");

        var computed = snapshotOnly.Select(FullNameSimpleName).Where(uniqueSimpleNames.Contains)
            .Distinct(StringComparer.Ordinal).OrderBy(name => name, StringComparer.Ordinal).ToArray();

        // Count/doc equivalence (round-21 F21-QA-07): with no pinned collision groups the
        // unique-name doc list must account for every snapshot-only type; a collision
        // making it a proper subset fails here instead of drifting silently.
        Assert.True(computed.Length == snapshotOnly.Length,
            $"Snapshot-only count/doc equivalence broken: computed {computed.Length} unique names for {snapshotOnly.Length} types - a simple-name collision entered the set; pin the collision group deliberately (ExpectedCollisionGroups) and redesign the doc list");

        var docLines = File.ReadAllLines(Path.Combine(root, "docs", "EXECUTED-COVERAGE.md"));
        var start = Array.IndexOf(docLines, "## Snapshot-only types (pinned by NameReferencedCoverageInventoryTests)");
        Assert.True(start >= 0, "docs/EXECUTED-COVERAGE.md lacks the pinned snapshot-only section");
        var pinned = new List<string>();
        for (var i = start + 1; i < docLines.Length && !docLines[i].StartsWith("## ", StringComparison.Ordinal); i++)
        {
            var line = docLines[i].Trim();
            if (line.Length > 0)
            {
                pinned.Add(line);
            }
        }

        Assert.True(pinned.SequenceEqual(computed, StringComparer.Ordinal),
            $"Snapshot-only inventory drift (docs/EXECUTED-COVERAGE.md). Only in doc: [{string.Join(", ", pinned.Except(computed).Take(20))}]. Only computed: [{string.Join(", ", computed.Except(pinned).Take(20))}]. Counts: doc={pinned.Count}, computed={computed.Length}. Execute the name-reference scan and update the doc deliberately");
        // Round-25 F25-ARCH-04: the triage breakdown in the doc header is machine-pinned -
        // event-args shapes + other shape-only types + behavioral candidates must sum to
        // the pinned list, every behavioral candidate must be in the pinned set, and the
        // six pure dialog/window shapes must stay out of the behavioral list.
        var docText = string.Join("\n", docLines);
        var triage = Regex.Match(docText, @"(\d+) event-args shapes and (\d+) other shape-only types.*?against (\d+) behavioral candidates", RegexOptions.Singleline);
        Assert.True(triage.Success, "docs/EXECUTED-COVERAGE.md lacks the snapshot-only triage sentence (round-25 F25-ARCH-04)");
        var behStart = Array.FindIndex(docLines, l => l.StartsWith("Behavioral candidates:", StringComparison.Ordinal));
        Assert.True(behStart >= 0, "docs/EXECUTED-COVERAGE.md lacks the behavioral-candidates list");
        var behLines = new List<string>();
        for (var i = behStart; i < docLines.Length && docLines[i].Length > 0; i++)
            behLines.Add(docLines[i]);
        var behavioral = Regex.Matches(string.Join("\n", behLines), "`([^`]+)`").Select(m => m.Groups[1].Value).ToArray();
        // Round-26 F26-CON-06: the triage list itself is duplicate-free, so a
        // duplicate/omission swap cannot hide behind the quoted-count arithmetic.
        Assert.True(behavioral.Length == behavioral.Distinct(StringComparer.Ordinal).Count(),
            "Triage drift: behavioral candidate list carries duplicate entries");
        var eventArgsCount = computed.Count(n => n.EndsWith("EventArgs", StringComparison.Ordinal));
        Assert.True(int.Parse(triage.Groups[1].Value) == eventArgsCount,
            $"Triage drift: doc quotes {triage.Groups[1].Value} event-args shapes, pinned list has {eventArgsCount}");
        Assert.True(int.Parse(triage.Groups[3].Value) == behavioral.Length,
            $"Triage drift: doc quotes {triage.Groups[3].Value} behavioral candidates, list carries {behavioral.Length}");
        Assert.True(int.Parse(triage.Groups[1].Value) + int.Parse(triage.Groups[2].Value) + int.Parse(triage.Groups[3].Value) == computed.Length,
            $"Triage drift: {triage.Groups[1].Value}+{triage.Groups[2].Value}+{triage.Groups[3].Value} does not sum to the pinned {computed.Length} snapshot-only types");
        foreach (var name in behavioral)
            Assert.Contains(name, computed);
        foreach (var pure in new[] { "DialogClosedEventHandler", "DialogClosingEventHandler", "DialogOpenedEventHandler", "DialogLevelType", "DialogHostControlOptions", "CrystalWindowBannerOptions" })
            Assert.DoesNotContain(pure, behavioral);
        // Round-28 F28-QA-06: the three triage categories are pinned as explicit
        // lists, so reclassifying a type between kinds (behavioral <-> shape-only)
        // fails here even when the counts, the identity list and the sum stay green.
        var expectedBehavioral = new[]
        {
            "BooleanConverter",
            "CoalesceValueConverter",
            "ContentToElementVerticalAlignmentConverter",
            "CornerRadiusOffsetConverter",
            "CrystalTabControl",
            "CrystalTabControlAutomationPeer",
            "CrystalWindowCommands",
            "CrystalWindowCommandsItem",
            "DataGridValueToVisibilityConverter",
            "DialogHostOpenDialogCommandDataContextSource",
            "DialogSession",
            "ElevationMarginConverter",
            "ExpanderHeaderCornerRadiusConverter",
            "FirstValidationErrorConverter",
            "GroupBoxHeaderCornerRadiusConverter",
            "IModalHost",
            "ISnackbarMessageQueue",
            "InverseBooleanToVisibilityConverter",
            "ListViewAssist",
            "ListViewItemAssist",
            "OverscrollBehavior",
            "PasswordBoxAssist",
            "ResizeGripAssist",
            "ScrollViewerAssist",
            "SnackbarMessageTypeConverter",
            "TextBlockAssist",
            "ToolTipMaxWidthResolverConverter",
            "ToolTipObjectResolverConverter",
            "TransitionAssist",
            "TreeItemsCollapseDecorator",
            "ValidationAssist",
            "VerticalAlignmentConverter"
        };
        Assert.True(behavioral.SequenceEqual(expectedBehavioral, StringComparer.Ordinal),
            $"Triage drift: behavioral candidate list differs from the pinned list. Only in doc: [{string.Join(", ", behavioral.Except(expectedBehavioral).Take(20))}]. Only pinned: [{string.Join(", ", expectedBehavioral.Except(behavioral).Take(20))}]");
        var expectedEventArgs = new[]
        {
            "BannerClosingEventArgs",
            "DialogClosedEventArgs",
            "DialogClosingEventArgs",
            "DialogOpenedEventArgs",
            "DrawerClosedEventArgs",
            "DrawerClosingEventArgs",
            "DrawerOpenedEventArgs",
            "NavigationItemSelectedEventArgs",
            "SnackbarMessageEventArgs",
            "TabItemClosedEventArgs",
            "TabItemClosingEventArgs",
            "TagClosingEventArgs",
            "TreeViewItemCheckedChangedEventArgs",
            "WillSelectNavigationItemEventArgs"
        };
        var computedEventArgs = computed.Where(n => n.EndsWith("EventArgs", StringComparison.Ordinal)).ToArray();
        Assert.True(computedEventArgs.SequenceEqual(expectedEventArgs, StringComparer.Ordinal),
            $"Triage drift: event-args list differs from the pinned list. Only computed: [{string.Join(", ", computedEventArgs.Except(expectedEventArgs).Take(20))}]. Only pinned: [{string.Join(", ", expectedEventArgs.Except(computedEventArgs).Take(20))}]");
        var expectedShapeOnly = new[]
        {
            "AcceptButtonType",
            "ActionbarAutomationPeer",
            "Arc",
            "BadgePlacementMode",
            "BannerClosingEventHandler",
            "BannerColor",
            "BannerLayout",
            "BannerSize",
            "BannerVariant",
            "BaseNavigationItem",
            "Bottom",
            "CheckBoxContentPlacement",
            "CheckBoxSize",
            "ComboBoxSize",
            "ComboBoxState",
            "CrystalButtonSize",
            "CrystalDisplayPaletteColor",
            "CrystalProgressSize",
            "CrystalProgressVariant",
            "CrystalTabSize",
            "CrystalTabVariant",
            "CrystalTreeSize",
            "CrystalTreeVariant",
            "CrystalWindowBannerOptions",
            "DataGridDensity",
            "DataGridHeaderPanel",
            "DialogClosedEventHandler",
            "DialogClosingEventHandler",
            "DialogHostControlOptions",
            "DialogLevelType",
            "DialogOpenedEventHandler",
            "DisplayPaletteBrushExtension",
            "DividerHeaderPlacement",
            "DividerLine",
            "DividerLineStyle",
            "Easings",
            "ExpanderHeaderToggleButton",
            "ExpanderToggleKind",
            "ExpanderTogglePlacement",
            "FocusVisual",
            "Fonts",
            "LabelPlacement",
            "ListSortDirectionIndicator",
            "MathOperation",
            "NavigationItemSelectedCallback",
            "NavigationItemSelectedEventHandler",
            "NotSelectableNavigationItem",
            "PackIconContainerColor",
            "PackIconContainerShape",
            "PackIconContainerSize",
            "PackIconContainerSurface",
            "PackIconContainerVariant",
            "PackIconExtension",
            "PackIconFlipOrientation",
            "PackIconImageExtension",
            "PackIconKindExtensions",
            "Paddings",
            "Palette",
            "PaletteBrushExtension",
            "PopupBoxPlacementMode",
            "PopupEx",
            "PopupOffsetAxis",
            "PropertyChangeNotifier",
            "RadioButtonContentPlacement",
            "RadioButtonSize",
            "ResizableTextBox",
            "ResizeDirection",
            "ResizeGripCorner",
            "ResizeGripDirection",
            "ResizeGripMode",
            "ResizeGripSize",
            "ResizeGripVariant",
            "Right",
            "ScrollBarPlacement",
            "SecondLevelNavigationItem",
            "Shadows",
            "Sizes",
            "SnackbarActionButtonPlacementMode",
            "SnackbarAppearance",
            "SnackbarHelper",
            "SnackbarMessageEventHandler",
            "SnackbarOptions",
            "SnackbarPlacement",
            "SnackbarSlideDirection",
            "Snackbars",
            "Spacing",
            "Strokes",
            "TabCloseButtonDisplay",
            "TabItemExAutomationPeer",
            "TagClosingEventHandler",
            "TagSize",
            "TextBoxSize",
            "TextBoxState",
            "ToolTipAlignment",
            "ToolTipPlacement",
            "ToolTipTimings",
            "ToolTipVariant",
            "TreeTrailingContentDisplay",
            "WillSelectNavigationItemCallbackAsync",
            "WillSelectNavigationItemEventHandler"
        };
        var computedShapeOnly = computed
            .Where(n => !expectedBehavioral.Contains(n) && !n.EndsWith("EventArgs", StringComparison.Ordinal))
            .OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(computedShapeOnly.SequenceEqual(expectedShapeOnly, StringComparer.Ordinal),
            $"Triage drift: shape-only list differs from the pinned list. Only computed: [{string.Join(", ", computedShapeOnly.Except(expectedShapeOnly).Take(20))}]. Only pinned: [{string.Join(", ", expectedShapeOnly.Except(computedShapeOnly).Take(20))}]");
        Assert.True(int.Parse(triage.Groups[2].Value) == expectedShapeOnly.Length,
            $"Triage drift: doc quotes {triage.Groups[2].Value} other shape-only types, pinned list carries {expectedShapeOnly.Length}");
        Assert.NotEmpty(computed);
    }

    [Fact]
    public void Disabled_preprocessor_regions_do_not_credit_references()
    {
        // Round-22 F22-QA-11 synthetic case (this file is excluded from the corpus scan,
        // so the fake names below cannot credit real types): a name mentioned only under
        // !CRYSTAL_GOLDENS is stripped for the net10 symbol set, the enabled branch stays.
        var text = "#if !CRYSTAL_GOLDENS\nDisabledRegionOnlyTypeName\n#endif\n#if CRYSTAL_GOLDENS\nEnabledRegionTypeName\n#endif\n";
        var stripped = StripCommentsAndStrings(text);
        Assert.DoesNotContain("DisabledRegionOnlyTypeName", stripped);
        Assert.Contains("EnabledRegionTypeName", stripped);
    }

    private static string NormalizeFullName(Type type)
    {
        var fullName = (type.FullName ?? type.Name).Replace('+', '.');
        return Regex.Replace(fullName, @"`\d+", "");
    }

    private static string FullNameSimpleName(string fullName)
    {
        var separator = fullName.LastIndexOf('.');
        return separator >= 0 ? fullName.Substring(separator + 1) : fullName;
    }

    private static bool IsReferenced(string fullName, string blob, HashSet<string> uniqueSimpleNames)
    {
        // Qualified mention (round-16 F16-QA-01): the full name or any suffix with at least
        // two segments ("Outer.Inner" for a nested type) counts regardless of collisions.
        // Anchored at both ends since round-21 F21-QA-07 so a suffix cannot match mid
        // qualified-name (Other.Outer.Inner does not credit Outer.Inner).
        var segments = fullName.Split('.');
        for (var take = segments.Length; take >= 2; take--)
        {
            var candidate = string.Join(".", segments.Skip(segments.Length - take));
            if (Regex.IsMatch(blob, @"(?<![A-Za-z0-9_.])" + Regex.Escape(candidate) + @"(?![A-Za-z0-9_])"))
                return true;
        }

        var simpleName = FullNameSimpleName(fullName);
        return uniqueSimpleNames.Contains(simpleName)
               && Regex.IsMatch(blob, @"(?<![A-Za-z0-9_.])" + Regex.Escape(simpleName) + @"(?![A-Za-z0-9_])");
    }


    // Net10-leg preprocessor symbols (round-22 F22-QA-11): the constants the single
    // net10.0-windows test leg defines (tests/Crystal.UI.Tests.csproj). Regions under
    // guards that are false for this set must not credit a type reference, or a type
    // mentioned only in dead-for-net10 code would hide from the snapshot-only list.
    private static readonly Dictionary<string, bool> Net10PreprocessorSymbols = new(StringComparer.Ordinal)
    {
        ["CRYSTAL_GOLDENS"] = true,
        ["CRYSTAL_VMTESTS"] = true,
    };

    // Drops lines inside preprocessor regions that are disabled for the net10 symbol
    // set (simple #if/#elif/#else/#endif forms: identifiers, !, &&, ||, parentheses
    // and ==/!= against true/false; unknown symbols are false). Directive lines are
    // dropped too. This runs before comment/string stripping; a directive-looking
    // line inside a literal would be misread, which the bounded corpus forms avoid.
    internal static string StripDisabledPreprocessorRegions(string text)
    {
        var result = new StringBuilder(text.Length);
        var stack = new List<(bool ParentActive, bool BranchTaken, bool Active)>();
        foreach (var rawLine in text.Split('\n'))
        {
            var line = rawLine.TrimEnd('\r');
            var trimmed = line.Trim();
            var directive = PreprocessorDirective(trimmed);
            if (directive is null)
            {
                if (stack.Count == 0 || stack[^1].Active)
                    result.Append(line).Append('\n');
                else
                    result.Append('\n');
                continue;
            }

            result.Append('\n');
            switch (directive.Value.Kind)
            {
                case "if":
                {
                    var parentActive = stack.Count == 0 || stack[^1].Active;
                    var active = parentActive && EvaluatePreprocessorExpression(directive.Value.Expression);
                    stack.Add((parentActive, active, active));
                    break;
                }
                case "elif":
                {
                    if (stack.Count == 0)
                        break;
                    var top = stack[^1];
                    var active = top.ParentActive && !top.BranchTaken
                                 && EvaluatePreprocessorExpression(directive.Value.Expression);
                    stack[^1] = (top.ParentActive, top.BranchTaken || active, active);
                    break;
                }
                case "else":
                {
                    if (stack.Count == 0)
                        break;
                    var top = stack[^1];
                    var active = top.ParentActive && !top.BranchTaken;
                    stack[^1] = (top.ParentActive, true, active);
                    break;
                }
                case "endif":
                {
                    if (stack.Count > 0)
                        stack.RemoveAt(stack.Count - 1);
                    break;
                }
            }
        }

        return result.ToString();
    }

    private static (string Kind, string Expression)? PreprocessorDirective(string trimmed)
    {
        if (!trimmed.StartsWith("#", StringComparison.Ordinal))
            return null;

        var rest = trimmed[1..].TrimStart();
        foreach (var kind in new[] { "if", "elif", "else", "endif" })
        {
            if (rest.StartsWith(kind, StringComparison.Ordinal)
                && (rest.Length == kind.Length || !char.IsLetterOrDigit(rest[kind.Length])))
            {
                var expression = rest[kind.Length..].Trim();
                var commentAt = expression.IndexOf("//", StringComparison.Ordinal);
                if (commentAt >= 0)
                    expression = expression[..commentAt].Trim();
                return (kind, expression);
            }
        }

        return null;
    }

    private static bool EvaluatePreprocessorExpression(string expression)
    {
        var pos = 0;
        var value = ParsePreprocessorOr(expression, ref pos);
        SkipPreprocessorSpace(expression, ref pos);
        return pos >= expression.Length && value;
    }

    private static bool ParsePreprocessorOr(string text, ref int pos)
    {
        var value = ParsePreprocessorAnd(text, ref pos);
        while (true)
        {
            SkipPreprocessorSpace(text, ref pos);
            if (!MatchPreprocessor(text, ref pos, "||"))
                return value;
            value = ParsePreprocessorAnd(text, ref pos) || value;
        }
    }

    private static bool ParsePreprocessorAnd(string text, ref int pos)
    {
        var value = ParsePreprocessorUnary(text, ref pos);
        while (true)
        {
            SkipPreprocessorSpace(text, ref pos);
            if (!MatchPreprocessor(text, ref pos, "&&"))
                return value;
            value = ParsePreprocessorUnary(text, ref pos) && value;
        }
    }

    private static bool ParsePreprocessorUnary(string text, ref int pos)
    {
        SkipPreprocessorSpace(text, ref pos);
        if (MatchPreprocessor(text, ref pos, "!") && !MatchPreprocessor(text, ref pos, "="))
            return !ParsePreprocessorUnary(text, ref pos);
        return ParsePreprocessorPrimary(text, ref pos);
    }

    private static bool ParsePreprocessorPrimary(string text, ref int pos)
    {
        SkipPreprocessorSpace(text, ref pos);
        if (pos < text.Length && text[pos] == '(')
        {
            pos++;
            var parenthesized = ParsePreprocessorOr(text, ref pos);
            SkipPreprocessorSpace(text, ref pos);
            if (pos < text.Length && text[pos] == ')')
                pos++;
            return parenthesized;
        }

        var start = pos;
        while (pos < text.Length && (char.IsLetterOrDigit(text[pos]) || text[pos] == '_'))
            pos++;
        var identifier = text[start..pos];
        var value = PreprocessorSymbolValue(identifier);
        SkipPreprocessorSpace(text, ref pos);
        if (MatchPreprocessor(text, ref pos, "=="))
            return value == ParsePreprocessorPrimary(text, ref pos);
        if (MatchPreprocessor(text, ref pos, "!="))
            return value != ParsePreprocessorPrimary(text, ref pos);
        return value;
    }

    private static bool PreprocessorSymbolValue(string identifier) => identifier switch
    {
        "true" => true,
        "false" => false,
        _ => Net10PreprocessorSymbols.TryGetValue(identifier, out var value) && value,
    };

    private static void SkipPreprocessorSpace(string text, ref int pos)
    {
        while (pos < text.Length && char.IsWhiteSpace(text[pos]))
            pos++;
    }

    private static bool MatchPreprocessor(string text, ref int pos, string token)
    {
        if (pos + token.Length <= text.Length
            && string.CompareOrdinal(text, pos, token, 0, token.Length) == 0)
        {
            pos += token.Length;
            return true;
        }

        return false;
    }

    // Removes C# comments and string/char literals (replaced by a space, newlines inside
    // block comments preserved) so a type name mentioned only in prose or a literal does
    // not count as referenced (round-15 F15-QA-02). Interpolation holes are tracked
    // (round-16 F16-QA-03) so a nested string, char literal or brace inside a hole cannot
    // end the outer literal early; hole contents are still dropped with the literal.
    internal static string StripCommentsAndStrings(string text)
    {
        text = StripDisabledPreprocessorRegions(text);
        var result = new StringBuilder(text.Length);
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == '/' && i + 1 < text.Length && (text[i + 1] == '/' || text[i + 1] == '*'))
            {
                if (text[i + 1] == '/')
                {
                    while (i < text.Length && text[i] != '\n')
                        i++;
                }
                else
                {
                    i += 2;
                    while (i + 1 < text.Length && !(text[i] == '*' && text[i + 1] == '/'))
                    {
                        if (text[i] == '\n')
                            result.Append('\n');
                        i++;
                    }

                    i = Math.Min(i + 2, text.Length);
                }

                result.Append(' ');
                continue;
            }

            var stringStart = StringStart(text, i, out var verbatim, out var rawQuotes, out var dollars);
            if (stringStart >= 0)
            {
                i = SkipString(text, stringStart, verbatim, rawQuotes, dollars);
                result.Append(' ');
                continue;
            }

            if (text[i] == '\'')
            {
                var end = SkipCharLiteral(text, i);
                if (end > i)
                {
                    i = end;
                    result.Append(' ');
                    continue;
                }
            }

            result.Append(text[i]);
            i++;
        }

        return result.ToString();
    }

    private static int StringStart(string text, int i, out bool verbatim, out int rawQuotes, out int dollars)
    {
        verbatim = false;
        rawQuotes = 0;
        dollars = 0;
        var j = i;
        while (j < text.Length && j - i < 3 && (text[j] == '$' || text[j] == '@'))
        {
            if (text[j] == '@')
                verbatim = true;
            if (text[j] == '$')
                dollars++;
            j++;
        }

        if (j >= text.Length || text[j] != '"')
            return -1;

        var quotes = 0;
        while (j + quotes < text.Length && text[j + quotes] == '"')
            quotes++;
        if (quotes >= 3)
            rawQuotes = quotes;
        return j;
    }

    private static int SkipString(string text, int quote, bool verbatim, int rawQuotes, int dollars)
    {
        var i = quote;
        if (rawQuotes > 0)
        {
            i += rawQuotes;
            while (i < text.Length)
            {
                if (dollars > 0 && text[i] == '{')
                {
                    var run = CountRun(text, i, '{');
                    if (run >= dollars)
                    {
                        i = SkipInterpolationHole(text, i + dollars, dollars);
                        continue;
                    }

                    i += run;
                    continue;
                }

                if (text[i] == '"')
                {
                    var run = CountRun(text, i, '"');
                    if (run >= rawQuotes)
                        return i + run;
                    i += run;
                }
                else
                {
                    i++;
                }
            }

            return text.Length;
        }

        i++;
        if (verbatim)
        {
            while (i < text.Length)
            {
                if (text[i] == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        i += 2;
                        continue;
                    }

                    return i + 1;
                }

                i = SkipInterpolationBrace(text, i, dollars);
            }

            return text.Length;
        }

        while (i < text.Length)
        {
            if (text[i] == '\\')
            {
                i += 2;
            }
            else if (text[i] == '"')
            {
                return i + 1;
            }
            else if (text[i] == '\n')
            {
                return i;
            }
            else
            {
                i = SkipInterpolationBrace(text, i, dollars);
            }
        }

        return text.Length;
    }

    // Advances past one literal character or one interpolation brace construct inside a
    // (possibly interpolated) string body; returns the next unconsumed index.
    private static int SkipInterpolationBrace(string text, int i, int dollars)
    {
        if (dollars > 0 && text[i] == '{')
        {
            var run = CountRun(text, i, '{');
            if (dollars == 1)
            {
                var pairs = run / 2;
                i += pairs * 2;
                return run % 2 == 1 ? SkipInterpolationHole(text, i + 1, dollars) : i;
            }

            return run >= dollars ? SkipInterpolationHole(text, i + dollars, dollars) : i + run;
        }

        if (dollars == 1 && text[i] == '}')
            return i + CountRun(text, i, '}');

        return i + 1;
    }

    // Skips one interpolation hole (round-16 F16-QA-03): i sits just past the opening brace
    // run; nested strings/chars/comments and brace depth are tracked so a closing brace or
    // quote inside them cannot close the hole (or the outer literal) early.
    private static int SkipInterpolationHole(string text, int i, int dollars)
    {
        var depth = 0;
        while (i < text.Length)
        {
            var stringStart = StringStart(text, i, out var verbatim, out var rawQuotes, out var nestedDollars);
            if (stringStart >= 0)
            {
                i = SkipString(text, stringStart, verbatim, rawQuotes, nestedDollars);
                continue;
            }

            if (text[i] == '/' && i + 1 < text.Length && text[i + 1] == '/')
            {
                while (i < text.Length && text[i] != '\n')
                    i++;
                continue;
            }

            if (text[i] == '/' && i + 1 < text.Length && text[i + 1] == '*')
            {
                i += 2;
                while (i + 1 < text.Length && !(text[i] == '*' && text[i + 1] == '/'))
                    i++;
                i = Math.Min(i + 2, text.Length);
                continue;
            }

            if (text[i] == '\'')
            {
                var end = SkipCharLiteral(text, i);
                i = end > i ? end : i + 1;
                continue;
            }

            if (text[i] == '{')
            {
                var run = CountRun(text, i, '{');
                if (depth == 0 && run >= dollars)
                    return i + dollars;
                depth += run;
                i += run;
                continue;
            }

            if (text[i] == '}')
            {
                var run = CountRun(text, i, '}');
                if (depth == 0 && run >= dollars)
                    return i + dollars;
                if (depth > 0)
                    depth = Math.Max(0, depth - run);
                i += run;
                continue;
            }

            i++;
        }

        return text.Length;
    }

    private static int CountRun(string text, int i, char c)
    {
        var run = 0;
        while (i + run < text.Length && text[i + run] == c)
            run++;
        return run;
    }

    private static int SkipCharLiteral(string text, int start)
    {
        // Unbounded scan to the closing quote (round-16 F16-QA-03): the old 4-char bound
        // rejected escapes like '\\u0041' and leaked their contents as code.
        var j = start + 1;
        while (j < text.Length && text[j] != '\n')
        {
            if (text[j] == '\\')
                j += 2;
            else if (text[j] == '\'')
                return j + 1;
            else
                j++;
        }

        return -1;
    }

    [Fact]
    public void Interpolated_hole_with_nested_string_is_stripped_whole()
    {
        var stripped = StripCommentsAndStrings("var x = $\"{Foo(\"CrystalWindow\")} tail\"; CrystalTheme theme;");
        Assert.DoesNotContain("CrystalWindow", stripped);
        Assert.DoesNotContain("Foo", stripped);
        Assert.Contains("CrystalTheme", stripped);
    }

    [Fact]
    public void Verbatim_interpolated_hole_with_nested_string_is_stripped_whole()
    {
        var stripped = StripCommentsAndStrings("var x = @$\"{Foo(\"CrystalWindow\")} tail\"; CrystalTheme theme;");
        Assert.DoesNotContain("CrystalWindow", stripped);
        Assert.DoesNotContain("Foo", stripped);
        Assert.Contains("CrystalTheme", stripped);
    }

    [Fact]
    public void Raw_interpolated_hole_with_indexer_string_is_stripped_whole()
    {
        var stripped = StripCommentsAndStrings("var x = $\"$\"$\"{dict[\"CrystalWindow\"]} tail\"\"\"; CrystalTheme theme;");
        Assert.DoesNotContain("CrystalWindow", stripped);
        Assert.DoesNotContain("dict", stripped);
        Assert.Contains("CrystalTheme", stripped);
    }

    [Fact]
    public void Unicode_escape_char_literal_does_not_swallow_following_code()
    {
        var stripped = StripCommentsAndStrings("var c = '\\u0041'; CrystalTheme theme;");
        Assert.DoesNotContain("u0041", stripped);
        Assert.Contains("CrystalTheme", stripped);
    }
}
