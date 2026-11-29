
namespace Lifting.Core;

public sealed class Workout : ITickable {

    public Guid Id { get; init; } = Guid.CreateVersion7();

    public string Name => _customName
        ?? "Workout";

    public IReadOnlyList<Block> Blocks => _blocks;
    public TimeSpan Elapsed { get; private set; }
    public bool IsActive { get; private set; }

    private List<Block> _blocks = [];
    private string? _customName;

    public void Rename(string? name) => _customName = name; // null restores the automatic name

    public Guid AddBlock() {

        Block newBlock = new(this);

        _blocks.Add(newBlock);
        return newBlock.Id;
    }

    public Block? FindBlock(Guid id) => _blocks.FirstOrDefault(s => s.Id == id);

    public bool RemoveBlock(Guid id)
        => _blocks.RemoveAll(s => s.Id == id) > 0;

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
}
