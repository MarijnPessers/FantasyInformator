namespace FantasyInformator.Service.Sleeper.Services.Models;

/// <summary>
/// The user of <c>GET /user/&lt;username&gt;</c>, with only the fields the application uses.
/// </summary>
internal class User
{
    public string UserId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;
}
