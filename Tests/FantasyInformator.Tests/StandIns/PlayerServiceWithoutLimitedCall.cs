using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Extensions;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using ISleeperPlayerService = FantasyInformator.Service.Sleeper.Services.IPlayerService;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// A player service whose method misses the attribute of a limited call.
/// </summary>
public sealed class PlayerServiceWithoutLimitedCall(
    IHttpClientFactory httpClientFactory,
    ILimitedCallRegister limitedCallRegister,
    ILimitedCallDataFile limitedCallDataFile,
    INoticeBoard noticeBoard)
    : LimitedCallService(limitedCallRegister, limitedCallDataFile, noticeBoard), ISleeperPlayerService
{
    /// <inheritdoc/>
    public Task<ImportedData<Player>?> GetPlayersAsync(CancellationToken cancellationToken) =>
        GetDataAsync<string, Player>(
            token => httpClientFactory.GetSleeperTextAsync("players/nfl", token),
            rawData => [rawData],
            _ => [],
            string.Empty,
            cancellationToken);
}
