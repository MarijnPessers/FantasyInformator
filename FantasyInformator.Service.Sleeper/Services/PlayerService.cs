 using System.Runtime.CompilerServices;
using FantasyInformator.Domain.Players;
using FantasyInformator.Service.Sleeper.Services.Interfaces;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Gets players from Sleeper.
/// </summary>
internal class PlayerService(IOptions<SharedSettings> sharedSettings) : IPlayerService
{
    /// <inheritdoc/>
    public Task<(IReadOnlyList<Player> Players, DateTime Timestamp)?> GetPlayersAsync(
        CancellationToken cancellationToken)
    {
        var callName = CreateCallName();
        var isLimitedCall = sharedSettings.Value.LimitedCalls.Exists(limitedCall => limitedCall.CallName == callName);

        if (!isLimitedCall)
        {
            throw new NotImplementedException("Step 12: the external call.");
        }

        throw new NotImplementedException("Step 3alt: look for a waiting file.");
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<GameAppearance>> GetWeekStatsAsync(
        int season,
        int week,
        IReadOnlyCollection<string> positions,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>
    /// Returns the call name of the calling method: the full name of this class, a dot and the method name.
    /// </summary>
    private string CreateCallName([CallerMemberName] string methodName = "") =>
        $"{GetType().FullName}.{methodName}";
}
