# FantasyInformator.Service.Sleeper

The project that gets data from Sleeper, the site where the fantasy leagues are played: players, leagues, owners, fantasy teams, fantasy scores, and the current season and week. It turns each answer of Sleeper into the models of Domain. For example, Sleeper sends the first name, the last name and the team code `KC` of a player. This project makes one `Player` of that, with the full name and the NFL team. So no other project needs to know what the answers of Sleeper look like.

Service.Sleeper knows Domain and Shared, and runs Tool.MapGenerator just before it compiles. Logic uses it.

[[_TOC_]]

## Settings

The setting is in the `Sleeper` section of `appsettings.json`. This project has no settings in .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `BaseUrl` | The address that every call starts with: `https://api.sleeper.app/v1/`. It must end in a slash. Without that slash, every call leaves out `v1`. | The application doesn't start. |

## How to use it

### Services

Use a service when you need data from Sleeper:

| Service | Method | What you give | What you get |
|---------|--------|---------------|--------------|
| `IPlayerService` | `GetPlayersAsync` | Nothing | Every NFL player. See "The players". |
| `INflService` | `GetStateAsync` | Nothing | The current season, with its current week |
| `ILeagueService` | `GetLeaguesOfUserAsync` | A user id and a year | The leagues of that user in that season, each as a `LeagueInstance` with its `League`, season and league slots |
| `ILeagueService` | `GetLeagueAsync` | A league id | That one league, with the same parts |
| `IFantasyTeamService` | `GetUserAsync` | A Sleeper username | The `Owner` with that username |
| `IFantasyTeamService` | `GetLeagueUsersAsync` | A league id | The owners in that league |
| `IFantasyTeamService` | `GetRostersAsync` | A league id | All fantasy teams in that league, each with its rostered players and their slots |
| `IScoringService` | `GetMatchupsAsync` | A league id and a week | The fantasy score of each player on a roster of that league in that week |

A user id is the `ExternalId` of an `Owner`. A league id is the `ExternalId` of a `LeagueInstance`.

1. Add the interface of the service to the constructor of your class, such as `INflService`.
2. Call its method, with your cancellation token.
3. Check what it gives back:
   - `null`: the call failed. The notice about it is already pinned.
   - An `ImportedData<T>`: the models are in `Data`, with the time of the answer, the caller name and the league id. The league id is empty when it isn't part of the call, such as for `GetUserAsync`. The list is empty when Sleeper has nothing, such as for an unknown username, and also when Sleeper answers with an error code, such as 404. Only an error code pins a notice.
4. Add what the call doesn't give before you save: the league instance of a fantasy team, and the league instance and the game of a fantasy score.

A model from Sleeper isn't filled like a model from the database: see "Models that point to each other" in the [Domain README](../FantasyInformator.Domain/README.md#models-that-point-to-each-other).

### The players

Sleeper allows the players call once a day, so it is a limited call.

1. Call `GetPlayersAsync`. When the last call was less than a day ago, you get `null` and a Warning notice with the time left.
2. Save the players.
3. Call `CleanUpLimitedCallData` with the caller name in the imported data. Until you do, every next `GetPlayersAsync` gives the same players again, without calling Sleeper.

### Registering

Call `AddSleeperOptions` and `AddSleeperServices` once, when the application starts. `AddLogicServices` in Logic already calls both, so a project that uses Logic doesn't have to.
