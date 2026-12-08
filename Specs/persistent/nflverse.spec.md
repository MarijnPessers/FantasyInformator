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

Team codes (Verified 8 Dec 2026):

- The 2026 games of `games.csv` hold 32 team codes. They equal the 32 codes of the Sleeper schedule of 2026, except the Rams: Nflverse "LA", Sleeper "LAR". The Chargers are "LAC" in both.
- `teams.csv` (same folder) gives the full name per season: "LA" is the Los Angeles Rams from 2016, "LAC" the Los Angeles Chargers from 2017.
- Older seasons use other codes in `games.csv`: "SD" (San Diego Chargers) until 2016, "STL" until 2015, "OAK" until 2019, "LV" from 2020.
- ❌ Whether the Sleeper schedule of those older seasons uses the same codes.
- Source: https://github.com/nflverse/nfldata/tree/master/data (`games.csv`, `teams.csv`) and `GET https://api.sleeper.com/schedule/nfl/regular/2026`.

Not used:

- `game_id`, `weekday`, `location`, `overtime`, `roof`, `surface`, `temp`, `wind`
- the scores and results
- the ids at other sites
- rest days and betting lines
- quarterbacks, coaches, referee and stadium
