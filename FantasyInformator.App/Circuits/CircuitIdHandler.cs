using Microsoft.AspNetCore.Components.Server.Circuits;

namespace FantasyInformator.App.Circuits;

/// <summary>
/// Keeps the ID of the user's circuit, so the front-end error can show the ID that Blazor writes in the server log.
/// </summary>
public class CircuitIdHandler : CircuitHandler
{
    /// <summary>
    /// The ID of the user's circuit, or <see langword="null"/> before the circuit has opened.
    /// </summary>
    public string? CircuitId { get; private set; }

    /// <inheritdoc/>
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        CircuitId = circuit.Id;

        return Task.CompletedTask;
    }
}
