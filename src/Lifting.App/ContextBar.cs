
namespace Lifting.App;

public sealed class ContextBar(string title, bool showLogo) {

    public string Title { get; init; } = title;
    public bool ShowLogo { get; init; } = showLogo;
}
