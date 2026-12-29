# FantasyInformator.Tests

Tests that run a whole flow, from the action a page sends to what is saved in the database. For example, one test imports all players while the database refuses to save them, and checks that the players are still in the file.

State, Logic and the projects below them run their real code, registered the same way the app registers them. Only what is outside the application is replaced by a stand-in: Sleeper, the SQL database and the disk. A test decides what they do, such as give a list of players or refuse a save.

The other test projects check one project each. This one checks that the projects work together. Not every flow gets a test, and the pages of the app aren't part of a flow test.

It knows State, and through State the projects below it. No project uses it.

[[_TOC_]]

## Flows

| Flow | Test class | What it checks |
|------|------------|----------------|
| Import all players | `ImportAllPlayersActionTests` | Sleeper allows the players call once a day, so imported players must never get lost, not even when the database fails. |
| Import the season | `ImportSeasonActionTests` | An ordinary call saves its last-call time too, may be made again right away, and writes no file. |
| Start the application | `StartUpActionTests` | The last-call times are loaded, and data that an earlier import couldn't save is found. |

## How to use it

### Writing a flow test

Write a flow test when you want to know that the projects do the right thing together, also when something goes wrong halfway.

1. Add the test to the class of its flow. A new flow gets its own class in the folder `Flows`, which derives from `FlowTests` and is named after its action: `ImportSeasonActionTests` for `ImportSeasonAction`.
2. Set what is outside the application. `SetAnswer` sets the answer of Sleeper, and `AddDataFile` adds a file with unsaved players.
3. When something must go wrong, tell the stand-in: `Database.MakeSaveFail<Player>()` makes every save of players fail, and `Files.RefusesWrite` makes every write to the disk fail.
4. Send the action in `Session`, the user session of the test.
5. Check the result: `Notices` and `ApplicationState` hold what the user session knows. `GetSavedPlayersAsync` and `GetSavedLastApiCallsAsync` read the database.

A second browser tab is a second user session: make it with `CreateSession`.

### What each test starts with

- Sleeper has no answer yet. A web call without one throws, and that becomes a Critical notice.
- The database holds only its seeds, such as the NFL teams, and the season 2001.
- There are no files.
- The database answers the wake-up.
- The state is empty.

### Adding a call to Sleeper

`SleeperStandIn` only answers the paths in its field `Paths`. When a flow calls another path, add that path there. Every path gets the same answer.
