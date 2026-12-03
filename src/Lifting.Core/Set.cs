
namespace Lifting.Core;

public sealed record class Set : ITickable {

    internal Set CopyTo(Block parent) => new(Definition, parent) {

        Reps = Reps,
        RIR = RIR,
        Weight = Weight,
        WeightModifier = WeightModifier,
        WeightUnit = WeightUnit,
        RestDuration = RestDuration,
        BodyweightGrams = BodyweightGrams,
        IsSided = IsSided,
        IsWarmup = IsWarmup,
        Notes = Notes
    };

    public Block Parent { get; }
    public ExerciseDefinition Definition { get; }
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Set(
        ExerciseDefinition definition,
        Block parent) {

        Parent = parent;
        Definition = definition;
        IsSided = Definition.DefaultSeparateSides ?? false;
    }

    public Set Duplicate() {

        Set copy = this with {

            Id = Guid.CreateVersion7(),
            Elapsed = TimeSpan.Zero,
            IsActive = false,
            IsWarmup = false,
            Notes = null
        };

        copy.SetActive = null;
        return copy;
    }

    public bool Equals(Set? other)
        => other is not null &&
        Id == other.Id;

    public override int GetHashCode()
        => Id.GetHashCode();

    // Runtime state
    public event Action<Set>? SetActive;
    public TimeSpan Elapsed { get; internal set; }
    public bool IsActive { get; private set; }

    // Tuples are used to represent different data for each side, if IsSided is false then only the first tuple is evaluated.
    public (decimal Left, decimal Right) Reps { get; set; } // Partial reps are allowed.
    public (int Left, int Right) RIR { get; set; }
    public (decimal Left, decimal Right) Weight { get; set; }
    public (decimal Left, decimal Right) WeightModifier { get; set; }

    // Optional settings down here will take a default
    public WeightUnit WeightUnit { get; set; } = CoreContext.DefaultWeightUnit;
    public TimeSpan RestDuration { get; set; } // Copied from history, editable per set.
    public decimal BodyweightGrams { get; set; } = CoreContext.BodyWeight;
    public bool IsSided { get; set; }
    public bool IsWarmup { get; set; }

    // Optional
    public string? Notes { get; set; }

    // To be called by Workout.Activate()
    internal void Pause()
        => IsActive = false;
    internal void Resume() {

        IsActive = true;
        SetActive?.Invoke(this);
    }

    public void Tick(TimeSpan elapsed) {

        if (!IsActive)
            return;

        Elapsed += elapsed;
    }

    private TimeSpan FindRestDuration() {

        Workout w = Parent.Parent;

    }
}
