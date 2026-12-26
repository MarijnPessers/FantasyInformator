# FantasyInformator.Logic

The project that does the work behind the screen: it gets data from Sleeper, saves it in the database and reads it back. For example, to import the season, Logic gets the current season and week from Sleeper and saves them in the database.

It is the only project that uses both the external services and the database. State asks Logic for data or for an import, and Logic decides when something is saved.

Logic knows Domain, Shared, Database, Service.Nflverse and Service.Sleeper. State uses it.

[[_TOC_]]

## How to use it

### Logic classes

Call a Logic class when a handler in State needs data from the database, or has to start an import.

1. Add the interface of the Logic class to the constructor of your handler, such as `ISeasonLogic`.
2. Call its method, with the cancellation token of your handler.
3. Check what it gives back:
   - A method that gets data gives back a list, or `null` when that failed.
   - A method that does something gives back `true`, or `false` when that failed. Only `CheckForUnsavedLimitedCallDataAsync` gives back nothing.

When a method failed, the notice about it is already pinned, so your handler pins nothing.

An import also gives back `true` when Sleeper answers with an error, such as 500. Then nothing is imported, and only the notice tells it.

Each method runs once at a time. A second run waits until the first one ends, also when it comes from another browser tab. For example, two browser tabs import the season at the same time: the second import starts when the first one is done. Two different methods don't wait for each other.

### Registering

Call `AddLogicServices` once, when the application starts. It registers Logic, Shared, Database, Service.Nflverse and Service.Sleeper. `AddStateServices` in State already calls it, so a project that uses State doesn't have to.

A project that uses Logic without State, such as a test project, also registers its own `INoticeBoard` and `ILimitedCallRegister`. The services that Logic calls need both, and only State registers them.
