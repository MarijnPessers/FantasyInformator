# The points of every player per league

Goal: get the points of each player who played, for each league, whether the player is on a roster in that league or not.

- Sleeper's matchups call gives only the points of players on a roster in that league.
- One week stats call per week gives the stats of all players.
- The stats of a player combined with the scoring settings of a league give the points of that player in that league.

Needed:

- The scoring settings of each league. Sleeper sends them with each league (`scoring_settings`), but we don't read them yet.
- The stats of each player who played. Sleeper sends them in the week stats (`stats`), but we don't read them yet.

⚠️ Not checked: whether the names in `stats` match the names in `scoring_settings`.
