namespace FantasyInformator.Database.Models.Administration;

/// <summary>
/// The last time a Sleeper call was made, one per call, so a call Sleeper allows only once a day can be locked until
/// it's allowed again.
/// </summary>
internal class LastSleeperCallDb
{
    public required string CallName { get; set; }

    public DateTime CalledAtUtc { get; set; }
}
