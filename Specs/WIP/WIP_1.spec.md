# Vraag naar de lock

Focus of the next session: ask Marijn about the lock (`StateLockBehavior`) before changing anything else. He was unhappy with how the session went, so propose small steps and wait for "implement".

## Where things stand

- Spinners: see `FantasyInformator.State/README.md` and `FantasyInformator.App/README.md`, section "Spinners".
- Notices (replaced progress reports): see `specs/persistent/conventions.spec.md` ("State", "Notices"), `FantasyInformator.Shared/README.md` and `FantasyInformator.App/README.md` ("Toasts").
- TimeWarp facts found this session (no action serialization, `StateTransactionBehavior` copy, `IStore.GetSemaphore`, our `StateLockBehavior`): `specs/persistent/timewarp-state.spec.md`, section "Behaviors".
- The lock itself: `FantasyInformator.State/Behaviors/StateLockBehavior.cs`, declared in `FantasyInformator.State/MediatorAssembly.cs` at order 250. Tests: `Tests/FantasyInformator.State.Tests/Behaviors/StateLockBehaviorTests.cs`.
- Why it exists: two actions on the same state on different threads (for example `NoticeBoard.Pin` from a service) each clone the same old state in `StateTransactionBehavior`, and the last `SetState` wins, so a notice can be lost.
- A State-folder restructure (Store folders like Domain) was tried and fully undone at Marijn's request. Don't redo it unless he asks.
- Nothing has been built or tested in this session; Marijn does that.

## Open items

1. Ask Marijn what he wants to know or change about the lock, and act only on that.
2. ❌ Not verified: whether anything else in TimeWarp.State `v12.0.0-beta.8` waits on `IStore.GetSemaphore` (only four files were read; GitHub code search needs a sign-in).
3. Decide with Marijn whether `UseStateTransactionBehavior` stays on in the app now that `StateLockBehavior` lines actions up per state.
4. ⚠️ `StateLockBehavior` makes a handler that sends an action to its own state wait forever. Check this still holds for every handler when new ones are added.
5. `FantasyInformator.App/README.md` ("Spinners") shows `MainLayout` using `StartSpinnerAsync`, but Marijn changed `MainLayout.razor.cs` back to `new DatabaseState.DatabaseWakeUpAction(Texts.ConnectingToDatabase)`. Ask which is meant and align the README or the code.
6. `FantasyInformator.State/README.md` uses `Texts.LoadingLeague` in an example; that text doesn't exist.
7. ⚠️ The 30-second "database not available" at startup was blamed on SqlClient giving up its login retries (error 40613). `DatabaseWakeUpService` now sets `ConnectRetryInterval` 10 s and `ConnectRetryCount` = `WakeUpTimeout` / 10 s. Not verified against a sleeping database.
8. Git: the 106 MB Tailwind program was committed in `7db0844` and blocked the push. Marijn was given a `git filter-branch` command; check whether the push has gone through.
9. ✅ `specs/WIP/WIP_1.spec.md` items 1–3 (spinner, error state, snackbar) look done by this session's spinner and toast work. Ask Marijn before marking them ✅.

## Suggested skills

- `mattpocock-skills:grilling`: to go through the lock design with Marijn question by question (item 1, 3).
- `mattpocock-skills:diagnosing-bugs`: if the startup timeout (item 7) still happens.
- `mattpocock-skills:code-review`: to review the notice and lock changes since commit `963e822`.
