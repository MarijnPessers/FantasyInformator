# FantasyInformator.Database

The project that keeps the application's data. It saves the models in an Azure SQL database and reads them back. For example, Logic gives it the players it got from Sleeper. Database then adds the players that aren't in the table yet and updates the ones that changed. Only this project knows what the tables look like.

Database knows Domain and Shared, and runs Tool.MapGenerator just before it compiles. Logic and Migrator use it.

[[_TOC_]]

## Settings

The settings are in the `Database` section. The connection strings hold a password, so both are in .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `ConnectionStringApp` | The connection string of the `app` user, who reads and writes data while the application runs. | Not in the user secrets: the application uses the one from `appsettings.json`, which has no real password, so it says that the database isn't available. Empty: the application doesn't start. |
| `ConnectionStringEF` | The connection string of the `ef` user, who creates and changes tables. Only the Migrator reads it, from its own user secrets: see the [Migrator README](../FantasyInformator.Migrator/README.md). | The application works without it. The Migrator can't reach the database. |
| `WakeUpTimeout` | How long the database gets to wake up, such as `00:02:00`. See "Waking the database". | 2 minutes |

## How to use it

### Registering

Call `AddDatabaseOptions` and `AddDatabaseServices` once, when the application starts. `AddLogicServices` in Logic already does, so a project that uses Logic doesn't have to.

### Waking the database

The database pauses itself when nobody uses it, so the first call after a pause can take long. Call `WakeUpAsync` of `IDatabaseWakeUpService` before any other call to the database. It gives back `true` when the database is awake, or `false` when it gives an error or doesn't answer within `WakeUpTimeout`.

### Reading and saving

Each of these models has its own service:

| Service | Model |
|---------|-------|
| `IFantasyTeamService` | `FantasyTeam` |
| `ILeagueInstanceService` | `LeagueInstance`, saved together with its `League` when it is imported |
| `ILeagueService` | `League` |
| `IOwnerService` | `Owner` |
| `IPlayerService` | `Player` |
| `ISeasonService` | `Season` |

1. Add the interface of the service to the constructor of your class, such as `ISeasonService`.
2. Call its method, with a cancellation token:
   - `GetAllAsync` gives back every model in the table, without its navigation properties. It gives back `null` when the read fails.
   - `SaveAllAsync` gives back `true`, or `false` when the save fails. See "Saving".
3. Don't pin a notice when you get `null` or `false`. The service already did.

### Saving

Give `SaveAllAsync` one of these two:

**Imported data**, for everything that comes from Sleeper or Nflverse. Give the whole `ImportedData<T>`, never only its `Data`. Database compares each model with the table and decides by itself:

- Not in the table yet: added.
- In the table with other values: updated.
- In the table with the same values: skipped.
- In the table, but not in the import: stays as it is.

It saves the last-call time too. Either everything is saved, or nothing. Only a new league stays saved when the league instances after it can't be saved.

Saving one fantasy team reads the Ids of all league instances. Planned: only its own.

**A list of models**, for models that the application itself changed. The `State` of each model decides, and everything is saved together or not at all:

| `State` | What the save does |
|---------|--------------------|
| `New` | Adds the model. When its unique key is already in the table, it updates that one. |
| `Pending` | Updates the model. |
| `Deleted` | Deletes the model. |
| `Unchanged` | Skips the model. |

A save never changes the `State` or the `Id` of your models. `ISeasonService` only saves imported data.

### Last-call times

`ILastApiCallService` puts last-call times from the database in the limited call register: `LoadAllAsync` those of every API call that still exists in the code, `LoadAsync` the one of a single caller name. A save of imported data already saves the last-call time, so you don't have to call `SaveAsync` yourself.

### Changing the tables

After a change to a database model or to a class in `Schema`, make a migration and apply it. The [Migrator](../FantasyInformator.Migrator/README.md) does both from a menu.

Without the Migrator, run these commands from the solution folder:

1. One time only: `dotnet tool install --global dotnet-ef`
2. Make the migration: `dotnet ef migrations add <WhatChanged> --project FantasyInformator.Database --startup-project FantasyInformator.App`
3. Apply it: `dotnet ef database update --project FantasyInformator.Database --startup-project FantasyInformator.App --connection "<connection string of the ef user>"`

The last command needs `--connection`, because it would otherwise use the `app` user, who may not change tables.

### Firewall

The firewall of the Azure SQL server must allow the public IP address of your PC. Add the address again when it changes.

## The tables

Every model has a table with the same fields. The diagram shows them, without the values that aren't saved, such as `IsIrEligible`. What the columns, the keys and the colours mean is under "The models" in the [Domain README](../FantasyInformator.Domain/README.md#the-models).

![Models](models.drawio.svg?t=20261226104621)

Two things aren't in the diagram:

- Every table except `LastApiCalls` also has `CreatedUtc` and `UpdatedUtc`: when something was added, and when it was last saved. They are only for looking things up in the database, so the models don't have them.
- `FantasyTeam.OwnerId` and `RosteredPlayer.PlayerId` aren't foreign keys. They can hold the `Id` of an owner or player that isn't in the database.
