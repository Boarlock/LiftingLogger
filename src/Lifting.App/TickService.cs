using Lifting.Core;
using static Java.Util.Concurrent.Flow;

namespace Lifting.App;

public class TickService(IDispatcher dispatcher) {

    private readonly IDispatcherTimer _timer = CreateTimer(dispatcher);
    private readonly ITickable? _target = MauiProgram.ActiveWorkout;
    private long _lastTick;

    private static bool isRunning => MauiProgram.ActiveWorkout is not null;

    private static IDispatcherTimer CreateTimer(IDispatcher d) {

        var t = d.CreateTimer();
        t.Interval = TimeSpan.FromSeconds(1);
        return t;
    }


}
