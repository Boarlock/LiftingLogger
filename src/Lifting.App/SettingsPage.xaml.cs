using Lifting.Core;

namespace Lifting.App;

public partial class SettingsPage : ContentPage {

    private WeightUnit originalWeightUnit;
    private TimeSpan originalDefaultRest;
    private decimal originalBodyWeight;

    public bool HasChanges =>
        WeightUnit != originalWeightUnit ||
        DefaultRest != originalDefaultRest ||
        BodyWeight != originalBodyWeight;

    public WeightUnit WeightUnit { get; private set; } = SettingsService.Current.WeightUnit;
    public TimeSpan DefaultRest { get; private set; } = SettingsService.Current.DefaultRest;
    public decimal BodyWeight { get; private set; } = SettingsService.Current.BodyWeight;

    public bool IsPoundsSelected => WeightUnit == WeightUnit.Pounds;
    public bool IsKilosSelected => WeightUnit == WeightUnit.Kilos;

    public SettingsPage() {

		InitializeComponent();

        BindingContext = this;
    }

    private void OnDefaultWeightClicked_lbs(object _, EventArgs __) {

        WeightUnit = WeightUnit.Pounds;
        OnPropertyChanged(nameof(IsPoundsSelected));
        OnPropertyChanged(nameof(IsKilosSelected));
    }

    private void OnDefaultWeightClicked_kg(object _, EventArgs __) {

        WeightUnit = WeightUnit.Kilos;
        OnPropertyChanged(nameof(IsPoundsSelected));
        OnPropertyChanged(nameof(IsKilosSelected));
    }

    protected async override void OnAppearing() {

        base.OnAppearing();

        originalWeightUnit = WeightUnit;
        originalDefaultRest = DefaultRest;
        originalBodyWeight = BodyWeight;
    }
}
