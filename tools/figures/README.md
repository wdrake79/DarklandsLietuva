# The battle figures of the east

`east.py` draws every picture in `stories/eastern-figures/figures/` (wisent and aitvaras: `figures.py`, which also holds the renderer). Each figure is a small model of coloured balls,
posed for every frame and seen from eight sides. Nothing is read or copied from the original game's pictures.

```
python3 tools/figures/east.py    tools/figures/geo.txt stories/eastern-figures/figures tools/figures/colours.txt [names]
python3 tools/figures/figures.py tools/figures/geo.txt stories/eastern-figures/figures tools/figures/colours.txt [names]
```

Needs Python 3 with numpy and Pillow; all figures take about a minute, one takes seconds. A line with `cut` says how many dots of a frame did not fit into its box: under 45, in
the falling frames only, nothing is seen of it.

* `geo.txt`: the size of each sheet, its number of frames and where the feet stand, as the engine asks for them ([FIGURES.md](../../docs/modding/FIGURES.md)).
* `colours.txt`: the battle colours that never change, by number.

**To keep the scale:** a man is 27 or 28 dots tall, his head 3 wide, his shoulders 7 to 9 with the arms, and his legs show about 10 dots below the coat.

**A new dress** is one line in `PEOPLE`: the body it goes on (`E03` and so on), its weapons, and the clothes. Then a line in `stories/eastern-figures/records/enemies.json` names
the foe and its `base`. Strength, armour and weapons come from the base. The bases that share a body and fight alike: 0, 1, 2, 78, 79 (E00); 7 to 14 (E03); 15 to 21 (E04);
26, 27 (E07); 29 to 32, 77 (E09); 33 to 35, 69, 74, 75, 80 (E10); 36 to 38, 72 (E11); 41, 70 (E17).
