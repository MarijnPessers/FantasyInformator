# Integration tests for limited-call data

## Currently working on

This is way too complex. First find a design that is a lot simpler and still good enough, then refactor all of it. When the database is down, the app doesn't even start (the wake-up call at startup fails), so writing files to save later barely helps.

### Done, to be reconsidered in the refactor

- Each of these methods throws `NotImplementedException`:
  - `SaveAllAsync(players, lastSleeperCall, cancellationToken)` on the Database `IPlayerService`.
  - `IPlayerWriteService.SaveAllAsync` in `Services/Players/PlayerWriteService.cs`: players and time in one transaction.
  - `IWaitingFileService` in `Services/LimitedCallData/WaitingFileService.cs`: `WriteOrNullAsync`, `Delete` and `SaveWaitingFilesOrNullAsync`.

### Proposed, not built

- A generic skeleton in `Services/LimitedCallData/` that replaces `PlayerWriteService` and `WaitingFileService`: `LimitedCallFile<TModel>` (a `LastSleeperCall` and the models), `ILimitedCallFileService` (write, find, read and delete files) and `ILimitedCallDataService` (`SaveAllAsync<TModel>` and `SaveWaitingFilesOrNullAsync<TModel>(callName)`).
- `SharedSettings.LimitedCallDataNames`, `["Players"]` in `appsettings.json`. Logic checks it before a fetch. ❓ Whether "general" means the `Shared` section.
- New Database README sections under "Handling limited-call data":
  - Which data is limited-call data: the setting above.
  - Are there waiting files: the cache holds `HasWaitingFiles` (missing: read the folder; `false` after the last file is saved and deleted; `true` when a file stays) and `FileAddingInProgress` (while `true`, every other call waits).
  - Getting the last fetch time: the time in the newest waiting file's name, else `LastSleeperCall`. That works even when the database is down.

### Found

- `IDatabaseWriteService.SaveAll` saves one model class per transaction, so players and `LastSleeperCall` can't be saved together with it.
- `CallName` is the key of `LastSleeperCall`, but no call name is used yet. The players call needs one, and its `CalledAtUtc` must be updated on each save.
- ❓ Open: how a waiting file of another call finds its model class.
- `IPlayerLogic.FetchAllPlayersAsync` throws `NotImplementedException`. In the tests, NSubstitute fakes Sleeper's `IPlayerService`; the Database save runs for real with `MockFileSystem` and EF's InMemory database.
- "Saving waiting files" already starts with `SELECT 1` and reads no file when that fails.
- The general names: write-ahead log, and store-and-forward for the retry.
- No package does the whole flow. For the disk part: `DiskQueue` 1.7.4 (.NET Standard 2.0, runs on .NET 10), `ModernDiskQueue` 4.0.0 (`net10.0`), `Bielu.PersistentQueues` (beta). Licenses not checked.

## Goal

Integration tests, no unit tests, in `Tests/FantasyInformator.Tests`, that play every scenario of "Handling limited-call data" in `FantasyInformator.Database/README.md`.

## Stand-ins

- A fake file system: the code gets `IFileSystem` injected; the app registers `FileSystem`, the tests `MockFileSystem` (`TestableIO.System.IO.Abstractions`).
- EF's InMemory database.
- Faked data, such as a players list.

## Open items

1. ✅ Choose the fake file system.
2. Saving limited-call data: scenarios 1 to 5.
3. Reading limited-call data: scenarios 1 to 3.
4. Any other call.
5. Saving waiting files: scenarios 1 to 3.
6. Edge cases: cancelled call and timeout.
7. After the tests: check that everything the scenarios need is in place, for example a save of player data to the database.
