
namespace Lifting.Core;

public readonly record struct WorkoutSummary {

    public Guid TemplateId { get; init; }
    public Guid Id { get; init; }
    public string? Name { get; init; }

    public TimeSpan StartedAt { get; init; }
    public TimeSpan Elapsed { get; init; }
    public List<Block> Blocks { get; init; }
}

public sealed class Workout : ITickable {

    public Guid? TemplateId { get; internal set; }
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public string Name => CustomName ?? "Workout";

    public Workout Repeat() {

        Workout copy = new() {

            TemplateId = TemplateId ?? Id,
            CustomName = CustomName
        };

        foreach (Block block in _blocks.Select(b => b.CopyTo(copy)).ToList())
            copy.Attach(block);

        return copy;
    }

    public IReadOnlyList<Block> Blocks => _blocks;
    public Block? LastActive { get; private set;  }

    public TimeSpan StartedAt { get; init; } = DateTime.UtcNow.TimeOfDay;
    public TimeSpan Elapsed { get; internal set; }
    public bool IsActive { get; private set; }

    private readonly List<Block> _blocks = [];

    internal string? CustomName {  get; private set; }

    public void Rename(string? name) => CustomName = name; // null restores the automatic name
    internal void Attach(Block block) {

        _blocks.Add(block);
        block.BlockActive += BlockActive;
    }

    internal void UnAttach(Block block) {

        _blocks.Remove(block);
        block.BlockActive -= BlockActive;

        if (LastActive == block) {

            LastActive.Pause();
            LastActive = null;
        }
    }

    public Guid AddBlock() {

        Block newBlock = new(this);

        Attach(newBlock);
        return newBlock.Id;
    }

    public Block? FindBlock(Guid id) => _blocks.FirstOrDefault(s => s.Id == id);

    public bool RemoveBlock(Guid id) {

        Block? block = _blocks.FirstOrDefault(b => b.Id == id);

        if (block is null)
            return false;

        UnAttach(block);
        return true;
    }

    public void Pause()
        => IsActive = false;
    public void Resume() {

        IsActive = true;
        LastActive?.Resume();
    }
    
    public void Tick(TimeSpan elapsed) {

        if (!IsActive)
            return;

        Elapsed += elapsed;

        foreach (Block block in _blocks)
            block.Tick(elapsed);
    }

    private void BlockActive(Block newBlock) {

        foreach (Block oldBlock in _blocks)
            if (oldBlock != newBlock)
                oldBlock.Pause();

        LastActive = newBlock;
        Resume();
    }

    public bool Activate(Guid setId) {

        Set? target = _blocks
            .SelectMany(b => b.Sets)
            .FirstOrDefault(s => s.Id == setId);

        target?.Resume();
        return target is not null;
    }
}
