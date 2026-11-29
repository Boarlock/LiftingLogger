
namespace Lifting.Core;

public sealed class Block(Workout parent) : ITickable {

    public Workout Parent { get; } = parent;
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public string Name => _customName
        ?? (Sets.Count == 0
            ? "Empty"
            : string.Join(" + ", Sets.Select(s => s.Definition.Name).Distinct()));

    public List<Set> Sets { get; } = [];
    public IReadOnlyDictionary<MuscleGroup, float> Groups => Sets
        .SelectMany(s => s.Definition.Contributions)
        .GroupBy(c => CalculationUtility.GetGroup(c.Muscle))
        .ToDictionary(g => g.Key, g => g.Max(c => c.Contribution));

    public TimeSpan Elapsed { get; private set; }
    public bool IsActive { get; private set; }

    private string? _customName;

    public void Rename(string? name) => _customName = name; // null restores the automatic name

    public Guid AddSet() {

        if (Sets is { Count: 0 })
            return new Guid();

        Set newSet = Sets[^1].Duplicate();

        Sets.Add(newSet);
        return newSet.Id;
    }

    public Guid AddSet(ExerciseDefinition def) {

        Set newSet = new(def, this);

        Sets.Add(newSet);
        return newSet.Id;
    }

    public bool RemoveSet(Guid id)
        => Sets.RemoveAll(s => s.Id == id) > 0;
    
    public void Pause()
        => IsActive = false;

    public void Resume()
        => IsActive = true;

    public void Tick(TimeSpan elapsed) {

        if (!IsActive)
            return;

        Elapsed += elapsed;

        foreach (Set set in Sets)
            set.Tick(elapsed);
    }
}
