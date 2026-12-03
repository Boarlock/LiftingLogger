
namespace Lifting.Core;

public sealed record Settings {

    public WeightUnit WeightUnit { get; init; } = WeightUnit.Pounds;
    public TimeSpan DefaultRest { get; init; } = TimeSpan.FromSeconds(90);
    public decimal BodyWeight { get; init; } = 62_006.0m;
}
