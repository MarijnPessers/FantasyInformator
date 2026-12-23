# Sleeper

What the Sleeper API gives and which parts we use. A fact without "Verified" is unverified; ❌ marks what is still unknown.

How each call works is documented on its interface method.

Never call the unofficial API (`https://api.sleeper.com`): Sleeper's terms of use forbid scripts without its written consent.

Two calls are unofficial, so they can change or be blocked: the week stats and the NFL schedule. The official API has no call that gives player stats or the NFL schedule. Verified 2026-12-23 in https://docs.sleeper.com.

Both calls and their address `https://api.sleeper.com` are named in a GitHub discussion of 2022-09-10: https://github.com/joeyagreco/sleeper/discussions/11. The week stats are also in https://sleeper-api-client.readthedocs.io/en/latest/endpoints/stats.html. https://docs.sleeper.com names neither the address nor the calls. Verified 2026-12-23 in those pages. ❌ How the writer of the discussion found the calls.

Sleeper's terms of use (last updated 2026-12-22, section 12) forbid getting data from its services with a script or other automated means without its written consent, and let it suspend the account. They don't name the unofficial calls. The official API is free for non-commercial use, and Sleeper's help page calls it the only way to get data. Verified 2026-12-23 in https://support.sleeper.com/en/articles/5486620-general-terms-of-use, https://docs.sleeper.com and https://support.sleeper.com/en/articles/4172600-can-i-export-my-data-from-my-league. ❌ The exact text of section 12: only parts of it were read.

The official API is read-only, so it can't change anything. Stay under 1000 calls per minute, or Sleeper may block the IP address. Verified 2026-12-23 in https://docs.sleeper.com.

## Players

### Players: `GET https://api.sleeper.app/v1/players/nfl`

Interface method: `IPlayerService.GetPlayersAsync`. It returns every NFL player, about 5 MB. Sleeper allows this call once a day at most (a limited call).

Used for:

- the key of the response (`player_id`): `Player.ExternalId`
- `first_name` and `last_name`: `Player.Name`
- `team`: `Player.CurrentNflTeamId`, through the `NflTeam` with that abbreviation as `ExternalId`
- `position` and `fantasy_positions`: `Position` (an unknown position is added) and `PlayerPosition`
- `injury_status`: `Player.InjuryStatus` (the statuses "IR", "PUP", "Out", "Questionable" and "Doubtful"; any other status or none gives `None`)

Not used:

- `hashtag`, `depth_chart_position`, `depth_chart_order`, `status`, `sport`, `number`
- `search_first_name`, `search_last_name`, `search_full_name`, `search_rank`
- `injury_start_date`, `practice_participation`
- `weight`, `height`, `age`, `college`, `birth_country`, `years_exp`
- the ids at other sites: `sportradar_id`, `fantasy_data_id`, `stats_id`, `espn_id`, `rotowire_id`, `rotoworld_id`, `yahoo_id`

### Week stats: `GET https://api.sleeper.com/stats/nfl/<season>/<week>`

Interface method: `IPlayerService.GetWeekStatsAsync`. It tells which players with one of the given positions played in which game in that week of that season. The query is `?season_type=regular&position[]=<position>`; `position[]` can be given more than once. Unofficial call.

Used for:

- `player_id` and `game_id`: `GameAppearance.PlayerId` and `GameAppearance.GameId`
- `team`: `GameAppearance.IsHome`, true when it is the home team of the game. It is the team of that game, so a traded player is handled.

Not used:

- `stats`, `status`, `date`, `category`, `last_modified`, `updated_at`
- `week`, `sport`, `season_type`, `season`, `opponent`, `week_shard`, `company`
- the whole `player` object (names, positions, team, injury fields, `years_exp`, `news_updated`, `metadata`)

## Leagues

### Leagues of a user: `GET https://api.sleeper.app/v1/user/<user_id>/leagues/nfl/<season>`

Interface method: `ILeagueService.GetLeaguesOfUserAsync`. It returns the leagues the user plays in during that season, as `LeagueInstance` objects, each with its `League`, a `Season` that holds only the year, and its league slots.

Used for:

- `league_id`: `LeagueInstance.ExternalId`
- `name`: `League.Name`
- `season`: the `Season` of `LeagueInstance`
- `previous_league_id`: links this `LeagueInstance` to the `League` of the previous season
- `roster_positions`, `settings.taxi_slots`, `settings.reserve_slots`: `LeagueSlot` (Lineup group) and its `Count`

Not used: `total_rosters`, `status`, `sport`, `season_type`, `draft_id`, `avatar`, `scoring_settings`, and every other key of `settings`.

### One league: `GET https://api.sleeper.app/v1/league/<league_id>`

Interface method: `ILeagueService.GetLeagueAsync`. It returns the same object as the leagues of a user, so the same fields are used and not used. For an unknown league the status is 404 (verified 2026-12-23).

## NFL

### State: `GET https://api.sleeper.app/v1/state/nfl`

Interface method: `INflService.GetStateAsync`. It returns the current season and week. When all games of a week have been played, the week is already the next one: on Wednesday 2026-12-23 it was 16, with every game of week 15 complete and the first game of week 16 on 2026-12-24. Verified 2026-12-23 in the live answers of this call and the schedule. ❌ At what moment it changes, and what it gives outside the regular season.

Used for:

- `season`: `Season.Year` of the current season. Kept in state, never saved.
- `week`: `Season.CurrentWeek`, the current week. Kept in state, never saved.

Not used: `season_type`, `season_start_date`, `previous_season`, `leg`, `league_season`, `league_create_season`, `display_week`.

### Schedule: `GET https://api.sleeper.com/schedule/nfl/regular/<season>`

Interface method: `INflService.GetScheduleAsync`. It returns the regular season games of that season. Unofficial call.

Used for:

- `game_id`: `Game.ExternalId`
- `week`: `Game.Week`
- `home` and `away`: `Game.HomeNflTeamId` and `Game.AwayNflTeamId`, and the `NflTeam.ExternalId` of a team that is not known yet. Only the abbreviation is given, so `NflTeam.Name` is not filled by Sleeper.
- `date`: the day of `Game.KickoffUtc`. The call gives only the day, no time.

Not used: `status`.

## Scoring

### Matchups: `GET https://api.sleeper.app/v1/league/<league_id>/matchups/<week>`

Interface method: `IScoringService.GetMatchupsAsync`. It returns the points of all players of the league in that week, scored with the scoring of that league. The call returns one object per team. For a week without matchups the answer is `[]`. Verified 2026-12-23 in live answers for the example league in the Sleeper documentation (`289646328504385536`).

Used for:

- `players_points`: `FantasyScore.Points`. There, empty means the player did not play. Sleeper sends 0 for that, the same as for a player who played without scoring, so this call does not tell them apart. In week 1 of 2018, 17 of the 22 players with 0 points had not played. The map covers exactly the players on the rosters of that league in that week. Verified 2026-12-23 in live answers for the example league in the Sleeper documentation (`289646328504385536`).

Not used: `points` (team total), `custom_points`, `starters`, `starters_points`, `players`, `roster_id`, `matchup_id`.

## Fantasy teams

### User: `GET https://api.sleeper.app/v1/user/<username>`

Interface method: `IFantasyTeamService.GetUserAsync`. It returns the user with that username as an `Owner`. For an unknown username the answer is `null`, with status 200 (verified 2026-12-23).

Used for:

- `user_id`: `Owner.ExternalId`
- `display_name`: `Owner.Name`

Not used: `username` (it can change, so the user id is the key), `avatar`.

### Users of a league: `GET https://api.sleeper.app/v1/league/<league_id>/users`

Interface method: `IFantasyTeamService.GetLeagueUsersAsync`. It returns the users of the league, the owners of its teams. There can be more users than teams, such as 14 users for 12 teams. Verified 2026-12-23 in live answers for the example league in the Sleeper documentation (`289646328504385536`).

Used for:

- `user_id`: `Owner.ExternalId`, and the match with `owner_id` of a roster
- `display_name`: `Owner.Name`
- `metadata.team_name`: `FantasyTeam.Name`

Not used: `username`, `avatar`, `is_owner` (commissioner), and any other key of `metadata`.

### Rosters of a league: `GET https://api.sleeper.app/v1/league/<league_id>/rosters`

Interface method: `IFantasyTeamService.GetRostersAsync`. It returns the rosters of all teams in the league, in one call. `reserve` and `taxi` are `null` when the team has no players there. Verified 2026-12-23 in live answers for the example league in the Sleeper documentation (`289646328504385536`).

Used for:

- `roster_id`: `FantasyTeam.ExternalId`
- `owner_id`: the owner of the `FantasyTeam`, kept as a plain value
- `players`: `RosteredPlayer.PlayerId`, kept as a plain value
- `starters`, `reserve`, `taxi`: `RosteredPlayer.SlotId`. A player in none of them is on the bench. A starter's slot follows from its place in the ordered `starters` list; that this order equals the order of `roster_positions` is not verified.

Not used:

- `league_id` (already known from the call)
- `settings`: `wins`, `losses`, `ties`, `fpts`, `fpts_against`, `fpts_decimal`, `fpts_against_decimal`, `waiver_position`, `waiver_budget_used`, `total_moves`
