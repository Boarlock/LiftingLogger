namespace Lifting.Core;

public class Set {

    public ExerciseDefinition Ident { get; }

    public Set(ExerciseDefinition ident) {

        Ident = ident;
        Groups = Ident.Contributions
            .Select(c => CalculationUtility.GetGroup(c.Muscle))
            .Distinct()
            .ToArray();
    }

    public bool IsActive { get; private set; }
    public MuscleGroup[] Groups { get; }

    public float? Reps { get; set; } // Partial reps are allowed
    public int? RIR { get; set; } // Properties are nullable to stay empty until populated
    public decimal? Weight { get; set; }
    public WeightUnit WeightUnit { get; set; }
}
