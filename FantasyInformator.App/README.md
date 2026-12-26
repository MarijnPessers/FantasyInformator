# FantasyInformator.App

The website of the application: the pages, menus and messages you see in the browser. It shows the data that State holds, and tells State what you want to do. For example, you click "CALL" on the Season page. The App asks State to import the season, shows a spinning football while that runs, and then shows the new time on the page. The App itself never gets, calculates or saves data.

This is the project you start to use the application.

The App knows Domain, Shared and State. No project uses it. Only the `dotnet ef` tool does, also when the Migrator runs it: it gets the database context from the App.

[[_TOC_]]

## Settings

The settings of the whole application are in `appsettings.json` of the App. `appsettings.example.json` shows what each value looks like. The settings that belong to a person or a PC are in .NET user secrets: see "Before the first run".

These settings belong to the App itself. None of them is in the user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `App:DisplayLevel` | The lowest severity a notice needs to show as a toast. A notice that is marked to show to the user always shows. The severities are under "Settings" in the [State README](../FantasyInformator.State/README.md#settings). | `Success` |
| `App:ToastDuration` | How long a toast shows, such as `00:00:15`. | 5 seconds |
| `Serilog` | From which level up something is logged, and where the log goes. | Nothing is logged. |
| `AllowedHosts` | The host names that may reach the application. `*` allows all. | All are allowed. |

The other sections are described in the README of the project that reads them:

| Section | Described in |
|---|---|
| `Database` | [Database README](../FantasyInformator.Database/README.md#settings) |
| `Nflverse` | [Service.Nflverse README](../FantasyInformator.Service.Nflverse/README.md#settings) |
| `Shared` | [Shared README](../FantasyInformator.Shared/README.md#settings) |
| `Sleeper` | [Service.Sleeper README](../FantasyInformator.Service.Sleeper/README.md#settings) |
| `StateLogging` | [State README](../FantasyInformator.State/README.md#settings) |

## How to use it

### Before the first run

1. Put these settings in the user secrets. Run `dotnet user-secrets set "<setting>" "<value>" --project FantasyInformator.App` in the solution folder for each one. Never put the real password in `appsettings.json`, because that file is in git.
   - `Database:ConnectionStringApp`
   - `Shared:SleeperUsername`
   - `Shared:LimitedCallDataFolder`
2. Download `tailwindcss-windows-x64.exe` from the [Tailwind releases](https://github.com/tailwindlabs/tailwindcss/releases), and put it in `FantasyInformator.App/.tailwind/<version>/`. The version is `TailwindVersion` in the project file, such as `v4.3.5`. The program isn't in git. Without it, the build fails when it has to make the styles again.
3. Let the firewall of the database allow your IP address: see "Firewall" in the [Database README](../FantasyInformator.Database/README.md#firewall).
4. Is the database still empty? Then create its tables with the [Migrator](../FantasyInformator.Migrator/README.md).

### Starting it

Start the App in Visual Studio, or run `dotnet run --project FantasyInformator.App` in the solution folder and open `http://localhost:5104`.

Both launch profiles start it in the environment `Development`. In another environment, the user secrets aren't read.
