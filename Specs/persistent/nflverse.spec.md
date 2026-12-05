# Nflverse

What the Nflverse data gives and which parts we use. A fact without "Verified" is unverified; ❌ marks what is still unknown.

Source of every fact below, unless it says otherwise: the `<remarks>` of `INflScheduleService.GetScheduleAsync` (`FantasyInformator.Service.Nflverse/Services/Interfaces/INflScheduleService.cs`), moved here on 5 Dec 2026 when that comment was shortened.

We use Nflverse for the kickoff times that Sleeper doesn't give, for `Game.KickoffUtc`.

## Schedule: `GET https://raw.githubusercontent.com/nflverse/nfldata/master/data/games.csv`

Interface method: `INflScheduleService.GetScheduleAsync`. It returns the games of a season, played and still to play.

- One public CSV file holds every game since 1999, so the lines of other seasons are left out after reading.
- It isn't an official NFL source, so it can change or disappear.

Used for:

- `season`: the filter for the requested season
- `game_type`: the filter for the regular season ("REG"), the same as the Sleeper schedule
- `week`, `away_team`, `home_team`: the match with the games of the Sleeper schedule. A team code that differs from Sleeper's (the Rams are "LA", Sleeper writes "LAR") needs a mapping.
- `gameday` and `gametime`: `Game.KickoffUtc`. The time is Eastern, so it is converted to UTC.

Not used:

- `game_id`, `weekday`, `location`, `overtime`, `roof`, `surface`, `temp`, `wind`
- the scores and results
- the ids at other sites
- rest days and betting lines
- quarterbacks, coaches, referee and stadium
