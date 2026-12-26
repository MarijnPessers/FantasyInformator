# FantasyInformator.Service.Nflverse

Read `solution.spec.md` too. It holds the rules that count for every project.

Read `FantasyInformator.Service.Nflverse/README.md` too. It holds the setting, which projects this project knows and which use it, and how to register it. This spec only adds to it.

[[_TOC_]]

## What it does

It maps a game from Nflverse to a `Game`, and registers the HTTP client for Nflverse. The application uses neither yet: only tests map a game or make the client. What the files of Nflverse hold is in `nflverse.spec.md`.

| Part | What it does |
|------|--------------|
| `Extensions/NflverseServiceCollectionExtensions` | `AddNflverseOptions` and `AddNflverseServices`: see "Registering". |
| `Settings/NflverseSettings` | Holds the setting `BaseUrl` and the name of its section, `Nflverse`. |
| `Services/NflverseHttpClient` | Holds the name of the HTTP client, `Nflverse`. |
| `Services/Models/Game` | The external model: one line of `games.csv`, with only the columns we use. |
| `Mappers/GameMapper` | Maps the external `Game` to the model `Game`: see "Mapping a game". |
| `Mappers/Support/TeamCodes` | Gives the Sleeper code of a team code from Nflverse. It is public, but only `GameMapper` uses it. |
| `Mappers/Support/NflverseMapper` | The base class of every mapper here. It derives from `OneWayMapper` in Shared and makes the `NflverseMapContext`. |
| `Mappers/Support/NflverseMapContext` | Says that no property is a navigation property, so each mapper fills them itself. |
| `Mappers/Support/NflverseMapLookup` | Lists every mapper, one property per mapper. |
| `Generated` | The `.Map()` methods: see "The Map methods". |

## How it works

This project catches no exception and pins no notice. Every error below throws on.

### Registering

1. `AddNflverseOptions` reads the `Nflverse` section into `NflverseSettings`. The application checks at startup that `BaseUrl` is there, and nothing else about it.
2. `AddNflverseServices` registers an HTTP client with the name in `NflverseHttpClient.Name`. The client gets `BaseUrl` as its base address when it is made.

- `BaseUrl` isn't a full address, such as one without `https://`: an `ArgumentException` when the client is made, not at startup.
- `BaseUrl` doesn't end in a slash: .NET leaves out its last part, such as `data` in `.../nfldata/master/data`, so the call goes to a wrong address.
- The client gets no timeout here, so it has the 100 seconds that .NET gives every HTTP client.

### Mapping a game

`GameMapper` works in this order:

1. It checks the home team and then the away team. An empty team code: an `ArgumentException`.
2. It puts `Gameday` and `Gametime` together, reads them as Eastern time (`America/New_York`) and turns them into UTC for `KickoffUtc`. That includes daylight saving time: 20:20 on 4 September 2025 becomes 00:20 UTC the next day, and 13:00 on 7 December 2025 becomes 18:00 UTC. A time that the clock skips when daylight saving time starts, such as 2:30 on 9 March 2025: an `ArgumentException`.
3. It makes an `NflTeam` for the home team and one for the away team, with only the `ExternalId`. `TeamCodes` gives that code: `LA` becomes `LAR`, and every other code stays the same. An unknown code gives no error.
4. It copies `Week`.

- It leaves `ExternalId`, `Season` and `GameAppearances` of the `Game` empty.
- Nothing reads `Season` and `GameType` of the external model.
- It checks only the team codes. A game without a week gets week 0, and one without a day gets a kickoff in the year 1.

How every mapper runs is under "Mappers" in `shared.spec.md`. What happens with an error of a mapper is under "Mapping errors" there.

### The Map methods

Tool.MapGenerator reads `NflverseMapLookup` just before this project compiles, and writes the files in `Generated`. How a project runs it is in the README of Tool.MapGenerator.

`GameMapExtensions` has four methods for the external `Game`: for one game and for a list, each with the result given back or through `out`. They are internal, so no other project sees them.

## Design choices

- The external models and the mappers stay inside this project. Why: no other project needs to know what the answers of Nflverse look like.
- Mapping goes one way, from an external model to a model. Why: data only goes from Nflverse to the application, never back.
- No field of an external model is required; each has a default, such as an empty text. Why: Nflverse decides what its file holds. With a required field, one missing value would make reading the whole file fail.
- `GameMapper` checks the team codes itself. Why: the fields aren't required, but a `Game` always needs both teams.
- The name of the HTTP client is in one place, `NflverseHttpClient`. Why: the registration and every service then use the same name.

## Rules

- Derive every mapper from `NflverseMapper` and add it to `NflverseMapLookup`. Without that, it gets no `.Map()`.
- A model that needs more than one external model gets a tuple as input.
- Fill the navigation properties in the mapper itself, with only their unique key.
- Never make a field of an external model required. Check in the mapper what the model always needs, and throw an `ArgumentException` when it is missing.
- Add a team code to `TeamCodes` when Nflverse writes it differently from Sleeper.
- Register each service by an interface of this project. Why: only then does Logic put a `LimitedCallProxy` around it, so limited calls work here the same way as for Sleeper.
- For `LimitedCallException`, follow "Rules" in `shared.spec.md`.

## Questions for Marijn

Remove a question when it is answered, and put the answer in the part where it belongs.

1. ❓ Must the 100-second timeout of the HTTP client be turned off? `project-specific.spec.md` says it is, but neither this project nor Service.Sleeper does that.
2. ❓ What must `ExternalId` of a `Game` hold? `GameMapper` leaves it empty, while the table allows each value only once. So two games can't both be saved.
3. ❓ Must `GameMapper` also throw when the day or the week is missing? Now such a game gets a kickoff in the year 1, or week 0.
4. ❓ Why does an unknown team code stay the same, without an error?
5. ❓ Is there a reason that `TeamCodes` is public? Only `GameMapper` uses it, and the mappers around it are internal.
