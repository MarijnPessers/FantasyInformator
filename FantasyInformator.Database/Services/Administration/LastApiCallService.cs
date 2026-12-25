using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models.Administration;
using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.ExternalData;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Database.Services.Administration;

/// <summary>
/// The database service for the last-call time of each API call.
/// </summary>
public interface ILastApiCallService
{
    /// <summary>
    /// Loads the last-call time of <paramref name="callerName"/> from the database into the limited-call register, and
    /// returns false with a notice pinned when the database gives an error, times out or is cancelled.
    /// </summary>
    Task<bool> LoadAsync(string callerName, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the last-call time of a caller name for one league; returns false when that fails.
    /// </summary>
    Task<bool> LoadAsync(string callerName, string leagueInstanceExternalId, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the last-call times of all existing API calls from the database into the limited-call register, and returns
    /// false when that fails.
    /// </summary>
    Task<bool> LoadAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Saves the last-call time of a caller name in the database and in the limited-call register, and returns true when
    /// both have it.
    /// </summary>
    Task<bool> SaveAsync(
        string callerName,
        DateTime calledAtUtc,
        CancellationToken cancellationToken);

    /// <summary>
    /// Saves the last-call time of a caller name for one league; returns false when that fails.
    /// </summary>
    Task<bool> SaveAsync(
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc,
        CancellationToken cancellationToken);
}

/// <summary>
/// Loads last-call times from the database into the limited-call register, and saves them in both.
/// </summary>
internal class LastApiCallService(
    IDbContextFactory<FantasyInformatorDbContext> contextFactory,
    ILimitedCallRegister limitedCallRegister,
    IApiCallerNames apiCallerNames,
    INoticeBoard noticeBoard) : ILastApiCallService
{
    private const string NoLeagueInstance = "";

    /// <inheritdoc/>
    public Task<bool> LoadAsync(string callerName, CancellationToken cancellationToken) =>
        LoadAsync(callerName, NoLeagueInstance, cancellationToken);

    /// <inheritdoc/>
    public Task<bool> LoadAsync(
        string callerName,
        string leagueInstanceExternalId,
        CancellationToken cancellationToken)
    {
        return ExternalCallHandler.RunCommandAsync(LoadAsync, this, noticeBoard, cancellationToken);

        async Task<bool> LoadAsync(CancellationToken token)
        {
            var lastCallUtc = await GetLastCallTimeAsync(callerName, leagueInstanceExternalId, token);

            return await limitedCallRegister.SetLastCallTimeAsync(
                callerName,
                leagueInstanceExternalId,
                lastCallUtc,
                token);
        }
    }

    /// <inheritdoc/>
    public Task<bool> LoadAllAsync(CancellationToken cancellationToken)
    {
        return ExternalCallHandler.RunCommandAsync(LoadAllAsync, this, noticeBoard, cancellationToken);

        async Task<bool> LoadAllAsync(CancellationToken token)
        {
            foreach (var lastApiCall in await GetAllLastApiCallsAsync(token))
            {
                _ = await limitedCallRegister.SetLastCallTimeAsync(
                    lastApiCall.CallerName,
                    lastApiCall.LeagueInstanceExternalId,
                    lastApiCall.CalledAtUtc,
                    token);
            }

            return true;
        }
    }

    /// <inheritdoc/>
    public Task<bool> SaveAsync(
        string callerName,
        DateTime calledAtUtc,
        CancellationToken cancellationToken) =>
        SaveAsync(callerName, NoLeagueInstance, calledAtUtc, cancellationToken);

    /// <inheritdoc/>
    public Task<bool> SaveAsync(
        string callerName,
        string leagueInstanceExternalId,
        DateTime calledAtUtc,
        CancellationToken cancellationToken)
    {
        return ExternalCallHandler.RunCommandAsync(SaveAsync, this, noticeBoard, cancellationToken);

        async Task<bool> SaveAsync(CancellationToken token)
        {
            await using var context = await contextFactory.CreateDbContextAsync(token);

            var lastApiCall = await context.LastApiCalls.FindAsync([callerName, leagueInstanceExternalId], token);

            if (lastApiCall is null)
            {
                _ = context.LastApiCalls.Add(new LastApiCallDb
                {
                    CallerName = callerName,
                    LeagueInstanceExternalId = leagueInstanceExternalId,
                    CalledAtUtc = calledAtUtc,
                });
            }
            else
            {
                lastApiCall.CalledAtUtc = calledAtUtc;
            }

            _ = await context.SaveChangesAsync(token);

            return await limitedCallRegister.SetLastCallTimeAsync(
                callerName,
                leagueInstanceExternalId,
                calledAtUtc,
                token);
        }
    }

    /// <summary>
    /// Gets the last-call time of a caller name for one league, or the time one year ago when there is no record.
    /// </summary>
    private async Task<DateTime> GetLastCallTimeAsync(
        string callerName,
        string leagueInstanceExternalId,
        CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var calledAtUtc = await context.LastApiCalls
            .AsNoTracking()
            .Where(lastApiCall =>
                lastApiCall.CallerName == callerName
                && lastApiCall.LeagueInstanceExternalId == leagueInstanceExternalId)
            .Select(lastApiCall => (DateTime?)lastApiCall.CalledAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        return calledAtUtc ?? DateTime.UtcNow.AddYears(-1);
    }

    /// <summary>
    /// Gets the last API calls of all existing caller names, per league instance.
    /// </summary>
    private async Task<IReadOnlyList<LastApiCallDb>> GetAllLastApiCallsAsync(CancellationToken cancellationToken)
    {
        var callerNames = apiCallerNames.FindAllCallerNames();

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.LastApiCalls
            .AsNoTracking()
            .Where(lastApiCall => callerNames.Contains(lastApiCall.CallerName))
            .ToListAsync(cancellationToken);
    }
}
