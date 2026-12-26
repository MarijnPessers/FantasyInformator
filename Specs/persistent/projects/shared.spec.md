# FantasyInformator.Shared

What this project does and how it works, so the code needs no analysis. Only the lines under "Rules" are rules.

`explanations/shared.spec.md` holds explanations of this code that worked for Marijn. Skip it, unless Marijn asks for an explanation; then read `explanations/general.spec.md` first.

[[_TOC_]]

## What it does

It is the application's own library. It holds the generic implementations that multiple projects use, so no project writes them again.

| Folder | What it holds |
|--------|---------------|
| `Attributes` | `[LimitedCall]` marks a service method as a limited call. `[CompareOnImport(false)]` leaves a column out when an imported database model is compared with the existing one. |
| `CustomExceptions` | `LimitedCallException`: the last-call time of a limited call isn't known yet. `MappingException`: every error the mappers find themselves. |
| `Database` | Base classes that read and save any database model with EF Core, and what they need to find database models and unique keys. |
| `Extensions` | `AddSharedOptions`, which registers this project, and `CreateCallerName`, which makes every caller name. |
| `ExternalCalls` | `ExternalCallHandler`: runs an external call, so an expected error pins a notice instead of throwing. |
| `ExternalData` | Base classes for services that get data from an external service, limited or not, and everything around the data file of a limited call. |
| `Files` | `ITextFileReader` and `ITextFileWriter`: the only way to the disk. |
| `Mappers` | Base classes for mappers, both ways and one way. |
| `Resources` | `Texts`: the texts of the notices this project pins. |
| `SessionRecords` | The interfaces of the notice board and the limited call register, and `Notice` itself. |
| `Settings` | `SharedSettings`: the settings that belong to no single project. |

## Relation to other projects

Shared knows no other project. These projects use it:

| Project | What it does with Shared |
|---------|--------------------------|
| App | Shows notices, and pins one itself when copying to the clipboard fails. Reads the data names and load instructions of limited calls from `LimitedCallerNames`, and the data files for the unsaved-data page. |
| Database | Derives `DatabaseReadService`, `DatabaseWriteService`, `EntityMapper` and `EntityMapContext` from the base classes. Runs its calls through `ExternalCallHandler`. Fills the limited call register from the database. |
| Logic | Calls `AddSharedOptions`. Catches `LimitedCallException` in `LimitedCallProxy`. Starts the check for unsaved data at startup, and hands `ImportedData<T>` from a service to Database. |
| Nflverse | Derives its mappers from `OneWayMapper`. It has no service yet. |
| Sleeper | Derives its services from `ExternalDataService` or `LimitedCallService`, and its mappers from `OneWayMapper`. |
| State | Implements `INoticeBoard` (`NoticeBoard`) and `ILimitedCallRegister` (`LimitedCallRegister`). Reads the Sleeper username from `SharedSettings` to find the focus owner. |

Domain, Migrator and Tool.MapGenerator don't use it.

## How it works

### External calls

`ExternalCallHandler` runs a get or a command. When it fails, it pins a notice with the caller name:

| Exception | Notice | `GetAsync` | `RunCommandAsync` |
|-----------|--------|------------|-------------------|
| `OperationCanceledException`, Polly's `TimeoutRejectedException` | Warning | `null` | `false` |
| `DbException` | Critical, which marks the application broken | `null` | `false` |
| `DbUpdateException` | Error | throws on | `false` |
| any other | none | throws on | throws on |

The caller gives `this`, and the compiler fills in the method name. A caller that already has a caller name gives that instead.

### External data

`ImportedData<T>` is what every service returns: the data, its timestamp and the caller name. The caller name stays `null` until the data is mapped to models.

`ExternalDataService.GetDataAsync` gets three methods from the service: one makes the external call, one turns the raw data into external models, one maps those to models.

1. It makes the external call through `ExternalCallHandler`. An answer outside the 200 range: an Error notice, and it goes on with an empty list. No answer at all, such as no internet (`HttpRequestException` without a status code): throws on.
2. It turns the raw data into external models. `JsonException`: an Error notice, and `null`.
3. It maps the external models to models. `ArgumentException` or `MappingException`: an Error notice, and `null`.

`GetTextAsync` on `IHttpClientFactory` makes the client and returns the answer text unchanged.

### Limited calls

`LimitedCallService` derives from `ExternalDataService` and replaces `GetDataAsync`:

1. The method has no `[LimitedCall]`: a Critical notice, and `null`.
2. A data file exists: a Warning notice with the age of the data, and it goes on to step 6 with the data in that file. It makes no external call and doesn't check the timeout. A file that can't be read: an Error notice with the text of the file, and `null`. The file stays, so every next call fails the same way until someone fixes the file.
3. The last-call time isn't in the limited call register: it throws `LimitedCallException`. Logic's `LimitedCallProxy` has Database load the time, and calls the service again.
4. The timeout hasn't passed: a Warning notice with the time left, and `null`.
5. It makes the external call and writes the raw data to the data file before anything else. It marks the call in the register as having unsaved data. The file can't be written: a Critical notice with the raw data, and `null`.
6. It turns the raw data into models, like `ExternalDataService`.
7. After Logic has saved the models, it calls `CleanUpLimitedCallData`. That deletes the data file and removes the mark from the register. A file that can't be deleted: a Warning notice, and the mark stays.

An answer outside the 200 range goes through the same steps with an empty list. So its last-call time is saved too, and the call can't be made again until the timeout has passed.

Around it:

- `LimitedCallDataFile` finds, reads, writes and deletes `<caller name>.json` in the limited call data folder. The file holds an `ImportedData<string>` with the raw data.
- `LimitedCallerNames` finds every method with `[LimitedCall]` in the loaded projects of the application, once, and keeps the result. Its caller names are also the names a data file can have.
- `UnsavedLimitedCallDataChecker` runs at startup. For each data file, it marks the call in the register and pins a Warning notice.
- `ApiCallerNames` finds every public method that returns `ImportedData<T>`, limited or not. Database uses it to load only the last-call times of calls that still exist.

### Database

- `BaseDatabaseReadService.GetAllAsync` reads a whole table, without tracking.
- `BaseDatabaseReadService.GetKeyMappingsAsync` makes the key mapping of each referenced table, and of the tables that the unique keys of those tables refer to. Each of these tables must have exactly one unique key.
- `BaseDatabaseWriteService.SaveAllAsync` gets three lists: database models to add, to update and to delete. It saves them in one go. One to add whose unique key is already in the table gets the Id of that entry and is updated instead. Navigation properties aren't saved. `OnAdded` and `OnUpdated` let the deriving class set more fields, such as the created and updated time.
- `UniqueKeyHelper` joins the fields of a unique key into one text, with a character between them that no text uses. Reading, saving, comparing and mapping all find a unique key by that text.
- `DatabaseModelLookup` finds the database model of a model by its name plus a suffix, such as `Player` → `PlayerDb`.
- `SaveAction` says what a save does with one database model. `Skip` is left over from when each model came with its own save action; nothing uses it now.

### Mappers

- `Mapper<TModel, TOtherModel>` maps both ways, `OneWayMapper<TInput, TModel>` one way. A mapper only copies the fields; the base class holds all the Map methods.
- `MapContext` fills the navigation properties during one mapping. It remembers each original with its copy, so a navigation property that refers back gets that same copy and never loops forever. Each project has its own context, which says what a navigation property is.
- `MapperLookup` finds the mapper between two models in a project, in either order, and makes each mapper once. It never finds a one-way mapper, so a one-way mapper fills the navigation properties itself.
- Tool.MapGenerator writes the `.Map()` methods that the projects use.

### Session records

- `INoticeBoard`: every project pins its notices here. A `Notice` holds the severity, header, message, whether the user must see it, the exception and, when needed, data such as raw data that couldn't be written. When it is made, it takes the time, action name, trace ID and stack trace by itself.
- `ILimitedCallRegister`: the last-call time per caller name (and per league, when a call is made per league), and which limited calls have unsaved data. A service only asks for times without a league.

### Settings and registering

`AddSharedOptions` registers the settings and the services of this project. The unsaved-data check is made once per user session, the other services once for the whole application.

| Setting | Meaning |
|---------|---------|
| `SleeperUsername` | Your Sleeper username, which makes you the focus owner. Required, checked at startup. |
| `LimitedCallDataFolder` | The limited call data folder. |

## Design choices

- Knows: nothing.
- Used by: App, Database, Logic, Nflverse, Sleeper and State.
- Shared was made to hold the generic implementations that multiple projects use.
- Files: the import touches its file only through `ITextFileReader` and `ITextFileWriter`, never directly on the disk. Integration tests replace both with a fake that keeps the file in memory.
- The interfaces of the session records are here, the classes behind them in State. Why: those classes send actions to the store, and Shared doesn't know State.
- An expected error pins a notice and gives back `null` or `false`. Why: each part deals with its own errors, so no higher part has to figure them out. An unexpected error is a bug, so it throws on and shows.
- `[LimitedCall]` on the method is the only place where a limited call is declared. Why: the caller name, the timeout and the file name all follow from it.
- The raw data of a limited call is written to a file before anything reads it. Why: the mapping may be what fails, and the call can't be made again until the timeout has passed.
- `LimitedCallException` is thrown instead of loading the last-call time here. Why: Shared can't reach the Database project.
- A unique key is always compared as one text. Why: it can have more than one field.

## Rules

- Put only generic implementations here that multiple projects can use.
- Never catch `LimitedCallException` here, and never turn it into a notice or `null`. It always holds a caller name, so never give it a constructor without one.
- Find or compare a unique key only with `UniqueKeyHelper`.
