using Lifting.Data;

namespace Lifting.App;

public partial class App : Application {

    private readonly Database _db;

    private readonly TickService _tickService;
    private readonly SettingsService _settingsService;

    public App(
        Database db,
        TickService tickService) {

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
        AppDomain.CurrentDomain.UnhandledException += DatabaseExceptionHandler;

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

    static void DatabaseExceptionHandler(
        object sender,
        UnhandledExceptionEventArgs args) {

        Exception e = (Exception)args.ExceptionObject;
        Console.WriteLine("UnhandledExceptionCaught : " + e.Message);
        Console.WriteLine("Saving application state and terminating...");

        if (MauiProgram.ActiveWorkout is not null) {

            _db.SaveWorkoutAsync(MauiProgram.ActiveWorkout).Wait();
        }
    }
}
