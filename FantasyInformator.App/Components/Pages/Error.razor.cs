using System.Diagnostics;
using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Pages;

/// <summary>
/// The error page, with the request id when there is one.
/// </summary>
public partial class Error
{
    [CascadingParameter]
    private HttpContext? HttpContext { get; set; }

    private string? RequestId { get; set; }

    private bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    protected override void OnInitialized() =>
        RequestId = Activity.Current?.Id ?? HttpContext?.TraceIdentifier;
}
