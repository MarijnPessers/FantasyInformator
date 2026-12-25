# Terminology

The terms used in the method and property names, with their meaning in this application. ⚠️ marks what the code doesn't confirm.

| Term | Meaning |
|------|---------|
| Action | A message that asks a state to do something, such as `ImportAllPlayersAction`. Its handler does the work. |
| Active game | A game a player took part in. It counts for their averages, even with 0 points. |
| App connection string | The connection string of the database user that reads and writes data while the application runs. |
| Breaking notice | The Critical notice that broke the application. |
| Broken | The state of the application after a Critical notice: it shows only the Error page. |
| Caller name | The full name of the service method that makes a call, such as `FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync`. |
| Circuit | The Blazor connection between one browser tab and the server. |
| Command | A call that changes or loads something and answers only `true` or `false`. |
| Current week | The week the NFL season is in now. It comes from Sleeper and is saved with its season. |
| Database model | The class of a table, such as `PlayerDb`. |
| Data name | What a limited call gets, as shown to the user, such as "Sleeper players". |
| Display level | The lowest severity a notice needs to show as a toast. |
| Dominant position | A position that beats the other positions of a player: DL and DE. |
| EF connection string | The connection string of the database user that creates and changes tables. |
| Empty database | The database without any migration, as a choice in the Migrator. |
| Existing database model | A database model that is already in the database, as opposed to an imported one. |
| Explicit pair | A model and its other model, both written out for the map generator because the name alone doesn't tell which belong together. |
| External call | A call to an API or to the database. |
| External id | The id something has at Sleeper, such as `"KC"` for an NFL team. Our own id is `Id`. |
| External model | A class with the fields of an external service, such as the Sleeper `Player`. It is mapped to a model. |
| Fantasy position | A position a player can fill in a fantasy lineup, according to Sleeper. |
| Fantasy score | The fantasy points of one player in one game, for one league instance. Empty: didn't play. 0: active without a score. |
| Fantasy team | The team of an owner in one league instance. |
| Focus owner | You: the owner whose name is the Sleeper username in the settings. |
| Game appearance | One player taking part in one game. |
| Import | Get data from outside the application and save it in the database. |
| Imported data | What a service got from an external service, with its timestamp and caller name. |
| Injury status | None, Q (questionable), D (doubtful), OUT, IR (injured reserve) or PUP (physically unable to perform). |
| IR eligible | Allowed in an IR slot, because the injury status is IR, PUP or OUT. |
| Key mapping | The list that gives the Id of each entry in a table by its unique key, such as `"KC"` → its Id. |
| Kickoff | The time a game starts, in UTC. From Sleeper it is midnight, because Sleeper gives only the day. |
| Last 3 | The last 3 active games of a player. |
| Last-call time | The time an API call was last made. |
| League | A fantasy league over all its seasons. |
| League instance | A league in one season. |
| League slot | A slot a league instance has, and how many of it, such as 2 times RB. |
| League user | A Sleeper user in one league. It holds the team name. |
| Limited call | A call that may only be made once per timeout, such as the players call: once a day. |
| Limited call data folder | The folder where the raw data of a limited call is written before anything is done with it, so it can't get lost. |
| Limited call proxy | Stands between Logic and a Sleeper service. When a last-call time isn't known, it loads that time and calls the service again. |
| Limited call register | Holds the last-call times and which limited calls have unsaved data, in memory, for one user session. |
| Load instruction | How you get the unsaved data of a limited call into the database, as shown to the user. |
| Map | Copy an object of one class into a new object of another class, such as `Player` into `PlayerDb`. |
| Mapper | The class that does this for 2 classes. |
| Matchup | One fantasy team's side of a week in a league. We use only the points of its players. |
| Method lock | What makes a second run of a Logic method wait until the first one ends. Each method has its own. |
| Model | A class of the application itself, such as `Player`. |
| Navigation property | A property that holds another model or a list of models, such as `Player.CurrentNflTeam`. |
| Notice | A report of something that happened, for the user and the log. |
| Notice board | Where every project pins its notices. |
| Nflverse | The external service that gives the kickoff times. |
| Other model | The class a model is mapped to or from, such as `PlayerDb` for `Player`. |
| Owner | A person with a fantasy team. |
| Pin | Put a notice on the notice board. |
| Player season stats | The total, average and median fantasy score of a player in one league instance. |
| Position | What a player plays, such as QB. The place in the lineup is a slot. |
| Preferred slot | The slot a position should start in, such as RB for a RB, though FLEX is allowed too. |
| Previous league | The same league in the season before, which has its own id at Sleeper. |
| Raw data | The answer text of an external service, exactly as received. |
| Referenced table | A table that another table points to with a foreign key, such as the NFL teams for the players. |
| Reserve | Sleeper's word for injured reserve, the IR slot. |
| Reversed mapper | The same mapper with its 2 classes swapped. |
| Roster | All players of one fantasy team, according to Sleeper. |
| Roster positions | Sleeper's word for the slots of a lineup, such as QB, RB, RB, FLEX, BN. They are slots, not positions. |
| Rostered player | A player on a fantasy team, with the slot they are in now. |
| Seed | Data that a migration puts in the database, such as the NFL teams, positions and slots. |
| Severity | How serious a notice is: Debug, Information, Success, Warning, Error or Critical. |
| Sleeper | The external service with the leagues, fantasy teams, players and scores. |
| Sleeper code | The abbreviation Sleeper uses for a team or slot, such as `LAR` where Nflverse says `LA`. |
| Sleeper username | Your username at Sleeper. |
| Slot | A place in a lineup that a player can fill, such as QB, FLEX or BN (bench). |
| Slot eligibility | A slot that a position may start in, such as FLEX for RB. |
| Stack tracing level | The lowest severity a notice needs for its stack trace to go in the log. |
| Stage | Tell EF that a database model must be added, updated or deleted at the next save. |
| Starter | A player in a slot that scores points, so not on the bench, IR or taxi. |
| Startup | What the application does first: the wake-up, then the check for unsaved limited-call data. |
| State | A class that holds data for the screen, such as `PlayerState`. |
| State cycle | States that wait for each other in a circle, so none of them ever finishes. |
| State of Sleeper | The current NFL season and week. |
| Taxi | The taxi squad. ⚠️ Young players a team keeps outside its normal lineup. |
| Timeout of a limited call | The time that must pass before the call may be made again. It isn't how long a call may take. |
| Timestamp | The UTC time at which imported data was received. |
| Toast | A small message on the screen that shows a notice and disappears by itself. |
| Trace | Everything one action causes. All its notices have the same trace ID. |
| Tracking state | What a save does with a model: New is added, Pending is updated, Deleted is removed, Unchanged is skipped. |
| Unique key | The field or fields that make an entry unique in its table, such as the external id of a player. |
| Wake-up | The first call to the database, because it pauses itself when nobody uses it. |
