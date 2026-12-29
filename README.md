# FantasyInformator

A personal application to manage multiple fantasy football teams on [Sleeper](https://sleeper.com). It runs locally on a PC and keeps its data in an Azure SQL database.

[[_TOC_]]

## What it can do

- Keep several fantasy teams (Sleeper leagues) side by side, per season.
- Import league and roster information from Sleeper only when you ask for it.
- Show each league's roster: which player sits in which slot, and which slots each player could fill.
- Keep what it imported separate from what is stored. You see what changed and decide what to save.
- Warn you when you leave with unsaved changes.

How the application works, page by page, is in the [user manual](UserManual.md).

## Projects

Every functionality is a separate project. A project's README holds its details.

| Project | Purpose |
|---------|---------|
| [FantasyInformator.App](FantasyInformator.App/README.md) | Blazor front end. It tells State what to change. |
| [FantasyInformator.State](FantasyInformator.State/README.md) | Holds the data the app shows, changes it and marks what changed. |
| [FantasyInformator.State.Analyzers](FantasyInformator.State.Analyzers/README.md) | Fails the build when states wait for each other in a cycle |
| [FantasyInformator.Logic](FantasyInformator.Logic/README.md) | Imports data from Sleeper and nflverse, reads and writes the database, and decides when to save. |
| [FantasyInformator.Domain](FantasyInformator.Domain/README.md) | The application models, known to every project |
| [FantasyInformator.Shared](FantasyInformator.Shared/README.md) | The application's own library of shared functionality, such as the notice board every project uses to tell about errors and progress, and the mappers |
| [FantasyInformator.Tool.MapGenerator](Tools/FantasyInformator.Tool.MapGenerator/README.md) | Console app that writes the `.Map()` extension methods for every model into a project, just before it compiles |
| [FantasyInformator.Service.Sleeper](FantasyInformator.Service.Sleeper/README.md) | Retrieval from Sleeper |
| [FantasyInformator.Service.Nflverse](FantasyInformator.Service.Nflverse/README.md) | Kickoff times from nflverse |
| [FantasyInformator.Database](FantasyInformator.Database/README.md) | Code-first database |
| [FantasyInformator.Migrator](FantasyInformator.Migrator/README.md) | Creates and applies the database migrations |
| [FantasyInformator.State.Tests](Tests/FantasyInformator.State.Tests/README.md) | Tests of State: its states, handlers, behaviors and extensions |
| [FantasyInformator.Tests](Tests/FantasyInformator.Tests/README.md) | Tests of chosen flows through State and Logic, with stand-ins for Sleeper and the database |

A project with its own models (Sleeper, Nflverse, Database) holds the mappers between those models and Domain, so no other project needs to know its models.

Each project except Domain has a test project with the same name plus `.Tests`. Domain holds only models and no logic, so it has no tests. `FantasyInformator.Tests` holds tests of chosen flows through State and Logic, with stand-ins for Sleeper and the database. The tests use MSTest and AutoFixture.

## How the projects connect

```mermaid
flowchart LR
    Domain ~~~ Shared
    App --> State --> Logic
    Logic --> Sleeper & Nflverse & Database
    Migrator --> Database
```

An arrow points from a project to a project it uses.

Domain and Shared stand apart: most projects use them, so their arrows are left out.

## Limited call

A limited call is a call to an external system that may only be made once per timeout. Sleeper allows the players call once a day, so its answer must not get lost. That is why the answer goes in a file first, and the file is only deleted after everything is saved in the database.

The import of all players is the example below. Every limited call works the same way. The numbers under a diagram are the numbers of its arrows. A letter behind a link, such as (D), is the letter of the part it goes to.

### The limited call register

State remembers two things about the calls:

- the last-call time of each call
- which limited calls have unsaved data: data that is in a file, but not in the database yet

The Sleeper service, Logic and Database need to know or change these, but they don't know State. They use the limited call register instead. It works like a counter: they ask it something or tell it something, and never see what is behind it.

- Ask: "When was the players call last made?" The register looks it up in the state and gives the time, or says that it isn't known.
- Tell: "The players call was made at 10:00", or "The players have unsaved data". The register changes the state, and the screen shows the change.

The register remembers nothing itself. Everything is in the state.

### The notice board

A notice is a message about something that happened, such as "The database isn't available". The part where it happens pins the notice on the notice board: the Sleeper service, Logic or Database. The notice board passes the notice on to State, so the part that pins it doesn't need to know State.

State keeps the notice and writes it to the log. The app shows it as a toast: a small message that disappears by itself.

Every notice has a severity. An import only uses these three:

- Warning: something didn't happen, or needs your attention. For example, the players call may not be made yet.
- Error: something failed, such as a save. You can go on using the app.
- Critical: the application is broken. It shows only the Error page, with the notice on it.

All severities, and which notices are logged, are in the State README: [severities](FantasyInformator.State/README.md#settings) and [logging](FantasyInformator.State/README.md#logging).

The tables under "What goes wrong" name the severity and the header of each notice, such as Warning "Limited call".

### The steps

- A. [State and Logic](#a-state-and-logic)
- B. [May the call be made?](#b-may-the-call-be-made)
- C. [Getting the data and keeping it safe](#c-getting-the-data-and-keeping-it-safe)
- D. [Saving the data](#d-saving-the-data)
- E. [Cleaning up](#e-cleaning-up)
- F. [Unsaved data from an earlier import](#f-unsaved-data-from-an-earlier-import)
- G. [Startup](#g-startup)

### A. State and Logic

State holds what the app shows, and asks Logic to do the import. Logic decides what happens in which order. It asks the Sleeper service and Database to do the work, and tells State only whether the import worked.

```mermaid
sequenceDiagram
    autonumber
    participant State
    participant Logic

    State->>Logic: Import all players
    Logic->>Logic: Get the players
    Logic->>Logic: Save the players
    Logic->>Logic: Clean up
    Logic-->>State: true or false
```

1. State asks Logic to import all players. If an import is already running, also in another browser tab, this one waits until that one ends.
2. Logic gets the players from the Sleeper service. The service first checks [whether the call may be made (B)](#b-may-the-call-be-made), and then [gets the data and keeps it safe (C)](#c-getting-the-data-and-keeping-it-safe).
3. Logic lets Database [save the players (D)](#d-saving-the-data).
4. Logic lets the Sleeper service [clean up (E)](#e-cleaning-up) the file, because the players are in the database now.
5. Logic tells State whether the import worked.

| Step | What happened | Logic gives |
|------|---------------|-------------|
| – | The players are saved and the file is deleted | `true` |
| 4 | The players are saved, but the file can't be deleted | `true` |
| 2 | Getting the players failed, or the call may not be made yet | `false`, without steps 3 and 4 |
| 3 | Saving the players failed | `false`, without step 4 |
| 2, 3 or 4 | An exception that nothing caught | Nothing: the import stops |

When something fails, the part where it happens pins a notice on the [notice board](#the-notice-board). State does nothing with `false`, because that notice already tells what went wrong. An import that fails, even with an exception that nothing caught, never blocks a later import.

### B. May the call be made?

The Sleeper service makes the calls to Sleeper. Around it is a wrapper: the limited call proxy. Logic asks the proxy, and the proxy asks the service. When the last-call time is missing, the proxy loads it and asks the service again. Logic doesn't notice that second try.

Database reads and writes the SQL database.

The last-call time is the time a call was last made. A limited call may only be made again after its timeout, which is one day for the players call. So the service checks whether the timeout has passed since the last-call time.

[Startup (G)](#g-startup) puts the saved times in the state, through the [limited call register](#the-limited-call-register). This diagram shows what happens when the time isn't there, such as at the very first import.

```mermaid
sequenceDiagram
    autonumber
    participant Logic
    participant Proxy as Limited call proxy
    participant Service as Sleeper service
    participant Register as Limited call register
    participant Database
    participant SQL as SQL database

    Logic->>Proxy: Get the players
    Proxy->>Service: Get the players
    Service->>Register: What is the last-call time?
    Register-->>Service: Not known
    Service-->>Proxy: LimitedCallException
    Proxy->>Database: Load the last-call time
    Database->>SQL: Read the last-call time
    SQL-->>Database: The time, or nothing
    Database->>Register: Set the last-call time
    Database-->>Proxy: true
    Proxy->>Service: Get the players again
```

1. Logic asks for the players. The question goes to the proxy.
2. The proxy passes the question on to the service. The service first looks for a file with [unsaved data (F)](#f-unsaved-data-from-an-earlier-import). Here there is none.
3. The service asks the limited call register when the players call was last made. The register looks in the state.
4. The state doesn't have the time, so the register doesn't know it. When it does know, steps 5 to 11 are skipped.
5. The service stops with a `LimitedCallException`, which holds the caller name of the players call.
6. The proxy catches it and asks Database to load the time.
7. Database looks up the time by the caller name.
8. The SQL database gives the time. When the call was never made there is none, and Database uses the time of one year ago.
9. Database gives the time to the register, which puts it in the state.
10. Database tells the proxy that it worked.
11. The proxy asks the service again. Now the service finds the time. When the timeout has passed, it makes the call.

| Step | What goes wrong | Notice | What happens then |
|------|-----------------|--------|-------------------|
| 4 or 11 | The timeout hasn't passed yet | Warning "Limited call", with the time left | Sleeper isn't called. The import stops. |
| 7 | The database gives an error | Critical "Database error" | Sleeper isn't called. The import stops. |
| 7 | The database takes too long | Warning "External call cancelled" | Sleeper isn't called. The import stops. |
| 11 | The time still isn't in the state | Critical "Uncaught exception" | Sleeper isn't called. The import stops. This only happens through a bug. |
| 2 | The service method has no `[LimitedCall]` | Critical "Limited call not marked" | Sleeper isn't called. The import stops. |

### C. Getting the data and keeping it safe

Sleeper is the external system that has the players. The file keeps its answer until the players are saved, and the limited call register lets the state remember that there is such a file.

```mermaid
sequenceDiagram
    autonumber
    participant Logic
    participant Service as Sleeper service
    participant Sleeper
    participant File
    participant Register as Limited call register

    Service->>Sleeper: Players call
    Sleeper-->>Service: Answer text
    Service->>File: Write the answer text and its time
    Service->>Register: The players have unsaved data
    Service->>Service: Turn the text into Sleeper players
    Service->>Service: Map them to players
    Service-->>Logic: Players, timestamp and caller name
```

1. The service calls Sleeper.
2. Sleeper answers with a text. The service remembers the time of the answer: the timestamp.
3. The service writes the text, exactly as received, and the timestamp to a file in the `LimitedCallDataFolder`. The caller name is the file name: `FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync.json`.
4. The service tells the limited call register that the players have unsaved data. The register puts that in the state.
5. The service reads the text into Sleeper players, which have the fields of Sleeper.
6. The service maps the Sleeper players to players, the application's own model.
7. The service gives Logic the players, the timestamp and the caller name. Database needs the last two to save the last-call time.

| Step | What goes wrong | Notice | What happens then |
|------|-----------------|--------|-------------------|
| 2 | Sleeper answers with an error, such as 500 | Error "External call failed" | The import goes on with an empty list. No player changes, but the last-call time is saved, so the next call must wait until the timeout has passed. |
| 1 | Sleeper can't be reached | Critical "Uncaught exception" | The import stops. There is no file. |
| 1 | Sleeper takes too long, or the import is cancelled during the call | Warning "External call cancelled" | The import stops. There is no file, and no last-call time is saved. |
| 3 | The file can't be written | Critical "Limited-call data not written" | The import stops. The Error page shows the data, so you can still copy it. |
| 5 or 6 | The text can't be read or mapped | Error "Data not mapped" | The import stops. The file stays. |

### D. Saving the data

Database finds out which players are new or changed, and writes them to the SQL database. The state gets the new last-call time, so the next import knows it.

```mermaid
sequenceDiagram
    autonumber
    participant Logic
    participant Register as Limited call register
    participant Database
    participant SQL as SQL database

    Logic->>Database: Save the players
    Database->>SQL: Read all stored players
    Database->>SQL: Read the Ids of the NFL teams
    Database->>Database: Find the new and changed players
    rect rgba(128, 128, 128, 0.2)
        Note over Register,SQL: All of this, or nothing
        Database->>SQL: Write the new and changed players
        Database->>SQL: Write the last-call time
        Database->>Register: Set the last-call time
        Database->>SQL: Commit
    end
    Database-->>Logic: true
```

1. Logic gives the players, the timestamp and the caller name to Database.
2. Database reads all players that are already stored.
3. Database reads the Ids of the tables that a player points to, such as the NFL teams: `"KC"` and its Id.
4. Database maps the players to database models and compares each one with the stored player that has the same external id. A new player is added, a changed one is updated, and one with the same values is skipped. No player is deleted.
5. Database writes the new and changed players.
6. Database writes the last-call time. That is the timestamp of the data, not the time of the save.
7. Database gives the same time to the limited call register, which puts it in the state.
8. Database commits. Only now is everything from steps 5 and 6 really stored.
9. Database tells Logic that the save worked.

| Step | What goes wrong | Notice | What happens then |
|------|-----------------|--------|-------------------|
| 2 or 3 | Reading gives a database error | Critical "Database error" | Nothing is saved. The file stays. |
| 2 or 3 | Reading takes too long | Warning "External call cancelled" | Nothing is saved. The file stays. |
| 4 | An NFL team isn't in the database | Error "Import", with the missing team | Nothing is saved. The file stays. |
| 5 or 6 | Writing the players or the last-call time fails | A notice about what failed, then Error "Import not saved" | Everything is undone. The file stays. |
| 7 | The last-call time can't be put in the state | Critical "Uncaught exception", then Error "Import not saved" | Everything is undone. The file stays. |
| 8 | The commit fails | Critical "Uncaught exception" | Nothing is saved. The file stays, but the state keeps the new last-call time. |

### E. Cleaning up

The players are in the database now, so the file isn't needed anymore. The Sleeper service made the file, so it deletes it too.

```mermaid
sequenceDiagram
    autonumber
    participant Logic
    participant Service as Sleeper service
    participant File
    participant Register as Limited call register

    Logic->>Service: Clean up
    Service->>File: Delete the file
    Service->>Register: The players have no unsaved data
```

1. Logic asks the service to clean up, with the caller name of the players call.
2. The service deletes the file with that caller name.
3. The service tells the limited call register that the players have no unsaved data anymore. The register changes that in the state.

| Step | What goes wrong | Notice | What happens then |
|------|-----------------|--------|-------------------|
| 2 | The file can't be deleted | Warning "Limited-call data not deleted" | The import still worked. The next import saves the same file again. |
| 2 | The file is already gone | Warning "Limited-call data already gone" | The import still worked. |

### F. Unsaved data from an earlier import

A file that is still there holds data that never reached the database. The next import saves that file and doesn't call Sleeper.

```mermaid
sequenceDiagram
    autonumber
    participant Logic
    participant Service as Sleeper service
    participant File
    participant Database

    Logic->>Service: Get the players
    Service->>File: Is there a file?
    File-->>Service: Answer text and its time
    Service->>Service: Turn the text into players
    Service-->>Logic: Players and the time of the file
    Logic->>Database: Save the players
    Database-->>Logic: true
    Logic->>Service: Delete the file
```

1. Logic asks the service for the players.
2. The service looks for the file of the players call before it checks the last-call time.
3. The service reads the file, and pins a Warning notice "Unsaved limited-call data" that tells how old the data is. It doesn't check whether the timeout has passed, because it doesn't call Sleeper.
4. The service reads and maps the text, the same way as a new answer.
5. The service gives Logic the players with the time in the file.
6. Logic gives the players to Database, which [saves them (D)](#d-saving-the-data) the same way as new ones. The last-call time becomes the time in the file. When the timeout has passed since then, the next import may call Sleeper right away.
7. Database tells Logic that the save worked.
8. Logic tells the service to delete the file.

| Step | What goes wrong | Notice | What happens then |
|------|-----------------|--------|-------------------|
| 3 | The file can't be read | Error "Limited-call data not read", with the text of the file | The import stops. Every import fails like this until you fix or remove the file. |
| 4 | The text can't be read or mapped | Error "Data not mapped" | The import stops. The file stays. |

### G. Startup

```mermaid
sequenceDiagram
    autonumber
    participant State
    participant Register as Limited call register
    participant Logic
    participant File
    participant Database
    participant SQL as SQL database

    State->>Logic: Wake the database
    Logic->>Database: Wake the database
    Database->>SQL: SELECT 1
    State->>Logic: Load the last-call times
    Logic->>Database: Load the last-call times
    Database->>SQL: Read the last-call times
    Database->>Register: Set each last-call time
    State->>Logic: Check for unsaved data
    Logic->>File: Which limited calls have a file?
    Logic->>Register: These calls have unsaved data
```

1. State asks Logic to wake the database, because the database pauses itself when nobody uses it.
2. Logic passes that on to Database.
3. Database sends the smallest possible question and waits for the answer.
4. Once the database is awake, State asks Logic to load the last-call times.
5. Logic passes that on to Database.
6. Database reads the last-call times of all API calls, limited or not.
7. Database gives each time to the limited call register, which puts it in the state. A call that is made per league, such as the call for the fantasy teams, has one time for each league.
8. State asks Logic to check for unsaved data.
9. For each limited call, Logic looks whether its file is there.
10. Logic tells the limited call register about each call with a file. The register puts that call in the state, and Logic pins a Warning notice "Unsaved limited-call data". Nothing is saved yet: that happens at the next import.

| Step | What goes wrong | Notice | What happens then |
|------|-----------------|--------|-------------------|
| 3 | The database doesn't wake up | Error "Database" | Startup stops. |
| 6 | Loading the last-call times gives a database error | Critical "Database error" | The check for unsaved data still runs. |
| 6 | Loading the last-call times takes too long | Warning "External call cancelled" | The check for unsaved data still runs. An import loads its own time. |
| 10 | The file of a limited call can't be read | Warning "Unsaved limited-call data", the same as for a good file | The call goes in the state without the time of its data. The next import [tells what is wrong with the file (F)](#f-unsaved-data-from-an-earlier-import). |

## Ordinary call

An ordinary call is a call to an external system that may be made at any time. Its answer can simply be asked again, so it doesn't go in a file. Its last-call time is saved too, but nothing checks it before the call.

The import of the season is the example below.

```mermaid
sequenceDiagram
    autonumber
    participant State
    participant Register as Limited call register
    participant Logic
    participant Service as Sleeper service
    participant Sleeper
    participant Database
    participant SQL as SQL database

    State->>Logic: Import the season
    Logic->>Service: Get the season
    Service->>Sleeper: Season call
    Sleeper-->>Service: Answer text
    Service-->>Logic: Season, timestamp and caller name
    Logic->>Database: Save the season
    Database->>SQL: Write season and last-call time
    Database->>Register: Set the last-call time
    Database-->>Logic: true
    Logic-->>State: true
```

1. State asks Logic to import the season. A second import of the season waits until the first one ends.
2. Logic asks the Sleeper service for the season.
3. The service calls Sleeper right away, also when the last call was just made.
4. Sleeper answers with a text that holds the current season and week.
5. The service turns the text into a season, and gives it to Logic with the time of the answer and the caller name.
6. Logic gives the season to Database.
7. Database writes the season and the last-call time together, in the same way as [the players (D)](#d-saving-the-data). A new season is added, and a stored season with another current week is updated.
8. Database gives the last-call time to the limited call register, which puts it in the state. This happens just before Database commits.
9. Database tells Logic that the save worked.
10. Logic tells State that the import worked. There is no file to delete.

| Step | What goes wrong | Notice | What happens then |
|------|-----------------|--------|-------------------|
| 4 | Sleeper answers with an error, such as 500 | Error "External call failed" | No season is saved, but the last-call time is. |
| 3 | Sleeper can't be reached | Critical "Uncaught exception" | The import stops. Nothing is saved. |
| 3 | Sleeper takes too long, or the import is cancelled during the call | Warning "External call cancelled" | The import stops. Nothing is saved. |
| 5 | The text can't be read or mapped | Error "Data not mapped" | The import stops. Nothing is saved. |
| 7 or 8 | The save fails | The same notices as for [the players (D)](#d-saving-the-data) | Everything is undone. The next import calls Sleeper again. |

## Logging

The App logs with Serilog to the console window, set in the `Serilog` section of `appsettings.json`. What is logged is in the [State README](FantasyInformator.State/README.md#logging).
