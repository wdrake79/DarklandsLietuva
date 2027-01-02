#!/usr/bin/env python3
"""Makes ordinary mods for the official Walpurgis (1.3.0-rc3 or later) of worlds/lithuania and stories/: the map in a mod of its own, and each story as a mod that needs it.
worlds/ and stories/ are only read.   python3 tools/official/convert.py <new output folder>      (the zips for the launcher go in its zips/; docs/OFFICIAL.md says what is changed, and why)"""
import difflib
import json
import pathlib
import re
import sys
import zipfile

ROOT = pathlib.Path(__file__).resolve().parents[2]
MOD, LAND = "lithuania", "lithuania"
MAP = f"{MOD}:{LAND}"
VERSION = "0.1.0"
ENGINE = '"engine": ">=1.3.0 <2.0.0"'
# gates that led the party into the river: how many squares east (the party comes out one row below the exit)
GATES = {"riga": 1, "goldingen": 1, "vitebsk": 1}
# on the official program a witches' hill is only there when the game's main story runs on the map, and ours has none: Satrija, where the Last Fire begins, has to be another kind
KINDS = {"satrija": ("sabbat-site", "pagan-altar")}
WATER = "~="
NOT_ALONE = re.compile(r"\bworld\(")


def plain(text):
    """The JSON without its // and /* */ comments and its last commas."""
    parts = re.findall(r'"(?:\\.|[^"\\])*"|//[^\n]*|/\*.*?\*/|[^"/]+|/', text, re.S)
    return re.sub(r",(\s*[\]}])", r"\1", "".join(p for p in parts if not p.startswith(("//", "/*"))))


def once(pattern, by, text, what):
    text, n = re.subn(pattern, by, text, count=1, flags=re.S | re.M)
    if n != 1:
        sys.exit(f"{what}: not found")
    return text


def the_map(out):
    source = ROOT / "worlds" / "lithuania"
    text = (source / "world.json").read_text(encoding="utf-8")
    land = (source / "map.txt").read_text(encoding="utf-8")
    rows = land.split("\n")
    for town, east in GATES.items():
        def moved(m):
            x, y = int(m[2]) + east, int(m[3])
            if rows[y + 1][int(m[2])] not in WATER or rows[y + 1][x] in WATER:
                sys.exit(f"{town}: the gate was not in the river, or still is: look at the map again")
            return f"{m[1]}[{x}, {y}]"
        text = once(r'("id": "%s",.*?"exit": )\[(\d+), (\d+)\]' % town, moved, text, town)
    world = json.loads(plain(text))
    for city in world["cities"]:
        x, y = city["exit"]
        if rows[y + 1][x] in WATER:
            sys.exit(f"{city['id']}: its gate opens into the water")
    for place, (was, now) in KINDS.items():
        text = once(r'"kind": "%s"(, "x": \d+, "y": \d+, "id": "%s")' % (was, place), rf'"kind": "{now}"\1', text, place)
    text = once(r'"map": "map.txt"', '"map": "terrain.txt"', text, "the map's file")
    folder = out / MOD
    (folder / "world" / LAND).mkdir(parents=True)
    (folder / "world" / LAND / "world.json").write_text(text, encoding="utf-8")
    (folder / "world" / LAND / "terrain.txt").write_text(land, encoding="utf-8")
    (folder / "mod.json").write_text(f"""// The eastern map of Darklands Lietuva. The stories told on it are mods of their own.
{{
  "spec": 1,
  "id": "{MOD}",
  "name": "Lietuva: the eastern map",
  "version": "{VERSION}",
  "description": "Prussia, Livonia, the Grand Duchy of Lithuania and the lands south to Krakow and Kiev, around 1400. A ship sails from Danzig.",
  "authors": ["Darklands Lietuva"],
  "licence": "GPL-3.0-or-later",
  {ENGINE},
  "kinds": ["world"],
  "maps": {{ "{LAND}": {{}} }}
}}
""", encoding="utf-8")
    return [c["id"] for c in world["cities"]]


def block(text, key):
    """Where the list of the mod's own top-level key stands."""
    m = re.search(r'^  "%s": \[' % key, text, re.M)
    if not m:
        return None
    return m.end(), re.compile(r"^  \]", re.M).search(text, m.end()).start() if "\n" in text[m.end():m.end() + 3] else text.index("\n", m.end())


def asks_for_the_land(line):
    """A menu line, encounter or event counts on a map only when its "if" says world(...); at(a town there) is not enough."""
    found = re.search(r'"if": "((?:\\.|[^"\\])*)"', line)
    if not found:
        return line if '"card"' not in line else sys.exit("no if: " + line)
    if NOT_ALONE.search(found[1]):
        return line
    # one that names a town of the map belongs to it; one that names none came up wherever the party was
    land = f"world({MAP})" if f"{MAP}:" in found[1] else f"(world(home) or world({MAP}))"
    return line[:found.start(1)] + f"{land} and ({found[1]})" + line[found.end(1):]


def a_story(source, out, towns):
    name = source.name
    text = (source / "mod.json").read_text(encoding="utf-8")
    kept = text
    figures_only = '"cards": [' not in text        # the mod of the battle figures has no scene, and needs no map
    # names of the land and of places there, as words of the format only
    text = re.sub(r'(?<=["(])lithuania:(?=[a-z])', f"{MAP}:", text)
    text = re.sub(r"\bworld\(lithuania\)", f"world({MAP})", text)
    text = re.sub(r'("(?:sail|to)": )"lithuania"', rf'\1"{MAP}"', text)
    # with our engine "city:20" was the town with that number on the map the party was on; in the official one it is always one of the game's own
    text = re.sub(r'("reputation": \[[^\]]*\], "at": )"city:(\d+)"', lambda m: f'{m[1]}"{MAP}:{towns[int(m[2])]}"', text)
    # an event at a square of the map
    text = re.sub(r'^(    \{ "id": "[^"]+", "at": )(\[\d+, \d+\])(.*"if": "world\(%s\))' % MAP, rf'\1{{ "world": "{MAP}", "square": \2 }}\3', text, flags=re.M)
    # with our engine whoever joined was gone at once, and the card says the words; the official one would say goodbye a second time, on a card of its own
    text = text.replace('"leaveParty": true }', '"leaveParty": true, "quietly": true }')
    # where the card goes when no ship can sail (a game with the Original rules)
    text = re.sub(r'("sail": "%s" \}(?: \])?, "next": 90)' % MAP, r'\1, "otherwise": "previous"', text)
    for key in ("attachments", "encounters", "events"):
        if where := block(text, key):
            lines = text[where[0]:where[1]].split("\n")
            text = text[:where[0]] + "\n".join(l if l.strip().startswith("//") else asks_for_the_land(l) for l in lines) + text[where[1]:]
    if figures_only:
        pass
    elif '"requires": {' in text:
        text = once(r'"requires": \{ ', f'"requires": {{ "{MOD}": ">={VERSION}", ', text, name)
    else:
        text = once(r'^(  "kinds": \[[^\]]*\],)', rf'\1\n  "requires": {{ "{MOD}": ">={VERSION}" }},', text, name)
    json.loads(plain(text))
    folder = out / name
    folder.mkdir()
    (folder / "mod.json").write_text(text, encoding="utf-8")
    for file in sorted(source.rglob("*")):
        if file.is_file() and file.name != "mod.json":
            to = folder / file.relative_to(source)
            to.parent.mkdir(parents=True, exist_ok=True)
            to.write_bytes(file.read_bytes())
    return sum(d.startswith("+ ") for d in difflib.ndiff(kept.split("\n"), text.split("\n")))


def packed(folder, zips):
    """The mod as the zip the launcher takes: <id>-<version>.zip, with the one folder <id>/ in it."""
    version = json.loads(plain((folder / "mod.json").read_text(encoding="utf-8")))["version"]
    with zipfile.ZipFile(zips / f"{folder.name}-{version}.zip", "w", zipfile.ZIP_DEFLATED) as z:
        for file in sorted(f for f in folder.rglob("*") if f.is_file()):
            z.writestr(zipfile.ZipInfo(f"{folder.name}/{file.relative_to(folder).as_posix()}", (2027, 1, 1, 0, 0, 0)), file.read_bytes(), zipfile.ZIP_DEFLATED)


def main():
    out = pathlib.Path(sys.argv[1]).resolve()
    (out / "zips").mkdir(parents=True)
    towns = the_map(out)
    print(f"{MOD}: {len(towns)} towns, gates moved: {', '.join(GATES)}")
    for source in sorted((ROOT / "stories").iterdir()):
        print(f"{source.name}: {a_story(source, out, towns)} lines changed")
    for folder in sorted(f for f in out.iterdir() if f.name != "zips"):
        packed(folder, out / "zips")


main()
