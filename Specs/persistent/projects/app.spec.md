# FantasyInformator.App

Read `solution.spec.md` too, for the rules that count for every project.

Read `FantasyInformator.App/README.md` too, for its settings, its relations to other projects and how to start it.

[[_TOC_]]

## What it does

It draws the pages and menus from the states, and sends an action to State when the user does something. It is a Blazor Server application: the components run on the server, and each browser tab has its own connection, the circuit.

| Part | What it does |
|------|--------------|
| `Program.cs`, `Extensions/WebApplicationBuilderExtensions`, `Extensions/WebApplicationExtensions` | Register everything and start the application: see "Starting". |
| `Components/App.razor`, `Components/Routes.razor` | The HTML page around everything, and the choice of the page by its address: see "Pages". |
| `Components/Layout/MainLayout` | Sends the startup action and decides what shows: see "The layout". |
| `Components/Layout/TopMenu`, `TopMenuItem`, `YearDropdown` | See "Top menu". |
| `Components/Layout/LeftMenu`, `LeftMenuItem`, `LeftSubmenuItem` | See "Left menu". |
| `Components/Layout/Toaster` | See "Toasts". |
| `Components/Layout/Spinner` | See "Spinner". |
| `Components/Layout/ReconnectModal`, `Components/Errors/`, `Circuits/CircuitIdHandler` | See "Errors". |
| `Components/Pages/` | One component per page: see "Pages". |
| `Components/Controls/` | Parts of the pages: `ImportSeasonButton`, `ImportTables`, `ImportDependencies`, `LastCallsPerLeague`, `ReloadLabel` and `CopyButton`. |
| `Components/Styling/` | `MenuColor`: the colors of the menu items. `NoticeLevelExtensions`: the color of a toast. |
| `Components/Svg/` | The logo and the icons, each a component. An icon takes the text color of its parent. |
| `ExternalData/` | `ImportCalls`: the description of each import call. `LastCall`: when a call was last made, as shown to the user. See "Import page". |
| `Extensions/TimeSpanExtensions` | `ToLargestUnitText`: see "Times". |
| `Settings/AppSettings` | The settings in the `App` section. |
| `Resources/Texts` | The texts the user sees. Not in it: the texts of `ReconnectModal`, `Home`, `NotFound` and the dummy buttons and pages. |
| `.tailwind/`, `wwwroot/css/` | See "Styles". |

## How it works

### Starting

1. `AddSerilog` registers Serilog with the `Serilog` section: see "How we register" in `serilog.spec.md`.
2. `AddBlazor` registers the components and one `CircuitIdHandler` per circuit.
3. `AddAppOptions` reads the `App` section. Nothing checks it at startup: see "Toasts" for what a wrong value does.
4. `AddStateServices` registers State and, through it, every other project. Those check their own settings, so the application doesn't start when one is wrong.
5. `UseHttpPipeline` sends HTTP to HTTPS, and an unknown address to `/not-found`. Outside `Development`, it also sends an exception in a request to `/Error` and turns on HSTS.
6. `MapBlazor` makes the files in `wwwroot` and the pages available.

The project file references `Microsoft.EntityFrameworkCore.Design`, because `dotnet ef` uses the App as startup project: see `migrator.spec.md`.

### Pages

`App.razor` holds the links to the two CSS files, `Routes` and `ReconnectModal`. `Routes` runs without prerendering, so a component runs only once the circuit is open. A page therefore never gets an `HttpContext`.

| Address | Component | What it shows |
|---------|-----------|---------------|
| `/` | `Home` | A fixed text |
| `/dummy/<number>` | `Dummy` | "Dummy" and the number |
| `/import-external-data/<caller name>` | `ImportExternalData` | See "Import page". |
| `/unsaved-data/<caller name>` | `UnsavedData` | See "Unsaved data page". |
| `/Error` | `Error` | See "Errors". |
| `/not-found`, and every unknown address | `NotFound` | That the page doesn't exist |

### The layout

`MainLayout` is around every page. It is made once per user session.

1. It sends `StartUpAction` with the spinner text "Connecting to database", and waits for it. What that action does is under "Startup" in `state.spec.md`. Meanwhile only the spinner and the toasts show.
2. After that, it shows one of these:

   | When | What shows |
   |------|------------|
   | The application is broken | `Error` with the breaking notice, without menus |
   | The database is awake | `TopMenu`, `LeftMenu` and the page |
   | The database isn't awake | Nothing. Only a toast tells that the database isn't available. |

`Spinner`, `Toaster` and `FrontEndError` are always there, also when the application is broken.

`MainLayout` reads the states through `IStore`, so an action doesn't refresh it. It draws again only when the startup is done, and when the user goes to another page. So when the application breaks after the startup, the user first sees only the toast of the Critical notice, and the Error page after going to another page.

### Top menu

- The logo opens the home page.
- 4 dummy buttons open the dummy pages. The one whose page is open is teal.
- `YearDropdown` shows the years of `SeasonState.AllSeasons`, the biggest first, and nothing while there are none. Picking a year sends `ChangeYearAction`. Nothing else in the App reads the picked year.

### Left menu

The menu has 2 items, each with a submenu:

| Item | Submenu | Color |
|------|---------|-------|
| "Import external data" | One item per call in `ImportCalls.All`, which opens its import page | Teal |
| "Unsaved data" | One item per limited call in `ApplicationState.LimitedCallsWithUnsavedData`, which opens its unsaved data page. None: the text "Everything is saved." | Orange, and none when everything is saved |

- An item under "Unsaved data" shows the data name of the limited call, or the caller name when no `[LimitedCall]` belongs to it. Its tooltip is the caller name.
- `LeftMenuItem` opens a page instead of a submenu when it gets an `Href`. Only tests do that.
- A `MenuColor` is a Tailwind class that sets the CSS variable `--menu-color`. The bar on the left of an item uses it, and the whole item while its page is open.

Opening and closing is done in HTML and CSS, without C#:

- The button at the bottom is a hidden checkbox. While it is checked, the menu is a narrow bar with only icons, and hovering an icon shows its text and submenu over the page. After a page refresh, the menu is wide again.
- A submenu is a `<details>`. `LeftMenu` makes the items again at every navigation (`@key` with the address), so a submenu that the user opened closes.
- The submenu that holds the open page stays open, and can't be closed.

### Import page

`ImportCalls` holds the 9 import calls, each as an `ImportCall`: its caller name, data name, source, example address, the tables it fills, the calls that must be done first, and whether it is made per league instance. The caller names are written out by hand. Nothing checks them against the services: with a wrong one, the page shows "Unknown" as time and "None" as minimum time. Tests check that each call stands below the calls it depends on, and that each caller name is there once.

`ImportExternalData` shows one of them:

1. It finds the import call with the caller name in the address. None: "There is no import call with this name."
2. Only for the season, it shows `ImportSeasonButton`, which sends `ImportSeasonAction`. A failed import shows only as a toast.
3. It gets the last calls with that caller name from `ApplicationState.LastApiCalls`:
   - A call that is made per league instance, and was made before: `LastCallsPerLeague`, a table with one line per league.
   - Any other call: the time and age of the last call, or "Unknown" when it was never made.
4. It shows the timeout of the `[LimitedCall]` as minimum time to reload, or "None" when the call isn't limited.
5. When the call was made before, `ReloadLabel` shows "Can be reloaded" when the age is at least the minimum time, or when there is no minimum time. Otherwise it shows "Too soon". It only informs: `LimitedCallService` in Shared does the real check.

The page refreshes after each action on `ApplicationState`, so a new last-call time shows right away.

### Unsaved data page

`UnsavedData` shows the unsaved data of the limited call with the caller name in the address:

1. The data name, the load instruction and the timeout come from its `[LimitedCall]`. None: the caller name as name, no instruction, and "Unknown" as minimum time.
2. The time the data was received comes from `ApplicationState.LimitedCallsWithUnsavedData`. It isn't there, because the data is saved or the data file couldn't be read: "Unknown" as time and age.
3. `ReloadLabel` shows only when both the age and the `[LimitedCall]` are known.
4. The file location is the path that `ILimitedCallDataFile` gives. The page doesn't check whether the file exists.

### Times

- `ToLargestUnitText` gives a time in its largest unit only, rounded down, such as "1 day" for 47 hours. A time below 0 becomes "0 seconds".
- An age is counted up to the moment the page opened, and doesn't go on while the page is open. So data that was received after that is "0 seconds" old.
- A date shows in the local time of the PC the App runs on, such as "26 December 2026, 11:50". Only the Error page shows UTC.

### Toasts

`Toaster` shows notices at the top right of the page, over the spinner.

1. After each action on `NoticeState`, it goes through the notices that it hasn't handled yet, the oldest first.
2. It makes a toast when the notice is marked to show to the user (`ShowToUser`), or when its severity is at or above `DisplayLevel`.
3. The toast disappears after `ToastDuration`, or when the user clicks it.

A toast shows the header and message of the notice. The color of its bar depends on the severity:

| Severity | Color |
|----------|-------|
| Debug | Gray |
| Information | Light blue |
| Success | Green |
| Warning | Orange |
| Error, Critical | Red |

The `App` section is first read when there is a notice. ⚠️ With a wrong value, such as a severity that doesn't exist, nothing tells what is wrong: a notice that isn't marked to show to the user never shows, and any other toast stays until the user clicks it.

### Spinner

`Spinner` draws a dark layer over the whole page with a spinning football and a text, while `SpinnerState.IsSpinnerShown` is `true`. It shows the text of `ShownSpinner`, or "Loading" when that has none. How a spinner starts and ends is under "Spinners" in `FantasyInformator.State/README.md`.

`wwwroot/css/spinner.css` spins the football, counts the dots behind the text, and keeps the layer invisible for the first 0.25 seconds.

### Errors

| What goes wrong | What shows |
|-----------------|------------|
| A Critical notice, such as an exception in an action | `Error`, with the breaking notice: see "The layout" |
| An exception in a component, outside an action | `FrontEndError`. Blazor stops the circuit. |
| The browser loses the connection with the server | `ReconnectModal` |
| `CopyButton` can't put its text on the clipboard (`JSException`) | A Warning notice, "Copy failed". Any other exception throws on. |

**`Error`** shows the header, message, trace ID (as "Request ID"), time, action name, exception, stack trace and data of the notice, and leaves out what is empty. The stack trace is the one of the exception, or the one of the notice when the exception has none. A `CopyButton` copies the trace ID, the exception, the stack trace or the data. Only a page refresh, which starts a new user session, gets the user out of it.

At the address `/Error` there is no notice, so it shows a general text and the exception of the request. ⚠️ That exception probably never shows, because a page never gets an `HttpContext`. Only tests give it one.

**`FrontEndError`** is always on the page, but hidden. Blazor finds it by its id, `blazor-error-ui`, and shows it over everything. It shows the circuit ID, which `CircuitIdHandler` keeps when the circuit opens. Its "Reload" button refreshes the page, and its cross hides it.

**`ReconnectModal`** runs in the browser only, with its own JavaScript file. Blazor tells it the state of the connection:

- Connecting again: it shows that, with the seconds until the next try.
- That failed: a "Retry" button. It also tries again when the user comes back to the browser tab. When the server no longer knows the circuit, it tries to resume the circuit, and otherwise refreshes the page.
- The server paused the circuit: a "Resume" button. When resuming fails, it says so or refreshes the page.
- The server refused the connection: it refreshes the page.

### Styles

The target `BuildTailwind` in the project file runs the Tailwind program before each build, when a `.css` file in `.tailwind` or a `.razor` or `.cs` file in `Components` is newer than `wwwroot/css/tailwind.css`.

- `.tailwind/tailwind.css` is the source. It holds the animations of `ReconnectModal`, and styles for Blazor's own forms and error boundary, which nothing uses.
- `.tailwind/colors.css` holds the colors. The `dls` colors are those of Sleeper: see `style.spec.md`. Nothing uses the others, such as `primary` and `danger`.
- `wwwroot/css/tailwind.css` is the result, and is in git.
- `wwwroot/css/spinner.css` is written by hand and doesn't go through Tailwind.

To see a new Tailwind class during hot reload, without a build, run this in the App folder: `.tailwind\<version>\tailwindcss-windows-x64.exe -i .tailwind\tailwind.css -o wwwroot\css\tailwind.css --watch`.

To update Tailwind:

1. Change `TailwindVersion` in the project file.
2. Put the program of that version in its folder, as "Before the first run" in the README says.
3. Save a file in `.tailwind` again. A change to the project file alone doesn't run Tailwind.

## Design choices

- The spinner is invisible for the first 0.25 seconds. Why: a call that ends quickly then never shows it.
- When the database doesn't wake up, only a toast tells it. Why: the user closes the application then.
- `CircuitIdHandler` is registered twice, with one instance. Why: Blazor calls it as `CircuitHandler`, and `FrontEndError` reads the circuit ID from that same one.
- `FrontEndError` shows the circuit ID and not the exception. Why: the exception is only in the server log, and that ID finds it there.
- `LastCallsPerLeague` shows the external id of a league, not its name. Why: State doesn't hold the leagues. A `#warning` in the file is the reminder.
- The Tailwind program isn't in git. Why: it is 106 MB, which blocked the push.

## Rules

- Read data for the screen only from a state. To change something, send an action to State; never call Logic.
- A part that shows notices reads them from `NoticeState`.
- Read `style.spec.md` before any styling work.
- Write Tailwind classes only in files in `Components`. Tailwind doesn't look anywhere else.
- Never edit `wwwroot/css/tailwind.css` by hand.

## Questions for Marijn

Remove a question when it is answered, and put the answer under "Design choices".

1. ❓ Why Blazor Server, and why without prerendering?
2. ❓ Why does the site copy the style of Sleeper?
3. ❓ Must the Error page show right away when the application breaks after the startup? Now it shows only after going to another page: see "The layout".
4. ❓ Why does the spinner have its own CSS file, while `style.spec.md` says never to use custom CSS?
5. ❓ Why are the caller names in `ImportCalls` written out by hand?
6. ❓ Must `UserManual.md` describe the pages, the menus, the toasts and the spinner for the user? It is empty, and the README of the App no longer describes them.
