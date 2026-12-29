# Integration tests for limited-call data

## Notes

- The general names: write-ahead log, and store-and-forward for the retry.
- No package does the whole flow. For the disk part: `DiskQueue` 1.7.4 (.NET Standard 2.0, runs on .NET 10), `ModernDiskQueue` 4.0.0 (`net10.0`), `Bielu.PersistentQueues` (beta). Licenses not checked.

## Goal

Integration tests, no unit tests, in `Tests/FantasyInformator.Tests`, that play every scenario of "Handling limited-call data" in `FantasyInformator.Database/README.md`.

## Stand-ins

- Web calls: MockHttp. It can give an answer, a status outside the 200 range, a timeout, no connection, or an answer that waits.
- Files: a fake for ITextFileReader and ITextFileWriter that keeps files in memory, remembers whether one was ever written, and can refuse to write or delete.
- Database: EF's InMemory database, which can be made to give an error on a read or a save.
- Transactions: a listener that joins the transaction, remembers whether it was completed or undone, and can make completing it fail. The InMemory database never undoes a save, so tests check the listener, not the tables.
- Wake-up: a stand-in for IDatabaseWakeUpService, because the InMemory database can't run SQL.
- State: a wrapper around the real limited-call register that can keep a last-call time out of the state, and one around the store that can throw when the state is updated.
- Player service: a test class based on LimitedCallService, without [LimitedCall].
- Test calls: a test service with one limited and one ordinary call, both with made-up names.
- Faked data, such as a players list.

## Open items

2. ✅ Saving limited-call data: scenarios 1 to 5.
3. ✅ Reading limited-call data: scenarios 1 to 3.
4. ✅ Any other call.
5. ✅ Saving waiting files: scenarios 1 to 3.
6. ✅ Edge cases: cancelled call and timeout.
7. ✅ After the tests: check that everything the scenarios need is in place, for example a save of player data to the database.
8. Check that the code marked `// Unused: kept as an example.` is really unused (`LoadAllPlayersAsync`, `LoadAllOwnersAsync`, `LoadAllPlayersHandler`, `LoadAllOwnersHandler`). When it is, delete it together with its tests (`OwnerLogicTests`, `LoadAllOwnersHandlerTests`, `LoadAllPlayersHandlerTests`; `FetchAllPlayersHandlerTests` uses `LoadAllPlayersAction` to put players in the state, so give it another way).
