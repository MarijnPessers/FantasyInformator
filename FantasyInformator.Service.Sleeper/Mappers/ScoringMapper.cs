using FantasyInformator.Domain.Players;
using FantasyInformator.Domain.Scoring;
using SleeperModels = FantasyInformator.Service.Sleeper.Services.Models;

namespace FantasyInformator.Service.Sleeper.Mappers;

/// <summary>
/// Maps Sleeper matchups to fantasy scores.
/// </summary>
internal static class ScoringMapper
{
    /// <summary>
    /// Returns one <see cref="FantasyScore"/> per player in <paramref name="matchup"/>, with a game appearance stub that
    /// holds only the player, and throws when a player id is empty.
    /// </summary>
    public static List<FantasyScore> ToFantasyScores(SleeperModels.Matchup matchup)
    {
        foreach (var playerId in matchup.PlayersPoints.Keys)
        {
            ArgumentException.ThrowIfNullOrEmpty(playerId);
        }

        return [.. matchup.PlayersPoints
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
