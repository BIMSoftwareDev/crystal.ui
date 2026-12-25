using System.IO;
using System.Reflection;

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