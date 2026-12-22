using FantasyInformator.Domain.Players;
using FantasyInformator.Domain.Scoring;
using FantasyInformator.Service.Sleeper.Mappers.Support;
using FantasyInformator.Shared.Mappers.Support;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Returns one <see cref="FantasyScore"/> per player in a Sleeper matchup, with a game appearance stub that holds only
/// the player, and throws when a player id is empty.
/// </summary>
internal sealed class FantasyScoresMapper : SleeperMapper<SleeperModels.Matchup, List<FantasyScore>>
{
    protected override List<FantasyScore> Map(SleeperModels.Matchup input, MapContext context)
    {
        foreach (var playerId in input.PlayersPoints.Keys)
        {
            ArgumentException.ThrowIfNullOrEmpty(playerId);
        }

        return [.. input.PlayersPoints
            .Select(x => new FantasyScore
            {
                GameAppearance = new GameAppearance
                {
                    Player = new Player { ExternalId = x.Key },
                },
                Points = (decimal?)x.Value,
            })];
    }
}
