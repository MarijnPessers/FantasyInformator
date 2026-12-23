using FantasyInformator.Domain.Nfl;

namespace FantasyInformator.Logic.Services.Nfl;

public interface ISeasonLogic
{
    /// <summary>
    /// Returns the current season with its current week, or null when that fails.
    /// </summary>
    Task<Season?> GetSeasonAsync(CancellationToken cancellationToken);
}
