# FantasyInformator.Migrator

Read `solution.spec.md` too, for the rules that count for every project.

Read `FantasyInformator.Migrator/README.md` too, for its settings, its relations to other projects, what each choice in the menu is for and how to use it.

[[_TOC_]]

## What it does

The Migrator shows a menu in the console and runs what the developer chooses: create a migration, apply all migrations, or go to a chosen migration. It does that with EF itself, or by starting the `dotnet ef` tool.

| Part | What it does |
|------|--------------|
| `Program.cs` | Reads the settings, makes the database context and starts the menu. See "Starting". |
| `MigratorMenu` | Shows the menu and holds the steps of each choice. See "The menu" and the sections after it. |
| `MenuChoice` | The choices of the menu, each with the number the developer types. |
| `DotnetEfRunner` | Starts `dotnet ef` and gives back a `DotnetEfResult`: the exit code and the text of the tool. See "Running dotnet ef". |
| `Settings/MigratorSettings` | The two folders in the `Migrator` section. The connection string is in `DatabaseSettings` of Database. |
| `Resources/Texts` | Every text the Migrator prints. |

## How it works

### Starting

1. It reads `appsettings.json` from the folder of the program, and then the user secrets, which win. Without `appsettings.json`, the program stops with a `FileNotFoundException`.
2. It reads `DatabaseSettings` and `MigratorSettings`. Nothing checks them, so a wrong setting only shows when a choice needs it.
3. It makes one `FantasyInformatorDbContext`, with `ConnectionStringEF` and EF's own retry (`EnableRetryOnFailure`). The whole run uses that one.
4. It makes the `DotnetEfRunner` and the `MigratorMenu` with `new`, without dependency injection, and runs the menu.

### The menu

`RunAsync` shows the menu, reads a number and runs that choice, until the developer chooses 0. An answer that isn't a choice gives a message and the menu again. When the input has ended, it exits.

The Migrator has no notice board, so it pins no notice. A choice that fails prints "Failed:" with the message of the exception, and the menu comes back. That happens for these exceptions:

| Exception | When |
|-----------|------|
| `InvalidOperationException` | `dotnet ef` failed; the message holds the text of the tool. Or EF refuses to apply: see "Apply all migrations". |
| `IOException` | The folder of the Database project or of the startup project isn't found (`DirectoryNotFoundException`). |
| `DbException` | The database gives an error that EF doesn't retry, such as a wrong password. |
| `RetryLimitExceededException` | The database still gives an error after EF's last retry. |

Any other exception throws on and ends the program.

### Create a migration

1. It asks for a name. An empty name: a message, and it stops.
2. It runs `dotnet ef migrations has-pending-model-changes`. Exit code 0 means that the database models have no changes: a message, and it stops.
3. Another exit code can mean changes or an error, such as a failed build or a missing `dotnet-ef`. Only when the text of the tool contains "Changes have been made to the model", it goes on. Otherwise: `InvalidOperationException`.
4. It runs `dotnet ef migrations add` with the name. Another exit code than 0: `InvalidOperationException`.

The tool gets the database context from the App, with the settings of the App. So `ConnectionStringApp` must be filled there, though neither command connects to the database.

### Apply all migrations

1. It collects the migrations the program was built with, and the migrations that exist only as a file: see "Migrations that exist only as a file". There are none of both: a message, and it stops.
2. It asks the database which of the built migrations aren't applied yet, and adds every migration that exists only as a file. The list is empty: a message, and it stops.
3. Without a migration that exists only as a file, EF itself applies them (`MigrateAsync`). With one, it runs `dotnet ef database update`, because that builds the project first. Another exit code than 0: `InvalidOperationException`.
4. It prints the list of step 2 as applied.

Both ways fail when a database model has a change that isn't in a migration yet: EF itself throws an `InvalidOperationException`, and `dotnet ef` ends with an error ([EF Core 9 breaking changes](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-9.0/breaking-changes)).

### Apply or roll back to a migration

1. It lists the empty database, and then all migrations from old to new. That includes the ones that exist only as a file, which show as "pending".
2. `ChooseMigration` shows the list in pages of 9, the newest page first. The developer picks one, or goes back to the menu.
3. The chosen migration exists only as a file: it runs `dotnet ef database update` with its id, without asking to confirm, and stops.
4. Otherwise it compares two places in the list of built migrations: that of the chosen migration and that of the last applied one. The empty database has place -1, and so has a database with nothing applied.
   - The same place: a message, and it stops.
   - The chosen one is earlier: this is a rollback. It says how many migrations it undoes and asks for `yes`. Any other answer: a message, and it stops.
5. EF goes to the chosen migration (`IMigrator.MigrateAsync`). Here EF doesn't check whether the database models have changes.

### Migrations that exist only as a file

The program knows only the migrations it was built with. One that was created after that exists for the program only as a file, until it is built again.

To find those, `ReadMigrationIdsFromFiles` reads the names of the `.cs` files in the `Migrations` folder of Database. It skips the `.Designer.cs` files, and each name that doesn't start with a date and time, such as `FantasyInformatorDbContextModelSnapshot.cs`. No such folder: no migrations.

The program never checks whether a migration that exists only as a file is already applied. After it is applied, this goes wrong until the program is built again:

- "Apply all migrations" says again that it applied that migration, though `dotnet ef` had nothing to do.
- The list still shows it as "pending".
- The last applied migration isn't in the list of built migrations, so it gets place -1, like a database with nothing applied:
  - Choosing an earlier migration doesn't count as a rollback. EF undoes the built migrations after it without asking to confirm, the program prints "Applied up to", and the migration that exists only as a file stays applied.
  - Choosing the empty database does nothing: it says that the database is already there.

### Running dotnet ef

1. It finds the `dotnet` program three folders above the .NET runtime that the Migrator runs on.
2. It finds the two project folders. A full path is used as it is, without checking it. For another path, it looks in the folder of the program and then in each folder above it, and takes the first one that exists. None: `DirectoryNotFoundException`, with the name of the setting. An empty setting gives the folder of the program itself, in which `dotnet ef` finds no project.
3. It starts `dotnet ef` with the command, `--project` with the Database folder and `--startup-project` with the App folder. `database update` also gets `--connection` with `ConnectionStringEF`.
4. It waits until the tool is done, without a timeout, and shows nothing in the meantime. Then it gives back the exit code and the text. It never throws because of the exit code; `MigratorMenu` checks that.

## Design choices

- EF's own retry is on. Why: the database pauses itself when nobody uses it, and the first connection must work while it wakes up.
- The App is the startup project of `dotnet ef`. Why: Database has no way to make the database context itself.
- `dotnet ef database update` gets the connection string of the Migrator. Why: the database user of the App may not change tables, and this way Database needs no user secret.
- The migration files are read too, not only the migrations the program was built with. Why: a migration can then be applied right after it is created.
- The project folders are looked up from the folder of the program. Why: it then doesn't matter from which folder the program is started.
- A failed choice prints the error instead of throwing. Why: the developer sees the error and can choose again.
- `DotnetEfRunner` reads the output and the errors of the tool at the same time. Why: the tool stops and waits when one of the two is full.

## Rules

- The Migrator knows only Database.
- Keep EF's own retry. The calls of the Migrator don't go through `ExternalCallHandler`.

## Questions for Marijn

Remove a question when it is answered, and put the answer under "Design choices".

1. ❓ Why is there a Migrator, when the `dotnet ef` commands can do the same?
2. ❓ Why does EF itself apply the migrations when it can, instead of always `dotnet ef database update`? See step 3 of "Apply all migrations".
