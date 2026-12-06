
namespace Lifting.App;

public partial class AppShell : Shell {
    public AppShell() {

        InitializeComponent();
        // Routing.RegisterRoute("settings", typeof(SettingsPage));  // once that page exists
    }

    // Runs after every navigation, including tab switches and pushes/pops
    protected override void OnNavigated(ShellNavigatedEventArgs args) {

        base.OnNavigated(args);

        if (CurrentPage is { } page)
            TopBar.BindingContext = new ContextBar(page.Title, page is MainPage);
    }

    private async void OnSettingsClicked(object? sender, EventArgs e) {

        // await GoToAsync("settings");
    }
}
