using System.Collections.Immutable;

namespace Lifting.Core;

public sealed record WorkoutSummary {

    public WorkoutSummary(
        int completed,
        string name,
        DateTimeOffset startedAt,
        TimeSpan elapsed,
        IEnumerable<BlockSummary> blocks) {

        Completed = completed;
        Name = name;
        StartedAt = startedAt;
        Elapsed = elapsed;
        Blocks = [..blocks];
    }

    public int Completed { get; init; }
    public string Name { get; init; }
    public DateTimeOffset StartedAt { get; init; }
    public TimeSpan Elapsed { get; init; }
    public ImmutableArray<BlockSummary> Blocks { get; init; }

    public static WorkoutSummary From(Workout workout, int completed) {

        List<BlockSummary> blockSummaries = [];

        foreach (Block block in workout.Blocks) {

            List<SetSummary> setSummaries = [];

            foreach (Set set in block.Sets) {

                SetSummary setSummary = new(

                    definition: set.Definition,
                    groups: CalculationUtility.GroupContribution(set),
                    elapsed: set.Elapsed,
                    reps: set.Reps,
                    rir: set.RIR,
                    weight: set.Weight,
                    weightModifier: set.WeightModifier,
                    wgUnit: set.WeightUnit,
                    restDuration: set.RestDuration,
                    bodyweight: set.BodyweightGrams,
                    isSided: set.IsSided,
                    isWarmup: set.IsWarmup,
                    notes: set.Notes,
                    effectiveWeight: CalculationUtility.EffectiveWeight(set),
                    totalVolume: CalculationUtility.TotalVolume(set),
                    estimatedORM: CalculationUtility.EstimatedOneRepMax(set)
                );

                setSummaries.Add(setSummary);
            }

            var blockSummary = new BlockSummary(

                name: block.Name,
                elapsed: block.Elapsed,
                sets: setSummaries
            );

            blockSummaries.Add(blockSummary);
        }

        return new WorkoutSummary(

            completed: completed,
            name: workout.Name,
            startedAt: workout.StartedAt,
            elapsed: workout.Elapsed,
            blocks: blockSummaries
        );
    }
}

public sealed record BlockSummary {

    public BlockSummary(
        string name,
        TimeSpan elapsed,
        IEnumerable<SetSummary> sets) {

        Name = name;
        Elapsed = elapsed;
        Sets = [.. sets];
    }

    public string Name { get; init; }
    public TimeSpan Elapsed { get; init; }
    public ImmutableArray<SetSummary> Sets { get; init; }
}

public sealed record SetSummary {

    public SetSummary(
        CatalogDefinition definition,
        ImmutableArray<MuscleContribution> groups,
        TimeSpan elapsed,
        (decimal, decimal) reps,
        (int, int) rir,
        (decimal, decimal) weight,
        (decimal, decimal) weightModifier,
        WeightUnit wgUnit,
        TimeSpan restDuration,
        decimal bodyweight,
        bool isSided,
        bool isWarmup,
        string? notes,
        (decimal, decimal) effectiveWeight,
        (decimal, decimal) totalVolume,
        (int, int) estimatedORM) {

            Definition = definition;
            Groups = groups;
            Elapsed = elapsed;
            Reps = reps;
            RIR = rir;
            Weight = weight;
            WeightModifier = weightModifier;
            WGUnit = wgUnit;
            RestDuration = restDuration;
            Bodyweight = bodyweight;
            IsSided = isSided;
            IsWarmup = isWarmup;
            Notes = notes;
            EffectiveWeight = effectiveWeight;
            TotalVolume = totalVolume;
            EstimatedORM = estimatedORM;
    }

    public CatalogDefinition Definition { get; init; }
    public ImmutableArray<MuscleContribution> Groups { get; init; }
    public TimeSpan Elapsed { get; init; }
    public (decimal Left, decimal Right) Reps { get; init; }
    public (int Left, int Right) RIR { get; init; }
    public (decimal Left, decimal Right) Weight { get; init; }
    public (decimal Left, decimal Right) WeightModifier { get; init; }
    public WeightUnit WGUnit { get; init; }
    public TimeSpan RestDuration { get; init; }
    public decimal Bodyweight { get; init; }
    public bool IsSided { get; init; }
    public bool IsWarmup { get; init; }
    public string? Notes { get; init; }
    public (decimal Left, decimal Right) EffectiveWeight { get; init; }
    public (decimal Left, decimal Right) TotalVolume { get; init; }
    public (int Left, int Right) EstimatedORM { get; init; }
}
