using System.IO;

namespace Crystal.UI.Tests;

/// <summary>Paths to the theme sources: the tests read XAML directly from the repository.</summary>
internal static class RepoPaths
{
    public static string Root { get; } = FindRoot();

    public static string ThemesDir => Path.Combine(Root, "src", "Crystal.UI", "Themes");

    public static string ThemesFile(string relativeToThemes) => Path.Combine(ThemesDir, relativeToThemes);

    /// <summary>Path relative to the given base directory (Path.GetRelativePath is not available on net48).</summary>
    public static string RelativeTo(string baseDirectory, string path)
    {
        var dir = Path.GetFullPath(baseDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(path);
        return full.StartsWith(dir, StringComparison.OrdinalIgnoreCase) ? full.Substring(dir.Length) : full;
    }

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "src", "Crystal.UI", "Crystal.UI.csproj")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException($"Repository root not found above {AppContext.BaseDirectory}");
    }
}
