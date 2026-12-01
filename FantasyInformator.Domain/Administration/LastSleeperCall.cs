namespace FantasyInformator.Domain.Administration;

/// <summary>
/// The last time a Sleeper call was made, one per call, so a call Sleeper allows only once a day can be locked until
/// it's allowed again.
/// </summary>
public class LastSleeperCall
{
    public required string CallName { get; set; }

    public DateTime CalledAtUtc { get; set; }
}
