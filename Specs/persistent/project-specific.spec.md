# Project-specific rules

Everything in this file is a rule. It holds the project-specific parts of the former `conventions.spec.md`, `naming-conventions.spec.md` and `comments.spec.md`; their generic parts are in the `claude.*.local.md` files.

## Projects

- Project references:
  - Domain, Shared, Tool.MapGenerator: nothing
  - Sleeper, Nflverse: Domain, Shared, Tool.MapGenerator (as a tool that runs before compiling)
  - Database: Domain, Shared, Tool.MapGenerator (as a tool that runs before compiling)
  - Logic: Domain, Shared, Sleeper, Nflverse, Database
  - State: Domain, Shared, Logic
  - App: Domain, Shared, State
  - Migrator: Database
- Shared is the application's own library of shared functionality, such as the notice board.
- The App tells State what to change.
- State holds the state and little logic: it matches imported data to what it holds by `ExternalId` and sets the tracking state. Its handlers call Logic for everything else.
- Logic holds the commands as reusable methods. It imports data from Sleeper and Nflverse, and is the only project that reads and writes the database and decides when to save. It never changes data or its tracking state.
- Database keeps the saves of limited calls (such as the once-a-day players call) safe in a file and pins notices about them. Before each of its calls, it tries to save a waiting players file into the database.
- Sleeper and Nflverse mappers copy one way, from their own models into a model. They derive from `SleeperMapper<TInput, TModel>` and `NflverseMapper<TInput, TModel>`, which derive from `OneWayMapper<TInput, TModel>` in Shared. A model that needs more than one of their models gets a tuple as input. `SleeperMapLookup` and `NflverseMapLookup` list every mapper; Tool.MapGenerator writes the `.Map()` methods from them.
- Database mappers derive from `EntityMapper<TModel, TDatabaseModel>`, which derives from `Mapper<TModel, TOtherModel>` in Shared. That holds all Map methods, so each mapper only copies the fields.
- Map only with the generated `.Map()` method on the object, or on a tuple when a model needs more than one input; never with a generic `Map<>()` or `MapperLookup`.
- Logic names each service it uses with an alias that starts with the service's project, because Database and Sleeper both have an `IPlayerService`: `IDatabaseOwnerService` for the Database `IOwnerService`, `ISleeperPlayerService` for the Sleeper `IPlayerService`.
  - Each alias is a `global using` line in `FantasyInformator.Logic/GlobalUsings.cs`.
  - A service gets its alias when Logic first uses it.
  - A service whose name already starts with its project, such as `IDatabaseWakeUpService`, gets an alias with the same name.
- The site uses Tailwind.

## State

- State uses TimeWarp.State 12; everything about it is in `timewarp-state.spec.md`.
- The store is the only source of truth: components read data only from the store.

## Notices

- Each project pins a notice about every expected error it catches, timeouts included.
- Shared holds `Notice`, `NoticeLevel` and `INoticeBoard`. State holds `NoticeBoard`, which implements it, and registers it once per user session (scoped).
- Whatever reports gets `INoticeBoard` injected and calls `Pin(notice)`; it doesn't know who reads.
- `NoticeBoard` sends `PinNoticeAction`, which adds the notice to `NoticeState`. Nothing waits for that action, so a notice may arrive after the call that pinned it has returned.
- State pins a notice by sending `PinNoticeAction` itself.
- Whoever shows notices, such as the App's `Toaster`, reads `NoticeState`.
- When State gets `null` or `false` back, a notice about it has arrived or will arrive. State decides per case whether to stop.
- A notice holds a severity (`NoticeLevel`: Debug, Information, Success, Warning, Error, Critical), a header, a message, whether to show it to the user, and the exception, if there is one. When it's made, it sets its own `CreatedUtc` from `DateTime.UtcNow` and takes the current trace ID, action name and stack trace. A test can set `CreatedUtc` itself.
- The App shows a notice when its severity is at or above the display level, or when it's marked to show to the user. The display level is an App setting and defaults to `Success`.
- The App can group notices by trace ID. How it shows a group is decided later.

## Tracing

- Each action a page sends gets its own trace: the behavior `TraceBehavior` runs around every action and starts an `Activity` named after the action. A test checks that the State project declares it.
- The activity is created directly (`new Activity(...).Start()`), because `ActivitySource` only creates one when something listens.
- An action sent while no action is running starts a new trace, so it doesn't pick up the Blazor connection's activity. An action sent while another one runs stays in that trace.
- The trace ID follows every async call by itself, parallel ones too; no method passes it as a parameter.

## Calls, retries and timeouts

- Logic answers State the same way as a get or a save: a list or `null`, `true` or `false`.
- After a failure, Logic decides per feature whether the action stops or goes on.
- To save imported data, Logic gives the whole `ImportedData<T>` to the `SaveAllAsync` of the Database service, never only its `Data`. Only then is the last-call time of that API call saved too.
- No circuit breaker and no rate limiter: the app has one user.
- Every API and database call goes through `ExternalCallHandler`. An API service derives from `ExternalDataService`. A database call is wrapped in `ExternalCallHandler.GetAsync` or `RunCommandAsync`.
- `HttpClient`'s own 100-second timeout is turned off, so only these timeouts apply, each a setting:
  - A call: 30 seconds in total. The first attempt gets 10 seconds. As soon as its cancel is accepted, the single retry starts without waiting. The retry has no timeout of its own, so the 30-second total stops it.
  - Players import and save: 5 minutes, no retry, because they're limited calls.
  - Wake-up call: 2 minutes, no retry.
- After a timeout, the attempt's cancellation token is cancelled and the call is awaited until it ends:
  - An answer still arrives: the cancel came too late, so that answer is used and nothing is retried.
  - The call ends cancelled: the cancel was accepted, and the call is retried.
- At startup, the first call is a wake-up call to the database (`SELECT 1`). The app shows a loading screen and does nothing else until it answers. When it fails, the app shows an error message that the database isn't available.
- Database calls:
  - Each attempt wraps the whole call and gets its own context from the factory.
  - Database recognizes temporary SQL errors by its own list of SQL error numbers. EF's list (`SqlServerTransientExceptionDetector`) is internal API that may change without notice.
  - SqlClient can report an accepted cancel as a `SqlException` ("Operation cancelled by user") instead of an `OperationCanceledException` (SqlClient issue #26). When the attempt's token was cancelled, Database treats that `SqlException` as an accepted cancel.
  - A save inserts only when its unique key isn't in the table yet, and updates otherwise, so a retry of a save that already went through updates instead of failing.
  - The Migrator keeps EF's own retry.

## Tests

- `FantasyInformator.Tests` holds tests of chosen flows through State and Logic, with stand-ins for Sleeper and the database.

## Words

- The project's words: model (a Domain class, such as `Player`), database model (its Database class, such as `PlayerDb`), table and Map method.
- Never say "row", "kind", "items", "converter", "table version", "stored version" or "general form" for them.
- Navigation property: a property that holds another model or a list of models. Never say "link" for it.
