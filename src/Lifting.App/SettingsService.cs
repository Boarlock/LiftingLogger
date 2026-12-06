using Lifting.Core;
using Lifting.Data;

namespace Lifting.App;

public static class SettingsService {

    public static Settings Current { get; private set; } = new();

    public static async Task Update(Func<Settings, Settings> change) {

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

        await Database.SaveSettingsAsync(updated);
    }

    public static async Task InitializeAsync() {

        Current = await Database.LoadSettingsAsync();
        CoreContext.ReloadContext(
            catalogs: CatalogRegistry.GetAll(),
            defaultWeightUnit: Current.WeightUnit,
            defaultRest: Current.DefaultRest,
            bodyWeight: Current.BodyWeight,
            AppPaths.UserCatalog);
    }
}
