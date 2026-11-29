# README visuals

## Choosing a visual

- Make a visual with Markdown first, such as a Mermaid diagram or a table. When a visual looks complex, ask whether to draw it in draw.io or try Markdown first.
- An image file sits in the same folder as the README that shows it, and shows in the IDE: in its project, or in the solution items for the solution README.

## Image links

- Visual Studio caches the images in its README preview, so every image link ends with `?t=` and a UTC timestamp in the format `yyyyMMddHHmmss`, such as `models.drawio.svg?t=20261105003433`; never a version number.
- Each time a README with such a link changes, or the image it points to, set the timestamp to the current UTC time.

## Models diagram

The models diagram is `FantasyInformator.Domain/models.drawio.svg`, shown in the Models README.

- Every box lists `Id` first and, when the model has one, `ExternalId` second. A read-only property shows `get` in the key column.
- `League` and `Nfl` are always at the top.
- Lines have only 90-degree corners. A line between two boxes directly above each other is one straight line.
- A line ends in crow's feet (draw.io ER arrows), not arrows or text:
  - Two bars: exactly one
  - A circle and a fork: none or many
  - A bar and a fork: at least one
  - A circle and a bar: none or one
- The groups (folders) have the same order in the table and in the description below the diagram: League, FantasyTeam, Player, Nfl, Lineup, Scoring, Administration. A new group goes at the end of both.
- The description below the diagram is plain English, without jargon.
- The file has an editable part (the `content` attribute) and a drawn part, the picture the README preview shows. Update both on every change. The drawn part is plain rectangles, text and lines, so it can be edited by hand; when a box grows or moves, also move the ends of the lines attached to it. Opening and saving the file in draw.io redraws the drawn part, which shows whether both parts match.
- `FantasyInformator.Database/models.drawio.svg` is a copy of the models diagram without the read-only properties (such as `IsIrEligible`), because the database doesn't store them. Change it along with the models diagram.
