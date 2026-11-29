
namespace Lifting.Core;

public sealed class Workout {

    public List<Block> Exercises { get; } = [];

    public TimeSpan Elapsed { get; private set; }
    public bool IsActive { get; private set; }
}
