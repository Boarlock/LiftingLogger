
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Lifting.Data")]

namespace Lifting.Core;

public static class CoreContext {

    public static TimeProvider Time { get; set; } = TimeProvider.System;

    public static IReadOnlyDictionary<string, CatalogDefinition> Catalogs { get; set; } = new Dictionary<string, CatalogDefinition>();
    public static WeightUnit DefaultWeightUnit { get; set; }
    public static TimeSpan DefaultRest { get; set; }
    public static decimal BodyWeight { get; set; }
    public static string? UserCatalogPath { get; set; }

    public static void ReloadContext(
        IReadOnlyDictionary<string, CatalogDefinition> catalogs,
        WeightUnit defaultWeightUnit,
        TimeSpan defaultRest,
        decimal bodyWeight,
        string userCatalogPath) {

        Catalogs = catalogs;
        DefaultWeightUnit = defaultWeightUnit;
        DefaultRest = defaultRest;
        BodyWeight = bodyWeight;
        UserCatalogPath = userCatalogPath;
    }
}
