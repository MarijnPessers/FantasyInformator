using Microsoft.AspNetCore.Components;

namespace FantasyInformator.App.Components.Controls;

/// <summary>
/// The list of table names that an import fills.
/// </summary>
public sealed partial class ImportTables
{
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<string> Tables { get; set; } = [];
}
