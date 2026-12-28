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

    // TestResults area at the repository root: deterministic regardless of the
    // test host's working directory, and the area CI uploads as an artifact. No
    // artifact is ever written into the committed source tree (round-15 F15-ARCH-08).
    private static string ActualSnapshotPath =>
        Path.Combine(RepoPaths.Root, "TestResults", "PublicApi.snapshot.actual.txt");

    [Fact]
    public void Public_api_matches_committed_snapshot()
    {
        var actual = BuildSnapshot();

        if (!File.Exists(SnapshotPath))
        {
            // Missing-baseline creation is opt-in only (round-15 F15-ARCH-08): a plain
            // test run must never write into the source tree. The actual snapshot goes
            // to the TestResults area; set CRYSTAL_ALLOW_SNAPSHOT_CREATE=1 to recreate
            // the baseline in-tree deliberately.
            var missingActualPath = ActualSnapshotPath;
            Directory.CreateDirectory(Path.GetDirectoryName(missingActualPath)!);
            File.WriteAllText(missingActualPath, actual, new UTF8Encoding(false));
            if (System.Environment.GetEnvironmentVariable("CRYSTAL_ALLOW_SNAPSHOT_CREATE") == "1")
            {
                File.WriteAllText(SnapshotPath, actual, new UTF8Encoding(false));
            }

            Assert.Fail(
                "The public API snapshot was missing. The actual snapshot was written to: " + missingActualPath +
                ". Commit it as " + SnapshotPath + " (or set CRYSTAL_ALLOW_SNAPSHOT_CREATE=1 and re-run) and re-run the tests.");
        }

        var expected = File.ReadAllText(SnapshotPath).Replace("\r\n", "\n");
        var snapshotBytes = File.ReadAllBytes(SnapshotPath);
        Assert.True(snapshotBytes.Length < 3 || !(snapshotBytes[0] == 0xEF && snapshotBytes[1] == 0xBB && snapshotBytes[2] == 0xBF),
            "PublicApi.snapshot.txt must not carry a UTF-8 BOM (the committed form is BOM-less; round-15 F15-QA-11)");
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

        // The actual snapshot goes to the TestResults area (round-15 F15-ARCH-08),
        // never into the source tree: CI uploads it as an artifact for the harvest.
        var actualPath = ActualSnapshotPath;
        Directory.CreateDirectory(Path.GetDirectoryName(actualPath)!);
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
                                 !t.FullName.StartsWith("XamlGeneratedNamespace.", StringComparison.Ordinal))
                     .OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            sb.Append("type ").Append(TypeHeaderName(type)).Append(" :: ").Append(KindOf(type));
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
            sb.Append(TypeAttributeText(type));
            sb.Append(Lineage(type));
            sb.Append(GenericConstraints(type));
            sb.Append('\n');

            var members = new List<string>();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

            foreach (var ctor in type.GetConstructors(flags).Where(c => c.IsPublic || c.IsFamily || c.IsFamilyOrAssembly))
                members.Add(CtorLine(ctor));

            foreach (var prop in type.GetProperties(flags))
            {
                if (!IsVisibleAccessor(prop.GetMethod) && !IsVisibleAccessor(prop.SetMethod)
                    && !IsExplicitImpl(prop.GetMethod) && !IsExplicitImpl(prop.SetMethod))
                    continue;

                members.Add(PropertyLine(prop));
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
                        value = " = default " + FormatValue(metadata.DefaultValue) + DpMetadataSegment(dp, metadata);
                    }
                }
                var mods = FieldModifierText(field) + ObsoleteSuffix(field);
                members.Add($"  {prefix}field{mods} {FieldTypeText(field)} {field.Name}{value}");
            }

            foreach (var evt in type.GetEvents(flags))
            {
                var add = evt.AddMethod;
                if (add is null || !(add.IsPublic || add.IsFamily || add.IsFamilyOrAssembly))
                    continue;

                members.Add(EventLine(evt));
            }

            foreach (var method in type.GetMethods(flags))
            {
                // Operators are special-name methods too (round-19 F19-QA-06): render op_*
                // operators and explicit interface implementations; the accessors the
                // property/event lines already render stay skipped.
                var isOperator = method.IsSpecialName && method.Name.StartsWith("op_", StringComparison.Ordinal);
                var isExplicit = IsExplicitImpl(method);
                if ((!isOperator && !isExplicit && method.IsSpecialName)
                    || !(method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly || isOperator || isExplicit))
                    continue;

                members.Add(MethodLine(method, isExplicit));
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

    /// <summary>Full modifier text of a method or accessor (round-11 F11-QA-05): static first, then
    /// abstract/override/sealed, then virtual. One helper for properties, events and methods so a
    /// setter-only change cannot hide behind a getter.</summary>
    private static string ModsOf(MethodInfo? method)
    {
        if (method is null)
            return "";

        var mods = method.IsStatic ? "static" : "";
        if (method.IsAbstract)
            mods += (mods.Length > 0 ? " " : "") + (IsOverride(method) ? "abstract override" : "abstract");
        else if (IsOverride(method))
            mods += (mods.Length > 0 ? " " : "") + (method.IsFinal ? "sealed override" : "override");
        else if (method.IsVirtual)
            mods += (mods.Length > 0 ? " " : "") + "virtual";
        return mods;
    }

    private static string VisibilityWord(MethodInfo method) =>
        method.IsPublic ? "public" : method.IsFamilyOrAssembly ? "protected internal" : "protected";

    /// <summary>The snapshot line of a property (round-11 F11-QA-05): modifiers live on the
    /// accessors, not on the property, so a setter-only visibility or virtuality change is pinned.</summary>
    private static string PropertyLine(PropertyInfo prop)
    {
        var get = prop.GetMethod;
        var set = prop.SetMethod;
        var prefix = IsExplicitImpl(get) || IsExplicitImpl(set) || get?.IsPublic == true || set?.IsPublic == true ? "" : (get?.IsFamilyOrAssembly == true || set?.IsFamilyOrAssembly == true) ? "protected internal " : "protected ";
        var accessors = AccessorText(get) + AccessorText(set);
        var indexParameters = prop.GetIndexParameters();
        var indexText = indexParameters.Length == 0 ? "" : $"[{Parameters(indexParameters)}]";
        return $"  {prefix}prop{ObsoleteSuffix(prop)} {PropertyTypeText(prop)} {prop.Name}{indexText} {{{accessors} }}";
    }

    /// <summary>Property type text: dynamic (seen through the getter's return modifiers) and
    /// tuple element names (on the property or its getter) apply (round-11 F11-QA-06).</summary>
    private static string PropertyTypeText(PropertyInfo prop)
    {
        var get = prop.GetMethod;
        if (get is not null && IsDynamic(get.ReturnParameter))
            return "dynamic";

        return TupleText(prop.PropertyType, prop) ?? TupleText(prop.PropertyType, get?.ReturnParameter) ?? TypeName(prop.PropertyType);
    }

    private static string FieldTypeText(FieldInfo field) =>
        field.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.DynamicAttribute")
            ? "dynamic"
            : TupleText(field.FieldType, field) ?? TypeName(field.FieldType);

    private static string FieldModifierText(FieldInfo field)
    {
        var mods = field.IsLiteral ? " const" : field.IsStatic ? " static" : "";
        if (field.IsInitOnly && !field.IsLiteral)
            mods += " readonly";
        if (field.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.IsVolatile"))
            mods += " volatile";
        return mods;
    }

    /// <summary>The snapshot line of an event (round-11 F11-QA-04): the remove accessor is always
    /// rendered (visibility + modifiers, or a none/hidden marker) and static events carry their
    /// static modifier from the add accessor.</summary>
    private static string EventLine(EventInfo evt)
    {
        var add = evt.AddMethod!;
        var prefix = add.IsPublic ? "" : add.IsFamilyOrAssembly ? "protected internal " : "protected ";
        var mods = ModsOf(add);
        var remove = evt.RemoveMethod;
        string removeText;
        if (remove is null)
        {
            removeText = "[remove: none]";
        }
        else if (!IsVisibleAccessor(remove))
        {
            removeText = "[remove: hidden]";
        }
        else
        {
            var parts = new List<string> { VisibilityWord(remove) };
            var removeMods = ModsOf(remove);
            if (removeMods.Length > 0)
                parts.Add(removeMods);
            removeText = $"[remove: {string.Join(" ", parts)}]";
        }

        var text = (mods.Length > 0 ? " " + mods : "") + " " + removeText + ObsoleteSuffix(evt);
        return $"  {prefix}event{text} {TypeName(evt.EventHandlerType ?? typeof(void))} {evt.Name}";
    }

    /// <summary>Type header name with variance recorded once (round-11 F11-QA-08): a top-level
    /// generic type renders its parameter declarations with out/in; nested types keep the full
    /// name (their argument list spans the outer parameters too).</summary>
    private static string TypeHeaderName(Type type)
    {
        if (type.IsNested)
        {
            // Each level renders its own parameters (round-19 F19-QA-06) joined with '+'
            // (the FullName separator, so existing nested headers are unchanged).
            var levels = new List<Type>();
            for (var level = type; level is not null; level = level.DeclaringType)
                levels.Add(level);
            levels.Reverse();

            var sb = new StringBuilder();
            if (type.Namespace is not null)
                sb.Append(type.Namespace).Append('.');

            var consumed = 0;
            for (var i = 0; i < levels.Count; i++)
            {
                if (i > 0)
                    sb.Append('+');

                var level = levels[i];
                var segment = level.Name;
                var segmentTick = segment.IndexOf('`');
                if (segmentTick >= 0)
                    segment = segment.Substring(0, segmentTick);
                sb.Append(segment);

                var own = level.GetGenericArguments().Skip(consumed).ToArray();
                consumed += own.Length;
                if (own.Length > 0)
                    sb.Append('<').Append(string.Join(", ", own.Select(ParameterWithVariance))).Append('>');
            }

            return sb.ToString();
        }

        var name = type.FullName ?? type.Name;
        if (!type.IsGenericType)
            return name;

        var tick = name.IndexOf('`');
        if (tick >= 0)
            name = name.Substring(0, tick);

        return name + "<" + string.Join(", ", type.GetGenericArguments().Select(ParameterWithVariance)) + ">";
    }

    private static string ParameterWithVariance(Type parameter)
    {
        var variance = parameter.GenericParameterAttributes & GenericParameterAttributes.VarianceMask;
        var prefix = variance == GenericParameterAttributes.Covariant ? "out "
            : variance == GenericParameterAttributes.Contravariant ? "in " : "";
        return prefix + parameter.Name;
    }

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
            var element = ElementText(type.GetElementType()!, parameter);
            if (parameter.IsOut)
                return "out " + element;

            return (parameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.InteropServices.InAttribute)) ? "in " : "ref ") + element;
        }

        if (parameter.GetCustomAttribute<ParamArrayAttribute>() is not null && type.IsArray)
            return "params " + ElementText(type.GetElementType()!, parameter) + "[" + new string(',', type.GetArrayRank() - 1) + "]";

        return ElementText(type, parameter);
    }

    /// <summary>Element type text for a parameter shape: dynamic and tuple names apply to the
    /// element of a by-ref or params-array parameter too (round-11 F11-QA-06).</summary>
    private static string ElementText(Type type, ParameterInfo parameter) =>
        IsDynamic(parameter) ? "dynamic" : TupleText(type, parameter) ?? TypeName(type);

    // By-ref/array element modifiers are not reachable portably (Type.GetRequiredCustomModifiers
    // does not exist on net48), so detection uses the parameter modifiers: complete on .NET
    // Framework, degrading to System.Object where a runtime hides by-ref element modifiers
    // (round-11 F11-QA-06 follow-up from the net8 CI leg). The fixture probes calibrate the
    // expected words per runtime, so the degradation stays pinned rather than silent.
    private static bool IsDynamic(ParameterInfo parameter) =>
        parameter.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.DynamicAttribute");

    /// <summary>Tuple rendering with element names when the parameter carries them
    /// (<c>TupleElementNamesAttribute</c>); null renders the plain ValueTuple type.</summary>
    private static string? TupleText(Type type, ICustomAttributeProvider? source)
    {
        if (source is null || type.FullName is null || !type.FullName.StartsWith("System.ValueTuple", StringComparison.Ordinal))
            return null;

        var names = source.GetCustomAttributes(typeof(System.Runtime.CompilerServices.TupleElementNamesAttribute), false)
            .OfType<System.Runtime.CompilerServices.TupleElementNamesAttribute>()
            .FirstOrDefault()?.TransformNames;
        if (names is null)
            return null;

        // TransformNames flattens nested tuples and pads with empty entries (an 8-element tuple
        // carries a trailing "", a nested rest tuple carries two), so the usable names are the
        // non-empty ones in order; the element types flatten the same way by unwrapping the
        // 8th-argument rest tuple (round-11 F11-QA-07).
        var flatNames = names.Where(n => n is { Length: > 0 }).ToArray();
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

            // Roslyn wraps a lone rest element in ValueTuple`1 (and a nested tuple in the
            // rest slot in ValueTuple`1<ValueTuple<...>>, which is how an 8-tuple with a
            // nested 8th element stays distinct from a flat 9-tuple): unwrap the wrapper
            // instead of counting it as an element (round-11 F11-QA-07 follow-up).
            if (args.Length == 1 && current.FullName is not null && current.FullName.StartsWith("System.ValueTuple", StringComparison.Ordinal))
            {
                current = args[0];
                continue;
            }

            if (args.Length == 0)
                elementTypes.Add(current);
            else
                elementTypes.AddRange(args);
            break;
        }

        if (elementTypes.Count != flatNames.Length)
            return null;

        return "(" + string.Join(", ", elementTypes.Zip(flatNames, (t, n) => $"{TypeName(t)} {n}")) + ")";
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
        if (!IsVisibleAccessor(accessor) && !IsExplicitImpl(accessor))
            return "";

        var name = accessor!.Name.StartsWith("get_", StringComparison.Ordinal) || accessor.Name.Contains(".get_") ? "get" : "set";
        if (name == "set"
            && accessor.ReturnParameter.GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.IsExternalInit"))
        {
            name = "init";
        }

        var mods = ModsOf(accessor);
        var text = (mods.Length > 0 ? mods + " " : "") + name + ";";
        return accessor.IsPublic || IsExplicitImpl(accessor) ? $" {text}" : accessor.IsFamilyOrAssembly ? $" protected internal {text}" : $" protected {text}";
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
            .Where(i => !IsCoreLibrary(i) || IsAllowlistedCoreInterface(i))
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

    /// <summary>Whether a method is an explicit interface implementation (round-19 F19-QA-06):
    /// private, final, virtual and dotted (InterfaceName.Member).</summary>
    private static bool IsExplicitImpl(MethodInfo? method)
        => method is not null && method.IsPrivate && method.IsFinal && method.IsVirtual && method.Name.Contains('.');

    /// <summary>Snapshot line of a constructor (round-19 F19-QA-06): the obsolete marker rides
    /// the ctor line like every other member (previously dropped).</summary>
    private static string CtorLine(ConstructorInfo ctor)
    {
        var prefix = ctor.IsPublic ? "" : ctor.IsFamilyOrAssembly ? "protected internal " : "protected ";
        return $"  {prefix}ctor ({Parameters(ctor.GetParameters())}){ObsoleteSuffix(ctor)}";
    }

    private static string MethodLine(MethodInfo method, bool isExplicit = false)
    {
        var prefix = isExplicit || method.IsPublic ? "" : method.IsFamilyOrAssembly ? "protected internal " : "protected ";
        var methodMods = ModsOf(method);
        var mods = (methodMods.Length > 0 ? " " + methodMods : "") + ObsoleteSuffix(method);
        return $"  {prefix}method{mods} {(TupleText(method.ReturnType, method.ReturnParameter) ?? (IsDynamic(method.ReturnParameter) ? "dynamic" : TypeName(method.ReturnType)))} {method.Name}({Parameters(method.GetParameters())}){GenericConstraints(method)}";
    }

    /// <summary>The [dp: ...] metadata segment of a dependency-property field (round-19
    /// F19-QA-01): FrameworkPropertyMetadata flags plus the changed/coerce callback method
    /// names, so a metadata flip (BindsTwoWayByDefault, AffectsMeasure, ...) cannot ship
    /// behind an unchanged snapshot. The classifier strips this segment for break-labelling
    /// (the snapshot test itself compares it verbatim).</summary>
    private static string DpMetadataSegment(System.Windows.DependencyProperty dp, System.Windows.PropertyMetadata metadata)
    {
        var parts = new List<string>();
        // Union of the passed metadata and DefaultMetadata options (round-19
        // F19-QA-01): GetMetadata(owner) may hand back a sanitized clone whose
        // options were already transferred to the DependencyProperty at
        // registration, while DefaultMetadata retains the registered instance.
        var options = default(System.Windows.FrameworkPropertyMetadataOptions);
        if (metadata is System.Windows.FrameworkPropertyMetadata framework)
            options |= FrameworkFlagsOf(framework);
        if (dp.DefaultMetadata is System.Windows.FrameworkPropertyMetadata defaultFramework)
            options |= FrameworkFlagsOf(defaultFramework);
        if (options != default)
        {
            var flags = new List<string>();
            if (options.HasFlag(System.Windows.FrameworkPropertyMetadataOptions.AffectsMeasure)) flags.Add("AffectsMeasure");
            if (options.HasFlag(System.Windows.FrameworkPropertyMetadataOptions.AffectsArrange)) flags.Add("AffectsArrange");
            if (options.HasFlag(System.Windows.FrameworkPropertyMetadataOptions.AffectsRender)) flags.Add("AffectsRender");
            if (options.HasFlag(System.Windows.FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)) flags.Add("BindsTwoWayByDefault");
            if (options.HasFlag(System.Windows.FrameworkPropertyMetadataOptions.Inherits)) flags.Add("Inherits");
            if (options.HasFlag(System.Windows.FrameworkPropertyMetadataOptions.Journal)) flags.Add("Journal");
            if (flags.Count > 0)
                parts.Add(string.Join("+", flags));
        }

        if (metadata.PropertyChangedCallback is not null)
            parts.Add("changed=" + CallbackName(metadata.PropertyChangedCallback));
        if (metadata.CoerceValueCallback is not null)
            parts.Add("coerce=" + CallbackName(metadata.CoerceValueCallback));

        return parts.Count == 0 ? "" : " [dp: " + string.Join("; ", parts) + "]";
    }

    /// <summary>The FrameworkPropertyMetadataOptions of a metadata instance (round-19
    /// F19-QA-01): WPF exposes no getter, so the private options field is read by type -
    /// the field name is an implementation detail that may differ per runtime.</summary>
    private static System.Windows.FrameworkPropertyMetadataOptions FrameworkFlagsOf(System.Windows.FrameworkPropertyMetadata metadata)
    {
        // Union across every storage shape the runtimes use (round-19 F19-QA-01
        // follow-up): never early-return on a zero reading - one store may be
        // sanitized by registration cloning while another retains the flags.
        var result = default(System.Windows.FrameworkPropertyMetadataOptions);
        for (var type = metadata.GetType(); type is not null; type = type.BaseType)
        {
            var prop = type.GetProperty("Options", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
            if (prop is not null && prop.GetIndexParameters().Length == 0
                && prop.GetValue(metadata) is System.Windows.FrameworkPropertyMetadataOptions propOptions)
            {
                result |= propOptions;
            }
        }

        for (var type = metadata.GetType(); type is not null; type = type.BaseType)
        {
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (field.FieldType == typeof(System.Windows.FrameworkPropertyMetadataOptions)
                    && field.GetValue(metadata) is System.Windows.FrameworkPropertyMetadataOptions options)
                {
                    result |= options;
                }
                else if (field.Name.IndexOf("option", StringComparison.OrdinalIgnoreCase) >= 0
                    && field.GetValue(metadata) is { } raw)
                {
                    try
                    {
                        result |= (System.Windows.FrameworkPropertyMetadataOptions)Enum.ToObject(
                            typeof(System.Windows.FrameworkPropertyMetadataOptions),
                            Convert.ToInt32(raw, System.Globalization.CultureInfo.InvariantCulture));
                    }
                    catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
                    {
                    }
                }
            }
        }

        return result;
    }
    private static string CallbackName(System.Windows.PropertyChangedCallback callback)
    {
        var name = callback.Method.Name;
        // Compiler-generated (lambda) names embed build-specific numbering; pin the shape.
        return name.StartsWith("<", StringComparison.Ordinal) ? "lambda" : name;
    }

    private static string CallbackName(System.Windows.CoerceValueCallback callback)
    {
        var name = callback.Method.Name;
        return name.StartsWith("<", StringComparison.Ordinal) ? "lambda" : name;
    }

    /// <summary>The [dp: ...] segment for a DP field, resolving the registered metadata the
    /// way the field loop does (owner metadata for DependencyObjects, else DefaultMetadata).</summary>
    private static string DpMetadataSegmentForField(FieldInfo field)
    {
        if (field.GetValue(null) is not System.Windows.DependencyProperty dp)
            return "";

        var owner = dp.OwnerType;
        var metadata = owner is not null && typeof(System.Windows.DependencyObject).IsAssignableFrom(owner)
            ? dp.GetMetadata(owner)
            : dp.DefaultMetadata;
        return DpMetadataSegment(dp, metadata);
    }

    /// <summary>The [attr: ...] segment of a type header (round-19 F19-QA-01): the XAML-facing
    /// ContentProperty and TypeConverter attributes, whose retargeting is invisible to the
    /// member snapshot otherwise.</summary>
    private static string TypeAttributeText(Type type)
    {
        var parts = new List<string>();
        var content = type.GetCustomAttribute<System.Windows.Markup.ContentPropertyAttribute>();
        if (content is not null)
        {
            if (content.Name is not null)
            {
                parts.Add($"ContentProperty(\"{content.Name}\")");
            }
            else
            {
                // PropertyType is absent on the net48 ContentPropertyAttribute (round-19
                // F19-QA-01 follow-up): read it by reflection where the runtime has it.
                var propertyType = content.GetType().GetProperty("PropertyType")?.GetValue(content) as Type;
                parts.Add(propertyType is not null ? $"ContentProperty({TypeName(propertyType)})" : "ContentProperty(unnamed)");
            }
        }
        var converter = type.GetCustomAttribute<System.ComponentModel.TypeConverterAttribute>();
        if (converter is not null)
        {
            var converterType = Type.GetType(converter.ConverterTypeName ?? "");
            parts.Add($"TypeConverter({(converterType is not null ? TypeName(converterType) : converter.ConverterTypeName)})");
        }

        return parts.Count == 0 ? "" : " [attr: " + string.Join("; ", parts) + "]";
    }

    /// <summary>Core-library interfaces pinned in lineage despite TFM drift (round-19
    /// F19-QA-01): dropping IDisposable from a type must show in the snapshot; the list
    /// stays to interfaces present on every shipping TFM with identical spelling.</summary>
    private static bool IsAllowlistedCoreInterface(Type iface)
    {
        var key = iface.IsGenericType ? iface.GetGenericTypeDefinition().FullName : iface.FullName;
        return key is not null && CoreInterfaceAllowlist.Contains(key, StringComparer.Ordinal);
    }

    private static readonly string[] CoreInterfaceAllowlist =
    {
        "System.IDisposable",
        "System.Collections.IEnumerable",
        "System.Collections.IEnumerator",
        "System.Collections.Generic.IEnumerable`1",
        "System.Collections.Generic.IEnumerator`1",
        "System.ComponentModel.INotifyPropertyChanged",
        "System.ComponentModel.INotifyPropertyChanging",
        "System.IEquatable`1",
        "System.IComparable`1",
    };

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

    // Synthetic shapes pinning the generator paths the live API does not exercise yet
    // (round-11 F11-QA-03): sealed override, init, volatile, dynamic, remove accessor,
    // variance and >7-element tuples. Custom-modifier detection (dynamic/in/init/volatile)
    // is invisible to reflection on .NET (Core) runtimes and visible on .NET Framework, so
    // the expected words come from a runtime probe instead of literals.
    // Custom-modifier visibility is per-shape and per-runtime (the net8 CI leg surfaces
    // field/init required modifiers but not by-ref parameter ones; .NET Framework surfaces
    // all; .NET 10 surfaces none), so each expected word is calibrated by the exact
    // detection the generator performs for that shape (round-11 F11-QA-03 follow-up).
    private static readonly bool _dynamicVisible =
        IsDynamic(FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.Shapes)).GetParameters()[0]);
    private static readonly bool _inVisible =
        FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.Shapes)).GetParameters()[1]
            .GetRequiredCustomModifiers().Contains(typeof(System.Runtime.InteropServices.InAttribute));
    private static readonly bool _initVisible =
        FixtureProperty(typeof(FixtureBase), nameof(FixtureBase.InitOnly)).SetMethod!.ReturnParameter
            .GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.IsExternalInit");
    private static readonly bool _volatileVisible =
        FixtureField(typeof(FixtureStatics), nameof(FixtureStatics.Tick))
            .GetRequiredCustomModifiers().Any(m => m.FullName == "System.Runtime.CompilerServices.IsVolatile");

    // Fixture reflection lookups: the nested fixture types are private and their members
    // span public/protected/static, so every lookup goes through these unrestricted helpers
    // (round-11 F11-QA-03 follow-up: NonPublic-only GetMethod misses members of a private
    // nested type, and default-flag GetEvent misses static/protected events).
    private static MethodInfo FixtureMethod(Type type, string name) =>
        type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)!;

    private static PropertyInfo FixtureProperty(Type type, string name) =>
        type.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)!;

    private static EventInfo FixtureEvent(Type type, string name) =>
        type.GetEvent(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)!;

    private static FieldInfo FixtureField(Type type, string name) =>
        type.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)!;

    private static string DynamicWord => _dynamicVisible ? "dynamic" : "System.Object";
    private static string InWord => _inVisible ? "in" : "ref";
    private static string InitWord => _initVisible ? "init" : "set";

    private abstract class FixtureBase
    {
        public virtual string Name { get; set; } = "";
        public virtual string Title { get; set; } = "";
        public virtual string Mode { get; protected set; } = "";

        public virtual event EventHandler Changed { add { } remove { } }
        protected virtual event EventHandler Muted { add { } remove { } }
        public string InitOnly { get; init; } = "";
        public dynamic Anything { get; set; } = null!;
        public (int A, string B) Pair { get; set; }
    }

    private interface IFixtureKind
    {
        string Kind { get; }
    }

    private sealed class FixtureDerived : FixtureBase, IFixtureKind
    {
        public sealed override string Title { get; set; } = "";
        public override string Mode { get; protected set; } = "";
        public string Kind { get; set; } = "";
        protected override event EventHandler Muted { add { } remove { } }
    }

    private class FixtureStatics
    {
        public static event EventHandler Pinged { add { } remove { } }
        public volatile int Tick;
        public const int Limit = 3;
        public readonly int Serial;
        public dynamic Field = null!;

        public FixtureStatics()
        {
            Serial = 0;
            Tick = 0;
        }
    }

    private class FixtureOperators
    {
        public static FixtureOperators operator +(FixtureOperators a, FixtureOperators b) => a;

        public static implicit operator int(FixtureOperators a) => 0;
    }

    private class FixtureIndexer
    {
        public int this[int index] => index;
    }

    private sealed class FixtureExplicit : IFixtureKind
    {
        string IFixtureKind.Kind => "";
    }

    private sealed class FixtureObsoleteCtor
    {
        [Obsolete("Use the parameterless constructor.")]
        public FixtureObsoleteCtor(int value)
        {
        }

        public FixtureObsoleteCtor()
        {
        }
    }

    private class FixtureOuter<TOuter>
    {
        public sealed class Inner<TInner>
        {
        }

        public sealed class Plain
        {
        }
    }

    private sealed class FixtureDpOwner : System.Windows.DependencyObject
    {
        public static readonly System.Windows.DependencyProperty FlagsProperty =
            System.Windows.DependencyProperty.Register(
                nameof(Flags),
                typeof(int),
                typeof(FixtureDpOwner),
                new System.Windows.FrameworkPropertyMetadata(
                    0,
                    System.Windows.FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | System.Windows.FrameworkPropertyMetadataOptions.AffectsMeasure,
                    OnFlagsChanged,
                    CoerceFlags));

        public static readonly System.Windows.DependencyProperty PlainProperty =
            System.Windows.DependencyProperty.Register(nameof(Plain), typeof(int), typeof(FixtureDpOwner), new System.Windows.PropertyMetadata(0));

        private static void OnFlagsChanged(System.Windows.DependencyObject d, System.Windows.DependencyPropertyChangedEventArgs e)
        {
        }

        private static object CoerceFlags(System.Windows.DependencyObject d, object value) => value;

        public int Flags
        {
            get => (int)GetValue(FlagsProperty);
            set => SetValue(FlagsProperty, value);
        }

        public int Plain
        {
            get => (int)GetValue(PlainProperty);
            set => SetValue(PlainProperty, value);
        }
    }

    [System.Windows.Markup.ContentProperty(nameof(Title))]
    [System.ComponentModel.TypeConverter(typeof(FixtureTypeConverter))]
    private class FixtureAttributed
    {
        public string Title { get; set; } = "";
    }

    private sealed class FixtureTypeConverter : System.ComponentModel.TypeConverter
    {
    }

    private sealed class FixtureDisposable : IDisposable
    {
        public void Dispose()
        {
        }
    }

    private sealed class FixtureFormattable : IFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => "";
    }

    private static class FixtureMethods
    {
        public static (int A, string B, long C, long D, long E, long F, long G, long H) Eight(
            (int A, string B, long C, long D, long E, long F, long G, long H) t) => t;

        public static (int A, string B, long C, long D, long E, long F, long G, long H, long I) Nine(
            (int A, string B, long C, long D, long E, long F, long G, long H, long I) t) => t;

        public static (int A, string B, long C, long D, long E, long F, long G, (long H, long I)) Nested(
            (int A, string B, long C, long D, long E, long F, long G, (long H, long I)) t) => t;

        public static void Shapes(ref dynamic d, in (int X, string Y) t, out dynamic o)
        {
            _ = t;
            o = d;
        }

        public static void Params(params dynamic[] rest) => _ = rest;

        public static void TupleParams(params (int X, string Y)[] tuples) => _ = tuples;

        public static void Probe([System.Runtime.InteropServices.In] ref int x) => _ = x;
    }

    [Fact]
    public void Generator_pins_per_accessor_modifiers()
    {
        var derived = typeof(FixtureDerived);
        var title = PropertyLine(FixtureProperty(derived, nameof(FixtureDerived.Title)));
        Assert.Contains("sealed override get;", title);
        Assert.Contains("sealed override set;", title);
        var mode = PropertyLine(FixtureProperty(derived, nameof(FixtureDerived.Mode)));
        Assert.Contains("override get;", mode);
        Assert.Contains("protected override set;", mode);
        var kind = PropertyLine(FixtureProperty(derived, nameof(FixtureDerived.Kind)));
        Assert.Contains("virtual get;", kind);
        Assert.Contains(" set;", kind);
        Assert.DoesNotContain("virtual set;", kind);
        var baseName = PropertyLine(FixtureProperty(typeof(FixtureBase), nameof(FixtureBase.Name)));
        Assert.Contains("virtual get;", baseName);
        Assert.Contains("virtual set;", baseName);
        var init = AccessorText(FixtureProperty(typeof(FixtureBase), nameof(FixtureBase.InitOnly)).SetMethod);
        Assert.Contains(InitWord + ";", init);
    }

    [Fact]
    public void Generator_pins_event_remove_segments()
    {
        var baseLine = EventLine(FixtureEvent(typeof(FixtureBase), nameof(FixtureBase.Changed)));
        Assert.Contains("[remove: public virtual]", baseLine);
        var derivedLine = EventLine(FixtureEvent(typeof(FixtureDerived), "Muted"));
        Assert.Contains("[remove: protected override]", derivedLine);
        var staticLine = EventLine(FixtureEvent(typeof(FixtureStatics), nameof(FixtureStatics.Pinged)));
        Assert.Contains("static", staticLine);
        Assert.Contains("[remove: public static]", staticLine);
    }

    [Fact]
    public void Generator_pins_parameter_shapes()
    {
        var shapes = FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.Shapes));
        var parameters = shapes.GetParameters();
        Assert.Equal("ref " + DynamicWord, ParameterText(parameters[0]));
        Assert.Equal(InWord + " (System.Int32 X, System.String Y)", ParameterText(parameters[1]));
        Assert.Equal("out " + DynamicWord, ParameterText(parameters[2]));
        var rest = FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.Params)).GetParameters()[0];
        Assert.Equal("params " + DynamicWord + "[]", ParameterText(rest));
        var tuples = FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.TupleParams)).GetParameters()[0];
        Assert.Equal("params (System.Int32 X, System.String Y)[]", ParameterText(tuples));
    }

    [Fact]
    public void Generator_pins_tuple_shapes()
    {
        var eight = FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.Eight));
        const string eightText = "(System.Int32 A, System.String B, System.Int64 C, System.Int64 D, System.Int64 E, System.Int64 F, System.Int64 G, System.Int64 H)";
        Assert.Equal(eightText, TupleText(eight.GetParameters()[0].ParameterType, eight.GetParameters()[0]));
        Assert.Equal(eightText, TupleText(eight.ReturnType, eight.ReturnParameter));
        var nine = FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.Nine));
        Assert.Equal("(System.Int32 A, System.String B, System.Int64 C, System.Int64 D, System.Int64 E, System.Int64 F, System.Int64 G, System.Int64 H, System.Int64 I)",
            TupleText(nine.GetParameters()[0].ParameterType, nine.GetParameters()[0]));
        var nested = FixtureMethod(typeof(FixtureMethods), nameof(FixtureMethods.Nested));
        var nestedParam = nested.GetParameters()[0];
        Assert.Equal("(System.Int32 A, System.String B, System.Int64 C, System.Int64 D, System.Int64 E, System.Int64 F, System.Int64 G, System.Int64 H, System.Int64 I)",
            TupleText(nestedParam.ParameterType, nestedParam));
    }

    [Fact]
    public void Generator_pins_variance_and_field_shapes()
    {
        Assert.Equal("TOut", TypeName(typeof(FixtureVariance<,>).GetGenericArguments()[0]));
        Assert.Equal("Crystal.UI.Tests.FixtureVariance<out TOut, in TIn>", TypeHeaderName(typeof(FixtureVariance<,>)));
        var statics = typeof(FixtureStatics);
        Assert.Equal(_volatileVisible ? " volatile" : "", FieldModifierText(FixtureField(statics, nameof(FixtureStatics.Tick))));
        Assert.Equal(" const", FieldModifierText(FixtureField(statics, nameof(FixtureStatics.Limit))));
        Assert.Equal(DynamicWord, FieldTypeText(FixtureField(statics, nameof(FixtureStatics.Field))));
        Assert.Equal(DynamicWord, PropertyTypeText(FixtureProperty(typeof(FixtureBase), nameof(FixtureBase.Anything))));
        Assert.Equal("(System.Int32 A, System.String B)", PropertyTypeText(FixtureProperty(typeof(FixtureBase), nameof(FixtureBase.Pair))));
    }

    [Fact]
    public void Generator_pins_operator_shapes()
    {
        var addLine = MethodLine(FixtureMethod(typeof(FixtureOperators), "op_Addition"));
        Assert.Contains("op_Addition", addLine);
        Assert.Contains("static", addLine);
        Assert.Contains("op_Implicit", MethodLine(FixtureMethod(typeof(FixtureOperators), "op_Implicit")));
    }

    [Fact]
    public void Generator_pins_indexer_shape()
    {
        var line = PropertyLine(FixtureProperty(typeof(FixtureIndexer), "Item"));
        Assert.Contains("Item[System.Int32 index]", line);
    }

    [Fact]
    public void Generator_pins_explicit_impl_shapes()
    {
        var prop = typeof(FixtureExplicit)
            .GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .First(p => p.Name.EndsWith(".Kind", StringComparison.Ordinal));
        var line = PropertyLine(prop);
        Assert.Contains("IFixtureKind.Kind", line);
        Assert.Contains("get;", line);
    }

    [Fact]
    public void Generator_pins_obsolete_ctor()
    {
        var ctor = typeof(FixtureObsoleteCtor).GetConstructor(new[] { typeof(int) })!;
        Assert.Contains("[obsolete: Use the parameterless constructor.]", CtorLine(ctor));
    }

    [Fact]
    public void Generator_pins_nested_generic_header()
    {
        Assert.Equal(
            "Crystal.UI.Tests.PublicApiSnapshotTests+FixtureOuter<TOuter>+Inner<TInner>",
            TypeHeaderName(typeof(FixtureOuter<int>.Inner<string>).GetGenericTypeDefinition()));
        Assert.Equal(
            "Crystal.UI.Tests.PublicApiSnapshotTests+FixtureOuter<TOuter>+Plain",
            TypeHeaderName(typeof(FixtureOuter<int>.Plain).GetGenericTypeDefinition()));
    }

    [Fact]
    public void Generator_pins_dp_metadata_segment()
    {
        var flags = DpMetadataSegmentForField(FixtureField(typeof(FixtureDpOwner), nameof(FixtureDpOwner.FlagsProperty)));
        Assert.Contains("BindsTwoWayByDefault", flags);
        Assert.Contains("AffectsMeasure", flags);
        Assert.Contains("changed=OnFlagsChanged", flags);
        Assert.Contains("coerce=CoerceFlags", flags);
        Assert.Equal("", DpMetadataSegmentForField(FixtureField(typeof(FixtureDpOwner), nameof(FixtureDpOwner.PlainProperty))));
    }

    [Fact]
    public void Generator_pins_type_attribute_segment()
    {
        var text = TypeAttributeText(typeof(FixtureAttributed));
        Assert.Contains("ContentProperty(\"Title\")", text);
        Assert.Contains("TypeConverter(Crystal.UI.Tests.PublicApiSnapshotTests+FixtureTypeConverter)", text);
    }

    [Fact]
    public void Generator_pins_core_interface_allowlist()
    {
        Assert.Contains("IDisposable", Lineage(typeof(FixtureDisposable)));
        Assert.DoesNotContain("IFormattable", Lineage(typeof(FixtureFormattable)));
    }

    private static string TypeName(Type type)
    {
        if (type.IsGenericParameter)
            // Variance is recorded once, on the type header (TypeHeaderName); use sites render
            // the bare parameter name (round-11 F11-QA-08).
            return type.Name;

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

/// <summary>Variance fixture for the snapshot generator facts (round-11 F11-QA-03/08).</summary>
internal interface FixtureVariance<out TOut, in TIn>
{
    TOut Echo(TIn input);
}

