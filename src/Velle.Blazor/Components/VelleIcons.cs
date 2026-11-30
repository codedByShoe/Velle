using System.Collections.Frozen;
using System.IO.Compression;
using System.Text.Json;

namespace Velle.Blazor;

/// <summary>
/// Provides access to the full embedded Lucide icon catalog used by <see cref="VelleIcon"/>.
/// </summary>
public static class VelleIcons
{
    private const string ResourceName = "Velle.Blazor.lucide-icons.json.br";

    private static readonly Lazy<FrozenDictionary<string, string>> Catalog = new(LoadCatalog, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// Total number of Lucide icon names (including common aliases) available in <see cref="VelleIcon"/>.
    /// </summary>
    public static int Count => Catalog.Value.Count;

    /// <summary>
    /// Returns all available Lucide icon names in the embedded catalog.
    /// </summary>
    public static IReadOnlyCollection<string> Names => Catalog.Value.Keys;

    /// <summary>
    /// Determines whether an icon name exists in the embedded Lucide catalog.
    /// </summary>
    /// <param name="name">Lucide icon slug (for example, <c>"rocket"</c> or <c>"circle-check"</c>).</param>
    public static bool Contains(string? name) =>
        !string.IsNullOrWhiteSpace(name) && Catalog.Value.ContainsKey(name.Trim());

    /// <summary>
    /// Attempts to look up the inner SVG geometry markup for a Lucide icon name.
    /// </summary>
    /// <param name="name">Lucide icon slug (case-insensitive).</param>
    /// <param name="svgBody">When found, receives the inner SVG elements to render inside <c>&lt;svg viewBox="0 0 24 24"&gt;</c>.</param>
    public static bool TryGetSvgBody(string? name, out string svgBody)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            svgBody = string.Empty;
            return false;
        }

        return Catalog.Value.TryGetValue(name.Trim(), out svgBody!);
    }

    private static FrozenDictionary<string, string> LoadCatalog()
    {
        var assembly = typeof(VelleIcons).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Missing embedded icon catalog resource '{ResourceName}'.");
        using var brotli = new BrotliStream(stream, CompressionMode.Decompress);
        var entries = JsonSerializer.Deserialize<Dictionary<string, string>>(brotli)
            ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        return entries.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }
}
