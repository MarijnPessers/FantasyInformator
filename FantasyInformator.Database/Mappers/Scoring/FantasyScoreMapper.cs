using FantasyInformator.Database.Mappers.Support;
using FantasyInformator.Database.Models.Leagues;
using FantasyInformator.Database.Models.Nfl;
using FantasyInformator.Database.Models.Players;
using FantasyInformator.Database.Models.Scoring;
using FantasyInformator.Domain.Players;
using FantasyInformator.Domain.Scoring;

namespace FantasyInformator.Database.Mappers.Scoring;

internal sealed class FantasyScoreMapper : EntityMapper<FantasyScore, FantasyScoreDb>
{
    protected override FantasyScore Map(FantasyScoreDb source, EntityMapContext context) =>
        new()
        {
            GameAppearanceId = source.GameAppearanceId,
            LeagueInstanceId = source.LeagueInstanceId,
            Points = source.Points,
        };

    protected override FantasyScoreDb Map(FantasyScore source, EntityMapContext context) =>
        new()
        {
            // find the id for GameAppearanceDb belonging to the player and game provided
            GameAppearanceId = FindGameAppearanceId(source.GameAppearance, context) ?? source.GameAppearanceId,
            // find the id for LeagueInstanceDb belonging to the external id provided
            LeagueInstanceId = context.FindId<LeagueInstanceDb>(source.LeagueInstance?.ExternalId)
                ?? source.LeagueInstanceId,
            Points = source.Points,
        };

    /// <summary>
    /// Returns the Id of a game appearance. Its unique key is a combined key of PlayerId and GameId.
    /// </summary>
    private static Guid? FindGameAppearanceId(GameAppearance? gameAppearance, EntityMapContext context)
    {
        var playerId = context.FindId<PlayerDb>(gameAppearance?.Player?.ExternalId) ?? gameAppearance?.PlayerId;
        var gameId = context.FindId<GameDb>(gameAppearance?.Game?.ExternalId) ?? gameAppearance?.GameId;

        return context.FindId<GameAppearanceDb>(playerId, gameId);
    }
}
