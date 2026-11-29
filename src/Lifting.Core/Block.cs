
namespace Lifting.Core;

public sealed class Block(Workout parent) {

    public Workout Parent { get; init; } = parent;
    public string Name { get; private set; } = "Empty";

    public List<Set> Sets { get; } = [];
    public MuscleGroup[] Groups { get; }

    public TimeSpan Elapsed { get; private set; }
    public bool IsActive { get; private set; }

    public bool AddSet() {

        if (Sets is { Count: 0 })
            return false;

        AddSet(Sets[^1].Definition);
        return true;
    }

    public void AddSet(ExerciseDefinition def) {

        Sets.Add(new Set(def, this));
        UpdateName();
    }

    public void UpdateName(string? name = null) {

        if (name is not null) {

            Name = name;
            return;
        }

        Name = string.Join(" + ", Sets.Select(s => s.Definition.Name));
    }
}
