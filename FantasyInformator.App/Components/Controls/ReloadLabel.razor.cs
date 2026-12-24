using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Controls;

/// <summary>
/// The label that tells whether data can be reloaded or whether it's too soon.
/// </summary>
public sealed partial class ReloadLabel
{
    [Parameter]
    [EditorRequired]
    public bool CanReload { get; set; }
}
