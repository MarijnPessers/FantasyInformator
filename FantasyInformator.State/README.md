# FantasyInformator.State

Holds the state of the application. Its handlers call Logic for the work.

## Settings

The settings are in the `StateLogging` section of `appsettings.json`.

| Setting | Meaning | Without the setting |
|---|---|---|
| `IncludeStackTracingLevel` | The lowest level a notice needs for its stack trace to be logged with it. See "Logging". | `Warning` |

## The state lock

Every action passes through TimeWarp's pipeline steps. One of ours is `StateLockBehavior`, at order 250. It takes the semaphore of the action's state from `StateLocks`. That semaphore lets one action in at a time. If another action is in, the semaphore hands out a task, and the action awaits it. The semaphore keeps a list of those tasks. When the running action ends, it releases the semaphore, which marks the first task in the list done. That action goes through; the rest keep waiting.

## No copy before each action

By default, TimeWarp copies the action's state before each action, lets the handler change the copy, and puts the original back when the handler throws. `AddStateServices` turns that off with `UseStateTransactionBehavior = false`, because:

- The copy would share everything marked `[CloneShared]`, such as the players, so changes inside a player would stay anyway.

So a handler that throws halfway leaves its changes in the state.

## No cycles between states

`StateLockBehavior` locks a state while one of its actions runs. A handler that sends an action and waits for it keeps its own state locked meanwhile. So states must never wait for each other in a cycle of any length: if a handler of state A waits for an action on state B, while a handler of state B waits for an action on state A, both hang. The same goes for A, B and C in a row, and for a handler that waits for an action on its own state.

The build checks this: `StateCycleAnalyzer` fails the build with error `FIS0001` on each `Send` that is part of such a cycle. A `Send` that is not waited for (`_ = sender.Send(...).AsTask()`) doesn't count. What it checks, and its limits, are in the [README of the analyzer project](../FantasyInformator.State.Analyzers/README.md).

To see the build fail, see the [README of the test project](../Tests/FantasyInformator.State.Tests/README.md).

## Logging

Every pinned notice is logged at its own level, with its header, message, trace ID, action name and exception. From `IncludeStackTracingLevel` (Warning) up, its stack trace is added. That level is set in the `StateLogging` section of `appsettings.json`.

## Uncaught exceptions

`UncaughtExceptionBehavior`, at order 50, wraps every action. When the handler throws an exception that nothing caught, it pins a Critical notice that names the action and the exception, such as "DatabaseWakeUpAction threw System.NullReferenceException, which nothing caught." The Critical notice marks the application as broken, so the Error page shows it.

- A cancel (`OperationCanceledException`) that reaches the behavior also gives a Critical notice, and so breaks the application.
- When a handler sends a second action that throws, the behavior around that second action pins the notice and returns normally. The first handler doesn't see the failure and goes on.
- An exception of `PinNoticeAction` or `MarkApplicationBrokenAction` still throws, so a failing pin doesn't pin again forever.

## Spinners

A spinner tells the App that something is running. How the App shows it is in the App README, under "Spinners".

- `SpinnerState` holds the list of active spinners. Each has its own `SpinnerId` and an optional message.
- `IsSpinnerShown` is true while at least one spinner is active.
- `ShownSpinner` is the oldest active spinner, so its message is the one shown.
- A spinner without a message gets the App's default text, "Loading".

### A spinner for every call of an action

Let the action implement `ISpinnerAction` instead of `IAction`. `SpinnerBehavior` then starts a spinner before the handler runs and ends it when the handler is done, also when the handler throws.

Without a text, the spinner shows "Loading":

```csharp
public record LoadAllOwnersAction : ISpinnerAction;
```

With a text, give the action a `SpinnerMessage` property. The App passes the text, because the texts live in the App's `Texts.resx`:

```csharp
public record DatabaseWakeUpAction(string? SpinnerMessage = null) : ISpinnerAction;

await sender.Send(new DatabaseState.DatabaseWakeUpAction(Texts.ConnectingToDatabase), CancellationToken.None);
```

### One spinner around several calls

`sender.StartSpinnerAsync(message, cancellationToken)` starts a spinner and returns a `SpinnerScope`. With `await using`, the spinner ends when the scope ends, also when a call throws. The scope's spinner is the oldest, so its text stays on screen while the actions inside it start and end their own spinners.

Several calls under one text:

```csharp
await using var spinner = await sender.StartSpinnerAsync(Texts.DefaultSpinnerMessage, CancellationToken.None);
await sender.Send(new OwnerState.LoadAllOwnersAction(), CancellationToken.None);
await sender.Send(new PlayerState.LoadAllPlayersAction(), CancellationToken.None);
```

Here the scope's "Loading" spinner shows the whole time, while both actions start and end spinners of their own.
