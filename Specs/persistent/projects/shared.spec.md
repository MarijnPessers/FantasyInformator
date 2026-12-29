# FantasyInformator.Shared

Read `solution.spec.md` too. It holds the rules that count for every project.

Read `FantasyInformator.Shared/README.md` too. It holds the settings, which projects Shared knows and which use it, and how to use Shared. This spec only adds to it.

[[_TOC_]]

## What it does

The README says what this project is. These are its parts, per folder:

| Folder | What it holds |
|--------|---------------|
| `Attributes` | `[LimitedCall]`: see "Limited calls". `[CompareOnImport]`: see "Database". |
| `CustomExceptions` | `LimitedCallException`: see "Limited calls". `MappingException`: see "Mapping errors". |
| `Database` | `BaseDatabaseReadService`, `BaseDatabaseWriteService`, `DatabaseModelLookup` and `SaveAction`: see "Database". `UniqueKeyHelper`: see "Unique keys". |
| `Extensions` | `AddSharedOptions`: see "Registering". `CreateCallerName`: makes the caller name of a method from its class. The App doesn't use it: its `ImportCalls` holds the caller names written out by hand. |
| `ExternalCalls` | `ExternalCallHandler`: see "External calls". |
| `ExternalData` | `ImportedData<T>`, `ExternalDataService` and `GetTextAsync`: see "External data". `LimitedCallService`, `LimitedCallDataFile`, `LimitedCallerNames`, `UnsavedLimitedCallDataChecker` and `ApiCallerNames`: see "Limited calls". |
| `Files` | `ITextFileReader` and `ITextFileWriter`: find, read, write and delete a text file. |
| `Mappers` | `Mapper`, `OneWayMapper`, `MapContext`, `IMapper` and `MapperLookup`: see "Mappers". |
| `Resources` | `Texts`: the texts of the notices this project pins. |
| `SessionRecords` | `INoticeBoard`, `Notice`, `NoticeLevel` and `ILimitedCallRegister`: see "Session records". `UnsavedLimitedCall`: a limited call with unsaved data and the time that data was received. |
| `Settings` | `SharedSettings`: the settings that belong to no single project. Only State's `LoadAllOwnersHandler` reads `SleeperUsername`, and nothing sends its `LoadAllOwnersAction` yet. |

## How it works

### External calls

When a call through `ExternalCallHandler` fails, the exception decides which notice it pins. The notice holds the caller name.

| Exception | Notice |
|-----------|--------|
| `OperationCanceledException`, Polly's `TimeoutRejectedException` | Warning |
| `DbException` | Critical, which marks the application broken |
| `DbUpdateException` in `RunCommandAsync` | Error |
| `DbUpdateException` in `GetAsync`, and any other | None: the exception throws on |

Only tests throw `TimeoutRejectedException`, because no Polly timeout is set anywhere.

The caller gives `this`, and the compiler fills in the method name. A caller that already has a caller name gives that instead.

### External data

`ImportedData<T>` is what every service returns: the data, its timestamp, the caller name and the league instance. The caller name stays `null`, and the league instance empty, until the data is mapped to models. The league instance also stays empty when the league id isn't part of the call.

`ExternalDataService.GetDataAsync` gets three methods from the service: one makes the external call, one turns the raw data into external models, one maps those to models. It also gets the league id, or an empty text when the call has none.

1. It makes the external call through `ExternalCallHandler`. An answer outside the 200 range: an Error notice, and it goes on with an empty list. No answer at all, such as no internet (`HttpRequestException` without a status code): throws on.
2. It turns the raw data into external models. `JsonException`: an Error notice, and `null`.
3. It maps the external models to models. `ArgumentException` or `MappingException`: an Error notice, and `null`.

`GetTextAsync` on `IHttpClientFactory` makes the client and returns the answer text unchanged.

### Limited calls

`[LimitedCall]` on a service method makes it a limited call. The attribute gets the data name, the load instruction and the timeout in milliseconds, which is 1 day when left out. The code reads the timeout from its `Timeout`; nothing uses its `TimeoutMilliseconds`.

`LimitedCallService` derives from `ExternalDataService` and replaces `GetDataAsync`:

1. The method has no `[LimitedCall]`: a Critical notice, and `null`.
2. A data file exists: a Warning notice with the age of the data, and it goes on to step 6 with the data in that file. It makes no external call and doesn't check the timeout. A file that can't be read: an Error notice, with the text of the file when it could be opened, and `null`. The file stays, so every next call fails the same way until someone fixes the file.
3. The last-call time isn't in the limited call register: it throws `LimitedCallException`. What happens then is under "The two proxies" in `logic.spec.md`.
4. The timeout hasn't passed: a Warning notice with the time left, and `null`.
5. It makes the external call. A timeout or cancel: a Warning notice, `null`, and no data file. Otherwise it writes the raw data to the data file before anything else, and marks the call in the register as having unsaved data. The file can't be written: a Critical notice with the raw data, and `null`.
6. It turns the raw data into models, like `ExternalDataService`. When that fails, the data file stays. So every next import uses that same file and fails the same way, without an external call.
7. After Logic has saved the models, it calls `CleanUpLimitedCallData`. That deletes the data file and removes the mark from the register. A file that can't be deleted: a Warning notice, and the mark stays. No data file to delete: a Warning notice, and the mark is removed.

An answer outside the 200 range goes through the same steps with an empty list. So its last-call time is saved too, and the call can't be made again until the timeout has passed.

A cancel while the data file is read or written pins no notice: the `OperationCanceledException` throws on.

Around it:

- `LimitedCallDataFile` finds, reads, writes and deletes `<caller name>.json` in the limited call data folder. The file holds an `ImportedData<string>` with the raw data.
- `LimitedCallerNames` finds every public method with `[LimitedCall]` in the classes that derive from `LimitedCallService`, except abstract classes. It searches the loaded projects of the application once and keeps the result. Its caller names are also the names a data file can have. Its `FindLimitedCall` gives the `[LimitedCall]` of a caller name; the App uses it for the data name, the load instruction and the timeout.
- `UnsavedLimitedCallDataChecker` runs at startup. For each data file, it marks the call in the register and pins a Warning notice. When the data file can't be read, it does the same, but without the time the data was received.
- `ApiCallerNames` finds every public method that returns `ImportedData<T>`, limited or not. Database uses it to load only the last-call times of calls that still exist.

### Database

- `BaseDatabaseReadService.GetAllAsync` reads a whole table, without tracking.
- `BaseDatabaseReadService.GetKeyMappingsAsync` makes the key mapping of each referenced table, and of the tables that the unique keys of those tables refer to.
- `BaseDatabaseWriteService.SaveAllAsync` gets three lists: database models to add, to update and to delete. It saves them in one go. One to add whose unique key is already in the table gets the Id of that entry and is updated instead. Navigation properties aren't saved. `OnAdded` and `OnUpdated` let the deriving class set more fields, such as the created and updated time.
- A class that derives from one of these two base classes must write `CreateContextAsync`, which makes a new database context for each read or save.
- `UniqueKeyHelper` makes the text to find a unique key by. See "Unique keys".
- `DatabaseModelLookup` finds the database model of a model by its name plus a suffix, such as `Player` → `PlayerDb`.
- `SaveAction` says what a save does with one database model. Nothing uses `Skip`.
- `[CompareOnImport(false)]` leaves a column out when an imported database model is compared with the existing one. When another column differs, the update still writes this column, unless `OnUpdated` leaves it out, as `DatabaseWriteService` does with `CreatedUtc`.

Both reads and the save run through `ExternalCallHandler`. So a failed read gives back `null` and a failed save `false`, with the notice from the table under "External calls". These errors pin no notice and throw on, as an `InvalidOperationException`:

| Where | Error |
|-------|-------|
| Both reads and the save | The class has no table. |
| `GetKeyMappingsAsync` and `SaveAllAsync` | A table has the wrong number of unique keys. "Unique keys" says which table. |
| `DatabaseModelLookup.Find` | The model has no database model, or more than one. |

### Unique keys

`UniqueKeyHelper` joins the fields of a unique key into one text, with a character between them that no text uses. Reading, saving, comparing and mapping all find a unique key by that text.

How many unique keys a table has decides what happens:

| Where | No unique key | One | More than one |
|-------|---------------|-----|---------------|
| `GetKeyMappingsAsync`, for each table it makes a key mapping of | `InvalidOperationException` | Works | `InvalidOperationException` |
| `SaveAllAsync`, for the table it saves in | Adds every database model to add, also when it is already in the table | Works | `InvalidOperationException` |

### Mappers

| Part | What it does |
|------|--------------|
| `Mapper<TModel, TOtherModel>` | Holds 4 `Map` and 4 `MapWithNavigationProperties` methods. The deriving mapper only writes its two protected `Map` methods and `CreateContext`. `Reversed` gives the reversed mapper. |
| `OneWayMapper<TInput, TModel>` | Holds 2 `Map` and 2 `MapWithNavigationProperties` methods. The model can be a list, such as `List<LeagueSlot>`. |
| `MapContext` | Fills the navigation properties during one mapping and remembers each original with its copy. |
| `IMapper` | Maps an object whose class is only known while the program runs. `MapContext` uses it for each navigation property. |
| `MapperLookup` | Finds the mapper between two models in a project. |

`Map` starts a new context. `MapWithNavigationProperties` goes on in the context of a mapping that is already running. Both take one object or a list; a list shares one context.

Each project derives its own context from `MapContext`:

- `IsNavigationProperty` gets the class that a property holds, or the class that its list holds, and says whether it is a navigation property. A context for one-way mappers returns `false` for every class, because each of those mappers fills the navigation properties itself.
- `OnCopied` is optional. It sets what every copy gets besides its own fields, such as the `Id` in `EntityMapContext`.
- `FillNavigationProperty` is optional. It puts the copy in the navigation property. It doesn't run for a navigation property that holds a list. `EntityMapContext` leaves the navigation property empty when it already found the Id for the foreign key.

One object is mapped like this:

1. When this mapping already copied the original, it gives back that same copy. So a navigation property that refers back never loops forever. The original must be the very same object, not one with equal values. A tuple is never recognized, so the same tuple given twice is copied twice.
2. The protected `Map` makes the copy.
3. `OnCopied` runs.
4. The context remembers the original with its copy.
5. The context finds the navigation properties among the public properties of the copy. Only a `List<T>` counts as a list. The original must have a property with the same name. The context does this once per pair of classes and keeps the result.
6. For each navigation property, `MapperLookup` finds the mapper in the project of the context.
7. The value in the original is mapped in the same context and put in the copy. A list becomes a new list. When the value is `null`, the navigation property isn't filled.

`MapperLookup.Find` takes the two models in either order. It makes one mapper per project and order of the two models, and keeps it. It doesn't keep a failed search, so every next call throws again. Only `MapContext` and the code that Tool.MapGenerator writes call it.

### Mapping errors

A mapper never pins a notice; it throws. `ExternalDataService` catches some of these errors: see step 3 of "External data". Everywhere else, the error throws on.

`MappingException` is every error the mappers find themselves. It holds the class of the original (`SourceType`), the class of the copy (`TargetType`) and the property that caused the error (`PropertyName`). `TargetType` is `null` when `IMapper.Map` throws it, and `PropertyName` is `null` when no single property is the cause. Only tests use the constructors that don't get the class of the original.

An error in a mapper's own `Map`, or in `IsNavigationProperty` or `OnCopied`, reaches the caller unchanged, not as a `MappingException`.

| Exception | When |
|-----------|------|
| `MappingException` | The project has no mapper between the two models, or more than one. |
| `MappingException` | The copy has a navigation property that the original doesn't have. |
| `MappingException` | `IMapper.Map` gets an object that its mapper doesn't copy. |
| `InvalidCastException` | One mapping copies the same original into two different classes. |
| `MissingMethodException` | `MapperLookup` finds a mapper without a constructor without parameters. |

A missing mapper or property shows at the first copy of that pair of classes, not at startup.

### Session records

The README says what a session record is and how to add one. The classes behind these interfaces are described in `state.spec.md`.

- `INoticeBoard`: pins a notice. A `Notice` holds the severity, header, message, whether the user must see it, the exception and, when needed, data such as raw data that couldn't be written. The severity is a `NoticeLevel`, lowest first: Debug, Information, Success, Warning, Error or Critical. When a notice is made, it takes the time, action name, trace ID and stack trace by itself.
- `ILimitedCallRegister`: the last-call time per caller name (and per league, when a call is made per league), and which limited calls have unsaved data. A service only asks for times without a league. `SetLastCallTimeAsync` gives back `false` when the caller name is empty or the state doesn't hold the new time. Only tests use the one without a league; Database always gives a league, empty when the call has none.

### Registering

Logic's `AddLogicServices` calls `AddSharedOptions`, which registers the settings and the services of this project. The settings are checked at startup. The unsaved-data check is made once per user session, the other services once for the whole application.

## Design choices

- Shared reads and writes files only through `ITextFileReader` and `ITextFileWriter`. Why: a test can replace them.
- The interfaces of the session records are here, the classes behind them in State. Why: any project can use the interface, but the class needs the states, which are in State.
- `[LimitedCall]` on the method is the only place where a limited call is declared. Why: the caller name, the timeout and the file name all follow from it.
- The raw data of a limited call is written to a file before anything reads it. Why: the mapping may be what fails, and the call can't be made again until the timeout has passed.
- `LimitedCallException` is thrown instead of loading the last-call time here. Why: Shared can't reach the Database project.
- A unique key is one text: see "Unique keys". Why: it can have more than one field.

## Rules

- Put only generic implementations here that multiple projects can use.
- Never catch `LimitedCallException` here or in a service project, and never turn it into a notice or `null`. It always holds a caller name, so never give it a constructor without one.
- Put `CleanUpLimitedCallData` in the interface of every service that has a limited call.
- Find or compare a unique key only with `UniqueKeyHelper`.
