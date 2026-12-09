
namespace Lifting.App;

public sealed class ContextBar(string title, bool showLogo, bool showTitle = true) {

    public string Title { get; init; } = title;
    public bool ShowLogo { get; init; } = showLogo;
    public bool ShowTitle { get; init; } = showTitle;

    public Thickness Margin { get; init; } = (showLogo) ? new(16, 0, 0, 0) : new(0, 0, 0, 0);
}
