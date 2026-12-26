# FantasyInformator.Logic

Read `solution.spec.md` too. It holds the rules that count for every project.

Read `FantasyInformator.Logic/README.md` too. It holds which projects Logic knows and which use it, how to call a Logic class, what a method gives back, when a run waits, and how to register Logic. This spec only adds to it.

[[_TOC_]]

## What it does

It holds the imports, the reads and the steps at startup that State asks for, and calls the services of Sleeper, Database and Shared for them. It registers Service.Nflverse, but calls nothing of it.

| Part | What it does |
|------|--------------|
| `Services/Startup/StartupLogic` | Wakes the database, loads the last-call times, and checks for unsaved limited-call data. |
| `Services/Nfl/SeasonLogic` | Imports the current season and week from Sleeper, and gets all seasons from the database. |
| `Services/Players/PlayerLogic` | Imports all players from Sleeper. |
| `Services/FantasyTeams/OwnerLogic` | Gets all owners from the database. |
| `LimitedCalls/LimitedCallProxy` | Stands between Logic and a service of Sleeper or Nflverse. When a last-call time isn't known, it has Database load that time and calls the service again. |
| `Locks/MethodLockProxy` | Stands between State and a Logic class. It makes a second run of a method wait until the first one ends. |
| `Extensions/LogicServiceCollectionExtensions` | `AddLogicServices`: registers everything and puts the proxies in place. |
| `GlobalUsings.cs` | The alias of each Database and Sleeper service that Logic uses. |

## How it works

### Logic classes

Each Logic class has its interface in the same file, and State uses that interface. A Logic class pins no notice and catches no exception. The service it calls pins the notice. An exception that the service doesn't catch throws on.

| Method | What it does | Called by, in State |
|--------|--------------|---------------------|
| `WakeUpDatabaseAsync` | Gives back what `WakeUpAsync` of Database gives back. The database gives an error or doesn't answer in time: Database pins an Error notice, and `false`. | `StartUpHandler`, as its first step |
| `LoadLastCallTimesAsync` | Has Database put the saved last-call time of every API call that still exists in the limited call register. A failed read: a notice from "External calls" in `shared.spec.md`, and `false`. | `StartUpHandler`, when the database is awake |
| `CheckForUnsavedLimitedCallDataAsync` | Runs `UnsavedLimitedCallDataChecker`: see "Limited calls" in `shared.spec.md`. | `StartUpHandler`, when the database is awake |
| `ImportSeasonAsync` | See "Import the season". | `ImportSeasonHandler`, and `LoadAllSeasonsHandler` when the database holds no seasons |
| `GetAllSeasonsAsync` | Gets all seasons from the database. | `LoadAllSeasonsHandler` |
| `ImportAllPlayersAsync` | See "Import the players". | `ImportAllPlayersHandler`. Only tests send its action, so the application can't import players yet. |
| `GetAllOwnersAsync` | Gets all owners from the database, without their teams. Kept as an example. | `LoadAllOwnersHandler`. Only tests send its action. |

A read from the database that fails: a notice from "External calls" in `shared.spec.md`, and `null`.

### Import the season

1. It calls `GetStateAsync` of Sleeper's `NflService`. `null`: stops with `false`. The service has pinned the notice.
2. It gives the whole `ImportedData<Season>` to `SaveAllAsync` of Database's `SeasonService`, which saves the season together with the last-call time, and gives back `true`. A failed save: Database pins the notice, and `false`.

### Import the players

1. It calls `GetPlayersAsync` of Sleeper's `PlayerService`. That is a limited call: its steps and notices are under "Limited calls" in `shared.spec.md`. `null`: stops with `false`.
2. It gives the whole `ImportedData<Player>` to `SaveAllAsync` of Database's `PlayerService`, which saves the players together with the last-call time. A failed save: Database pins the notice, and it stops with `false`. The data file stays, so the next import saves that data without calling Sleeper.
3. It calls `CleanUpLimitedCallData` of the Sleeper service, which deletes the data file, and gives back `true`. A data file that can't be deleted: a Warning notice, and still `true`.

### An import with an empty list

An answer outside the 200 range gives an empty list, with an Error notice: see "External data" in `shared.spec.md`. An answer from Sleeper that is only the word `null` gives one too, without a notice.

Both imports save an empty list like any other. So no season or player changes, only the last-call time.

### The two proxies

A proxy takes the place of a real object. Whoever asks for the interface gets the proxy, with the real object inside. .NET sends every call on the proxy to its `Invoke`, and our code there calls the real object. An exception of the real object reaches the caller unchanged.

One import goes through both: State → `MethodLockProxy` → `PlayerLogic` → `LimitedCallProxy` → Sleeper's `PlayerService`. The Database services have no proxy.

`Invoke` only knows while the program runs which class of data a method gives back. So it makes the version of `InvokeAsync` or `RunMethodWithLockAsync` for that class then. `LimitedCallProxy` keeps each version it made, `MethodLockProxy` makes it again at every call. Both methods are public only because each proxy looks up its own method among its public methods.

### LimitedCallProxy

A service throws `LimitedCallException` when the register doesn't hold the last-call time. That happens when no time is saved for the call yet, because the startup only loads saved times, or when the loading at startup failed.

1. A method that doesn't return `Task<T>`, such as `CleanUpLimitedCallData`: the proxy only passes the call on. The steps below are for the other methods.
2. It calls the service. No `LimitedCallException`: it gives back the answer.
3. After a `LimitedCallException`, it has `LastApiCallService` of Database load the time of the caller name in the exception, with the cancellation token of the call, if it has one. Without a saved time, Database takes the time of one year ago.
4. The load fails: `null`. Database has pinned the notice.
5. It calls the service again. A second `LimitedCallException` throws on.

### MethodLockProxy

1. It finds the lock of the called method, or makes it on first use. Each method of an interface has one lock, for the whole application.
2. It waits until the lock is open.
3. It runs the method on the Logic class and gives back its answer.
4. It opens the lock, also when the method throws.

Only a call through the interface has the lock. A method that calls another method of its own class doesn't go through the proxy.

A cancelled run waits its turn too. It then stops at its first external call, which pins a Warning notice. The wake-up and the data file of a limited call are different: there the `OperationCanceledException` throws on, without a notice.

### Registering

`AddLogicServices` works in this order:

1. It registers Shared, Database, Service.Nflverse, Service.Sleeper and the Logic classes. Each Logic class is made once per user session. Logic has no settings of its own; the settings it gets are for the other projects.
2. `WrapInLimitedCallProxies` puts a `LimitedCallProxy` around each service of Sleeper and of Nflverse.
3. `WrapInMethodLockProxies` puts a `MethodLockProxy` around each Logic class.

Both use `WrapInProxies`. It goes through all registrations and replaces each one whose interface is in the given project. The new registration makes the real object and then the proxy around it, only when something asks for the interface. Both live as long as the old registration said. It leaves these registrations as they are:

- one that isn't registered by an interface
- one whose interface is in another project
- one that is registered with a key
- one that is added after `WrapInProxies` ran

## Design choices

- The proxies are made with .NET's `DispatchProxy`. Why: the classes inside need nothing for it, no base class, no attribute and no extra line. The method lock replaced a design with an attribute and a base class.
- `LimitedCallProxy` is in Logic. Why: the Sleeper project can't reach the Database project, and Logic uses both.
- `LimitedCallProxy` lets a second `LimitedCallException` throw on. Why: the time was just loaded, so it can only come from a bug.
- One loop, `WrapInProxies`, for both proxies. Why: only the project to look in and the proxy to make differ.
- The word "proxy" in the names. Why: they derive from `DispatchProxy`. Marijn chose it over "handler" and "wrapper".
- One lock per method, shared by all browser tabs. Why: a second import could find the data file the first one is still saving.
- One `RunMethodWithLockAsync` for all methods, with and without data. Why: a `Task` with data is also a `Task`, so a method without data can use the same code; its result is ignored.
- The wait for the lock gets no cancellation token. Why: stopping the wait would throw instead of pinning a notice. What a cancelled run does now is under "MethodLockProxy".
- An import with an empty list gives back `true`. Why: an empty list is never an error.
- An alias for each service, such as `ISleeperPlayerService`. Why: Database and Sleeper both have an `IPlayerService`.

## Rules

- Logic never changes data or its tracking state.
- After a failure, the Logic method itself decides whether it stops or goes on.
- To save imported data, give the whole `ImportedData<T>` to `SaveAllAsync` of the Database service, never only its `Data`. Why: only then is the last-call time saved too.
- Collect all data of an import first, then save it with one call. Why: each save reads its own table and the Ids of the tables its data points to again. For example, saving 40 fantasy teams one by one reads all fantasy teams and the Ids of all league instances 40 times; saving them in one list reads them once.
- Never call a Logic method from another Logic method. Why: a method that ends up calling itself this way waits for its own lock forever.
- A Logic method returns `Task` or `Task<T>`. `MethodLockProxy` can't run any other.
- Register a new Logic class by its interface in `AddLogicServices`, above the lines that put the proxies in place.
- Give a service of Database, Sleeper or Nflverse its alias in `GlobalUsings.cs` when Logic first uses it. The alias starts with the name of the project: `IDatabaseOwnerService` for the `IOwnerService` of Database. A service whose name already starts with it, such as `IDatabaseWakeUpService`, gets an alias with the same name.

## Questions for Marijn

Remove a question when it is answered, and put the answer in the part where it belongs.

1. ❓ Must a second browser tab see that the first one just imported the players? Each tab has its own limited call register, filled at its startup. When both tabs are open and the first one imports the players, the second one still has the old last-call time. So it can call Sleeper again on the same day.
2. ❓ Why does a read, such as `GetAllSeasonsAsync`, wait for its previous run too? The written reason for the lock, the data file, is only about imports. The answer belongs under "Design choices".
3. ❓ Why does Logic decide when something is saved, and not State? The answer belongs under "Design choices".
4. ❓ Is there a reason that `LimitedCallProxy` keeps each version of `InvokeAsync` it made, while `MethodLockProxy` makes its method again at every call?
5. ❓ Can `GetAllOwnersAsync` be deleted, together with its handler and tests? Only tests use it, and `WIP_2.spec.md` says to delete such examples.
