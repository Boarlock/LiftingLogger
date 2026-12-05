using System.Collections.Immutable;
using System.Numerics;

namespace Lifting.Core;

public readonly record struct WeightPlate {

    private decimal Weight { get; init; }

    public readonly decimal Grams { get; init; }
    public WeightUnit Unit { get; init; }

    public WeightPlate(decimal weight, WeightUnit unit) {

        if (Normalize(weight, unit) is 0m)
            return;

        Weight = weight;
        Unit = unit;

        Grams = unit switch {

            WeightUnit.Pounds => weight * 453.59237m,
            WeightUnit.Kilos => weight * 1000m,
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };
    }

    // Plates are normalized to the nearest available plate size, plates are placed on both sides of the barbell, so the weight is halved for each side.
    private static decimal Normalize(decimal Weight, WeightUnit Unit) {

        if (Weight <= 0)
            return 0m;

        if (Unit is WeightUnit.Pounds) {

            if (Weight is > 110m)
                return 55m;

            if (Weight is > 90m)
                return 45m;

            if (Weight is > 70m)
                return 35m;

            if (Weight is > 50m)
                return 25m;

            if (Weight is > 30m)
                return 15m;

            if (Weight is > 20m)
                return 10m;

            if (Weight is > 10m)
                return 5m;

            if (Weight is > 5m)
                return 2.5m;

            return 0m;
        }

        if (Weight > 100m)
            return 50m;

        if (Weight > 50m)
            return 25m;

        if (Weight > 40m)
            return 20m;

        if (Weight > 30m)
            return 15m;

        if (Weight > 20m)
            return 10m;

        if (Weight > 10m)
            return 5m;

        if (Weight > 5m)
            return 2.5m;

        if (Weight > 2.5m)
            return 1.25m;

        return 0m;
    }
}

public static class CalculationUtility {
    private const decimal PoundsToGrams = 453.59237m;

    public static (T, T) Add<T>((T Left, T Right) a, (T Left, T Right) b)
        where T : INumber<T>
        => (a.Left + b.Left, a.Right + b.Right);

    public static (T, T) Multiply<T>((T Left, T Right) a, (T Left, T Right) b)
        where T : INumber<T>
        => (a.Left * b.Left, a.Right * b.Right);

    public static (decimal, decimal) ToGrams((decimal, decimal) value, WeightUnit unit) {

        (decimal Left, decimal Right) grams = unit switch {

            WeightUnit.Pounds => Multiply(value, (PoundsToGrams, PoundsToGrams)),
            WeightUnit.Kilos => Multiply(value, (1000m, 1000m)),
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };

        return (decimal.Round(grams.Left, 0, MidpointRounding.AwayFromZero),
            decimal.Round(grams.Right, 0, MidpointRounding.AwayFromZero));
    }

    public static decimal FromGrams(decimal grams, WeightUnit unit) {

        return unit switch {

            WeightUnit.Pounds => grams / PoundsToGrams,
            WeightUnit.Kilos => grams / 1000m,
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };
    }

    public static MuscleGroup GetGroup(Muscle muscle) {

        return muscle switch {

            Muscle.ClavicularHead or
            Muscle.SternalHead or
            Muscle.CostalHead or
            Muscle.PectoralisMinor or
            Muscle.SerratusAnterior
                => MuscleGroup.Chest,

            Muscle.UpperTrapezius or
            Muscle.MiddleTrapezius or
            Muscle.LowerTrapezius or
            Muscle.Rhomboids or
            Muscle.ThoracicLats or
            Muscle.LumbarLats or
            Muscle.TeresMajor or
            Muscle.ErectorSpinae
                => MuscleGroup.Back,

            Muscle.AnteriorDeltoid or
            Muscle.LateralDeltoid or
            Muscle.PosteriorDeltoid or
            Muscle.RotatorCuff
                => MuscleGroup.Shoulders,

            Muscle.LongBicep or
            Muscle.ShortBicep or
            Muscle.Brachialis or
            Muscle.LongTricep or
            Muscle.MedialTricep or
            Muscle.LateralTricep
                => MuscleGroup.UpperArms,

            Muscle.Brachioradialis or
            Muscle.WristFlexors or
            Muscle.WristExtensors or
            Muscle.Pronators or
            Muscle.Supinators
                => MuscleGroup.LowerArms,

            Muscle.UpperAbs or
            Muscle.LowerAbs or
            Muscle.ExternalObliques or
            Muscle.InternalObliques or
            Muscle.TransverseAbs or
            Muscle.QuadratusLumborum
                => MuscleGroup.Core,

            Muscle.RectusFemoris or
            Muscle.VastusLateralis or
            Muscle.VastusMedialis or
            Muscle.VastusIntermedius or
            Muscle.BicepsFemorisLongHead or
            Muscle.BicepsFemorisShortHead or
            Muscle.Semitendinosus or
            Muscle.Semimembranosus or
            Muscle.GluteusMaximus or
            Muscle.GluteusMedius or
            Muscle.GluteusMinimus or
            Muscle.HipAbductors or
            Muscle.HipAdductors or
            Muscle.HipFlexors
                => MuscleGroup.UpperLegs,

            Muscle.MedialCalves or
            Muscle.LateralCalves or
            Muscle.Soleus or
            Muscle.TibialisAnterior
                => MuscleGroup.LowerLegs,

            _ => MuscleGroup.None
        };
    }

    public static (decimal, decimal) TotalVolume(Set set)
        => Multiply(set.Reps, EffectiveWeight(set));

    public static (decimal, decimal) TotalVolume(params Set[] sets) {

        var total = (0m, 0m);

        foreach (Set set in sets)
            total = Add(total, TotalVolume(set));

        return total;
    }

    public static (int, int) EstimatedOneRepMax(Set set) {

        var load = EffectiveWeight(set);

        return (EstimateSide(load.Left, set.Reps.Left, set.WeightUnit),
                EstimateSide(load.Right, set.Reps.Right, set.WeightUnit));
    }

    public static (decimal Left, decimal Right) EffectiveWeight(Set set)
        => set.Definition.LoadType switch {

            LoadType.Total or LoadType.PerSide
                => ToGrams(set.Weight, set.WeightUnit),
            LoadType.Bodyweight or LoadType.BodyweightSided
                => AddBodyweight(ToGrams(set.WeightModifier, set.WeightUnit), set.BodyweightGrams),
            LoadType.None
                => throw new InvalidOperationException("Exercise has no load type.")
        };

    public static ImmutableArray<MuscleContribution> GroupContribution(Set set)
        => set.Definition.Contributions;

    public static Dictionary<WeightPlate, int> GetPlatesForWeight(decimal grams, WeightUnit unit, decimal? barbellWeight = null) {

        decimal actualBarbellWeight = barbellWeight ?? unit switch {

            WeightUnit.Pounds => 20m * PoundsToGrams,
            WeightUnit.Kilos => 20m * 1000m,
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };

        grams -= actualBarbellWeight;

        if (grams < 0)
            throw new ArgumentOutOfRangeException(nameof(grams), "Weight is less than the barbell weight.");

        var plates = new Dictionary<WeightPlate, int>();

        while (true) {

            WeightPlate plate = unit switch {

                WeightUnit.Pounds => new WeightPlate(grams, unit),
                WeightUnit.Kilos => new WeightPlate(grams, unit),
                _ => throw new ArgumentOutOfRangeException(nameof(unit))
            };

            if (plate.Grams <= 0)
                break;

            if (!plates.TryAdd(plate, 1))
                plates[plate] += 1;

            grams -= plate.Grams;
        }

        return plates;
    }

    private static int EstimateSide(decimal grams, decimal reps, WeightUnit unit) {

        if (reps < 1)
            return 0; // No full rep, so nothing to estimate

        decimal oneRepMax = reps > 10
            ? grams * (30 + reps) / 30   // Epley: w * (1 + r / 30)
            : grams * 36 / (37 - reps);  // Brzycki: w * 36 / (37 - r)

        // Round first so 224.9994 lb doesn't floor to 224
        return (int)Math.Floor(Math.Round(FromGrams(oneRepMax, unit), 2));
    }

    private static (decimal, decimal) AddBodyweight(
    (decimal Left, decimal Right) modifier,
    decimal bodyweight)
        => (Math.Max(0m, bodyweight + modifier.Left),
            Math.Max(0m, bodyweight + modifier.Right));
}
