using Microsoft.Extensions.Logging;
using Lifting.Core;
using Lifting.Data;

namespace Lifting.App;

public static class MauiProgram {

    public static Workout? ActiveWorkout { get; set; }

    public static MauiApp CreateMauiApp() {

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

        #if DEBUG
        builder.Logging.AddDebug();
        #endif

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "lifting.db");
        builder.Services.AddSingleton(new Database(dbPath));
        builder.Services.AddSingleton<SettingsService>();
        builder.Services.AddSingleton<TickService>();
        return builder.Build();
	}
}
