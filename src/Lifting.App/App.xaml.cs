using Lifting.Data;

namespace Lifting.App;

public partial class App : Application {

    private readonly TickService _tickService;
    private readonly SettingsService _settingsService;

    public App(
        SettingsService settingsService,
        TickService tickService) {

        InitializeComponent();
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

            using var defaultStream = await FileSystem.OpenAppPackageFileAsync(AppPaths.BuiltInCatalog);
            using var userStream = File.Exists(AppPaths.UserCatalog) ? File.OpenRead(AppPaths.UserCatalog) : null;

            CatalogRegistry.Initialize(defaultStream, userStream);

            await Database.InitializeAsync(AppPaths.Database);
            await UserUtility.SeedTestWorkoutsAsync(); // TODO: Remove this line in production
            await _settingsService.InitializeAsync();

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
                await Database.SaveWorkoutAsync(workout);
        }
        catch (Exception ex) {

            System.Diagnostics.Debug.WriteLine("Failed to save workout: " + ex.Message);
        }
    }
}
