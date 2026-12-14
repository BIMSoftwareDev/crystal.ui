using System.IO;
using System.Reflection;
using System.Text;

namespace Crystal.UI.Internal
{
    internal static class AssemblyTextFileReader
    {
        internal static Stream? OpenResourceStream(this Assembly assembly, string fileName)
        {
            if (assembly is null)
                throw new ArgumentNullException(nameof(assembly));
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("Resource file name cannot be null or empty.", nameof(fileName));

            var resourceName = assembly.GetManifestResourceName(fileName);
            return assembly.GetManifestResourceStream(resourceName);
        }

        internal static string? ReadFile(this Assembly assembly, string fileName)
        {
            using var stream = assembly.OpenResourceStream(fileName);
            if (stream is null)
                return null;

            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            return reader.ReadToEnd();
        }

        private static string GetManifestResourceName(this Assembly assembly, string fileName)
        {
            var names = assembly.GetManifestResourceNames();
            var dotSuffix = "." + fileName;

            for (var i = 0; i < names.Length; i++)
            {
                var candidate = names[i];
                if (string.Equals(candidate, fileName, StringComparison.OrdinalIgnoreCase) ||
                    candidate.EndsWith(dotSuffix, StringComparison.OrdinalIgnoreCase))
                {
                    return candidate;
                }
            }

            for (var i = 0; i < names.Length; i++)
            {
                if (names[i].EndsWith(fileName, StringComparison.OrdinalIgnoreCase))
                    return names[i];
            }

            throw new FileNotFoundException(
                $"Embedded file '{fileName}' could not be found in assembly '{assembly.FullName}'.",
                fileName);
        }
    }
}