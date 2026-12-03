using Lifting.Core;

namespace Lifting.Data;

public static class CatalogRegistry {
    static Dictionary<string, CatalogDefinition> _definitions = [];

    public static void Initialize(Stream defaultStream, Stream? userStream) 
        => _definitions = CatalogJson.Load(defaultStream, userStream);

    public static CatalogDefinition Get(string id)
        => _definitions[id];

    // CatalogRegistry
    public static bool Contains(string id)
        => _definitions.ContainsKey(id);
}
