# FantasyInformator.Database

Read `solution.spec.md` too. It holds the rules that count for every project.

Read `FantasyInformator.Database/README.md` too. It holds the settings, which projects Database knows and which use it, how to call its services, what a save does with each model, how to make a migration, and the diagram of the tables. This spec only adds to it.

[[_TOC_]]

## What it does

It holds the tables, the database models with their mappers, and the services that read and save them with Entity Framework Core (EF). The general reading and saving is in the base classes in Shared: see "Database" in `shared.spec.md`.

| Part | What it holds |
|------|---------------|
| `Context` | `FantasyInformatorDbContext`: one `DbSet` per table. It hands the setup of the tables to the classes in `Schema`. |
| `Extensions` | `AddDatabaseOptions` and `AddDatabaseServices`: see "Registering". |
| `Generated` | The `.Map()` methods that Tool.MapGenerator writes on every build. Never change them by hand. |
| `Mappers` | One mapper per model, in the folder of its group. `Support` holds `EntityMapper`, `EntityMapContext` and `BaseEntityMapper`: see "Mapping". |
| `Migrations` | The migrations and the snapshot of the tables, written by `dotnet ef`. |
| `Models` | The database models, one folder per group, as in Domain. `BaseEntityDb` holds the `Id`, `CreatedUtc` and `UpdatedUtc` of each, except `LastApiCallDb`. `DatabaseModelTypes` finds the database model of a model; only tests use it, to check that none is missing. |
| `Resources` | `Texts`: the texts of the notices this project pins. |
| `Schema` | The setup of the tables, one class per group, with `ColumnSizes` in `Definitions` and the seeds in `Seeds`: see "Tables". |
| `Services` | See the next table. |
| `Settings` | `DatabaseSettings`: the settings in the README. |

The services:

| Service | What it does | Used by |
|---------|--------------|---------|
| `DatabaseWakeUpService` | Wakes the database. | `StartupLogic` in Logic |
| `LastApiCallService` | Loads and saves last-call times. | `StartupLogic` and `LimitedCallProxy` in Logic, and `ImportedDataWriteService` |
| `SeasonService` | Reads and saves seasons. | `SeasonLogic` in Logic |
| `PlayerService` | Reads and saves players. | `PlayerLogic` in Logic, only to save |
| `OwnerService` | Reads and saves owners. | `OwnerLogic` in Logic, only to read |
| `LeagueInstanceService`, `FantasyTeamService` | Read and save league instances and fantasy teams. | Only tests |
| `LeagueService` | Reads and saves leagues. | `LeagueInstanceService` |
| `LeagueMatcher` | Finds the league of each imported league instance. | `LeagueInstanceService` |
| `EntityService` | The base class of the six services for one model. | Those services |
| `ImportedDataService` | Finds out which imported data is new or changed. | `EntityService` |
| `ImportedDataWriteService` | Saves that data and its last-call time together. | `ImportedDataService` |
| `DatabaseModelComparer` | Finds and compares database models by the columns of their table. | `ImportedDataService` |
| `DatabaseReadService`, `DatabaseWriteService` | Derive from the base classes in Shared and give them a context. `DatabaseWriteService` also sets `CreatedUtc` and `UpdatedUtc`. | The services above |

Which of these the running application reaches is in `logic.spec.md`, under "Logic classes".

## How it works

### Reading

`GetAllAsync` of `EntityService` reads the whole table through `DatabaseReadService` and maps every database model to a model with the state `Unchanged`. A failed read: a notice from "External calls" in `shared.spec.md`, and `null`.

### Saving a list of models

`SaveAllAsync` with a list of models only looks at their `State`:

1. It maps the models that are `New`, `Pending` and `Deleted` to three lists of database models.
2. `DatabaseWriteService` saves the three lists in one go: see "Database" in `shared.spec.md`. A failed save: a notice from "External calls" there, and `false`.

- An added database model gets the same time in `CreatedUtc` and `UpdatedUtc`. An updated one only gets a new `UpdatedUtc`. The whole save uses one time.
- A new model has an empty `Id`. EF makes one for its database model; the model itself keeps the empty `Id`.
- Only `LeagueInstanceService` and tests use this save directly. `ISeasonService` leaves it out.

### Saving imported data

`SaveAllAsync` with an `ImportedData<T>` doesn't look at the `State`. Without a caller name it does: it then saves the data as a list of models, without a last-call time.

1. `ImportedDataService` reads every database model in the table. A failed read: a notice, and `false`.
2. It reads the key mappings of the referenced tables. A failed read: a notice, and `false`.
3. It maps the models to database models, which finds their foreign keys: see "Mapping".
4. `DatabaseModelComparer.ValidateForeignKeys` checks whether each navigation property that is still filled is in the database. One is missing, such as the NFL team `STL`: an Error notice that names each table with its missing unique keys, such as `NflTeamDb: STL`, and `false`. Nothing is saved.
5. It looks for each imported database model in the table by its unique key. Not there: to add. There with another value: it gets the existing `Id`, to update. There with the same values: skipped. The `Id`, `CreatedUtc` and `UpdatedUtc` are not compared.
6. `ImportedDataWriteService` starts a `TransactionScope` and saves the database models, then the last-call time. The last-call time is the timestamp of the imported data, not the time of the save.
7. Both are saved: the transaction is completed, and `true`. One fails: a notice about what failed, then the Error notice "Import not saved" with the caller name, and `false`. The database goes back to what it was.

What follows from this:

- An import never deletes anything.
- An empty list only saves the last-call time.
- Two models with the same new unique key in one import are both added. The table refuses that, so the whole save fails.
- The last-call time is saved per league instance when the league id is part of the call, otherwise with an empty text. Both come from `ImportedData<T>.LeagueInstanceExternalId`.
- The owner of an imported fantasy team gets lost. `OwnerId` isn't a foreign key, so step 2 makes no key mapping of the owners and step 3 can't find the `Id`. `OwnerId` stays empty, without a notice. `RosteredPlayer.PlayerId` has the same problem, but no service saves rostered players yet.
- The limited call register gets the new last-call time just before the transaction is completed. When completing it fails, the exception throws on, and the register keeps a time that isn't in the database.

### Saving league instances

`LeagueInstanceService.SaveAllAsync` saves imported league instances together with their leagues:

1. It reads the league instances and the leagues that are in the database. When that fails, it returns `false`.
2. `LeagueMatcher` finds the league of each imported league instance. It looks for the league instance of the season before, whose `ExternalId` is the imported `PreviousExternalId`. When there is none, it looks for the one of the season after, whose `PreviousExternalId` is the imported `ExternalId`. When there is none either, the league instance keeps the new league that came with the import.
3. It saves the new leagues as a list of models. A new league whose `ExternalId` is already in the database updates that league. A league that was found is `Unchanged`, so it is skipped.
4. It saves the league instances like all imported data. The `ExternalId` of the league gives `LeagueId`.

What follows from this:

- One import may hold only one season. Two seasons of a league in the same import don't find each other, because neither is in the database yet. Both calls of `LeagueService` in Service.Sleeper give one season.
- When a season in between was never imported, the seasons after it have a league of their own. After that season is imported, the next import of the season after it gives that one the right league. The other league then stays without league instances.
- A league with more than one season in the database keeps its name, even when it has another name at Sleeper.
- Steps 3 and 4 are two saves. When step 4 fails, a new league stays in the database. The next import finds it by its `ExternalId`, so it isn't added twice.

### Last-call times

The table `LastApiCalls` holds one time per caller name and league instance. The league instance is an empty text when the call isn't made per league instance.

| Method | What it does |
|--------|--------------|
| `LoadAllAsync` | Puts the saved times in the limited call register, only of the caller names that `ApiCallerNames` in Shared finds in the code. So a time under an old method name is never loaded. |
| `LoadAsync` | Puts the time of one caller name in the register. No saved time: it puts the time of one year ago there, and saves nothing. |
| `SaveAsync` | Adds or updates the time in the table, then puts it in the register. The caller name is empty or the state doesn't hold the time: `false`, but the time stays in the table unless a transaction around it is undone. |

`LoadAsync` and `SaveAsync` also have a version for one league instance. Only tests call those from outside the class. All methods run through `ExternalCallHandler`, so a failure pins a notice and gives back `false`.

### Waking the database

1. `WakeUpAsync` makes a context and gives it its own connection string: the one of the `app` user, with `WakeUpTimeout` as the time to connect, and a new try every 10 seconds until that time has passed.
2. It runs `SELECT 1`, with `WakeUpTimeout` as its time limit too.
3. The database answers: `true`. It gives an error or doesn't answer within `WakeUpTimeout`: an Error notice that the database isn't available, and `false`.

It is the only call that doesn't run through `ExternalCallHandler`. When the caller itself cancels, the `OperationCanceledException` throws on, without a notice.

### Mapping

How a mapper works is under "Mappers" in `shared.spec.md`. Database adds this:

- `EntityMapper<TModel, TDatabaseModel>` is the base class of every mapper here, except `LastApiCallMapper`. The mapper only copies the fields, both ways.
- `EntityMapContext` copies the `Id`, through `BaseEntityMapper`. A model that comes from the database also gets the state `Unchanged`.
- `LastApiCallMapper` is a single extension method without a context, because `LastApiCall` has no `Id`, no state and no navigation properties. Only tests use it.
- Nothing here uses the `.Map()` with `out` that Tool.MapGenerator writes.

A model from Sleeper or Nflverse has no foreign keys yet, only navigation properties with a unique key. The mapper finds the foreign key like this:

1. The mapper calls `FindId` of the context with the unique key of the navigation property, such as `KC` of `CurrentNflTeam`.
2. The key mapping holds it: `FindId` gives the `Id`, and the context leaves the navigation property of the database model empty.
3. The key mapping doesn't hold it: `FindId` gives `null`, the mapper takes the foreign key of the model itself, and the navigation property stays filled. That is how `ValidateForeignKeys` finds out what is missing.
4. There is no key mapping of that table, or a part of the unique key is `null`: also `null`. A normal `.Map()` never has key mappings, so it always copies the foreign keys of the model.

A unique key can hold a foreign key itself. For a rostered player, the mapper first finds the `Id` of the league instance, and with that the `Id` of the fantasy team. For a fantasy score, it first finds the player and the game, and with those the game appearance.

The context also keeps the unique keys it didn't find, in `MissingUniqueKeysByReferencedTable`. Only tests read that; the notice comes from `ValidateForeignKeys`.

### Comparing

`DatabaseModelComparer` asks EF which columns and which unique key a table has, and keeps the answer per database model. It compares all columns, except the primary key and those with `[CompareOnImport(false)]`: `CreatedUtc` and `UpdatedUtc`. A database model without a table: `InvalidOperationException`.

### Tables

| Table | Unique key | Deleted together with |
|-------|------------|-----------------------|
| `Leagues` | `ExternalId` | |
| `LeagueInstances` | `ExternalId` | Its league |
| `Owners` | `ExternalId` | |
| `FantasyTeams` | `LeagueInstanceId`, `ExternalId` | Its league instance |
| `RosteredPlayers` | `FantasyTeamId`, `PlayerId` | Its fantasy team |
| `Players` | `ExternalId` | |
| `Positions` | `Abbreviation` | |
| `PlayerPositions` | `PlayerId`, `PositionId` | Its player |
| `GameAppearances` | `PlayerId`, `GameId` | Its player |
| `Seasons` | `Year` | |
| `NflTeams` | `ExternalId` | |
| `Games` | `ExternalId` | |
| `Slots` | `ExternalId` | |
| `LeagueSlots` | `LeagueInstanceId`, `SlotId` | Its league instance |
| `SlotEligibilities` | `PositionId`, `SlotId` | |
| `FantasyScores` | `GameAppearanceId`, `LeagueInstanceId` | Its game appearance or league instance |
| `PlayerSeasonStats` | `PlayerId`, `LeagueInstanceId` | Its player or league instance |
| `LastApiCalls` | None. Its primary key is `CallerName` with `LeagueInstanceExternalId`. | |

- Any other foreign key stops a delete: a season with league instances can't be deleted.
- `InjuryStatus` is saved as text, such as `IR`. The scores have 10 digits, 4 of them after the decimal point.
- The navigation properties between a fantasy team and its owner, and between a rostered player and its player, are hidden from EF with `Ignore`. Otherwise EF would make foreign keys of them.

### Seeds

A migration puts the seeds in the database: 32 NFL teams, 11 positions, 14 slots and 57 slot eligibilities. Every position is eligible for the slots BN, IR and TAX.

`SeedIds.For` makes the `Id` of a seed from the name of its table and its code, such as `Slot:QB`. So the same seed always gets the same `Id`. All seeds have the same fixed date in `CreatedUtc` and `UpdatedUtc`.

### Registering

- `AddDatabaseOptions` reads the `Database` section and checks it when the application starts.
- `AddDatabaseServices` registers a factory for contexts, with the connection string of the `app` user, and each service once per user session.
- `INoticeBoard`, `ILimitedCallRegister` and `IApiCallerNames` aren't registered here, though the services need them. State registers the first two, Shared the third.

The Migrator registers nothing. It makes a `FantasyInformatorDbContext` itself, with the connection string of the `ef` user.

### Adding a table

"Adding or changing a model" in `domain.spec.md` holds the steps for the model, the database model and the mapper. After that:

1. Add a `DbSet` to `FantasyInformatorDbContext`.
2. Set up the table in the class of its group in `Schema`. A new group gets its own class, which `OnModelCreating` calls.
3. When Logic needs the model: write a service that derives from `EntityService`, with only its three `Map` methods, and register it in `AddDatabaseServices`.
4. Marijn makes the migration: see "Changing the tables" in the README.

## Design choices

- The database has its own models, with mappers to those of Domain. Why: no other project needs to know what the tables look like.
- Each read and save gets a new context from a factory. Why: a Blazor circuit lives long, and a context must not.
- The league of a new season is found by the league id of the season before or after, never by its name. Why: a league name is unique only within one season, and the same league can have the same name next year. Looking at the season after makes it possible to import an earlier season later.
- The last-call time is the timestamp of the imported data. Why: data that waited in a data file keeps its own time.
- `FantasyTeam.OwnerId` and `RosteredPlayer.PlayerId` have no foreign key. Why: they can point to an owner or player that isn't known, such as an owner who left the league.
- Some foreign keys delete along, the others stop a delete. Why: only as a safety net. The application is meant to delete only rostered players, league slots, slot eligibilities and player positions, and nothing points to those.
- `CreatedUtc` and `UpdatedUtc` are only in the database models. Why: they are for database administration only.
- The seeds have fixed Ids and a fixed date. Why: otherwise every new migration would show a change in them.
- The column sizes are in one class. Why: a column then has the same size in every table, and no text column becomes `nvarchar(max)`, which can't be indexed.
- The settings are checked at startup. Why: a missing connection string then stops the start, not the first save.
- The wake-up tries to connect again every 10 seconds. Why: it failed after 30 seconds while the database was still waking up. ⚠️ Probably because SqlClient gave up by then; never checked against a sleeping database.

## Rules

- Give every table with an `Id` exactly one unique index. Why: finding, comparing and saving all use it, and most of them throw without it or with more than one. See "Unique keys" in `shared.spec.md`.
- Derive every mapper from `EntityMapper`, except for a model without an `Id`.
- In a mapper, find each foreign key with `FindId`, and take the one of the model when it gives `null`.
- Never keep a context: make one for each read or save.
- Never import more than one season of leagues at once. Why: see "Saving league instances".
- Never change the code of a seed or how `SeedIds` makes an `Id`. Why: the seed then gets another `Id`, while other tables point to the old one.

## Questions for Marijn

After an answer, write it in the part it belongs to and delete the question. Without questions left, delete this part.

Reasons that aren't written down anywhere:

1. Why are imported data and its last-call time saved in one transaction?
2. Why does a caller name without a saved last-call time get the time of one year ago?
3. Why does an import skip the models that didn't change, instead of updating all of them?
4. Why is `InjuryStatus` saved as text, and not as a number?
5. Why does `ISeasonService` only save imported data, while the other services also save a list of models?

What has to happen:

6. An imported fantasy team loses its owner, and a rostered player would lose its player: see "Saving imported data". Must the import find their `Id`? And what must it do when the owner or player isn't in the database?
7. `WIP_2.spec.md` and `Specs/fleeting/players-update.spec.md` use the limited-call scenarios that were in the README of Database until commit `4518da0`. Do those two files go, or must the scenarios go into `WIP_2.spec.md`?
