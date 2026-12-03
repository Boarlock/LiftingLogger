using Lifting.Core;

namespace Lifting.Data;

internal sealed class SettingsRow {

    public WeightUnit WeightUnit { get; init; } 
    public TimeSpan DefaultRest { get; init; } 
    public decimal BodyWeight { get; init; }

    public static SettingsRow From(Settings s) => new() {

        WeightUnit = s.WeightUnit,
        DefaultRest = s.DefaultRest,
        BodyWeight = s.BodyWeight
    };

    public Settings ToSettings() => new() {

        WeightUnit = WeightUnit,
        DefaultRest = DefaultRest,
        BodyWeight = BodyWeight
    };
}
