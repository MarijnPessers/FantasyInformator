# FantasyInformator.Domain

The application's own models: a class for everything the application keeps, such as a player, a league or a game. The other projects give each other these models. For example, Service.Sleeper turns the answer of Sleeper into a `Player`, and Database saves that `Player` in its table. So only Service.Sleeper needs to know what the answer of Sleeper looks like.

Domain knows none of the other projects. App, Database, Logic, Service.Nflverse, Service.Sleeper and State use it.

[[_TOC_]]

## How to use it

### Fields that models share

- `Id`: our own id of the model, a Guid.
- `ExternalId`, on some models: the id at Sleeper, such as `KC` for an NFL team. Use it only to find the model that belongs to imported data.
- `State`: says what a save does with the model. See "Saving" in the [Database README](../FantasyInformator.Database/README.md#saving). A new model starts as `New`.

`LastApiCall` has none of these three.

### Models that point to each other

A model points to another model in two ways. A `Player` has `CurrentNflTeamId`, the `Id` of the NFL team, and `CurrentNflTeam`, the NFL team itself. Where the model comes from decides which one is filled:

| The model comes from | `CurrentNflTeamId` | `CurrentNflTeam` |
|---|---|---|
| The database | Filled | `null` |
| Sleeper or Nflverse | Empty | An `NflTeam` that holds only what the import gave: its `ExternalId` |

A list, such as `NflTeam.Players`, is `null` when it isn't filled.

### Making a new model

Make a new model for data that isn't in the database yet, such as a player that Sleeper gives:

1. Leave `Id` and `State` as they are. A save makes the `Id` in the database, but your model keeps its empty `Id`. To get the `Id`, read the model from the database after the save.
2. Fill `ExternalId`, when the model has one.
3. To point to another model, fill in that model with only its unique key, such as an `NflTeam` with the `ExternalId` `KC`, or a `Season` with the `Year` 2026. Database finds the `Id` that belongs to it when it saves the imported data.
4. Fill a list, such as `FantasyTeam.RosteredPlayers`, while you make the model. After that it can't get another list.

### The models

The diagram shows every model with its fields, except `State`.

Each box has three columns: the name of the field, its type (with the length of a text and the digits of a decimal number), and its key:

- `PK`: the primary key.
- `FK`: a foreign key, the `Id` of another model.
- `UK`: a unique key, a value that occurs only once. Two fields with `UK` in one box are unique together.
- `get`: a value that is worked out and not saved.

![Models](models.drawio.svg?t=20261226104844)

Each coloured block is a group of models that belong together, with a folder of its own in the project.

The colour of a box inside a block tells where its data comes from. The "Source legend" in the diagram shows the same colours:

- **Light turquoise:** Sleeper.
- **Light red:** Nflverse.
- **Light blue:** seeds, the data that a migration puts in the database, such as the NFL teams.
- **White:** the application itself, such as the player season stats.

#### Leagues (blue)

- **League:** a fantasy league over all its seasons. Two leagues can have the same name.
- **League instance:** that league in one season. `PreviousExternalId` is the `ExternalId` of the season before, and is empty when there is none.

#### FantasyTeams (green)

- **Owner:** a person with a fantasy team.
- **Fantasy team:** the team of an owner in one league instance. A team can have no owner; then `OwnerId` is empty.
- **Rostered player:** a player on that team, and the slot the player is in right now.

#### Players (yellow)

- **Player:** a real football player. Without an NFL team, `CurrentNflTeamId` is empty. `IsIrEligible` is true when the injury status is IR, PUP or OUT: the player may then be in an IR slot.
- **Position:** what a player plays, such as QB or LB. DL and DE are dominant: the other positions of a player with a dominant position don't count. For example, a player with LB and DE counts only as DE.
- **Player position:** a position that a player plays. A player can have more than one.
- **Game appearance:** a player who took part in a game, for the home or the away team.

#### Nfl (orange)

- **Season:** one year of NFL football, with the year it starts in. It also holds the current week, when that is known.
- **NFL team:** a real team, such as the Chiefs.
- **Game:** a real match between two NFL teams, in one week of a season.

#### Lineups (purple)

- **Slot:** a place in a lineup, such as QB or Bench.
- **League slot:** how many of one slot a league instance has.
- **Slot eligibility:** a slot that a position can start in, and whether the position is preferred there.

#### Scoring (red)

- **Fantasy score:** the points of a player in one game, for one league instance. Empty means the player didn't play, 0 means active without a score.
- **Player season stats:** the total, average and median of those points in one league instance.

#### Administration (grey)

- **Last API call:** when an API call was last made, per caller name, such as `FantasyInformator.Service.Sleeper.Services.PlayerService.GetPlayersAsync`, and per league instance. The league instance is empty when the call isn't made per league instance.
