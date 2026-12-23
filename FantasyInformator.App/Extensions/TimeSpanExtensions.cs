using System.Globalization;
using FantasyInformator.App.Resources;

namespace FantasyInformator.App.Extensions;

/// <summary>
/// Turns a <see cref="TimeSpan"/> into a text for the user.
/// </summary>
public static class TimeSpanExtensions
{
    extension(TimeSpan timeSpan)
    {
        /// <summary>
        /// Returns the time in its largest unit only: days, hours, minutes or seconds.
        /// </summary>
        public string ToLargestUnitText() =>
            timeSpan switch
            {
                { TotalDays: >= 1 } => CreateUnitText(timeSpan.TotalDays, Texts.UnitDay, Texts.UnitDays),
                { TotalHours: >= 1 } => CreateUnitText(timeSpan.TotalHours, Texts.UnitHour, Texts.UnitHours),
                { TotalMinutes: >= 1 } => CreateUnitText(timeSpan.TotalMinutes, Texts.UnitMinute, Texts.UnitMinutes),
                _ => CreateUnitText(timeSpan.TotalSeconds, Texts.UnitSecond, Texts.UnitSeconds),
            };
    }

    /// <summary>
    /// Returns a number, rounded down and at least 0, with its unit in singular or plural.
    /// </summary>
    private static string CreateUnitText(double amount, string singularUnit, string pluralUnit)
    {
        var number = (long)Math.Max(0, Math.Floor(amount));
        var unit = number == 1 ? singularUnit : pluralUnit;

        return string.Create(CultureInfo.InvariantCulture, $"{number} {unit}");
    }
}
