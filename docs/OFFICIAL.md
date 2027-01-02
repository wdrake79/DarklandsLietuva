# Lietuva as ordinary mods for the official Walpurgis

**Tried on 1 January 2027.** Since 1.3.0-rc3 the official [Walpurgis](https://github.com/Arkana-Mechanika-Studios/walpurgis) lets a mod bring a map of its own. This page says
what it takes to play Darklands Lietuva there, without our own copy of the program. Nothing in `src/`, `worlds/` or `stories/` is changed by it.
**Decided the same evening:** we move. From beta 2 on, Lietuva is a set of mods; `tools/official/pack.sh` packs the testers' download.

```
python3 tools/official/convert.py <new folder>
```

reads `worlds/lithuania` and `stories/` and writes twelve mods: `lithuania`, the map, the ten stories, which all need it, and `eastern-figures`, the looks of the foes, which most stories need. `<new folder>/zips` holds the same as zips for the launcher's
Mods tab. All twelve have to be ticked. (Beta 2, packed before the figures, has eleven. `START-HERE.txt` and the release notes still say eleven: change them with the next beta.) The mods hold nothing of the original game.

## What the script changes

| What | Why |
|---|---|
| The map is a mod, `world/lithuania/world.json` and `terrain.txt`; every story has it in `requires` | That is where the official program looks for a map |
| `lithuania:kaunas` becomes `lithuania:lithuania:kaunas`; `world(lithuania)` becomes `world(lithuania:lithuania)` | A place is named by mod, map and place |
| The gates of Riga, Goldingen and Vitebsk are one square further east | The party came out of them into the river |
| Events at a square of our map (the birch, the forge) name the map | A bare square is a square of the game's own map |
| Menu lines, encounters and events that stand on our map also say `world(...)`, 75 of them | They only count on a mod's map when their `if` asks for it. `at(lithuania:lithuania:kaunas)` alone is **not** enough: the line never shows, and the mod check says nothing |
| `"at": "city:20"` in a change of reputation becomes the eastern town | With our engine it was town 20 of the map the party is on; in the official program it is always one of the game's own |
| Satrija is a `pagan-altar`, no longer a `sabbat-site` | Witches' hills are hidden on a map where the game's main story does not run. The Last Fire of Samogitia begins there |
| `"leaveParty"` also says `"quietly"` | Our card already says goodbye; otherwise a second card does it again |
| `"sail"` has an `"otherwise"` | Where the card goes when no ship can sail |

## What is different in play

* The game's own main story stays in Germany: no Templar fortress, no Baphomet, no witches' sabbats in the east. With it go **eight witches' hills** (Bald Hill, Lysa Hora, Blauberg and others) and
  five devil's stones, which are not shown. No quest of ours needs them. They would come back with another kind of place.
* **Games saved in the east with beta 1 do not carry over.** They load without a warning, but the party stands on the German map with eastern places in its list. Do not play on from them.
  A game that never left Germany loads properly (one tried).
* The way east is still the Amber Road: no ship to Königsberg is offered at Danzig before it is done. The map has no `newGame`, so nobody can begin in the east.
* The official program does not yet let a mod change a text of the game for one map only ("the Empire", "Germany").

## What was checked

On the official 1.3.0-rc3, built from its source at `454d3e2c`:

* its own mod check accepts all eleven mods of beta 2, as folders and as zips, and all twelve together since the figures came (folders only);
* every fight that shows a new figure starts and runs, without a window (21 fights, the battle copied out of its story; the other 8 have the same foes);
* our story tests, rewritten for the official program: all 239 pass. With only the steps that are easy to see (names, `requires`, the two events, the gates) 112 pass and 127 fail,
  nearly all because a menu line or an event never shows;
* in the real game loop, without a window: no ship east before the Amber Road, the crossing from Danzig to Königsberg, saving and loading there, and the ship home.

Not checked: nothing was played by hand, on Windows, or with sound.
