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
        foreach (var type in _library.GetExportedTypes()
                     .Where(t => t.FullName is not null &&
                                 !t.FullName.StartsWith("Crystal.UI.Internal.", StringComparison.Ordinal) &&
                                 !t.FullName.StartsWith("XamlGeneratedNamespace.", StringComparison.Ordinal))
                     .OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            sb.Append("type ").Append(type.FullName).Append(" :: ").Append(KindOf(type));
            if (type.IsEnum)
                sb.Append(" : ").Append(EnumUnderlyingName(type.GetEnumUnderlyingType()));
            if (type.IsAbstract && type.IsSealed)
                sb.Append(" static");
            else
            {
                if (type.IsAbstract)
                    sb.Append(" abstract");
                if (type.IsSealed)
                    sb.Append(" sealed");
            }
            if (type.GetCustomAttribute<ObsoleteAttribute>() is not null)
                sb.Append(ObsoleteSuffix(type));
            sb.Append(Lineage(type));
            sb.Append(GenericConstraints(type));
            sb.Append('\n');

            var members = new List<string>();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

            foreach (var ctor in type.GetConstructors(flags).Where(c => c.IsPublic || c.IsFamily || c.IsFamilyOrAssembly))
            {
                var prefix = ctor.IsPublic ? "" : ctor.IsFamilyOrAssembly ? "protected internal " : "protected ";
                members.Add($"  {prefix}ctor ({Parameters(ctor.GetParameters())})");
            }

            foreach (var prop in type.GetProperties(flags))
            {
                var get = prop.GetMethod;
                var set = prop.SetMethod;
                if (!IsVisibleAccessor(get) && !IsVisibleAccessor(set))
                    continue;

                var accessors = AccessorText(get) + AccessorText(set);
                var accessor = get ?? set;
                var mods = accessor?.IsStatic == true ? " static" : "";
                if (accessor?.IsAbstract == true)
                    mods += IsOverride(accessor) ? " abstract override" : " abstract";
                else if (IsOverride(accessor))
                    mods += accessor.IsFinal ? " sealed override" : " override";
                else if (accessor?.IsVirtual == true)
                    mods += " virtual";
                mods += ObsoleteSuffix(prop);
                var prefix = get?.IsPublic == true || set?.IsPublic == true ? "" : (get?.IsFamilyOrAssembly == true || set?.IsFamilyOrAssembly == true) ? "protected internal " : "protected ";
                members.Add($"  {prefix}prop{mods} {TypeName(prop.PropertyType)} {prop.Name} {{{accessors} }}");
            }

            foreach (var field in type.GetFields(flags))
            {
                var visible = field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly;
                if (!visible || field.IsSpecialName ||
                    field.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() is not null)
                {
                    continue;
                }

                var prefix = field.IsPublic ? "" : field.IsFamilyOrAssembly ? "protected internal " : "protected ";
                var value = "";
                if (field.IsLiteral)
                    value = " = " + Convert.ToString(field.GetRawConstantValue(), CultureInfo.InvariantCulture);
                else if (field.IsStatic && typeof(System.Windows.DependencyProperty).IsAssignableFrom(field.FieldType))
                {
                    // The default a dependency property registers (round-5 F5-QA-05): the metadata does not
                    // carry it, so the registered property is read here.
                    if (field.GetValue(null) is System.Windows.DependencyProperty dp)
                    {
                        // GetMetadata(owner) is the metadata the owner type registers: DefaultMetadata answers
                        // differently on .NET Framework and .NET Core WPF for a read-only property. An attached
                        // property is registered by a static class that has no DependencyObjectType, so its
                        // DefaultMetadata is the only metadata there is.
                        var owner = dp.OwnerType;
                        var metadata = owner is not null && typeof(System.Windows.DependencyObject).IsAssignableFrom(owner)
                            ? dp.GetMetadata(owner)
                            : dp.DefaultMetadata;
                        value = " = default " + FormatValue(metadata.DefaultValue);
                    }
                }
                var fmods = field.IsLiteral ? " const" : field.IsStatic ? " static" : "";
                if (field.IsInitOnly && !field.IsLiteral)
                    fmods += " readonly";
                if (field.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.IsVolatile"))
                    fmods += " volatile";
                var mods = fmods + ObsoleteSuffix(field);
                members.Add($"  {prefix}field{mods} {TypeName(field.FieldType)} {field.Name}{value}");
            }

            foreach (var evt in type.GetEvents(flags))
            {
                var add = evt.AddMethod;
                if (add is null || !(add.IsPublic || add.IsFamily || add.IsFamilyOrAssembly))
                    continue;

                var prefix = add.IsPublic ? "" : add.IsFamilyOrAssembly ? "protected internal " : "protected ";
                var mods = add.IsAbstract ? (IsOverride(add) ? " abstract override" : " abstract") : IsOverride(add) ? (add.IsFinal ? " sealed override" : " override") : add.IsVirtual ? " virtual" : "";
                var remove = evt.RemoveMethod;
                if (remove is not null && IsVisibleAccessor(remove))
                {
                    var removeMods = remove.IsAbstract ? (IsOverride(remove) ? "abstract override" : "abstract") : IsOverride(remove) ? (remove.IsFinal ? "sealed override" : "override") : remove.IsVirtual ? "virtual" : "";
                    var addMods = add.IsAbstract ? (IsOverride(add) ? "abstract override" : "abstract") : IsOverride(add) ? (add.IsFinal ? "sealed override" : "override") : add.IsVirtual ? "virtual" : "";
                    if (removeMods != addMods)
                        mods += $" [remove: {removeMods}]";
                }

                mods += ObsoleteSuffix(evt);
                members.Add($"  {prefix}event{mods} {TypeName(evt.EventHandlerType ?? typeof(void))} {evt.Name}");
            }

            foreach (var method in type.GetMethods(flags))
            {
                if (method.IsSpecialName || !(method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly))
                    continue;

                var prefix = method.IsPublic ? "" : method.IsFamilyOrAssembly ? "protected internal " : "protected ";
                var mods = method.IsStatic ? " static" : "";
                if (method.IsAbstract)
                    mods += IsOverride(method) ? " abstract override" : " abstract";
                else if (IsOverride(method))
                    mods += method.IsFinal ? " sealed override" : " override";
                else if (method.IsVirtual)
                    mods += " virtual";

                mods += ObsoleteSuffix(method);
                members.Add($"  {prefix}method{mods} {(TupleText(method.ReturnType, method.ReturnParameter) ?? (IsDynamic(method.ReturnParameter) ? "dynamic" : TypeName(method.ReturnType)))} {method.Name}({Parameters(method.GetParameters())}){GenericConstraints(method)}");
            }

            members.Sort(StringComparer.Ordinal);
            foreach (var member in members)
                sb.Append(member).Append('\n');
        }

        return sb.ToString();
    }

    /// <summary>Whether an accessor is part of the snapshot: public, or a protected extension point (round-6 F6-QA-07).</summary>
    /// <summary>True when a virtual method/accessor overrides a base definition (round-8 F8-QA-04):
    /// IsVirtual alone cannot tell an override from a fresh virtual slot.</summary>
    private static bool IsOverride(MethodInfo? method) =>
        method is not null && method.IsVirtual && method.GetBaseDefinition().DeclaringType != method.DeclaringType;

    /// <summary>Generic parameter constraints (round-8 F8-QA-04): dropping a constraint is a binary
    /// break, so the snapshot records it for generic types and methods.</summary>
    private static string GenericConstraints(Type type) => GenericConstraints(type.GetGenericArguments());

    private static string GenericConstraints(MethodInfo method) => GenericConstraints(method.GetGenericArguments());

    private static string GenericConstraints(Type[] parameters)
    {
        var parts = new List<string>();
        foreach (var parameter in parameters)
        {
            var cons = new List<string>();
            var attributes = parameter.GenericParameterAttributes;
            if (attributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint))
                cons.Add("class");
            else if (attributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint))
                cons.Add("struct");
            if (attributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint) &&
                !attributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint))
                cons.Add("new()");
            foreach (var constraint in parameter.GetGenericParameterConstraints())
                cons.Add(TypeName(constraint));
            if (cons.Count > 0)
                parts.Add($"where {parameter.Name} : {string.Join(", ", cons)}");
        }

        return parts.Count == 0 ? "" : " " + string.Join("; ", parts);
    }

    /// <summary>Parameter type text with ref/out/in preserved (round-8 F8-QA-04): a ByRef parameter
    /// rendered as a plain type hides a signature break.</summary>
    private static string ParameterText(ParameterInfo parameter)
    {
        var type = parameter.ParameterType;
        if (type.IsByRef)
        {
            var element = TypeName(type.GetElementType()!);
            if (parameter.IsOut)
                return "out " + element;

            return (parameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.InteropServices.InAttribute)) ? "in " : "ref ") + element;
        }

        if (parameter.GetCustomAttribute<ParamArrayAttribute>() is not null)
            return "params " + TypeName(type);

        if (IsDynamic(parameter))
            return "dynamic";

        return TupleText(type, parameter) ?? TypeName(type);
    }

    private static bool IsDynamic(ParameterInfo parameter) =>
        parameter.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.DynamicAttribute");

    /// <summary>Tuple rendering with element names when the parameter carries them
    /// (<c>TupleElementNamesAttribute</c>); null renders the plain ValueTuple type.</summary>
    private static string? TupleText(Type type, ParameterInfo? source)
    {
        if (source is null || type.FullName is null || !type.FullName.StartsWith("System.ValueTuple", StringComparison.Ordinal))
            return null;

        var names = source.GetCustomAttribute<System.Runtime.CompilerServices.TupleElementNamesAttribute>()?.TransformNames;
        if (names is null)
            return null;

        var elementTypes = new List<Type>();
        var current = type;
        while (true)
        {
            var args = current.GetGenericArguments();
            if (args.Length == 8)
            {
                elementTypes.AddRange(args.Take(7));
                current = args[7];
                continue;
            }

            elementTypes.AddRange(args);
            break;
        }

        if (elementTypes.Count != names.Count)
            return null;

        return "(" + string.Join(", ", elementTypes.Zip(names, (t, n) => $"{TypeName(t)} {n}")) + ")";
    }

    /// <summary>The snapshot suffix for an obsolete member: its message is pinned too, so rewording
    /// one is a reviewed API change like any other (round-7 F7-PM-11).</summary>
    private static string ObsoleteSuffix(MemberInfo member)
    {
        var attr = member.GetCustomAttribute<ObsoleteAttribute>();
        return attr is null ? "" : attr.IsError ? $" [obsolete: {attr.Message}, error]" : $" [obsolete: {attr.Message}]";
    }

    private static bool IsVisibleAccessor(MethodInfo? accessor) =>
        accessor is not null && (accessor.IsPublic || accessor.IsFamily || accessor.IsFamilyOrAssembly);

    /// <summary>The snapshot text of one accessor: <c> get;</c> when public, <c> protected get;</c> for an extension point.</summary>
    private static string AccessorText(MethodInfo? accessor)
    {
        if (!IsVisibleAccessor(accessor))
            return "";

        var name = accessor!.Name.StartsWith("get_", StringComparison.Ordinal) ? "get" : "set";
        if (name == "set"
            && accessor.ReturnParameter.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.IsExternalInit"))
        {
            name = "init";
        }

        var mods = accessor.IsFinal && IsOverride(accessor) ? "sealed override " : "";
        return accessor.IsPublic ? $" {mods}{name};" : accessor.IsFamilyOrAssembly ? $" protected internal {mods}{name};" : $" protected {mods}{name};";
    }

    /// <summary>
    /// The base type and the implemented interfaces of a type as they appear in the snapshot: the public
    /// contract includes what a type is assignable to (round-5 F5-QA-05).
    /// </summary>
    private static string Lineage(Type type)
    {
        var sb = new StringBuilder();
        var baseType = type.BaseType;
        if (baseType is not null && baseType != typeof(object) && baseType != typeof(ValueType) && baseType != typeof(Enum))
            sb.Append(" | base ").Append(TypeName(baseType));

        var interfaces = type.GetInterfaces()
            .Where(i => !IsCoreLibrary(i))
            .Select(TypeName)
            .Distinct()
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        if (interfaces.Length > 0)
            sb.Append(" | implements ").Append(string.Join(", ", interfaces));

        return sb.ToString();
    }

    /// <summary>
    /// The core library differs between the target frameworks — an enum implements <c>ISpanFormattable</c> on
    /// .NET 8 and not on .NET Framework — so the interfaces it declares are not part of the snapshot.
    /// </summary>
    private static bool IsCoreLibrary(Type type)
    {
        var name = type.Assembly.GetName().Name;
        return name == "mscorlib" || name == "System.Runtime" || name == "System.Private.CoreLib" || name == "netstandard";
    }

    private static string EnumUnderlyingName(Type type) => type.FullName switch
    {
        "System.Byte" => "byte",
        "System.SByte" => "sbyte",
        "System.Int16" => "short",
        "System.UInt16" => "ushort",
        "System.Int32" => "int",
        "System.UInt32" => "uint",
        "System.Int64" => "long",
        "System.UInt64" => "ulong",
        _ => type.Name,
    };

    private static string KindOf(Type type)
    {
        if (type.IsEnum) return "enum";
        if (type.IsInterface) return "interface";
        if (type.IsValueType) return "struct";
        if (typeof(Delegate).IsAssignableFrom(type)) return "delegate";
        return "class";
    }

    private static string Parameters(ParameterInfo[] parameters) =>
        string.Join(", ", parameters.Select(p =>
            p.HasDefaultValue
                ? $"{ParameterText(p)} {p.Name} = {DefaultLiteral(p)}"
                : $"{ParameterText(p)} {p.Name}"));

    /// <summary>
    /// The default value of an optional parameter: a value type's zero value is written <c>default</c> — the
    /// reflection result for it differs between .NET Framework and .NET 8 (<c>IntPtr</c>: null vs zero).
    /// </summary>
    private static string G15(double value) => value.ToString("G15", CultureInfo.InvariantCulture);

    private static string DefaultLiteral(ParameterInfo parameter)
    {
        if (parameter.DefaultValue is null)
            return parameter.ParameterType.IsValueType ? "default" : "null";

        if (parameter.ParameterType.IsValueType)
        {
            object? zero;
            try
            {
                zero = Activator.CreateInstance(parameter.ParameterType);
            }
            catch (Exception)
            {
                zero = null;
            }

            if (zero is not null && FormatValue(zero) == FormatValue(parameter.DefaultValue))
                return "default";
        }

        return FormatValue(parameter.DefaultValue);
    }

    private static string FormatValue(object? value)
    {
        switch (value)
        {
            case null:
                return "null";
            case string text:
                return "\"" + text + "\"";
            case bool flag:
                return flag ? "true" : "false";
            case char character:
                return "'" + character + "'";
            case Enum member:
                // An enum may give one value two names (DrawerHostOpenMode.Modal == Default) and the name a
                // framework prints differs: the number is the stable form.
                return Convert.ToString(Convert.ToInt64(member, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) ?? "0";
            case double number:
                // .NET 8 prints the shortest round-trip form, .NET Framework 15 digits: G15 on both.
                return G15(number);
            case float number32:
                return number32.ToString("G7", CultureInfo.InvariantCulture);
            case System.Windows.CornerRadius corner:
                return string.Join(",", G15(corner.TopLeft), G15(corner.TopRight), G15(corner.BottomRight), G15(corner.BottomLeft));
            case System.Windows.Thickness thickness:
                return string.Join(",", G15(thickness.Left), G15(thickness.Top), G15(thickness.Right), G15(thickness.Bottom));
            case IFormattable formattable:
                return formattable.ToString(null, CultureInfo.InvariantCulture);
            default:
                return value.ToString() ?? "null";
        }
    }

    private static string TypeName(Type type)
    {
        if (type.IsGenericParameter)
        {
            var variance = type.GenericParameterAttributes & GenericParameterAttributes.VarianceMask;
            var prefix = variance == GenericParameterAttributes.Covariant ? "+"
                : variance == GenericParameterAttributes.Contravariant ? "-" : "";
            return prefix + type.Name;
        }

        if (type.IsByRef)
            return TypeName(type.GetElementType()!) + "&";
        if (type.IsArray)
            return TypeName(type.GetElementType()!) + "[" + new string(',', type.GetArrayRank() - 1) + "]";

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
