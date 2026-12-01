
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Lifting.Data")]

namespace Lifting.Core;

public sealed class Workout : ITickable {

    public Guid? TemplateId { get; internal set; }
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public string Name => _customName
        ?? "Workout";

    public Workout Repeat() {

        Workout copy = new() {

            TemplateId = TemplateId ?? Id,
            _customName = _customName
        };

        copy._blocks.AddRange(_blocks.Select(b => b.CopyTo(copy)));
        return copy;
    }

    public IReadOnlyList<Block> Blocks => _blocks;
    public Block? LastActive { get; private set;  }

    public TimeSpan Elapsed { get; internal set; }
    public bool IsActive { get; private set; }

    private readonly List<Block> _blocks = [];
    private string? _customName;

    public void Rename(string? name) => _customName = name; // null restores the automatic name
    internal void Attach(Block block) => _blocks.Add(block);

    public Guid AddBlock() {

        Block newBlock = new(this);

        _blocks.Add(newBlock);
        newBlock.BlockActive += BlockActive;
        return newBlock.Id;
    }

    public Block? FindBlock(Guid id) => _blocks.FirstOrDefault(s => s.Id == id);

    public bool RemoveBlock(Guid id) {

        Block? block = _blocks.FirstOrDefault(b => b.Id == id);

        if (block is null)
            return false;

        block.BlockActive -= BlockActive;
        _blocks.Remove(block);
        return true;
    }

    public void Pause()
        => IsActive = false;
    public void Resume() 
        => IsActive = true;
    
    public void Tick(TimeSpan elapsed) {

        if (!IsActive)
            return;

        Elapsed += elapsed;

        foreach (Block block in _blocks)
            block.Tick(elapsed);
    }

    public bool Activate(Guid setId) {

        Set? target = _blocks
            .SelectMany(b => b.Sets)
            .FirstOrDefault(s => s.Id == setId);

        if (target is null)
            return false; // Unknown ID, leave the current set running

        foreach (Block block in _blocks)
            block.Pause();
        
        Resume();
        target.Parent.Resume();
        target.Resume();
        return true;
    }

    private void BlockActive(Block newBlock) {

        foreach (Block oldBlock in _blocks)
            oldBlock.Pause();

        newBlock.Resume();
        LastActive = newBlock;
    }
}
