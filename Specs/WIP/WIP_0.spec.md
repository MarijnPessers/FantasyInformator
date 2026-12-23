# The Sleeper calls

## Status

Every Sleeper call in `Specs/persistent/sleeper.spec.md` is written, in `FantasyInformator.Service.Sleeper/Services`. The players call already existed. New are:

| Call | Method | Gives |
|------|--------|-------|
| State | `NflService.GetStateAsync` | the current season and week |
| Schedule | `NflService.GetScheduleAsync` | the games of a season |
| Leagues of a user | `LeagueService.GetLeaguesOfUserAsync` | league instances with their league, season and league slots |
| One league | `LeagueService.GetLeagueAsync` | the same, for one league |
| User | `FantasyTeamService.GetUserAsync` | an owner |
| Users of a league | `FantasyTeamService.GetLeagueUsersAsync` | the owners in a league |
| Rosters of a league | `FantasyTeamService.GetRostersAsync` | fantasy teams with their rostered players |
| Matchups | `ScoringService.GetMatchupsAsync` | fantasy scores |
| Week stats | `PlayerService.GetWeekStatsAsync` | game appearances |

- Each method returns `ImportedData<T>`, or `null` when it failed.
- `GetRostersAsync` makes three calls: the users (for the team names), the league (for the slots) and the rosters.
- `GetWeekStatsAsync` makes two calls: the schedule (to know which team was home) and the week stats.
- The unofficial calls have their own address: the setting `Sleeper:UnofficialBaseUrl` in `appsettings.json`.
- The lists of a roster are empty when Sleeper sends `null`, which it does for `reserve` and `taxi`.
- Logic doesn't use the new methods yet.

## Decided by Marijn

- Players who were active but didn't play must be recorded as not having played. The week stats show them: they have `stats.gms_active` but no `stats.gp`.
- A player played when they took part in the NFL game, even with 0 points (`stats.gp`). OUT or benched by the NFL team all game: not played. The fantasy bench makes no difference.
- One Logic command imports one league's points for one week.
- The Sleeper service combines matchups and week stats.
- No game, such as a bye week: save nothing.
- Players on no fantasy team: later.

## Open items

1. Leave the points (`FantasyScore.Points`) empty for a player who was active but didn't play.
   - Sleeper sends 0 points for them, the same as for a player who played without scoring. `GetMatchupsAsync` now copies that 0.
   - Only the week stats tell who played: those players have `stats.gp`. `StatLine` doesn't read `stats` yet, so every player in the week stats now becomes a `GameAppearance`.
   - Players who weren't active also get 0 points. They have no `stats.gp` either, or aren't in the week stats at all.
2. The id of the previous league. Sleeper sends it with each league (`previous_league_id`), but `LeagueInstance` has no field for it, so it is dropped. The import call "Previous leagues" needs it to ask Sleeper for the season before. Still to decide: whether `LeagueInstance` gets a field for it.
3. Tests for the new methods: first the skeletons, then the tests.
4. `FantasyInformator.Service.Sleeper/README.md` still says that only the service interfaces exist, that the league users and rosters don't return application models yet, and that the points per player were never seen live.
5. The comment on `Services/Models/Matchup.cs` also says that `players_points` was never seen live. It was, on 2026-12-23.
