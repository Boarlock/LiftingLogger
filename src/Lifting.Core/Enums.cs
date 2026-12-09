namespace Lifting.Core;

public enum WeightUnit { Pounds = 0, Kilos } // Pounds can be default

public static class WeightUnitExtensions {

    public static string Symbol(this WeightUnit unit) => unit switch {

        WeightUnit.Pounds => "lb",
        WeightUnit.Kilos => "kg",
        _ => throw new ArgumentOutOfRangeException(nameof(unit))
    };
}

public enum LoadType { None = 0, Total, PerSide, Bodyweight, BodyweightSided }
public enum SettingsDecision { Save, Discard, Cancel }

public enum MuscleGroup {

    None  = 0,
    Chest,
    Back,
    Shoulders,
    UpperArms,
    LowerArms,
    Core,
    UpperLegs,
    LowerLegs
}

public enum Muscle {

    None = 0,
    ClavicularHead,
    SternalHead,
    CostalHead,
    PectoralisMinor,
    SerratusAnterior,
    ThoracicLats,
    LumbarLats,
    UpperTrapezius,
    MiddleTrapezius,
    LowerTrapezius,
    Rhomboids,
    TeresMajor,
    RotatorCuff,
    ErectorSpinae,
    QuadratusLumborum,
    AnteriorDeltoid,
    LateralDeltoid,
    PosteriorDeltoid,
    LongBicep,
    ShortBicep,
    Brachialis,
    Brachioradialis,
    LongTricep,
    LateralTricep,
    MedialTricep,
    WristFlexors,
    WristExtensors,
    Pronators,
    Supinators,
    UpperAbs,
    LowerAbs,
    ExternalObliques,
    InternalObliques,
    TransverseAbs,
    RectusFemoris,
    VastusLateralis,
    VastusMedialis,
    VastusIntermedius,
    BicepsFemorisLongHead,
    BicepsFemorisShortHead,
    Semitendinosus,
    Semimembranosus,
    GluteusMaximus,
    GluteusMedius,
    GluteusMinimus,
    HipAbductors,
    HipAdductors,
    HipFlexors,
    MedialCalves,
    LateralCalves,
    Soleus,
    TibialisAnterior
}
