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
- ❌ Not known: the layout of the matchup page itself (navigation, sidebar, matchup cards, player rows, avatars, tabs), because it is behind the login. Ask Marijn for an example of a subpage.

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
