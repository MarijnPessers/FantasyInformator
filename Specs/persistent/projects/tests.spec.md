# FantasyInformator.Tests

Read `solution.spec.md` too. It holds the rules that count for every project.

Read `Tests/FantasyInformator.Tests/README.md` too. It holds the flows, how to write a flow test, what each test starts with, and how to add a call to Sleeper. This spec only adds to it.

[[_TOC_]]

## What it does

It sends an action through the real State, Logic, Shared, Database and Service code, and checks the notices, the state, the database, the files and the transaction afterwards.

| Part | What it does |
|------|--------------|
| `Flows/FlowTests` | The base of each test class. Makes the stand-ins and the services before each test, disposes them after it, and holds the methods that more than one test class uses. |
| `Flows/ImportAllPlayersActionTests` | `PlayerState.ImportAllPlayersAction`: the import of a limited call. |
| `Flows/ImportSeasonActionTests` | `SeasonState.ImportSeasonAction`: the import of an ordinary call. |
| `Flows/StartUpActionTests` | `DatabaseState.StartUpAction`: the start of the application. |
| `StandIns/` | What replaces the outside of the application, or wraps a real service: see "Stand-ins". |
| `MSTestSettings.cs` | Runs the tests in parallel, per test method. |

## How it works

### Making the services

`FlowTests.Initialize` runs before each test:

1. It makes the stand-ins. Each test has its own, so tests never share an answer, a file or a table.
2. It calls `AddStateServices`, as the app does, with settings that are made up: a base address, a Sleeper username and a data folder.
3. It registers the stand-ins over the real services: the last registration of an interface wins. The Sleeper HTTP client stays the real one, but its web calls go to `SleeperStandIn`.
4. It wraps the limited-call register, the store and the Sleeper player service: `WrapService` makes the real service and hands it to the wrapper. Unless a test asks for something else, the real service does the work.
5. It makes `Session`, the user session of the test.

The store and the player service are wrapped when a user session first uses them. So a test sets `FailsOnUpdate` and `UsesPlayerServiceWithoutLimitedCall` before it sends its first action.

`Cleanup` disposes every user session, the services and `SleeperStandIn`.

### Stand-ins

| Stand-in | Replaces | What a test can make it do |
|----------|----------|----------------------------|
| `SleeperStandIn` | The web calls of the Sleeper HTTP client | See "Web calls". |
| `DatabaseStandIn` | The context factory: it gives EF's InMemory database | See "Database". |
| `TransactionListener` | Nothing: it joins the transaction around a save | See "Transactions". |
| `TextFileStandIn` | `ITextFileReader` and `ITextFileWriter` | `RefusesWrite` and `RefusesDelete`: an `IOException`. |
| `DatabaseWakeUpService` in `FlowTests` | `IDatabaseWakeUpService`, made with NSubstitute | Give back `false`, as when the database doesn't answer. |
| `LimitedCallRegisterStandIn` | Nothing: it wraps the real register | `StateStandIns.KeepsLastCallTimeOut`: say that a last-call time is set, without setting it. |
| `StoreProxy` | Nothing: it wraps the real store | `StateStandIns.FailsOnUpdate`: throw when a save puts its last-call time in the state. |
| `PlayerServiceWithoutLimitedCall` | The Sleeper `PlayerService` | `UsesPlayerServiceWithoutLimitedCall`: use a player service whose method has no `[LimitedCall]`. |

Two classes in `StandIns/` replace nothing:

- `SleeperAnswers` makes the answer texts of Sleeper from players or a season.
- `TestCallService` has one limited and one ordinary call, both with made-up names. It is never registered or called. The start of the application only loads last-call times of caller names it finds in the code, and it finds these two.

### Web calls

| Method of `SleeperStandIn` | What a web call gets |
|----------------------------|----------------------|
| `SetAnswer` | Status 200 with a text |
| `SetAnswerThatWaits` | The same, but only after `ReleaseAnswer` |
| `SetFailedStatus` | Status 500 |
| `SetTimeout` | What an HTTP client throws after its timeout: `TaskCanceledException` |
| `SetNoConnection` | What an HTTP client throws without internet: `HttpRequestException` without a status code |
| `SetCancelledCall` | The import is cancelled during the web call: `OperationCanceledException` |

`CallCount` holds the number of web calls, and `CalledAtUtc` the time of the last one.

`SetAnswer` and `SetAnswerThatWaits` of `FlowTests` also keep the text in `RawData`, so a test can compare it with the data file.

### Database

- `MakeReadFail<Player>()` makes every `Set` of that table throw a `DbException`. A save of a last-call time reads its table first, so after `MakeReadFail<LastApiCall>()` that save fails too.
- `MakeSaveFail<Player>()` makes every save with a player in it throw a `DbUpdateException`. `MakeSaveWork<Player>()` ends that.
- `SavedExternalIds` holds the external id of everything that was part of a save, failed saves included. It shows that an unchanged player isn't saved again. `ForgetSavedExternalIds` empties it.
- This project can't use the database models, because they are internal. So `DatabaseStandIn` finds a database model by its name: the name of the model with `Db` behind it.

### Transactions

The InMemory database never undoes a save. After a failed import, the saved players are still in its tables. So a test never checks the tables to see whether a save was undone: it checks `TransactionListener`.

1. At each save, `DatabaseStandIn` lets the listener join the transaction around it. It joins each transaction once.
2. `IsCompleted` or `IsUndone` becomes `true` when the transaction ends.
3. `FailsOnComplete` makes the listener refuse, so completing the transaction throws.

### Checking the result

- `GetSavedPlayersAsync` and `GetSavedLastApiCallsAsync` read through the real Database services in a new user session. So what they load never ends up in the state of the test.
- `StoreLastCallTimeAsync` uses a new user session too. So the time is in the database, but not in the state of the test.
- `AssertFailureAndImportNotSavedPinned` checks for exactly two notices: what failed, then "Import not saved".

### Two imports at the same time

The method locks of Logic are shared by all user sessions, so also by all tests that run at the same time. An import waits until the import of another test ends.

- `SleeperStandIn.Dispose` lets an answer that still waits arrive. Otherwise a failed test would keep the lock, and every other import would wait forever.
- An import that has started puts a last-call time in the state of its own session before its web call. That is how the test of two sessions sees that the second import hasn't started.

## Design choices

- The database is EF's InMemory database, and the transaction has its own listener. Why: the InMemory database never undoes a save.
- The wake-up has a stand-in. Why: the InMemory database can't run SQL.

## Rules

- Only flow tests, no unit tests.
