using Lifting.Core;
using System.Diagnostics.CodeAnalysis;

namespace Lifting.Data;

public static class CatalogRegistry {
    static Dictionary<string, CatalogDefinition> _definitions = [];

    public static void Initialize(Stream defaultStream, Stream? userStream) 
        => _definitions = CatalogJson.Load(defaultStream, userStream);

    public static IReadOnlyDictionary<string, CatalogDefinition> GetAll()
        => _definitions;

    public static CatalogDefinition Get(string id)
        => _definitions[id];

    public static bool Contains(string id)
        => _definitions.ContainsKey(id);

    public static bool TryGet(string id, [MaybeNullWhen(false)] out CatalogDefinition definition)
        => _definitions.TryGetValue(id, out definition);
}
