# FantasyInformator.Service.Nflverse

What this project does and how it works, so the code needs no analysis. Only the lines under "Rules" are rules.

`explanations/service-nflverse.spec.md` holds explanations of this code that worked for Marijn. Skip it, unless Marijn asks for an explanation; then read `explanations/general.spec.md` first.

[[_TOC_]]

## What it does

It is meant to get the kickoff times of the games, which Sleeper doesn't give. It isn't finished.

## How it works

Built:

- The HTTP client with its settings, registered in `AddNflverseServices`.
- `GameMapper`: maps a line of Nflverse's `games.csv` to a `Game`. It turns the kickoff from Eastern time into UTC, and Nflverse's team codes into Sleeper's.

Not built:

- `INflScheduleService` has the method `GetScheduleAsync(season)`, but no class implements it and nothing registers it. So Logic finds no service to wrap here yet.

## Design choices

- Knows: Domain, Shared, and Tool.MapGenerator, which runs before compiling.
- Used by: Logic.
- Its own models and mappers stay inside this project. Why: no other project needs to know what Nflverse's answers look like.
- Logic already wraps its services in `LimitedCallProxy`. Why: Marijn wants limited calls to work here the same way as for Sleeper.

## Rules

- Logic wraps each service in `LimitedCallProxy`. It handles `LimitedCallException`, so never catch that here.
- Register each service by an interface of this project, or it isn't wrapped.
