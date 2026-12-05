using Lifting.Core;
using F = Lifting.App.SummaryFormatter;

namespace Lifting.App;

// Popup for a past workout. Built entirely in C#, read-only.
//
// Usage from any page:
//     await WorkoutSummaryPage.ShowAsync(Navigation, workoutId, settings.Current.WeightUnit);
public sealed class WorkoutSummaryPage : ContentPage {

    public static async Task ShowAsync(INavigation navigation, Guid workoutId, WeightUnit displayUnit) {

        WorkoutSummary? summary = await App.Db.GetSummaryAsync(workoutId);

        if (summary is null)
            return;

        await navigation.PushModalAsync(new WorkoutSummaryPage(summary, displayUnit));
    }

    // displayUnit is for workout-level totals (sets may mix units);
    // individual sets display in the unit they were logged in.
    public WorkoutSummaryPage(WorkoutSummary summary, WeightUnit displayUnit) {

        Title = summary.Name;

        var root = new VerticalStackLayout {

            Padding = 16,
            Spacing = 12
        };

        root.Add(Header(summary, displayUnit));
        root.Add(MuscleGroups(summary));

        foreach (var block in summary.Blocks)
            root.Add(BlockCard(block));

        var close = new Button { Text = "Close" };
        close.Clicked += async (_, _) => await Navigation.PopModalAsync();
        root.Add(close);

        Content = new ScrollView { Content = root };
    }

    // ---------- Sections ----------

    static VerticalStackLayout Header(WorkoutSummary summary, WeightUnit unit) {

        var stack = new VerticalStackLayout { Spacing = 4 };

        stack.Add(new Label {

            Text = summary.Name,
            FontSize = 24,
            FontAttributes = FontAttributes.Bold
        });

        stack.Add(Muted(
            $"{summary.StartedAt.ToLocalTime():ddd, MMM d yyyy · h:mm tt}  ·  " +
            $"{F.Duration(summary.Elapsed)}  ·  {F.Performed(summary.Completed)}"));

        var stats = new HorizontalStackLayout { Spacing = 24 };
        stats.Add(Stat("Volume", F.Weight(F.TotalVolumeGrams(summary), unit)));
        stats.Add(Stat("Sets", F.WorkingSets(summary).Count().ToString()));
        stats.Add(Stat("Reps", F.Number(F.TotalReps(summary))));
        stack.Add(stats);

        return stack;
    }

    static FlexLayout MuscleGroups(WorkoutSummary summary) {

        var groups = F.GroupSets(summary);
        var flex = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap };

        foreach (var (group, sets) in groups)
            flex.Add(Chip($"{group}  {sets:0.#}"));

        return flex;
    }

    static Border BlockCard(BlockSummary block) {

        var stack = new VerticalStackLayout { Spacing = 6 };

        stack.Add(new Label {

            Text = $"{block.Name}   ({F.Duration(block.Elapsed)})",
            FontSize = 18,
            FontAttributes = FontAttributes.Bold
        });

        int number = 1;

        foreach (var set in block.Sets)
            stack.Add(SetRow(set, set.IsWarmup ? "W" : (number++).ToString()));

        return new Border {

            Padding = 12,
            StrokeThickness = 1,
            Content = stack
        };
    }

    static Grid SetRow(SetSummary set, string number) {

        var details = new VerticalStackLayout { Spacing = 2 };

        // Supersets: a block can hold several exercises, so name each set
        details.Add(Muted(set.Definition.Name));
        details.Add(new Label { Text = F.SetLine(set) });

        if (!set.IsWarmup)
            details.Add(Muted($"{F.OneRepMax(set)}  ·  rest {F.Duration(set.RestDuration)}"));

        if (!string.IsNullOrWhiteSpace(set.Notes))
            details.Add(Muted($"“{set.Notes}”"));

        var grid = new Grid {

            ColumnDefinitions = new ColumnDefinitionCollection(
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)),
            ColumnSpacing = 12,
            Opacity = set.IsWarmup ? 0.6 : 1
        };

        grid.Add(new Label {

            Text = number,
            FontAttributes = FontAttributes.Bold,
            WidthRequest = 20
        }, 0, 0);
        grid.Add(details, 1, 0);

        return grid;
    }

    // ---------- Small building blocks ----------

    static Label Muted(string text) => new() {

        Text = text,
        FontSize = 13,
        Opacity = 0.7
    };

    static VerticalStackLayout Stat(string label, string value) {

        var stack = new VerticalStackLayout();
        stack.Add(new Label { Text = value, FontSize = 18, FontAttributes = FontAttributes.Bold });
        stack.Add(Muted(label));
        return stack;
    }

    static Border Chip(string text) => new Border {

        Padding = new Thickness(10, 4),
        Margin = new Thickness(0, 0, 6, 6),
        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
        Content = new Label { Text = text, FontSize = 13 }
    };
}
