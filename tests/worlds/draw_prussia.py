#!/usr/bin/env python3
"""Draws the small map the tests sail to, around Königsberg: tests/worlds/prussia/map.txt and world.json (docs/WORLDS.md).

    python3 tests/worlds/draw_prussia.py

Everything here is our own: coasts, rivers and places are set down by hand from their real longitude and latitude, at the
scale of the game's map (23 columns to a degree east, 125 rows to a degree north). Nothing is read from the original game.
"""
import json
import pathlib

WEST, NORTH, WIDTH, HEIGHT = 19.0, 56.0, 92, 250
OUT = pathlib.Path(__file__).resolve().parent / "prussia"


def cell(lon, lat):
    return round((lon - WEST) * 23), round((NORTH - lat) * 125)


# ---- coasts (longitude, latitude) ------------------------------------------------------------------
LAND = [(21.05, 56.1), (21.07, 55.85), (21.09, 55.73), (21.13, 55.66), (21.22, 55.52), (21.27, 55.38), (21.19, 55.34), (21.33, 55.29),
        (21.25, 55.18), (21.22, 55.08), (21.25, 54.97), (21.08, 54.89), (20.80, 54.89), (20.57, 54.93), (20.47, 54.97), (20.15, 54.96),
        (19.93, 54.97), (19.94, 54.80), (19.89, 54.66), (19.97, 54.66), (20.02, 54.73), (20.25, 54.71), (20.42, 54.71), (20.38, 54.67),
        (20.17, 54.59), (19.95, 54.55), (19.80, 54.43), (19.64, 54.36), (19.45, 54.28), (19.25, 54.25), (18.9, 54.27), (18.9, 53.9),
        (23.2, 53.9), (23.2, 56.1)]
CURONIAN_SPIT = [(20.47, 54.97), (20.62, 55.02), (20.85, 55.17), (20.98, 55.32), (21.05, 55.50), (21.08, 55.67)]
VISTULA_SPIT = [(18.95, 54.345), (19.25, 54.36), (19.50, 54.44), (19.70, 54.54), (19.85, 54.62)]

# ---- rivers: the Pregel and the Memel cannot be waded ------------------------------------------------
BIG_RIVERS = [[(20.40, 54.70), (20.51, 54.70), (20.80, 54.69), (21.07, 54.64), (21.23, 54.625)],
              [(21.27, 55.24), (21.50, 55.18), (21.89, 55.09), (22.03, 55.045), (22.40, 55.06), (22.77, 55.08), (23.1, 55.05)]]
SMALL_RIVERS = [[(21.23, 54.625), (21.55, 54.61), (21.80, 54.63), (22.20, 54.62), (22.70, 54.45), (23.1, 54.40)],
                [(21.07, 54.64), (21.12, 54.74), (21.09, 54.87)],
                [(21.23, 54.625), (21.12, 54.52), (21.02, 54.44), (20.80, 54.27), (20.58, 54.13), (20.50, 53.95)],
                [(19.80, 54.42), (19.90, 54.32), (20.10, 54.15), (20.15, 53.95)],
                [(21.15, 55.67), (21.30, 55.72), (21.45, 55.90), (21.5, 56.05)]]

ROADS = [[(20.51, 54.71), (20.33, 54.55), (19.95, 54.42), (19.82, 54.38), (19.60, 54.24), (19.40, 54.15), (19.0, 54.08)],
         [(20.51, 54.71), (20.80, 54.71), (21.07, 54.66), (21.23, 54.64), (21.50, 54.65), (21.80, 54.65)],
         [(20.51, 54.71), (20.49, 54.88), (20.49, 54.95), (20.62, 55.02), (20.85, 55.17), (20.98, 55.32), (21.05, 55.50), (21.08, 55.66)],
         [(20.51, 54.71), (20.25, 54.75), (20.00, 54.75)],
         [(21.80, 54.65), (21.95, 54.85), (22.03, 55.03)],
         [(21.23, 54.63), (21.05, 54.43), (20.75, 54.38), (20.40, 54.40), (19.95, 54.42)],
         [(21.11, 55.70), (21.28, 55.62), (21.45, 55.45), (21.65, 55.25), (21.92, 55.12), (22.03, 55.03)]]

# ---- the towns: which town of the game each is like, by its number in the player's own copy --------------
CITIES = [
    dict(id="koenigsberg", name="Königsberg", at=(20.51, 54.71), like=39, size=6, exit=(0, -3), docks=["memel", "braunsberg", "wehlau"],
         description="a seaport of three walled towns under the Order's great castle",
         names=dict(leader="Teutonic Knights", ruler="Marshal of the Order", square="Altstädtischer Markt", townHall="Altstadt Rathaus",
                    fortress="Ordensschloss", cathedral="Dom im Kneiphof", church="St.Nikolai", market="Kneiphof Markt", slum="Lastadie",
                    pawnshop="Leihhaus", monastery="Löbenicht Kloster", inn="Bernsteinkrug")),
    dict(id="memel", name="Memel", at=(21.14, 55.71), like=40, size=3, exit=(2, 2), docks=["koenigsberg"],
         description="a small port, the Order's last town before Samogitia",
         names=dict(leader="Teutonic Knights", ruler="Komtur of Memel", square="Markt", townHall="Rathaus", fortress="Memelburg",
                    church="St.Johannis", market="Markt", monastery="Deutschherrenhaus", inn="Ankerkrug")),
    dict(id="braunsberg", name="Braunsberg", at=(19.82, 54.38), like=9, size=4, exit=(2, 2), docks=["koenigsberg"],
         description="a Hanse town of the Bishop of Ermland, near the lagoon",
         names=dict(leader="Bishop of Ermland", ruler="Hanseatic League", square="Altstadtmarkt", townHall="Rathaus", fortress="Bischofsburg",
                    church="St.Katharinen", market="Fischmarkt", inn="Storchenkrug")),
    dict(id="wehlau", name="Wehlau", at=(21.23, 54.63), like=40, size=3, exit=(2, -3), docks=["koenigsberg"],
         description="a market town where the Alle joins the Pregel",
         names=dict(leader="Teutonic Knights", ruler="Marshal of the Order", square="Markt", townHall="Rathaus", fortress="Ordenshaus",
                    church="St.Jakobi", market="Pferdemarkt", monastery="Deutschherrenhaus", inn="Rosskrug")),
]

PLACES = [
    ("castle", "Tapiau", 21.03, 54.66), ("castle", "Labiau", 21.10, 54.85), ("castle", "Balga", 19.99, 54.53),
    ("castle", "Lochstädt", 19.96, 54.72), ("castle", "Ragnit", 22.05, 55.02), ("castle", "Insterburg", 21.82, 54.66),
    ("castle", "Windenburg", 21.27, 55.33), ("castle", "Rossitten", 20.85, 55.17),
    ("robber-castle", "Wolfshorst", 20.95, 54.25), ("robber-castle", "Krähennest", 21.75, 55.45), ("robber-castle", "Bärenwinkel", 22.35, 54.85),
    ("monastery", "Heiligenbeil", 20.00, 54.37), ("monastery", "Patollen", 20.72, 54.42),
    ("devils-stone", "Teufelstein", 21.55, 54.20), ("cave", "Cave", 22.45, 54.25), ("cave", "Cave", 22.10, 55.65),
    ("mine", "Palmnicken", 19.98, 54.87), ("tomb", "Tomb", 20.35, 54.86), ("tomb", "Tomb", 21.60, 55.75),
    ("dragon-lair", "Lair", 22.55, 54.65), ("dragon-lair", "Lair", 22.50, 55.50), ("spring", "Spring", 20.25, 54.22),
    ("lake", "Lake", 22.00, 54.15), ("shrine", "St.Adalbert", 19.99, 54.77), ("shrine", "Shrine", 21.35, 54.50),
    ("hermit-cave", "Cave", 20.15, 54.90), ("pagan-altar", "Rombinus", 22.00, 55.11), ("pagan-altar", "Romove", 21.30, 54.35),
    ("sabbat-site", "Galtgarben", 20.24, 54.82), ("sabbat-site", "Hexenmoor", 21.70, 54.40),
    ("village", "Rudau", 20.53, 54.86), ("village", "Germau", 20.05, 54.83), ("village", "Schaaken", 20.68, 54.87),
    ("village", "Caymen", 20.88, 54.80), ("village", "Mühlhausen", 20.68, 54.56), ("village", "Zinten", 20.28, 54.44),
    ("village", "Frauenburg", 19.70, 54.34), ("village", "Friedland", 21.05, 54.46), ("village", "Gerdauen", 21.30, 54.37),
    ("village", "Prökuls", 21.40, 55.58), ("village", "Heydekrug", 21.52, 55.36), ("village", "Tilsit", 21.88, 55.06),
    ("village", "Norkitten", 21.52, 54.62), ("village", "Karkeln", 21.40, 55.14),
]

# the first line the docks at Danzig (number 39 of the game's cities) leave free
CROSSINGS = [dict(city="koenigsberg", homeCity=39)]


def inside(polygon, x, y):
    odd = False
    for (x1, y1), (x2, y2) in zip(polygon, polygon[1:] + polygon[:1]):
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1) + x1:
            odd = not odd
    return odd


def noise(x, y, size, salt):
    """Smooth, repeatable noise from 0 to 1."""
    def at(i, j):
        n = (i * 374761393 + j * 668265263 + salt * 982451653) & 0xFFFFFFFF
        n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
        return ((n ^ (n >> 16)) & 0xFFFF) / 0xFFFF
    u, v = x / size, y / (size * 3)
    i, j = int(u), int(v)
    u, v = u - i, v - j
    u, v = u * u * (3 - 2 * u), v * v * (3 - 2 * v)
    return (at(i, j) * (1 - u) + at(i + 1, j) * u) * (1 - v) + (at(i, j + 1) * (1 - u) + at(i + 1, j + 1) * u) * v


def pixel(x, y):
    return x * 16 + (y % 2) * 8, y * 4


def line(points):
    """The cells of a road or river: each touches the next at a corner, as the staggered rows need."""
    cells = [cell(*points[0])]
    for goal in (cell(*p) for p in points[1:]):
        x, y = cells[-1]
        while (x, y) != goal:
            gx, gy = pixel(*goal)
            if y % 2 == goal[1] % 2 and y == goal[1] and abs(x - goal[0]) == 0:
                break
            shift = y % 2
            steps = [(x - 1 + shift, y - 1), (x + shift, y - 1), (x - 1 + shift, y + 1), (x + shift, y + 1)]
            px, py = pixel(x, y)
            x, y = min(steps, key=lambda s: (max(abs(pixel(*s)[0] - gx) / 8, abs(pixel(*s)[1] - gy) / 4), abs(pixel(*s)[1] - gy)))
            cells.append((x, y))
    return cells


def main():
    grid = [["~"] * WIDTH for _ in range(HEIGHT)]
    for y in range(HEIGHT):
        for x in range(WIDTH):
            lon, lat = WEST + (x + (y % 2) / 2) / 23, NORTH - y / 125
            if not inside(LAND, lon, lat):
                continue
            wild = max(0.0, min(1.0, (lon - 20.9) / 1.2)) * 0.32 + (0.10 if lat > 55.1 else 0)
            woods, wet = noise(x, y, 5, 1) + wild, noise(x, y, 7, 2)
            delta = 21.2 < lon < 21.75 and 55.02 < lat < 55.32
            grid[y][x] = "%" if wet > 0.80 or (delta and wet > 0.35) else "T" if woods > 0.95 else "t" if woods > 0.66 else "." if wet < 0.38 else ","

    def put(cells, mark):
        for x, y in cells:
            if 0 <= x < WIDTH and 0 <= y < HEIGHT:
                grid[y][x] = mark(grid[y][x])

    for spit in (CURONIAN_SPIT, VISTULA_SPIT):
        for x, y in line(spit):
            for dx, dy in ((0, 0), (1, 0), (0, 1), (0, -1)):
                put([(x + dx, y + dy)], lambda t: "." if t == "~" else t)
    for river in SMALL_RIVERS:
        put(line(river), lambda t: t if t in "~=" else "-")
    for river in BIG_RIVERS:
        put(line(river), lambda t: t if t == "~" else "=")
    for road in ROADS:
        put(line(road), lambda t: {"=": "H", "H": "H", "-": "f", "f": "f"}.get(t, "+"))

    cities = []
    for c in CITIES:
        x, y = cell(*c["at"])
        # the game draws a town on three to five squares around its own
        for dx, dy in ((0, 0), (0, -1), (0, 1)) if y % 2 else ((0, 0), (-1, 0), (0, -1), (0, 1)):
            grid[y + dy][x + dx] = "*"
        exit_x, exit_y = x + c["exit"][0], y + c["exit"][1]
        if grid[exit_y][exit_x] in "~=":
            raise SystemExit(f"{c['name']}: the exit is in the water")
        cities.append({k: v for k, v in dict(id=c["id"], name=c["name"], like=c["like"], x=x, y=y, exit=[exit_x, exit_y], size=c["size"],
                                             docks=c["docks"], description=c["description"], names=c["names"]).items()})
    places, taken = [], {(c["x"], c["y"]) for c in cities}
    for kind, name, lon, lat in PLACES:
        x, y = cell(lon, lat)
        if grid[y][x] in "~=*H" or (x, y) in taken:
            raise SystemExit(f"{name}: column {x}, row {y} is not free land ({grid[y][x]})")
        taken.add((x, y))
        places.append(dict(name=name, kind=kind, x=x, y=y))

    world = dict(about="A small test map: Prussia around Königsberg. Made by tests/worlds/draw_prussia.py; change that, not this file.",
                 id="prussia", number=1, name="Prussia (test map)", map="map.txt", crossings=CROSSINGS)
    head = json.dumps(world, ensure_ascii=False, indent=2)[:-2]
    def rows(items):
        return ",\n".join("    " + json.dumps(i, ensure_ascii=False) for i in items)
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT / "world.json").write_text(f'{head},\n  "cities": [\n{rows(cities)}\n  ],\n  "places": [\n{rows(places)}\n  ]\n}}\n', encoding="utf-8")
    (OUT / "map.txt").write_text("\n".join("".join(r) for r in grid) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
