# FantasyInformator.Migrator

A console program with a menu that creates and changes the tables of the database. The application itself can't do that, because its database user may only read and write data. For example, you add a field to `PlayerDb`. With the Migrator you create a migration, a file that describes that change, and apply it. The table of the players then has a column for the new field.

You can use it instead of the commands under "EF commands" in the [Database README](../FantasyInformator.Database/README.md#ef-commands).

The Migrator knows Database. No project uses it: it runs by itself.

[[_TOC_]]

## Settings

The connection string holds a password, so it is in .NET user secrets. The Migrator has its own user secrets: it doesn't read those of the App. The other two settings are in `appsettings.json`.

| Setting | Meaning | Without the setting |
|---|---|---|
| `Database:ConnectionStringEF` | The connection string of the database user that creates and changes tables. | Not in the user secrets: the Migrator uses the one in `appsettings.json`, which has `{your_password}` instead of a password, so the database refuses it. |
| `Migrator:DatabaseProjectPath` | The folder of the Database project: a full path, or a path inside one of the folders above the program. | Creating a migration fails, and the Migrator doesn't find a migration that was created after it was built. |
| `Migrator:StartupProjectPath` | The folder of the project that registers the database context, which is the App. It is written like `Migrator:DatabaseProjectPath`. | Creating a migration fails, and so does applying one that was created after the Migrator was built. |

## How to use it

### Before the first run

1. Install the `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`.
2. Put the connection string in the user secrets, from the solution folder: `dotnet user-secrets set "Database:ConnectionStringEF" "<connection string>" --project FantasyInformator.Migrator`. Never put the real password in `appsettings.json`, because that file is in git.
3. Let the firewall of the database allow your IP address: see "Firewall" in the [Database README](../FantasyInformator.Database/README.md#firewall).

### Starting it

Run `dotnet run --project FantasyInformator.Migrator` in the solution folder. Type the number of your choice and press Enter. When a choice fails, you see the error and then the menu again.

### Create a migration

Do this after you changed a database model, or a class in the `Schema` folder of Database.

1. Choose 1.
2. Type a name that says what changed, such as `add CurrentWeek to season`. Leave it empty to cancel.

The migration is now in the `Migrations` folder of Database. When nothing changed since the last migration, none is created. The database itself doesn't change until you apply the migration.

### Apply all migrations

Do this after you created a migration, or when the database is still empty. Choose 2. You see which migrations were applied.

This fails when a database model has a change that isn't in a migration yet. Create that migration first.

### Apply or roll back to a migration

Do this to undo migrations, or to apply only a part of them.

1. Did you create a migration since you started the Migrator? Then exit and start it again first. Otherwise it can undo migrations without asking you.
2. Choose 3. You see the newest 9 migrations, each with the time it was created (UTC), its name, its file, and whether it is applied. `P` shows older ones, `N` newer ones, and `0` goes back to the menu.
3. Type the number of the migration that must be the last one applied. "Empty database", above the oldest migration, undoes all of them.
4. When this undoes migrations, type `yes` to go on. Undoing a migration can delete data.
