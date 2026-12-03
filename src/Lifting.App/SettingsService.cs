using Lifting.Core;
using Lifting.Data;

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

        try {

            App.Db.SaveSettingsAsync(updated).Wait();
        }
        catch (Exception e) {

            System.Diagnostics.Debug.WriteLine("Failed to save settings: " + e.Message);
        }
    }

    public async Task InitializeAsync(Database db) {

        Current = await db.LoadSettingsAsync();
        CoreContext.ReloadContext(
            defaultWeightUnit: Current.WeightUnit,
            defaultRest: Current.DefaultRest,
            bodyWeight: Current.BodyWeight);
    }
}
