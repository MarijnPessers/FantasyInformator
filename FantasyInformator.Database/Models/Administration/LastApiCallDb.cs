namespace FantasyInformator.Database.Models.Administration;

/// <summary>
/// The last time an API call was made, one per call, such as <c>"Sleeper_Players"</c>, so a call an API allows only once
/// a day can be locked until it's allowed again.
/// </summary>
internal class LastApiCallDb
{
    public required string CallName { get; set; }

    public DateTime CalledAtUtc { get; set; }
}
