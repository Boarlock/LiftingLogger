using Lifting.Core;
using System.Text.RegularExpressions;

namespace Lifting.Data;

public sealed class RecentWorkoutEntry(Workout workout) {

    public Workout Workout { get; init; } = workout;
    public string Name { get; init; } = workout.CustomName ?? "Workout";
    public string DateTime { get; init; } = $"{workout.StartedAt.ToLocalTime().ToString("MMM dd, yyyy")} | {(int)workout.Elapsed.TotalHours}h {workout.Elapsed.Minutes}m";
}

public sealed class RecentWorkoutsSummary(decimal totalVolume, decimal totalReps, int totalSets) {

    public string TotalVolume { get; init; } = CalculationUtility.FromGrams(totalVolume, CoreContext.DefaultWeightUnit).ToString("N1") + " " + CoreContext.DefaultWeightUnit.Symbol();
    public string TotalReps { get; init; } = totalReps.ToString("N1");
    public int TotalSets { get; init; } = totalSets;
}

public record struct MuscleCatalogDefinition(Muscle Muscle, float Contribution);

public static class UserUtility {

    // Seeder: use once to populate the database with sample workouts for testing
    /*public static async Task SeedTestWorkoutsAsync() {

        (string? Name, int DaysAgo, int Hour, int Minute, int Minutes, Action<Workout> Fill)[] samples = [

            ("Oldest (should not show)", 6, 7, 30, 45, w =>
            AddSets(w, "barbell-bench-press", false, (10, 135, false), (8, 155, false))),

        ("Pull Day", 4, 18, 15, 58, w => {

            AddSets(w, "barbell-bent-over-row", false, (10, 95, true), (8, 135, false), (8, 135, false));
            AddSets(w, "one-arm-dumbbell-row", true, (10, 50, false), (10, 50, false));
        }),

        (null, 2, 12, 5, 72, w => {

            AddSets(w, "flat-dumbbell-bench-press", false, (12, 40, false), (10, 50, false));
            AddSets(w, "push-up", false, (20, 0, false));
        }),

        ("Leg Day", 1, 21, 15, 95, w => {

            AddSets(w, "barbell-back-squat", false, (10, 135, true), (8, 225, false), (8, 225, false), (6, 245, false));
            AddSets(w, "bulgarian-split-squat", true, (10, 30, false), (10, 30, false));
        })];

        foreach (var (name, daysAgo, hour, minute, minutes, fill) in samples) {

            var workout = new Workout {

                StartedAt = new DateTimeOffset(DateTime.Today.AddDays(-daysAgo).AddHours(hour).AddMinutes(minute)),
                Elapsed = TimeSpan.FromMinutes(minutes)
            };

            workout.Rename(name);
            fill(workout);
            await Database.SaveWorkoutAsync(workout);
        }
    }

    // One block per exercise. "load" is the weight, or the +/- modifier for bodyweight exercises.
    static void AddSets(Workout workout, string exerciseId, bool sided,
        params (decimal Reps, decimal Load, bool Warmup)[] sets) {

        CatalogDefinition definition = CoreContext.Catalogs[exerciseId];
        Block block = workout.FindBlock(workout.AddBlock())!;

        foreach (var (reps, load, warmup) in sets) {

            Set set = block.FindSet(block.AddSet(definition))!;

            // Junk on purpose for unsided sets: the right side must be ignored when IsSided is false
            (decimal Left, decimal Right) repsPair = (reps, sided ? reps : 99);
            (decimal Left, decimal Right) loadPair = (load, sided ? load : 99);

            set.IsSided = sided;
            set.IsWarmup = warmup;
            set.WeightUnit = WeightUnit.Pounds;
            set.Reps = repsPair;

            if (definition.LoadType is LoadType.Bodyweight or LoadType.BodyweightSided)
                set.WeightModifier = loadPair;
            else
                set.Weight = loadPair;
        }
    }*/

    public static RecentWorkoutsSummary GetRecentWorkoutsSummary(List<RecentWorkoutEntry> entries) {

        decimal totalVolume = 0;
        decimal totalReps = 0;
        int totalSets = 0;

        foreach (var entry in entries) {

            foreach (var block in entry.Workout.Blocks) {

                foreach (var set in block.Sets) {

                    if (set.IsSided) {

                        var volume = CalculationUtility.TotalVolume(set);
                        totalVolume += (volume.Item1 + volume.Item2);
                        totalReps += (set.Reps.Left + set.Reps.Right);
                        totalSets++;
                        continue;
                    }

                    totalVolume += CalculationUtility.TotalVolume(set).Item1;
                    totalReps += set.Reps.Left;
                    totalSets++;
                }
            }
        }

        return new RecentWorkoutsSummary(totalVolume, totalReps, totalSets);
    }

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
