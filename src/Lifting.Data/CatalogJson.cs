using System.Text.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Lifting.Core;

using Serializer = System.Text.Json.JsonSerializer;

namespace Lifting.Data;

internal sealed class CatalogJsonEntry {

    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public bool? DefaultSeparateSides { get; set; }
    public LoadType LoadType { get; set; }

    public Dictionary<Muscle, int> Muscles { get; set; } = [];
}

public static class CatalogJson {

    static readonly JsonSerializerOptions ReadOptions = new() {

        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    static readonly JsonSerializerOptions WriteOptions = new() {

        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, 
        Converters = { new JsonStringEnumConverter() }
    };

    public static Dictionary<string, CatalogDefinition> Load(Stream defaultStream, Stream userStream) {

        var defaultCatalog = Serializer.Deserialize<List<CatalogJsonEntry>>(
            defaultStream, ReadOptions)
            ?? throw new InvalidOperationException("Exercise catalogue is empty or invalid.");

        var userCatalog = Serializer.Deserialize<List<CatalogJsonEntry>>(
            userStream, ReadOptions)
            ?? throw new InvalidOperationException("User exercise catalogue is empty or invalid.");

        return defaultCatalog.ToDictionary(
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

                return new CatalogDefinition(
                    exercise.Id,
                    exercise.Name,
                    exercise.DefaultSeparateSides,
                    exercise.LoadType,
                    contributions);
            });
    }

    internal static async Task AppendAsync(string path, CatalogJsonEntry entry) {

        List<CatalogJsonEntry> all = [];

        if (File.Exists(path)) {

            await using var read = File.OpenRead(path);
            all = await Serializer.DeserializeAsync<List<CatalogJsonEntry>>(read, ReadOptions) ?? [];
        }

        if (all.Any(e => e.Id == entry.Id))
            throw new InvalidOperationException($"Exercise '{entry.Id}' already exists.");

        all.Add(entry);

        // Write to a temp file first so a crash mid-write can't corrupt the catalog
        string temp = path + ".tmp";

        await using (var write = File.Create(temp))
            await Serializer.SerializeAsync(write, all, WriteOptions);

        File.Move(temp, path, overwrite: true);
    }
        
}
