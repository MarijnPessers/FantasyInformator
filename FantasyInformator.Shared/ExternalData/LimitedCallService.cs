using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that has limited calls, which may only be made once per timespan.
/// </summary>
public abstract class LimitedCallService(
    IOptions<SharedSettings> sharedSettings,
    ILimitedCallRegister limitedCallRegister,
    INoticeBoard noticeBoard) : ExternalDataService(noticeBoard)
{
    private static readonly CompositeFormat LimitedCallTooSoonFormat =
        CompositeFormat.Parse(Texts.LimitedCallTooSoonMessage);

    /// <inheritdoc/>
    protected override async Task<(TRaw? Data, DateTime Timestamp)?> GetDataAsync<TRaw>(
        Func<CancellationToken, Task<TRaw>> externalCall,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
        where TRaw : default
    {
        var callName = CreateCallName(methodName);
        var limitedCallSettings =
            sharedSettings.Value.LimitedCalls.Find(limitedCall => limitedCall.CallName == callName);

        if (limitedCallSettings is not null)
        {
            if (!limitedCallRegister.TryGetLastCallTime(callName, out var lastCallUtc))
            {
                throw new LimitedCallException(callName, $"The last-call time of {callName} isn't known yet.");
            }

            var timeSinceLastCall = DateTime.UtcNow - lastCallUtc;

            if (timeSinceLastCall < limitedCallSettings.Timespan)
            {
                var timeLeft = TimeSpan.FromSeconds(
                    Math.Ceiling((limitedCallSettings.Timespan - timeSinceLastCall).TotalSeconds));

                PinNotice(new Notice(
                    NoticeLevel.Warning,
                    Texts.LimitedCallTooSoonHeader,
                    string.Format(CultureInfo.CurrentCulture, LimitedCallTooSoonFormat, callName, timeLeft),
                    ShowToUser: true,
                    Exception: null));

                return null;
            }
        }

        return await base.GetDataAsync(externalCall, cancellationToken, methodName);
    }
}
