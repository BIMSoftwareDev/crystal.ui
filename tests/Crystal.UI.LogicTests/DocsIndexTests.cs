using System;
using System.IO;
using Xunit;

namespace Crystal.UI.LogicTests;

/// <summary>
/// Round-17 F17-DOCS-01 guard: every root document under docs/ is linked from the docs index
/// (docs/README.md), so a new report or guide cannot land unindexed. Pure filesystem checks,
/// so the pin runs on any OS.
/// </summary>
public sealed class DocsIndexTests
{
    [Fact]
    public void Docs_index_links_every_root_document()
    {
        var docsDir = Path.Combine(RepoRoot(), "docs");
        var index = File.ReadAllText(Path.Combine(docsDir, "README.md"));

        var files = Directory.GetFiles(docsDir, "*.md");
        Assert.True(files.Length == 44, $"docs/*.md count drift: {files.Length} files, pinned 44 - update the pin deliberately (round-21 F21-QA-08; round-22 audit doc; round-23 audit doc; round-24 audit doc; round-25 audit doc; round-26 audit doc; round-27 audit doc; round-28 audit doc; round-29 audit doc; round-30 audit doc)");

        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            if (name == "README.md")
            {
                continue;
            }
            Assert.Contains("](" + name + ")", index);
        }

        // Round-27 F27-DOCS-03: the tooling list in the same index names every
        // tools/*.py helper, so a new tool cannot land unindexed either.
        var toolsDir = Path.Combine(RepoRoot(), "tools");
        foreach (var tool in Directory.GetFiles(toolsDir, "*.py"))
        {
            Assert.Contains(Path.GetFileName(tool), index);
        }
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
