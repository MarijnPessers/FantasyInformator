using System.Text.Json;

namespace FantasyInformator.Service.Sleeper.Services;

/// <summary>
/// Holds how every Sleeper service reads the JSON of the Sleeper API.
/// </summary>
public static class SleeperJson
{
    /// <summary>
    /// Reads the snake_case names of the Sleeper API, such as <c>first_name</c>, as property names, such as
    /// <c>FirstName</c>.
    /// </summary>
    public static JsonSerializerOptions SerializerOptions { get; } =
        new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
}
