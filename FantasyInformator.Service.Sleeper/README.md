# FantasyInformator.Service.Sleeper

Retrieval from Sleeper. It has its own models for what Sleeper returns and mappers one way to the application models. Only the service interfaces exist so far.

- References `FantasyInformator.Domain`.
- The username comes from the user secrets (required).
- Nothing is called unless a button is pressed. Before the first call of a session, the NFL state call gives the season and week. They are kept in state and never saved.
- The leagues update calls only the user-leagues endpoint. The players update calls the rosters endpoint once, which gives player ids only. Owners come from the league-users endpoint.
- The players list is imported only when needed and locked for a while after an import.
- If a call fails, the rest of the application keeps working.

[[_TOC_]]

## Sleeper endpoints

Official, public, no token. Stay under the call limit per minute. The players call returns a large answer, so it is imported rarely. The per-player points in the matchups call are not in the docs and not yet seen live.

The schedule and weekly stats calls are unofficial, so they can change or be blocked.

## Services

| Service | Calls |
|---------|-------|
| League service | leagues of a user, league |
| Fantasy team service | user, league users, rosters |
| Player service | players, weekly stats |
| NFL service | state, schedule |
| Scoring service | matchups of a week |

A service takes and returns only application models. The Sleeper models hold only the fields that are used and stay inside this project; the service maps them before it returns. Some names equal an application model, so a mapper needs a namespace alias.

No field of a Sleeper model is required; each gets a default instead, such as an empty text. Sleeper decides what it sends, and a field that must be there would make reading the whole answer fail when Sleeper leaves it out. The check happens in the mapper instead (see below).

Not yet changed to return application models: the league users and the rosters.

## Mappers

- A mapper copies one way, from a Sleeper model into an application model, and only writes `CreateCopy`. It derives from `SleeperMapper<TInput, TModel>`, which derives from `OneWayMapper<TInput, TModel>` in Shared.
- When a model needs more than one Sleeper model, the input is a tuple: `FantasyTeamMapper` copies a `(Roster, LeagueUser?)` into a `FantasyTeam`.
- A mapper can make a list: `LeagueSlotsMapper` copies a league into a `List<LeagueSlot>`.
- `SleeperMapLookup` lists every mapper with its input and the model it makes. Before each build, the map generator reads it and writes the `.Map()` methods into `Generated` (see the [MapGenerator README](../Tools/FantasyInformator.Tool.MapGenerator/README.md)).
- Code calls `user.Map()` or `(roster, leagueUser).Map()`. An input with more than one model only gets Map methods with `out`: a Sleeper player becomes a `Player` with `sleeperPlayer.Map(out Player player)`, and its positions with `sleeperPlayer.Map(out List<PlayerPosition> playerPositions)`.
- A link to another record is a stub that holds only its key. A later step swaps it for the real record.
- A mapper does not set the id, the state or the update time.
- A model imported from a service has the state New, because it is not in the database yet.
- A mapper that cannot read its input throws.
- A mapper throws when a value that an application model always needs is empty, such as the id of a player or the code of a slot. A value the application can do without, such as a team name, may stay empty.
- A starter's slot follows from its place in the roster positions list. Not verified.
- `GameMapper` sets the kickoff to midnight UTC of the game day, until nflverse gives the time.

Gaps: the NFL team name (Sleeper gives only the abbreviation) and the kickoff time of a game (see `FantasyInformator.Service.Nflverse`).
