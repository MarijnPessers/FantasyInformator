# FantasyInformator.Service.Nflverse

The project for everything that comes from Nflverse: public files on GitHub with data about NFL games. It exists because Sleeper gives only the day of a game, while Nflverse gives the kickoff time too.

For example, Nflverse has the game of the Kansas City Chiefs at the Los Angeles Rams on 3 December 2026, at 20:15 in New York. This project turns that into a `Game` with its kickoff in UTC, 4 December at 01:15, and with the team codes that Sleeper uses, `KC` and `LAR`.

It knows Domain and Shared. Just before it compiles, it runs Tool.MapGenerator, which writes its `.Map()` methods. Logic uses it.

[[_TOC_]]

## Settings

The setting is in the `Nflverse` section of `appsettings.json` in the App. It isn't in .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `BaseUrl` | The address that every call to Nflverse starts with. It must end in a slash. | The application doesn't start. |

## How to use it

### Registering

Call these two methods once, when the application starts. `AddLogicServices` in Logic already does that, so a project that uses Logic doesn't have to.

1. `AddNflverseOptions`, with the configuration of the application. It reads the setting.
2. `AddNflverseServices`. It registers the HTTP client for Nflverse.
