using System.Runtime.CompilerServices;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Runs the static constructor of every public type of the library. A static field initializer that reads
/// another static field of the same partial class fails here when the file declaring the second field is
/// compiled after the file that uses it: the read then sees null or default (a dependency property with a
/// wrong default value, or a TypeInitializationException).
/// </summary>
public class TypeInitializerTests
{
    public static IEnumerable<object[]> Types()
    {
        var assembly = typeof(Crystal.UI.Controls.Tag).Assembly;

        return assembly.GetExportedTypes()
            .Where(t => !t.IsGenericTypeDefinition && (t.IsClass || (t.IsValueType && !t.IsEnum)))
            .Where(t => !typeof(Delegate).IsAssignableFrom(t))
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            // Unqualified name on purpose (round-12 F12-QA-01): the full name pushes long type
            // names past xUnit's display truncation in the pinned test-name list, and a rename
            // beyond the cut would stay byte-identical there. The method name is short for the
            // same reason — the display budget is the whole fully-qualified test name.
            .Select(t => new object[] { t.Name });
    }

    [Theory]
    [MemberData(nameof(Types))]
    public void Static_ctor_ok(string typeName)
    {
        // Lookup by simple name runs every match: a simple-name collision fails the pinned
        // list's distinctness gate loudly instead of silently skipping one of the types.
        var matches = typeof(Crystal.UI.Controls.Tag).Assembly.GetExportedTypes()
            .Where(t => t.Name == typeName)
            .ToArray();
        Assert.True(matches.Length > 0, $"No exported type named {typeName}.");

        StaRunner.Run(() =>
        {
            foreach (var type in matches)
                RuntimeHelpers.RunClassConstructor(type.TypeHandle);
        });
    }
}
