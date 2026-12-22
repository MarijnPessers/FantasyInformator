using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Copies a Sleeper stat line into a <see cref="GameAppearance"/> that is home when its team is the home team of the
/// game, with stubs that hold only the <c>ExternalId</c>, and throws when its player id is empty.
/// </summary>
internal sealed class GameAppearanceMapper
    : SleeperMapper<(SleeperModels.StatLine StatLine, SleeperModels.Game Game), GameAppearance>
{
    protected override GameAppearance Map(
        (SleeperModels.StatLine StatLine, SleeperModels.Game Game) input,
        MapContext context)
    {
        var (statLine, game) = input;

        ArgumentException.ThrowIfNullOrEmpty(statLine.PlayerId);

        return new()
        {
            Player = new Player { ExternalId = statLine.PlayerId },
            Game = new Game { ExternalId = statLine.GameId },
            IsHome = statLine.Team == game.Home,
        };
    }
}
