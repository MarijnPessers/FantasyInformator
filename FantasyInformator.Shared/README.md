# FantasyInformator.Shared

The application's own library of shared functionality. Each functionality that is added here gets its own explanation below, describing what it does.

## Settings

The settings are in the `Shared` section. The Sleeper username belongs to a person, so it is in .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `SleeperUsername` | Your Sleeper username: the user whose leagues are retrieved, and the owner that becomes the focus owner. | Required |

[[_TOC_]]

## Functionality

- Notice board: how a part of the application tells about errors and progress, instead of stopping with an error. It pins a notice on the board. Shared only holds the notice and the board's interface; State implements the board and stores the notices.
- Mappers: a base class with the Map methods both ways, for one model and for a list, a context that fills the navigation properties, a lookup that finds the mapper between two models, and `MappingException` for every error the mappers find themselves. The console app `FantasyInformator.Tool.MapGenerator` writes `.Map()` on every model into a project before it compiles. See the [Mappers README](Mappers/README.md).
- Database: base classes that read and save any model with EF Core. A project derives from them and gives the context, the database model of each model and the action for each model.
- External call handler: `ExternalCallHandler` runs an API or database call, so a timeout, cancel or database error pins a notice and gives back `null` or `false` instead of throwing.

## Explanations

### Notice board

- A part of the application that runs into an error deals with it itself. It doesn't pass the error up for a higher part to figure out.
- No part of the application stops with an expected error toward the part that called it, such as a website or the database not answering. An unexpected error is a bug and still stops the application, so it shows. For an expected error, the part pins a `Notice` that describes what happened and gives back a plain answer:
  - Data that was asked for: a list, which is empty when there was nothing, or no list at all (`null`) when it failed.
  - A save: `true` when it worked, `false` when it didn't.
- A notice holds:
  - how serious it is: Debug, Information, Success, Warning, Error or Critical (`NoticeLevel`)
  - a header and a message
  - whether the user must see it
  - when it was made
  - the trace ID and name of the action it belongs to
  - the stack trace of where it was made
  - the error itself, if there was one
- A part gets `INoticeBoard` through DI and calls `Pin(notice)`. There's one board per user session. It doesn't know who reads the board.
- State implements the board: each notice goes into `NoticeState`, the only place notices are kept. The App's `Toaster` reads that state and shows the notices that matter.
- The part that gets `null` or `false` back doesn't wait for the notice. It can trust that the notice has arrived or will arrive, and decides by itself whether to stop or go on.
- All notices caused by one button press carry the same trace ID, so they can be shown together.

Example, from `DatabaseWakeUpService` when the database doesn't answer:

```csharp
noticeBoard.Pin(new Notice(
    NoticeLevel.Error,
    Texts.DatabaseUnavailableHeader,
    Texts.DatabaseUnavailableMessage,
    ShowToUser: true,
    exception));
```

### External call handler

- `ExternalCallHandler.GetAsync` runs a get and gives back its data, or `null` on a timeout, cancel or database error.
- `ExternalCallHandler.RunCommandAsync` runs a command and gives back its `true` or `false`, or `false` on a timeout, cancel or database error.
- Both pin a notice that names the method, such as `FantasyInformator.Database.Services.Administration.LastApiCallService.LoadAsync`:
  - a timeout or cancel (`OperationCanceledException`, Polly's `TimeoutRejectedException`): a Warning notice
  - a database error (`DbException`): a Critical notice, which marks the application as broken
  - a failed save (`DbUpdateException`): an Error notice
- Every other error still throws.
- Give `this`; the compiler fills in the method name. A caller that already has its caller name gives that string instead.

Write the call as a local function: a small method inside the public method, named after it. The public method only hands it to `ExternalCallHandler`. The local function takes the token it is given, so it can be stopped with that token.

Example, from `LastApiCallService` in Database:

```csharp
public Task<bool> LoadAsync(string callerName, CancellationToken cancellationToken)
{
    return ExternalCallHandler.RunCommandAsync(LoadAsync, this, noticeBoard, cancellationToken);

    async Task<bool> LoadAsync(CancellationToken token)
    {
        var lastCallUtc = await GetLastCallTimeAsync(callerName, token);

        return limitedCallRegister.SetLastCallTime(callerName, lastCallUtc);
    }
}
```

The local function `LoadAsync` already knows `callerName` from the public method `LoadAsync`, so only the token is passed in.
