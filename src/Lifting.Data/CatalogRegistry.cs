using Lifting.Core;

namespace Lifting.Data;

public static class CatalogRegistry {
    static Dictionary<string, CatalogDefinition> _definitions = [];

    public static void Initialize(Stream stream)
        => _definitions = CatalogJson.Load(stream);

    public static CatalogDefinition Get(string id)
        => _definitions[id];
}
