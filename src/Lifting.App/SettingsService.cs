using Lifting.Core;
using Lifting.Data;

namespace Lifting.App;

public sealed class SettingsService {

    public Settings Current { get; private set; } = new();

    public async Task Update(Func<Settings, Settings> change) {

        Settings updated = change(Current);

        if (updated == Current)
            return;

        Current = updated;

        CoreContext.ReloadContext(
            catalogs: CatalogRegistry.GetAll(),
            defaultWeightUnit: updated.WeightUnit,
            defaultRest: updated.DefaultRest,
            bodyWeight: updated.BodyWeight,
            AppPaths.UserCatalog);

        await App.Db.SaveSettingsAsync(updated);
    }

    public async Task InitializeAsync(Database db) {

        Current = await db.LoadSettingsAsync();
        CoreContext.ReloadContext(
            catalogs: CatalogRegistry.GetAll(),
            defaultWeightUnit: Current.WeightUnit,
            defaultRest: Current.DefaultRest,
            bodyWeight: Current.BodyWeight,
            AppPaths.UserCatalog);
    }
}
