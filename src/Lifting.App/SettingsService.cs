using Lifting.Core;

namespace Lifting.App;

public sealed class SettingsService {

    public Settings Current { get; private set; } = new();

    public void Update(Func<Settings, Settings> change) {

        Settings updated = change(Current);

        if (updated == Current)
            return;

        Current = updated;

        CoreContext.ReloadContext(
            defaultWeightUnit: updated.WeightUnit,
            defaultRest: updated.DefaultRest,
            bodyWeight: updated.BodyWeight);
    }
}
