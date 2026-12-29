# Spec index

Everything in this file is a rule.

## Persistent specs

Read a spec file only when its "Read when" fits the current task, or when Marijn names it. When unsure whether it fits, read it. When a listed file is missing, say so before going on.

| File | Content | Read when |
|------|---------|-----------|
| `persistent/documentation.spec.md` | Documentation: which document holds what (README, `UserManual.md`, project spec), for whom, and the parts of a project's README and spec. | Before writing or changing a README, `UserManual.md` or a project spec. |
| `persistent/nflverse.spec.md` | The Nflverse data: per call its URL, the fields we use and the fields we don't, what is unofficial, and what is unknown. | Before any answer about Nflverse's data, its calls or its fields; read all of it. |
| `persistent/nugetcheck.spec.md` | NuGet check: the date the prerelease packages were last checked for a newer version, stable or prerelease. | At the start of each session. |
| `persistent/project-specific.spec.md` | Project-specific rules: projects, notices, tracing, calls, timeouts, words. | Before any answer about code. |
| `persistent/projects/<project>.spec.md` | The decisions and rules of one project. Each project has its own file. | Before any answer about the code of that project, or any change to it. |
| `persistent/projects/solution.spec.md` | The rules that count for every project. | Before any answer about code. |
| `persistent/readme-images.spec.md` | Rules for README visuals: Markdown before draw.io, where image files go, the timestamp on image links, and how the models diagram (draw.io) is drawn and kept in sync. | Adding or changing a visual in a README. |
| `persistent/roadmap.spec.md` | Roadmap: the features still to come. | Planning or designing a new feature. |
| `persistent/serilog.spec.md` | Serilog, how it works and how we use it: version, where to look, registering, settings, console sink. | Before any answer about Serilog; read all of it. |
| `persistent/sleeper.spec.md` | The Sleeper API (not the site's style): per call its URL, the fields we use and the fields we don't, what is unofficial, and what is unknown. | Before any answer about Sleeper's API, its calls or its fields; read all of it. |
| `persistent/style.spec.md` | The style of the Sleeper beta site, which our site copies: colors (light and dark), fonts, type scale, buttons, shape, and what isn't known yet. | Before any styling work: colors, fonts, spacing, layout or components. |
| `persistent/terminology.spec.md` | Terminology: each term with its meaning. | Before naming or describing anything, in code or chat. |
| `persistent/timewarp-state.spec.md` | TimeWarp.State and TimeWarp.Mediator, how they work and how we use them: version, where to look, registering, pipelines, states, actions and handlers, behaviors, copying and locking states, analyzers, tracing, Blazor, other packages, Redux DevTools. | Before any answer about TimeWarp.State; read all of it. |

## Keeping the specs up to date

- When a persistent spec file is added, suggest an entry in the table above with a description and a "Read when". When a spec file outgrows its description, suggest a new description.
- When adding or removing a spec file, except a WIP file, add it to or remove it from `FantasyInformator.slnx`.

## Project specs

- Each project, except the test projects, has its own spec file in `persistent/projects/`. Its name is the project name in lowercase, without `FantasyInformator.` and with `-` for each `.`: `service-sleeper.spec.md` for `FantasyInformator.Service.Sleeper`. The only test project with a spec file is `FantasyInformator.Tests`: `tests.spec.md`.
- A project spec is for Claude: it explains what the project does and how it works, so Claude understands it without analysing the code. Write its contents that way.
- Write each decision or rule that is specific to one project in the spec file of that project.

## Spec lists

- Work through spec lists one item at a time, group by group. After each item, report what is left: "<total> left (<group>: <n>)".
- When every item in a spec is done, offer README additions, then delete the spec.

## WIP files

- WIP files are in `Specs/WIP/`.

## NuGet check

- If `persistent/nugetcheck.spec.md` is missing, or its last-check date is 14 or more days ago, look up every prerelease NuGet package (a version with a suffix like `-beta`, `-preview` or `-rc`). Suggest an update for each one that has a newer version, stable or prerelease. Then write today's date in the file; that needs no "implement".

## Terminology

- Never choose a term: use `persistent/terminology.spec.md`, or ask Marijn and add the answer.

## TimeWarp.State

- Look on the web only when `persistent/timewarp-state.spec.md` doesn't hold the answer.
- Add every new fact to that spec, with its source. Writing to it needs no "implement".

## Serilog

- Look on the web only when `persistent/serilog.spec.md` doesn't hold the answer.
- Add every new fact to that spec, with its source. Writing to it needs no "implement".

## Sleeper API

- Look on the web only when `persistent/sleeper.spec.md` doesn't hold the answer.
- Add every new fact about the Sleeper API to that spec, with its source. Writing to it needs no "implement".

## Nflverse

- Look on the web only when `persistent/nflverse.spec.md` doesn't hold the answer.
- Add every new fact about the Nflverse data to that spec, with its source. Writing to it needs no "implement".

## Style

- Our site copies the style of the Sleeper beta site. Read `persistent/style.spec.md` before any styling work.
- When the spec doesn't say how to style or lay out something visual, search the screenshots in `Specs/screenshots/` for a way to implement it; never guess.
- When the screenshots give no clear answer, tell Marijn what you want to see on the Sleeper site; he directs you to the page.
- Add every new fact about the Sleeper site's style to that spec, with its source. Writing to it needs no "implement".
