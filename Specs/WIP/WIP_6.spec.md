# Season at startup

Purpose: know the year and week.

## Done

- `StartUpAsync` split up
- Step 1: State asks Logic
- Step 4: `SeasonState` holds `Year`, `CurrentWeek`, `LeagueInstances`, `Games`

## Left

- Step 2: Logic asks Sleeper service (`ISeasonLogic` has no class yet)
- Step 3: state call: year, week
