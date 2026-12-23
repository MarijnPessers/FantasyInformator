using FantasyInformator.Database.Context;
using FantasyInformator.Database.Models.Administration;
using FantasyInformator.Shared.ExternalCalls;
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
    /// Saves the last-call time of a caller name in the database and in the limited-call register, and returns true when
    /// both have it.
    /// </summary>
    Task<bool> SaveAsync(string callerName, DateTime calledAtUtc, CancellationToken cancellationToken);
}

/// <summary>
/// Loads last-call times from the database into the limited-call register, and saves them in both.
/// </summary>
internal class LastApiCallService(
    IDbContextFactory<FantasyInformatorDbContext> contextFactory,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard) : ILastApiCallService
{
    private const string NoLeagueInstance = "";

    /// <inheritdoc/>
    public Task<bool> LoadAsync(string callerName, CancellationToken cancellationToken)
    {
        return ExternalCallHandler.RunCommandAsync(LoadAsync, this, noticeBoard, cancellationToken);

        async Task<bool> LoadAsync(CancellationToken token)
        {
            var lastCallUtc = await GetLastCallTimeAsync(callerName, token);

            return limitedCallRegister.SetLastCallTime(callerName, lastCallUtc);
        }
    }

    /// <inheritdoc/>
    public Task<bool> SaveAsync(
        string callerName,
        DateTime calledAtUtc,
        CancellationToken cancellationToken)
    {
        return ExternalCallHandler.RunCommandAsync(SaveAsync, this, noticeBoard, cancellationToken);

        async Task<bool> SaveAsync(CancellationToken token)
        {
            await using var context = await contextFactory.CreateDbContextAsync(token);

            var lastApiCall = await context.LastApiCalls.FindAsync([callerName, NoLeagueInstance], token);

            if (lastApiCall is null)
            {
                _ = context.LastApiCalls.Add(new LastApiCallDb { CallerName = callerName, CalledAtUtc = calledAtUtc });
            }
            else
            {
                lastApiCall.CalledAtUtc = calledAtUtc;
            }

            _ = await context.SaveChangesAsync(token);

            return limitedCallRegister.SetLastCallTime(callerName, calledAtUtc);
        }
    }

    /// <summary>
    /// Gets the last-call time of <paramref name="callerName"/>, or the time one year ago when it has no record.
    /// </summary>
    private async Task<DateTime> GetLastCallTimeAsync(string callerName, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var calledAtUtc = await context.LastApiCalls
            .AsNoTracking()
            .Where(lastApiCall =>
                lastApiCall.CallerName == callerName && lastApiCall.LeagueInstanceExternalId == NoLeagueInstance)
            .Select(lastApiCall => (DateTime?)lastApiCall.CalledAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        return calledAtUtc ?? DateTime.UtcNow.AddYears(-1);
    }
}
