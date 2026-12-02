using Lifting.Core;
using SQLite;

namespace Lifting.Data;

internal sealed class BlockRow {

    [PrimaryKey] public Guid Id { get; set; }
    [Indexed] public Guid WorkoutId { get; set; }

    public int Position { get; set; }

    public string? Name { get; set; }
    public TimeSpan Elapsed { get; set; }

    public static BlockRow From(Block b, int position) => new() {

        Id = b.Id,
        WorkoutId = b.Parent.Id,
        Position = position,
        Name = b.CustomName,
        Elapsed = b.Elapsed
    };

    public Block ToBlock(Workout parent) {

        var block =new Block(parent) {

            Id = Id,
            Elapsed = Elapsed,
        };

        block.Rename(Name);
        return block;
    }
}
