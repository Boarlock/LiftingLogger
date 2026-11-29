using Lifting.Core;
using SQLite;

namespace Lifting.Data;

internal sealed class SetRow {

    [PrimaryKey] public Guid Id { get; set; }
    [Indexed] public Guid BlockId { get; set; }

    public int Position { get; set; }
    public string ExerciseId { get; set; } = "";

    public decimal RepsLeft { get; set; }
    public decimal RepsRight { get; set; }
    public int RirLeft { get; set; }
    public int RirRight { get; set; }
    public decimal WeightLeft { get; set; }
    public decimal WeightRight { get; set; }
    public decimal ModifierLeft { get; set; }
    public decimal ModifierRight { get; set; }

    public WeightUnit WeightUnit { get; set; }
    public TimeSpan? RestDuration { get; set; }
    public TimeSpan Elapsed { get; set; }
    public decimal BodyweightGrams { get; set; }
    public bool IsSided { get; set; }
    public bool IsWarmup { get; set; }
    public string? Notes { get; set; }

    public static SetRow From(Set s, int position) => new() {

        Id = s.Id,
        BlockId = s.Parent.Id,
        Position = position,
        ExerciseId = s.Definition.Id,
        RepsLeft = s.Reps.Left,
        RepsRight = s.Reps.Right,
        RirLeft = s.RIR.Left,
        RirRight = s.RIR.Right,
        WeightLeft = s.Weight.Left,
        WeightRight = s.Weight.Right,
        ModifierLeft = s.WeightModifier.Left,
        ModifierRight = s.WeightModifier.Right,
        WeightUnit = s.WeightUnit,
        RestDuration = s.RestDuration,
        Elapsed = s.Elapsed,
        BodyweightGrams = s.BodyweightGrams,
        IsSided = s.IsSided,
        IsWarmup = s.IsWarmup,
        Notes = s.Notes
    };

    public Set ToSet(Block parent) => new(ExerciseRegistry.Get(ExerciseId), parent) {

        Id = Id,
        Reps = (RepsLeft, RepsRight),
        RIR = (RirLeft, RirRight),
        Weight = (WeightLeft, WeightRight),
        WeightModifier = (ModifierLeft, ModifierRight),
        WeightUnit = WeightUnit,
        RestDuration = RestDuration,
        Elapsed = Elapsed,
        BodyweightGrams = BodyweightGrams,
        IsSided = IsSided,
        IsWarmup = IsWarmup,
        Notes = Notes
    };
}
