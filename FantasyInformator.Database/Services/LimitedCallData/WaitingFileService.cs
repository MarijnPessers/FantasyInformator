using FantasyInformator.Domain.Administration;
using FantasyInformator.Domain.Players;

namespace FantasyInformator.Database.Services.LimitedCallData;

/// <summary>
/// Writes, deletes and saves the JSON files that keep limited-call data until it's saved.
/// </summary>
internal interface IWaitingFileService
{
    /// <summary>
    /// Writes the players and the time of their Sleeper call to a JSON file, and returns the file's path, or null when
    /// the write fails.
    /// </summary>
    Task<string?> WriteOrNullAsync(
        List<Player> players,
        LastSleeperCall lastSleeperCall,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the JSON file at <paramref name="path"/>, and returns false when that fails.
    /// </summary>
    bool Delete(string path);

    /// <summary>
    /// Saves the waiting JSON files, oldest first, and returns the players of the last file read, or null when no file
    /// was read.
    /// </summary>
    Task<List<Player>?> SaveWaitingFilesOrNullAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Writes, deletes and saves the JSON files that keep limited-call data until it's saved.
/// </summary>
internal class WaitingFileService : IWaitingFileService
{
    /// <inheritdoc/>
    public Task<string?> WriteOrNullAsync(
        List<Player> players,
        LastSleeperCall lastSleeperCall,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <inheritdoc/>
    public bool Delete(string path) =>
        throw new NotImplementedException();

    /// <inheritdoc/>
    public Task<List<Player>?> SaveWaitingFilesOrNullAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
