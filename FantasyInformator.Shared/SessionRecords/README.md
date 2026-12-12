# Session records

A session record is an object that every project can reach, one per user session. A project uses it through its interface in this folder. State holds the class behind each interface and registers it once per user session (scoped). The class is in State, not in Shared, because it sends actions to the State store, and Shared doesn't know State. After every change, that class sends an action, so the State store holds the same data and the App can show it.

- `Notices`: `INoticeBoard`. A project pins a notice, such as a Warning with the header "Players import failed" and a message. `NoticeBoard` sends `PinNoticeAction`, and the App shows the notice as a toast. A Critical notice marks the application broken, and the App then shows it on the Error page.
- `LimitedCalls`: `ILimitedCallRegister`. The Database sets the last-call time of a caller name, such as `FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync` at 2026-12-05 09:30 UTC. The Sleeper service reads that time to decide whether the call may be made again; the players call may be made once a day. `LimitedCallRegister` sends `UpdateLastApiCallsAction`, which fills `ApplicationState.LastApiCalls`.

## Adding a session record

1. Put its interface in `FantasyInformator.Shared/SessionRecords/<name>/`.
2. Put the class that implements it in `FantasyInformator.State/<name>/`. It gets `ISender<ClientPipeline>` injected and sends an action after every change, without waiting for it.
3. Register it scoped in `AddStateServices` in `FantasyInformator.State/Extensions/StateServiceCollectionExtensions.cs`.
