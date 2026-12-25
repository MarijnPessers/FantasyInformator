# FantasyInformator.Database

The code-first database. It has its own database models and hand-written mappers to the application models. The tables match the diagram in the [Models README](../FantasyInformator.Domain/README.md).

- References `FantasyInformator.Domain`. Uses Entity Framework Core.
- Target: Azure SQL Database.
- The connection strings and the limited-call data folder (`LimitedCallDataFolder`) are in .NET user secrets. One connection string is for the user that reads and writes while the application runs (required), the other for the user that changes tables (migrations only). This one can be copied and used by migration software.

## Settings

The settings are in the `Database` section. The connection strings and the limited-call data folder belong to a person or PC, so they are in .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `ConnectionStringApp` | The connection string of the user that reads and writes while the application runs. | Required |
| `ConnectionStringEF` | The connection string of the user that changes tables, for migrations only. See "EF commands". | Empty |
| `LimitedCallDataFolder` | The folder where limited-call data is written as a JSON file. See "Saving" and "Handling limited-call data". | Empty |
| `WakeUpTimeout` | How long the database gets to answer the wake-up call. See "Wake-up call". | 2 minutes |

[[_TOC_]]

## Firewall

The Azure SQL server firewall must allow the PC's public IP address. Add it again when it changes.

## Wake-up call

The Azure SQL database pauses itself when nobody uses it, so the first call after a pause can take a long time.

At startup the app wakes the database once. An error, or no answer within `WakeUpTimeout` (2 minutes, in the `Database` section), means the database is unavailable.

## Timeouts, cancels and database errors

Every database call runs through `ExternalCallHandler` from Shared: the public method hands a local function to `ExternalCallHandler.GetAsync` or `ExternalCallHandler.RunCommandAsync` and gives `this`. A timeout or cancel then pins a Warning notice, a database error (`DbException`) a Critical notice, and both give back `null` or `false`. `LastApiCallService.LoadLastCallTimeAsync` does it this way, and so do `GetAll` and `SaveAll` of the Shared base classes. See "External call handler" in the [Shared README](../FantasyInformator.Shared/README.md).

## Models and mappers

- The database models are currently a copy of every application model, with the same folders and fields. The one difference: they have no state, and every model holds two dates, `CreatedUtc` and `UpdatedUtc`. The dates are for database administration only and are not mapped to the application models.
- This project knows only two kinds of models, so `.Map()` on a model or a tuple maps it to the other kind, such as `player.Map()`. The `.Map()` methods are generated on build from the mappers.
- A model read from the database has the state Unchanged, because it matches the database.

## Tables

The settings of the tables are in the `Schema` folder: one `<Group>Schema` class per group, `ColumnSizes` in `Definitions` and the seed data in `Seeds`. They are not models, but they define how the models behave in the database. The `FantasyInformatorDbContext` stays in the `Context` folder.

The diagram is a copy of `models.drawio.svg` in the Models project, without the read-only values (such as `IsIrEligible`), because the database does not store them.

![Models](models.drawio.svg?t=20261225011702)

The colour of a table tells where its data comes from. The "Source legend" in the diagram shows the same colours:

- **Light turquoise:** Sleeper.
- **Light red:** Nflverse.
- **Light blue:** seeds, the data that a migration puts in the database, such as the NFL teams.
- **White:** the application itself, such as the player season stats it works out.

About the tables:

- `ExternalId` is unique where a model has one, and so are the pairs that must not repeat (for example a player on a roster).
- The owner of a fantasy team and the player of a roster have no foreign key, because they can point to something not known. The columns are indexed. The owner column is optional, because a team can have no owner.
- Players, NFL teams, seasons, leagues, league instances, fantasy teams and owners are never deleted. Only rostered players, league slots, slot eligibility and player positions are. Nothing depends on those, so a delete cascades to nothing.

## EF commands

Run them from the solution folder. The startup project `FantasyInformator.App` registers the context, so the EF tool takes its settings from there. The app user may not change tables, so `database update` gets the connection string of the ef user with `--connection`.

One time:

```
dotnet tool install --global dotnet-ef
```

After a change to the database models or their configuration classes:

```
dotnet ef migrations add <WhatChanged> --project FantasyInformator.Database --startup-project FantasyInformator.App
dotnet ef database update --project FantasyInformator.Database --startup-project FantasyInformator.App --connection "<connection string of the ef user>"
```

Instead of `database update` you can use `FantasyInformator.Migrator` (see its README).

## Saving

- A save writes only objects marked New, Pending or Deleted. Unchanged objects are never sent.
- Saving imported data also saves its last-call time. Other saves have no API call, so no last-call time.
- The save takes a flat list of changed models and writes them in one transaction. If one fails, none is written, and a message is created.
- `CreatedUtc` is set when a record is inserted, `UpdatedUtc` on insert and on every update, with one time for the whole save. An update never overwrites `CreatedUtc`.
- Not being in a save deletes nothing. Only a Deleted object is deleted.
- The change tracker of Entity Framework is not used. The state in the application models decides.
- The global players list is saved right after it is imported because this is informationt hat cannot be retried for a while. Saving it should not be forgotten.
- Planned: a failed save of limited-call data (data that may only be imported once per time period, such as the players list) is written as a JSON file to the limited-call data folder, and a retry saves the files in the order they were written.

Before every call, the waiting JSON files are saved first. This subflow is described in [Saving waiting files](#saving-waiting-files) at the end of this README. Every scenario below includes it.

## Handling limited-call data

### Saving limited-call data

Data from a limited call is data that is only allowed to be imported once per time period.
Example: the players list. It can't be imported again for a while, so to prevent data loss when we cannot save it to the database, it is first written to a file. When the save fails, the file stays and waits.

Each scenario below is numbered, described in steps and drawn in a diagram. Time runs from top to bottom. A scenario starts by saying which earlier scenario it looks like, and what is different. Every scenario includes the subflow [Saving waiting files](#saving-waiting-files), because it runs before every call.

#### 1. Happy path

Nothing is waiting, and the save works.

1. New player data is received.
2. The subflow [Saving waiting files](#saving-waiting-files) runs. Nothing is waiting.
3. A JSON file with the players and the current time is written. The file name ends with that time, so no two files have the same name.
4. The players are saved. The same time is saved in the administration. Both happen together: either both are saved, or neither is.
5. The JSON file is deleted, because it isn't needed anymore.
6. The save returns `true`.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄
    participant Sql as ☁️ SQL database ☁️

    Caller->>Save: ⚪ Save list of players ⚪
    Note over Save,Sql: Saving waiting files runs
    Save->>Files: ⚪ Write JSON file ⚪
    Files-->>Save: 🟢 Written 🟢
    Save->>Sql: ⚪ Save players ⚪
    Sql-->>Save: 🟢 Saved 🟢
    Save->>Files: ⚪ Delete JSON file ⚪
    Files-->>Save: 🟢 Deleted 🟢
    Save-->>Caller: 🟢 true 🟢
```

#### 2. The save fails

Like 1, but the players can't be saved: the file stays and a report is sent. `false` is returned.

1. New player data is received.
2. The subflow [Saving waiting files](#saving-waiting-files) runs.
3. A JSON file with the players and the current time is written.
4. The players and the time are saved together. This fails, so neither is saved.
5. The JSON file stays and waits.
6. A report says the save failed.
7. The save returns `false`.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    Caller->>Save: ⚪ Save list of players ⚪
    Note over Save,Sql: Saving waiting files runs
    Save->>Files: ⚪ Write JSON file ⚪
    Files-->>Save: 🟢 Written 🟢
    Save->>Sql: ⚪ Save players ⚪
    Sql-->>Save: 🔴 Failed 🔴
    Note over Files: The JSON file stays and waits
    Save-)Progress: 🔵 The save failed 🔵
    Save-->>Caller: 🔴 false 🔴
```

#### 3. The file can't be written, the save works

Like 1, but the JSON file can't be written: a report is sent, and the save goes on without the file. `true` is returned.

1. New player data is received.
2. The subflow [Saving waiting files](#saving-waiting-files) runs.
3. Writing the JSON file fails.
4. A report says the file could not be written.
5. The players and the time are saved anyway, because the file is only a backup.
6. The save returns `true`.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    Caller->>Save: ⚪ Save list of players ⚪
    Note over Save,Sql: Saving waiting files runs
    Save->>Files: ⚪ Write JSON file ⚪
    Files-->>Save: 🔴 Failed 🔴
    Save-)Progress: 🔵 The file could not be written 🔵
    Save->>Sql: ⚪ Save players ⚪
    Sql-->>Save: 🟢 Saved 🟢
    Save-->>Caller: 🟢 true 🟢
```

#### 4. The file can't be written, the save fails too

Like 3, but the save fails as well: a second report is sent. `false` is returned.

1. New player data is received.
2. The subflow [Saving waiting files](#saving-waiting-files) runs.
3. Writing the JSON file fails, and a report says so.
4. The players and the time are saved anyway. This fails.
5. A report says the save failed.
6. The save returns `false`.

Nothing is kept by the save. In this application the Caller still has the players. When it keeps them, the save can be tried again.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    Caller->>Save: ⚪ Save list of players ⚪
    Note over Save,Sql: Saving waiting files runs
    Save->>Files: ⚪ Write JSON file ⚪
    Files-->>Save: 🔴 Failed 🔴
    Save-)Progress: 🔵 The file could not be written 🔵
    Save->>Sql: ⚪ Save players ⚪
    Sql-->>Save: 🔴 Failed 🔴
    Save-)Progress: 🔵 The save failed 🔵
    Save-->>Caller: 🔴 false 🔴
```

#### 5. The file isn't deleted after a successful save

Like 1, but the JSON file can't be deleted: a report is sent. `true` is returned.

1. New player data is received.
2. The subflow [Saving waiting files](#saving-waiting-files) runs.
3. A JSON file with the players and the current time is written.
4. The players and the time are saved together.
5. Deleting the JSON file fails, and a report says so.
6. The save returns `true`.

The file stays and waits. At the next call it is saved again, which changes nothing, because a save updates rows that already exist. Then it is deleted.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    Caller->>Save: ⚪ Save list of players ⚪
    Note over Save,Sql: Saving waiting files runs
    Save->>Files: ⚪ Write JSON file ⚪
    Files-->>Save: 🟢 Written 🟢
    Save->>Sql: ⚪ Save players ⚪
    Sql-->>Save: 🟢 Saved 🟢
    Save->>Files: ⚪ Delete JSON file ⚪
    Files-->>Save: 🔴 Failed 🔴
    Save-)Progress: 🔵 The file could not be deleted 🔵
    Note over Files: The JSON file stays and waits
    Save-->>Caller: 🟢 true 🟢
```

### Reading limited-call data

#### 1. Happy path

Nothing is waiting, and the read works.

1. Get players comes in.
2. The subflow [Saving waiting files](#saving-waiting-files) runs. Nothing is waiting.
3. The read is sent to the SQL database. It answers.
4. The answer is returned.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Sql as ☁️ SQL database ☁️

    Caller->>Save: ⚪ Get players ⚪
    Note over Save,Sql: Saving waiting files runs
    Save->>Sql: ⚪ Read ⚪
    Sql-->>Save: 🟢 Answer 🟢
    Save-->>Caller: 🟢 The answer 🟢
```

#### 2. A read fails

Like 1, but the read fails: a report is sent. `null` is returned.

1. Get players comes in.
2. The subflow [Saving waiting files](#saving-waiting-files) runs. Nothing is waiting.
3. The read is sent to the SQL database. It fails.
4. A report says the read failed.
5. The read returns `null`.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    Caller->>Save: ⚪ Get players ⚪
    Note over Save,Sql: Saving waiting files runs
    Save->>Sql: ⚪ Read ⚪
    Sql-->>Save: 🔴 Failed 🔴
    Save-)Progress: 🔵 The read failed 🔵
    Save-->>Caller: 🔴 null 🔴
```

#### 3. A read fails, files were saved first

Like 2, but files were waiting, so the subflow read them: the data read from the last file processed (if any) is returned.

1. Get players comes in.
2. The subflow [Saving waiting files](#saving-waiting-files) runs. Files are waiting, so their data is read.
3. The read is sent to the SQL database. It fails.
4. A report says the read failed.
5. The data read from the last file processed (if any) is returned.

```mermaid
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    Caller->>Save: ⚪ Get players ⚪
    Note over Save,Sql: Saving waiting files runs
    Note over Save: The data of a file was read there
    Save->>Sql: ⚪ Read ⚪
    Sql-->>Save: 🔴 Failed 🔴
    Save-)Progress: 🔵 The read failed 🔵
    Save-->>Caller: 🟢 Data from the last file processed, if any 🟢
```

### Any other call

This call runs the subflow [Saving waiting files](#saving-waiting-files). The rest of what it does has nothing to do with limited-call data.

### Saving waiting files

This subflow runs before every call, whenever waiting JSON files are found, one or more. It saves them into the SQL database, oldest first, so the newest data is saved last. Each file is deleted after it is saved.

#### 1. Happy path

Files are waiting, and the save works.

1. Waiting JSON files are found. They are not read yet.
2. A `SELECT 1` checks that the SQL database is up. It answers.
3. The oldest file is read.
4. Its players and time are saved together.
5. The file is deleted.
6. Steps 3 to 5 repeat for each next file.
7. A report says the files have been written.

```mermaid
%%{init: {'sequence': {'boxMargin': 20, 'boxTextMargin': 10, 'messageMargin': 45}, 'themeCSS': '.loopLine { stroke-dasharray: 10, 6; }'}}%%
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    rect rgba(0, 200, 0, 0.25)
        Caller->>Save: ⚪ A. Save list of players ⚪
    end
    rect rgba(0, 127, 255, 0.3)
        Caller->>Save: ⚪ B. Get players ⚪
    end
    rect rgba(0, 128, 128, 0.35)
        Caller->>Save: ⚪ C. Any other call ⚪
    end
    Save->>Files: ⚪ Look for waiting files ⚪
    Files-->>Save: 🟢 Files found 🟢
    Save->>Sql: ⚪ SELECT 1 ⚪
    Sql-->>Save: 🟢 Answer 🟢
    loop Each file, oldest first
        Save->>Files: ⚪ Read the file ⚪
        Files-->>Save: 🟢 Players and time 🟢
        Save->>Sql: ⚪ Save players ⚪
        Sql-->>Save: 🟢 Saved 🟢
        Save->>Files: ⚪ Delete JSON file ⚪
        Files-->>Save: 🟢 Deleted 🟢
    end
    Save-)Progress: 🔵 The files have been written 🔵
    rect rgba(0, 200, 0, 0.25)
        Save-->>Caller: A. true
    end
    rect rgba(0, 127, 255, 0.3)
        Save-->>Caller: B. The players
    end
    rect rgba(0, 128, 128, 0.35)
        Save-->>Caller: C. The answer
    end
```

#### 2. Everything goes wrong

Like 1, but every step fails: each failure sends a report, the files stay, and the call goes ahead.

This is not a real flow. It shows all possible error messages at once. The flow tests have to be deduced from it.

The loop goes through the files oldest first and stops at the first failure. When a file was read before the failure, its data can be returned to Get players.

1. The `SELECT 1` fails: a report says the SQL database can't be reached.
2. The oldest file can't be read: a report says a found file is not saved yet, because it can't be read.
3. Saving the file fails: a report says a found file is not saved yet.
4. Deleting the file fails: a report says the file could not be deleted.

🛑 marks a point where an error can occur. The process stops there, and a value is returned.

"Depends" means the answer depends on what happens with the actual call:

- ¹ A depends on the new save after the loop: `true` when it is saved, `false` when it isn't.
- ² B depends on the read from the SQL database after the loop: the players when it works, `null` when it fails.
- ³ C depends on what the other call does after the loop. It gives its usual answer.

```mermaid
%%{init: {'sequence': {'boxMargin': 20, 'boxTextMargin': 10, 'messageMargin': 45}, 'themeCSS': '.loopLine { stroke-dasharray: 10, 6; }'}}%%
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄
    participant Sql as ☁️ SQL database ☁️
    participant Progress as ✉️ Notice board ✉️

    rect rgba(0, 200, 0, 0.25)
        Caller->>Save: ⚪ A. Save list of players ⚪
    end
    rect rgba(0, 127, 255, 0.3)
        Caller->>Save: ⚪ B. Get players ⚪
    end
    rect rgba(0, 128, 128, 0.35)
        Caller->>Save: ⚪ C. Any other call ⚪
    end
    Save->>Files: ⚪ Look for waiting files ⚪
    Files-->>Save: 🟢 Files found 🟢
    Save->>Sql: ⚪ SELECT 1 ⚪
    Sql-->>Save: 🔴 Failed 🔴
    Save-)Progress: 🔵 The SQL database can't be reached 🔵
    Note over Save: 🛑 1
    loop Each file, oldest first
        Save->>Files: ⚪ Read the file ⚪
        Files-->>Save: 🔴 Failed 🔴
        Save-)Progress: 🔵 Found file not saved yet, can't be read 🔵
        Note over Save: 🛑 2
        Save->>Sql: ⚪ Save players ⚪
        Sql-->>Save: 🔴 Failed 🔴
        Save-)Progress: 🔵 Found file not saved yet 🔵
        Note over Save: 🛑 3
        Save->>Files: ⚪ Delete JSON file ⚪
        Files-->>Save: 🔴 Failed 🔴
        Save-)Progress: 🔵 The file could not be deleted 🔵
        Note over Save: 🛑 4
    end
    rect rgba(0, 200, 0, 0.25)
        Save-->>Caller: 🔴 A. false at 🛑 1 🔴
        Save-->>Caller: A. Depends¹ at 🛑 2 3 4
    end
    rect rgba(0, 127, 255, 0.3)
        Save-->>Caller: 🟢 B. Players from newest file at 🛑 1 3 🟢
        Save-->>Caller: B. Depends² at 🛑 2 4
    end
    rect rgba(0, 128, 128, 0.35)
        Save-->>Caller: C. Depends³ at 🛑 1 2 3 4
    end
```

#### 3. No file is found

Like 1, but no file is found: there is no loop, and the call continues with whatever the command was.

1. Any call comes in.
2. Waiting JSON files are looked for. None are found.
3. The call continues with whatever the command was.

```mermaid
%%{init: {'sequence': {'boxMargin': 20, 'boxTextMargin': 10, 'messageMargin': 45}, 'themeCSS': '.loopLine { stroke-dasharray: 10, 6; }'}}%%
sequenceDiagram
    participant Caller as ⚙️ Caller ⚙️
    participant Save as 🧩 Save service 🧩
    participant Files as 📄 File system 📄

    Caller->>Save: ⚪ Any call ⚪
    Save->>Files: ⚪ Look for waiting files ⚪
    Files-->>Save: 🟢 No files found 🟢
    Note over Save: The call continues with whatever the command was
```

### Edge cases

#### Cancelled call

A cancel is passed on to the SQL database and to the file operations. The call doesn't throw: a Warning notice is pinned, and a read returns `null`, a save `false`. See "Timeouts and cancels".

#### Timeout

When a save runs out of time, a message is sent and `false` is returned. The players save gets 5 minutes and is not retried.
