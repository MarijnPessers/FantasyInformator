# Nflverse

What the Nflverse data gives and which parts we use. A fact without "Verified" is unverified; ❌ marks what is still unknown.

How each call works is documented on its interface method.

We use Nflverse for the kickoff times that Sleeper doesn't give, for `Game.KickoffUtc`.

## Size and limits

- `games.csv`: 2.1 MB. Source: https://github.com/nflverse/nfldata/blob/master/data/games.csv. Verified 2026-12-25 in that page.
- `snap_counts_2026.csv`: 1.8 MB. Source: https://github.com/nflverse/nflverse-data/releases/expanded_assets/snap_counts. Verified 2026-12-25 in that page.
- `roster_weekly_2026.csv`: 12.5 MB. Source: https://github.com/nflverse/nflverse-data/releases/expanded_assets/weekly_rosters. Verified 2026-12-25 in that page.
- The files under `github.com/nflverse/nflverse-data/releases` are release files. GitHub has no limit on how much data is downloaded from a release. Source: https://docs.github.com/en/repositories/releasing-projects-on-github/about-releases. Verified 2026-12-25 in that page. ❌ Whether there is a limit on the number of downloads.
- `games.csv` comes from `raw.githubusercontent.com`. GitHub limits the number of requests to it without an account. Source: https://github.blog/changelog/2025-05-08-updated-rate-limits-for-unauthenticated-requests/. Verified 2026-12-25 in that page. ❌ How many requests are allowed; GitHub gives no number there.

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

Fields (Verified 2026-12-25 in the pages below and in the file itself):

- A copy of the file, downloaded 2026-12-25, is `Specs/nflverse/games.csv`: 7548 games, 46 columns. Search it with a command; never read it whole.
- `game_id`: the season, the two-digit week, the away team and the home team, joined by underscores. It is the primary identifier of a game, and every game in the file has a different one. ⚠️ A game that moves to another week gets another `game_id`.
- `game_type`: "REG", "WC", "DIV", "CON" or "SB". The file holds no preseason games.
- `gametime`: 24-hour, such as "13:00", Eastern time, wherever the game is played. It is empty only for 259 games of 1999.
- ⚠️ When the kickoff time isn't known yet, `gameday` and `gametime` hold a temporary time: all 16 games of week 18 of 2026 are on Sunday 2027-01-10 at 13:00. Nothing in the file marks it as temporary.
- A missing value is empty, never "NA". No value holds a comma.
- Source: https://github.com/nflverse/nfldata/blob/master/DATASETS.md, https://cloud.r-project.org/web/packages/nflreadr/vignettes/dictionary_schedules.html and `games.csv`.

Not used:

- `game_id`, `weekday`, `location`, `overtime`, `roof`, `surface`, `temp`, `wind`
- the scores and results
- the ids at other sites
- rest days and betting lines
- quarterbacks, coaches, referee and stadium

## When a week is complete

This is about the player stats, the snap counts and the plays below.

- Each file holds one season, so the file is already there before a week is complete. No field says that a week is complete.
- Look whether the file holds every game that the schedule has for that week. When one is missing, the data of that week can't be loaded yet.
- The player stats and the plays are updated after each group of games.
- The NFL corrects stats from Monday to Wednesday. Nflverse advises getting the data again in the night from Wednesday to Thursday.
- The snap counts are updated several times a day during the season. When a game is in them depends on Pro Football Reference, so there is no fixed time.
- ❌ Whether a game can be in a file with only part of its players.
- Source: https://nflreadr.nflverse.com/articles/nflverse_data_schedule.html. Verified 2026-12-23 in that page.

## Player stats (not used): `GET https://github.com/nflverse/nflverse-data/releases/download/stats_player/stats_player_week_<season>.csv`

They tell the stats of each player per week.

- Stats: passing, rushing, receiving, kicking, punting, defense, fumbles and fantasy points.
- Columns that tell which player and game: `player_id` (the `gsis_id` of the NFL), `player_name`, `position`, `season`, `week`, `season_type`, `game_id`, `team`, `opponent_team`. There is no Sleeper player id.
- `passing_40`, `rushing_40` and `receiving_40`: the number of plays of 40 yards or more. There is no such column for 50 yards; count those in the plays.
- There is no number of snaps, and nothing that tells whether a player was active.
- ⚠️ A player who was active but got no stat has no line, the same as a player who wasn't active. The snap counts tell them apart when the player was on the field.
- ❌ The first season.
- Source: https://nflreadr.nflverse.com/reference/load_player_stats.html, https://raw.githubusercontent.com/nflverse/nflreadr/main/R/load_stats.R, https://raw.githubusercontent.com/nflverse/nflfastR/master/R/calculate_stats.R and https://raw.githubusercontent.com/nflverse/dictionary/refs/heads/main/data-dict.yaml. Verified 2026-12-23 in those pages; the file itself was not opened.

## Snap counts (not used): `GET https://github.com/nflverse/nflverse-data/releases/download/snap_counts/snap_counts_<season>.csv`

They tell how many snaps each player had in a game, since 2012. The data comes from Pro Football Reference.

- Columns: `game_id`, `pfr_game_id`, `season`, `game_type`, `week`, `player`, `pfr_player_id`, `position`, `team`, `opponent`, `offense_snaps`, `offense_pct`, `defense_snaps`, `defense_pct`, `st_snaps`, `st_pct`. There is no Sleeper player id.
- ❌ Whether a player without snaps has a line.
- Source: https://nflreadr.nflverse.com/reference/load_snap_counts.html and https://raw.githubusercontent.com/nflverse/nflreadr/main/R/load_snap_counts.R. Verified 2026-12-23 in those pages; the file itself was not opened.

## Plays (not used): `GET https://github.com/nflverse/nflverse-data/releases/download/pbp/play_by_play_<season>.csv`

They tell what happened in each play, since 1999.

- Columns for counting the plays of 50 yards or more per player: `game_id`, `week`, `yards_gained`, `passer_player_id`, `rusher_player_id`, `receiver_player_id`.
- ❌ Whether `yards_gained` always equals the yards that the player stats count.
- Source: https://nflreadr.nflverse.com/reference/load_pbp.html, https://raw.githubusercontent.com/nflverse/nflreadr/main/R/load_pbp.R and https://raw.githubusercontent.com/nflverse/nflfastR/master/R/calculate_stats.R. Verified 2026-12-23 in those pages; the file itself was not opened.

## Linking players to Sleeper (not used)

- The table `ff_playerids` holds both `gsis_id` and `sleeper_id`, so it can link the players of the player stats to those of Sleeper. ❌ Its address, and whether it holds the `pfr_player_id` of the snap counts.
- The weekly rosters hold `gsis_id`, `sleeper_id` and a `status`, such as "ACT". ❌ Whether that is the status on the day of the game.
- Source: https://nflreadr.nflverse.com/reference/load_ff_playerids.html and https://nflreadr.nflverse.com/reference/load_rosters_weekly.html. Verified 2026-12-23 in those pages.
