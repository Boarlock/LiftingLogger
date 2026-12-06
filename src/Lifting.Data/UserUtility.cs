using Lifting.Core;
using System.Text.RegularExpressions;

namespace Lifting.Data;

public sealed class RecentWorkoutEntry(string name, DateTimeOffset offset, TimeSpan elapsed) {
    public string Name { get; init; } = name;
    public string Date { get; init; } = offset.ToString("MMM dd, yyyy");
    public string Elapsed { get; init; } = $"{elapsed.Hours}h {elapsed.Minutes}m";
}
public record struct MuscleCatalogDefinition(Muscle Muscle, float Contribution);

public static class UserUtility {

    public static async Task<List<RecentWorkoutEntry>> GetRecentWorkoutsAsync()
        => await Database.GetRecentWorkoutsAsync(3);

    public static async Task AddToCatalog(
        string name,
        LoadType loadType,
        bool? defaultSeparateSides = null,
        params MuscleCatalogDefinition[] muscles) {

        string cleaned = Regex.Replace(name.Trim().ToLower().Replace(' ', '-'), @"[^a-z0-9-]", "");

        if (cleaned.Length == 0)
            throw new ArgumentException("Name must contain letters or digits.", nameof(name));

        var entry = new CatalogJsonEntry {

            Name = name,
            LoadType = loadType,
            Id = cleaned,
            DefaultSeparateSides = defaultSeparateSides,
        };

        if (CatalogRegistry.Contains(entry.Id))
            throw new InvalidOperationException($"Exercise '{entry.Id}' already exists.");

        foreach (var muscle in muscles) {

            if (muscle.Contribution is < 0 or > 1)
                throw new ArgumentOutOfRangeException(nameof(muscles), $"Invalid contribution for {muscle.Muscle}.");

            if (entry.Muscles.ContainsKey(muscle.Muscle))
                throw new ArgumentException($"Duplicate contribution for {muscle.Muscle}.", nameof(muscles));

            entry.Muscles[muscle.Muscle] = (int)Math.Round(muscle.Contribution * 100);
        }

        await CatalogJson.AppendAsync(CoreContext.UserCatalogPath!, entry);
    }
}
