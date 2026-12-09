using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls.Shapes;
using Lifting.Core;
using CommunityToolkit.Maui.Views;

namespace Lifting.App;

public partial class AppShell : Shell {

    public Image Logo => LogoImage;

    private bool navigationRecursionCheck;

    public AppShell() {

        InitializeComponent();

        TopBar.BindingContext = new ContextBar("Home", true, true);

        Routing.RegisterRoute("settings", typeof(SettingsPage));
    }

    protected override async void OnNavigating(ShellNavigatingEventArgs args) {

        base.OnNavigating(args);

        if (navigationRecursionCheck)
            return;

        if (CurrentPage is not SettingsPage settings ||
            !settings.HasChanges)
            return;

        if (args.CanCancel) 
            args.Cancel();

        TaskCompletionSource<SettingsDecision> tcs = new();

        var popup = new Popup {
            Content = new VerticalStackLayout {
                Padding = 20,
                Spacing = 15,
                Children = {
                    new Label {
                        Text = "Save changes?",
                        TextColor = Color.FromArgb("#f5f5f7")
                    },

                    new Button {
                        Text = "Save",
                        Command = new Command(() => tcs.TrySetResult(SettingsDecision.Save))
                    },

                    new Button {
                        Text = "Discard",
                        Command = new Command(() => tcs.TrySetResult(SettingsDecision.Discard))
                    },

                    new Button {
                        Text = "Cancel",
                        Command = new Command(() => tcs.TrySetResult(SettingsDecision.Cancel))
                    }
                }
            },

            CanBeDismissedByTappingOutsideOfPopup = false
        };

        var popupTask = this.ShowPopupAsync(popup, new PopupOptions {

            Shape = new RoundRectangle {

                CornerRadius = new CornerRadius(20, 20, 20, 20),
                StrokeThickness = 2,
                Stroke = Color.FromArgb("#303745")
            }
        });

        SettingsDecision decision = await tcs.Task;

        await popup.CloseAsync();

        switch (decision) {

            case SettingsDecision.Cancel:
                return;
            case SettingsDecision.Discard: // Nothing has changed so don't save new settings and navigate out
                navigationRecursionCheck = true;
                await GoToAsync("..");
                break;
            case SettingsDecision.Save:
                await SettingsService.Update(current => current with {
                    WeightUnit = settings.WeightUnit,
                    DefaultRest = settings.DefaultRest,
                    BodyWeight = settings.BodyWeight
                });

                navigationRecursionCheck = true;
                await GoToAsync("..");
                break;
        }
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args) {

        base.OnNavigated(args);

        if (navigationRecursionCheck)
            navigationRecursionCheck = false;

        if (CurrentPage is not { } page)
            return;

        bool isHome = page is MainPage;
        TopBar.BindingContext = new ContextBar(page.Title, isHome, true);
    }

    private async void OnSettingsClicked(object? _, EventArgs __) {

        if (CurrentPage is SettingsPage)
            return;

        TopBar.BindingContext = new ContextBar("", false, false);

        await GoToAsync("settings");
    }
}
