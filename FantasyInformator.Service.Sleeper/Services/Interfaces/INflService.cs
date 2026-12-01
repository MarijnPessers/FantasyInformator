using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Service.Sleeper.Services.Interfaces;

/// <summary>
/// Gets seasons, NFL teams and games from Sleeper.
/// </summary>
public interface INflService
{
    /// <summary>
    /// Gets the current season and week.
    /// </summary>
    /// <remarks>
    /// <para>Call: <c>GET https://api.sleeper.app/v1/state/nfl</c></para>
    /// <para>Used for:</para>
    /// <list type="bullet">
    /// <item><c>season</c>: <c>Season.Year</c> of the current season. Kept in state, never saved.</item>
    /// <item><c>week</c>: <c>Season.CurrentWeek</c>, the current week. Kept in state, never saved.</item>
    /// </list>
    /// <para>Not used: <c>season_type</c>, <c>season_start_date</c>, <c>previous_season</c>, <c>leg</c>,
    /// <c>league_season</c>, <c>league_create_season</c>, <c>display_week</c>.</para>
    /// </remarks>
    Task<Season> GetStateAsync(CancellationToken cancellationToken);

    /// <inheritdoc cref="GetStateAsync(CancellationToken)"/>
    Task<Season> GetStateAsync() =>
        GetStateAsync(CancellationToken.None);

    /// <summary>
    /// Gets the regular season games of <paramref name="season"/> through an unofficial call, so it can change or be
    /// blocked.
    /// </summary>
    /// <remarks>
    /// <para>Call: <c>GET https://api.sleeper.com/schedule/nfl/regular/&lt;season&gt;</c></para>
    /// <para>Used for:</para>
    /// <list type="bullet">
    /// <item><c>game_id</c>: <c>Game.ExternalId</c></item>
    /// <item><c>week</c>: <c>Game.Week</c></item>
    /// <item><c>home</c> and <c>away</c>: <c>Game.HomeNflTeamId</c> and <c>Game.AwayNflTeamId</c>,
    /// and the <c>NflTeam.ExternalId</c> of a team that is not known yet.
    /// Only the abbreviation is given, so <c>NflTeam.Name</c> is not filled by Sleeper.</item>
    /// <item><c>date</c>: the day of <c>Game.KickoffUtc</c>. The call gives only the day, no time.</item>
    /// </list>
    /// <para>Not used: <c>status</c>.</para>
    /// </remarks>
    Task<IReadOnlyList<Game>> GetScheduleAsync(int season, CancellationToken cancellationToken);

    /// <inheritdoc cref="GetScheduleAsync(int, CancellationToken)"/>
    Task<IReadOnlyList<Game>> GetScheduleAsync(int season) =>
        GetScheduleAsync(season, CancellationToken.None);
}
