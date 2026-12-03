using Lifting.Core;

namespace Lifting.Data;

public static class ExerciseRegistry {
    static Dictionary<string, ExerciseDefinition> _definitions = [];

    public static void Initialize(Stream stream)
        => _definitions = ExerciseCatalogLoader.Load(stream);

    public static ExerciseDefinition Get(string id)
        => _definitions[id];
}
