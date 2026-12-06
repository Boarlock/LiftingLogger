using Lifting.Data;

namespace Lifting.App;

public partial class MainPage : ContentPage {

    public MainPage() {

        InitializeComponent();
    }

    protected async override void OnAppearing() {

        base.OnAppearing();
        var recentWorkouts = await Database.GetRecentWorkoutsAsync(3);
        WorkoutList.ClearValue(BindableLayout.ItemsSourceProperty);
        WorkoutList.SetValue(BindableLayout.ItemsSourceProperty, recentWorkouts);
    }
}
