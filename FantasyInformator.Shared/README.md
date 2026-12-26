# FantasyInformator.Shared

The application's own library. It holds the code that more than one project needs, so no project has to write it again. For example, every project that runs into an error reports it on the same notice board, and every project that calls a website or the database handles a timeout in the same way.

Shared knows none of the other projects. App, Database, Logic, Service.Nflverse, Service.Sleeper and State use it.

[[_TOC_]]

## Settings

The settings are in the `Shared` section. The Sleeper username belongs to a person and the folder to a PC, so both are in .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `SleeperUsername` | Your Sleeper username: the user whose leagues are retrieved, and the owner that becomes the focus owner. | Required |
| `LimitedCallDataFolder` | The folder where the data of a limited call, such as the Sleeper players, is written as a JSON file until it is saved in the database. | Empty: the file goes in the folder the application runs in |

## How to use it

- Mapping one class to another: see the [Mappers README](Mappers/README.md).
- Adding an object that every project can reach, such as the notice board: see the [Session records README](SessionRecords/README.md).

### Notice board

Pin a notice when something goes wrong that you expect can go wrong, such as a website that doesn't answer. Then give back `null` when data was asked for, or `false` when something had to be done.

1. Add `INoticeBoard` to the constructor of your class.
2. Call `Pin` with a `Notice`.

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

Run every API or database call through `ExternalCallHandler`. A timeout, a cancel or a database error then pins a notice by itself.

- `ExternalCallHandler.GetAsync` is for a call that gets data. It gives back the data, or `null` when the call failed.
- `ExternalCallHandler.RunCommandAsync` is for a call that does something, such as a save. It gives back `true` or `false`.

Write the call as a local function: a small method inside the public method, named after it. The public method only hands it to `ExternalCallHandler`, together with `this`. The local function uses the token it is given, so it can be stopped with that token.

Example, from `LastApiCallService` in Database:

```csharp
public Task<bool> LoadAsync(
    string callerName,
    string leagueInstanceExternalId,
    CancellationToken cancellationToken)
{
    return ExternalCallHandler.RunCommandAsync(LoadAsync, this, noticeBoard, cancellationToken);

    async Task<bool> LoadAsync(CancellationToken token)
    {
        var lastCallUtc = await GetLastCallTimeAsync(callerName, leagueInstanceExternalId, token);

        return await limitedCallRegister.SetLastCallTimeAsync(
            callerName,
            leagueInstanceExternalId,
            lastCallUtc,
            token);
    }
}
```

The local function `LoadAsync` already knows `callerName` from the public method `LoadAsync`, so only the token is passed in.
