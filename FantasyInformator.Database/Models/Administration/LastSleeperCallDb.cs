namespace FantasyInformator.Database.Models.Administration;

/// <summary>
/// The last time a call to Sleeper was made. One row per call, so a call that Sleeper
/// allows only once a day, such as the players list, can be locked until it is allowed again.
/// </summary>
internal class LastSleeperCallDb
{
    /// <summary>The name of the call, such as the players list. This is the key.</summary>
    public required string CallName { get; set; }

    public DateTime CalledAtUtc { get; set; }
}
