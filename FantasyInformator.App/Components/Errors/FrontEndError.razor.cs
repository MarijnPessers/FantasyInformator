using FantasyInformator.App.Circuits;

namespace FantasyInformator.App.Components.Errors;

/// <summary>
/// The front-end error: Blazor shows it when an uncaught exception stopped the connection with the server, with the
/// circuit ID to search the server log for.
/// </summary>
public partial class FrontEndError(CircuitIdHandler circuitIdHandler)
{
    private bool ShowCircuitId => !string.IsNullOrEmpty(CircuitId);

    private string? CircuitId => circuitIdHandler.CircuitId;
}
