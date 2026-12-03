
namespace Lifting.Core;

public sealed record Settings {

    public WeightUnit WeightUnit { get; init; } = WeightUnit.Pounds;
    public TimeSpan DefaultRest { get; init; } = TimeSpan.FromMinutes(2);
    public decimal BodyWeight { get; init; } = 62_006.0m;
}
