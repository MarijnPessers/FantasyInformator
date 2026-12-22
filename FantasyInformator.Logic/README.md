# FantasyInformator.Logic

Imports data from Sleeper and nflverse, reads and writes the database, and decides when to save.

## Collect first, save once

Collect all the data of an import first, then save it with one call. Each save reads the Ids of the tables its data points to, such as all players and slots, again from the database.

Example: to import 40 fantasy teams, get all 40 teams from Sleeper first, then save them in one list. That reads those Ids once. Saving each team by itself reads the same Ids 40 times.
