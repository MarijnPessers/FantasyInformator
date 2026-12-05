using System.Runtime.CompilerServices;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that gets data from an external service, so every fetch returns its data with a timestamp.
/// </summary>
public abstract class ExternalDataService
{
    /// <summary>
    /// Gets the data of the calling method as models, with the time of the data, so a derived service only gives the
    /// external call and the mapping.
    /// </summary>
    /// <typeparam name="TUnmapped">The data as the external service gives it.</typeparam>
    /// <typeparam name="T">The model the data is mapped to.</typeparam>
    /// <param name="externalCall">Makes the external call and returns its data.</param>
    /// <param name="map">Maps the data of the external call to models.</param>
    /// <param name="methodName">The name of the calling method, which the compiler fills in.</param>
    protected virtual async Task<(IReadOnlyList<T> Data, DateTime Timestamp)?> GetDataAsync<TUnmapped, T>(
        Func<CancellationToken, Task<TUnmapped>> externalCall,
        Func<TUnmapped, IReadOnlyList<T>> map,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
    {
        var unmapped = await externalCall(cancellationToken);

        return (map(unmapped), DateTime.UtcNow);
    }
}
