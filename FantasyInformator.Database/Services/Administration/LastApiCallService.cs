using FantasyInformator.Database.Context;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Database.Services.Administration;

/// <summary>
/// The database service for the last-call time of each limited call.
/// </summary>
public interface ILastApiCallService
{
    /// <summary>
    /// Loads the last-call time of <paramref name="callName"/> from the database into the limited-call register, and
    /// returns false when that fails.
    /// </summary>
    Task<bool> LoadLastCallTimeAsync(string callName, CancellationToken cancellationToken);
}

/// <summary>
/// Loads last-call times from the database into the limited-call register.
/// </summary>
internal class LastApiCallService(
    IDbContextFactory<FantasyInformatorDbContext> contextFactory,
    ILimitedCallRegister limitedCallRegister) : ILastApiCallService
{
    /// <inheritdoc/>
    public async Task<bool> LoadLastCallTimeAsync(string callName, CancellationToken cancellationToken)
    {
        var lastCallUtc = await GetLastCallTimeAsync(callName, cancellationToken);

        limitedCallRegister.SetLastCallTime(callName, lastCallUtc);

        return true;
    }

    /// <summary>
    /// Gets the last-call time of <paramref name="callName"/>, or the time one year ago when it has no record.
    /// </summary>
    private async Task<DateTime> GetLastCallTimeAsync(string callName, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var calledAtUtc = await context.LastApiCalls
            .AsNoTracking()
            .Where(lastApiCall => lastApiCall.CallName == callName)
            .Select(lastApiCall => (DateTime?)lastApiCall.CalledAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        return calledAtUtc ?? DateTime.UtcNow.AddYears(-1);
    }
}
