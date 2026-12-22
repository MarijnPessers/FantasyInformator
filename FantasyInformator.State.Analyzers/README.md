# FantasyInformator.State.Analyzers

A check that runs on every build of the projects that use it, and fails the build when states wait for each other in a cycle. The reason is in the State README, under "No cycles between states".

## What it checks

`StateCycleAnalyzer` reads the source of the project. It reports error `FIS0001` on each `Send` that is part of a cycle.

- A handler is a class that derives from `ActionHandler<>`. Its state is the state class it is nested in.
- A `Send` counts when it sits in a handler and sends an action that is nested in a state class. That draws an arrow from the handler's state to the action's state.
- A `Send` that is not waited for does not count: `sender.Send(...)` as a statement on its own, and `_ = sender.Send(...)`, both also with `.AsTask()` behind it. Every other use counts, `await` and `Task.WhenAll` included.
- A state that sends to itself is a cycle of one state.
- An action sent by a class that is not a handler, such as `NoticeBoard` or a behavior, does not count.

Example: `AState` has a handler that waits for an action on `BState`, and `BState` has a handler that waits for an action on `AState`. Both `Send` lines get `FIS0001`.

## Where it is switched on

`FantasyInformator.State` and `FantasyInformator.State.Tests` reference this project as an analyzer, so their builds fail on a cycle. `Tests/FantasyInformator.State.Tests/CircularReferenceDemo` holds a cycle on purpose; see its README for how to see the build fail.

To switch it on in another project, add this to its `.csproj`:

```xml
<ProjectReference Include="..\FantasyInformator.State.Analyzers\FantasyInformator.State.Analyzers.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
```

## Limits

- It checks one project at a time. A cycle through states in two projects is not found.
- It only sees a `Send` written in the handler itself, not one inside a method that the handler calls in another class.
