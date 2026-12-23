# Style

The style of the Sleeper beta site, which our site copies. A fact without "Verified" is unverified; ❌ marks what is still unknown.

## Rules

- Build the site with Tailwind only, never with custom CSS.
- When Tailwind lacks something, extend Tailwind, such as with the Sleeper colors and fonts.

## Sources

- The public HTML of https://sleeper.com/beta/leagues/1360051845195636736/matchup, read 4 Dec 2026. Without a login it holds only the public site (menu, sports tabs, footer), no matchup content. Its `<html>` has the class `dark-color-mode`, its `<body>` the classes `flex min-h-svh flex-col`.
- The two stylesheets that page links, read 4 Dec 2026:
  - `https://sleepercdn.com/sleeper-web/_next/static/chunks/0_5qrv-r1g3-u.css?dpl=0-2-0-1543--dd53873` (536,404 bytes). It holds every value below.
  - `https://sleepercdn.com/sleeper-web/_next/static/chunks/0u2odfw94a_f6.css?dpl=0-2-0-1543--dd53873` (463 bytes). It holds no tokens.
- Every value below is quoted from the first stylesheet. The `dpl` number in the URLs changes with each Sleeper release.
- The layout of the logged-in pages is in "What the screenshots show". ❌ Not known: anything the screenshots don't show, such as hover, disabled and loading states.

## Screenshots of the logged-in Sleeper site

Screenshots are in `Specs/screenshots/`, taken 4 Dec 2026 as JPEG, about 1500 x 750 pixels, in the dark theme: `01-matchup.jpg`, `02-team.jpg`, `03-league.jpg`, `04-news.jpg`, `05-mock-drafts.jpg`, `06-settings.jpg`, `07-settings-members.jpg`, `08-record-book.jpg`, `09-record-book-scrolled.jpg`, `10-draft-board.jpg`, `11-draft-board-scrolled.jpg`.

How they were taken:

1. The Claude Code session in Visual Studio has no Chrome tools. So the session ran a second Claude Code session from PowerShell, with Chrome: `claude --chrome -p "<prompt>" --allowedTools "mcp__claude-in-chrome__*"`.
2. The second session drives Marijn's own Chrome through the Claude in Chrome extension. Chrome must be open, with the extension, and Marijn signed in to Sleeper.
3. The prompt names the page URL and asks for a screenshot of it and of 3 or 4 linked pages that look different.
4. The second session can't save to a chosen path. It saves JPEG files as `screenshot-<time>-<n>.jpg` in `%TEMP%\claude-chrome-screenshots-<random>\` and reports that folder.
5. Copy the files from that folder to `Specs/screenshots/`, open each one to see which page it shows, and rename it `<number>-<page>.jpg`.

- The command prints a warning that the allow rule `Write(/**)` in `.claude\settings.local.json` isn't matched; only `Edit(path)` rules are. The run works anyway.
- Source: the screenshots themselves; the command's output.

## Saved page

`Specs/SiteSaves/sleeper-draft-save.txt` (3.0 MB) holds the HTML and CSS of the logged-in draft board, saved 4 Dec 2026, release `dpl=0-2-0-1551--c350f56` (the first stylesheet above is release 1543). Line 1 starts the HTML; marker lines `/* STYLESHEET <url> */` and `/* INLINE STYLE */` start each stylesheet: 2 linked (`184dr5cbbn6wp.css`, `0jzsaraf1ybhm.css`) and 2 inline. The CSS is on very long lines; search it with a regex that prints only the match (`-o`), never read it whole.

How it was saved, without the content going through the nested session:

1. Run the nested session as in "Screenshots of the logged-in Sleeper site", in the background, with output to `.claude/scratch/`, and check on it every 20 seconds.
2. The prompt tells it to open the page and run JavaScript in the page. The script builds one string (`document.documentElement.outerHTML`, then the text of each stylesheet from `fetch()` and of each inline style tag) and downloads it with a Blob and a clicked `<a download="sleeper-draft-save.txt">`. The prompt forbids it to print any content; it replies with one line.
3. Chrome saves the file in the Downloads folder. Copy it to `Specs/SiteSaves/`.
4. Don't put double quotes in the prompt. PowerShell 5.1 cuts the argument at the first one, so the session got half a prompt.
5. It took about 1 minute; the file appeared in Downloads after about 50 seconds.
6. The session said it couldn't confirm the download, but the file was there; check Downloads, not the reply.

## What the screenshots show

Source: the 11 screenshots, viewed 4 Dec 2026. Sizes are estimates at a window 1536 pixels wide. Colors marked "measured" are read from screenshot pixels (JPEG, so off by a few steps per channel) and compared with the palette above; a match is written as "= palette name".

### Page frame

- Three columns under a top bar about 64 px high: "My Leagues" sidebar (about 280 px), center (about 690 px) and a right panel (about 570 px). Thin dividers separate them. Each column scrolls on its own.
- Page background measured `#03081c` = gray 900. Cards measured `#0a0f2a` = gray 800.
- Top bar: left the sections SCORES, FANTASY and PICKS, each an icon plus an uppercase bold wide label. The selected one (FANTASY) is teal with a small teal glow under it. Center: the Sleeper logo. Right: App Store and Google Play icons in gray, and a user pill (avatar, name, caret) with a 1px white border and full rounding.
- The draft board has no top bar and no sidebar; it fills the window.
- Bottom right: a floating chat bar, light colored (near white with a cyan tint), rounded top, "Chat", a teal count badge, avatars and round icon buttons. Bottom left: a round dark green cookie button.

### Sidebar "My Leagues"

- Header: "My Leagues" bold and a collapse icon. Below: a white pill button `NEW LEAGUE` (icon, dark uppercase text, measured white) and two round dark icon buttons.
- "Mock Drafts" row first (shield icon, bold name, gray line "0 in progress • 0 completed"), then one block per league: logo, bold name, gray line "10-Team Dynasty SF PPR TEP", and a mini matchup: two avatars, the scores bold, the projections small gray, the win percentage in teal (leading) or red (trailing) with a thin bar. A small red dot sits left of each league. ⚠️ The dot probably means unread.
- The selected block has a 1px teal border, rounded, and background measured `#0d364a` = primary 900 (`surface-row-selected` in dark).

### League header and tabs

- League logo, league name bold (about 24 px), a bell and a help icon at the right.
- Tabs MATCHUP, TEAM, LEAGUE, TRADE, NEWS, SETTINGS: uppercase, wide letter spacing. Selected: white with a short rounded teal underline (measured near primary 300/400), centered under the label. Others: gray. A divider runs under the tabs.
- When the page scrolls, this tab row stays at the top (`09-record-book-scrolled.jpg`); the league name scrolls away.

### Cards and the matchup card

- Cards have rounded corners (about 12 to 16 px) and a 1px subtle border.
- The matchup card has a horizontal gradient: left a teal-blue tint (measured `#0a243f`), middle the base card color, right a maroon tint (measured `#200d29`). Left and right each hold a round avatar, the score bold white and large (about 36 px), "proj." small gray, a win percentage in teal or red with a progress bar, the team name bold and a gray line "@handle • #4 (7-5)". In the middle: a small dark rounded square with an icon.
- Under the card: "Yet to play (19)" and the open positions, small and gray.
- A live-play row under the card: red text "Q4 0:38 • 2nd & 11 @ LAR 19", white text with the play, a red delta at the right and a chevron.
- Section headers ("Starters", "Matchup", "Player News"): a small icon, bold title, and a gray subtitle underneath. A week picker "‹ Week 13 ›" at the right: a dark rounded rectangle with a thin border.

### Player rows (Starters)

- Round avatar with a small team-logo badge at its bottom right. Name bold white. Under it, small: position colored, team, bye week in brackets, and the game ("Sun 7:00pm vs GB") with the opponent colored.
- An injury tag such as `QUES`: small, orange outline, rounded.
- A position pill: filled with the position color, dark text, rounded (about 8 px). On the matchup page it sits in the middle between the two sides; on the team page it sits left of the avatar. A bench or flex slot is a dark pill with a thin border.
- Position pill colors measured on the dark theme: QB `#f96482` = decoration red 100, RB `#2fe25a` = success 50, WR `#07d5fe` = decoration aqua 200. This matches the "Positions" table.
- At the right: points bold white when the game has started, else "–" with "proj." and the projection in gray. A finished player shows "FINAL" and the result in green.

### Right panel

- A search field: full-rounded, magnifier, placeholder "Search Players...", and a keyboard hint `Ctrl U` in a darker rounded box.
- Tabs PLAYS, TREND, AVAILABLE and LEADERS, each icon plus uppercase label; the selected one is white with a teal underline.
- A heading ("Trending") and a segmented control "up | down": dark, thin border, the selected side lighter.
- Filter chips ALL, QB, RB, WR and so on: full-rounded. Selected: white fill, dark text (measured white). Others: dark fill, thin border, white text. The row scrolls sideways, with small arrows. A `Filters` chip with an icon sits at the end.
- Trending list: one rounded card with a row per player. Row: a blue round swap button, the rank in gray, avatar, name bold, a small line, and at the right the change in bold green ("+678.10k") with a thin green bar under it. Under each row a darker strip (measured `#141b38` = gray 700) with three small columns, each a tiny gray label above a white value (ROST%, WK 12 FPTS, WK 13 PROJ).
- The Mock Drafts page replaces this panel with "How to play": a title, a close button, and two rounded video thumbnails with a round play button.

### News

- A card per item: round avatar with team badge, player name bold, the source in italic with "• 1 min", an `NFL` chip (rounded, logo and text) at the top right, a bold white headline, gray body text.
- "Analysis:" in a block with a 3px left border in light blue (measured `#33ccef`), the word "Analysis:" bold. ⚠️ Likely decoration aqua 200 (`#00d7ff`). Under the card a round emoji-reaction button.

### Buttons seen

- Primary: full-rounded, uppercase, bold, an icon in front, measured `#03fffd` = primary 300, dark text. Used for `GO TO MATCHUP`, `MOCK NFL DRAFT` and `PROPOSE TRADE`.
- Outlined primary: transparent with a thin teal border and teal text (`MOCK NBA DRAFT`, `TRADES 1`).
- Dark: full-rounded, dark fill, thin lighter border, white uppercase text (`VIEW`, `VIEW DRAFT RECAP`, `+ NEW LEAGUE` icon buttons).
- White: filled white, dark text (`NEW LEAGUE`, the selected sub-tab, the draft board's icon buttons).
- Round icon buttons: dark circles with a thin border (sidebar, chat bar) and white rounded squares (draft board, about 48 px, radius about 12 px).
- Sub-tabs (My Settings, League Setup, Members, Record Book; In progress, Completed): full-rounded pills in a row. Selected: white fill, dark text. Others: dark fill, thin border, white text.

### Settings pages

- Content sits in one large rounded card with the sub-tabs on top, a divider under them, then sections.
- Section headings bold and large ("My Team", "Notifications"); small uppercase gray group labels ("GENERAL NOTIFICATIONS").
- Toggle rows in two columns with a vertical divider: bold title, small gray description, toggle at the right. Toggle on: measured `#018dfc` = accent blue 200, white knob at the right. Toggle off: measured `#d7dee8` = gray 50, gray knob at the left.
- A text field: rounded, 1px violet border, a small icon in front. The violet is `--color-dls-border-control` in the dark theme (decoration yam 200, see "What the saved page shows").
- A team avatar as a rounded square (about 8 px radius).
- Members table: header bar measured `#2e3551` = gray 600 with small uppercase gray labels (MANAGER, TEAM NAME, COMMISH). Rows alternate gray 600 and gray 700. Each row: a small round avatar, "@handle", the team name, and a round radio button at the right. "(you)" follows your own handle.
- Record Book: a header bar with two columns "DRAFT RESULTS" and "LEAGUE HISTORY" (same style as a table header). Each entry is a bordered rounded card: bold title, a gray line (avatar, winner, record) and a dark `VIEW` button at the right. A `COMPLETE` chip: small, filled light green, dark uppercase text. "All-Time Standings": heading, gray subtitle, a table with right-aligned columns (WIN %, PF, PA, MOVES, MSGS), a rank number, avatar, bold name and a small gray record under it; the rows alternate gray 800 and gray 700.

### Draft board

- Header: a back arrow, league logo, league name bold, a gray line ("24 Hours Per Pick • 5 rounds"). In the middle a violet pill, measured `#644af5` = decoration purple 200, with a small logo, and the text "Draft Completed" bold white. At the right: three white rounded-square buttons (bell, sound, moon) and three dark outlined ones (grid, columns, gear).
- Under the header: one round avatar per manager (about 40 px) with the name small below; a green dot marks you.
- The grid: one column per manager, one row per round, a gap of about 4 px. Each cell is rounded (about 10 px) and filled with the position color. Cell content, all dark navy text: a small `R` badge for rookies (top left), the pick "1.1" (top right), first name small, last name bold, "RB-ARI (14)" small, the player photo at the bottom right, a small arrow at the bottom left, and a dark label with a manager's name for traded picks. ⚠️ The label meaning is a deduction.
- Cell colors, from the saved page's CSS and HTML (see "Saved page"). The cell text is `text-dls-navy`. Both themes use the same values:
  - RB `--color-dls-picked-rb` `#49e8cc`, QB `--color-dls-picked-qb` `#ff80ad`, WR `--color-dls-picked-wr` `#49d0ee`, K `--color-dls-picked-k` `#b7c1ee`
  - TE `--color-dls-picked-te` = alert warning 200; defense `--color-dls-picked-def` = alert warning 300
  - LB `bg-dls-decoration-purple-200`, DB `bg-dls-decoration-pink-100`, DL `bg-dls-alert-warning-50`. ⚠️ Deduced from the class counts in the HTML (87, 69 and 27 uses) and the colors in the screenshot, not from one cell.
  - The `picked` colors are lighter than the position pill colors above, and LB is purple here but lavender in the "Positions" table.
- Other draft tokens: `--color-dls-surface-draft-complete` (purple 0 light, decoration purple 200 dark; the "Draft Completed" pill), `--color-dls-border-pick` (aqua 200), `--color-dls-surface-pick` (aqua 200 at 16% mixed with gray, dark), `--color-dls-text-pick` (`#0094b3` light, aqua 200 dark), `--color-dls-surface-trade-pick` (gray 200 light), `--color-dls-surface-trade-pick-own` (gray 25 light).
- ⚠️ `bg-dls-decoration-yam-200` is used 19 times in the HTML; ❌ not known for what.
- Below the grid, on a blurred dark backdrop: "Congrats! Draft completed" bold, a gray sentence, a primary button, a dark button, a bold question, a link card (translucent gray, logo, text and a teal link) and a small underlined link. At the right: tabs ROSTER, QUEUE, CHAT (with a teal count badge), "DRAFTED PLAYERS" with a manager picker (dark pill, avatar, chevron), two pills, and roster slots: a position pill plus "Empty" in gray, rows alternating dark shades.
- Two white round buttons (up, down arrows) float at the bottom right of the grid.

### Other

- Empty state (Mock Drafts): an illustration, "No mock drafts yet" bold, and a small uppercase line below it. The "Practice drafting" bar has a dashed border.
- Text styles: ⚠️ headings look like Google Sans Flex (heavy), body text like Inter; not checked.

## What the saved page shows

Source: `Specs/SiteSaves/sleeper-draft-save.txt`, read 4 Dec 2026. Values are quoted from its CSS and HTML.

### Parts of the file

- The main stylesheet (`184dr5cbbn6wp.css`, 536,132 characters) is the same design system as the stylesheet in "Sources": the `--color-dls-*` variables, the `dls-*` classes and Tailwind's utilities.
- The second stylesheet (`0jzsaraf1ybhm.css`, 463 characters) only declares the font `picks`.
- The first inline style (116 KB) belongs to the cookie banner (OneTrust); ignore it.
- The second inline style holds the draft board's animations (below).
- Sleeper writes its colors in the HTML as Tailwind classes on the variables, such as `bg-dls-picked-rb`, `text-dls-navy` and `bg-dls-gray-5 dark:bg-dls-surface-base`. Our site can use the same names when it extends Tailwind with the Sleeper colors.

### Label and body classes

- `dls-label-large` 14 / 16, letter spacing 0. `dls-label-medium` 12 / 14, letter spacing -0.05. `dls-label-small` 10 / 12, letter spacing -0.1.
- The label weights are separate classes: `dls-label-sub-regular` 400, `-medium` 500, `-semibold` 600, `-bold` 700, all in Google Sans Flex, style normal.
- `dls-body-sub-regular` 400, `-medium` 500 and `-bold` 700 are Inter Tight, style normal. A text uses one size class and one weight class, such as `dls-body-xsmall dls-body-sub-regular`.
- ⚠️ The stylesheet also holds `dls-label-small` with `text-transform: uppercase` and letter spacings of 1 and 1.5 pixels. Which screen size or class group they belong to isn't checked.

### Control and state colors

Light, then dark.

| Variable | Light | Dark |
|----------|-------|------|
| `surface-button-hover` | gray 25 | gray 600 |
| `surface-button-disabled` | gray 25 | gray 600 |
| `border-button-disabled` | gray 100 | gray 700 |
| `text-button-disabled` | gray 300 | gray 400 |
| `surface-control` | lavender 0 at 20% on transparent | gray 700 |
| `border-control` (text fields) | gray 200 at 20% on transparent | decoration yam 200 `#8c64ff` |
| `surface-sorted` (the sorted table column) | aqua 0 at 50% | primary 900 |
| `surface-avatar` | black | gray 0 |
| `surface-avatar-inverse` | gray 0 | black |
| `surface-segment` | gray 0 | gray 700 |
| `surface-segment-selected` | gray 800 | gray 5 |
| `surface-toggle-track` | gray 10 | gray 800 |
| `surface-toggle-active` | gray 0 | gray 600 |

### Toast colors

Light, then dark. The toast has the opposite brightness of its theme: a dark toast on the light site, a light toast on the dark site. ❌ Not known: a warning color (there is no variable for it), and what a toast looks like on the site; only its colors are read.

| Variable | Light | Dark |
|----------|-------|------|
| `toast-surface` | gray 700 | gray 10 |
| `toast-text` | gray 0 | gray 900 |
| `toast-border` | gray 600 | gray 100 |
| `toast-neutral` | gray 0 | gray 700 |
| `toast-success` | success 50 | success 100 |
| `toast-error` | decoration red 100 | decoration red 100 |

### Draft board

- The manager row is sticky at the top of the board (`sticky top-0`), 10 columns: `grid-template-columns: repeat(10, minmax(7rem, 1fr))`, `gap-1` (4 px). Its background: gray 5 in the light theme, `surface-base` in the dark theme.
- A manager: a button with a 40 px round avatar (`h-10 w-10 rounded-full object-cover`, background `surface-avatar`), the name under it in `dls-body-sub-regular dls-body-xsmall`, centered and cut off with an ellipsis, colored gray 600 (light) or gray 100 (dark). On hover the button grows to 105% (`hover:scale-105`, `transition-transform`).
- A pick cell: height 58 px (`h-[58px]`), width 100% of its column, minimum 7rem (`min-w-28`), maximum 220 px, `rounded-xl` (12 px), `pt-px`, background `bg-dls-picked-<position>` (see "Draft board" above). The mouse pointer over a cell is a custom pointing-hand cursor.
- Inside a cell:
  - Texts start 8 px from the left (`ml-2`) and keep 32 px free at the right (`mr-8`), 4 px from the top (`mt-1`).
  - The first name is 10 / 12, `dls-label-sub-regular`, with the rookie badge before it (a badge shape filled decoration purple 200, with the letter R in the current text color, which the HTML doesn't set on the icon). The last name is 13 / 15, `dls-label-medium dls-label-sub-bold`. Both are `text-dls-navy`, cut off with an ellipsis.
  - The line under it, "RB • ARI (14)": `dls-label-small`, the position in bold, the rest regular, `text-dls-gray-500`.
  - The pick number ("1.1"): `dls-label-medium dls-label-sub-medium`, uppercase, 8 px from the right (`right-2`), 4 px from the top (`top-1`), `text-dls-gray-500`.
  - The player photo: 40 x 40 px, at the bottom right, `object-contain object-bottom`, `rounded-br-xl`.
  - A small icon at the bottom left (`left-2`, 1 px from the bottom), `text-dls-gray-500`.
- Animations, from the inline style:
  - A new pick (`.draft-pick-animate`): 0.3 s `cubic-bezier(0.2, 0.8, 0.2, 1)`, scale 0.92 and opacity 0, then scale 1.02, then scale 1 and opacity 1 (`draftPickIn`); together with a glow of 0.45 s `ease-out`, a ring from 0 to 6 px of `rgba(0, 225, 224, 0.45)` fading out (`draftPickGlow`); radius 12 px. Switched off when the user asks for reduced motion.
  - While the board rotates, everything marked `data-board-chrome` fades to opacity 0; its opacity transition is 160 ms `ease`.

## How Sleeper builds its style

- Sleeper uses Tailwind: the stylesheet holds Tailwind's theme variables (`--spacing`, `--text-*`, `--radius-*`, `--font-*`).
- Its own design system is called `dls`. Colors are variables named `--color-dls-*`.
- There are two themes. `:root` holds the light theme; the class `.dls-dark` overrides the surface, border and text variables for the dark theme. The `<html>` of the public page has `dark-color-mode`. ⚠️ Whether the logged-in app is dark by default isn't known.
- A semantic variable (such as `--color-dls-surface-card`) points to a palette variable (such as `--color-dls-gray-0`), so only the semantic one changes per theme.

## Palette

Light and dark share the palette; the themes differ only in which palette value a semantic variable points to.

- Gray: 900 `#05091d`, 800 `#0b1028`, 700 `#131b38`, 600 `#2d3650`, 500 `#4e586f`, 400 `#6c768a`, 300 `#8996aa`, 200 `#b7c5d4`, 100 `#c7d0dc`, 50 `#d9dfe8`, 25 `#e6eaf0`, 10 `#f0f2f6`, 5 `#f9fafb`, 0 `#fff`.
- Navy: `#00173a`.
- Primary (teal): 900 `#093447`, 800 `#085463`, 700 `#07747f`, 600 `#04abb0`, 500 `#03c3c5`, 400 `#00e1e0`, 300 `#00fff9`, 200 `#7efffc`, 100 `#a1fffd`, 50 `#ccfffe`, 25 `#e5fffe`, 0 `#f2ffff`.
- Accent blue: 300 `#05f`, 200 `#008cff`, 50 `#bcc7e9`. Accent orange: 200 `#ff5100`, 50 `#f6e0cc`, 0 `#fbf2eb`.
- Success: 300 `#0a5d21`, 200 `#097224`, 100 `#029855`, 50 `#28e757`, 25 `#7cff71`, 5 `#bce9cd`, 0 `#edfdf2`.
- Warning: 300 `#d26200`, 200 `#ffab0e`, 100 `#ffdc00`, 50 `#fde047`, 25 `#ffecaf`, 0 `#fffbea`.
- Error: 300 `#861c13`, 200 `#b22e23`, 100 `#d54033`, 50 `#ff8075`, 25 `#fcd0cc`, 0 `#fdf4f3`.
- Decoration colors:
  - Lime: 200 `#e7fe53`, 0 `#faffdd`
  - Red: 200 `#ff005c`, 100 `#ff6482`, 0 `#ffe5ef`
  - Mint: 200 `#00ffc6`, 0 `#ccfff4`
  - Green: 200 `#7cff71`, 0 `#e5ffe3`
  - Aqua: 200 `#00d7ff`, 0 `#ccf7ff`
  - Pink: 200 `#d00ccf`, 100 `#ff4bfe`, 0 `#fff0f8`
  - Lavender: 0 `#b8bfff`. Lilac: 0 `#c96cff`
  - Yam: 200 `#8c64ff`. Purple: 200 `#644af7`, 0 `#e8e4fe`
  - Blue: 300 `#05f`, 200 `#005dc0`, 0 `#edf4fd`
  - Orange: 300 `#d45100`, 200 `#ff7a00`, 0 `#fdf6ed`
- Popup overlay: `#131b3833`. Divider (light): `#e7e9ed`.

## Surfaces, borders and text

Each row gives the palette value in the light theme, then in the dark theme.

| Variable | Light | Dark |
|----------|-------|------|
| `surface-base` (page background) | gray 5 | gray 900 |
| `surface` | gray 0 | gray 800 |
| `surface-card` | gray 0 | gray 700 |
| `surface-menu` | gray 0 | `#202635` |
| `surface-header` | gray 10 | gray 800 |
| `surface-header-sub` | gray 10 | gray 600 |
| `surface-panel`, `surface-subheader` | gray 5 and gray 10 | gray 700 |
| `surface-inset` | gray 5 | gray 800 |
| `border-subtle` | gray 100 | gray 600 |
| `border-divider` | `#e7e9ed` | gray 500 |
| `surface-row-hover` | gray 10 | gray 600 |
| `surface-row-stripe` | gray 10 | gray 800 |
| `surface-row-selected` | primary 0 | primary 900 |
| `surface-skeleton` (loading placeholder) | gray 25 | gray 600 |
| `surface-chip` | gray 10 | gray 600 |
| `surface-tabs-track` | gray 10 | gray 600 |
| `surface-tabs-selected` | gray 0 | gray 800 |
| `surface-segment` | gray 0 | gray 700 |
| `surface-segment-selected` | gray 800 | gray 5 |
| `text`, `text-body` | gray 800 | gray 10, gray 25 |
| `text-title`, `text-subtitle` | gray 700, gray 500 | gray 0 |
| `text-strong`, `text-contrast` | navy, gray 900 | gray 0 |
| `text-secondary` | gray 500 | gray 200 |
| `text-muted` | gray 400 | gray 300 |
| `text-tabs`, `nav-text` | navy, gray 700 | gray 0 |
| `nav-text-muted` | gray 500 | gray 300 |
| `tab-underline` | primary 600 | primary 300 |

## Meaning colors

| Meaning | Light | Dark |
|---------|-------|------|
| Positive text | success 300 | success 50 |
| Negative text | error 100 | error 50 |
| Win | success 200 | success 50 |
| Loss | error 200 | error 50 |
| Warning text | accent orange 200 | warning 200 |
| Positive surface and border | success 0, success 5 | success 50 |
| Negative surface and border | error 0, error 25 | error 50 |
| Live | accent orange 200 | decoration red 200 |
| Player injury: out | error 200 | decoration red 100 |
| Player injury: questionable | warning 300 | warning 100 |
| Player injury: probable | success 100 | success 25 |

## Positions

| Position | Light | Dark |
|----------|-------|------|
| QB | error 100 `#d54033` | decoration red 100 `#ff6482` |
| RB | success 200 `#097224` | success 50 `#28e757` |
| WR | accent blue 300 `#05f` | decoration aqua 200 `#00d7ff` |
| TE | warning 300 `#d26200` | warning 200 `#ffab0e` |
| K | decoration purple 200 `#644af7` | decoration lilac 0 `#c96cff` |
| DL | warning 300 `#d26200` | warning 50 `#fde047` |
| LB | decoration purple 200 `#644af7` | decoration lavender 0 `#b8bfff` |
| DB | decoration pink 200 `#d00ccf` | decoration pink 100 `#ff4bfe` |

## Fonts

- The default font is Inter: `--default-font-family: var(--font-inter,"Inter"), sans-serif`. `--font-display` is Poppins.
- The site loads these font files itself (`@font-face`):
  - Google Sans Flex, weight 1 to 1000 (variable)
  - Google Sans Flex Wide, weight 900
  - Google Sans Flex Condensed, weight 700, also italic
  - Google Sans Flex Score, weight 900, condensed bold numbers
  - Inter Tight, weight 100 to 900 (variable)
  - Druk, weight 500 and 700, also italic. Served from `https://sleepercdn.com/fonts/`. Also Druk Wide and Druk Condensed.
- The stylesheet also names Poppins and Oswald.
- ❌ Not checked: the licenses of these fonts. Druk is a commercial font, so don't copy its files.
- Weights: normal 400, medium 500, semibold 600, bold 700, extrabold 800, black 900.

## Type scale

Size and line height in pixels, then the letter spacing.

| Class | Size / line height | Letter spacing |
|-------|--------------------|----------------|
| `dls-display-d1` | 80 / 92 | -0.9 |
| `dls-display-d2` | 72 / 88 | -0.9 |
| `dls-display-d3` | 64 / 84 | -0.8 |
| `dls-display-d4` | 56 / 72 | -0.8 |
| `dls-display-d5` | 48 / 60 | -0.75 |
| `dls-display-d6` | 40 / 56 | -0.7 |
| `dls-h1` | 36 / 46 | -0.75 |
| `dls-h2` | 32 / 42 | -0.25 |
| `dls-h3` | 28 / 38 | -0.15 |
| `dls-h4` | 24 / 32 | -0.1 |
| `dls-h5` | 20 / 28 | -0.05 |
| `dls-h6` | 18 / 24 | -0.02 |
| `dls-label-title` | 18 / 24 | -0.25 |
| `dls-subhead` | 16 / 22 | none |
| `dls-body-large` | 18 / 24 | -0.15 |
| `dls-body-medium` | 16 / 22 | -0.12 |
| `dls-body-small` | 14 / 18 | -0.1 |
| `dls-body-xsmall` | 12 / 16 | -0.05 |
| `dls-body-xxsmall` | 10 / 10 | 0 |

- Headings use one of three families, always style normal: `dls-heading-wide` (Google Sans Flex Wide, 900), `dls-heading-regular` (Google Sans Flex, 900) and `dls-heading-tight` (Google Sans Flex Condensed, 700). Their letter spacing and line height change per screen size, from -1.5 to -0.05 pixels.
- Capital labels are uppercase:
  - `dls-capital-large`: Google Sans Flex Wide, 900, 14 / 14
  - `dls-capital-medium`: Google Sans Flex Wide, 900, 12 / 12, letter spacing -0.15
  - `dls-capital-small`: Google Sans Flex, 500, 12 / 12
  - `dls-capital-xsmall`: Google Sans Flex, 500, 10 / 10, letter spacing 0.1
- Other classes exist, not read: `dls-label-small`, `-medium`, `-large`, `-sub-*`, `-subtitle`, `dls-body-sub-*`, `dls-footer-text`.

## Buttons

- Classes: `dls-button-primary`, `-secondary`, `-tertiary`, `-outline`, `-destructive-primary`, `-destructive-secondary`, `-destructive-tertiary`, `-destructive-outline` and `dls-button-focus-primary`. There are icon versions: `dls-icon-button-primary`, `-secondary` and the destructive ones.
- Primary: navy text, background primary 300 `#00fff9`, border 0.5px solid `#00787866`, shadow `inset 0 -1px 0 1px` primary 400.
- Secondary and tertiary: white text, background a gradient from gray 900 through gray 800 to gray 700 with a faint white highlight at the top (`linear-gradient(180deg, #ffffff14 0%, #fff0 100%)`), shadow `inset 0 -1px 0 1px #030712`.
- Outline: navy text, 1px solid navy border, white background, shadow `0 .5px 1px #0000000d`.
- Destructive outline: `text-negative` text, `border-negative` border, `surface-card` background.
- Destructive primary, secondary and tertiary: navy text on a white background (the first with a 1px navy border).
- In the dark theme, `dls-button-focus-primary` is navy text on a white background without a shadow, and `dls-icon-button-primary` has a white background. ⚠️ `dls-button-tertiary` also gets primary 300 text there; the stylesheet doesn't show which theme that rule is in.
- Also exist, not read: disabled and hover colors (`surface-button-disabled`, `surface-button-hover`).

## Shape, spacing and motion

- Spacing unit: 0.25rem (Tailwind's `--spacing`).
- Corner radius: `--radius` 6px, `--radius-xs` 0.125rem, `--radius-2xl` 1rem, `--radius-3xl` 1.5rem. ❌ Not known: which component uses which.
- Shadow in use: `0 .5px 1px #0000000d` (buttons).
- Transition: 0.15s, `cubic-bezier(.4, 0, .2, 1)`.
- Breakpoint: `--breakpoint-xl` 80rem. Container widths: xs 20rem, sm 24rem, md 28rem, lg 32rem, xl 36rem, 2xl 42rem, 4xl 56rem, 5xl 64rem, 7xl 80rem.

## Not read yet

- About 100 variables that belong to other pages (pools, survivor, brackets, drafts, standings, game cards, chops). The stylesheet is 536 KB; the downloaded file was deleted, so fetch it again from the URL above.
- The rules per component: tabs, segment control, cards, rows, avatars, toggles.
