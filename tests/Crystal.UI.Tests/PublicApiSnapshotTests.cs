using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Crystal.UI.Controls;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Public API guard: any shift in the contract (type, signature, public property)
/// breaks the test and requires a deliberate snapshot update and a CHANGELOG entry (see docs/SEMVER.md).
/// If the snapshot does not exist yet, the test creates it next to itself and fails with a hint —
/// the resulting file has to be committed.
/// </summary>
public class PublicApiSnapshotTests
{
    private static readonly Assembly _library = typeof(CrystalWindow).Assembly;

    private static string SnapshotPath =>
        Path.Combine(RepoPaths.Root, "tests", "Crystal.UI.Tests", "PublicApi.snapshot.txt");

    [Fact]
    public void Public_api_matches_committed_snapshot()
    {
        var actual = BuildSnapshot();

        if (!File.Exists(SnapshotPath))
        {
            File.WriteAllText(SnapshotPath, actual, new UTF8Encoding(false));
            Assert.Fail(
                "The public API snapshot was missing and has been created: " + SnapshotPath +
                ". Commit it and re-run the tests.");
        }

        var expected = File.ReadAllText(SnapshotPath).Replace("\r\n", "\n");
        if (expected == actual)
            return;

        var expectedLines = expected.Split('\n');
        var actualLines = actual.Split('\n');
        var diff = new List<string>();
        var max = Math.Max(expectedLines.Length, actualLines.Length);
        for (var i = 0; i < max && diff.Count < 60; i++)
        {
            var e = i < expectedLines.Length ? expectedLines[i] : "<no line>";
            var a = i < actualLines.Length ? actualLines[i] : "<no line>";
            if (e != a)
                diff.Add($"  - {e}\n  + {a}");
        }

        // The actual snapshot is written next to it: CI uploads it as an artifact, so the baseline can be updated in one commit.
        var actualPath = Path.Combine(Path.GetDirectoryName(SnapshotPath)!, "PublicApi.snapshot.actual.txt");
        File.WriteAllText(actualPath, actual, new UTF8Encoding(false));

        Assert.Fail(
            "The public API has changed relative to PublicApi.snapshot.txt.\n" +
            "For an intentional change, replace the baseline with the contents of PublicApi.snapshot.actual.txt " +
            "and describe the change in CHANGELOG (see docs/SEMVER.md).\n" +
            "The actual snapshot was written to: " + actualPath + "\n" +
            string.Join("\n", diff));
    }

    private static string BuildSnapshot()
    {
        var sb = new StringBuilder();
        foreach (var type in _library.GetExportedTypes().OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            sb.Append("type ").Append(type.FullName).Append(" :: ").Append(KindOf(type));
            if (type.IsAbstract && type.IsSealed)
                sb.Append(" static");
            if (type.GetCustomAttribute<ObsoleteAttribute>() is not null)
                sb.Append(" [obsolete]");
            sb.Append('\n');

            var members = new List<string>();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

            foreach (var ctor in type.GetConstructors(flags))
                members.Add($"  ctor ({Parameters(ctor.GetParameters())})");

            foreach (var prop in type.GetProperties(flags))
            {
                var accessors = (prop.GetMethod?.IsPublic == true ? " get;" : "") +
                                (prop.SetMethod?.IsPublic == true ? " set;" : "");
                members.Add($"  prop {TypeName(prop.PropertyType)} {prop.Name} {{{accessors} }}");
            }

            foreach (var field in type.GetFields(flags))
            {
                if (field.IsSpecialName)
                    continue;
                var value = field.IsLiteral
                    ? " = " + Convert.ToString(field.GetRawConstantValue(), CultureInfo.InvariantCulture)
                    : "";
                members.Add($"  field {TypeName(field.FieldType)} {field.Name}{value}");
            }

            foreach (var evt in type.GetEvents(flags))
                members.Add($"  event {TypeName(evt.EventHandlerType ?? typeof(void))} {evt.Name}");

            foreach (var method in type.GetMethods(flags))
            {
                if (method.IsSpecialName)
                    continue;
                var mods = method.IsStatic ? " static" : "";
                if (method.GetCustomAttribute<ObsoleteAttribute>() is not null)
                    mods += " [obsolete]";
                members.Add($"  method{mods} {TypeName(method.ReturnType)} {method.Name}({Parameters(method.GetParameters())})");
            }

            members.Sort(StringComparer.Ordinal);
            foreach (var member in members)
                sb.Append(member).Append('\n');
        }

        return sb.ToString();
    }

    private static string KindOf(Type type)
    {
        if (type.IsEnum) return "enum";
        if (type.IsInterface) return "interface";
        if (type.IsValueType) return "struct";
        if (typeof(Delegate).IsAssignableFrom(type)) return "delegate";
        return "class";
    }

    private static string Parameters(ParameterInfo[] parameters) =>
        string.Join(", ", parameters.Select(p => $"{TypeName(p.ParameterType)} {p.Name}"));

    private static string TypeName(Type type)
    {
        if (type.IsByRef)
            return TypeName(type.GetElementType()!) + "&";
        if (type.IsArray)
            return TypeName(type.GetElementType()!) + "[]";

        if (type.IsGenericType)
        {
            var def = type.GetGenericTypeDefinition();
            var name = def.FullName ?? def.Name;
            var tick = name.IndexOf('`');
            if (tick >= 0)
                name = name.Substring(0, tick);
            return name + "<" + string.Join(", ", type.GetGenericArguments().Select(TypeName)) + ">";
        }

        return type.FullName ?? type.Name;
    }
}
