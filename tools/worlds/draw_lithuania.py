#!/usr/bin/env python3
"""Draws the first draft of the eastern map, from Elbing and Königsberg to Vilnius: worlds/lithuania (docs/WORLDS.md).

    python3 tools/worlds/draw_lithuania.py            both files
    python3 tools/worlds/draw_lithuania.py --places   world.json alone: map.txt, once touched up by hand, is kept

Coast, lakes and the great rivers are Natural Earth's (lithuania_geography.json, public domain); towns and places stand at their
real longitude and latitude, at the scale of the game's map (23 columns to a degree east, 125 rows to a degree north). Woods,
marshes and fields are our own guess at the land around 1400. Nothing is read from the original game.
"""
import heapq
import json
import math
import pathlib
import sys

WEST, NORTH, WIDTH, HEIGHT = 19.15, 56.2, 166, 344
HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parents[1] / "worlds" / "lithuania"
GEOGRAPHY = json.loads((HERE / "lithuania_geography.json").read_text(encoding="utf-8"))


def cell(lon, lat):
    return round((lon - WEST) * 23), round((NORTH - lat) * 125)


# a river cannot be crossed but on a bridge from its mouth to here
GREAT = {"Neman": -180, "Usha": 53.0, "Neris": 25.4, "Pissa": 21.3}
# rivers Natural Earth leaves out at this scale
STREAMS = [[(22.48, 55.72), (22.35, 55.50), (22.28, 55.25), (22.12, 55.08)],                 # Jura
           [(22.95, 55.85), (23.05, 55.60), (23.20, 55.40), (23.45, 55.26), (23.42, 55.07)],  # Dubysa
           [(21.85, 56.00), (21.62, 55.82), (21.45, 55.62), (21.38, 55.42)],                 # Minija
           [(20.15, 53.78), (20.07, 54.02), (20.13, 54.22), (19.88, 54.36), (19.75, 54.42)],  # Passarge
           [(22.30, 54.31), (22.01, 54.41), (21.80, 54.62)]]                                 # Angerapp

ORDER, LEAGUE, BISHOP, DUKE, POLAND = "Teutonic Knights", "Prussian League", "Bishop of Ermland", "Grand Duke Vytautas", "King of Poland"
# id, name, longitude, latitude, the town of the game it is like (its number in the player's own copy), size, docks, whose it is, who
# would have it after an uprising, description, the town's own names
CITIES = [
    ("koenigsberg", "Königsberg", 20.51, 54.71, 39, 6, ["elbing", "memel", "kaunas"], ORDER, LEAGUE,
     "a seaport of three walled towns under the Order's great castle",
     dict(square="Altstädtischer Markt", townHall="Altstadt Rathaus", fortress="Ordensschloss", cathedral="Dom im Kneiphof", church="St.Nikolai",
          market="Kneiphof Markt", slum="Lastadie", pawnshop="Leihhaus", monastery="Löbenicht Kloster", inn="Bernsteinkrug")),
    ("memel", "Memel", 21.15, 55.71, 40, 3, ["koenigsberg", "kaunas"], ORDER, DUKE, "a small port, the Order's last town before Samogitia",
     dict(square="Markt", townHall="Rathaus", fortress="Memelburg", church="St.Johannis", market="Markt", monastery="Deutschherrenhaus", inn="Ankerkrug")),
    ("elbing", "Elbing", 19.41, 54.155, 46, 5, ["braunsberg", "koenigsberg"], ORDER, LEAGUE, "an old Hanse port behind the lagoon",
     dict(square="Alter Markt", townHall="Rathaus", fortress="Ordensburg", church="St.Nikolai", market="Fischmarkt", monastery="Dominikanerkloster",
          inn="Hansekrug")),
    ("braunsberg", "Braunsberg", 19.83, 54.38, 9, 4, ["elbing", "koenigsberg"], BISHOP, LEAGUE, "a Hanse town of the Bishop of Ermland, near the lagoon",
     dict(square="Altstadtmarkt", townHall="Rathaus", fortress="Bischofsburg", church="St.Katharinen", market="Fischmarkt",
          monastery="Franziskanerkloster", slum="Neustadt", inn="Storchenkrug")),
    ("wehlau", "Wehlau", 21.23, 54.63, 40, 3, ["koenigsberg"], ORDER, LEAGUE, "a market town where the Alle joins the Pregel",
     dict(square="Markt", townHall="Rathaus", fortress="Ordenshaus", church="St.Jakobi", market="Pferdemarkt", monastery="Franziskanerkloster",
          inn="Rosskrug")),
    ("heilsberg", "Heilsberg", 20.58, 54.13, 47, 4, [], BISHOP, LEAGUE, "the hill town where the Bishop of Ermland keeps his court",
     dict(square="Markt", townHall="Rathaus", fortress="Bischofsschloss", cathedral="Schlosskapelle", church="St.Peter und Paul", market="Markt",
          inn="Mitrakrug")),
    ("bartenstein", "Bartenstein", 20.81, 54.25, 45, 3, [], ORDER, LEAGUE, "a walled town of weavers on the Alle",
     dict(square="Markt", townHall="Rathaus", fortress="Ordensburg", church="St.Johannis", market="Markt", inn="Weberkrug")),
    ("rastenburg", "Rastenburg", 21.38, 54.08, 45, 3, [], ORDER, LEAGUE, "the last walled town before the Great Wilderness",
     dict(square="Markt", townHall="Rathaus", fortress="Ordensburg", church="St.Georg", market="Markt", inn="Bärenkrug")),
    ("allenstein", "Allenstein", 20.48, 53.78, 17, 3, [], "Chapter of Ermland", ORDER, "a young town of the canons of Ermland, deep in the woods",
     dict(square="Markt", townHall="Rathaus", church="St.Jakobi", market="Fischmarkt", inn="Waldkrug")),
    ("vilnius", "Vilnius", 25.28, 54.685, 81, 7, ["kaunas"], DUKE, POLAND, "the Grand Duke's seat, where Catholic, Orthodox and pagan live side by side",
     dict(square="Market Square", townHall="Town Hall", fortress="Upper Castle", cathedral="St.Stanislaus", church="St.Nicholas", market="German Street",
          slum="Potters' Quarter", pawnshop="Pawnshop", monastery="Franciscan Friary", inn="Iron Wolf")),
    ("trakai", "Trakai", 24.93, 54.64, 75, 4, [], DUKE, POLAND, "a town among lakes, with the Grand Duke's castle on an island",
     dict(square="Market Square", townHall="Town Hall", fortress="Island Castle", church="Church of the Visitation", market="Market",
          monastery="Benedictine Abbey", slum="Fishermen's Huts", inn="Three Lakes")),
    ("kaunas", "Kaunas", 23.89, 54.90, 48, 5, ["memel", "koenigsberg", "vilnius", "grodno"], DUKE, ORDER, "a river port below the castle where the Neris meets the Nemunas",
     dict(square="Market Square", townHall="Town Hall", fortress="Ducal Castle", church="St.Nicholas", market="River Market", slum="Raftsmen's Huts",
          pawnshop="Pawnshop", monastery="Franciscan Friary", inn="Raftsman")),
    ("grodno", "Grodno", 23.83, 53.68, 73, 5, ["kaunas"], DUKE, POLAND, "a Ruthenian town around a stone castle high above the Nemunas",
     dict(square="Market Square", townHall="Town Hall", fortress="Old Castle", church="St.Boris and St.Gleb", market="Market", monastery="Orthodox Monastery",
          slum="Tanners' Quarter", inn="Bison")),
    ("merkine", "Merkine", 24.18, 54.16, 79, 3, ["kaunas", "grodno"], DUKE, POLAND, "a hunting seat of the Grand Dukes on a hill between two rivers",
     dict(square="Market Square", fortress="Ducal Castle", church="Parish Church", market="Market", inn="Hunting Horn")),
    ("lida", "Lida", 25.30, 53.885, 75, 3, [], DUKE, POLAND, "a small town by a square castle of brick and field stone",
     dict(square="Market Square", townHall="Elders' House", fortress="Brick Castle", church="Holy Cross", market="Market", monastery="Franciscan Friary",
          inn="Crossed Keys")),
    ("navahrudak", "Navahrudak", 25.83, 53.595, 14, 4, [], DUKE, POLAND, "an old Ruthenian town on a high hill",
     dict(square="Market Square", townHall="Elders' House", fortress="Hill Castle", cathedral="St.Boris and St.Gleb", church="Church on the Hill",
          market="Market", monastery="Orthodox Monastery", inn="Red Boar")),
    ("asmena", "Asmena", 25.94, 54.42, 75, 3, [], DUKE, POLAND, "a trading town on the road from Vilnius to Ruthenia",
     dict(square="Market Square", townHall="Elders' House", fortress="Ducal Manor", church="Parish Church", market="Market", inn="Wayfarer")),
    ("ukmerge", "Ukmerge", 24.76, 55.25, 75, 3, [], DUKE, ORDER, "a town below a castle mound on the river Sventoji",
     dict(square="Market Square", townHall="Elders' House", fortress="Castle Mound", church="St.Peter and St.Paul", market="Market", inn="Linden")),
    ("kedainiai", "Kedainiai", 23.97, 55.29, 17, 3, [], DUKE, ORDER, "a market village grown into a town on the Nevezis",
     dict(square="Market Square", townHall="Elders' House", church="St.George", market="Market", inn="Honey Pot")),
    ("raseiniai", "Raseiniai", 23.12, 55.38, 75, 3, [], "Elder of Samogitia", ORDER, "the meeting place of the free men of Samogitia",
     dict(square="Meeting Ground", townHall="Elders' House", fortress="Elder's Stockade", church="New Church", market="Market", inn="Horse and Saddle")),
    ("varniai", "Varniai", 22.37, 55.74, 20, 3, [], "Elder of Samogitia", ORDER, "a lakeside town where the old gods are not yet forgotten",
     dict(square="Market Square", townHall="Elders' House", fortress="Elder's Stockade", cathedral="New Church", church="Chapel", market="Market",
          inn="Grass Snake")),
]

PLACES = {
    "castle": [("Tapiau", 21.05, 54.655), ("Labiau", 21.11, 54.86), ("Balga", 19.99, 54.545), ("Brandenburg", 20.26, 54.60), ("Lochstädt", 19.96, 54.72),
               ("Rossitten", 20.85, 55.155), ("Windenburg", 21.24, 55.335), ("Tilsit", 21.89, 55.07), ("Ragnit", 22.04, 55.03), ("Insterburg", 21.80, 54.655),
               ("Georgenburg", 22.74, 55.10), ("Gerdauen", 21.31, 54.36), ("Angerburg", 21.76, 54.23), ("Lötzen", 21.76, 54.045), ("Rhein", 21.53, 53.95),
               ("Lyck", 22.36, 53.82), ("Johannisburg", 21.80, 53.61), ("Seehesten", 21.27, 53.90), ("Ortelsburg", 20.99, 53.565), ("Osterode", 19.99, 53.70),
               ("Preussisch Holland", 19.68, 54.065), ("Preussisch Eylau", 20.64, 54.39), ("Fischhausen", 20.03, 54.75), ("Deutsch Eylau", 19.60, 53.58),
               ("Veliuona", 23.28, 55.09), ("Medininkai", 25.65, 54.54), ("Kreva", 26.20, 54.31), ("Punia", 24.10, 54.51), ("Alytus", 24.05, 54.40),
               ("Liskiava", 24.06, 54.085), ("Dubingiai", 25.44, 55.06), ("Seredzius", 23.42, 55.09), ("Utena", 25.60, 55.50), ("Uzpaliai", 25.58, 55.65),
               ("Upyte", 24.24, 55.65), ("Medvegalis", 22.40, 55.63), ("Kraziai", 22.69, 55.60)],
    "robber-castle": [("Wolfshorst", 20.20, 54.00), ("Krähennest", 21.70, 55.50), ("Bärenwinkel", 22.45, 54.70), ("Eulenstein", 20.90, 53.70),
                      ("Raven's Rest", 23.60, 55.62), ("Boar's Tusk", 24.70, 54.40), ("Black Stockade", 25.15, 54.15), ("Lynx Hill", 25.00, 55.75)],
    "monastery": [("Patollen", 20.72, 54.44), ("Heiligenbeil", 19.96, 54.47), ("Rössel", 21.15, 54.05), ("Wartenburg", 20.69, 53.83), ("Asveja", 25.75, 55.02),
                  ("Laurishava", 25.95, 53.75)],
    "devils-stone": [("Teufelstein", 21.55, 54.35), ("Puntukas", 25.06, 55.48), ("Devil's Stone", 22.70, 55.90)],
    "cave": [("Cave", 22.45, 54.30), ("Cave", 25.45, 54.80), ("Cave", 23.70, 54.30)],
    "mine": [("Palmnicken", 19.97, 54.87), ("Varena", 24.55, 54.24), ("Iron Marsh", 25.90, 54.00)],
    "tomb": [("Tomb", 20.36, 54.86), ("Tomb", 21.70, 55.75), ("Tomb", 24.40, 55.00), ("Tomb", 23.10, 54.45), ("Tomb", 25.60, 55.30)],
    "dragon-lair": [("Lair", 22.75, 54.60), ("Lair", 22.55, 55.35), ("Lair", 25.75, 55.35), ("Lair", 24.80, 53.95)],
    "spring": [("Spring", 20.25, 54.20), ("Spring", 23.65, 55.45), ("Spring", 25.00, 54.45)],
    "lake": [("Lake Mauer", 21.58, 54.10), ("Lake Vistytis", 22.68, 54.42), ("Lake Plateliai", 21.88, 56.04), ("Lake Dusia", 23.62, 54.30)],
    "shrine": [("St.Adalbert", 19.99, 54.79), ("Holy Linden", 21.22, 54.03), ("Shrine", 21.35, 54.50), ("Shrine", 24.55, 54.80), ("Shrine", 25.60, 54.05)],
    "hermit-cave": [("Hermitage", 20.13, 54.91), ("Hermitage", 24.90, 55.05), ("Hermitage", 21.95, 53.98)],
    "pagan-altar": [("Rombinus", 21.98, 55.105), ("Romowe", 21.05, 54.42), ("Birute's Hill", 21.10, 55.92), ("Romuva", 23.72, 54.97), ("Kernave", 24.85, 54.89),
                    ("Sacred Grove", 23.45, 55.80)],
    "sabbat-site": [("Galtgarben", 20.24, 54.82), ("Satrija", 22.57, 55.86), ("Hexenmoor", 21.55, 54.22), ("Bald Hill", 25.80, 54.75)],
    "village": [("Rudau", 20.53, 54.86), ("Germau", 20.05, 54.83), ("Schaaken", 20.68, 54.88), ("Frauenburg", 19.70, 54.345), ("Tolkemit", 19.55, 54.31),
                ("Friedland", 21.02, 54.45), ("Zinten", 20.28, 54.45), ("Creuzburg", 20.48, 54.50), ("Mehlsack", 20.13, 54.25), ("Wormditt", 20.14, 54.11),
                ("Guttstadt", 20.40, 53.99), ("Bischofsburg", 20.96, 53.86), ("Sensburg", 21.31, 53.855), ("Mohrungen", 19.93, 53.92), ("Saalfeld", 19.63, 53.85),
                ("Heydekrug", 21.52, 55.35), ("Prökuls", 21.40, 55.56), ("Norkitten", 21.52, 54.60), ("Gumbinnen", 22.20, 54.58), ("Goldap", 22.32, 54.32),
                ("Palanga", 21.10, 55.89), ("Kretinga", 21.26, 55.87), ("Telsiai", 22.25, 55.98), ("Luoke", 22.52, 55.89), ("Siauliai", 23.32, 55.93),
                ("Taurage", 22.33, 55.25), ("Kaltinenai", 22.45, 55.56), ("Ariogala", 23.49, 55.27), ("Betygala", 23.36, 55.37), ("Vilkija", 23.59, 55.07),
                ("Seta", 24.25, 55.28), ("Krekenava", 24.10, 55.55), ("Panevezys", 24.37, 55.73), ("Rokiskis", 25.58, 55.96), ("Anyksciai", 25.11, 55.525),
                ("Moletai", 25.42, 55.23), ("Maisiagala", 25.06, 54.87), ("Nemencine", 25.50, 54.85), ("Svencionys", 26.12, 55.13), ("Birstonas", 24.05, 54.61),
                ("Eisiskes", 25.00, 54.17), ("Halsany", 26.01, 54.26), ("Iwye", 25.78, 53.93), ("Skidel", 24.25, 53.59), ("Seirijai", 23.82, 54.23),
                ("Augustow", 22.95, 53.86), ("Aukstadvaris", 24.53, 54.58), ("Salcininkai", 25.39, 54.31)],
}

# from town to town and place to place: each road seeks its own way over the land between
ROADS = [["elbing", "Tolkemit", "Frauenburg", "braunsberg", "Heiligenbeil", "Brandenburg", "koenigsberg"], ["koenigsberg", "Tapiau", "wehlau", "Norkitten", "Insterburg"],
         ["elbing", "Preussisch Holland", "Wormditt", "heilsberg", "bartenstein", "rastenburg", "Lötzen", "Lyck"], ["braunsberg", "Mehlsack", "heilsberg"],
         ["heilsberg", "Guttstadt", "allenstein", "Osterode", "Mohrungen", "Preussisch Holland"], ["allenstein", "Ortelsburg", "Johannisburg"],
         ["koenigsberg", "Creuzburg", "Preussisch Eylau", "bartenstein"], ["wehlau", "Friedland", "bartenstein"], ["koenigsberg", "Fischhausen", "Lochstädt"],
         ["koenigsberg", "Rudau", "Rossitten", "memel"], ["Insterburg", "Ragnit", "Tilsit", "Heydekrug", "Prökuls", "memel"],
         ["Ragnit", "Georgenburg", "Veliuona", "Seredzius", "Vilkija", "kaunas"], ["memel", "Kretinga", "varniai", "Kraziai", "raseiniai", "Ariogala", "kaunas"],
         ["varniai", "Telsiai", "Luoke", "Siauliai", "kedainiai"], ["raseiniai", "kedainiai", "ukmerge", "Moletai"], ["kedainiai", "kaunas"],
         ["kaunas", "Birstonas", "Punia", "Alytus", "merkine", "grodno"], ["kaunas", "trakai", "vilnius"], ["trakai", "Aukstadvaris", "Alytus"],
         ["ukmerge", "Maisiagala", "vilnius"], ["ukmerge", "Anyksciai", "Utena", "Svencionys", "vilnius"], ["vilnius", "Medininkai", "asmena", "Kreva"],
         ["vilnius", "Salcininkai", "lida", "navahrudak"], ["merkine", "Varena", "Eisiskes", "lida"], ["grodno", "Skidel", "lida"], ["kedainiai", "Krekenava", "Panevezys"]]

# longitude, latitude, reach in degrees, how much more wood, how much more marsh
LAND = [(22.55, 54.35, 1.0, .50, .06), (22.7, 53.7, .9, .45, .12), (23.4, 54.1, .6, .35, .02), (22.3, 54.95, .5, .30, .05), (22.0, 55.5, .6, .18, .10),
        (24.5, 54.15, .55, .42, .02), (21.6, 53.7, .5, .30, .05), (21.45, 55.18, .3, .05, .40), (24.9, 53.6, .5, .15, .15), (23.0, 55.75, .5, .10, .12),
        (26.0, 55.4, .7, .22, .06), (25.0, 55.9, .7, .12, .12), (20.9, 54.35, .9, -.18, -.05), (20.2, 54.8, .6, -.10, 0), (19.5, 54.1, .6, -.25, .10),
        (23.9, 55.45, .6, -.25, 0), (25.3, 54.7, .45, -.05, 0), (24.0, 54.9, .35, -.05, 0), (25.7, 53.8, .6, -.08, 0)]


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


def around(x, y):
    """The four squares a square touches: the rows are staggered."""
    s = y % 2
    return [(x - 1 + s, y - 1), (x + s, y - 1), (x - 1 + s, y + 1), (x + s, y + 1)]


def on_map(x, y):
    return 0 <= x < WIDTH and 0 <= y < HEIGHT


def pixel(x, y):
    return x * 16 + (y % 2) * 8, y * 4


def line(points):
    """The squares of a river: each touches the next at a corner."""
    cells = [cell(*points[0])]
    for goal in (cell(*p) for p in points[1:]):
        gx, gy = pixel(*goal)
        while cells[-1] != goal:
            px, py = min((pixel(*c) + (c,) for c in around(*cells[-1])),
                         key=lambda p: (max(abs(p[0] - gx) / 8, abs(p[1] - gy) / 4), abs(p[1] - gy)))[2]
            cells.append((px, py))
    return cells


def way(grid, start, goal):
    """The easiest way over land from one square to another."""
    cost = {"~": None, "=": 14, "-": 5, "%": 4, "m": 6, "T": 2.6, "t": 1.9, "s": 1.6, "+": .55, "H": .55, "f": .55, "*": None}
    best, queue, came = {start: 0}, [(0, start)], {}
    while queue:
        spent, at = heapq.heappop(queue)
        if at == goal:
            break
        if spent > best[at]:
            continue
        for x, y in around(*at):
            if not on_map(x, y):
                continue
            step = 1 if (x, y) == goal else cost.get(grid[y][x], 1.3)
            if step is None:
                continue
            total = spent + step * (.8 + .5 * noise(x, y, 4, 9))
            if total < best.get((x, y), math.inf):
                best[x, y], came[x, y] = total, at
                heapq.heappush(queue, (total, (x, y)))
    else:
        raise SystemExit(f"no way over land from {start} to {goal}")
    path = [goal]
    while path[-1] != start:
        path.append(came[path[-1]])
    return path


def draw(cities, spots):
    grid = [["~"] * WIDTH for _ in range(HEIGHT)]
    settled = [cell(c[2], c[3]) + (10,) for c in CITIES] + [cell(lon, lat) + (5,) for _, lon, lat in PLACES["village"]]
    for y in range(HEIGHT):
        for x in range(WIDTH):
            lon, lat = WEST + (x + (y % 2) / 2) / 23, NORTH - y / 125
            if not any(inside(p, lon, lat) for p in GEOGRAPHY["land"]) or any(inside(p, lon, lat) for p in GEOGRAPHY["lakes"]):
                continue
            wood, wet = noise(x, y, 6, 1) * .62 + noise(x + 40, y, 2.3, 3) * .38, noise(x, y, 5, 2) * .5 + noise(x, y, 2.1, 4) * .5
            for at_lon, at_lat, reach, more_wood, more_wet in LAND:
                near = math.exp(-(((lon - at_lon) * .58) ** 2 + (lat - at_lat) ** 2) / (reach * .62) ** 2)
                wood, wet = wood + more_wood * near, wet + more_wet * near
            field = max((1 - math.hypot(x - sx, (y - sy) / 4) / r for sx, sy, r in settled), default=0)
            if field > 0:
                wood, wet = wood - .45 * field, wet - .2 * field
            sandy = math.hypot((lon - 24.5) * .58, lat - 54.15) < .3
            kind = noise(x, y, 3, 5)
            grid[y][x] = ("%" if wet > .70 else "T" if wood > .90 else "t" if wood > .62 else "s" if wood > .56
                          else "g" if sandy else "." if field > .45 or kind > .72 else ":" if kind < .2 else ",")
    # tidal marsh where the great river meets the lagoon
    for y in range(HEIGHT):
        for x in range(WIDTH):
            if grid[y][x] == "%" and 21.2 < WEST + x / 23 < 21.7 and 55.0 < NORTH - y / 125 < 55.4 and noise(x, y, 2, 6) > .45:
                grid[y][x] = "m"

    def flow(points, mark):
        for x, y in line(points):
            if on_map(x, y) and grid[y][x] not in ("~", "="):
                grid[y][x] = mark
    for river in GEOGRAPHY["rivers"] + [dict(name="", at=s) for s in STREAMS]:
        at, limit = [tuple(p) for p in river["at"]], GREAT.get(river["name"])
        flow(at, "-")
        if river["name"] in ("Neris", "Pissa"):
            # wide from its mouth up to a longitude
            wide = [p for p in at if p[0] <= limit]
        elif river["name"] in ("Neman", "Usha"):
            wide = [p for p in at if p[0] < 24.9]
        else:
            continue
        flow(wide, "=")

    for c in cities:
        x, y = c["x"], c["y"]
        # the game draws a town on four squares around its own
        for sx, sy in [(x, y)] + ([(x, y - 1), (x, y + 1)] if y % 2 else [(x - 1, y), (x, y - 1), (x, y + 1)]):
            grid[sy][sx] = "*"
    for name, (x, y) in spots.items():
        # at this scale a place by the water may fall into it: it stands on the nearest dry square
        x, y = min(((a, b) for a in range(x - 3, x + 4) for b in range(y - 6, y + 7) if on_map(a, b) and grid[b][a] not in "~=*"
                    and (a, b) not in [s for n, s in spots.items() if n != name]), key=lambda s: math.hypot(s[0] - x, (s[1] - y) / 4))
        spots[name] = (x, y)
        if grid[y][x] in "%m-":
            grid[y][x] = ","
    exits = {}
    for c in cities:
        ring = sorted(((abs(dx) * 2 + abs(dy) / 2, c["x"] + dx, c["y"] + dy) for dx in range(-3, 4) for dy in range(-5, 6)))
        x, y = next((x, y) for far, x, y in ring if far >= 1.5 and grid[y][x] not in "~=*-" and (x, y) not in spots.values()
                    and sum(grid[b][a] not in "~=*" for a, b in around(x, y)) >= 3)
        exits[c["id"]] = (x, y)
        c["exit"] = [x, y]
    for road in ROADS:
        stops = [exits.get(s) or spots[s] for s in road]
        for start, goal in zip(stops, stops[1:]):
            for x, y in way(grid, start, goal):
                grid[y][x] = {"=": "H", "H": "H", "-": "f", "f": "f"}.get(grid[y][x], "+")
    (OUT / "map.txt").write_text("\n".join("".join(r) for r in grid) + "\n", encoding="utf-8")
    return exits


def main():
    cities = []
    for id_, name, lon, lat, like, size, docks, leader, ruler, description, names in CITIES:
        x, y = cell(lon, lat)
        cities.append(dict(id=id_, name=name, like=like, x=x, y=y, exit=None, size=size, docks=docks, description=description,
                           names=dict(leader=leader, ruler=ruler, **names)))
    places, spots, taken = [], {}, {(c["x"], c["y"]): c["name"] for c in cities}
    for kind, group in PLACES.items():
        for name, lon, lat in group:
            x, y = cell(lon, lat)
            near = next((n for (a, b), n in taken.items() if abs(a - x) <= 1 and abs(b - y) <= 3), None)
            if near:
                print(f"{name} stands beside {near}")
            taken[x, y] = name
            key = name if name not in spots else f"{name} {x}"
            spots[key] = (x, y)
            places.append((kind, name, key))
    OUT.mkdir(parents=True, exist_ok=True)
    if "--places" in sys.argv:
        old = json.loads((OUT / "world.json").read_text(encoding="utf-8"))
        exits = {c["id"]: c["exit"] for c in old["cities"]}
        spots = {k: next(((o["x"], o["y"]) for o in old["places"] if o["name"] == n and o["kind"] == kind and abs(o["x"] - spots[k][0]) < 4
                          and abs(o["y"] - spots[k][1]) < 7), spots[k]) for kind, n, k in places}
        for c in cities:
            c["exit"] = exits[c["id"]]
    else:
        draw(cities, spots)
    places = [dict(name=name, kind=kind, x=spots[key][0], y=spots[key][1]) for kind, name, key in places]

    world = dict(about="Prussia, Samogitia and Lithuania around 1400: a first draft. Made by tools/worlds/draw_lithuania.py; the terrain may be touched up by hand (docs/WORLDS.md).",
                 id="lithuania", number=2, name="Prussia and Lithuania", map="map.txt", crossings=[dict(city="koenigsberg", homeCity=39)])
    head = json.dumps(world, ensure_ascii=False, indent=2)[:-2]

    def rows(items):
        return ",\n".join("    " + json.dumps(i, ensure_ascii=False) for i in items)
    (OUT / "world.json").write_text(f'{head},\n  "cities": [\n{rows(cities)}\n  ],\n  "places": [\n{rows(places)}\n  ]\n}}\n', encoding="utf-8")


if __name__ == "__main__":
    main()
