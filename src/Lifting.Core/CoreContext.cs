
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Lifting.Data")]

namespace Lifting.Core;

public static class CoreContext {

    public static TimeProvider Time { get; set; } = TimeProvider.System;
    public static WeightUnit DefaultWeightUnit { get; set; } = WeightUnit.Pounds;
}
