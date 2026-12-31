using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Completeness guards for the compile graphs (round-12 F12-ARCH-04, hardened round-14
/// F14-QA-01/F14-QA-06): every template source file is either linked into
/// tests/Crystal.UI.TemplateHost or named in the explicit Revit-only exclusion list;
/// every source file physically inside LogicTests or TemplateHost is included by its own
/// project (EnableDefaultItems=false would otherwise make a new file silently invisible);
/// and the template helpers linked into LogicTests are exactly the pinned pure set.
/// Round-26 F26-ARCH-07: the LogicCore link set as a whole (the four template helpers
/// plus the one shipped-src link) and the solution's project membership are pinned too.
/// Inventories are recursive relative paths parsed from the project XML, so subfolders,
/// same-basename files and wildcard includes cannot hide. Pure filesystem/string checks,
/// so the guard runs on any OS.
/// </summary>
public sealed class TemplateHostCompletenessTests
{
    // Template markup deliberately NOT compiled by TemplateHost: none today — both template
    // views are Page-linked (round-12 F12-QA-03). A new .xaml view must be Page-linked here
    // (or pinned here with the reason it cannot be) before the host goldens can see it.
    private static readonly string[] XamlExclusions =
    [
    ];

    // Template files deliberately NOT compiled by TemplateHost: none since round-19
    // F19-OPS-07 - TemplateHost compiles the Revit-facing sources against the same
    // reference-only Nice3point packages as the template (CodeQL analyzes them too).
    // Relative to the template root.
    private static readonly string[] RevitOnlyFiles =
    [
    ];

    // Template helpers linked into LogicCore (referenced by LogicTests) for plain-net10.0 execution: exactly these,
    // pinned (round-14 F14-QA-01). A new pure helper joins the Linux suite only by being
    // added here deliberately; each pinned helper must also be accounted for in TemplateHost.
    private static readonly string[] PureTemplateHelpers =
    [
        "ClashCsvExport.cs",
        "PendingRaiseQueue.cs",
        "RaiseOutcome.cs",
        "ToleranceValidation.cs",
    ];

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 10 && dir is not null; i++, dir = dir.Parent)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "templates", "crystal-revit-plugin")) &&
                File.Exists(Path.Combine(dir.FullName, "Crystal.UI.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"Repo root not found walking up from {AppContext.BaseDirectory}");
    }

    private static string[] ProjectIncludes(string projectPath, string elementName) =>
        XDocument.Load(projectPath).Descendants()
            .Where(element => element.Name.LocalName == elementName)
            .Select(element => element.Attribute("Include")?.Value)
            .Where(value => value is not null)
            .Select(value => value!)
            .ToArray();

    private static string RelativeTo(string dir, string include, string projectDir)
    {
        var fullPath = Path.GetFullPath(Path.Combine(projectDir, include.Replace('\\', '/')));
        return Path.GetRelativePath(dir, fullPath).Replace('\\', '/');
    }

    private static HashSet<string> OnDiskRelative(string dir, string pattern) =>
        Directory.EnumerateFiles(dir, pattern, SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(dir, file).Replace('\\', '/'))
            .Where(relative => !relative.Split('/').Any(segment => segment is "bin" or "obj"))
            .ToHashSet(StringComparer.Ordinal);

    private static HashSet<string> IncludesUnder(string projectPath, string elementName, string dir)
    {
        var projectDir = Path.GetDirectoryName(projectPath)!;
        return ProjectIncludes(projectPath, elementName)
            .Select(include => RelativeTo(dir, include, projectDir))
            .Where(relative => !relative.StartsWith("..", StringComparison.Ordinal))
            .ToHashSet(StringComparer.Ordinal);
    }

    private static void AssertSetsEqual(string what, HashSet<string> onDisk, HashSet<string> included)
    {
        var unaccounted = onDisk.Except(included).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(unaccounted.Length == 0, $"{what} files on disk but not included in their project: {string.Join(", ", unaccounted)}");
        var missing = included.Except(onDisk).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(missing.Length == 0, $"{what} includes pointing at files that do not exist: {string.Join(", ", missing)}");
    }

    [Fact]
    public void Every_template_source_is_linked_into_TemplateHost_or_explicitly_excluded()
    {
        var root = RepoRoot();
        var templateDir = Path.Combine(root, "templates", "crystal-revit-plugin");
        var hostProject = Path.Combine(root, "tests", "Crystal.UI.TemplateHost", "Crystal.UI.TemplateHost.csproj");

        var linked = IncludesUnder(hostProject, "Compile", templateDir);
        var onDisk = OnDiskRelative(templateDir, "*.cs");

        var unaccounted = onDisk.Except(linked).Except(RevitOnlyFiles).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(unaccounted.Length == 0, $"Template files neither linked into TemplateHost nor excluded: {string.Join(", ", unaccounted)}");

        var staleExclusions = RevitOnlyFiles.Where(n => !onDisk.Contains(n)).ToArray();
        Assert.True(staleExclusions.Length == 0, $"Exclusions no longer on disk: {string.Join(", ", staleExclusions)}");

        var missingLinks = linked.Except(onDisk).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(missingLinks.Length == 0, $"TemplateHost links missing template files: {string.Join(", ", missingLinks)}");

        // XAML inventory (round-12 F12-QA-03): the derivation in TemplateViewGoldenTests reads
        // the TemplateHost assembly, so a template .xaml that is not Page-linked into the host
        // is invisible to every golden guard. Pin the markup set exactly, like the .cs set.
        var linkedXaml = IncludesUnder(hostProject, "Page", templateDir);
        var xamlOnDisk = OnDiskRelative(templateDir, "*.xaml");

        var unaccountedXaml = xamlOnDisk.Except(linkedXaml).Except(XamlExclusions).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(unaccountedXaml.Length == 0, $"Template markup neither Page-linked into TemplateHost nor excluded: {string.Join(", ", unaccountedXaml)}");

        var staleXamlExclusions = XamlExclusions.Where(n => !xamlOnDisk.Contains(n)).ToArray();
        Assert.True(staleXamlExclusions.Length == 0, $"XAML exclusions no longer on disk: {string.Join(", ", staleXamlExclusions)}");

        var missingXamlLinks = linkedXaml.Except(xamlOnDisk).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.True(missingXamlLinks.Length == 0, $"TemplateHost Page-links missing markup files: {string.Join(", ", missingXamlLinks)}");

        // Paired code-behind in both directions (round-14 F14-QA-06): every Page-linked view
        // has its .xaml.cs on disk, and every .xaml.cs on disk has its markup on disk.
        var orphanMarkup = linkedXaml
            .Where(x => !onDisk.Contains(x + ".cs"))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        Assert.True(orphanMarkup.Length == 0, $"Page-linked markup without paired code-behind on disk: {string.Join(", ", orphanMarkup)}");

        var orphanCodeBehind = onDisk
            .Where(c => c.EndsWith(".xaml.cs", StringComparison.Ordinal) && !xamlOnDisk.Contains(c.Substring(0, c.Length - 3)))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        Assert.True(orphanCodeBehind.Length == 0, $"Code-behind without its markup on disk: {string.Join(", ", orphanCodeBehind)}");
    }

    [Fact]
    public void Every_test_project_source_is_included_in_its_own_project_and_pure_helpers_are_pinned()
    {
        var root = RepoRoot();
        var templateDir = Path.Combine(root, "templates", "crystal-revit-plugin");
        var logicDir = Path.Combine(root, "tests", "Crystal.UI.LogicTests");
        var logicProject = Path.Combine(logicDir, "Crystal.UI.LogicTests.csproj");
        var coreProject = Path.Combine(root, "tests", "Crystal.UI.LogicCore", "Crystal.UI.LogicCore.csproj");
        var hostDir = Path.Combine(root, "tests", "Crystal.UI.TemplateHost");
        var hostProject = Path.Combine(hostDir, "Crystal.UI.TemplateHost.csproj");

        // Self-inclusion (round-14 F14-QA-01): both test projects set EnableDefaultItems=false,
        // so a new .cs file in either folder is invisible to every guard unless included.
        AssertSetsEqual("LogicTests", OnDiskRelative(logicDir, "*.cs"), IncludesUnder(logicProject, "Compile", logicDir));
        AssertSetsEqual("LogicCore", OnDiskRelative(Path.Combine(root, "tests", "Crystal.UI.LogicCore"), "*.cs"), IncludesUnder(coreProject, "Compile", Path.Combine(root, "tests", "Crystal.UI.LogicCore")));
        AssertSetsEqual("TemplateHost (sources)", OnDiskRelative(hostDir, "*.cs"), IncludesUnder(hostProject, "Compile", hostDir));
        AssertSetsEqual("TemplateHost (markup)", OnDiskRelative(hostDir, "*.xaml"), IncludesUnder(hostProject, "Page", hostDir));

        // Pure-helper pin: the template files LogicTests executes are exactly the pinned set,
        // and each is accounted for in TemplateHost (linked or Revit-only), never invisible.
        var coreTemplateLinks = IncludesUnder(coreProject, "Compile", templateDir);
        Assert.True(coreTemplateLinks.SetEquals(PureTemplateHelpers),
            $"LogicCore template links differ from the pinned pure-helper set. Linked: [{string.Join(", ", coreTemplateLinks.OrderBy(n => n, StringComparer.Ordinal))}]; pinned: [{string.Join(", ", PureTemplateHelpers)}]");

        var hostAccounted = IncludesUnder(hostProject, "Compile", templateDir);
        hostAccounted.UnionWith(RevitOnlyFiles);
        var unaccountedHelpers = PureTemplateHelpers.Where(n => !hostAccounted.Contains(n)).ToArray();
        Assert.True(unaccountedHelpers.Length == 0, $"Pinned pure helpers not accounted for in TemplateHost: {string.Join(", ", unaccountedHelpers)}");
    }

    private static bool HasCondition(XElement element) =>
        element.Attributes().Any(a => !a.IsNamespaceDeclaration && a.Name.LocalName == "Condition");


    [Fact]
    public void Project_includes_are_unconditional_and_default_items_stay_opted_out()
    {
        // Round-15 F15-QA-06: the include inventories read only Include attributes, so a
        // Condition, Remove or Update on a Compile/Page item (or re-enabling default items)
        // would silently shrink what Release CI compiles while every inventory stays green.
        var root = RepoRoot();
        foreach (var project in new[]
                 {
                     Path.Combine(root, "tests", "Crystal.UI.LogicCore", "Crystal.UI.LogicCore.csproj"),
                     Path.Combine(root, "tests", "Crystal.UI.LogicTests", "Crystal.UI.LogicTests.csproj"),
                     Path.Combine(root, "tests", "Crystal.UI.TemplateHost", "Crystal.UI.TemplateHost.csproj"),
                 })
        {
            var doc = XDocument.Load(project);
            // Exactly one unconditional opt-out (round-16 F16-QA-05): the old FirstOrDefault
            // check passed when a second, conditional EnableDefaultItems=true re-enabled
            // default items for a later group.
            var optOuts = doc.Descendants().Where(e => e.Name.LocalName == "EnableDefaultItems").ToArray();
            Assert.True(optOuts.Length == 1, $"{Path.GetFileName(project)} must carry exactly one EnableDefaultItems element, found {optOuts.Length}");
            Assert.True(string.Equals(optOuts[0].Value.Trim(), "false", StringComparison.OrdinalIgnoreCase),
                $"{Path.GetFileName(project)} EnableDefaultItems must be false, found '{optOuts[0].Value}'");
            Assert.False(optOuts[0].Ancestors().Any(HasCondition),
                $"{Path.GetFileName(project)} EnableDefaultItems sits in a conditioned group the inventory cannot see");
            // Ancestor conditions count too (round-16 F16-QA-05): a conditioned ItemGroup
            // hides every include inside it from the unconditional inventories above.
            var offenders = doc.Descendants()
                .Where(e => e.Name.LocalName is "Compile" or "Page")
                .Where(e => e.Attribute("Condition") is not null || e.Attribute("Remove") is not null || e.Attribute("Update") is not null
                            || e.Ancestors().Any(HasCondition))
                .Select(e => e.Name.LocalName + " " + (e.Attribute("Include")?.Value ?? e.Attribute("Remove")?.Value ?? e.Attribute("Update")?.Value ?? "?"))
                .ToArray();
            Assert.True(offenders.Length == 0, $"{Path.GetFileName(project)} carries conditional or removing Compile/Page items the inventories cannot see: {string.Join(", ", offenders)}");
        }
    }

    [Fact]
    public void Template_pins_match_the_SBOM_dependency_list_in_ci_yml()
    {
        // Drift guard (round-16 F16-OPS-03): the pack job no longer hard-codes the
        // generated project's dependency list - it DERIVES every non-library
        // PackageReference from the template csproj. This fact pins the known pin set
        // (a pin bump must consciously update the SBOM licence table in ci.yml with it)
        // and asserts the derivation code is still present, so neither side can drift
        // or revert silently.
        var root = RepoRoot();
        var templateProject = XDocument.Load(Path.Combine(root, "templates", "crystal-revit-plugin", "CrystalRevitPlugin.csproj"));
        var revitVersions = templateProject.Descendants()
            .Where(element => element.Name.LocalName == "RevitApiVersion")
            .Select(element => element.Value.Trim())
            .ToArray();
        Assert.True(revitVersions.Length >= 2, "template RevitApiVersion conditions must exist");
        var jsonVersions = templateProject.Descendants()
            .Where(element => element.Name.LocalName == "PackageReference"
                              && element.Attribute("Include")?.Value == "System.Text.Json")
            .ToArray();
        Assert.True(jsonVersions.Length == 0, "the net48-only System.Text.Json pin must not return (phase 2: single net10.0-windows template)");

        var fromTemplate = new HashSet<string>(StringComparer.Ordinal);
        foreach (var version in revitVersions)
        {
            fromTemplate.Add($"Nice3point.Revit.Api.RevitAPI@{version}");
            fromTemplate.Add($"Nice3point.Revit.Api.RevitAPIUI@{version}");
        }


        var pinned = new HashSet<string>(StringComparer.Ordinal)
        {
            "Nice3point.Revit.Api.RevitAPI@2025.4.60",
            "Nice3point.Revit.Api.RevitAPI@2027.4.0",
            "Nice3point.Revit.Api.RevitAPIUI@2025.4.60",
            "Nice3point.Revit.Api.RevitAPIUI@2027.4.0",
        };
        Assert.True(fromTemplate.SetEquals(pinned),
            $"Template pins changed. From template csproj: {string.Join(", ", fromTemplate.OrderBy(v => v, StringComparer.Ordinal))}. Pinned: {string.Join(", ", pinned.OrderBy(v => v, StringComparer.Ordinal))}. Update this set and the SBOM licence table in ci.yml together.");

        var ci = File.ReadAllText(Path.Combine(root, ".github", "workflows", "ci.yml"));
        foreach (var marker in new[]
                 {
                     "Derived, not hard-coded (round-16 F16-OPS-03)",
                     "local-name()='PackageReference'",
                     "$pkgRef.GetAttribute('Include')",
                     "has no pinned licence mapping",
                     "differs from the pinned table licence",
                     "nuspec carries no licence element",
                 })
        {
            Assert.True(ci.IndexOf(marker, StringComparison.Ordinal) >= 0,
                $"SBOM generated-dependency derivation marker missing from ci.yml: {marker}");
        }

        Assert.False(Regex.IsMatch(ci, "id = 'Nice3point"),
            "ci.yml carries a hard-coded SBOM generated-dependency list again; the derivation (round-16 F16-OPS-03) is the contract");
    }

    [Fact]
    public void LogicCore_links_are_exactly_the_pinned_template_helpers_plus_the_one_src_helper()
    {
        // Round-26 F26-ARCH-07: the sibling fact pins only the template subset of the
        // LogicCore links (the four pure helpers); the fifth link, shipped-src
        // Converters/FiniteDoubleParsing.cs, was invisible to every pin, so a second
        // src link would join the Linux coverage unnoticed (dropping the link itself
        // is caught by compilation, its consumer would not resolve). Pin the whole
        // link set repo-relatively, template helpers and src link alike.
        var root = RepoRoot();
        var coreProject = Path.Combine(root, "tests", "Crystal.UI.LogicCore", "Crystal.UI.LogicCore.csproj");
        var coreDir = Path.GetDirectoryName(coreProject)!;
        var linked = ProjectIncludes(coreProject, "Compile")
            .Select(include => RelativeTo(root, include, coreDir))
            .ToHashSet(StringComparer.Ordinal);
        var pinned = PureTemplateHelpers
            .Select(helper => "templates/crystal-revit-plugin/" + helper)
            .Append("src/Crystal.UI/Converters/FiniteDoubleParsing.cs")
            .ToHashSet(StringComparer.Ordinal);
        Assert.True(linked.SetEquals(pinned),
            $"LogicCore links differ from the pinned whole set. Linked: [{string.Join(", ", linked.OrderBy(n => n, StringComparer.Ordinal))}]; pinned: [{string.Join(", ", pinned.OrderBy(n => n, StringComparer.Ordinal))}]");
    }

    [Fact]
    public void Solution_projects_are_exactly_the_on_disk_csprojs_minus_the_two_template_projects()
    {
        // Round-26 F26-ARCH-07: ten csproj live on disk but the slnx lists eight, and no
        // pin checked the membership, so a new project could exist outside the solution
        // build unnoticed. The two absentees are deliberate: the Templates project is
        // the content-only pack definition and the plugin template compiles only
        // against a consumer-supplied Revit API reference set (its conditional
        // CrystalUIProject input), so neither belongs in the everyday solution build.
        // A new csproj must join the slnx or be named here with its reason.
        var root = RepoRoot();
        var solution = XDocument.Load(Path.Combine(root, "Crystal.UI.slnx"));
        var members = solution.Descendants()
            .Where(element => element.Name.LocalName == "Project")
            .Select(element => element.Attribute("Path")?.Value)
            .Where(value => value is not null)
            .Select(value => value!.Replace('\\', '/'))
            .ToHashSet(StringComparer.Ordinal);
        var deliberateExclusions = new HashSet<string>(StringComparer.Ordinal)
        {
            "templates/Crystal.UI.Templates.csproj",
            "templates/crystal-revit-plugin/CrystalRevitPlugin.csproj",
        };
        var expected = OnDiskRelative(root, "*.csproj");
        expected.ExceptWith(deliberateExclusions);
        Assert.True(members.SetEquals(expected),
            $"Crystal.UI.slnx project membership differs from the on-disk csproj set minus the deliberate template exclusions. In slnx only: [{string.Join(", ", members.Except(expected).OrderBy(n => n, StringComparer.Ordinal))}]; on disk only: [{string.Join(", ", expected.Except(members).OrderBy(n => n, StringComparer.Ordinal))}]");
    }
}
