using System.ComponentModel;

namespace FantasyInformator.Domain.Enums;

/// <summary>
/// The injury status of a player, by its abbreviation, with its full name as the description.
/// </summary>
public enum InjuryStatus
{
    [Description("No injury status")]
    None,

    [Description("Questionable")]
    Q,

    [Description("Doubtful")]
    D,

    [Description("Out")]
    OUT,

    [Description("Injured reserve")]
    IR,

    [Description("Physically unable to perform")]
    PUP,
}
