using System.Runtime.CompilerServices;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that gets data from an external service, so every get returns its data with a timestamp.
/// </summary>
public abstract class ExternalDataService
{
    /// <summary>
    /// Gets the data of the calling method as models, with the time of the data, so a derived service only gives the
    /// external call, which also maps its data.
    /// </summary>
    /// <typeparam name="T">The model the data is mapped to.</typeparam>
    /// <param name="externalCall">Makes the external call and returns its data as models.</param>
    /// <param name="methodName">The name of the calling method, which the compiler fills in.</param>
    protected virtual async Task<(IReadOnlyList<T> Data, DateTime Timestamp)?> GetDataAsync<T>(
        Func<CancellationToken, Task<IReadOnlyList<T>>> externalCall,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "") =>
        (await externalCall(cancellationToken), DateTime.UtcNow);
}
