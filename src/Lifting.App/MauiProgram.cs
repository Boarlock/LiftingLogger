using Microsoft.Extensions.Logging;
using Lifting.Core;
using CommunityToolkit.Maui;

namespace Lifting.App;

public static class MauiProgram {

    public static Workout? ActiveWorkout { get; set; }

    public static MauiApp CreateMauiApp() {

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts => {

				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			})
            .UseMauiCommunityToolkit();

        #if DEBUG
        builder.Logging.AddDebug();
        #endif

        Microsoft.Maui.Handlers.ToolbarHandler.Mapper.AppendToMapping("CustomNavigationView", (handler, view) => {
        #if ANDROID
        handler.PlatformView.ContentInsetStartWithNavigation = 0;
        handler.PlatformView.SetContentInsetsAbsolute(0, 0);
        #endif
        });

        var dbPath = AppPaths.Database;
        builder.Services.AddSingleton<TickService>();
        return builder.Build();
	}
}
