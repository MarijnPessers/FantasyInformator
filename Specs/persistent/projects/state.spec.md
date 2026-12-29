# FantasyInformator.State

Read `solution.spec.md` too. It holds the rules that count for every project.

Read `FantasyInformator.State/README.md` too. It holds the settings, which projects State knows and which use it, and how to use State. This spec only adds to it.

[[_TOC_]]

## What it does

It holds the data for the screen in states, and the actions that change them. The handler of an action calls Logic for the work and puts the result in its state. TimeWarp.State runs the actions: see `timewarp-state.spec.md`.

| Part | What it does |
|------|--------------|
| `Store/<name>State` | The 7 states: see "States". |
| `Store/<name>/` | The actions of that state, each in one file with its handler: see "Actions". |
| `Behaviors/` | `TraceBehavior`, `UncaughtExceptionBehavior`, `StateLockBehavior` and `SpinnerBehavior`, which run around every action: see "Around every action". `StateLocks` holds the lock of each state. `ActionMarker` marks the activity of an action. |
| `MediatorAssembly.cs` | Switches the 4 behaviors on and gives each its order. |
| `Notices/` | `NoticeBoard`: see "Notices". `ToLogLevel`: gives the log level of a severity. |
| `LimitedCalls/LimitedCallRegister` | See "Limited call register". |
| `Abstractions/ISpinnerAction`, `Extensions/SenderSpinnerExtensions`, `Spinners/SpinnerScope` | See "Spinners". |
| `Extensions/StateServiceCollectionExtensions` | `AddStateServices`: see "Registering". |
| `Enums/DatabaseWakeUpStatus` | `NotStarted`, `Waiting`, `Awake` or `Unavailable`. |
| `Settings/StateLoggingSettings` | The setting in the README. |
| `Resources/Texts` | The texts of the two notices State makes itself: "Uncaught exception" and "Last-call time not set". |

## How it works

### States

Each user session has its own states. A page refresh starts a new session, with empty states.

| State | What it holds | Read by |
|-------|---------------|---------|
| `ApplicationState` | `LastApiCalls`: the last-call time per caller name and league. `LimitedCallsWithUnsavedData`. `IsBroken` and `BreakingNotice`. | The App, and `LimitedCallRegister` for the last-call times |
| `DatabaseState` | `DatabaseWakeUpStatus`. The App shows its pages only when it is `Awake`. | The App |
| `NoticeState` | `Notices`: every notice of the session, the oldest first. | The App |
| `SeasonState` | `AllSeasons`: the years of all seasons. `Year`: the picked year. `CurrentWeek`: the current week of the biggest year, also when another year is picked. `CurrentWeekOfYear`: `CurrentWeek` when the biggest year is picked, else 18. | The App. Only tests read the two weeks. |
| `SpinnerState` | `ActiveSpinners`, the oldest first. `IsSpinnerShown`: whether there is one. `ShownSpinner`: the oldest one, whose text is shown. | The App |
| `OwnerState` | `Owners`, and `FocusOwner`, which is `null` when no owner has the Sleeper username of the settings. | Only tests |
| `PlayerState` | `Players`. | Only tests |

### Around every action

Each action goes through these behaviors, from the outside in. The behaviors of TimeWarp itself sit in between: see "Behaviors" in `timewarp-state.spec.md`.

1. `TraceBehavior`, order 0, starts an activity with the name of the action. An action that is sent while another action runs stays in the trace of that action. Any other action starts a new trace, also when an activity runs that isn't from an action.
2. `UncaughtExceptionBehavior`, order 50: see "Uncaught exceptions".
3. `StateLockBehavior`, order 250: see "The state lock".
4. `SpinnerBehavior`, order 500: see "Spinners".

### Uncaught exceptions

When an action throws, `UncaughtExceptionBehavior` pins a Critical notice, such as "StartUpAction threw System.NullReferenceException, which nothing caught." That marks the application broken. The action then ends normally, so:

- Whoever sent the action doesn't see that it failed, and goes on. When `LoadAllSeasonsAction` throws, `StartUpHandler` that sent it doesn't notice.
- What the handler had already changed stays in the state.

Two cases are different:

- A cancel (`OperationCanceledException`) that nothing caught is an exception like any other, so it breaks the application too. A cancel while the action waits for the state lock is one. The App never cancels: it sends every action with `CancellationToken.None`.
- An exception of `PinNoticeAction` or `MarkApplicationBrokenAction` throws on, without a notice. When `NoticeBoard` or `LimitedCallRegister` sent `PinNoticeAction`, nothing waits for it, so that exception is lost.

### The state lock

One action at a time runs on a state.

1. `StateLockBehavior` finds the state that the action is nested in. No state: `InvalidOperationException`, so a Critical notice.
2. It takes the lock of that state from `StateLocks`, which makes it at the first action. While another action holds the lock, it waits.
3. It runs the action.
4. It opens the lock, also when the action throws.

Each user session has its own locks. So two browser tabs never wait here, only for the method lock in Logic: see "MethodLockProxy" in `logic.spec.md`.

### States that wait for each other

A handler that waits for another action keeps its own state locked meanwhile. Why that may never become a cycle is in `FantasyInformator.State.Analyzers/README.md`, and how the build checks it is in `state-analyzers.spec.md`. These are the waits that exist now:

| This state waits | For this state | Because | Does the build see it? |
|------------------|----------------|---------|------------------------|
| `DatabaseState` | `SeasonState` | `StartUpHandler` sends `LoadAllSeasonsAction`. | Yes |
| `NoticeState` | `ApplicationState` | `PinNoticeHandler` sends `MarkApplicationBrokenAction`. | Yes |
| `DatabaseState`, `SeasonState`, `PlayerState` | `ApplicationState` | Their handlers call Logic, and Database then sets a last-call time through `LimitedCallRegister`. | No |
| Every state with an `ISpinnerAction` | `SpinnerState` | `SpinnerBehavior` starts and ends the spinner. | No |
| Every state whose handler waits for an action that throws | `NoticeState` | `UncaughtExceptionBehavior` waits until the notice is pinned. | No |

### Actions

When Logic gives back `null` or `false`, the notice about it is already pinned or on its way. The handler pins nothing.

| Action | What its handler does | Sent by |
|--------|-----------------------|---------|
| `DatabaseState.StartUpAction` | See "Startup". | `MainLayout` in the App, once per user session |
| `SeasonState.LoadAllSeasonsAction` | See "Load the seasons". | `StartUpHandler` |
| `SeasonState.ImportSeasonAction` | Has Logic import the season, and leaves the state as it is. So a new season or week shows after the next startup. | `ImportSeasonButton` in the App |
| `SeasonState.ChangeYearAction` | Changes the picked year. It doesn't check whether that year is in `AllSeasons`. | `YearDropdown` in the App |
| `PlayerState.ImportAllPlayersAction` | Has Logic import the players, and leaves the state as it is. | Only tests |
| `PlayerState.LoadAllPlayersAction` | Replaces the players by those of Logic, each with tracking state `Unchanged`. The state already holds players and `Force` is `false`: it does nothing. Logic gives `null`: the players stay. | Only tests. Kept as an example. |
| `OwnerState.LoadAllOwnersAction` | Replaces the owners by those of Logic, and finds the focus owner. Logic gives `null`: both stay. | Only tests. Kept as an example. |
| `NoticeState.PinNoticeAction` | See "Notices". | `NoticeBoard`, `LimitedCallRegister` and `UncaughtExceptionBehavior` |
| `ApplicationState.MarkApplicationBrokenAction` | Sets `IsBroken` to `true` and keeps the notice as the breaking notice. The next Critical notice replaces it. Nothing repairs a broken application, except a new session. | `PinNoticeHandler` |
| `ApplicationState.UpdateLastApiCallsAction` | Adds a last-call time, in place of the one with the same caller name and league. | `LimitedCallRegister` |
| `ApplicationState.UpdateLimitedCallsWithUnsavedDataAction` | Adds a limited call, in place of the one with the same caller name. With `IsSaved` it only removes that one. | `LimitedCallRegister` |
| `SpinnerState.SpinnerStartAction` | Adds a spinner. | `SpinnerBehavior` and `StartSpinnerAsync` |
| `SpinnerState.SpinnerEndAction` | Removes the spinner with that id. | `SpinnerBehavior` and `SpinnerScope` |

### Startup

What each Logic method does, and its notices, is under "Logic classes" in `logic.spec.md`.

1. The status becomes `Waiting`.
2. It has Logic wake the database. `true`: the status becomes `Awake`. `false`: it becomes `Unavailable`, and startup stops. An exception: the status stays `Waiting`.
3. It has Logic load the last-call times. `false`: it goes on.
4. It has Logic check for unsaved limited-call data.
5. It sends `LoadAllSeasonsAction` and waits for it.

### Load the seasons

1. It gets all seasons from Logic. `null`: it stops, and the state stays as it is.
2. There are no seasons: it has Logic import the season, and gets all seasons again. The import gives `false`, or the second get gives `null`: it stops, and the state stays as it is.
3. It fills `AllSeasons`, and sets `Year` and `CurrentWeek` to those of the season with the biggest year. So a year that was picked before is gone. There are still no seasons: `AllSeasons` is empty, and `Year` and `CurrentWeek` are `null`.

### Notices

`NoticeBoard` is the class behind `INoticeBoard`. It sends `PinNoticeAction` and doesn't wait for it, so a notice can arrive after the call that pinned it has ended.

`PinNoticeHandler` does the rest:

1. It adds the notice to the end of `Notices`.
2. It logs the notice: see "Logging" in the README.
3. The notice is Critical: it sends `MarkApplicationBrokenAction` and waits for it.

### Limited call register

`LimitedCallRegister` is the class behind `ILimitedCallRegister`. It keeps nothing itself: everything is in `ApplicationState`.

| Method | What it does |
|--------|--------------|
| `TryGetLastCallTime` | Reads the last-call time that belongs to no league. Not there: `false`. |
| `SetLastCallTimeAsync` | Sends `UpdateLastApiCallsAction`, waits for it, and gives back whether the state holds the new time. An action that throws ends normally, so only the state shows that it failed: `false`, after the Critical notice of `UncaughtExceptionBehavior`. The caller name is empty: an Error notice, and `false`. |
| `AddLimitedCallWithUnsavedData`, `RemoveLimitedCallWithUnsavedData` | Send `UpdateLimitedCallsWithUnsavedDataAction` and don't wait for it. |

### Spinners

- `SpinnerBehavior` does nothing for an action that isn't an `ISpinnerAction`. For the others, it starts a spinner with a new id, runs the handler, and ends the spinner with that id, also when the handler throws or is cancelled. It runs inside the state lock, so an action that waits for the lock has no spinner of its own yet.
- `StartSpinnerAsync` starts a spinner and gives back a `SpinnerScope`, which ends that spinner when it is disposed. Only tests use it.

### Registering

`AddStateServices` works in this order:

1. It registers the mediator and TimeWarp.State: see "How we register" in `timewarp-state.spec.md`.
2. It registers `StateLocks` and `NoticeBoard` once per user session, and `LimitedCallRegister` anew for each class that uses it.
3. It registers the setting, which is checked at startup. A severity that doesn't exist: the application doesn't start.
4. It calls `AddLogicServices`.

The project file holds the target `ShowGeneratedMediatorInEditor`, which shows Visual Studio the code that the mediator generates: see "Newer betas" in `timewarp-state.spec.md`.

## Design choices

- One action at a time per state. Why: two actions that change the same state at the same time can lose a change.
- The locks are our own, in `StateLocks`. Why: TimeWarp.State had one per state, but removed them.
- TimeWarp's copy of the state before each action is off (`UseStateTransactionBehavior = false`). Why: the copy would share everything marked `[CloneShared]`, such as the players, so changes inside a player would stay anyway.
- A handler may send an action, though TimeWarp warns against it (TWS0002, which is off). Why: our own `StateCycleAnalyzer` already stops the sends that go in a circle.
- `UncaughtExceptionBehavior` turns an exception into a Critical notice. Why: the Error page then shows it, instead of Blazor stopping the connection.
- It runs inside `TraceBehavior` and outside `StateLockBehavior`. Why: its notice then gets the trace of the action, and pinning it doesn't wait for the lock of the state that failed.
- It lets an exception of `PinNoticeAction` and `MarkApplicationBrokenAction` through. Why: a pin that fails would pin again forever.
- `TraceBehavior` makes the activity itself, without an `ActivitySource`. Why: an `ActivitySource` only makes one when something listens.
- `TraceBehavior` drops an activity that isn't from an action, such as one of the Blazor connection. Why: the action would become part of that trace.
- `ActionMarker` is a class of its own, and its text ends in a new GUID at each start of the application. Why: `TraceBehavior` is generic, so it would have a marker per action, and with the GUID nothing else uses the same text.
- `NoticeBoard` is made once per user session, `LimitedCallRegister` anew for each class. Why: it doesn't matter, because neither keeps data.
- The App passes the text of a spinner. Why: the texts are in `Texts.resx` of the App.

Reason unknown, ask Marijn:

- Why doesn't `NoticeBoard` wait for its pin?
- Why do imports leave the state unchanged?
- Why is `Notices` an `ImmutableList`, but `Players` a `List`?

## Rules

- The store is the only source of truth: keep data for the screen only in a state.
- Keep little logic in a handler: call Logic for everything except changing the state.
- When Logic gives back `null` or `false`, never pin a notice about it. Decide per handler whether it stops or goes on.
- Pin a notice in State by sending `PinNoticeAction`, never through `INoticeBoard`.
- Never wait for an action on the handler's own state, or in a cycle of states. The build doesn't see every wait: before a handler or a behavior gets a new one, check it against the table under "States that wait for each other", and add it there.
- Write a state, action and handler as "States, actions and handlers" in `timewarp-state.spec.md` says.
