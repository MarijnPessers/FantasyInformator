# FantasyInformator.State

The project that holds the data on the screen, such as the years you can pick and the notices about what went wrong. The App only reads that data. To change it, the App sends an action to State. For example, you pick 2025 in the dropdown at the top: the App sends the action to change the year, State puts 2025 in its data, and every part of the screen that shows the year refreshes by itself.

Each browser tab has its own data.

State knows Domain, Shared and Logic. State.Analyzers checks the code of State on every build. The App uses State.

[[_TOC_]]

## Settings

The setting is in the `StateLogging` section. It isn't in the .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `IncludeStackTracingLevel` | The lowest severity a notice needs for its stack trace to go in the log. From low to high: `Debug`, `Information`, `Success`, `Warning`, `Error`, `Critical`. | `Warning` |

## How to use it

### Registering

Call `AddStateServices` once, when the application starts. It registers everything State needs, Logic included.

### Read data

Read a state when a component shows its data. Each state is a class in the folder `Store`, such as `SeasonState` with the years.

1. Derive the component from `TimeWarpStateComponent`.
2. Get the state with `GetState`. From then on, the component refreshes after each action on that state.

A class that can't derive from it, such as a layout, gets `IStore` in its constructor and calls `GetState` on that. It doesn't refresh by itself.

### Change data

Send an action when data has to change, or when an import has to start. Each action is in the folder of its state, such as `ChangeYearAction` in `Store/Season`.

1. Add `ISender<ClientPipeline>` to the constructor of your class.
2. Call `Send` with the action, and wait for it.

An action gives nothing back. The new data is in the state, and a notice tells what went wrong.

### Spinners

Show a spinner while the user has to wait.

- A spinner for every call of one action: let the action implement `ISpinnerAction` instead of `IAction`. The spinner ends when the action is done, also when it fails. To show a text of your own, give the action a `SpinnerMessage` property and pass the text when you send the action, such as with `StartUpAction`.
- One spinner around several calls: call `StartSpinnerAsync` on the sender, with your text or `null`, and put `await using` before it. The spinner ends at the end of that block, also when a call fails. Its text stays on screen while the actions inside the block start and end their own spinners.

### Logging

To write something to the log, pin a notice: see "Notice board" in the [Shared README](../FantasyInformator.Shared/README.md). State logs every pinned notice at its own severity, and a Success notice as Information.

The log gets the header, message, trace ID, action name and exception of the notice, and its stack trace from `IncludeStackTracingLevel` up. The `Data` of a notice isn't logged.
