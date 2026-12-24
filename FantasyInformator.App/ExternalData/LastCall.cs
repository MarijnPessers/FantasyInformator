using System.Globalization;
using FantasyInformator.App.Extensions;

namespace FantasyInformator.App.ExternalData;

/// <summary>
/// The last time an API call was made, with its age and whether its data can be reloaded.
/// </summary>
public sealed record LastCall(
    string LeagueInstanceExternalId,
    DateTime CalledAtUtc,
    TimeSpan Age,
    bool CanReload)
{
    private const string ReceivedFormat = "d MMMM yyyy, HH:mm";

    /// <summary>
    /// The local time of the call, as shown to the user.
    /// </summary>
    public string ReceivedText =>
        CalledAtUtc.ToLocalTime().ToString(ReceivedFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// The age, as shown to the user.
    /// </summary>
    public string AgeText => Age.ToLargestUnitText();
}
