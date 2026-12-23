using FantasyInformator.App.Components.Styling;
using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// An item in a submenu of the left menu, which opens a page.
/// </summary>
public sealed partial class LeftSubmenuItem
{
    [Parameter, EditorRequired]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// The page the item opens.
    /// </summary>
    [Parameter, EditorRequired]
    public string Href { get; set; } = string.Empty;

    /// <summary>
    /// The color of the bar on the left, and of the whole item while its page is open.
    /// </summary>
    [Parameter, EditorRequired]
    public MenuColor Color { get; set; } = default!;

    /// <summary>
    /// The tooltip of the item.
    /// </summary>
    [Parameter]
    public string? Title { get; set; }

    [Parameter]
    public RenderFragment? Icon { get; set; }

    private string LinkClasses =>
        $"flex min-h-9.5 items-center gap-3 rounded-xl border border-l-3 border-dls-gray-600 border-l-(--menu-color) bg-dls-gray-800 px-3 py-2 text-sm text-dls-gray-200 group-has-checked/menu:px-1.75 hover:bg-dls-gray-600 hover:text-white aria-[current=page]:border-(--menu-color) aria-[current=page]:bg-(--menu-color)/30 aria-[current=page]:text-white {Color.ColorClass}";
}
