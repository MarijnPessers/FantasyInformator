namespace FantasyInformator.App.Components.Styling;

/// <summary>
/// A color for a menu item, as a Tailwind class that sets the CSS variable --menu-color.
/// </summary>
public sealed record MenuColor(string ColorClass)
{
    public static MenuColor Orange { get; } = new("[--menu-color:var(--color-dls-toast-warning)]");

    public static MenuColor DarkOrange { get; } = new("[--menu-color:var(--color-dls-warning-300)]");

    public static MenuColor Teal { get; } = new("[--menu-color:var(--color-dls-primary-300)]");
}
