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

- This project knows only two kinds of models, so `.Map()` on a model or a tuple maps it to the other kind, such as `user.Map()`. Application models have no `.Map()`, because data only goes from Sleeper to the application. The `.Map()` methods are generated on build from the mappers.
- Exception: an input that maps to more than one model, such as a Sleeper league (`League`, `LeagueInstance`, `List<LeagueSlot>`), has only Map methods with `out`, because C# can't tell `Map()` methods apart by return type alone.
- A mapper that cannot read its input throws.
- A mapper throws when a value that an application model always needs is empty, such as the id of a player or the code of a slot. A value the application can do without, such as a team name, may stay empty.
- A starter's slot follows from its place in the roster positions list. Not verified.
- `GameMapper` sets the kickoff to midnight UTC of the game day, until nflverse gives the time.

Gaps: the NFL team name (Sleeper gives only the abbreviation) and the kickoff time of a game (see `FantasyInformator.Service.Nflverse`).
