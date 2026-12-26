# FantasyInformator.Domain

Read `solution.spec.md` too, for the rules that count for every project.

Read `FantasyInformator.Domain/README.md` too, for its relations to other projects, the meaning of each model, the diagram with their fields, and how to use a model.

[[_TOC_]]

## What it does

Domain holds the models, and two enums that they use. The only property that works something out is `Player.IsIrEligible`, so nothing can go wrong in this project and it pins no notice.

| Part | What it holds |
|------|---------------|
| `BaseEntity` | The `Id` and `State` of a model. Every model derives from it, except `LastApiCall`. See "Tracking state". |
| `Enums` | `TrackingState`: see "Tracking state". `InjuryStatus`: see "Injury status". |
| `Leagues`, `FantasyTeams`, `Players`, `Nfl`, `Lineups`, `Scoring`, `Administration` | The models, one folder per group in the README. See "Who fills and uses each model". |

## How it works

### Tracking state

1. A new model starts as `New`, because `BaseEntity` sets that.
2. A model that comes from the database is `Unchanged`: `BaseEntityMapper` in Database sets that on every model it copies.
3. Only `EntityService.SaveAllAsync` in Database with a list of models reads the state. `LeagueInstanceService` uses it to save only the new leagues; nothing else but tests reaches it.

- A save of imported data doesn't look at the state: it compares each model with the database.
- Only tests set `Pending` or `Deleted`.

### External ids and unique keys

`ExternalId` holds a different id of Sleeper per model:

| Model | `ExternalId` |
|-------|--------------|
| `League` | The league id of the league instance it was first saved with |
| `LeagueInstance` | The league id, which is new every season |
| `Owner` | The user id |
| `FantasyTeam` | The roster id, which is unique only within its league instance |
| `Player` | The player id |
| `NflTeam` | The team code |
| `Slot` | The slot code, such as `SUPER_FLEX` |
| `Game` | Nothing fills it yet, while its table allows each value only once |

- `LeagueInstance.PreviousExternalId` holds the league id of the season before. Database uses it to find the league of an imported league instance: see "Saving league instances" in `database.spec.md`.
- `Season` has no `ExternalId`: its unique key is `Year`. The unique key of `Position` is `Abbreviation`.
- The unique key of every other model without `ExternalId`, except `LastApiCall`, is the pair of `Id`s of two other models, such as `PlayerId` and `PositionId` for `PlayerPosition`. The diagram shows them with `UK`.
- `LastApiCall` has no `Id`. Its `CallerName` and `LeagueInstanceExternalId` together are the primary key of its table.
- Every list has `init` instead of `set`. That is why it can only be filled while the model is made.

### Injury status

- Each value has its full name in a `[Description]`, such as "Questionable" for `Q`. Nothing reads those descriptions.
- Database saves the name of the value, such as `IR`. So when a value gets another name, the saved names no longer match.
- Only a test uses `IsIrEligible`.

### Who fills and uses each model

The running application uses only `Season` and `LastApiCall`. Nothing starts the code for the other models yet.

| Model | Filled by | Used by |
|-------|-----------|---------|
| `League`, `LeagueInstance` | `LeagueService` in Service.Sleeper | `LeagueInstanceService` in Database saves them, but nothing calls it |
| `LeagueSlot` | `LeagueService` in Service.Sleeper | Nothing |
| `Owner` | `FantasyTeamService` in Service.Sleeper | `OwnerState`, but nothing sends `LoadAllOwnersAction` |
| `FantasyTeam` | `FantasyTeamService` in Service.Sleeper | `FantasyTeamService` in Database reads and saves them, but nothing calls it |
| `RosteredPlayer` | `FantasyTeamService` in Service.Sleeper | Nothing |
| `Player` | `PlayerService` in Service.Sleeper | `PlayerLogic` saves them, but nothing sends `ImportAllPlayersAction` |
| `PlayerPosition` | `PlayerPositionsMapper` in Service.Sleeper, which only tests use | Nothing |
| `Position`, `NflTeam`, `Slot` | The mappers of Service.Sleeper and Service.Nflverse, with only their unique key. The full ones are seeds in Database, which nothing reads as models. | Database, to find the foreign key of the model that points to them |
| `SlotEligibility` | Nothing. They are seeds in Database, which nothing reads as models. | Nothing |
| `Season` | `NflService` in Service.Sleeper | `SeasonState`, which takes the years and the current week from it |
| `Game` | `GameMapper` in Service.Nflverse, which only tests use | Nothing |
| `GameAppearance` | `ScoringService` in Service.Sleeper, with only the player | Nothing |
| `FantasyScore` | `ScoringService` in Service.Sleeper | Nothing |
| `PlayerSeasonStats` | Nothing | Nothing |
| `LastApiCall` | `LimitedCallRegister` in State, with the times that Database gives it. Only tests use the mapper in Database. | `ApplicationState`, and the import page of the App |

- Nothing uses `Position.IsDominant` and `SlotEligibility.IsPreferred`, except that Database saves them.
- An import sets `Season.CurrentWeek` only for the current season. An earlier season keeps the week of its last import.
- `FantasyScore.Points` can be 0 for a player who didn't play, because Sleeper doesn't tell the two apart. See "Matchups" in `sleeper.spec.md`.
- `ApplicationState` holds `LastApiCall` without `[CloneShared]`. So it may only have auto-properties: see `timewarp-state.spec.md`.

### Adding or changing a model

1. Put a new model in the folder of its group and derive it from `BaseEntity`. Its class name may occur only once in the project: see "When it fails" in the README of Tool.MapGenerator.
2. Give it a database model in Database: the same name plus `Db`, in the folder with the same name, with the same navigation properties. Without it, Database doesn't compile, because Tool.MapGenerator writes a `.Map()` for every model that derives from `BaseEntity`.
3. In Database, write its mapper, add its table to the `Schema` class of its group, and add its `DbSet` to `FantasyInformatorDbContext`. What happens without a mapper is under "Mapping errors" in `shared.spec.md`.
4. Make a migration: see "EF commands" in the README of Database.
5. Change the diagram as "Models diagram" in `readme-images.spec.md` says, and the description of the model below it in the README.

For a changed field, do steps 3 to 5, and change it in the database model too.

## Design choices

- `League` and `LeagueInstance` are two models. Why: every year, Sleeper starts a league over as a new league with a new id.
- `FantasyTeam.OwnerId` can be empty. Why: Sleeper can give a roster without an owner.

Questions for Marijn, because the reason isn't written down anywhere. Replace each question with the choice and its reason once it is answered:

- Why does `LastApiCall` have no `Id` and `State`, while every other model does?
- Why do DL and DE beat the other positions of a player?

## Rules

- Domain never knows another project.
- Put only models here, no logic.
- The injury statuses Q and D are only for showing. Never keep a player out of the lineup because of them.
