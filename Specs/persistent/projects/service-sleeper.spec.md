# FantasyInformator.Service.Sleeper

Read `solution.spec.md` too. It holds the rules that count for every project.

Read `FantasyInformator.Service.Sleeper/README.md` too. It holds the setting, which projects Service.Sleeper knows and which use it, what each method gets, and how to call a service. This spec only adds to it.

[[_TOC_]]

## What it does

It makes the calls to the Sleeper API and maps the answers to models. The address of each call, the fields we use and what is known about the answers are in `sleeper.spec.md`.

| Part | What it does |
|------|--------------|
| `Services/PlayerService`, `NflService`, `LeagueService`, `FantasyTeamService`, `ScoringService` | The services, each with its interface in the same file. See "A call". |
| `Services/Models` | The external models: one class per object in an answer, with only the fields we use. |
| `Services/SleeperJson` | Turns the answer text into external models. |
| `Services/SleeperHttpClient` | The name of the HTTP client, `SleeperApi`. |
| `Mappers` | One mapper per model or list of models. See "Mappers". |
| `Mappers/Support/SleeperMapper`, `SleeperMapContext` | The base class of every mapper, and the context it makes. The context fills no navigation properties. |
| `Mappers/Support/SleeperMapLookup` | Lists every mapper. Tool.MapGenerator writes the `.Map()` methods from it. |
| `Mappers/Support/InjuryStatuses`, `SlotCodes` | Sleeper's texts for the injury statuses, and its codes for the bench, IR and taxi. |
| `Generated` | The `.Map()` methods. They are written again before each compile, so never change them by hand. |
| `Settings/SleeperSettings` | The setting in the README. |
| `Extensions/SleeperHttpClientFactoryExtensions` | `GetSleeperTextAsync` makes a call and gives back the answer text. `GetSleeperLeagueTextAsync` does that for one league; `LeagueService` and `FantasyTeamService` both use it. |
| `Extensions/SleeperServiceCollectionExtensions` | See "Registering". |

Logic calls only `GetPlayersAsync`, `CleanUpLimitedCallData` and `GetStateAsync`. No project calls `LeagueService`, `FantasyTeamService` and `ScoringService` yet. Only tests use `PlayerPositionsMapper`, so an imported player has no positions. Only tests use the methods without a cancellation token.

## How it works

### A call

Each method gives three methods of its own to `GetDataAsync` in Shared. The steps around them, and the notices, are under "External data" in `shared.spec.md`.

1. `GetSleeperTextAsync` makes the call. This project sets no timeout, so .NET stops the call after its default of 100 seconds: a Warning notice, and `null`.
2. `SleeperJson` turns the answer text into external models. It reads a name such as `first_name` into `FirstName`.
   - `ConvertToExternalModels` is for an answer with a list, `ConvertToExternalModel` for an answer with one object. That one object becomes a list of one.
   - An answer that is only the word `null` becomes an empty list, without a notice. Sleeper answers that for an unknown username.
   - A field that is missing keeps its default, such as an empty text or 0.
   - An answer that can't be read: an Error notice, and `null`.
3. The mappers turn the external models into models. What can go wrong there is under "Errors in a mapper".

Only `GetUserAsync` makes its input safe for a web address. The ids go into the address of the other calls as they are.

### The players call

`PlayerService` derives from `LimitedCallService`, the other services from `ExternalDataService`. `GetPlayersAsync` is the only limited call: once a day, set in its `[LimitedCall]`. Its steps and notices are under "Limited calls" in `shared.spec.md`.

The answer isn't a list, but one object with the player id as the name of each field. So `PlayerService` reads it itself and makes a tuple of each player id and its player.

### Leagues

One Sleeper league becomes three things, each with its own mapper: a `League`, a `LeagueInstance` and a list of `LeagueSlot`s. `MapLeagueInstance` in `LeagueService` then puts them together in a new `LeagueInstance`.

`LeagueSlotsMapper` counts how often each code is in `roster_positions`, such as 2 times `RB`. It adds `IR` and `TAX` with the numbers in the settings of the league, only when they are above 0.

An unknown league gets a 404 from Sleeper: an Error notice, and an empty list.

### Fantasy teams

A roster holds no team name and no slots. So `GetRostersAsync` makes three calls, one after the other:

1. The users of the league, for the team names. It fails: stops with `null`.
2. The league, for its `roster_positions`. It fails: stops with `null`.
3. The league has no users, or there is no league: stops with an empty list, without the third call.
4. The rosters. It fails: `null`.

Then it makes a `FantasyTeam` of each roster:

1. It finds the league user whose `user_id` is the `owner_id` of the roster.
2. `FantasyTeamMapper` copies the roster id, the team name and the owner. No league user, or one without a team name: the name stays empty. No `owner_id`: the team has no owner.
3. `RosteredPlayersMapper` makes the rostered players with their slot.
4. `MapFantasyTeams` puts them together in a new `FantasyTeam`.

The notices of all three calls have the caller name of `GetRostersAsync`. The imported data has the time of the last call it made.

`RosteredPlayersMapper` finds the slot of a player in this order:

1. The player is in `starters`: the code at the same place in `roster_positions`, without the `BN` codes. For example, the second starter gets the second code. `sleeper.spec.md` says that this isn't verified.
2. In `reserve`: `IR`.
3. In `taxi`: `TAX`.
4. Otherwise: `BN`.

### Fantasy scores

`FantasyScoresMapper` makes a list of fantasy scores per matchup, so per fantasy team. `ScoringService` makes one list of those. Each fantasy score holds its points and a `GameAppearance` with only the player.

### Mappers

Every mapper copies one way, from an external model to a model. How a one-way mapper works is under "Mappers" in `shared.spec.md`. The navigation properties it makes hold only their unique key, such as an `NflTeam` with only its `ExternalId`.

| Mapper | From | To | Throws when this is empty |
|--------|------|----|---------------------------|
| `PlayerMapper` | A player id and a `Player` | `Player` | The player id, or the team code. No team code at all (`null`) is fine: a player without an NFL team. |
| `PlayerPositionsMapper` | `Player` | List of `PlayerPosition`, each position once | A position code |
| `SeasonMapper` | `State` | `Season` with its current week | See "Errors in a mapper" |
| `LeagueMapper` | `League` | `League` | The league id or the name |
| `LeagueInstanceMapper` | `League` | `LeagueInstance` with a `Season` that holds only its year | The league id. For the season, see "Errors in a mapper". |
| `LeagueSlotsMapper` | `League` | List of `LeagueSlot` | A slot code |
| `OwnerFromUserMapper` | `User` | `Owner` | The user id |
| `OwnerFromLeagueUserMapper` | `LeagueUser` | `Owner` | The user id |
| `FantasyTeamMapper` | A `Roster` and its `LeagueUser`, if any | `FantasyTeam` | The owner id. No owner id at all (`null`) is fine. |
| `RosteredPlayersMapper` | A `Roster` and the `roster_positions` | List of `RosteredPlayer` | A player id or a slot code |
| `FantasyScoresMapper` | `Matchup` | List of `FantasyScore` | A player id |

Three mappers have a Sleeper league as input, so its `.Map()` methods give the model through `out`. The README of Tool.MapGenerator says why.

An injury status that `InjuryStatuses` doesn't know becomes `None`, without a notice. Capitals make no difference.

A value the application can do without, such as a team name or the name of an owner, may stay empty.

### Errors in a mapper

One wrong object makes the whole call fail. For example, one player with an empty id: no players at all.

| What Sleeper sends | What happens |
|--------------------|--------------|
| An empty value that the table under "Mappers" names, or `null` for a season | `ArgumentException`: an Error notice, and `null` |
| More starters than starting slots | `ArgumentOutOfRangeException`: an Error notice, and `null` |
| A season that isn't a number, or an answer without the season field | `FormatException`: throws on, without a notice |
| `null` for `settings` or `roster_positions` of a league, for `metadata` of a league user when its roster is mapped, or for `players_points` of a matchup | `NullReferenceException`: throws on, without a notice |

`null` for a list of a `Roster` is fine: the list becomes empty. Sleeper sends that for `reserve` and `taxi`.

### Registering

- `AddSleeperOptions` reads the setting and checks it when the application starts.
- `AddSleeperServices` registers the HTTP client with the `BaseUrl` as its address, and each service by its interface, once per user session.

`PlayerService` also needs `ILimitedCallRegister` and `ILimitedCallDataFile`, and every service needs `INoticeBoard`. State registers the register and the notice board, Shared the data file.

Logic puts a `LimitedCallProxy` around each service: see "The two proxies" in `logic.spec.md`.

### Adding a call

1. Write a class in `Services/Models` for each new object in the answer.
2. Write a mapper that derives from `SleeperMapper`, and add it to `SleeperMapLookup`.
3. Add the method to the interface and the class of a service. In the interface, add the same method without a cancellation token, which calls the other one.
4. Register a new service in `AddSleeperServices`.
5. Add the call to `ImportCalls` in the App, with its caller name written out by hand.

The caller name holds the name of the service and of the method. So when one of them gets another name, change it in `ImportCalls` too. The last-call time and the data file that were saved under the old name are no longer found.

## Design choices

- The external models and the mappers stay inside this project. Why: no other project needs to know what the answers of Sleeper look like.
- No field of an external model is required; the mapper checks the values that a model always needs. Why: Sleeper decides what it sends, and one missing required field would make reading the whole answer fail.
- Models have no `.Map()` to an external model. Why: data only goes from Sleeper to the application.
- The player id is part of the input of `PlayerMapper`. Why: Sleeper gives it as the name of the field that holds the player, not as a field of the player.
- The `BaseUrl` is checked when the application starts. Why: a missing address then stops the start, not the first call.
- The name of the HTTP client is in `SleeperHttpClient`. Why: the registering and every call must use the same name.

The design choices about limited calls are in `shared.spec.md`.

## Rules

- A service gives back only models of Domain, never an external model.
- Put only fields that we use in an external model, and give each one a default. Never make one `required`.
- When a value that a model always needs is empty, throw an `ArgumentException` in the mapper. Why: Shared makes a notice only of an `ArgumentException` or a `MappingException`.
- A new field on `LeagueInstance` or `FantasyTeam` goes in its mapper, and also in `MapLeagueInstance` or `MapFantasyTeams`. Why: those make a new object and copy each field again, so a forgotten field stays empty without an error.
- Register each service by an interface of this project. Why: Logic puts a `LimitedCallProxy` only around those.
- For a limited call, follow "Rules" in `shared.spec.md`.

## Questions for Marijn

Remove a question when its answer is in this file.

- ❓ Why does `GetRostersAsync` also fetch the league and its users each time, instead of getting them from the caller? The answer belongs under "Design choices".
- ❓ When Sleeper sends a season that isn't a number, the `FormatException` throws on without a notice. Is that intended? See "Errors in a mapper".
