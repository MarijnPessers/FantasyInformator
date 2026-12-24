using FantasyInformator.App.ExternalData;
using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Controls;

/// <summary>
/// The links to the import calls that must be done first, or a text when there are none.
/// </summary>
public sealed partial class ImportDependencies
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<ImportCall> Dependencies { get; set; } = [];

    private bool HasDependencies => Dependencies.Count > 0;
}
