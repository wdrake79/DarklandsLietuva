# Development log

What was done on Darklands Lietuva, session by session, and what went wrong on the way. It is written for the author of Walpurgis and for
other modders. How the finished parts work is in [docs/WORLDS.md](docs/WORLDS.md); this file is about how we got there.

**How it is kept.** Claude writes the code and adds an entry at the end of each working session, newest first. An entry says what was done, what
got in the way, what failed, and what has not been tested. Failures stay as they happened, also after they are fixed. An entry names the Walpurgis
versions when they differ from the ones here or when something looks odd. No text, pictures or data of the original game go in here.

**Versions**

| Part | Version |
|---|---|
| Walpurgis we started from | `master` at `a31d0b7`, a few commits after 1.3.0-rc2; imported unchanged as our first commit, `99c6d14` |
| Engine | 1.3.0, as `Directory.Build.props` says there (our own builds show this too) |
| Workshop | 1.3.0-beta.2, from the same source |
| DARK (map editor) | 0.91b3 |
| Original game | English 483.07 |

All builds are from source. We have no record of using the Workshop's own screens: the stories were written straight into `mod.json`.

## Where Walpurgis could make this easier

The short version, as of 29 December 2026. Details are in the entries below.

1. **The map format did not have to change.** The engine reads width and height from `DARKLAND.MAP`, and a map wider than the original's loaded with no code change.
   We compile each map into `DARKLAND.MAP`, `.LOC`, `.CTY` and `.DSC` in memory. Our map writer's rule, run over the original's `DARKLAND.MAP`, gives the same file byte for byte.
2. **Most of the work was what the game remembers, not the map.** Places, reputation, quests, stored items and characters left at inns are all kept by place number,
   and two maps share those numbers. `WorldRules.Cross` has the list of what travels with the party and what stays.
3. **Fixed counts.** 92 cities and 414 places are assumed throughout, also in saved games. Smaller maps need empty slots that every search skips; larger ones do not fit.
4. **Fixed size on the party screen.** The small map there scales by 327 by 931 and uses a picture of the original map. We draw our own for other maps.
5. **What a mod could not say, so we added it:** which map the party is on, a scene on arriving at a place, a saint's help without a prayer, a companion joining and leaving,
   a dated city state, a town going to its other lord, and a closed or a forced sea passage.
6. **Mod values kept per place use the bare place number.** With more than one map, the same number is two places.
7. **64 state values per mod** is tight for a mod with many quests. `old-faith` uses about 62 with its sixth quest (PR 11).
8. **GitHub's checks cannot see most of our mistakes.** Without the original's files, tests that need them pass without checking anything.

## 2 January 2027: something at every kind of place

**Done.** `stories/wayside`, "By the Wayside": 37 cards, met at 53 spots, in four inns and on the road. The project's owner read the sketches first and asked for the original's artwork in them;
fourteen of the pictures no card of the original ever showed. They are named by number, so the repository holds none of them. Three of the scenes can end in a fight with one of our new creatures, two with new people.

**Checked.** Every option of every card in our own copy of the engine, each card's picture with its text on screen, and the mod check of the official 1.3.0-rc3 on all thirteen mods together. Each kind of fight was run two or three times
with a beginning party and a trial player that only attacks the nearest foe: it won them all. The bear is the hardest: once only one of four was still standing. Our figures were stood in for by the foes they are based on.

**Not checked.** Nothing was played by hand. In the official program the cards passed its mod check only; they were not walked to there.

**Friction.**

* Pictures decide where text can stand. Four of the never-shown ones are too busy for the letters; the text had to move down or onto a second card. A hint in PICTURE-NUMBERS.md on which pictures take text would spare trying.
* `"next": "previous"` goes to the card shown before, which is not the town's menu once a scene has two cards of its own.
* The mod check looks at an event's bare square on the game's own map as well. A spot that is fine in the east was refused because it is water in Germany.
* An event without an `if` comes on any map in our copy, but our script for the official program stops at it. It says both worlds now.

## 1 January 2027, last of the night: the first start of beta 2 on a real Windows PC

The project's owner put the mods into Walpurgis 1.3 and ticked them all; the launcher shows no fault. The story itself is being played.

**Friction.** In the launcher's Mods tab every story said in red "requires the mod lithuania, which is not played", though the map was ticked: a mod without a tick is checked alone, not with the ticked ones
(`LauncherMods.Check`). It looked like an error, and it was not clear that one can just go on ticking. The testers' guide and the release notes explain it now, and no longer count the mods.

## 1 January 2027, late night: figures of our own for the eastern fights

**Done.** 29 new kinds of foe with battle figures of our own, in `stories/eastern-figures` (147 sheets). 25 were drawn and shown to the project's owner, who kept them all. Four
more are the same dresses on another body. They now stand in 29 of the stories' fights: the Order's men, the Samogitians and their leader, the smugglers, robbers and riders. The
creatures, and people such as the Tatar, wait for scenes of their own, which are shown to the owner first. The drawing script is in `tools/figures`. This works with `records/enemies.json` and `figures/` as
Walpurgis has them; the engine is unchanged.

**How they are made.** Small models of coloured balls, posed per frame and rendered from eight sides in the battle's fixed colours. No art of the original was used.

**Friction.**

* A figure is tied to the sheets of its base: cell size, number of frames, one sheet per weapon. So "the Order's man" had to be drawn twice, since his fights used foes of two different
  bodies. A way to say "this look, for these three bases" would spare a modder that.
* The mod check says nothing of a sheet's look. Only trying it shows that a sword is cut off at the edge of its box. We wrote a count of the dots that did not fit.
* The first Samogitian was too large beside the party, his head most of all. The owner saw it at once in a battle screenshot; the pictures side by side had not shown it.
* A mod cannot start one of its fights for a trial, so we wrote a small mod that copies each battle out of its story and puts it behind a city gate line.

**Failed on the way.** `tools/official/convert.py` stopped at the new mod, because it has no `requires` and no cards (fixed). The test of the writing guide failed for the same reason:
it expected every folder in `stories/` to have cards (fixed). So did the test of the castle Raven's Rest, which copies the castle into a mod of its own: its men are now foes of `eastern-figures`, which
that mod did not have (fixed). The story tests: 264 of 265 passed, then that one alone.

**Not tested.** Nothing was played by hand, and not on Windows. Whether the figures read well at full speed, and next to each other in a crowd, is for the play-through. Beta 2 as packed
does not have them.

## 1 January 2027, night: the move is decided, and beta 2 is packed

The project's owner agreed with the author of Walpurgis that Lietuva becomes a set of mods for the official program and is no longer a fork. **Nothing changed under `src/`, `stories/` or `worlds/`.**

* New: `tools/official/pack.sh` and `START-HERE.txt`, which make the testers' download for beta 2, and its release notes. It is not published: the owner plays it by hand first.
* What a mod can't do yet becomes a wish to the author of Walpurgis, not a change to our copy of the engine. The first one is a text of the game changed for one map only.

**What got in the way**

* **Ctrl-F12 now opens the report form of Walpurgis**, where reports about our stories don't belong. Testers are told to close it and use our form.
* `Make-test-saves` is written against our own engine and is not in beta 2.

**Not tested:** nothing was played by hand, on Windows, or with sound.

## 1 January 2027, evening: a trial as ordinary mods of the official 1.3.0-rc3

The author of Walpurgis wrote that 1.3.0-rc3 takes maps from mods, and had run our map and the ten stories in it. The project's owner asked what to do next, so we tried the move.
**Nothing changed under `src/`, `stories/` or `worlds/`**, and whether we move is not decided. Walpurgis here: 1.3.0-rc3, built from `454d3e2c`; Workshop 1.3.0-beta.3.

* New: `tools/official/convert.py`, which makes eleven ordinary mods (the map, and ten stories that need it) out of our folders, and [docs/OFFICIAL.md](docs/OFFICIAL.md), which says what it changes and what is different in play.
* The official mod check accepts all eleven. Our story tests, rewritten for the official program, all pass (239). The crossing from Danzig, a saved game in Königsberg and the ship home work in the real game loop.

**What got in the way**

* **A menu line that stands on a mod's map by `at(...)` alone never shows, and nothing says so.** It only counts there when its `if` has `world(...)`. 75 lines, encounters and events of ours had none.
  The mod check warns when the map is in the same mod, and is silent when the map belongs to another one. Without this step 127 of the 239 tests fail.
* **`"at": "city:20"` means something else.** For us it was town 20 of the map the party is on; in the official program it is the game's own town 20, which can't be reached from our map. 34 changes of reputation did nothing.
* **The Last Fire of Samogitia could not begin.** Satrija was a witches' hill, and those are hidden on a map without the game's main story. The script makes it a pagan altar. Eight other hills and five devil's stones, in no quest, are hidden too.
* **Companions said goodbye twice**, on our card and on one of the program's, until `leaveParty` got `"quietly"`.
* **Games saved in the east with beta 1 load without a warning, and wrongly**: the party is on the German map with eastern places in its list.
* Some of our rewritten tests failed at first because of the tests, not the mods (a voyage nobody had wired up, a clock that jumped 220 days at once).

**Not tested:** nothing was played by hand, on Windows, or with sound.

## 1 January 2027, afternoon: a box and a printed map on the wiki

The project's owner has a box cover and a printed map for the expansion and wanted them on the wiki. **Nothing changed under `src/`, `stories/` or `worlds/`.**

* New: the wiki page "The box and the printed map", three small pictures on the wiki's Home page, and `docs/print/` with the three PDFs. They are outside `docs/wiki/`, so the wiki does not carry a second copy.
* The PDFs were 63 MB and are 18 MB now: the pictures inside are stored as JPEG, and the letters are still letters.

**What went wrong on the way**

* **The map's PDF had white boxes behind the animals and the key**, though the JPEG of the same page did not. The layout used a "multiply" blend that two PDF readers we tried (Poppler and MuPDF) did not show. The paper colour is in the pictures themselves now, and white is see-through.
* **The first way of shrinking the covers lost their shadows.** Comparing the page before and after showed it.

**Not tested:** nothing was printed on paper.

## 1 January 2027, midday: a wiki for the eastern map

The project's owner asked for a wiki, and chose to have it arranged by land. **Nothing changed under `src/`, `stories/` or `worlds/`.**

* New: `docs/wiki/`, 22 pages, a sidebar, a footer and 13 pictures, and `.github/workflows/wiki.yml`, which copies them to the GitHub wiki after a merge.
* The maps are drawn by a script from `world.json` and `map.txt`. No picture, text or data of the original game is in them. The lists of towns, lords, inns, ports and places come from the same files.
* Lairs and devil's stones are left off the maps and lists; where a quest begins is folded shut.

**What got in the way**

* **A wiki has no repository until somebody saves a first page on the website.** Cloning it before that asks for a login, as if it were private. The workflow says so instead of failing without a word.
* **River lines had gaps and loops.** In `map.txt` a town or a castle takes the square of the river it stands on. Joining the ends drew loops at first, and a hook at the mouth of the Nemunas. A few small gaps are left, as at Kaunas and Mozyr.
* **One hermitage is called "Hermitage*"** in `worlds/lithuania/world.json`, with a stray asterisk. Found while making the lists, not changed here.

**Not tested:** the workflow has not run on GitHub; its commands were tried against a local repository only. The pages were looked at in a preview of our own, not on GitHub's wiki. Several dates from encyclopedias were
left out because we could not check them, and the lords of the small towns were not each checked.

## 1 January 2027: one way of writing for all stories

The project's owner found some of our scenes too generic beside the original's, and asked for a guide and for every older story to be brought into line. **Words only: nothing changed under `src/`,** and no outcome, sum, date or
condition of a story.

* New: [docs/WRITING.md](docs/WRITING.md), with the original's measures (letters a page, words a sentence, how often somebody shouts) and examples from our own cards, before and after.
* Revised: nearly every page of `samogitia`, `old-faith`, `grunwald`, `seventh-spear`, `welded-blade`, `eastern-arms` and the first half of `amber-road`; wry endings trimmed in the four newest quests. Options mostly stay as they were.
* `StoryTests.Writing.cs` counts what can be counted. It needs no game files, so GitHub's checks run it for real.

**What went wrong on the way**

* **The first drafts shouted.** About three pages in four had an exclamation mark, against 28 in 100 in the original. A script took most of them out again, and we corrected by hand where it had silenced somebody who shouts.
* **One revision gave a riddle away.** The smith of The Welded Blade left the track of a hoof for an hour, until we read the story's own rule again: nobody says who he is.

**Not tested by hand:** how the new words read over a whole game. They were read through in the files, and a sample was looked at on the screen.

## 31 December 2026, last hour: The Armour of Mercurius

A new story, `stories/mercurius`: 13 cards, one new item (21 of the 55 are used now), one new saint and three city states. **Nothing changed under `src/`.**

**What got in the way**

* **A city state begun by a card lasts 365 days at most, or for ever.** Smolensk should be angry for years, so the state has no end of its own and an event ends it.
* **An event with a year doesn't come if its day was past when the story was first there.** A game saved before this version and loaded in 1402 doesn't get the baker's news in Smolensk. The tomb in the cathedral starts the quest as well.
* **`"previous"` after several cards** is the last of them, so the night on the wall leads back to the church district by its number, 19.

**Not tested by hand:** the quest from start to end, and the two fights.

## 31 December 2026, late night: The Lot of the Captive

A new story, `stories/captive`: 13 cards and one new item (20 of the 55 are used now). **Nothing changed under `src/`.** `stories/grunwald` has one more choice at the wagons, and requires `captive`.

**What got in the way**

* **A scene that leads to another story's card and comes back** (`"next": "previous"`) starts its own card again from the first page. The wagons at Grünwald needed a new first page that asks whether they are over.
* **Three ways for one lot:** two chance pages after each other, 34 and then 50 in 100. Our test plays each card with one fixed roll, so it could never see the middle one. That one has a test of its own, high roll first.

**Not tested by hand:** the quest from start to end, and the two fights in the grove. How hard they are must be found by playing, as William asked.

## 31 December 2026, late night: The Bone Comes Home

Nine cards more in `stories/amber-road` (377 to 385), no new item, and **nothing changed under `src/`**.

**What got in the way**

* **`"reputation"` with `"at"` can't name a place of our map by its id** ("cannot be a place of the map"), only by number (`city:9`), and the whole mod is left out when it is written, with every mod that
  needs it. A choice on the shore should change what Königsberg thinks. Instead of a silent number the story remembers it, and an event tells it in Königsberg three days later.
* **An expression can't ask for a mod's own item** (`has(anyone, item:58)` takes the game's items only), and an option has only one `if`. So the card looks for the bone first and keeps a flag for the options.
* **A test that set an attribute lost it again:** when hours pass the game brings attributes back toward their maximum. Set `AttributeMaximums` as well.

**Pictures.** The church at sunset (92) made a bad night: white letters on yellow. We tried some seventy of the game's pictures on one card and took the water (50) for the shore by day, the docks at night (68), the grove at night (48) and the candles (233).

**Not tested by hand:** the quest from start to end, and the fight with the beach riders. A game that buried the bone or sold it before this version has no record of it: the shore then takes the bone to be far away.

## 31 December 2026, night: The Song of the Swans

A new story, `stories/swans`: 17 cards and two new items (19 of the 55 are used now). **Nothing under `src/` changed.** `stories/grunwald` has one line more on the field, and requires `swans`.

- **The project's owner asked for the manner of the 1992 texts**, because some of our scenes had become too dry and too general. So we measured before writing: the original's pages have some 270 letters on average, eleven words a
  sentence, an exclamation mark on every fourth page and somebody speaking on two of five. What we took from that is in docs/WORLDS.md, "How a scene is written". The older stories have not been rewritten.
- **Two stories meet through an item.** A story cannot read another's state, but it can ask for its item and lead to its card (`"next": "swans:371"`), and `"previous"` leads back. That is enough for one story to hold a
  scene inside another. The new line went before the last one, so the number in one test of `grunwald` moved by one.
- **`inCity` is no way to tell the road from a town.** While a card runs on the road the nearest place counts as "here". Two events with `"where": "road"` and `"where": "city"` do it.
- **A companion who is gone may be dead or dismissed**, and a story cannot see which. On the road we take him for dead, in a town for sent away at the inn. A companion killed in a street at night is therefore told wrongly.
- **The test that walks every way found a circle**: a page that led back to its question with nothing changed. A player would not mind, a test does; there is a flag for it now.
- **Picture 127 is a village in blood red with eyes in the sky.** The list calls it "the village square". Only looking at the screen showed it.
- **An event with a year does not come if its hour had passed when the story was first played.** A ready-made saved game for 1 May must start before six in the morning.
- **Not tested:** nobody has played it by hand. The fight with the five robbers was not fought. The way from Nemunaitis to Grodno and to Gilgenburg and back was not walked.

## 31 December 2026, evening: the battle of Grünwald

A new story, `stories/grunwald`: 13 cards, 83 pages with text, and six fights, of which a party meets three at most. **Nothing under `src/` changed.**

- **How a large battle fits into a small one.** Before writing we tried the battle engine for its limits: five of the party, eight foes, two looks of foe, nobody fighting on the party's side.
  Field 0x53 sends one further wave, but has a city wall in view; no open field does it for a card's own foes. So the story is several small fights with the battle told round them.
  Waves on an open field, or allies, would need an engine change. We have not made one.
- **A test that walks every way.** `StoryTests.Grunwald.cs` takes every open choice, with every test passed and failed and every fight won, fled and lost, and then counts that every text was reached.
  The scripted choices of our earlier tests only go where we thought of going.
- **It found this at once:** `{ "until": 6 }` at six o'clock lets no time pass. The field was meant to last three days, and one could do everything on the first. Now it is `until` 20 and then 6.
- **A first run of the new tests passed in a third of a second**, and had checked nothing: the game's folder was not set in that shell. It is the same trap as on GitHub (point 8 above).
- **Fights were balanced by letting them run** with the Quickstart party, each member set on the nearest foe, four to six seeds each, once as it is and once with 25 more in every weapon skill.
  The stand with the men of Smolensk was lost 8 times out of 8, and the wagons 6 out of 8. Both are one step easier now: about 5 of 12 and, for the wagons, between 5 and 10 of 12 won. A player fights better than that, but comes to the wagons wounded.
- **The picture has to follow the story too.** Gilgenburg "had burned down" over a green village with a thatched roof, until we looked at it. A card has one picture, so it became two cards.
- **Not tested:** nobody has played it by hand. The fights were seen on screen only at their beginning, on a wooded field; there are no wagons to be seen in the fight at the wagons.
  The way from Lithuania to Gilgenburg has not been walked. By the map it is some 300 km, and there are
  forty days between the news and the battle, so there should be time enough.

## 31 December 2026, evening: a download for testers

`tools/testers/pack.sh` packs a Windows download with no file of the original in it, for people who own the game. The project's owner asked for it. **No rule, card, story or map changed**, but four
small things under `src/` did, all in the launcher and the problem report:

- **The report form opened on Walpurgis's repository.** Reports about this modified version now go to ours (`IssueForm`), and so does the launcher's link to the release notes.
- **The launcher did not say that this is a modified version.** Its "About this project" does now. Our first text was one line too long and pushed out the details of the release
  notes; three layout tests caught it.
- **A problem report left out `DKSAVEn.WORLDS.JSON`**, our own file beside a game saved on the eastern map. Without it such a game does not load, so no report from the east could have been
  looked into. We found it by making a report as a tester would.
- **Our ready-made saves cannot be passed on.** A saved game holds the original's list of places: in one of ours, 21,627 bytes are also in `DARKLAND.LOC`, which has 24,014. So the download has
  `Make-test-saves` (`tools/test-saves`), which makes the same 20 games, and five more for the newer quests, on the tester's computer from the tester's own copy. They differ from the ones we used before in a few bytes (dates drawn at random).
- **A village by a river is hard to walk into.** Nemunaitis stands one square from the Nemunas: walking slantwise we passed it again and again, and only straight up from the south it opened.
  The test that every place opens says that it can be entered, not that a player will manage it.
- The game shows as `1.3.0+Lietuva-1`: the version ranges of mods read only what is before the `+`, and nobody takes it for a release of Walpurgis.
- It keeps its settings and saves in its own folder, so the tester's own saved games are not touched.
- **Tested** under Wine, with the game in a folder it found by itself: the saves are made, listed and one was loaded, and a report was made. **Not tested:** real Windows, sound, a Steam or GOG
  installation, Windows' warning about unsigned programs, and the report form in a browser.

## 31 December 2026, later: two dates put right

Two days in `stories/samogitia` were wrong. A summary of the whole project, with every date set beside its source, showed it. **Nothing under `src/` changed.**

- **The truce of 1409 is of 8 October, not 8 September.** The siege of Memel, the war's precautions and the inn news now last a month longer, and the commander's wall can be manned until then.
- **Memel burned in the night before 25 May 1402, not on 15 May.** The chronicle says Corpus Christi; the Order's accounts say the day before. The letter to Goldingen can be taken up until then.
- **The tests had the wrong days too**, because they were written from the same notes as the story. A test can hold a date, but not tell whether it is the right one.
- **Dates stand in two forms in one file**: `{ "day": 8, "month": 10 }` in a list, and `14090908` in an expression, where the month counts from 0. Every change has to be made twice, and they look alike when they differ.
- A game saved between the old and the new day may have had its scene already; Memel then goes back to its older state until the new day.
- **Not tested:** nobody has played these weeks by hand.

## 31 December 2026: one cutler in Vilnius

The project's owner played the start of The Welded Blade and met two cutlers in the same street: the seller of long knives (`eastern-arms`) and the old man
with the broken sword (`welded-blade`). They are one man now, with new words by the owner. **Nothing under `src/` changed.**

- **One story cannot add a line to another story's card, or ask for its state.** So the whole man moved to `welded-blade`, which now requires `eastern-arms`
  for its two weapons, and `eastern-arms` no longer has a seller in Vilnius. The selling pages stand in both files.
- He stays when the quest is over, so the knife and (from 1410) the thrusting sword can still be bought. Before, only the other cutler made that sure.
- **The welded blade looked like a dagger on the character sheet.** `animation` changes a new weapon's picture in battle only; the sheet draws the picture of the
  item's type, which for every new edged weapon is the dagger's. The older field `standIn` still works beside a kind, so the blade now stands in for the
  falchion (`item:4`) and has its picture; its own fighting numbers stay. A field for the sheet's picture would say this more plainly.
  The thrusting sword (long sword, `item:3`) and the sabre (falchion) of `eastern-arms` have the same change.
- A game saved with one of the three in hand loads with "No Weapon" there, and the weapon in the pack: it has to be equipped once more. The engine says so in its log.
- The owner played The Welded Blade to its end by hand, in the version before these changes, and got the blade.
- **Not tested:** the new pages were played by the tests and looked at in the headless host, not played by hand.

## 31 December 2026: three pictures the original never shows

Three cards of `stories/samogitia` have a new picture, each one from the original that none of its scenes shows: the hostages in Königsberg castle (165),
the bailiff's men (83) and the list (191). The project's owner chose them. **Nothing under `src/` changed**, and neither did any text or choice.

- **"No card" in `docs/modding/PICTURE-NUMBERS.md` does not mean unused.** Some of those pictures are shown later in a scene, by a command in the card's script
  (18, 28, 42, 43, 268, 270 and 272 are examples). We first counted 64 unused pictures; after reading the scripts too, 37 were left.
- **Picture 97 breaks the colours of a card.** We meant to use it for the bailiff's men. With it the party panel, the frame and the first letter turn white, every time.
  Picture 83, a similar one, is clean. We have not looked for the cause; no original scene uses 97.
- **We looked at the wrong cards first.** With all our stories loaded, clashing card numbers are moved, so card 368 of this story was at 416. The start-up log says so.
- **Checked:** the three cards opened on screen in the headless host, text and choices readable on each; the 188 story tests pass. **Not tested:** nobody has played to these scenes by hand,
  and only the opening pages were looked at.

## 30 December 2026: two special weapons

Two new stories, `stories/welded-blade` and `stories/seventh-spear`, each with one weapon and the choices round it. The project's owner approved both plans first. **Nothing under `src/` changed.**
All our stories together now use 17 of the 55 new items a game can hold.

- **The forge is a map event** on the eastern map, at night only, without a mark; the cutler tells the way in words. The check looks at a map event's square on the original's map
  only, so for a map of ours nothing says whether the square can be walked to. A test of ours looks at the terrain there instead.
- **An expression cannot ask for a new item.** `has(anyone, seventh-spear:spear)` is refused in an attachment's or an event's `if`; only the object form `{ "has": ... }` takes it, and that does not go together
  with an expression. We go by the story's own state, and the card looks into the packs.
- **Order of play matters for arrivals.** Two stories have a scene at the same shrine and the first that holds is taken, so the new one is named to come after The Amber Road.
- **A mistake of the session before, put right:** the sellers of `eastern-arms` had `"picture": 23`, a card's number instead of a picture's. They now show the arms makers' quarter, 36. No test looks at that.
- **Guesses:** all numbers, prices and days. The smith's fight is a gallant and wolves, because the game shows an enemy's name and ours must not give him away.
- **Not tested:** nobody has played either story by hand. In the headless host we looked at the first pages of most scenes and at the start of both fights, but no fight was fought to its end;
  the tests only tell the cards how a battle ended. All choices were played by the tests.

## 30 December 2026, evening: Sixty Names, the revolt of 1418

The project's owner approved the plan, and it is built into the `samogitia` story: 13 cards (385 to 397), one quest, one item, seven city states, no engine
change. It is our first try at a year in which towns change: a new church, a burned one, soldiers in the square, refugees at the inns next door.

**What got in the way**

- **`reputation` with `at` does take a town of ours, by its number.** We had written that it does not. `lithuania:vilnius` is refused, but `city:9` means the town numbered 9
  on the map the party is on, and on ours that is Vilnius. A test holds the three numbers we use. `at` with a town's `id` would be better.
- **Our test helper never lost a battle.** It handed the outcome to the wrong property, so every scripted fight since the first quest was won. Now all
  outcomes are drawn, and the random journeys still end where they should.
- **A dated event that lies before the first time the game knows a mod never comes.** That is documented, and right, but a saved game made for testing has to start the
  day before the event, not on it.
- **Changing a story's file changes its version.** A game saved half an hour earlier greets the player with a note about it. Harmless.
- One edit by script landed in an older card with a page of the same name. A test found it.

**Not tested:** nobody has played it by hand. The meetings on the road, the arrival at Veliuona and the end of the fight at the barn were run by tests only. The rest was
looked at as pictures from the headless host. Balance is a guess, measured against the 1992 game's rewards.

## 30 December 2026: weapons of the East

A new story, `stories/eastern-arms`: a throwing club, a long knife, a thrusting sword, a Russian bow, a sabre, a feathered mace and a Prussian shield, sold in the military quarters of the eastern towns.
**Nothing under `src/` changed**; it uses new items and cards as they were. It has no quest.

- **Sold by cards, not by shops.** An item's `shops.cities` goes by city number, and the same number is another town on the original map. A card can test the place with `at(lithuania:...)`, so nothing turns up in Germany.
- **Seven of the 55 new items a game can hold.** The other stories had used eight.
- **Friction.** An `if` may be 200 characters long; a list of nine towns did not fit, so one armourer hangs on the quarter by two attachments. Ten of our tests failed at once from that single line.
  A new shield is only a name: it takes no numbers of its own. A new item cannot carry the relic mark.
- **Guesses:** all the numbers and prices. The kinds of weapon are historical; which town sold which is ours. For the sabre in Lithuania itself we found no good source, so it is sold only in the south.
- **Not in it:** enemies do not carry the new weapons, because our stories leave the game's own records alone.
- **Not tested:** nobody has bought or fought with them by hand. Tests buy every item, check the price and the hour, and check that none can be sold again at a profit in any town and that none is offered on the original map.

## 30 December 2026: rewards measured against the 1992 game

We compared every ending of our ten quests with what the original pays for a similar deed, and changed the numbers that stood out. Only the three
`mod.json` files and their tests changed, not the engine.

- **More for the quiet endings.** Saving the stone at Rambynas without a fight, and saving the grove at Kernave, now give 10 fame, as a fetched item does
  in 1992. Burying the goods of Algirdas gives 3. Bringing the true hammer home gives standing in Betygala.
- **Less for three small things.** The child's question at Betygala gave 25 fame for any answer, as much as clearing a mine; now 3. The bucket gives 1 Virtue, not 3. The song of 1409 gives 10 fame, not 25.
- **Certain thanks.** The original adds the standing for a finished quest without a roll. A `reputation` in a `do` can fail. Three endings now use the
  quest's own `reward` with `payReward`: the bone given to the priest, the hostages, and the letter (whose thanks now come from Memel, which sent it).
  A quest already running in a saved game has no such reward, so its standing is lost there.
- **A wrong idea, dropped.** We wanted to soften two defeats that take up to 90 florins. The original's own robbers empty the whole purse and take goods too, so they stay.
- **Not possible without the engine:** `reputation` with `at` takes places of the original map only, so Kaunas cannot thank a party for a castle stormed elsewhere. (Wrong, see the later entry of this day: by its number it can.)
- **Found in the original's code:** the patron who asked for an item pays once it has been found, and nothing checks that the party still carries it.

- **A test that failed for its own reason.** Our story tests make every roll the same number, 99. A quest's reward is drawn with those rolls when it
  starts, so the hostages paid 124 standing instead of 25 to 45. The test now starts that quest with roll 0.

Not tested by hand: none of these endings was played by clicking since the change.

## 30 December 2026: the eastern map in full

The map grows from 307 by 676 to 327 by 931 squares, the size of the original's, south to Krakow, Lwow and Kiev: 92 towns and 322 places, which is all the game can hold.
PRs 11, 12 and 13 are merged; the entry below was written before. **The format of `map.txt` and `world.json` is unchanged.**

- **Room had to be made.** 24 places of the first draft gave way to others: some were founded after 1500, some were invented, and Prussia was crowded. Each new one stands in the old one's slot,
  because saved games hold places by number. Every town and place now has a fixed `id` (`tools/worlds/lithuania_ids.json`), never changed or used again, for the day the engine matches them by it.
- **Old eastern saves do not grow with the map.** The save holds the whole table of places, so 42 new towns and 38 new places stay empty slots in it. We found this by loading one. Not fixed: it needs an engine change.
- **Nine towns of the first draft were wrong, and no test had seen it.** What a town has comes from the building bits of the town it is `like`, not from `names` or `docks`. Six named cathedrals could not be entered,
  Orsha and Mohilev had ships but no harbour, Minsk a harbour without ships, Kokenhusen a cathedral without a name. `check_lithuania.py` now looks, but it needs the original's files, so GitHub's checks do not run it.
- **Two rivers in one line.** The river data joined the Oster and the Trubizh; other rivers lacked their upper parts. They were drawn by hand after the Lithuanian encyclopedia (vle.lt).
- **Guesses:** woods, marshes, the lines of many roads, the lords of small towns. Every inn is invented. Elks' Hill and Thunder Hill are still without a source.
- **Not tested:** nobody has played on the new land by hand, and no fight was fought there. Tried in the headless host: six of the new towns open. Tests: every place can be walked to, and all stories still run.

## 29 December 2026: this log

Started at the request of Walpurgis's author. The entries for 28 December were put together afterwards from the commits, the pull requests and the notes of those sessions,
so failures that nobody wrote down then are missing. Only this file and a link to it in the README were added; nothing was built or played. The byte-for-byte check of the map format above was made today, with a small
script that follows the rule in `WorldPack.MapFile`.

Open: PR 11 (The Last Fire of Samogitia) and PR 12 (crowded places and wrong villages) are not merged. They change the same lines of `worlds/lithuania/world.json`, so the second one will conflict.

## 28 December 2026, evening: the first play-through on Windows

A ready-to-run Windows copy was made and the project's owner began to play it. PR 10 came from this, and PR 12, which is still open. **The faults in the villages, the date
and the menu came to light because a person played. Our automatic tests had passed.**

- **Villages opened their neighbours.** The village of Rudau opened the ruined church beside it, and Germau a shrine. A step onto a village opens the *first* place in the list
  within about four squares, not the nearest. That is the 1992 rule. We had put places too close together: 15 villages were affected. By our reading, the original map has the same at Simmern, Lauf and Putten.
  PR 12 moves 22 places and adds a test that every place opens itself. Games already saved in the east keep the old positions, because places are stored in the save.
- **All 85 villages opened with the Devil's Bridge scene.** Found while fixing the fault above. Our loader gave each place the record of the *first* place of its kind in the player's files. The first village is
  South Nürn, the only one with that scene. This hid the village squares where some of our quests continue. PR 12 copies the most common kind instead.
- **Segewold castle could not be entered at all**, because we had put it on the very edge of the map. PR 12 moves it.
- **"January 0".** The talking rabbit gave this as the night of the next witches' sabbat. A new map starts with no events, and no sabbat is planned before `MonthlyUpdate` runs on the 1st. So the date is
  missing until then, and right afterwards. **Not fixed.** The proposed fix is to call `Quests.StartSabbat` on the first landing. The ready-made saves had no sabbat date either; those were corrected in the third copy.
- **The quest's priest was taken for the game's priest.** Our church line named a priest, next to the game's own "talk to a priest". The player chose the wrong one, got small talk, and thought the quest was broken.
  PR 10 rewords our line. Lesson for modders: a menu line of a mod should not resemble one of the game's.
- **The wrong program was started.** The PC also had the official Walpurgis 1.3.0-rc2. It loaded our save without our stories or maps, so the quest line was simply not there. The only sign was the window title: "1.3.0-rc2" there,
  "1.3.0" in ours. Our copy should have a name of its own; it does not yet.
- **A made-up save played without our maps** until it carried the record of the Fixed rules. Without that record a game counts as one with the Original rules, which is never offered our maps.
- **Wine crashed** when the program was started with our cloud machine's full environment. It ran with only `HOME`, `PATH`, `DISPLAY` and `WINEPREFIX` set.

Not tested: sound, any fight to its end, any quest from start to finish.

## 28 December 2026, afternoon: The Amber Road and the Samogitian uprisings

PR 7. The boat to Königsberg stays closed until The Amber Road is played, and the uprisings of 1401 to 1404 and 1409 happen by the calendar.

- **Values leaked between maps.** Mod values and city states were kept by place number, so a state set at Memel would also have shown in a town of the original map. Both are now kept per map (`WorldTravel.PlaceKey`).
  This was seen while planning, not in play.
- **City states had no dates of their own and could not change a town's lord.** Both were added. The change of lord sets the original's own uprising flag.
- **A Workshop test broke.** One test reads the source code to see where place flags are used, and our new helper method was not where it looks. `FlagsSeen` is now used in place instead. The rule was not obvious from the code we were changing.
- **A sentence we could not avoid.** On arrival the game calls Raseiniai and Varniai "the capital of all lands ruled by" their lord. It is the original's only sentence for a town whose lord is named.
- **Battles hold at most eight opponents**, so sieges are played as skirmishes.
- **Two sessions worked at once** and PR 6 and PR 7 changed the same line, a list of place ids. The conflict was resolved by keeping both.

Tests with the original's files on our cloud machine: 135 failed. 123 need SDL 3, which it lacks. Of the other 12, three Workshop tests were seen to fail on `main` that day, and nine had failed there in earlier runs. Our notes do not say why those 12 fail.

## 28 December 2026: stories, and The Old Faith

PRs 4, 5, 6, 8 and 9; PR 11 is still open. Our stories are ordinary mods in `stories/`, played without being switched on.

- **A mod could not tell which map the party was on**, nor show a scene on arriving at a place. Added: `world()`, `at()` and `arrivals`.
- **The travel effects were out of reach.** The game can spare a party from ambush or speed it through woods, but only a saint's prayer could give that. We added `saintHelps` rather than new effects.
- **The rite was changed three times.** First a random gain of 10 to 20 in Woodwise, then exactly 10, then a random 5 to 10, and finally no Woodwise at all but healing or safer travel. The fixed gain needed an engine change, which was taken out
  again a few minutes later. We should have agreed on the effect before building it.
- **The first shared commit failed two older tests** (`GoldenTraceTests` and `ModStateTests`). They compare the whole game state, and the exact wording of an error message. A later commit adjusted the tests: the traces now
  leave out our map state while a party has never left the game's map.
- **A companion had no card action.** `joinParty` and `leaveParty` were added. They use the game's own rule for hirelings, so the saved game did not change.
- **Reputation functions do not take places of our maps.** `reputation()` and `standingBand()` still know only the original's.

## 28 December 2026: the eastern map

PRs 2 and 3. A script draws the map from real longitudes and latitudes: 307 by 676 squares, 50 towns and 284 other places.

- **DARK 0.91b3 works on a map of our own.** We painted a lake, saved, and converted it back with nothing else changed. It takes any map size, but it cannot start a new map, resize one or add towns and places. So we wrote
  `worlds-export` and `worlds-import`, and only terrain goes through DARK. It saves over the files it opened, so work on a copy.
- **Growing the map broke saved games.** PR 3 replaced the smaller map of PR 2, and every square moved. Games saved on the small map do not fit the new one.
- **The game's own quests look for every kind of place**, so a map needs at least one of each. The loader refuses a map without them.
- **Names are written without š, ė and the like**, because the original's character set does not have them.
- **Borders cannot be shown** on the map. A town's lord is the only sign of whose land it is.
- **Placeholders without a source:** Perun's Oak, Veles' Stone, Elks' Hill and Thunder Hill are our inventions.

## 28 December 2026, early morning: a second map, reached by sea

PR 1. The first question was whether the engine can hold more than one map.

- **Two trials before any code.** We widened the original's map to 480 columns, moved Marienburg into the new land and walked a party to its gate: this worked with the engine unchanged. Then we joined one party's saved game to
  another world's places, outside the game: strength and money came along.
- **What was missing** was changing maps during play and keeping two sets of places. Now the docks set the passage, and the game's top loop changes the map and goes on as after a load (`DarklandsGame.ChangeWorld`).
- **Saved games.** The `.SAV` keeps the original's format and holds the map the party is on. The other maps are in a second file beside it. A game saved abroad does not load without that file.
- **Characters left at inns are found by place number alone.** Their number is shifted by map while the party is elsewhere, which limits us to 31 maps beside the game's.
- **Mods that add or change places** do so by number on the original map, so no passage is offered while one is on.
- **The first run of GitHub's checks failed**, on Windows and Linux, in two tests: `EveryReaderOfThePlacesIsInTheDevelopersList` and `TheGeneratedRegistersAreUpToDate`. New code that reads the places must be listed in `docs/PLACES.md`, and
  `python3 tools/faithfulness/registers.py` must be run again whenever line numbers shift. Neither was a fault in the game.
- **The .NET version in `global.json` (10.0.403) was newer than our cloud machine's package (10.0.116).** We lower it there only and do not commit that.

Not built: a passage between two maps of our own. Each leads only to the original's.
