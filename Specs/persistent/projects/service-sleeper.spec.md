# FantasyInformator.Service.Sleeper

What this project does and how it works, so the code needs no analysis. Only the lines under "Rules" are rules.

`explanations/service-sleeper.spec.md` holds explanations of this code that worked for Marijn. Skip it, unless Marijn asks for an explanation; then read `explanations/general.spec.md` first.

[[_TOC_]]

## What it does

It gets data from the Sleeper API and maps it to models. Each method returns `ImportedData<T>`: the list of models, the time of the answer and the caller name. It returns `null` when it failed; a notice has then been pinned.

| Service | Method | Path | Models |
|---------|--------|------|--------|
| `PlayerService` | `GetPlayersAsync` | `players/nfl` | `Player` |
| `NflService` | `GetStateAsync` | `state/nfl` | `Season` |
| `LeagueService` | `GetLeaguesOfUserAsync` | `user/<user ID>/leagues/nfl/<season>` | `LeagueInstance` |
| `LeagueService` | `GetLeagueAsync` | `league/<league ID>` | `LeagueInstance` |
| `FantasyTeamService` | `GetUserAsync` | `user/<username>` | `Owner` |
| `FantasyTeamService` | `GetLeagueUsersAsync` | `league/<league ID>/users` | `Owner` |
| `FantasyTeamService` | `GetRostersAsync` | `league/<league ID>/users`, `league/<league ID>`, `league/<league ID>/rosters` | `FantasyTeam` |
| `ScoringService` | `GetMatchupsAsync` | `league/<league ID>/matchups/<week>` | `FantasyScore` |

Logic uses only `PlayerService` and `NflService` so far.

## How it works

Each method hands three methods to `GetDataAsync` in Shared: one gets the answer text, one turns that text into Sleeper models, one maps those to models.

- An answer that isn't 200: an Error notice, and an empty list.
- A timeout or cancel: a Warning notice, and `null`.
- Text that can't be read or mapped: an Error notice, and `null`.

`PlayerService` derives from `LimitedCallService`, the others from `ExternalDataService`. `GetPlayersAsync` is the only limited call: once a day, set in its `[LimitedCall]`. It goes like this:

1. A data file from an earlier call that was never saved exists: use that file and don't call Sleeper.
2. Otherwise, the last-call time isn't known: throw `LimitedCallException`. Logic's `LimitedCallProxy` has the time loaded and calls again.
3. The last call was less than a day ago: a Warning notice, and `null`.
4. Otherwise: call Sleeper, and write the answer to the data file before reading or mapping it.
5. After Logic has saved the players, it calls `CleanUpLimitedCallData`, which deletes the file.

## Design choices

- Knows: Domain, Shared, and Tool.MapGenerator, which runs before compiling.
- Used by: Logic.
- Its own models and mappers stay inside this project. Why: no other project needs to know what Sleeper's answers look like.
- `[LimitedCall]` on the method is the only place where a limited call is declared. Why: the caller name, the timeout and the file name all follow from it.
- The answer of a limited call is written to a file before it is read or mapped. Why: the mapping may be what fails, and the call can't be made again that day.
- A service throws `LimitedCallException` instead of loading the last-call time itself. Why: this project can't reach the Database project.

## Rules

- Logic wraps each service in `LimitedCallProxy`. It handles `LimitedCallException`, so never catch that here.
- Register each service by an interface of this project, or it isn't wrapped.
