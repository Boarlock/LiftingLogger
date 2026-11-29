
namespace Lifting.Core;

public sealed class Workout : ITickable {

    public List<Block> Blocks { get; } = [];
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public string Name => _customName
        ?? "EmptyWorkout";

    public TimeSpan Elapsed { get; private set; }
    public bool IsActive { get; private set; }

    private string? _customName;

    public void Rename(string? name) => _customName = name; // null restores the automatic name

    public Guid AddBlock() {

        if (Blocks is { Count: 0 })
            return new Guid();

        Block newBlock = new(this);

        Blocks.Add(newBlock);
        return newBlock.Id;
    }

    public bool RemoveSet(Guid id)
        => Blocks.RemoveAll(s => s.Id == id) > 0;

    public void Pause() 
        => IsActive = false;
    
    public void Resume() 
        => IsActive = true;
    
    public void Tick(TimeSpan elapsed) {

        if (!IsActive)
            return;

        Elapsed += elapsed;

        foreach (Block block in Blocks)
            block.Tick(elapsed);
    }
}
