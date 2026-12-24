# FantasyInformator.App (Blazor)

The front end. It shows state and starts actions. It holds no retrieval, database or mapping code.

- Blazor Server.
- State: TimeWarp.State. Whether its actions and handlers can live in another project is not verified.
- Every page has a code-behind. The markup holds no logic except loops and `if` on booleans.
- The overview has one tab per season, current year first. Leagues are styled divs.
- Opening the overview loads the stored seasons, leagues and rosters from the database. Sleeper calls and saves need a button.
- The browser warns when you leave with unsaved changes.
- `MainLayout` wakes the database first and shows a spinner with "Connecting to database". If it fails, it shows that the database isn't available. Once the database answers, a warning shows for each limited call, such as the players call, whose data was fetched but isn't saved yet.
- After that, startup loads the saved seasons from the database. When there are none, it first imports the season from Sleeper and saves it.
- The app finds you in the list of owners by the name in `FocusOwnerName` (in `appsettings.json`, under `State`), for example `GoudaCheesewizz`. That owner is the focus owner.

References `FantasyInformator.Domain` and `FantasyInformator.State` (the latter to register the services).

Settings that belong to a person or PC come from .NET user secrets: the Sleeper username, the database connection string and the limited-call data folder (`LimitedCallDataFolder`).

## Settings

The settings are in `appsettings.json`; `appsettings.example.json` shows what each value looks like. The settings that belong to a person or PC come from .NET user secrets instead.

The `App` section is the App's own:

| Setting | Meaning | Without the setting |
|---|---|---|
| `DisplayLevel` | The lowest level a notice needs to show as a toast. See "Toasts". | `Success` |
| `ToastDuration` | How long a toast shows before it disappears. See "Toasts". | 5 seconds |

The file has more sections, each described in the README of the project that reads it:

| Section | Read by |
|---|---|
| `Database` | Database, under "Settings" |
| `Shared` | Shared, under "Settings" |
| `StateLogging` | State, under "Settings" |
| `Serilog` | The log's levels and sinks; the App registers it in `Program.cs` |

`AllowedHosts` is ASP.NET Core's own setting for which host names may reach the app; `*` allows all.

[[_TOC_]]

## Styling

- The site is styled after the beta site of [Sleeper](https://sleeper.com): its colors (light and dark), fonts, type scale and buttons.
- The pages of that site are behind a login, so Claude Code can't open them itself. It starts a second Claude Code session from the command line (`claude --chrome`), which drives your own Chrome through the Claude in Chrome extension, with your Sleeper login. That session takes screenshots, saved in `Specs/screenshots/`, and saves the HTML and CSS of a page, in `Specs/SiteSaves/`. To use it, have Chrome open with the extension and be signed in to Sleeper. The steps are in `Specs/persistent/style.spec.md`.
- The site uses Tailwind. Write it in `.tailwind/tailwind.css`. Each build turns that file into `wwwroot/css/tailwind.css`, which is never edited by hand.
- The first build downloads the Tailwind program (about 110 MB) into `.tailwind/v4.3.5/`.
- With hot reload, a new Tailwind class only shows after the next build. To see it right away, run this in the App folder: `.tailwind\v4.3.5\tailwindcss-windows-x64.exe -i .tailwind\tailwind.css -o wwwroot\css\tailwind.css --watch`.
- To update Tailwind, change `TailwindVersion` in the project file.
- `wwwroot/css/spinner.css` holds the spinner's own styles and is written by hand.

## Spinners

While something runs, the app shows a dark layer over the whole page with a spinning football and a text under it, such as "Connecting to database" with dots that count 1, 2, 3.

- `Components/Layout/Spinner.razor` draws the layer. `MainLayout` holds it once, so it covers every page.
- It reads `SpinnerState` from State and shows while at least one spinner is active.
- When several spinners are active, it shows the text of the oldest one. A spinner without a text shows "Loading" (`DefaultSpinnerMessage` in `Texts.resx`).
- `wwwroot/css/spinner.css` keeps the layer invisible for its first 0.25 seconds, so a call that ends quickly never shows it. It also spins the football and counts the dots.

The App starts spinners in two ways. How both work, and how to add one, is in the State README, under "Spinners".

- An action that implements `ISpinnerAction` starts its own spinner. `MainLayout` gives the startup action its text:

  ```csharp
  await sender.Send(new DatabaseState.StartUpAction(Texts.ConnectingToDatabase), CancellationToken.None);
  ```

  "Connecting to database" shows until the startup is done.
- `sender.StartSpinnerAsync(text, cancellationToken)` starts one spinner around several calls.

## Top menu

`Components/Layout/TopMenu.razor` is the bar at the top of every page. It stays in view while the page scrolls. `MainLayout` holds it, above the left menu and the page.

- The logo at the left (`Components/Svg/Logo.razor`), as wide as the expanded left menu, opens the home page.
- The bar has 4 dummy buttons, "Dummy 1" to "Dummy 4". The one whose page is open is teal.
- Each opens `Components/Pages/Dummy.razor` (`/dummy/<number>`), which shows only the name of the button.
- The dropdown at the right shows all years. Picking one changes `Year` in `SeasonState`.

## Left menu

`Components/Layout/LeftMenu.razor` is the menu on the left of every page. `MainLayout` holds it, next to the page.

- The button at the bottom collapses the menu to a narrow bar with only icons, and expands it again. While the menu is collapsed:
  - Hovering an icon shows its text and submenu beside it, over the page.
  - Clicking an icon does the same as in the expanded menu.
  - The items of an open submenu show as smaller icons, indented behind a vertical line. The one whose page is open is orange, or teal under "Import external data".
- After a page refresh, the menu is expanded again.
- "Import external data" opens one page per API call, with when its data was received, its age, minimum time to reload, source, tables and dependencies.
- The Season page has a "CALL" button that imports the season from Sleeper and saves it.
- "Unsaved data" opens a submenu with one item per limited call whose data was received but isn't saved yet, such as "Sleeper players". While there is one, the item has an orange bar on the left. While the page of a submenu item is open, the submenu stays open and "Unsaved data" is orange too. Going to another page closes the submenu.
- An item opens `Components/Pages/UnsavedData.razor` (`/unsaved-data/<caller name>`). It shows how to get the data into the database, when it was received, how old it is, whether it's old enough to be reloaded, and where its file is.
- The name and the instruction come from `[LimitedCall]` on the service method:

  ```csharp
  [LimitedCall("Sleeper players", "Import the players again. The app then saves the players in this file, without calling Sleeper.", 86_400_000)]
  ```

## Toasts

Any project pins a `Notice` on the `INoticeBoard`, and State stores it in `NoticeState`. `Components/Layout/Toaster.razor`, which `MainLayout` holds once, reads `NoticeState` and shows some notices as toasts at the top right of the page.

- A notice shows as a toast when its level is at or above `DisplayLevel`, or when it's marked to show to the user (`ShowToUser`).
- A toast disappears after 15 seconds (`ToastDuration`), or when you click it.
- A toast is a dark blue card with a thin border, like Sleeper's cards, and a colored bar on the left. Long text wraps, and the toast grows with it.
- The color of the bar follows the notice's level:

| Level | Color |
|---|---|
| Debug | gray |
| Information | light blue |
| Success | green |
| Warning | orange |
| Error, Critical | red |

Both settings are in the `App` section of `appsettings.json`. `appsettings.json` sets `DisplayLevel` to `Warning`, so Debug, Information and Success notices stay hidden unless they're marked to show to the user. Without the setting, it's `Success`. To see every notice while developing, set it to `Debug`:

```json
"App": {
  "DisplayLevel": "Debug",
  "ToastDuration": "00:00:10"
}
```
