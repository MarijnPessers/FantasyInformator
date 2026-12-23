using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Pages;

/// <summary>
/// The dummy page, which shows the name of the dummy button that opened it.
/// </summary>
public sealed partial class Dummy
{
    [Parameter]
    public int Number { get; set; }

    private string Title => $"Dummy {Number}";
}
