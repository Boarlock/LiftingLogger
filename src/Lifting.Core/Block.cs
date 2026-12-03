
namespace Lifting.Core;

public sealed class Block(Workout parent) : ITickable {

    internal Block CopyTo(Workout parent) {

        Block copy = new(parent) {

            _customName = _customName
        };

        foreach (Set set in _sets.Select(s => s.CopyTo(copy)).ToList())
            copy.Attach(set);

        return copy;
    }

    public Workout Parent { get; } = parent;
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public string Name => _customName
        ?? (_sets.Count == 0
            ? "Empty"
            : string.Join(" + ", _sets.Select(s => s.Definition.Name).Distinct()));

    public IReadOnlyDictionary<MuscleGroup, float> Groups => _sets
        .SelectMany(s => s.Definition.Contributions)
        .GroupBy(c => CalculationUtility.GetGroup(c.Muscle))
        .ToDictionary(g => g.Key, g => g.Max(c => c.Contribution));

    public IReadOnlyList<Set> Sets => _sets;
    public Set? LastActive { get; private set; }

    public event Action<Block>? BlockActive;
    public TimeSpan Elapsed { get; internal set; }
    public TimeSpan CurrentRestDuration { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<Set> _sets = [];

    internal string? CustomName => _customName;
    private string? _customName;

    public void Rename(string? name) => _customName = name; // null restores the automatic name
    internal void Attach(Set set) {

        _sets.Add(set);
        set.SetActive += SetActive;
    }

    internal void UnAttach(Set set) {

        _sets.Remove(set);
        set.SetActive -= SetActive;

        if (LastActive == set) {

            LastActive.Pause();
            LastActive = null;
        }
    }

    public Guid AddSet() {

        if (_sets is { Count: 0 })
            return Guid.Empty;

        Set newSet = _sets[^1].Duplicate();

        Attach(newSet);
        return newSet.Id;
    }

    public Guid AddSet(ExerciseDefinition def) {

        Set newSet = new(def, this);

        Attach(newSet);
        return newSet.Id;
    }

    public Set? FindSet(Guid id) => _sets.FirstOrDefault(s => s.Id == id);

    public bool RemoveSet(Guid id) {

        Set? set = _sets.FirstOrDefault(s => s.Id == id);

        if (set is null)
            return false;

        UnAttach(set);
        return true;
    }

    // To be called by Workout.Activate()
    internal void Pause() {

        foreach (Set set in _sets)
            set.Pause();

        IsActive = false;
    }
    internal void Resume() {

        if (IsActive)
            return;

        IsActive = true;
        BlockActive?.Invoke(this);
        LastActive?.Resume();
    }

    private void ResumeSet() {

        if (LastActive is null)
            return;

        LastActive.Resume();
    }

    public void Tick(TimeSpan elapsed) {

        if (!IsActive)
            return;

        Elapsed += elapsed;

        foreach (Set set in _sets)
            set.Tick(elapsed);

        if (CurrentRestDuration > TimeSpan.Zero) {

            CurrentRestDuration -= elapsed;

            if (CurrentRestDuration <= TimeSpan.Zero)
                ResumeSet();
        }
    }

    private void SetActive(Set newSet) {

        foreach (Set oldSet in _sets)
            if (oldSet != newSet)
                oldSet.Pause();

        LastActive = newSet;
        Resume();
    }

    public void NextSet() {

        if (LastActive is null)
            return;

        int index = _sets.IndexOf(LastActive);

        if (index < 0 || index >= _sets.Count - 1)
            return;

        Set nextSet = _sets[index + 1];
        LastActive.Pause();
        CurrentRestDuration = LastActive.RestDuration;
        LastActive = nextSet;
    }
}
