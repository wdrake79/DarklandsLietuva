# Maps of our own

Darklands Lituvia adds to Walpurgis more than one map, and a party that travels between them. This page says how it works and how to make a map.

## In play

A map is reached by sea. The docks of a city have four lines for the ports its ships sail to; a passage to another map takes a line
the city leaves free. At **Danzig** that is a boat to **Königsberg**, on the days it sails, for the usual fare. The docks at
Königsberg sell the passage back.

- **What comes along:** the party with everything it carries, its money, fame, bank notes and philosopher's stone, the date, hired
  members' terms, and the potions and blessings at work on its members.
- **What stays:** each map's places as the party left them, with its standing there, its quests and grudges, the items stored there and
  the characters left at its inns. All of it is as it was when the party returns; time has passed there too, so what had run out by then ends.
- **Rules:** a game with the Original rules is the 1992 game and is never offered a passage. Fixed, Restored and Custom games are.
- **Mods** that add or change cities and places do so on the game's own map by number, so with one of them played no passage is offered,
  and a game saved on another map does not load until the mod is off.

## The map around Königsberg

`worlds/prussia` is a small **test map**: four towns, 44 other places, the coast from the Vistula Lagoon to Memel. It is there to try the
engine with, and the full eastern map will take its place. Its places are real or named after real ones, except the robber castles and
`Hexenmoor`. No new cards are written for it: its towns, castles and villages play as those of the game they are like.

## Making a map

A map is a folder in `worlds/` with two text files. **It never holds anything of the original game.** What a town or place does is taken
from one it is *like*, out of the player's own copy, when the game lays the map out; the result is kept in memory only.

`world.json`:

| Field | Meaning |
|---|---|
| `id`, `number` | saved games name the map by them: once players have the map, neither may change. `number` is 1 to 31 |
| `map` | the terrain's file |
| `crossings` | the sea passages: `city` (an id of this map) and `homeCity` (the number of a city of the game's map; Danzig is 39) |
| `cities` | 2 to 92: `id`, `name`, `like` (the number of a city of the game), `x`, `y`, `exit` (the square outside the gate), `size`, `docks` (ids of the ports its ships sail to), `description`, `names` |
| `places` | at most 322: `name`, `kind`, `x`, `y` |

`names` gives a city's own names: `leader`, `ruler`, `square`, `townHall`, `fortress`, `cathedral`, `church`, `market`, `mint`, `slum`,
`barracks`, `pawnshop`, `monastery`, `inn`, `university`. The game writes "the" before several of them. One that is left out, but that the
city it is like has, is called by a plain word ("the market").

The kinds of place are `castle`, `robber-castle`, `monastery`, `devils-stone`, `cave`, `mine`, `village`, `tomb`, `dragon-lair`, `spring`,
`lake`, `shrine`, `hermit-cave`, `pagan-altar` and `sabbat-site`. **A map needs at least one of each**, because the game's own quests look
for them. As in the original, a `dragon-lair` is never drawn on the map, and a `devils-stone` only once the story opens it.

The terrain is one letter for each square, at least 24 columns by 60 rows. Odd rows stand half a square to the right, and a square
touches those above and below it at its corners: roads and rivers run from corner to corner.

| Letter | Terrain | Letter | Terrain |
|---|---|---|---|
| `~` | sea | `t` `T` | woods, deep woods |
| `=` | major river (cannot be crossed) | `+` | road |
| `-` | minor river | `f` | ford |
| `%` | marsh | `H` | bridge |
| `.` `,` `:` | open country | `*` | city |

A map that cannot be played is left out, and the program says why on its error output.

`tools/worlds/draw_prussia.py` draws both files of the test map from longitudes and latitudes, at the scale of the game's map.

## How it is built

| Part | Where |
|---|---|
| what stays and what comes along | `Darklands.Core/Worlds` |
| reading a map and laying it out as the four files the engine reads | `Darklands.Content/Worlds/WorldPack.cs`, `GameFiles.SetWorld` |
| the passage | `Docks.cs`; the top loop (`DarklandsGame.ChangeWorld`) then changes the map and goes on as after a load |
| saved games | `Darklands.Persistence/WorldSaves.cs` |
| the party screen's small map | `WorldSmallMap.cs` |

The game counts on 92 cities and 414 places. A smaller map leaves the rest of the table empty (`Location.IsEmptySlot`), and no search finds
an empty slot. A larger one does not fit yet.

A saved game stays in the original's format and holds the map the party is on. Once the party has been abroad, a second file beside it,
`DKSAVE3.WORLDS.JSON`, names that map and holds the others. **Keep the two together:** a game saved abroad does not load without it, and
the 1992 program should not be given such a save.

The headless host takes `worlds:<folder>` (`worlds:worlds` from the repository). Tests: `tests/Darklands.Cards.Tests/WorldTests.cs`.
