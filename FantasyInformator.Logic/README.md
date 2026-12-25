# FantasyInformator.Logic

Imports data from Sleeper and nflverse, reads and writes the database, and decides when to save.

## The method lock

Each Logic method runs once at a time. A second run waits until the first one ends, also when it comes from another browser tab. `MethodLockProxy` does this for every Logic class registered in `AddLogicServices`.

Example: two browser tabs import the players at the same time. The second import starts when the first one is done.

Never call a Logic method from another Logic method. A method that ends up calling itself this way waits forever.

## Collect first, save once

Collect all the data of an import first, then save it with one call. Each save reads the Ids of the tables its data points to, such as all players and slots, again from the database.

Example: to import 40 fantasy teams, get all 40 teams from Sleeper first, then save them in one list. That reads those Ids once. Saving each team by itself reads the same Ids 40 times.
