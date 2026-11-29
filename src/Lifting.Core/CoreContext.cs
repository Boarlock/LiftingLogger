
namespace Lifting.Core;

public static class CoreContext {

    public static TimeProvider Time { get; set; } = TimeProvider.System;
    public static WeightUnit DefaultWeightUnit {

        get;
        private set {

            field = DefaultWeightUnit == WeightUnit.Pounds ? WeightUnit.Kilos : WeightUnit.Pounds;
        }
    }
}
