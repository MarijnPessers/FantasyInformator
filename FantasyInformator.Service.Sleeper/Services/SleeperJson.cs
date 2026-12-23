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

    /// <summary>
    /// Converts an answer text that holds a list to external models, none when it holds null.
    /// </summary>
    public static IReadOnlyList<TExternalModel> ConvertToExternalModels<TExternalModel>(string answerText) =>
        JsonSerializer.Deserialize<List<TExternalModel>>(answerText, SerializerOptions) ?? [];

    /// <summary>
    /// Converts an answer text that holds one object to a list with that external model, empty when it holds null.
    /// </summary>
    public static IReadOnlyList<TExternalModel> ConvertToExternalModel<TExternalModel>(string answerText) =>
        JsonSerializer.Deserialize<TExternalModel>(answerText, SerializerOptions) is { } externalModel
            ? [externalModel]
            : [];
}
