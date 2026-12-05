using System.Runtime.CompilerServices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that has limited calls, which may only be made once per timespan.
/// </summary>
public abstract class LimitedCallService(IOptions<SharedSettings> sharedSettings) : ExternalDataService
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
            throw new NotImplementedException("Step 3alt: look for a waiting file.");
        }

        return await base.GetDataAsync(externalCall, map, cancellationToken, methodName);
    }
}
