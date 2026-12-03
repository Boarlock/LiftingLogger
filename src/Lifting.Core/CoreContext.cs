
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Lifting.Data")]

namespace Lifting.Core;

public static class CoreContext {

    public static TimeProvider Time { get; set; } = TimeProvider.System;

    public static WeightUnit DefaultWeightUnit { get; set; }
    public static decimal BodyWeight { get; set; }

    public static void ReloadContext(
        WeightUnit? defaultWeightUnit = null,
        decimal? bodyWeight = null) {

        if (defaultWeightUnit is not null) {
            DefaultWeightUnit = defaultWeightUnit.Value;
        }

        if (bodyWeight is not null) {
            BodyWeight = bodyWeight.Value;
        }   
    }
}
