# FantasyInformator.State.Analyzers

A check on the code of State. It runs on every build and stops the build when states wait for each other in a circle, because the app would hang there.

A state is a class that holds data for the screen, such as `SeasonState` with the years. An action asks a state to do something, and a state runs one action at a time. For example, when the app starts, an action on `DatabaseState` waits until an action on `SeasonState` has loaded the years. Suppose that second action also waited for an action on `DatabaseState`. That third action can't start, because `DatabaseState` is still busy with the first one. So all three wait forever.

The project does nothing while the app runs. It knows no other project. State and State.Tests use it.

[[_TOC_]]

## How to use it

### Switch it on

Switch the check on in a project that gets states with actions of its own.

1. Copy the `ProjectReference` to `FantasyInformator.State.Analyzers` from `FantasyInformator.State.csproj` to the `.csproj` of that project, with its `OutputItemType` and `ReferenceOutputAssembly`. Those two make the build run the project as a check.
2. Correct the path when the project is in another folder, such as `Tests`.

### Solve error `FIS0001`

The build stops with this error on each `Send` that is part of the circle.

1. Read in the message which state waits, and for which state.
2. Change the actions, so that the states no longer wait for each other in a circle.
