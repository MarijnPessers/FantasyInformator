namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// The menu at the top of every page, with dummy buttons.
/// </summary>
public sealed partial class TopMenu
{
    private const int DummyCount = 4;

    private static IReadOnlyList<TopMenuItem> Items =>
        [.. Enumerable.Range(1, DummyCount).Select(number => new TopMenuItem($"Dummy {number}", $"dummy/{number}"))];

    private sealed record TopMenuItem(string Name, string Href);
}
