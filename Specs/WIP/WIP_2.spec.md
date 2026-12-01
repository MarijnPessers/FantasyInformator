# Integration tests for limited-call data

Integration tests, no unit tests, in `Tests/FantasyInformator.Tests`, that play every scenario of "Handling limited-call data" in `FantasyInformator.Database/README.md`.

## Stand-ins

- A fake file system, so the tests never touch the real disk.
- EF's InMemory database.
- Faked data, such as a players list.

## Open items

1. ❌ Choose the fake file system.
2. Saving limited-call data: scenarios 1 to 5.
3. Reading limited-call data: scenarios 1 to 3.
4. Any other call.
5. Saving waiting files: scenarios 1 to 3.
6. Edge cases: cancelled call and timeout.
7. After the tests: check that everything the scenarios need is in place, for example a save of player data to the database.
