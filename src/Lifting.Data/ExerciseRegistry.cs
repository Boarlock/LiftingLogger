using Lifting.Core;

namespace Lifting.Data;

public static class ExerciseRegistry {
    static Dictionary<string, ExerciseDefinition> _definitions = [];

    public static void InitializeAsync(Stream stream)
        => _definitions = ExerciseCatalogLoader.Load(stream);

    public static ExerciseDefinition Get(string id)
        => _definitions[id];
}
