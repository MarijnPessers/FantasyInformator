# Sleeper

What the Sleeper API gives and which parts we use. A fact without "Verified" is unverified; ❌ marks what is still unknown.

Source of every fact below, unless it says otherwise: the `<remarks>` of the methods of the Sleeper service interfaces (`FantasyInformator.Service.Sleeper/Services/Interfaces/`), moved here on 5 Dec 2026 when those comments were shortened.

Two calls are unofficial, so they can change or be blocked: the week stats and the NFL schedule.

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

Interface method: `ILeagueService.GetLeagueAsync`. It returns the same object as the leagues of a user, so the same fields are used and not used.

## NFL

### State: `GET https://api.sleeper.app/v1/state/nfl`

Interface method: `INflService.GetStateAsync`. It returns the current season and week.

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

Interface method: `IScoringService.GetMatchupsAsync`. It returns the points of all players of the league in that week, scored with the scoring of that league. The call returns one object per team.

Used for:

- `players_points`: `FantasyScore.Points`. Null means the player did not play, 0 means active without score. The map is assumed to cover only players on a roster of that league in that week; that is not verified.

Not used: `points` (team total), `custom_points`, `starters`, `starters_points`, `players`, `roster_id`, `matchup_id`.

## Fantasy teams

### User: `GET https://api.sleeper.app/v1/user/<username>`

Interface method: `IFantasyTeamService.GetUserAsync`. It returns the user with that username as an `Owner`.

Used for:

- `user_id`: `Owner.ExternalId`
- `display_name`: `Owner.Name`

Not used: `username` (it can change, so the user id is the key), `avatar`.

### Users of a league: `GET https://api.sleeper.app/v1/league/<league_id>/users`

Interface method: `IFantasyTeamService.GetLeagueUsersAsync`. It returns the users of the league, the owners of its teams.

Used for:

- `user_id`: `Owner.ExternalId`, and the match with `owner_id` of a roster
- `display_name`: `Owner.Name`
- `metadata.team_name`: `FantasyTeam.Name`

Not used: `username`, `avatar`, `is_owner` (commissioner), and any other key of `metadata`.

### Rosters of a league: `GET https://api.sleeper.app/v1/league/<league_id>/rosters`

Interface method: `IFantasyTeamService.GetRostersAsync`. It returns the rosters of all teams in the league, in one call.

Used for:

- `roster_id`: `FantasyTeam.ExternalId`
- `owner_id`: the owner of the `FantasyTeam`, kept as a plain value
- `players`: `RosteredPlayer.PlayerId`, kept as a plain value
- `starters`, `reserve`, `taxi`: `RosteredPlayer.SlotId`. A player in none of them is on the bench. A starter's slot follows from its place in the ordered `starters` list; that this order equals the order of `roster_positions` is not verified.

Not used:

- `league_id` (already known from the call)
- `settings`: `wins`, `losses`, `ties`, `fpts`, `fpts_against`, `fpts_decimal`, `fpts_against_decimal`, `waiver_position`, `waiver_budget_used`, `total_moves`
