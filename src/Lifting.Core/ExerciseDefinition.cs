using System.Collections.Immutable;

namespace Lifting.Core;

public readonly record struct MuscleContribution(Muscle Muscle, float Contribution);
public sealed class ExerciseDefinition(
    string id,
    string name,
    bool? defaultSeparateSides,
    LoadType loadType,
    IEnumerable<MuscleContribution> contributions) {

    public string Id { get; } = id;
    public string Name { get; } = name;
    public bool? DefaultSeparateSides { get; } = defaultSeparateSides;
    public LoadType LoadType { get; } = loadType;

    public ImmutableArray<MuscleContribution> Contributions { get; } = ImmutableArray.CreateRange(contributions);
}
