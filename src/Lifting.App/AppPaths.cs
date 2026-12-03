
namespace Lifting.App;

public static class AppPaths {

    public const string BuiltInCatalog = "catalog.json"; // bundled asset name

    public static string Database
        => Path.Combine(FileSystem.AppDataDirectory, "lifting.db");

    public static string UserCatalog
        => Path.Combine(FileSystem.AppDataDirectory, "user-catalog.json");
}
