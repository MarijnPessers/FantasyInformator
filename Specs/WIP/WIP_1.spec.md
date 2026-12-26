# implementing the limited-call logic

The design was agreed with Marijn in one planning session. It replaces the earlier design in `WIP_2.spec.md` (waiting files saved by the Database, `PlayerWriteService`, `WaitingFileService`, which only throw `NotImplementedException`). Marijn wants one planning session per area, steps one at a time; ask when something is unclear.

Work through "Work, in order" from top to bottom. The first item without ✅ is the next one. A step's sub-items say where and how it was built.

## Words

- Phases: "start" (steps 1 to 3), "getting limited-call data" (4 to 9), "fetching data" (10 to 12), "securing data" (13), "creating usable data" (14 and 15), "saving the data" (16 to 22), "cleanup" (23 and 24), "waiting data" (25).
- Caller name: the full name of a service method: the full name of its class, a dot and its method name, such as `FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync`. The service builds it from its class and the calling method's name. The caller name is the file name (`<caller name>.json`) and the key in the cache and `LastApiCall`, where the league instance is part of the key too when it is part of the call.
- Timestamp: always a UTC time.
- `ImportedData<T>`: what every service returns, or `null` when it failed. In Shared. It holds `Data` (`IReadOnlyList<T>`), `Timestamp` and `CallerName`: every service call fills it in, limited or not, so its last-call time is always saved. It also holds `LeagueInstanceExternalId`, the league id, empty when the league id isn't part of the call. The caller name and the league id travel with the data from the service, through Logic, to the Database; Logic never needs to know them. Every caller name is made by the extension method `CreateCallerName` on `Type` (in `Shared/Extensions/TypeExtensions.cs`), and every limited caller name is found by `LimitedCallService.FindLimitedCallerInformation`, so the exception, the file and `ImportedData<T>` always get the same one.
- Limited-call: a call that may only be made once per timeout (such as the players call, once a day).
- `[LimitedCall(<timeout in milliseconds>)]`: marks a service method as a limited call and holds its `Timeout`, 1 day when left out (the Sleeper players call: `[LimitedCall]`). It is the only place a limited call is declared; everything else is derived from it.
- The Shared object: the limited-call register, an in-memory object, injected, one per application session. It holds the last-call time per caller name, or per caller name and league instance when the league instance is part of the call, and the caller names that have a waiting file. It follows the `NoticeBoard` pattern, not an event: the interface `ILimitedCallRegister` is in `Shared/SessionRecords/LimitedCalls`, and the class `LimitedCallRegister` in State sends an action on every change, which copies the data into `ApplicationState` (`LastApiCalls` and a new list of waiting caller names).

## Rules that apply everywhere

- A fetch returns a list, `null` when it failed. A save or any other command returns `true` or `false` (written in `.claude/claude.coding.local.md:26`).
- Any failure of a database call (an exception) pins a Critical notice, generic for all database calls, so the application is marked broken. A failed save (`DbUpdateException`) pins an Error notice instead.
- A read that expects exactly 1 result: 0 results gives a Critical notice; more than 1 uses the first and pins an Error notice. (The `LastApiCall` read always gives a time: see step 7.)
- Only external calls (API and database) get a generic try wrapper that catches timeouts and cancels, pins a Warning notice, and returns `null` or `false`, depending on the call.
- `LimitedCallException` is the only exception that is neither turned into a notice nor into `null`. It holds the caller name. It lives in Shared. It has no constructor without a caller name (CA1032 is off in `.editorconfig` for that reason). A test checks that.
- Every service call returns `ImportedData<T>` or `null`. The method that makes it fills the timestamp: the file's timestamp when the data came from a file, else `DateTime.UtcNow`.
- Notices get a new field `Data` (a string, nearly always `null`). The Error page shows it as a block below the lowest block (like the exception and stack trace). Each block (exception, stack trace, data) gets a copy icon at the top right, and there is a clickable copy icon behind the trace ID; each puts its content on the clipboard (the icon Claude's chat shows on code blocks).
- ✅ Each call has one last-call time. When the league instance is part of the call, such as getting the fantasy teams, it has one per league instance. The time is saved with the league id, empty when there's no league.
- The last-call time of every call, limited or not, is saved with its data and loaded at startup (see "C. Startup"). Only a limited call requires it: without it the call isn't made (steps 4 to 9). An ordinary call is made with or without it.
- No `GetPlayers` after a fetch; only when it is ever needed.
- Work only on the next step. Never suggest anything not needed yet. When a step needs part of a feature, build only that part.

## Settings (`appsettings.json`)

- No limited-call section: `[LimitedCall]` replaces it.
- No locking section: every Logic method locks (see "D. Locking").

## Work, in order

### A. Groundwork

- ✅ `Map` returns its result instead of using `out`: `var mappedPlayers = playersWithPlayerId.Map();` instead of `playersWithPlayerId.Map(out var mappedPlayers);` (`FantasyInformator.Service.Sleeper/Services/PlayerService.cs`).
- ✅ Remove the old stubs that this design replaces (each only throws `NotImplementedException`):
  - `PlayerWriteService.cs` in `Services/Players/` (the `IPlayerWriteService.SaveAllAsync`, players and time in one transaction)
  - `WaitingFileService.cs` in `Services/LimitedCallData/` (`IWaitingFileService`: `WriteOrNullAsync`, `Delete`, `SaveWaitingFilesOrNullAsync`)
  - `SaveAllAsync(players, lastApiCall, cancellationToken)` on the Database `IPlayerService`
- ✅ `[LimitedCall]` with `Timeout` replaces the limited-call settings section.
- ✅ The limited-call register; State copies into `ApplicationState`:
  - ✅ `ILimitedCallRegister`, `LimitedCallRegister`, and the last-call times into `LastApiCalls`
  - ✅ The waiting caller names
- ✅ `LimitedCallException` in Shared.
- ✅ The generic try wrapper for external calls: `ExternalCallHandler` in `Shared/ExternalCalls`, used by the API calls and every database call (`GetAll`, `SaveAll`, `LoadLastCallTimeAsync`). It catches only specific exceptions: a timeout or cancel (`OperationCanceledException`, Polly's `TimeoutRejectedException`) gives a Warning notice, a `DbException` a Critical notice, each with `null` or `false`. A failed save (`DbUpdateException`) gives an Error notice with `false`. Any other exception throws on to `UncaughtExceptionBehavior`.
- ✅ The generic database failure handling (Critical notice): the `DbException` catch in `ExternalCallHandler`.
- ✅ `Notice.Data`, the Data block on the Error page, and the copy icons.
- ✅ Replace the tuple with `ImportedData<T>`: the services, Logic and `SaveAllAsync` on the Database `IPlayerService`.

### B. Steps of a fetch (`ImportAllPlayersAsync`; "players" is a placeholder, any limited-call data works the same, so make it generic)

#### Start

1. ✅ A state handler calls `ImportAllPlayersAsync` in Logic (`FantasyInformator.Logic/Services/Players/PlayerLogic.cs`). It returns `true` or `false`, never a list. On `false` the handler does nothing; a notice has already been pinned.
2. ✅ Logic calls a method on a service, here the Sleeper player service. It gets `ImportedData<T>` or `null` back; on `null` Logic returns `false`. The service can throw `LimitedCallException`. Logic doesn't know which calls are limited-call.
3. ✅ A service based on `ExternalDataService` goes to step 12 (the external call). A service based on `LimitedCallService` checks whether its method has `[LimitedCall]`. No: a Critical notice and `null` back. Yes: step 25, then step 4.
   - ✅ The generic tuple method, steps 3, 4 and 5 (Services)
   - ✅ The call to step 25

#### Getting limited-call data

4. ✅ The service reads the last-call time of its caller name from the Shared object. Found: go on to step 10. Not found: step 5.
5. ✅ The service throws `LimitedCallException` with its caller name.
6. ✅ The proxy (`LimitedCallProxy`, between Logic and each Sleeper service) catches it and calls the Database (a command, `true` or `false`: `LoadLastCallTimeAsync`) with that caller name.
   - ✅ Steps 6, 8 and 9: `LimitedCallProxy` (Logic)
7. ✅ The Database reads the caller name's `LastApiCall` record. `CallerName` is the key, together with the league instance when it is part of the call, so there is at most one. Found: use its time. None: use `DateTime.UtcNow` minus 1 year, without making a record.
   - ✅ Steps 6 to 8: `LastApiCallService.LoadLastCallTimeAsync` (Database)
8. ✅ The Database puts that time in the Shared object and returns `true`. When the read fails, the Database pins a Critical notice (see "Rules that apply everywhere") with the database's exception, and returns `false`; the proxy then pins nothing and returns `null`, so Logic returns `false`.
9. ✅ Only after `true`: the proxy calls the service again, without a try. A second `LimitedCallException` can only come from a bug, so it throws: no catch, no notice, no text.

#### Fetching data

10. ✅ The service reads the `Timeout` of its method's `[LimitedCall]` and compares it with the time since the cached last-call time.
11. ✅ Smaller than the timeout: the service pins a Warning notice saying how long is left before an attempt can be made, and returns `null`.
    - ✅ The text is in Shared's `Texts.resx`.
12. ✅ Otherwise: the external service call. It returns the answer text unchanged; nothing reads it yet. 12alt: an answer outside the 200 range gives an Error notice, and the service returns an empty list with a timestamp; everything goes on as normal from step 13. An empty list is never an error.
    - ✅ With the HTTP client and the `Sleeper` setting `BaseUrl`
    - ✅ Step 12alt

#### Securing data

13. ✅ Right after the answer, before reading or mapping it, the service writes `<caller name>.json`, minified: an `ImportedData<string>` with `Data` (the answer text exactly as received, every field included), `Timestamp` (the time of the answer), `CallerName` `null` and `LeagueInstanceExternalId` empty. It adds the caller name to the waiting list in the Shared object. When the write fails: a Critical notice that holds the JSON in `Data`, and `null` back. Reason: the mapper may be the thing that fails, so the data must be on disk first.

#### Creating usable data

14. ✅ The service reads the answer text (such as JSON into the Sleeper models) and maps it to models. When reading or mapping fails: an Error notice, `null` back, the file stays.
15. ✅ The service returns `ImportedData<T>`: the list, the timestamp, its caller name and the league id, empty when there's no league.

#### Saving the data

16. ✅ Logic passes the `ImportedData<T>` to a save on the Database.
    - ✅ Logic calls `SaveAllAsync` on the Database `IPlayerService`.
17. ✅ The Database takes the caller name from `ImportedData<T>.CallerName` and the league id from `ImportedData<T>.LeagueInstanceExternalId`. It always saves the last-call time under both, for ordinary calls too.
18. ✅ It reads all existing records of that model.
19. ✅ It maps the received models to database models, foreign keys included. Per database model it finds the stored one with the same unique key, and puts it in `databaseModelsToAdd` (none stored), `databaseModelsToUpdate` (different values; it gets the stored `Id`) or nowhere (same values). The models get no tracking state; nothing is deleted.
    A referenced entry that isn't found, such as NFL team `"KC"`: an Error notice naming it, the save stops with `false`, the file stays.
    - ✅ `EntityMapContext` holds the foreign keys by unique key of referenced tables (such as `typeof(NflTeamDb)` → `"KC"` → its `Id`), handed in before mapping; a mapper reads them with `TryFindId`. Nothing calls it yet.
    - ✅ Each mapper's own `Map` (was `CreateCopy`) gets the context; `EntityMapper` hands it on as `EntityMapContext`. The base classes' public `Map(x, context)` is now `MapWithNavigationProperties`.
    - ✅ MapGenerator writes a `.Map(context)` for a list (`GeneratedFiles.cs`); `PlayerService`, `FantasyTeamService` and `OwnerService` use it
    - ✅ `PlayerMapper` sets `CurrentNflTeamId`; `MapContext` skips a navigation property whose Id is found
    - ✅ `ImportedDataService` loads the NFL teams before mapping (replaces `LoadForeignKeysAsync`)
    - ✅ `DatabaseModelComparer` finds the stored database model by unique key (replaces `FindExistingDatabaseModels`)
    - ✅ `ImportedDataService` puts each database model in its list (replaces `SetTrackingStates`)
    - ✅ `DatabaseModelComparer.ValidateForeignKeys` pins an Error notice with the missing unique keys, and the save stops with `false`
20. ✅ It writes those records and the `LastApiCall` time under `CallerName` and `LeagueInstanceExternalId` (the provided timestamp, never "now", so old files keep their own time) in one transaction:
    - ✅ Saving the `LastApiCall` time: `LastApiCallService.SaveAsync` (Database)
    - ✅ The transaction: `ImportedDataWriteService.SaveAllAsync` (Database)
    - ✅ The method returns `true`: commit
    - ✅ The method returns `false` or throws: revert everything
21. ✅ Just before the commit, inside the transaction, it puts the timestamp in the Shared object. When that fails: everything is reverted, and the Error notices of step 22. When the commit itself fails, the Shared object keeps the new timestamp.
    - ✅ `LastApiCallService.SaveAsync` (Database)
22. ✅ The Database returns `true` to Logic. It knows nothing of the file. When the save fails: a notice for what failed (the data, the last-call time or the Shared object), then an Error notice that the save did not work. Logic returns `false`, the file stays, the timestamp is not updated.
    - ✅ What failed: `ExternalCallHandler` (Shared) for both saves, `LimitedCallRegister.SetLastCallTime` (State) for the Shared object
    - ✅ The save did not work: `ImportedDataWriteService.PinImportNotSaved` (Database)

#### Cleanup

23. ✅ Logic calls a cleanup on the service for the same caller name. The service deletes the file and removes the caller name from the waiting list in the Shared object. When the delete fails: a Warning notice; the caller name stays on the waiting list and the outcome stays `true`.
    - ✅ The cleanup on the service
    - ✅ The call in `ImportAllPlayersAsync`
24. ✅ Logic returns `true`.

#### Waiting data

25. ✅ (Limited-call only, between steps 3 and 4.) The service looks for `<caller name>.json` in `LimitedCallDataFolder`.
    - Found: a Warning notice that waiting data is going to be saved, with how old the data is, so we can tell if a new fetch is needed afterwards. Read the file and go on to step 14 with its data and `Timestamp`. The cache check and the interval check are skipped.
    - Not found: step 4.
    - Found but unreadable (broken JSON): an Error notice with the file content in `Data`, `null` back, the file stays. Every fetch fails the same way until someone fixes the file. This is on purpose.

### C. Startup

- Once the database answers, and before the check for waiting files, startup loads the saved last-call times of all calls, limited or not, into the Shared object.
- `StartUpAsync` in Logic (`FantasyInformator.Logic/Services/Startup/StartupLogic.cs`) also checks for waiting files once the database answers, with one check in Shared for all services: `UnsavedLimitedCallDataChecker`. It knows the possible file names from `LimitedCallerNames` (reflection over `[LimitedCall]`).
- The caller names that have a file go in the Shared object (and so in `ApplicationState`). A Warning notice is pinned per file found.
- The unsaved-data screen shows the user which data is still waiting to be saved. Fetching that data again then saves it (step 25).
- When the database wake-up fails the app is killed; do nothing special.

Built:

- ✅ Loading the last-call times: `LastApiCallService.LoadAllAsync` (Database), called by `StartupLogic.LoadLastCallTimesAsync` (Logic)
- ✅ The startup file check: `UnsavedLimitedCallDataChecker` (Shared)
- ✅ `StartUpAsync` extended (Logic)

### D. Locking

- Two runs of the same Logic method must not run at the same time (a second fetch could find the file the first is still saving).
- `MethodLockProxy` (Logic), a wrapper around each Logic class, locks every method State calls, reads too. The Logic classes need nothing for it: no base class, no attribute, no extra line.
- Each method has its own lock, a `SemaphoreSlim(1, 1)`, shared by all browser tabs. The lock opens when the method ends, also when it throws.
- A Logic method never calls another Logic method, so no run ever waits for itself.

To build:

- ✅ Remove `[RunParallel]`: from the Logic methods, plus `RunParallelAttribute` (Shared) and its test
- ✅ The skeleton of `MethodLockProxy`, which replaces the skeleton `RunParallelProxy` (Logic)
- ✅ `MethodLockProxy`
- ✅ Putting it around each Logic class: `LogicServiceCollectionExtensions` (Logic)

### E. Tests

- ✅ The lock test: a test checks that `AddLogicServices` puts a `MethodLockProxy` around every Logic class. Write it after everything is implemented.
- A whole-flow test that goes through each scenario (integration tests with a fake file system and EF's InMemory database; see `WIP_2.spec.md` for that earlier plan).

### F. Other work

- ✅ The read-1 rule (see "Rules that apply everywhere").
- ✅ `UncaughtExceptionBehavior` (State): S2221 is off for that one file in `.editorconfig` (it stays on everywhere else), instead of a `[SuppressMessage]` on `Handle`.
- ✅ The Error page shows the stack where the exception was thrown, or `Notice.StackTrace` (the stack where the notice was made) when there is no exception or it has no stack (`Error.razor.cs:48`).
- ✅ A screen that shows the waiting data.
- An attribute on a database model (table) that makes a save read only the Ids it needs from that table, such as the 40 players of an imported fantasy team, instead of the Ids of the whole table (`GetKeyMappingsAsync` in `FantasyInformator.Shared/Database/BaseDatabaseReadService.cs`). How is decided later.

## Done in an earlier session

- The App background is Sleeper's dark base color. The Error page shows a `Notice` (header, message, request ID, time, action name, exception, stack trace) and `MainLayout` shows it when `ApplicationState.IsBroken`. `Notice.ActivityName` was renamed `ActionName`.
- How the Sleeper pages were saved and screenshotted: `Specs/persistent/style.spec.md`.

## Suggested skills

- `mattpocock-skills:codebase-design` for the generic parts (the tuple method, the lock wrapper).
- `mattpocock-skills:tdd` for the whole-flow test.
