using Lifting.Data;

namespace Lifting.App;

public partial class App : Application {

    public static Database Db { get; private set; } = null!;

    private readonly TickService _tickService;
    private readonly SettingsService _settingsService;

    public App(
        Database db,
        SettingsService settingsService,
        TickService tickService) {

        InitializeComponent();
        Db = db;
        _tickService = tickService;
        _settingsService = settingsService;

        AppDomain.CurrentDomain.UnhandledException += DatabaseExceptionHandler;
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

            using var stream = await FileSystem.OpenAppPackageFileAsync(AppPaths.BuiltInCatalog);

            CatalogRegistry.Initialize(stream);

            await Db.InitializeAsync();
            await _settingsService.InitializeAsync(Db);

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
        System.Diagnostics.Debug.WriteLine("UnhandledExceptionCaught : " + e.Message);
        System.Diagnostics.Debug.WriteLine("Saving application state and terminating...");

        SaveWorkoutAsync().GetAwaiter().GetResult();
    }

    public static async Task SaveWorkoutAsync() {

        try {

            if (MauiProgram.ActiveWorkout is { } workout)
                await Db.SaveWorkoutAsync(workout);
        }
        catch (Exception ex) {

            System.Diagnostics.Debug.WriteLine("Failed to save workout: " + ex.Message);
        }
    }
}
