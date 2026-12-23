using FantasyInformator.App.Components.Styling;
using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// An item of the left menu, which opens a page or a submenu.
/// </summary>
public sealed partial class LeftMenuItem
{
    [Parameter, EditorRequired]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// The page the item opens; without one, the item opens its submenu.
    /// </summary>
    [Parameter]
    public string? Href { get; set; }

    /// <summary>
    /// The color of the bar on the left, and of the whole item while its page or a page in its submenu is open.
    /// </summary>
    [Parameter]
    public MenuColor? Color { get; set; }

    /// <summary>
    /// The text the submenu shows instead of its items.
    /// </summary>
    [Parameter]
    public string? SubmenuMessage { get; set; }

    [Parameter]
    public RenderFragment? Icon { get; set; }

    [Parameter]
    public RenderFragment? SubmenuItems { get; set; }

    private const string ContainerClasses =
        "group group-has-checked/menu:hover:-m-2 group-has-checked/menu:hover:w-70 group-has-checked/menu:hover:rounded-xl group-has-checked/menu:hover:bg-dls-surface-base group-has-checked/menu:hover:p-2 group-has-checked/menu:hover:ring group-has-checked/menu:hover:ring-dls-gray-600";

    private bool OpensPage => Href is not null;

    private string ItemClasses =>
        $"flex min-h-10.5 items-center gap-3 rounded-xl border border-l-3 px-3 py-2 font-bold hover:bg-dls-gray-600 {ColorClasses}";

    private bool HasSubmenuMessage => SubmenuMessage is not null;

    private string ColorClasses =>
        Color is null
            ? "border-transparent"
            : $"border-dls-gray-600 border-l-(--menu-color) bg-dls-gray-700 group-has-aria-[current=page]:border-(--menu-color) group-has-aria-[current=page]:bg-(--menu-color)/20 {Color.ColorClass}";
}
