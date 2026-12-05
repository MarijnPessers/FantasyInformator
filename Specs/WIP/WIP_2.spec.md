# Integration tests for limited-call data

## Notes

- The general names: write-ahead log, and store-and-forward for the retry.
- No package does the whole flow. For the disk part: `DiskQueue` 1.7.4 (.NET Standard 2.0, runs on .NET 10), `ModernDiskQueue` 4.0.0 (`net10.0`), `Bielu.PersistentQueues` (beta). Licenses not checked.

## Goal

Integration tests, no unit tests, in `Tests/FantasyInformator.Tests`, that play every scenario of "Handling limited-call data" in `FantasyInformator.Database/README.md`.

## Stand-ins

- A fake file system: the code gets `IFileSystem` injected; the app registers `FileSystem`, the tests `MockFileSystem` (`TestableIO.System.IO.Abstractions`).
- EF's InMemory database.
- Faked data, such as a players list.

## Open items

2. Saving limited-call data: scenarios 1 to 5.
3. Reading limited-call data: scenarios 1 to 3.
4. Any other call.
5. Saving waiting files: scenarios 1 to 3.
6. Edge cases: cancelled call and timeout.
7. After the tests: check that everything the scenarios need is in place, for example a save of player data to the database.
8. Check that the code marked `// Unused: kept as an example.` is really unused (`LoadAllPlayersAsync`, `LoadAllOwnersAsync`, `LoadAllPlayersHandler`, `LoadAllOwnersHandler`). When it is, delete it together with its tests (`OwnerLogicTests`, `LoadAllOwnersHandlerTests`, `LoadAllPlayersHandlerTests`; `FetchAllPlayersHandlerTests` uses `LoadAllPlayersAction` to put players in the state, so give it another way).
