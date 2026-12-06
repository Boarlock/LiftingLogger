using Lifting.Core;

namespace Lifting.App;

public partial class SettingsPage : ContentView {

    public static bool SettingsSaved { get; private set; }
    public static bool SettingsChanged { get; private set; }

    public WeightUnit WeightUnit { get; init; } = WeightUnit.Pounds;
    public TimeSpan DefaultRest { get; init; } = TimeSpan.FromSeconds(90);
    public decimal BodyWeight { get; init; } = 62_006.0m;

    public SettingsPage() {

		InitializeComponent();
	}
}
