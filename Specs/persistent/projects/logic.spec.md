# FantasyInformator.Logic

What this project does and how it works, so the code needs no analysis. Only the lines under "Rules" are rules.

`explanations/logic.spec.md` holds explanations of this code that worked for Marijn. Skip it, unless Marijn asks for an explanation; then read `explanations/general.spec.md` first.

[[_TOC_]]

## What it does

State's handlers call Logic. Logic calls the Sleeper services and the Database, and decides when to save. Each class has an interface in the same file, which State uses:

| Class | What it does |
|-------|--------------|
| `StartupLogic` | Wakes the database, loads the last-call times, and checks for unsaved limited-call data. |
| `PlayerLogic` | Imports all players: gets them from Sleeper, saves them, then deletes the data file of the limited call. `GetAllPlayersAsync` only throws `NotImplementedException`. |
| `SeasonLogic` | Imports the current season and week from Sleeper and saves it; an import without a season returns `false`. Also returns all seasons from the database. |
| `OwnerLogic` | Returns all owners from the database. |

## How it works

### The two proxies

A proxy takes the place of a real object. Whoever asks for the interface gets the proxy, with the real object inside. .NET sends every call on the proxy to its `Invoke`; our code there calls the real object.

- `LimitedCallProxy` (`LimitedCalls/`) is around each Sleeper and Nflverse service. It calls the service. When that throws `LimitedCallException`, the last-call time isn't known yet: the proxy lets the Database load it and calls the service again. When the load fails, it returns `null`. A second `LimitedCallException` is thrown on. It is in Logic because it needs both the service and the Database.
- `MethodLockProxy` (`Locks/`) is around each Logic class. It makes a second run of a method wait until the first one ends. `RunMethodWithLockAsync` gets the lock of the called method, waits for it, runs the method, and opens the lock, also when the method throws.

One import goes through both: State → `MethodLockProxy` → `PlayerLogic` → `LimitedCallProxy` → `PlayerService`.

### How the proxies get in place

All in `Extensions/LogicServiceCollectionExtensions.cs`:

1. `AddLogicServices` registers everything, then calls `WrapInLimitedCallProxies` for the Sleeper project and for the Nflverse project, then `WrapInMethodLockProxies`.
2. Both hand `WrapInProxies` the list of registrations, a project, and a nameless method that makes one proxy.
3. `WrapInProxies` goes through the whole list. It replaces each registration whose interface is in that project with a new one: make the real object, then put it in a proxy. No object is made yet.
4. When someone asks for the interface, .NET follows the new registration and hands over the service provider.

`LimitedCallProxy` needs the service provider to get the database service. `MethodLockProxy` needs only the real object, so its nameless method calls that input `_`.

## Design choices

- Knows: Domain, Shared, Sleeper, Nflverse and Database.
- Used by: State.
- Proxies made with .NET's `DispatchProxy`. Why: the classes inside need nothing for it, no base class, no attribute and no extra line. The method lock replaces an earlier design with a `[RunParallel]` attribute and a base class with `LockAsync`.
- `LimitedCallProxy` is in Logic. Why: the Sleeper project can't reach the Database project, and Logic uses both.
- One loop, `WrapInProxies`, for both proxies. Why: only the project to look in and the proxy to make differ.
- The word "proxy" in the names. Why: they derive from `DispatchProxy`. Marijn chose it over "handler" and "wrapper".
- One lock per method, shared by all browser tabs. Why: a second import could find the data file the first one is still saving.
- One `RunMethodWithLockAsync` for all methods, with and without data. Why: a `Task` with data is also a `Task`, so a method without data can use the same code; its result is ignored.
- A cancelled run waits its turn too; the wait gets no cancellation token. Why: the run then stops at its first call to a service or the database, which already pins a notice about it. Stopping the wait would throw instead.
- An alias per service in `GlobalUsings.cs`, such as `ISleeperPlayerService`. Why: Database and Sleeper both have an `IPlayerService`.

## Rules

- Every method called by State waits for its own previous run, also one from another browser tab. `MethodLockProxy` does this; the method itself needs nothing for it.
- `LimitedCallProxy` wraps every Sleeper and Nflverse service, `MethodLockProxy` every Logic class.
- `AddLogicServices` does this after all registrations. It wraps only services registered by an interface of their own project.
