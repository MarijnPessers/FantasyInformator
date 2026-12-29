# Removing project-specific.spec.md

`Specs/persistent/project-specific.spec.md` goes away. Before it goes, check that every rule in it is in another file:

- A rule that counts for the whole solution belongs in `Specs/persistent/projects/solution.spec.md`.
- A rule that counts for one project belongs in the README or the spec of that project, as `Specs/persistent/documentation.spec.md` says.

## Per rule

1. Check the rule against the code. When it is no longer true, tell Marijn and don't move it.
2. Look for the rule in the file under "Should be in". That column is a proposal.
3. When the rule isn't there, show Marijn the text to add.
4. Put ✅ before the rule when it is in another file, or when Marijn says that it can go.

## Rules

The numbers are the lines in `project-specific.spec.md`.

### Projects

| Line | Rule | Should be in |
|------|------|--------------|
| 7-14 | ✅ Which project knows which | README of each project |
| 15 | ✅ What Shared is | README of Shared |
| 16 | ✅ The App tells State what to change | Spec of App |
| 17 | State holds little logic, and matches imported data by `ExternalId` | Spec of State |
| 18 | ✅ Logic holds the commands and decides when to save | Spec of Logic |
| 19 | Database keeps the saves of limited calls in a file. ⚠️ Probably no longer true: `LimitedCallService` in Shared writes the data file. | Spec of Shared |
| 20 | ✅ Sleeper and Nflverse mappers copy one way | Specs of Service.Sleeper and Service.Nflverse |
| 21 | ✅ Database mappers derive from `EntityMapper` | Spec of Database |
| 22 | Map only with the generated `.Map()` | `solution.spec.md` |
| 23-26 | ✅ Aliases for the services that Logic uses | Spec of Logic |
| 27 | ✅ The site uses Tailwind | Spec of App |

### State

| Line | Rule | Should be in |
|------|------|--------------|
| 31 | ✅ State uses TimeWarp.State 12 | `timewarp-state.spec.md` |
| 32 | ✅ The store is the only source of truth | Specs of State and App |

### Notices

| Line | Rule | Should be in |
|------|------|--------------|
| 36 | ✅ Each project pins a notice about every expected error it catches | `solution.spec.md` |
| 37 | ✅ Where `Notice`, `NoticeLevel`, `INoticeBoard` and `NoticeBoard` are | Specs of Shared and State |
| 38 | Whatever reports gets `INoticeBoard` and doesn't know who reads | Spec of Shared |
| 39 | ✅ `NoticeBoard` sends `PinNoticeAction`, and nothing waits for it | Spec of State |
| 40 | ✅ State pins a notice by sending `PinNoticeAction` itself | Spec of State |
| 41 | ✅ Whoever shows notices reads `NoticeState` | Spec of App |
| 42 | ✅ What State does when it gets `null` or `false` back | Spec of State |
| 43 | ✅ What a notice holds | Spec of Shared |
| 44 | ✅ When the App shows a notice | Spec of App |
| 45 | The App can group notices by trace ID | Spec of App |

### Tracing

| Line | Rule | Should be in |
|------|------|--------------|
| 49 | ✅ Each action a page sends gets its own trace | Spec of State |
| 50 | ✅ The activity is created directly, and why | Spec of State |
| 51 | ✅ When an action starts a new trace | Spec of State |
| 52 | No method passes the trace ID as a parameter | `solution.spec.md` |

### Calls, retries and timeouts

| Line | Rule | Should be in |
|------|------|--------------|
| 56 | ✅ What Logic answers State | Spec of Logic |
| 57 | ✅ Logic decides per feature what happens after a failure | Spec of Logic |
| 58 | ✅ Logic gives the whole `ImportedData<T>` to Database | Spec of Logic |
| 59 | No circuit breaker and no rate limiter | `solution.spec.md` |
| 60 | ✅ Every API and database call goes through `ExternalCallHandler` | `solution.spec.md` |
| 61-64 | The timeouts and retries | Specs of the projects that make the calls |
| 65-67 | What happens after a timeout | Specs of the projects that make the calls |
| 68 | ✅ The wake-up call at startup | Specs of Database, Logic and App |
| 69-74 | Database calls: contexts, temporary SQL errors, cancels, saves, and the Migrator's retry | Specs of Database and Migrator |

### Tests

| Line | Rule | Should be in |
|------|------|--------------|
| 78 | ✅ What `FantasyInformator.Tests` holds | `solution.spec.md` |

### Words

| Line | Rule | Should be in |
|------|------|--------------|
| 82 | The project's words | `terminology.spec.md` |
| 83 | The words never to use for them | `terminology.spec.md` |
| 84 | Navigation property, never "link" | `terminology.spec.md` |

## When every rule has ✅

1. Check that `Specs/index.spec.md` has a row for `solution.spec.md`, with "Before any answer about code" as its "Read when".
2. Remove the row of `project-specific.spec.md` from `Specs/index.spec.md`.
3. Delete `Specs/persistent/project-specific.spec.md`. It isn't in `FantasyInformator.slnx`.
