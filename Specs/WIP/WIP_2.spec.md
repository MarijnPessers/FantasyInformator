# Integration tests for limited-call data

## Do first

- ✅ Give Claude access to make screenshots.
- Claude can open the page with players, teams and so on.

## Currently working on

This is way too complex. First find a design that is a lot simpler and still good enough, then refactor all of it. When the database is down, the app doesn't even start (the wake-up call at startup fails), so writing files to save later barely helps.

### Still to implement

- ✅ A "Application is broken" page. `MainLayout` shows it, in place of the pages, when `ApplicationState.IsBroken` is true. It shows the message of `BreakingNotice` and its tracking information, such as the trace ID. It is the `Error` page, which takes the notice as a parameter.
- At startup, the wake-up call saves the waiting files into the database. When that fails, a Critical notice is pinned, so the application is marked broken, instead of the application going on.
- The Database only pins the Critical notice. State decides what happens with it: `PinNoticeHandler` marks the application broken (done). Nothing pins a Critical notice yet.
- `ApplicationState.LastApiCalls` holds the last-call times from the `LastApiCalls` table, so they aren't read from the database again while they are in the state. Nothing fills it yet. A limited call isn't made when its last-call time isn't in the state. Logic knows which calls have a record, and asks for those when needed.
- ❌ Not known: where the limited calls are listed. `SharedSettings.LimitedCallDataNames` (`["Players"]`) was only proposed below, not built.

### Done, to be reconsidered in the refactor

- Each of these methods throws `NotImplementedException`:
  - `SaveAllAsync(players, lastApiCall, cancellationToken)` on the Database `IPlayerService`.
  - `IPlayerWriteService.SaveAllAsync` in `Services/Players/PlayerWriteService.cs`: players and time in one transaction.
  - `IWaitingFileService` in `Services/LimitedCallData/WaitingFileService.cs`: `WriteOrNullAsync`, `Delete` and `SaveWaitingFilesOrNullAsync`.

### Proposed, not built

- A generic skeleton in `Services/LimitedCallData/` that replaces `PlayerWriteService` and `WaitingFileService`: `LimitedCallFile<TModel>` (a `LastApiCall` and the models), `ILimitedCallFileService` (write, find, read and delete files) and `ILimitedCallDataService` (`SaveAllAsync<TModel>` and `SaveWaitingFilesOrNullAsync<TModel>(callName)`).
- `SharedSettings.LimitedCallDataNames`, `["Players"]` in `appsettings.json`. Logic checks it before a fetch. ❓ Whether "general" means the `Shared` section.
- New Database README sections under "Handling limited-call data":
  - Which data is limited-call data: the setting above.
  - Are there waiting files: the cache holds `HasWaitingFiles` (missing: read the folder; `false` after the last file is saved and deleted; `true` when a file stays) and `FileAddingInProgress` (while `true`, every other call waits).
  - Getting the last fetch time: the time in the newest waiting file's name, else `LastApiCall`. That works even when the database is down.

### Found

- `IDatabaseWriteService.SaveAll` saves one model class per transaction, so players and `LastApiCall` can't be saved together with it.
- `CallName` is the key of `LastApiCall`, but no call name is used yet. The players call needs one, and its `CalledAtUtc` must be updated on each save.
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
