using Lifting.Data;

namespace Lifting.App;

public partial class App : Application {

    private readonly Database _db;
    private readonly TickService _tickService;
    public App(Database db, TickService tickService) {

        InitializeComponent();
        _db = db;
        _tickService = tickService;
    }

    protected override Window CreateWindow(IActivationState? activationState) {

        var window = new Window(
            new ContentPage {

            Content = new ActivityIndicator {

                IsRunning = true,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            }
        });

        InitializeAppAsync(window);

        return window;
    }

    async void InitializeAppAsync(Window window) {

        try {

            using var stream = await FileSystem.OpenAppPackageFileAsync("exercises.json");

            ExerciseRegistry.Initialize(stream);

            await _db.InitializeAsync();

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
