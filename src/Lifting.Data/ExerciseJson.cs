using System.Text.Json;
using System.Text.Json.Serialization;
using Lifting.Core;

namespace Lifting.Data;

internal sealed class ExerciseJson {

    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public bool? DefaultSeparateSides { get; set; }
    public LoadType LoadType { get; set; }

    public Dictionary<Muscle, int> Muscles { get; set; } = [];
}

public static class ExerciseCatalogLoader {

    static readonly JsonSerializerOptions Options = new() {

        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public static Dictionary<string, ExerciseDefinition> Load(Stream stream) {

        var exercises = JsonSerializer.Deserialize<List<ExerciseJson>>(
            stream, Options)
            ?? throw new InvalidOperationException("Exercise catalogue is empty or invalid.");

        return exercises.ToDictionary(
            exercise => exercise.Id,
            exercise => {

                if (string.IsNullOrWhiteSpace(exercise.Id))
                    throw new InvalidDataException("An exercise has no ID.");

                if (string.IsNullOrWhiteSpace(exercise.Name))
                    throw new InvalidDataException($"Exercise '{exercise.Id}' has no name.");

                if (exercise.LoadType is LoadType.None)
                    throw new InvalidDataException($"Exercise '{exercise.Id}' has no loadType.");

                bool supportsSides = exercise.LoadType is
                    LoadType.PerSide or LoadType.BodyweightSided;

                if (supportsSides != exercise.DefaultSeparateSides.HasValue)
                    throw new InvalidDataException($"Exercise '{exercise.Id}' has invalid defaultSeparateSides.");

                var contributions = exercise.Muscles.Select(muscle => {

                    if (muscle.Value is < 0 or > 100)
                        throw new InvalidDataException(
                            $"Invalid contribution for {muscle.Key} in {exercise.Id}.");

                    return new MuscleContribution(muscle.Key, muscle.Value / 100f);
                });

                return new ExerciseDefinition(
                    exercise.Id,
                    exercise.Name,
                    exercise.DefaultSeparateSides,
                    exercise.LoadType,
                    contributions);
            });
    }
}
