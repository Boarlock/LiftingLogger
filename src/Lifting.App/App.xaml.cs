using Lifting.Data;

namespace Lifting.App;

public partial class App : Application {
    public App() {

        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) {

        var window = new Window(new ContentPage {

            Content = new ActivityIndicator {

                IsRunning = true,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            }
        });

        InitializeAppAsync(window);

        return window;
    }

    static async void InitializeAppAsync(Window window) {

        try {

            using var stream = await FileSystem.OpenAppPackageFileAsync("exercises.json");

            ExerciseRegistry.Initialize(stream);

            window.Page = new AppShell();
        }
        catch (Exception ex) {

            System.Diagnostics.Debug.WriteLine(ex);
            window.Page = new ContentPage {

                Content = new Label { Text = $"Failed to load exercises: {ex.Message}" }
            };
        }
    }
}
