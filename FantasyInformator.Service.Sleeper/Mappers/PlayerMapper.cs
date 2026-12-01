using FantasyInformator.Domain.Nfl;
using FantasyInformator.Domain.Players;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Maps Sleeper players and stat lines to players, player positions and game appearances, with links as stubs that
/// hold only the key: <c>ExternalId</c>, or <c>Abbreviation</c> for a position.
/// </summary>
internal static class PlayerMapper
{
    /// <summary>
    /// Copies <paramref name="player"/> into a <see cref="Player"/>, and throws when its player id or team code is
    /// empty.
    /// </summary>
    public static Player ToPlayer(SleeperModels.Player player)
    {
        ArgumentException.ThrowIfNullOrEmpty(player.PlayerId);

        if (player.Team is not null)
        {
            ArgumentException.ThrowIfNullOrEmpty(player.Team);
        }

        return new()
        {
            ExternalId = player.PlayerId,
            Name = $"{player.FirstName} {player.LastName}".Trim(),
            CurrentNflTeam = player.Team is null
            ? null
            : new NflTeam { ExternalId = player.Team },
            InjuryStatus = InjuryStatuses.ToInjuryStatus(player.InjuryStatus),
        };
    }

    /// <summary>
    /// Returns one <see cref="PlayerPosition"/> per different position among <c>position</c> and
    /// <c>fantasy_positions</c> of <paramref name="player"/>, and throws when a position code is empty.
    /// </summary>
    public static List<PlayerPosition> ToPlayerPositions(SleeperModels.Player player)
    {
        var positionCodes = player.FantasyPositions.AsEnumerable();

        if (player.Position is not null)
        {
            positionCodes = positionCodes.Prepend(player.Position);
        }

        List<string> distinctPositionCodes = [.. positionCodes.Distinct()];

        foreach (var positionCode in distinctPositionCodes)
        {
            ArgumentException.ThrowIfNullOrEmpty(positionCode);
        }

        return [.. distinctPositionCodes
            .Select(x => new PlayerPosition
            {
                Position = new Position { Abbreviation = x },
            })];
    }

    /// <summary>
    /// Copies <paramref name="statLine"/> into a <see cref="GameAppearance"/> that is home when its team is the home
    /// team of <paramref name="game"/>, and throws when its player id is empty.
    /// </summary>
    public static GameAppearance ToGameAppearance(
        SleeperModels.StatLine statLine,
        SleeperModels.Game game)
    {
        ArgumentException.ThrowIfNullOrEmpty(statLine.PlayerId);

        return new()
        {
            Player = new Player { ExternalId = statLine.PlayerId },
            Game = new Game { ExternalId = statLine.GameId },
            IsHome = statLine.Team == game.Home,
        };
    }
}
