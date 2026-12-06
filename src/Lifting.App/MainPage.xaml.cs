using Lifting.Data;

namespace Lifting.App;

public partial class MainPage : ContentPage {

    public MainPage() {

        InitializeComponent();
    }

    protected async override void OnAppearing() {

        await Navigation.PopToRootAsync();

        var recentWorkouts = await Database.GetRecentWorkoutsAsync(3);
        WorkoutList.ClearValue(BindableLayout.ItemsSourceProperty);
        WorkoutList.SetValue(BindableLayout.ItemsSourceProperty, recentWorkouts);

        if (recentWorkouts is { Count: 0 }) {

            SummaryGrid.IsVisible = false;
            return;
        }
        else {

            SummaryGrid.IsVisible = true;
        }

        var summary = UserUtility.GetRecentWorkoutsSummary(recentWorkouts);
        SummaryGrid.BindingContext = summary;
    }
}
