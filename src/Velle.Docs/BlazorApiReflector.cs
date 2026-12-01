using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components;
using Velle.Blazor;

namespace Velle.Docs;

internal sealed class BlazorApiReflector
{
    private static readonly Regex CollapseWhitespace = new(@"\s+", RegexOptions.Compiled);
    private readonly Dictionary<string, string> summaries;
    private readonly NullabilityInfoContext nullability = new();

    public BlazorApiReflector()
    {
        var assembly = typeof(VelleStyles).Assembly;
        var xmlPath = Path.ChangeExtension(assembly.Location, ".xml");
        if (!File.Exists(xmlPath))
        {
            xmlPath = Path.Combine(AppContext.BaseDirectory, "Velle.Blazor.xml");
        }

        if (!File.Exists(xmlPath))
        {
            throw new InvalidDataException($"Missing XML documentation file for Velle.Blazor at '{xmlPath}'.");
        }

        var document = XDocument.Load(xmlPath);
        summaries = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var member in document.Root?.Element("members")?.Elements("member") ?? [])
        {
            var name = member.Attribute("name")?.Value;
            var summary = member.Element("summary");
            if (!string.IsNullOrEmpty(name) && summary is not null)
            {
                summaries[name] = FlattenXml(summary);
            }
        }
    }

    public string SummaryOf(Type type) =>
        summaries.GetValueOrDefault($"T:{type.FullName}", "");

    public BlazorParameterDoc[] ParametersOf(Type componentType)
    {
        var instance = Activator.CreateInstance(componentType);
        var properties = componentType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(prop => prop.GetCustomAttribute<ParameterAttribute>() is not null)
            .OrderBy(prop => prop.MetadataToken)
            .ToArray();

        return properties.Select(prop =>
        {
            var required = prop.GetCustomAttribute<EditorRequiredAttribute>() is not null;
            var typeName = FormatPropertyType(prop);
            var defaultValue = required ? "—" : FormatDefaultValue(prop.GetValue(instance));
            var key = $"P:{prop.DeclaringType?.FullName}.{prop.Name}";
            var description = summaries.GetValueOrDefault(key, "");
            return new BlazorParameterDoc(prop.Name, typeName, required, defaultValue, description);
        }).ToArray();
    }

    public BlazorCompanionDoc[] CompanionsOf(IReadOnlyList<Type> companionTypes) =>
        companionTypes.Select(type => new BlazorCompanionDoc(
            type.Name,
            SummaryOf(type),
            ParametersOf(type))).ToArray();

    public BlazorTypeDoc[] SupportingTypesOf(Type componentType, IReadOnlyList<Type> companionTypes, IReadOnlyList<Type> extraTypes)
    {
        var assembly = typeof(VelleStyles).Assembly;
        var discovered = new List<Type>();
        var seen = new HashSet<Type>();

        foreach (var type in companionTypes.Prepend(componentType))
        {
            var props = type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(prop => prop.GetCustomAttribute<ParameterAttribute>() is not null)
                .OrderBy(prop => prop.MetadataToken);

            foreach (var prop in props)
            {
                CollectSupportingTypes(prop.PropertyType, assembly, seen, discovered);
            }
        }

        foreach (var extra in extraTypes)
        {
            if (seen.Add(extra))
            {
                discovered.Add(extra);
            }
        }

        return discovered.Select(ReflectSupportingType).ToArray();
    }

    private void CollectSupportingTypes(Type type, Assembly blazorAssembly, HashSet<Type> seen, List<Type> discovered)
    {
        if (type.IsGenericType)
        {
            foreach (var arg in type.GetGenericArguments())
            {
                CollectSupportingTypes(arg, blazorAssembly, seen, discovered);
            }
            return;
        }

        if (type.IsArray && type.GetElementType() is { } elementType)
        {
            CollectSupportingTypes(elementType, blazorAssembly, seen, discovered);
            return;
        }

        if (type.Assembly != blazorAssembly || typeof(IComponent).IsAssignableFrom(type))
        {
            return;
        }

        if (seen.Add(type))
        {
            discovered.Add(type);
        }
    }

    private BlazorTypeDoc ReflectSupportingType(Type type)
    {
        var description = SummaryOf(type);

        if (type.IsEnum)
        {
            var members = type
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .OrderBy(field => field.MetadataToken)
                .Select(field => new BlazorMemberDoc(
                    field.Name,
                    summaries.GetValueOrDefault($"F:{type.FullName}.{field.Name}", "")))
                .ToArray();
            return new BlazorTypeDoc(type.Name, "enum", description, members);
        }

        if (type.IsAbstract && type.IsSealed)
        {
            var props = type
                .GetProperties(BindingFlags.Public | BindingFlags.Static)
                .OrderBy(prop => prop.MetadataToken)
                .Select(prop => new BlazorMemberDoc(
                    prop.Name,
                    summaries.GetValueOrDefault($"P:{type.FullName}.{prop.Name}", "")));

            var methods = type
                .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(method => !method.IsSpecialName)
                .OrderBy(method => method.MetadataToken)
                .Select(method => new BlazorMemberDoc(
                    FormatMethodSignature(method),
                    summaries.GetValueOrDefault(MethodXmlKey(method), "")));

            return new BlazorTypeDoc(type.Name, "static class", description, props.Concat(methods).ToArray());
        }

        var recordMembers = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(prop => prop.Name != "EqualityContract")
            .OrderBy(prop => prop.MetadataToken)
            .Select(prop => new BlazorMemberDoc(
                $"{prop.Name} ({FormatPropertyType(prop)})",
                summaries.GetValueOrDefault($"P:{type.FullName}.{prop.Name}", "")))
            .ToArray();
        return new BlazorTypeDoc(type.Name, "record", description, recordMembers);
    }

    private string FormatPropertyType(PropertyInfo property)
    {
        var info = nullability.Create(property);
        return FormatType(info);
    }

    private string FormatParameterType(ParameterInfo parameter)
    {
        var info = nullability.Create(parameter);
        return FormatType(info);
    }

    private string FormatMethodSignature(MethodInfo method)
    {
        var parameters = method.GetParameters().Select(param =>
        {
            var modifier = param.IsOut ? "out " : param.ParameterType.IsByRef ? "ref " : "";
            var paramType = FormatParameterType(param);
            return $"{modifier}{paramType} {param.Name}";
        });
        return $"{method.Name}({string.Join(", ", parameters)})";
    }

    private static string MethodXmlKey(MethodInfo method)
    {
        var parameters = method.GetParameters().Select(param =>
        {
            var t = param.ParameterType;
            var isByRef = t.IsByRef;
            if (isByRef) t = t.GetElementType()!;
            return XmlTypeName(t) + (isByRef ? "@" : "");
        }).ToArray();

        var suffix = parameters.Length == 0 ? "" : $"({string.Join(",", parameters)})";
        return $"M:{method.DeclaringType?.FullName}.{method.Name}{suffix}";
    }

    private static string XmlTypeName(Type type)
    {
        if (!type.IsGenericType)
        {
            return type.FullName ?? type.Name;
        }

        var genericName = type.GetGenericTypeDefinition().FullName!;
        var tick = genericName.IndexOf('`');
        if (tick >= 0) genericName = genericName[..tick];
        var args = string.Join(",", type.GetGenericArguments().Select(XmlTypeName));
        return $"{genericName}{{{args}}}";
    }

    private static string FormatType(NullabilityInfo info)
    {
        var type = info.Type;
        if (type.IsByRef)
        {
            type = type.GetElementType()!;
        }

        if (Nullable.GetUnderlyingType(type) is { } underlying)
        {
            return FormatSimpleTypeName(underlying) + "?";
        }

        string formatted;
        if (type.IsArray)
        {
            var element = info.ElementType is not null
                ? FormatType(info.ElementType)
                : FormatSimpleTypeName(type.GetElementType()!);
            formatted = element + "[]";
        }
        else if (type.IsGenericType)
        {
            var name = type.Name;
            var tick = name.IndexOf('`');
            if (tick >= 0) name = name[..tick];
            var args = info.GenericTypeArguments.Length > 0
                ? info.GenericTypeArguments.Select(FormatType)
                : type.GetGenericArguments().Select(FormatSimpleTypeName);
            formatted = $"{name}<{string.Join(", ", args)}>";
        }
        else
        {
            formatted = FormatSimpleTypeName(type);
        }

        if (!type.IsValueType && info.ReadState == NullabilityState.Nullable)
        {
            formatted += "?";
        }

        return formatted;
    }

    private static string FormatSimpleTypeName(Type type) => type switch
    {
        _ when type == typeof(string) => "string",
        _ when type == typeof(bool) => "bool",
        _ when type == typeof(int) => "int",
        _ when type == typeof(long) => "long",
        _ when type == typeof(double) => "double",
        _ when type == typeof(float) => "float",
        _ when type == typeof(decimal) => "decimal",
        _ when type == typeof(object) => "object",
        _ when type == typeof(void) => "void",
        _ => type.Name,
    };

    private static string FormatDefaultValue(object? value) => value switch
    {
        null => "null",
        bool b => b ? "true" : "false",
        string s => $"\"{s}\"",
        Enum e => e.ToString(),
        ICollection { Count: 0 } => "[]",
        IEnumerable enumerable when !enumerable.GetEnumerator().MoveNext() => "[]",
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "null",
    };

    private static string FlattenXml(XElement element)
    {
        var sb = new StringBuilder();
        AppendNodes(element, sb);
        return CollapseWhitespace.Replace(sb.ToString(), " ").Trim();
    }

    private static void AppendNodes(XElement element, StringBuilder sb)
    {
        foreach (var node in element.Nodes())
        {
            switch (node)
            {
                case XText text:
                    sb.Append(text.Value);
                    break;
                case XElement child when child.Name.LocalName == "see":
                    if (child.Attribute("langword")?.Value is { } langword)
                    {
                        sb.Append(langword);
                    }
                    else if (child.Attribute("cref")?.Value is { } cref)
                    {
                        sb.Append(FormatCref(cref));
                    }
                    else
                    {
                        AppendNodes(child, sb);
                    }
                    break;
                case XElement child:
                    AppendNodes(child, sb);
                    break;
            }
        }
    }

    private static string FormatCref(string cref)
    {
        var colon = cref.IndexOf(':');
        var kind = colon > 0 ? cref[..colon] : "";
        var body = colon >= 0 ? cref[(colon + 1)..] : cref;
        var paren = body.IndexOf('(');
        if (paren >= 0) body = body[..paren];

        var parts = body.Split('.');
        if (kind == "F" && parts.Length >= 2)
        {
            return $"{parts[^2]}.{parts[^1]}";
        }

        return parts.Length > 0 ? parts[^1] : body;
    }
}
