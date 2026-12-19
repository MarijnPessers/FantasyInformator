using System.Data.Common;
using System.Globalization;
using System.Text;
using FantasyInformator.Database.Context;
using FantasyInformator.Database.Resources;
using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.EntityFrameworkCore;

namespace FantasyInformator.Database.Services.Administration;

/// <summary>
/// The database service for the last-call time of each limited call.
/// </summary>
public interface ILastApiCallService
{
    /// <summary>
    /// Loads the last-call time of <paramref name="callerName"/> from the database into the limited-call register, and
    /// returns false with a notice pinned when the database gives an error, times out or is cancelled.
    /// </summary>
    Task<bool> LoadLastCallTimeAsync(string callerName, CancellationToken cancellationToken);
}

/// <summary>
/// Loads last-call times from the database into the limited-call register.
/// </summary>
internal class LastApiCallService(
    IDbContextFactory<FantasyInformatorDbContext> contextFactory,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard) : ILastApiCallService
{
    private static readonly CompositeFormat LastApiCallNotLoadedFormat =
        CompositeFormat.Parse(Texts.LastApiCallNotLoadedMessage);

    /// <inheritdoc/>
    public Task<bool> LoadLastCallTimeAsync(string callerName, CancellationToken cancellationToken)
    {
        return TimeoutHandler.RunCommandAsync(LoadAsync, this, noticeBoard, cancellationToken);

        async Task<bool> LoadAsync(CancellationToken token)
        {
            DateTime lastCallUtc;

            try
            {
                lastCallUtc = await GetLastCallTimeAsync(callerName, token);
            }
            catch (DbException exception)
            {
                noticeBoard.Pin(new Notice(
                    NoticeLevel.Critical,
                    Texts.LastApiCallNotLoadedHeader,
                    string.Format(CultureInfo.CurrentCulture, LastApiCallNotLoadedFormat, callerName),
                    ShowToUser: true,
                    exception));

                return false;
            }

            limitedCallRegister.SetLastCallTime(callerName, lastCallUtc);

            return true;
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
            .Where(lastApiCall => lastApiCall.CallerName == callerName)
            .Select(lastApiCall => (DateTime?)lastApiCall.CalledAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        return calledAtUtc ?? DateTime.UtcNow.AddYears(-1);
    }
}
