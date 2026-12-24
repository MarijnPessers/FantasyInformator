# A service for files instead of the disk

## Why

- The tests of `FantasyInformator.Tool.MapGenerator.dll` cover 90.20% of the blocks and 90.05% of the lines. The goal is 100%.
- Everything still untested is in `Program.cs` and `GeneratedFolder.cs`. Both read and write files on the disk directly.
- Tests never use the real disk, so no test can reach that code now.
- A fake filesystem only works when the code goes through a service that a test can replace.

## What has to happen

1. Add a service for files. The map generator needs it to:
   - check whether a file exists
   - read the text of a file
   - write the text of a file
   - delete a file
   - list the files in a folder
   - create a folder
2. The service also loads the DLL with the models. In a test, the fake gives the assembly of the test models.
3. Move the steps in `Program.cs` to a class of their own, the `try` and `catch` included.
4. That class and `GeneratedFolder` receive the service.
5. `Program.cs` only creates the real service and that class, and starts it. The test in `ProgramTests.cs` then reaches all of it without using the disk.
6. The tests pass in a fake service.
7. Leave the real service out of the measurement in `.runsettings`, like `TextFileReader` and `TextFileWriter`.

## Places in the map generator

In `Tools/FantasyInformator.Tool.MapGenerator`:

| Place | What it does now | What changes |
|-------|------------------|--------------|
| `Program.cs:4` to `:30` | Runs all steps | Moves to the new class |
| `Program.cs:11` | Loads the DLL with the models | Through the service |
| `Program.cs:17` | Reads the lookup class file | Through the service |
| `Program.cs:21` | Calls the static `GeneratedFolder.Update` | Calls it on a `GeneratedFolder` that has the service |
| `Program.cs:32` to `:42` | `AddFiles`: throws when the models and the lookup class would write the same file | Moves to the new class |
| `GeneratedFolder.cs:6` | Is a static class | Becomes a normal class that receives the service |
| `GeneratedFolder.cs:15` | Creates the folder | Through the service |
| `GeneratedFolder.cs:17` | Lists the files in the folder | Through the service |
| `GeneratedFolder.cs:19` | Deletes an old file | Through the service |
| `GeneratedFolder.cs:27` | Checks whether a file exists, and reads it | Through the service |
| `GeneratedFolder.cs:29` | Writes a changed file | Through the service |

Around it:

| Place | What changes |
|-------|--------------|
| `Tests/FantasyInformator.Tool.MapGenerator.Tests` | New tests for `GeneratedFolder` and for the new class |
| `.runsettings:37` | A line that leaves out the real service |
| `Tools/FantasyInformator.Tool.MapGenerator/README.md:212` | The table of classes gets the new class and the service |
| `Tools/FantasyInformator.Tool.MapGenerator/README.md:222` | No longer says that `GeneratedFolder` has no tests |

The new tests:

- `GeneratedFolder`: deletes an old file, writes a new file, writes a changed file, skips an unchanged file.
- The new class: only models, only a lookup class, both, and both with a file of the same name.

## Places in the Migrator

`FantasyInformator.Migrator` also uses the disk directly, and `FantasyInformator.Migrator.Tests` holds no tests yet.

| Place | What it does now |
|-------|------------------|
| `DotnetEfRunner.cs:115` | Goes from the program folder up through its parent folders |
| `DotnetEfRunner.cs:119` | Checks whether the project folder exists |
| `MigratorMenu.cs:275` | Checks whether the migrations folder exists |
| `MigratorMenu.cs:281` | Lists the migration files |

A service for files isn't enough to test these two classes completely: `DotnetEfRunner` also starts `dotnet ef`, and `MigratorMenu` also uses the console.

## Places that stay as they are

- `FantasyInformator.Shared/Files/TextFileReader.cs` and `TextFileWriter.cs`: already services that a test can replace.
- `FantasyInformator.Migrator/Program.cs:11`: .NET itself reads `appsettings.json` there.
- `Path.Combine`, `Path.GetFileName` and `Path.GetFullPath`: they only work on the text of a path.

## Open items

1. Our own service, or the package `TestableIO.System.IO.Abstractions` that `WIP_2.spec.md` names?
   - The map generator can't use `ITextFileReader` and `ITextFileWriter`: it references no other project, and they can't list files or load a DLL.
   - ⚠️ The package doesn't load DLLs, so step 2 needs something of our own either way.
2. Does the Migrator get the service too, or only the map generator?
3. The names of the service and of the new class.
