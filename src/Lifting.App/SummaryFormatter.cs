using Lifting.Core;

namespace Lifting.App;

// Turns WorkoutSummary data into display values. No UI types in here,
// so everything is plain strings/numbers and easy to unit test.
public static class SummaryFormatter {

    // ---------- Side handling ----------

    // Unsided sets only use Left (see comment in Set.cs)
    public static decimal Collapse(SetSummary set, (decimal Left, decimal Right) value)
        => set.IsSided ? value.Left + value.Right : value.Left;

    // Volume in grams with the sided + PerSide rules applied
    public static decimal Volume(SetSummary set) {

        if (set.IsSided)
            return set.TotalVolume.Left + set.TotalVolume.Right;

        // Unsided PerSide = both limbs moving the entered weight (e.g. DB bench)
        return set.Definition.LoadType is LoadType.PerSide
            ? set.TotalVolume.Left * 2
            : set.TotalVolume.Left;
    }

    // ---------- Workout totals ----------

    public static IEnumerable<SetSummary> WorkingSets(WorkoutSummary summary)
        => summary.Blocks.SelectMany(b => b.Sets).Where(s => !s.IsWarmup);

    public static decimal TotalVolumeGrams(WorkoutSummary summary)
        => WorkingSets(summary).Sum(s => Volume(s));

    public static decimal TotalReps(WorkoutSummary summary)
        => WorkingSets(summary).Sum(s => Collapse(s, s.Reps));

    // Fractional sets per group: each set adds its highest contribution
    // within a group, so 3 tricep heads don't triple-count one set.
    public static List<(MuscleGroup Group, decimal Sets)> GroupSets(WorkoutSummary summary) {

        var totals = new Dictionary<MuscleGroup, decimal>();

        foreach (var set in WorkingSets(summary)) {

            var perGroup = set.Groups
                .GroupBy(c => CalculationUtility.GetGroup(c.Muscle))
                .Select(g => (Group: g.Key, Amount: (decimal)g.Max(c => c.Contribution)));

            foreach (var (group, amount) in perGroup)
                totals[group] = totals.GetValueOrDefault(group) + amount;
        }

        return [.. totals
            .Where(kv => kv.Key is not MuscleGroup.None)
            .OrderByDescending(kv => kv.Value)
            .Select(kv => (kv.Key, kv.Value))];
    }

    // ---------- Text ----------

    public static string Unit(WeightUnit unit)
        => unit is WeightUnit.Kilos ? "kg" : "lb";

    public static string Number(decimal value)
        => value.ToString("0.##");

    public static string Weight(decimal grams, WeightUnit unit)
        => $"{Number(CalculationUtility.FromGrams(grams, unit))} {Unit(unit)}";

    // "1:02:15" or "4:30"
    public static string Duration(TimeSpan time)
        => time.TotalHours >= 1
            ? time.ToString(@"h\:mm\:ss")
            : time.ToString(@"m\:ss");

    // Weight as the user entered it, not grams
    public static string Load(SetSummary set, decimal entered, decimal modifier) {

        string unit = Unit(set.WGUnit);

        return set.Definition.LoadType switch {

            LoadType.Total => $"{Number(entered)} {unit}",
            LoadType.PerSide => $"{Number(entered)} {unit} each",
            LoadType.Bodyweight or LoadType.BodyweightSided => modifier switch {

                0m => "BW",
                > 0m => $"BW + {Number(modifier)} {unit}",
                _ => $"BW − {Number(-modifier)} {unit}"
            },
            _ => "—"
        };
    }

    // One side: "135 lb × 10 @ RIR 2"
    static string Side(SetSummary set, decimal weight, decimal modifier, decimal reps, int rir)
        => $"{Load(set, weight, modifier)} × {Number(reps)} @ RIR {rir}";

    // Whole set, one line per side when sided
    public static string SetLine(SetSummary set) {

        string left = Side(set, set.Weight.Left, set.WeightModifier.Left, set.Reps.Left, set.RIR.Left);

        if (!set.IsSided)
            return left;

        string right = Side(set, set.Weight.Right, set.WeightModifier.Right, set.Reps.Right, set.RIR.Right);
        return $"L  {left}\nR  {right}";
    }

    // EstimatedORM is already in the set's own unit
    public static string OneRepMax(SetSummary set) {

        string unit = Unit(set.WGUnit);

        return set.IsSided
            ? $"e1RM  L {set.EstimatedORM.Left} / R {set.EstimatedORM.Right} {unit}"
            : $"e1RM  {set.EstimatedORM.Left} {unit}";
    }

    public static string Performed(int completed)
        => completed switch {

            <= 1 => "First time",
            _ => $"Performed {completed} times"
        };
}
