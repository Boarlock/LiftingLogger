using Lifting.Core;
using System.Text.RegularExpressions;

namespace Lifting.Data;

public record struct MuscleCatalogDefinition(Muscle Muscle, float Contribution);

public static class UserUtility {

    public static async Task AddToCatalog(
        string name,
        LoadType loadType,
        bool? defaultSeparateSides = null,
        params MuscleCatalogDefinition[] muscles) {

        string cleaned = Regex.Replace(name, @"[^a-zA-Z0-9-]", "").ToLower().Replace(' ', '-');

        var entry = new CatalogJsonEntry {

            Name = name,
            LoadType = loadType,
            Id = cleaned,
            DefaultSeparateSides = defaultSeparateSides,
        };

        foreach (var muscle in muscles) {

            if (muscle.Contribution is < 0 or > 1)
                throw new ArgumentOutOfRangeException(nameof(muscles), $"Invalid contribution for {muscle.Muscle}.");

            if (entry.Muscles.ContainsKey(muscle.Muscle))
                throw new ArgumentException($"Duplicate contribution for {muscle.Muscle}.", nameof(muscles));

            if (CatalogRegistry.Get(entry.Id) != null)
                throw new InvalidOperationException($"Exercise '{entry.Id}' already exists.");

            entry.Muscles[muscle.Muscle] = (int)Math.Round(muscle.Contribution * 100);
        }

        await CatalogJson.AppendAsync(CoreContext.UserCatalogPath!, entry);
    }
}
