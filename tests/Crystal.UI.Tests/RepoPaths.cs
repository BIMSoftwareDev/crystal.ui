using System.IO;

namespace Crystal.UI.Tests;

/// <summary>Paths to the theme sources: the tests read XAML directly from the repository.</summary>
internal static class RepoPaths
{
    public static string Root { get; } = FindRoot();

    public static string ThemesDir => Path.Combine(Root, "src", "Crystal.UI", "Themes");

    public static string ThemesFile(string relativeToThemes) => Path.Combine(ThemesDir, relativeToThemes);

    /// <summary>Path relative to the given base directory, without relying on Path.GetRelativePath.</summary>
    public static string RelativeTo(string baseDirectory, string path)
    {
        var dir = Path.GetFullPath(baseDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(path);
        return full.StartsWith(dir, StringComparison.OrdinalIgnoreCase) ? full.Substring(dir.Length) : full;
    }

    private static string FindRoot()
    {
        // AppContext.BaseDirectory can be the test host directory rather than the assembly directory when AppDomain hosting is disabled
        // (C:\Program Files\dotnet\sdk\...\TestHostNetFramework), so start from the test assembly itself.
        var starts = new[]
        {
            Path.GetDirectoryName(typeof(RepoPaths).Assembly.Location),
            AppContext.BaseDirectory,
        };

        foreach (var start in starts)
        {
            if (string.IsNullOrEmpty(start))
                continue;

            var dir = new DirectoryInfo(start);
            while (dir is not null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "src", "Crystal.UI", "Crystal.UI.csproj")))
                    return dir.FullName;
                dir = dir.Parent;
            }
        }

        throw new InvalidOperationException(
            $"Repository root not found above {typeof(RepoPaths).Assembly.Location} or {AppContext.BaseDirectory}");
    }
}
