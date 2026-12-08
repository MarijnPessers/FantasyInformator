using FantasyInformator.Domain.Nfl;
using FantasyInformator.Shared.Mappers.Support;
using NflverseModels = FantasyInformator.Service.Nflverse.Services.Models;

namespace FantasyInformator.Service.Nflverse.Mappers.Support;

/// <summary>
/// The mapper of each input, an nflverse model or a tuple of nflverse models, with the model it copies into.
/// </summary>
internal static class NflverseMapLookup
{
    public static OneWayMapper<NflverseModels.Game, Game> Game { get; } = new GameMapper();
}
