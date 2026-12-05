using System.Runtime.CompilerServices;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that has limited calls, which may only be made once per timespan.
/// </summary>
public abstract class LimitedCallService(
    IOptions<SharedSettings> sharedSettings,
    ILimitedCallRegister limitedCallRegister) : ExternalDataService
{
    /// <inheritdoc/>
    protected override async Task<(IReadOnlyList<T> Data, DateTime Timestamp)?> GetDataAsync<TUnmapped, T>(
        Func<CancellationToken, Task<TUnmapped>> externalCall,
        Func<TUnmapped, IReadOnlyList<T>> map,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
    {
        var callName = $"{GetType().FullName}.{methodName}";
        var isLimitedCall = sharedSettings.Value.LimitedCalls.Exists(limitedCall => limitedCall.CallName == callName);

        if (isLimitedCall)
        {
            if (!limitedCallRegister.TryGetLastCallTime(callName, out _))
            {
                throw new LimitedCallException(callName, $"The last-call time of {callName} isn't known yet.");
            }

            throw new NotImplementedException("Step 10: compare the timespan with the time since the last call.");
        }

        return await base.GetDataAsync(externalCall, map, cancellationToken, methodName);
    }
}
