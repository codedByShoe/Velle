using System.Reflection;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components;

namespace Velle.Blazor.Tests;

public class XmlDocumentationTests
{
    [Fact]
    public void AllPublicVelleComponentsAndParametersHaveXmlDocumentation()
    {
        var assembly = typeof(VelleButton).Assembly;
        var xmlPath = Path.ChangeExtension(assembly.Location, ".xml");

        Assert.True(File.Exists(xmlPath), $"Expected XML documentation file at '{xmlPath}'.");

        var document = XDocument.Load(xmlPath);
        var summaries = document.Root!
            .Element("members")!
            .Elements("member")
            .ToDictionary(
                member => member.Attribute("name")!.Value,
                member => member.Element("summary")?.Value.Trim() ?? string.Empty,
                StringComparer.Ordinal);

        var componentTypes = assembly
            .GetExportedTypes()
            .Where(type => typeof(IComponent).IsAssignableFrom(type) && type.Name.StartsWith("Velle", StringComparison.Ordinal))
            .OrderBy(type => type.Name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(75, componentTypes.Length);

        var missingTypes = new List<string>();
        var missingParameters = new List<string>();

        foreach (var type in componentTypes)
        {
            var typeKey = $"T:{type.FullName}";
            if (!summaries.TryGetValue(typeKey, out var typeSummary) || string.IsNullOrWhiteSpace(typeSummary))
            {
                missingTypes.Add(type.Name);
            }

            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (property.GetCustomAttribute<ParameterAttribute>() is null)
                {
                    continue;
                }

                var propertyKey = $"P:{type.FullName}.{property.Name}";
                if (!summaries.TryGetValue(propertyKey, out var propertySummary) || string.IsNullOrWhiteSpace(propertySummary))
                {
                    missingParameters.Add($"{type.Name}.{property.Name}");
                }
            }
        }

        Assert.Empty(missingTypes);
        Assert.Empty(missingParameters);
    }
}
