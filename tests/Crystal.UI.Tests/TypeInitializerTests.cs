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
            .Select(t => new object[] { t.FullName! });
    }

    [Theory]
    [MemberData(nameof(Types))]
    public void Static_constructor_does_not_throw(string typeName)
    {
        var type = typeof(Crystal.UI.Controls.Tag).Assembly.GetType(typeName, throwOnError: true)!;

        StaRunner.Run(() => RuntimeHelpers.RunClassConstructor(type.TypeHandle));
    }
}
