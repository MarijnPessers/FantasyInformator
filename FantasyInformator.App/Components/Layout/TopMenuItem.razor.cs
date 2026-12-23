using FantasyInformator.App.Components.Styling;
using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Layout;

/// <summary>
/// An item of the top menu, which opens a page.
/// </summary>
public sealed partial class TopMenuItem
{
    [Parameter, EditorRequired]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// The page the item opens.
    /// </summary>
    [Parameter, EditorRequired]
    public string Href { get; set; } = string.Empty;

    /// <summary>
    /// The color of the text while the page of the item is open.
    /// </summary>
    [Parameter, EditorRequired]
    public MenuColor Color { get; set; } = default!;

    private string LinkClasses =>
        $"px-4 py-2 font-black tracking-wide text-white uppercase hover:text-dls-gray-200 aria-[current=page]:text-(--menu-color) {Color.ColorClass}";
}
