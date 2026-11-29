
namespace Lifting.Core;

public sealed class Set {

    public Block Parent { get; init; }
    public ExerciseDefinition Definition { get; init; }

    public Set(
        ExerciseDefinition definition,
        Block parent) {

        Parent = parent;
        Definition = definition;
        IsSided = Definition.DefaultSeparateSides ?? false;
    }

    public TimeSpan Elapsed { get; private set; }
    public bool IsActive { get; private set; }

    // Tuples are used to represent different data for each side, if IsSided is false then only the first tuple is evaluated.
    public (decimal Left, decimal Right) Reps { get; set; } // Partial reps are allowed.
    public (int Left, int Right) RIR { get; set; }
    public (decimal Left, decimal Right) Weight { get; set; }
    public (decimal Left, decimal Right) WeightModifier { get; set; }

    // Optional settings down here will take a default
    public WeightUnit WeightUnit { get; set; } = CoreContext.DefaultWeightUnit;
    public TimeSpan? RestDuration { get; set; } // Copied from history, editable per set.
    public decimal BodyweightGrams { get; set; } // Copied from history, editable per set.
    public bool IsSided { get; set; }
    public bool IsWarmup { get; set; } = false;

    // Optional
    public string? Notes { get; set; }
}
