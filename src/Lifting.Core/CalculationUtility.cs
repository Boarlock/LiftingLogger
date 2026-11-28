namespace Lifting.Core;

public static class CalculationUtility {
    private const decimal PoundsToGrams = 453.59237m;

    public static long ToGrams(decimal value, WeightUnit unit) {

        decimal grams = unit switch {

            WeightUnit.Pounds => value * PoundsToGrams,
            WeightUnit.Kilos => value * 1000m,
            _ => throw new ArgumentOutOfRangeException(nameof(unit))
        };

        return decimal.ToInt64(decimal.Round(grams, 0, MidpointRounding.AwayFromZero));
    }

    public static decimal FromGrams(long grams, WeightUnit unit) {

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
                => MuscleGroup.LowerLegs
        };
    }
}