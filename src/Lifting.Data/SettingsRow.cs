using Lifting.Core;
using SQLite;

namespace Lifting.Data;

internal sealed class SettingsRow {

    [PrimaryKey] public int Id { get; set; } = 1; // always one row
    public WeightUnit WeightUnit { get; set; } 
    public TimeSpan DefaultRest { get; set; } 
    public decimal BodyWeight { get; set; }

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
