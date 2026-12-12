namespace FantasyInformator.Database.Models.Administration;

/// <summary>
/// The last time a limited call was made, one record per caller name, such as
/// <c>FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync</c>.
/// </summary>
internal class LastApiCallDb
{
    public required string CallerName { get; set; }

    public DateTime CalledAtUtc { get; set; }
}
