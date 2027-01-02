# Maps of our own

Darklands Lietuva adds to Walpurgis more than one map, and a party that travels between them. This page says how it works and how to make a map.

## In play

A map is reached by sea. The docks of a city have four lines for the ports its ships sail to; a passage to another map takes a line
the city leaves free. At **Danzig** that is a boat to **Königsberg**, on the days it sails, for the usual fare, once
the party has found a captain who goes there ([The Amber Road](#stories)). The docks at Königsberg sell the passage back.

- **What comes along:** the party with everything it carries, its money, fame, bank notes and philosopher's stone, the date, hired
  members' terms, and the potions and blessings at work on its members.
- **What stays:** each map's places as the party left them, with its standing there, its quests and grudges, the items stored there and
  the characters left at its inns. All of it is as it was when the party returns; time has passed there too, so what had run out by then ends.
- **Rules:** a game with the Original rules is the 1992 game and is never offered a passage. Fixed, Restored and Custom games are.
- **Mods** that add or change cities and places do so on the game's own map by number, so with one of them played no passage is offered,
  and a game saved on another map does not load until the mod is off.

## The eastern map

`worlds/lithuania` runs from Elbing, Warsaw and Riga to Smolensk, and south to Krakow, Lwow, Kiev and Pereiaslav: 92 towns and 322 other
places on 327 by 931 squares, the size of the original's map and as many as the game can hold. Coast, lakes and great rivers are real (Natural
Earth, public domain, without today's reservoirs), with some rivers corrected after the Lithuanian encyclopedia, and towns and castles stand at
their real longitude and latitude, but for a few at the very edge that are moved in so that the party can reach them. Woods, marshes and fields are
a guess at the land around 1400, with the Great Wilderness between Prussia and Lithuania and the marshes along the Pripet. Most robber castles,
tombs, lairs and all inns are invented, the lines of many roads are guesses, and some of the crossings over the great rivers stand for ferries.

How far the Grand Duchy reaches follows the map "Lithuania at the Time of Vytautas the Great" in A. Šapoka, *Lithuania Through the Ages*
(Munich, 1948). The game shows no border: whose land it is, a town's lord says.

| Lord | Towns |
|---|---|
| Teutonic Order, Ermland | Prussia with Memel, down to Neidenburg and Strasburg; Raseiniai and Varniai in Samogitia, but for the uprisings |
| Livonian Order, Archbishop of Riga | Riga, Libau, Mitau, Goldingen, Kokenhusen |
| Grand Duke Vytautas | Lithuania; Grodno, Brest, Minsk, Polotsk, Vitebsk, Smolensk and the Dnieper towns; Volodymyr, Lutsk, Kremenets, Kiev, Chernihiv, Toropets |
| princes under the Grand Duke | Mstislavl, Slutsk, Kobrin, Pinsk; Ostroh, Dubno, Zaslav, Korets, Dubrovytsia, Starodub, Novhorod-Siversky |
| Duke of Mazovia, Bishop of Plock | Warsaw, Plock, Lomza, Pultusk; Rawa, Belz, Sokal, Horodlo |
| King of Poland, his lords and bishops | Krakow, Sandomierz, Lublin and Radom; Lwow, Przemysl and Chelm |

The lords of the smaller towns are not each checked, and the game does not change them after 1400.

**Beyond this map** the book's Lithuania goes on to Podolia and the Black Sea, and east to Viasma, Briansk and Mtsensk. This map is full, so
that land needs a map of its own. A passage between two maps of our own is not built yet: today each leads to the game's map.

**Saved games.** A game that has been to the eastern map keeps the list of places it had then. Loaded with this larger map, it cannot enter the 42 towns
and 38 places that are new, and 22 places keep the name and kind of the one that stood in their slot. A party that has not sailed yet gets all of it. The places kept
from the first draft have their old number, and every town and place has a fixed `id` for a later way to match them.

Its towns, castles and villages play as those of the game they are like, so a Lithuanian lord may still have a German title. Scenes of its
own come with the stories (below).

## Stories

A story is what there is to do on a map of ours. It is an ordinary mod ([MODS.md](MODS.md)) in the folder `stories/`, beside `worlds/`, and
it is played without being switched on. There are ten: `old-faith`, `amber-road`, `captive`, `mercurius`, `samogitia`, `swans`, `grunwald`,
`eastern-arms`, `welded-blade` and `seventh-spear`. Beside them stands `eastern-figures`, which has no scene, only the looks of people and creatures in battle.

**How the east looks in battle.** `eastern-figures` holds 29 kinds of foe with figures of our own, drawn by [tools/figures](../tools/figures/README.md). Each fights exactly as the
game's foe in its `base`, so a fight is as hard as before. In the stories' fights the Order's men are serving brothers, sergeants and knights, the
Samogitians wear linen, fur and a blue hem, and smugglers, robbers and a lord's riders have a dress of their own. Not in any fight yet: the wisent, aurochs, elk, aitvaras, laume,
vilkolakis and snake king, and the Tatar, the men of Smolensk and of the Grand Duke, the grove elder, the Polish, guest, plate and robber knights, the knight brother with the shield
and the trapper. The dresses follow what is known of the time in broad lines: the white mantle with the black cross was the knights' own, and serving brothers wore grey with a
cross of three arms. Colours of single men, the deserter, the pirate, the masked robber and the looks of the spirits are invented.

**How a scene is written.** In the direct, sensory manner of the 1992 texts: "you" and the present tense, something seen, heard or smelled first, people who act and speak, and no clever last line.
The rules, the measures and examples are in [WRITING.md](WRITING.md). Read it before you write or change a card.

**The Old Faith**, first part: the oak wood at Kernave has a keeper. Go in unarmed, work for the keeper, look for poachers' snares, and in
time a leader who knows the woods can learn the **Rite of Medeina**, the goddess of the forest. It stands with the saints on the character
sheet, but it cannot be prayed: it is an offering, made at the grove, of wax or amber and 10 Divine Favor. If it is taken, the injured
are healed (all Endurance, half the Strength lost). When nobody is hurt, the party is either not ambushed for three days, or a third quicker
through woods for a week. A friar on the path may see the wax on the leader's fingers, which costs a point of Virtue. Wax and amber are
sold at the market of Vilnius. The altar stone can still be overturned, as any pagan altar in the game; the grove is then lost for good.

**The Women of the Grove** is its first quest, and its end sets the party's path. It begins among the women by the well in the market of Vilnius (by
day), goes on at the oak in Maisiagala, and leaves fourteen days before the preacher Jerome of Prague cuts down the wood at Kernave. The party may
speak for the women before Grand Duke Vytautas (the fortress of Vilnius, by day), offer the Grand Duke a bargain, guard Jerome's axemen (his lodging is
in the church district) or hide the axes. `path` in the story's state then says what the party has become: 1 a friend of the old faith, 2 a friend of
the Church, 3 a go-between; `fate` says what became of the grove. Later quests read both.

Jerome's preaching, the sacred oak, the man who cut his own leg, the women's complaint and Vytautas's answer are in Jerome's own account, told years
later to Enea Silvio Piccolomini. When it happened is disputed. The places, the bargain, the axes and the words are invented.

**The Smith and the Stolen Sun** can be begun in December and January, at a forge in the crafts quarter of Kaunas or at the cold forge of Betygala. A robber knight
at Raven's Rest has taken the great hammer that, people say, once freed the sun. The party may storm the castle, buy the hammer, forge a false one in Kaunas or say that it was
only iron. **Mantas of Betygala** joins a party of four or fewer for the castle and goes home when the quest ends: the first [companion](MODS.md#a-companion) a card of
ours brings. The sun comes back whatever the party does, 45 days after the quest began at the latest. Raven's Rest stands empty for 30 days after it is stormed.

The people who honoured a great iron hammer, and their story of the king, the tower and the sun, are also in Jerome's account. The robbery, the smiths and Mantas are invented.

**The Stone at Rambynas** can be begun until the end of 1409, while the Order builds Ragnit castle: the keeper at Kernave sends a party that is a friend of the old faith, or the
commander at Ragnit (the castle, by day) offers the work to anyone. He wants the sacred stone on the hill across the river for his foundations, and the gold that is said to lie
under it. The party may break it (two flasks of Thunderbolt, or hammers and three days), dig under it by night, find the holy wood in the Order's own route book and prove that the
stone marks the border, or call the villages up to sit on it. After 21 days other men break it. There is no gold. Whoever strikes first carries a splinter, and the wound opens twice
more within a month; when the splinter is thrown away, it opens for the leader. While the stone stands, the water on it heals the injured once in 30 days (all Endurance, half the
Strength lost). `stone` says what became of it: 1 broken by the party, 2 the commander lost interest, 3 the border, 4 the villages sat on it, 5 broken by others.

The holy wood of Rambynas is a landmark in the Order's route reports, and Ragnit was rebuilt from 1397 to 1409. That visitors had to come clean, the gold, the healing water and the
harm to those who broke the stone (a miller did, in 1811) are later records and tales. The commander's plan, the weaver and every scene are invented.

**The Ashes of Algirdas** begins with a blackened sword in the market of Vilnius (by day, for any party, until the end of 1429), with a priest in the church district (for a friend of the
Church, once Jerome has paid) or with Vytautas's clerk in the fortress (for a go-between who has been back to Kernave). An old groom at Maisiagala knows which nights men dig in the grove
of Kukaveitis; without him they come one night in two. The trail leads to Master Albrecht, who is building a church in the Potters' Quarter of Vilnius. The party may expose him before
Vytautas, take a share, bury the goods again with the groom, or give them to Vytautas, who may then pay for the roof. After 40 days the digging ends by itself. Whoever keeps something from
the grove, or has sold the sword, is visited on the road three times, a week apart. The sword can be laid back in the grove, or given to the visitor. `ashes` says how it ended: 1 exposed,
2 a share, 3 buried, 4 given to Vytautas, 5 none of these.

That eighteen horses were burned with Algirdas in 1377 is in Hermann of Wartberge's chronicle, and Dlugosz, about a century later, names the grove. The digging, Albrecht and his church, the
groom, the sword and the rider are invented.

**The Last Fire of Samogitia** has four parts, each with its own entry in the journal. From 13 March 1401 to 21 May 1404 an old man on Satrija asks for an ember to be carried to the
women at Birute's Hill. On three evenings of the way it can lose strength (wood, a river, a patrol); after the third loss it is out. It can be given to a friar, who burns it in a church
lamp in Kaunas, sold to the patrol, or struck again with flint, which nobody notices but an old woman who stays cold. If the party refuses, riders put the fire out after ten days. From
26 May 1409 to the end of 1412 the elders at Raseiniai want every hearth lit from that fire; a party that lied can own up. In November 1413 the king is at Betygala, and the fire is put out there:
the party can pour the water (the keeper at Kernave then teaches no rite), steal an ember for a farmhouse stove, or win a lamp for the new church from the Grand Duke. From
autumn 1417 a child asks, where the fire was left, where it came from. A night beside the true fire (on the hill, or by the stove) heals the injured once in 30 days (all Endurance,
half the Strength lost). `fire`: 1 on the hill, 2 there but flint, 3 the lamp, 4 out, 5 put out on Satrija. `hearths`: 2 lit from the fire, 3 from flint, 4 owned up, 5 an ordinary fire,
9 the child has been told. `dubysa`: 1 the party poured the water, 2 the stove, 3 the lamp, 4 put out without the party.

That a fire kept by priests in Vilnius was put out before the people in 1387, the baptisms by the Dubysa in November 1413, and the people's quarrel with the king about how the world was made
are in Dlugosz, who wrote some decades later. Birute's holy fire at Palanga is a legend. The fire on Satrija, its journey, the hearths and what becomes of it are invented.

Medeina is a goddess named in the 13th century (the Hypatian Chronicle, on King Mindaugas), and a wood near Kernave still has the name
Gojus, "the grove". The keeper, the rite and the numbers are ours.

**The Amber Road** is the way to the eastern map. It begins at the church in Danzig, by day, with the priest of an empty shrine, and leads
by the docks, a fire in the woods and an inn in Marienburg to an oak wood and an old man. **No ship leaves Danzig for Königsberg before the
party has been to the wood** and has spoken to a captain at the docks. A saved game that has been to the eastern map already keeps its
passage. What the party does with the bone it finds, and whom it names to the Teutonic Order, comes back later on both maps.

St. Adalbert was killed on the coast of Prussia in 997. The theft of the bone, and everyone in the story, are ours.

**The Samogitian Uprisings** happen on the eastern map by the calendar, whether the party takes part or not:

| Date | What happens | What the party can do |
|---|---|---|
| 13 March 1401 | Samogitia rises; two castles of the Order burn; its elders hold Raseiniai and Varniai | speak to the elders at Raseiniai (their hostages in Königsberg), or to the commander of Memel (a letter to Goldingen) |
| autumn 1401 | the Order raids by Kaunas, Merkine and Grodno | met on the road there in October and November |
| January 1402 | Prince Svitrigaila rides to the Order | met on any road in the second half of January; Vilnius pays for the news |
| night before 25 May to November 1402 | Memel burns, and lies in ruins | be in Memel that night |
| July 1402 | the Order's raid south of Vilnius | met on the road near Vilnius, Trakai, Lida and Asmena |
| 22 May 1404 | the peace of Raciaz gives Samogitia back to the Order | each side remembers its friends |
| 1404 to 1409 | bailiffs take hostages; from autumn 1408 there is hunger | met on the roads of Samogitia |
| 26 May 1409 | the second uprising; the new castles burn | go with the elders to Christmemel, or stand on the wall of Memel, which holds |
| 8 October 1409 | a truce until midsummer 1410 | |
| May 1418 | *Sixty Names:* Grand Duke Vytautas has given free farmers to a lord; the farmers at Raseiniai write a complaint and sign it | carry it to Kesgaila at Varniai by day, with the names or without |
| 23 June 1418 | St. John's Eve: the bishop is driven out and the churches burn | be in Varniai that evening |
| July and August 1418 | the lords' houses are emptied; Kesgaila's riders are out | met on the roads of Samogitia; refugees at Kaunas and Memel |
| 1 to 20 September 1418 | Vytautas is at Raseiniai and has sixty men beheaded | the clerk's table at Raseiniai: whose names are on the list |
| October 1418 | the new church at Veliuona is shown to foreign guests | arrive at Veliuona by day |

"News of the war", at any inn of the eastern map, tells how things stand. The party chooses a side, or none, and can change what happens to
people. It cannot change who wins, and in 1418 the number is always sixty. The dates, the castles and the raids are history; the days given to the autumn raid
stand for a longer time, of which only the month is known. Every conversation is ours. The night Memel burned and the day of the truce are in the same volume as the
revolt of 1418 below: pp. 257 (Corpus Christi, with 24 May in the Order's own accounts) and 305 (8 October).

For 1418 the chronicle of Johann von Posilge (*Scriptores rerum Prussicarum*, vol. 3, p. 376) tells of the churches, the bishop, the sixty beheaded
and the attack on Memel, with no month. St. John's Eve, the days in September, the complaint, the list, the elder and his granddaughter are ours. In that
year Raseiniai and Varniai look and sell differently (city states `newChurch`, `uneasy`, `churchBurned`, `soldiers`). A lost complaint does not end the quest:
the clerk then makes his list from memory.

**Grünwald** is the battle of 15 July 1410. There is no mark on the map: in June people in Kaunas, Grodno, Trakai and Vilnius, and every inn, say where the army's
bread has been ordered to, and the last place is Gilgenburg. What the party finds there depends on the day:

| Arrival at Gilgenburg | What the party finds |
|---|---|
| 9 to 14 July 1410 | wait, and be there for the storm of the night before |
| 15 July before nine in the morning | the waiting before the battle |
| later on the 15th, to 18 July | the field, when it is over |
| to the end of September | a burned town, and nobody |
| from 12 March 1413 | the chapel on the field, once, on the way |

*The storm:* people of the town sit in a cellar while a sergeant goes from house to house. *The waiting:* stand with the Lithuanians, ride out first with Jalal al-Din's Tatars, carry
water, or watch from the hill; whoever takes the straw knows the cry, and is not struck by its own side. *The right wing:* a fight, then the wing gives way; go back with it, or stay
with the men of Smolensk (the harder fight). *The wagons:* go over them, call to the men behind them, get the drivers out, or turn away. *The field:* one errand a day for three days.
There is a way through without a fight, and a beaten party wakes among the wounded and goes on. The victory never depends on the party. State: `cellar`, `side`, `wing`, `wagons`,
and a flag for each errand; the people from the cellar and the carter are met again within months. A battle holds five of the party and eight foes, so each fight is one small
part of the field.

History: the army's way and its days, the storm and the red moon, the king's Masses, the straw and the cry, the two swords, the guns, the retreat of the right wing, the Grand Master's
death, the killing at the wagons, the three days and the white cloth are in the *Cronica conflictus* (*Scriptores rerum Prussicarum*, vol. 3, pp. 434 to 439) and in Posilge's continuation
(pp. 315 to 317). That the men of Smolensk stood in three bodies, of which one was destroyed, is Dlugosz's account, taken here from modern summaries. Sources and historians disagree whether the
retreat was flight or a trick, and whether the swords were an insult; the story lets people in it disagree and settles neither. Invented: the cellar, the baker's orders for bread, the carter,
the fire for the Samogitian dead, the shepherd, and every conversation.

**The Bone Comes Home** (cards 377 to 385 of `amber-road`) shows what the end of The Amber Road did to the shore where St. Adalbert was killed. A light burns under the sea at night. The
party hears of it from a fish seller at the docks of Königsberg, or in any eastern town twenty days after it buried the bone, or sees it by coming to the shrine at night. It can begin until the end of 1421.

| What became of the bone (`bone`) | What the party finds by day |
|---|---|
| buried on the shore (1) | half the crowd digging, and only the party knows where |
| sold to the Order (2) | the finger in a silver hand in a striped tent, for a fee |
| still in a pack (`carry`) | everybody asking for what the party has with it |
| in Danzig, or lost (0) | the light all the same, and nothing to hide |

The party may show the place (or give the bone) to a poor priest who builds a chapel, or to the Amber Master, who builds a fence and uses the gallows, or help an old woman and her grandsons to
hide the bone from the beach riders. By night a bishop comes out of the sea and stops where the grass begins: he waits to be asked in. The party can say it, or bring the old woman to say it.
`end` is 1 a chapel, 2 a fence, 3 hidden, 4 said by the party, 5 said by her; a month later the shore shows it once (card 384), and Königsberg hears of it after three days (card 385, `heard`),
and only then does its opinion of the party change. A bone still carried ends The Amber Road too, with an entry of its own. While the quest is open the shrine shows its scenes, so
the old man of The Spear of St. Adalbert waits until it is over.

What the Prussians said to the bishop ("because of such men our land will give no fruit"), "What do you want, father?", the seven wounds, the eagle and the shining column are in the early lives, printed in
*Scriptores rerum Prussicarum*, vol. 1 (1861), pp. 228-232; the translations are ours. The pike with the finger is a legend of the shore. The Amber Master at Lochstedt and the Order's hold on all amber are
history; the first known chapel is of 1422 to 1424. That he was killed for entering a holy wood is a historian's guess, not in the sources. The light in our years and everyone in the story are invented.

**The Lot of the Captive** plays in the woods between Varniai and the Dubysa, from 1402 to the peace of 22 May 1404, or from June to September 1409. The landlord at Varniai tells the way; a party that rides
through that wood meets the people with their loads of birch without him. A knight of the Teutonic Order is to be burned for the gods in two days. An old man who saw it done in 1389, the captive
and the woman who cast the lots can each be heard, and what they say opens more choices:

| Choice | Needs | What follows (`fate`) |
|---|---|---|
| give the gods the armour, and not the man | the old man's story | 1; 10 fame, +2 Virtue |
| have the lots cast again | the woman's story | the lot falls on the knight, on her son or on one of the party, who may pay, fight or walk to the horse alone |
| name the guide of the raid | the knight's story, and sharp eyes | he burns (2), or the party speaks for him as well (3) |
| free the captive by night | Stealth, Riding, or a fight | 4; ten florins in Königsberg after 20 days, a raid that knows the path after 60 |
| buy him | twenty florins | 5 |
| stand and watch | nothing | 6; -2 Virtue and -25 Divine Favor for everybody, as at a witches' sabbat |

Who lets the guide burn pays the same as who watches the knight. Without the party he burns after two days (7). A knight who lives swears what he is told to (`oath`) and gives the party his ring. At Grünwald the ring opens one
more choice at the wagons (card 372 of `grunwald` leads to card 377 here): he comes down without a fight, and says what became of the oath. Without the ring he is one more knight on a wagon.

The burning of Marquard von Raschau on 28 February 1389, the traitor who gave the warning, the deep snow, the harness and the horse tied to the trees are in Posilge (*Scriptores rerum Prussicarum*, vol. 3, p. 158); the old man says it
nearly in his words, in our translation. About twenty such cases are counted in all and none after 1389, so here the village revives a dead custom, and knows it. Dietrich, the village, the lots and the guide are invented.

**The Armour of Mercurius** plays in Smolensk while the city holds out against Grand Duke Vytautas under its own prince, from 1 September 1401 to 26 June 1404 (`cityStates` `ownPrince`: another lord, dear goods, bread by
the slice). The people say that St. Mercurius walks the walls by night, for his iron shoes over the tomb are wet each morning. Who waits on the wall meets the old sexton of the cathedral in the dead man's iron. What the party does is kept in `way`:

| Choice, at midnight on the wall | What follows (`way`) |
|---|---|
| keep his secret | 1; +1 Virtue, and his bench by the stove to rest on; many graves in 1404 |
| tell the people in the morning | 2; families leave for where there is bread. The crowd turns on him: a fight for him, or -2 Virtue |
| persuade him to tell them himself (Speak Common) | 3; 10 fame, +2 Virtue. If it fails he walks once more and falls from the wall (5) |
| walk in his place | 4; Vytautas's men climb the wall, a fight or Charisma; 10 fame, two sets of tracks in the mud, and a priest who teaches the prayer of the saint, to a Latin party too |
| take the armour for Vytautas | 6; 20 florins at the castle in Vilnius while Smolensk holds out, -2 Virtue and -25 Divine Favor for everybody; Smolensk treats the party as banished until 1 July 1406 at the earliest |

When the gates are open the sexton asks whether his walking saved the city or only made it hungry. The three answers earn the same. Who comes to Smolensk later finds dry shoes and a new sexton.

`mercurius:mercurius` is the first new saint who is Orthodox. He helps with weapons, Endurance and Perception for a day. The feast is 24 November; the numbers are ours.

History: the revolt of August 1401, the siege in vain, the hunger, Prince Yury's ride to Moscow and the opening of the gates on 26 June 1404, when Vytautas punished nobody and confirmed the city's rights. Accounts differ on the number of
sieges; that Yury took the icon with him is in one account only. The legend is of 1238, but its texts are of the 16th and 17th centuries: the icon that calls the sexton, the sexton who calls Mercurius, and the dream about the weapons over the
grave are from the Life, in our words. The sexton who walks, the wet shoes and the men on the ladder are invented.

**The Song of the Swans** follows an old Lithuanian song through the war, from May 1409 to the autumn of 1410. Wild swans fly over the road; whoever asks learns of Nemunaitis, a
village just south of Alytus. What the party finds there depends on the day:

| Arrival at Nemunaitis, by day | What the party finds |
|---|---|
| from 1 May 1409 | the swans on the river, and a boy of fifteen who wants to go to war |
| 1 April to 2 June 1410 | two sisters arming their brother Jonas |
| 3 June to 8 August 1410 | the sisters waiting by the hedge of ash trees |
| from 9 August 1410 | the horse, which has come home alone |

*Before the war* the party may let him ride, take him to Grodno (as a fifth member, if there is room), talk him out of it, hide his horse, or give him better arms. The sisters cut a
sash in two and give the party one half. *On the field of Grünwald* the half sash opens one more errand (card 373 of `grunwald` leads to card 371 here): he is found alive if he was brought to
Grodno, one time in two if he was armed and rode alone, and otherwise dead. A wounded man needs a healer on the way home. *Afterwards* the horse comes home; the priests of Grodno keep a list of the
fallen, and the sash finds him on it. *At home* he is alive when the roses are red, or his sisters ask how he died, and the party may stay for the nine dark days. A brother who was held back
gets his horse again with a stranger's blood on the saddle. State: `brother` says where he is (0 to 6, in the file). If the half sash is lost, nobody can say where he lies, and the quest ends
with the horse.

The song is in A. M. Benedictsen, *Lithuania: The Awakening of a Nation* (Copenhagen, 1924); people in the scenes say its lines. It was heard in the 1890s, and names no battle. That Vytautas left Vilnius on 3 June
1410 and met others at Grodno is history; that crowds were baptized together with one name each is told of the baptism of 1387. Invented: Nemunaitis's part, Jonas and his sisters, the sash, the priest's list
and every conversation.

**Weapons of the East** has no quest. In the streets of the arms makers, by day, sellers have the weapons of the country:

| Weapon | Kind | Damage | Penetration | Price | Where |
|---|---|---|---|---|---|
| Throwing club | thrown | 8 | 2 | 1 groschen (a javelin costs the same) | Raseiniai, Varniai, Kedainiai |
| Long knife | edged | 9 | 2 | 8 groschen | Vilnius, Trakai, Kaunas, Ukmerge |
| Thrusting sword | edged | 11 | 4 | 30 groschen | the same, from 1410 |
| Russian bow | bow | 5 | 5 | 52 groschen | Polotsk, Vitebsk, Smolensk, Minsk, Pinsk, Volodymyr, Lutsk, Chernihiv, Kiev |
| Feathered mace | impact | 9 | 5 | 32 groschen | the same |
| Sabre | edged | 11 | 2 | 22 groschen | Lutsk, Lwow, Zhytomyr, Kiev, Pereiaslav |
| Prussian shield | medium shield | | | 9 groschen | Königsberg, Elbing, Wehlau, Bartenstein |

The weapons are history (the sources stand in `records/items.json`); which town sells which, the sellers, the prices and the fighting numbers are ours. They are sold by cards and
not with `"shops"`: a shop's cities go by number, and the same number is another city on the game's own map.

**The Welded Blade** begins in Vilnius, by day, with an old cutler in the streets of the arms makers. He sells the long knife and, from 1410, the thrusting
sword of Weapons of the East, before, during and after the quest; asked about the broken sword on his knees, he tells of swords that come apart at the weld, and of the way
to a forge in the marsh west of Medininkai, which is there only at night. The secret of joining iron is had for a month's work, or by watching from the
reeds; a prayer ends the forge, and the quest. The blade is then made in Vilnius (three florins, a week, Artifice; a cracked one can be tried again):
edged, one hand, damage 12, penetration 4, quality 60. The cutler can be taught or paid for his silence. Whoever worked for the smith is called on
after four months. That the first smiths to join iron were not men, and that a man learned it by serving one, is Lithuanian folklore (Velius); the rest
is ours. **No text of the story says who the smith is**, and a test keeps it so.

**The Spear of St. Adalbert** begins at the shrine of St. Adalbert, by day, with an old fisherman. The early lives of the bishop have him killed with
seven spears in 997; that one was kept in a roof is ours, and the game never says whether it is the true one. It can go to the cathedral of
Königsberg, or into the sand, or along with the party (a short spear of quality 65: damage 9, penetration 3), or be stolen, and then the fisherman's sons come after it. The Order
offers twelve florins to whoever carries it, and the Samogitians hear of the sale. While the bone of The Amber Road is with the party, the shrine shows that story's scene.
Neither weapon counts as a relic for the game's own cards, because a new item cannot carry that mark.

**By the Wayside** is not one quest: it is a small scene for every kind of place, and seven chance meetings on the road. Each is met once in a game, none is announced, and nothing
in the journal points to one. The party must walk by (within two squares), many only by day or by night, some only in one season.

| Where | Scene | Cards |
|---|---|---|
| Any village square, the last days of December | the log that is dragged out of the village | 366 |
| Six castles, by gate | the gate that opens at midnight | 367, 400, 368 |
| Castles of robbers | the marksman who never misses | 369 |
| Devil's stones | the tailor who sews there | 370 |
| Homes of beasts | the bear that wears a belt; three days later, what comes of it | 371, 372 |
| Mines | the smith by day, and by night | 373, 374 |
| Ruins, at night | the blue flame, and the man in the mound | 375, 376 |
| Springs | the shirt on the alder, and what the water guards | 377, 402 |
| Lakes, April to October | the lake that wants to move | 378, 379 |
| Shrines | the second candle | 380 |
| Hermitages, at night | the hermit who does not open | 381 |
| Holy groves and old altars, September to November | the feast with a place too many | 382 |
| Hidden lairs | the serpent at the well | 383 |
| Four monasteries | three nights for a sorcerer | 384 to 386 |
| Inns of Kaunas, Elbing, Brest and Lublin | the buyer of promises; twelve days later, a bridge | 387, 388 |
| Hill forts, at night | "Is it time?" | 393, 394, 401 |
| The road | the heavy kid; the wedding whirlwind, and 21 days later; the man in the spruce; the four sledges; the innocent devil, and 18 days later; the goat tied out for the wolves, and 9 days later | 389 to 392, 395 to 399 |

Rewards are small, and some choices cost something: a grass snake killed brings bad luck, and eyes that saw the whirlwind's guests see less for three weeks. Five of the eastern figures fight here
for the first time: the vilkolakis, the snake king, the aitvaras, the robber knight and the trappers. The pictures are the original's, by number; fourteen of them no card of the original ever
showed. Devil's stones and hidden lairs are not drawn on the map in the official program, but their scenes come up there all the same. The tales are Lithuanian folklore retold (N. Velius above all); the head
of the file says which, and what is invented.

What a story can do that is for our maps:

| In mod.json | Meaning |
|---|---|
| `world(lithuania)`, `world(home)` in an [expression](MODS.md#expressions) | the party is on that map; `home` is the game's |
| `at(lithuania:kernave)` | the party is at that town or place of that map; never on another |
| `"arrivals": [ { "at": "lithuania:kernave", "card": 366, "if": "..." } ]` | on arriving there, this card of the story is shown and not the place's own; `if` may be left out. The first that holds is taken |
| `"passages": [ { "to": "lithuania", "if": "state.passage" } ]` | no ship is offered from the game's map to that one before the `if` holds. The way home is never closed, nor the way to a map the party has been to |
| `{ "sail": "lithuania" }` in a `do` | the party takes that passage without paying at the docks, closed or not; `"home"` is the way back. Lead on to card 90, the arrival by boat |
| `"lithuania:memel"` where a place is asked for in `set`, `clear`, `cityState`, `endCityState` and `state.x(...)`, and in a state's [`in`](MODS.md#city-states) | that place of that map, wherever the party is |
| `{ "saintHelps": "old-faith:medeina" }` in a `do` | the [saint's help](MODS.md#new-saints) for the leader, without a prayer: no Divine Favor, no chance |

* A town goes by its `id` in `world.json`. A place goes by its `id` too; on the eastern map every one has one.
* A story cannot read another story's `state`. What one is to know of another goes by an item: the elders of Samogitia know the oak token of
  The Amber Road (`"requires"` it, and ask for it with `has`).
* **A story only adds.** One that overrides a card of the game, changes a record or has `places` is left out, and the log says why.
  `reputation()` and `standingBand()` do not take places of our maps.
* **It is not there in the 1992 game.** With the Original rules, or with a mod that changes cities or places, no map of ours can be reached
  and no story is played.
* **Saved games** name a story only once the party has been abroad, or holds something of it. Loaded without the `stories` folder, such a
  game goes on as one saved with a mod that is missing ([MODS.md](MODS.md#saved-games-of-a-modded-game)).
* A mod of the player's with the same id takes the story's place.

## Making a map

A map is a folder in `worlds/` with two text files. **It never holds anything of the original game.** What a town or place does is taken
from one it is *like*, out of the player's own copy, when the game lays the map out; the result is kept in memory only.

`world.json`:

| Field | Meaning |
|---|---|
| `id`, `number` | saved games name the map by them: once players have the map, neither may change. `number` is 1 to 31 |
| `map` | the terrain's file |
| `crossings` | the sea passages: `city` (an id of this map) and `homeCity` (the number of a city of the game's map; Danzig is 39) |
| `cities` | 2 to 92: `id`, `name`, `like` (the number of a city of the game), `x`, `y`, `exit` (the square outside the gate), `size`, `docks` (ids of the ports its ships sail to), `description`, `names`, `changesHands` |
| `places` | at most 322: `name`, `kind`, `x`, `y`; `id`, which a story names it by |

`names` gives a city's own names: `leader`, `ruler`, `square`, `townHall`, `fortress`, `cathedral`, `church`, `market`, `mint`, `slum`,
`barracks`, `pawnshop`, `monastery`, `inn`, `university`. The game writes "the" before several of them. One that is left out, but that the
city it is like has, is called by a plain word ("the market").

`"changesHands": true` is for a town that a story gives to another lord for a time (the condition `otherLord` of a
[city state](MODS.md#city-states)): `leader` holds it first, and `ruler` while the state is on.

The kinds of place are `castle`, `robber-castle`, `monastery`, `devils-stone`, `cave`, `mine`, `village`, `tomb`, `dragon-lair`, `spring`,
`lake`, `shrine`, `hermit-cave`, `pagan-altar` and `sabbat-site`. **A map needs at least one of each**, because the game's own quests look
for them. As in the original, a `dragon-lair` is never drawn on the map, and a `devils-stone` only once the story opens it.

Keep places apart. A step onto a village opens the first place in the game's list within four squares, not the nearest, so nothing else may stand
that close to one; around other places one square is enough. The drawing script moves crowded places to the nearest free square.

The terrain is one letter for each square, at least 24 columns by 60 rows. Odd rows stand half a square to the right, and a square
touches those above and below it at its corners: roads and rivers run from corner to corner.

| Letter | Terrain | Letter | Terrain |
|---|---|---|---|
| `~` | sea, lake | `s` `S` | light woods |
| `=` | major river (cannot be crossed) | `t` `T` | woods, deep woods |
| `-` | minor river | `w` `W` | the game's two other woods |
| `%` `m` | marsh, tidal marsh | `r` `R` `c` `C` | four kinds of rock |
| `_` | plain | `a` `A` | two kinds of high mountain |
| `g` `l` | heath, light heath | `+` | road |
| `.` `;` | fields | `f` | ford |
| `,` `:` | fields and woods | `H` `*` | bridge, city |

A map that cannot be played is left out, and the program says why on its error output.

`tools/worlds/extend_lithuania.py` draws both files of the eastern map from longitudes and latitudes, at the scale of the game's map, in about a minute
and a half. It starts from the first draft, which `draw_lithuania.py` still draws. **It draws the terrain anew**, so do not run it after painting by hand.
What each new town has is in `lithuania_towns.py`. `check_lithuania.py <game folder>` says whether each town's harbour, castle and cathedral are really there:
what a town has comes from the town it is `like`, so a cathedral in `names` alone cannot be entered.

`lithuania_ids.json` is the register of every town's and place's `id`. **An id never changes and is never used again**; a place taken out stays in it as `retired`.
The script stops when a place vanishes without that, or stands too close to a village.

### Painting a map by hand

[DARK](https://arkana-mechanika-labs.github.io/tools/dark/), a Windows editor of the original's files, can paint the terrain (tried with 0.91b3):

1. `Darklands.Host.Headless worlds-export worlds/lithuania <game folder> <new folder>` writes the map as the original's files. They hold records
   and pictures of your own copy, so keep the folder to yourself and out of this repository.
2. In DARK, set the DL Data Path to that folder, open the world map, switch to Edit Mode, paint, and save as `DARKLAND.MAP`.
3. `Darklands.Host.Headless worlds-import worlds/lithuania <new folder>/DARKLAND.MAP` writes the terrain back into `map.txt` and says how many squares
   changed. A map on which a town was painted over, or a place put under water, is refused.

Only the terrain comes back. Towns and places are moved, added and named in `world.json` (here, in the script).

## How it is built

| Part | Where |
|---|---|
| what stays and what comes along; the number a place's own values go by, one for each map (`WorldTravel.PlaceKey`) | `Darklands.Core/Worlds` |
| reading a map and laying it out as the four files the engine reads | `Darklands.Content/Worlds/WorldPack.cs`, `GameFiles.SetWorld` |
| the passage | `Docks.cs`; the top loop (`DarklandsGame.ChangeWorld`) then changes the map and goes on as after a load |
| saved games | `Darklands.Persistence/WorldSaves.cs` |
| stories | `ModFolders.ReadStories`, `ModSet.Load`, `ModArrivals.cs`, `ModPassages.cs`; which games play them: `DarklandsGame.ModsOf` |
| the party screen's small map | `WorldSmallMap.cs` |

The game counts on 92 cities and 414 places. A smaller map leaves the rest of the table empty (`Location.IsEmptySlot`), and no search finds
an empty slot. A larger one does not fit yet.

A saved game stays in the original's format and holds the map the party is on. Once the party has been abroad, a second file beside it,
`DKSAVE3.WORLDS.JSON`, names that map and holds the others. **Keep the two together:** a game saved abroad does not load without it, and
the 1992 program should not be given such a save.

The headless host takes `worlds:<folder>` and `stories:<folder>` (`worlds:worlds stories:stories` from the repository). Tests:
`tests/Darklands.Cards.Tests/WorldTests.cs`, `tests/Darklands.Battles.Tests/StoryTests.cs`.
