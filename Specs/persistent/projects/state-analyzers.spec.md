# FantasyInformator.State.Analyzers

What this project does and how it works, so the code needs no analysis. Only the lines under "Rules" are rules.

Read `solution.spec.md` too. It holds the rules that count for every project.

`explanations/state-analyzers.spec.md` holds explanations of this code that worked for Marijn. Skip it, unless Marijn asks for an explanation; then read `explanations/general.spec.md` first.

[[_TOC_]]

## What it does

Nothing written yet.

## How it works

Why a state cycle hangs is in `FantasyInformator.State.Analyzers/README.md`.

`StateCycleAnalyzer` reads the source of the project that is being built. It reports error `FIS0001` on each `Send` that is part of a state cycle.

- A handler is a class that implements `IRequestHandler<>`, as every class that derives from `ActionHandler<>` does. Its state is the state class it is nested in.
- A `Send` counts when it sits in a handler and sends an action that is nested in a state class. The state of the handler then waits for the state of the action.
- A `Send` that is not waited for does not count: `sender.Send(...)` as a statement on its own, and `_ = sender.Send(...)`, both also with `.AsTask()` behind it. Every other use counts, `await` and `Task.WhenAll` included.
- A state that waits for an action on itself is a cycle of one state.
- An action sent by a class that is not a handler, such as `NoticeBoard` or a behavior, does not count.

Example: `AState` has a handler that waits for an action on `BState`, and `BState` has a handler that waits for an action on `AState`. Both `Send` lines get `FIS0001`.

What it misses:

- A cycle through states in two projects, because it checks one project at a time.
- A `Send` inside a method that the handler calls in another class, because it only sees a `Send` written in the handler itself.

## Design choices

- Knows: nothing.
- Used by: State, to check its code while compiling.
- Techniques and why: nothing written yet.

## Rules

Nothing written yet.
