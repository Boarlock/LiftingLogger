using Lifting.Core;

namespace Lifting.App;

public sealed class TickService {

    private readonly IDispatcherTimer _timer;
    private long _lastTick = CoreContext.Time.GetTimestamp();
    private TimeSpan _sinceSave;

    public TickService(IDispatcher dispatcher) {

        _timer = dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(
        object? sender,
        EventArgs e) {

        long now = CoreContext.Time.GetTimestamp();
        TimeSpan elapsed = CoreContext.Time.GetElapsedTime(_lastTick, now);
        _lastTick = now; // always updated, so idle time never counts
        _sinceSave += elapsed;

        MauiProgram.ActiveWorkout?.Tick(elapsed);

        if (_sinceSave >= TimeSpan.FromSeconds(60)) {

            _sinceSave = TimeSpan.Zero;
            _ = App.SaveWorkoutAsync();
        }
    }
}
