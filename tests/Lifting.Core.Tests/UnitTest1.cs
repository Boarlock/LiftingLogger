using Lifting.Data;

namespace Lifting.Core.Tests;

public class UnitTest1 {

    [Fact]
    public void EveryMuscleHasAGroup() {

        foreach (var muscle in Enum.GetValues<Muscle>())
            CalculationUtility.GetGroup(muscle);
    }

    [Fact]
    public void CatalogLoads() {

        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "exercises.json"));
        Assert.NotEmpty(ExerciseCatalogLoader.Load(stream));
    }
}
