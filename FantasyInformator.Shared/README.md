# FantasyInformator.Shared

The application's own library. It holds the code that more than one project needs, so no project has to write it again. For example, getting the players from Sleeper and saving them in the database go through the same code. When one of them takes too long, that code reports it on the notice board.

Shared knows none of the other projects. App, Database, Logic, Service.Nflverse, Service.Sleeper and State use it.

[[_TOC_]]

## Settings

The settings are in the `Shared` section. The Sleeper username belongs to a person and the folder to a PC, so both are in .NET user secrets.

| Setting | Meaning | Without the setting |
|---|---|---|
| `SleeperUsername` | Your Sleeper username. The owner with this name becomes the focus owner. | Not in the user secrets: the application starts with the text "Set in secret.json" from `appsettings.json` as the username, so it finds no focus owner. Empty: the application doesn't start. |
| `LimitedCallDataFolder` | The folder where the data of a limited call, such as the Sleeper players, is written as a JSON file until it is saved in the database. | Not in the user secrets: the file goes in a folder named "Set in secret.json", inside the folder the application runs in. Empty: the file goes in the folder the application runs in. |

## How to use it

### Session records

Add a session record when every project must reach the same object, such as the notice board.

1. Put its interface in `FantasyInformator.Shared/SessionRecords/<name>/`.
2. Put the class that implements it in `FantasyInformator.State/<name>/`. That class gets `ISender<ClientPipeline>` in its constructor and sends an action after every change.
3. Register it in `AddStateServices` in `FantasyInformator.State/Extensions/StateServiceCollectionExtensions.cs`: scoped, such as `NoticeBoard`, or transient, such as `LimitedCallRegister`.

### Notice board

Pin a notice when something goes wrong that you expect can go wrong, such as an imported player whose NFL team isn't in the database. Then give back `null` when data was asked for, or `false` when something had to be done.

1. Add `INoticeBoard` to the constructor of your class.
2. Call `Pin` with a `Notice`.

### External call handler

Run every API or database call through `ExternalCallHandler`. A timeout, a cancel or a database error then pins a notice by itself.

- `ExternalCallHandler.GetAsync` is for a call that gets data. It gives back the data, or `null` after a timeout, a cancel or a database error.
- `ExternalCallHandler.RunCommandAsync` is for a call that does something, such as a save. It gives back what the call gives back, or `false` after a timeout, a cancel, a database error or a failed save.

Any other error throws on, such as an API call without internet.

### Reading Ids

A save reads the Ids of whole tables. Planned: only the Ids it needs.

### Mappers

Write a mapper to copy an object of one class into a new object of another class, such as a `Player` into a `PlayerDb`.

- `Mapper<TModel, TOtherModel>` copies both ways, such as between `Player` and `PlayerDb`. It copies the navigation properties too.
- `OneWayMapper<TInput, TModel>` copies one way, such as from a `User` of Sleeper into an `Owner`. When the model needs more than one object, the input is a tuple.

1. Derive your mapper from the base class in your project: `EntityMapper` in Database, `SleeperMapper` in Service.Sleeper or `NflverseMapper` in Service.Nflverse. In a project without one, first write a class that derives from `MapContext`, which says which properties are navigation properties, and a base class that makes that context.
2. Copy the fields in the protected `Map` method, one for each way. Leave out the navigation properties when you copy both ways. In a one-way mapper, fill them there yourself.
3. Add a one-way mapper to the lookup class of your project, such as `SleeperMapLookup`.
4. Call `.Map()` on the object, on the tuple or on a list of them. That method is written just before your project compiles: see the [MapGenerator README](../Tools/FantasyInformator.Tool.MapGenerator/README.md).
