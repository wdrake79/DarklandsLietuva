"""Draws the eastern map in full, 327 by 931 squares: the first draft of draw_lithuania.py (its top left, 307 by 676), grown south to Krakow, Lwow and Kiev.

    python3 tools/worlds/extend_lithuania.py

Writes worlds/lithuania/map.txt and world.json, and keeps lithuania_ids.json, the register of every town's and place's fixed id. A second run changes nothing.
lithuania_geography_south.json: coast, lakes and rivers from Natural Earth (public domain). docs/WORLDS.md, "Making a map"."""
import sys, json, pathlib, math, subprocess, tempfile
here = pathlib.Path(__file__).resolve().parent; repo = here.parents[1]; sys.dont_write_bytecode = True; sys.path.insert(0, str(here))
import draw_lithuania as m, lithuania_ids as ids, lithuania_towns as towns_
WORLD = repo / 'worlds' / 'lithuania'
# the first draft, drawn anew in a folder of its own: the ground this map grows from
with tempfile.TemporaryDirectory() as draft:
    subprocess.run([sys.executable, '-B', '-c', 'import pathlib, sys; sys.path.insert(0, sys.argv[1]); import draw_lithuania as m; m.OUT = pathlib.Path(sys.argv[2]); m.main()', str(here), draft],
                   check=True, stdout=subprocess.DEVNULL)
    old_w = json.loads((pathlib.Path(draft) / 'world.json').read_text(encoding='utf-8')); old_rows = (pathlib.Path(draft) / 'map.txt').read_text().split()
FIRST = json.loads(json.dumps(old_w['places']))
# Gumbinnen (first recorded 1580) and Goldap (about 1570) come out, Darsuniskis castle goes in
# Augustow (founded after 1500) out, Nemunaitis (castle 1384, manor and parish 1387) in; Perun's Oak moves to the land of the bishop of Przemysl
# (charter of Prince Lev, 1302; the spot is a guess), and Veles' Stone gives way to the Devil's Stone of Tauralaukis by Memel. A moved holy place is a new place with a new id.
SWAPS = {'Gumbinnen': 'Darsuniskis', 'Goldap': 'Kamin-Koshyrskyi', 'Augustow': 'Nemunaitis', "Perun's Oak": "Perun's Oak", "Veles' Stone": 'Tauralaukis Stone'}
# crowded Prussia gives places to the south and the northeast. Here by number, as some have no name of their own
SWAPS_10 = {85: 'Barwald', 88: "Serpent's Wall", 193: 'Vyshhorod', 165: 'Stradch', 127: "Wanda's Mound", 146: 'Source of the Dvina', 173: 'Wachock', 4: 'Lubaczow', 17: 'Velikiye Luki', 212: 'Opochka', 210: 'Voronich',
            211: 'Heiligen Aa', 200: 'Olyka', 201: 'Busk', 205: 'Lukow', 206: 'Szczebrzeszyn', 208: 'Sosnytsia', 207: 'Pyriatyn'}   # the 19th is Busko, for a spring of the new south
for i, n in SWAPS_10.items(): old_w['places'][i]['to'] = n
for p in old_w['places']:
    if p['name'] in SWAPS: p['to'] = SWAPS[p['name']]
OUT_ = [p for p in old_w['places'] if 'to' in p]; assert len(OUT_) == len(SWAPS) + len(SWAPS_10)
GONE = {p['name'] for p in OUT_ if p['kind'] == 'village'}
# Varena: hunting manor and castle of Vytautas, not a mine (vle.lt). Vilkija: named as a castle in his documents, the old Pastuva (vle.lt). Same places, same ids.
for p in old_w['places']:
    if p['name'] in ('Varena', 'Vilkija'): p['kind'] = 'castle'
NUMBER = {id(p): i for i, p in enumerate(old_w['places'])}; old_w['places'] = [p for p in old_w['places'] if p not in OUT_]; m.PLACES['village'] = [p for p in m.PLACES['village'] if p[0] not in GONE]
# rivers corrected after the texts of the Lithuanian encyclopedia (vle.lt)
sq = lambda x, y: (x / 23 + m.WEST, m.NORTH - (y - m.TOP) / 125)
OLD_DUBYSA = m.STREAMS[1]; assert OLD_DUBYSA[0] == (22.95, 55.85)
DUBYSA = [(23.13, 55.85), (23.05, 55.68), (23.06, 55.508), (23.27, 55.38), sq(98, 243), (23.44, 55.17), sq(97, 266)]
GILIJA = [(21.762, 55.111), (21.605, 55.137), (21.482, 55.107), (21.375, 55.036), sq(46, 276)]   # its course after the 1918 map of the Lithuanian Information Bureau
# vle.lt read river by river, with town positions from Wikipedia. Small rivers, but for the last lines of this file's GREAT
OLD_JURA, OLD_MINIJA, OLD_STREVA = m.STREAMS[0], m.STREAMS[2], m.STREAMS[5]
assert OLD_JURA[0] == (22.48, 55.72) and OLD_MINIJA[0] == (21.85, 56.00) and OLD_STREVA[0] == (24.75, 54.68)
JURA = [(21.83, 55.775), (21.933, 55.717), (22.0, 55.556), (22.028, 55.444), (22.29, 55.252), (22.12, 55.08)]
MINIJA = [(22.25, 55.835), (22.203, 55.839), (21.85, 55.875), (21.469, 55.919), (21.403, 55.713), sq(50, 206), sq(51, 212), sq(52, 218), sq(51, 224), sq(50, 228), sq(50.5, 232)]
STREVA = [(24.585, 54.61), (24.656, 54.669), (24.55, 54.74), (24.35, 54.81), (24.14, 54.81)]
VERSION_6 = [JURA, MINIJA, STREVA,
 [sq(60, 376), sq(62, 370), (22.01, 54.41)],                                                      # upper Angerapp; the old line from Goldap stays as its tributary Goldapa
 [(20.337, 53.606), (20.15, 53.78)],                                                              # upper Passarge
 [(25.585, 55.92), (25.45, 55.914), (25.278, 56.061), (25.303, 56.211)],                          # upper Nemunelis
 [(23.32, 56.17), (23.50, 56.08), (23.80, 56.05), (24.05, 56.0), (24.268, 55.95)],                # upper Musa, roughly: the river data has only its tributary Levuo
 [(25.70, 54.565), (25.639, 54.708), (25.511, 54.703), (25.33, 54.69)],                           # Vilnia
 [(21.07, 54.655), (21.06, 54.77), (21.089, 54.894)],                                             # Deime
 [(21.50, 56.03), sq(50, 169), sq(49, 178), sq(47, 183), sq(45, 186)],                                # Dane, or Akmena
 [(26.0, 55.27), (25.989, 55.256), (25.99, 55.15), (25.767, 54.983), (25.63, 54.90)],             # Zeimena
 [(22.45, 54.80), (22.12, 54.86), (21.93, 54.76), (21.791, 54.648)],                              # Inster
 [(25.72, 54.30), (25.64, 54.195), (25.72, 54.08), (25.70, 53.97), (25.594, 53.8312)],            # Gauja in Belarus, roughly between source and mouth
 [(23.14, 56.77), (23.0, 56.95), (22.75, 57.033), (22.583, 57.05), (21.90, 57.08)]]               # Abava
# the upper Biebrza by Lipsk and Sztabin to the mouth of the Netta, which is all our river data has
VERSION_6.append([(23.55, 53.63), (23.40, 53.733), (23.117, 53.683), (22.93, 53.61)])
def dense(pts):   # a point every few rows, so that the drawn line does not bow away from the true one
    out = [pts[0]]
    for a, b in zip(pts, pts[1:]):
        n = max(1, round(max(abs(b[1] - a[1]) * 125 / 5, abs(b[0] - a[0]) * 23 / 2)))
        out += [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(1, n + 1)]
    return out
VERSION_6 = [dense(s) for s in VERSION_6]
m.STREAMS = [s for s in m.STREAMS if s not in (OLD_DUBYSA, OLD_JURA, OLD_MINIJA, OLD_STREVA)] + [DUBYSA, GILIJA] + VERSION_6
OW, OH = m.WIDTH, m.HEIGHT; m.WIDTH, m.HEIGHT, m.OUT = 327, 931, WORLD
m.GEOGRAPHY = json.load(open(here / 'lithuania_geography_south.json'))
# the river data joins two rivers into one line: the Oster, which runs on to the Desna, and the Trubizh, which rises near its bend
JOINED = next(r for r in m.GEOGRAPHY['rivers'] if not r['name'] and abs(r['at'][0][0] - 32.54) < .02 and abs(r['at'][-1][1] - 50.01) < .02)
bend = next(i for i, p in enumerate(JOINED['at']) if p[1] < 50.93 and p[0] < 31.22)
m.GEOGRAPHY['rivers'].remove(JOINED)
m.GEOGRAPHY['rivers'] += [dict(name='Oster', at=JOINED['at'][:bend + 1] + [(31.12, 50.905), (31.0, 50.925), (30.848, 50.936)]), dict(name='Trubizh', at=JOINED['at'][bend + 2:])]
m.GREAT = dict(m.GREAT, Usha=lambda lon, lat: lon < 25.66, Venta=lambda lon, lat: lat > 56.75, Sozh=lambda lon, lat: lat < 52.45, **{'Mūša': lambda lon, lat: lon < 23.80 and lat > 56.64}, Desna=lambda lon, lat: lat < 51.75 and lon < 32.6)
P, G, Z = 'King of Poland', 'Grand Duke Vytautas', 'Duke of Mazovia'
TOWNS = [("Krakow",19.937,50.061,7,P),("Sandomierz",21.749,50.683,5,P),("Lublin",22.567,51.25,5,P),("Radom",21.147,51.403,4,P),("Kielce",20.628,50.87,3,'Bishop of Krakow'),
 ("Opatow",21.425,50.801,3,P),("Wislica",20.674,50.349,3,P),("Piotrkow",19.703,51.405,4,P),("Tarnow",20.987,50.014,3,P),("Opoczno",20.278,51.376,3,P),("Kazimierz",21.955,51.319,3,P),
 ("Rzeszow",21.999,50.041,3,P),("Jaroslaw",22.678,50.016,3,P),("Przemysl",22.767,49.785,5,P),("Lwow",24.023,49.838,7,P),("Chelm",23.472,51.143,4,P),("Krasnystaw",23.174,50.985,3,P),
 ("Hrubieszow",23.893,50.805,3,P),("Parczew",22.901,51.64,3,P),("Rawa",20.255,51.764,3,Z),("Luboml",24.037,51.226,3,P),("Horodlo",24.037,50.895,3,Z),("Belz",24.006,50.382,4,Z),("Sokal",24.283,50.483,3,Z),
 ("Volodymyr",24.324,50.853,5,G),("Lutsk",25.342,50.759,6,G),("Kremenets",25.725,50.097,4,G),("Dubno",25.734,50.417,3,'Prince of Ostroh'),("Ostroh",26.514,50.329,4,'Prince of Ostroh'),
 ("Zaslav",26.821,50.119,3,'Prince of Ostroh'),("Dubrovytsia",26.565,51.574,3,'Prince Olshansky'),("Korets",27.161,50.617,3,'Prince of Ostroh'),
 ("Kiev",30.524,50.455,7,G),("Zhytomyr",28.677,50.265,4,G),("Ovruch",28.804,51.325,4,G),("Chernihiv",31.285,51.506,5,G),("Pereiaslav",31.445,50.065,3,G),
 ("Novhorod-Siversky",33.267,51.997,4,G),("Starodub",32.763,52.584,4,'Prince of Starodub'),("Roslavl",32.883,53.95,3,G),("Bely",32.942,55.84,3,G),("Toropets",31.65,56.5,3,G)]
NEW = {"mine": [("Wieliczka",20.064,49.979),("Bochnia",20.418,49.969),("Olkusz",19.565,50.281)],
 "monastery": [("Jasna Gora",19.097,50.8125),("Holy Cross",21.053,50.859),("Tyniec",19.82,50.011),("Miechow",20.028,50.356),("Pochaiv",25.507,50.005),("Wachock",21.0136,51.0742)],
 "shrine": [("Wawolnica",22.147,51.295),("Vyshhorod",30.5,50.583)], "sabbat-site": [("Lysa Gora",21.057,50.841),("Lysa Hora",30.545,50.394)],
 "cave": [("Dragon's Den",19.933,50.053),("King's Cave",19.817,50.201),("Stradch",23.7554,49.898)], "tomb": [("Igor's Mound",28.7,50.99),("Wanda's Mound",20.068,50.07)], "robber-castle": [("Barwald",19.6555,49.8539)], "dragon-lair": [("Serpent's Wall",30.3,50.15)], "lake": [("Lake Svitiaz",23.767,51.5)],
 "hermit-cave": [("Hermitage*",25.9,51.35)], "spring": [("Busko",20.717,50.467),("Source of the Dvina",32.529,56.871)],
 # the invented Raven Rock and Crane Island make room for Bielycia and Birzai, below
 "castle": [("Checiny",20.462,50.8),("Ilza",21.24,51.163),("Ojcow",19.829,50.207),("Olesko",24.894,49.963),("Ratne",24.53,51.668),("Stepan",26.3,51.133),("Czartorysk",25.883,51.224),("Kamin-Koshyrskyi",24.96,51.624),("Chornobyl",30.224,51.272),
            ("Liubech",30.657,51.703),("Oster",30.882,50.951),("Dorogobuzh",33.297,54.915),("Lubaczow",23.117,50.167)],
 "village": [("Kovel",24.709,51.215),("Iskorosten",28.64,50.95),("Nizhyn",31.887,51.038),("Pryluky",32.388,50.593),("Lubny",32.997,50.016),("Yelnya",33.183,54.583),("Mglin",32.848,53.059),("Zviahel",27.616,50.594),("Olyka",25.817,50.717),("Busk",24.617,49.967),("Szczebrzeszyn",22.967,50.683),("Sosnytsia",32.5,51.53),("Pyriatyn",32.533,50.25)]}
ROADS = """Czersk,radom,Ilza,opatow,sandomierz|radom,opoczno,piotrkow|warsaw,rawa,piotrkow|krakow,Miechow,Checiny,kielce,radom|krakow,Olkusz,Jasna Gora,piotrkow|krakow,wislica,opatow
krakow,Wieliczka,Bochnia,tarnow,rzeszow,jaroslaw,przemysl,lwow|sandomierz,jaroslaw|sandomierz,lublin,parczew,brest|lublin,Wawolnica,kazimierz,radom|lublin,krasnystaw,chelm,luboml,Kovel|chelm,volodymyr,lutsk
krasnystaw,hrubieszow,horodlo,volodymyr|lwow,belz,hrubieszow|belz,sokal,volodymyr|lwow,Olesko,kremenets,ostroh,korets,Zviahel,zhytomyr,kiev|lutsk,dubno,ostroh,zaslav|dubno,kremenets,Pochaiv
brest,Ratne,Kovel,lutsk|Kovel,Kamin-Koshyrskyi|lutsk,Czartorysk,Stepan,dubrovytsia,pinsk|zhytomyr,Iskorosten,ovruch,mozyr|kiev,Oster,chernihiv,gomel|kiev,Chornobyl,ovruch|chernihiv,Liubech|chernihiv,Nizhyn
chernihiv,novhorod-siversky,starodub,Mglin,roslavl,smolensk|kiev,pereiaslav,Pryluky,Lubny|starodub,gomel|roslavl,mstislavl|smolensk,Dorogobuzh|smolensk,Yelnya|bely,Velizh""".replace('\n','|')
ROADS = [r.split(',') for r in ROADS.split('|')]
# the third great road from Königsberg, by Lyck to Grodno, known in the 15th century (V. Safronovas, 2025); the 14th-century free road from Ragnit to Varniai (ldkistorija.lt); and a way to Toropets
ROADS += [['Lyck', 'Rajgrod', '~Netta', '~Lipsk', 'grodno'], ['Ragnit', 'Kaltinenai', 'varniai'], ['Velizh', 'toropets']]
ROADS.append(['Panevezys', 'Birzai', 'Ascheraden'])   # the road from Vilnius to Riga passed Birzai (vle.lt); its exact line is a guess
# more wood, more marsh: the loess fields of Krakow, Sandomierz, Lublin and Volhynia; the Holy Cross woods; the Sandomierz forest and Solska; the marshes of Polesia; the Kiev woods; the open country south-east of Kiev
m.LAND = m.LAND + [(20.2,50.3,.7,-.22,-.15),(21.6,50.75,.3,-.2,-.1),(23.1,51.0,.7,-.12,-.05),(24.2,50.6,.6,-.15,0),(25.6,50.55,.8,-.18,-.05),(27.2,50.3,.7,-.1,0),(20.9,50.95,.4,.42,-.1),(22.1,50.42,.45,.42,.02),
 (22.9,50.45,.45,.35,.05),(23.7,51.5,.5,.1,.2),(25.2,51.55,.8,.08,.27),(27.0,51.5,.8,.12,.25),(28.6,51.4,.9,.22,.16),(30.0,51.2,.7,.25,.1),(29.6,50.7,.6,.12,0),(31.8,50.4,1.1,-.28,.04),(32.8,50.4,.9,-.25,0),
 (29.8,49.9,.7,-.2,-.05),(28.0,49.9,.7,-.12,0),(24.9,50.0,.4,.12,0),(32.9,52.9,.7,.2,.04),(32.9,54.9,.9,.2,.12),(32.6,51.9,.5,.1,.05),(19.7,51.6,.6,.08,0),(28.6,51.33,.3,-.05,-.32),(25.6,50.4,.9,-.03,-.14),(24.75,51.2,.3,0,-.14),(27.4,51.72,.5,0,.14),(30.45,51.45,.3,0,.18)]
MOVED = {}
def edge(name, lon, lat):
    x, y = m.cell(lon, lat)
    if name in ('Toropets', 'Sosnytsia'): return x, y   # on the old map, or on its edge
    a, b = min(max(x, 6), 320), min(max(y, 9), 921)
    if y >= 676 or x >= 307:
        if (a, b) != (x, y): MOVED[name] = ((x, y), (a, b))
        return a, b
    raise SystemExit(f'{name} is on the old map')
tid = lambda n: n.lower()
new_c = []
for n, lon, lat, size, lord in TOWNS:
    x, y = edge(n, lon, lat); new_c.append(dict(id=tid(n), name=n, x=x, y=y, exit=None, size=size, docks=[], names=dict(leader=lord)))
spots, places = {}, []
for kind, g in NEW.items():
    for n, lon, lat in g: spots[n] = edge(n, lon, lat); places.append((kind, n, n))
# fields around the new settlements; draw() reads towns and villages by longitude and latitude
m.CITIES = m.CITIES + [(None, None, lon, lat) for _, lon, lat, _, _ in TOWNS]; m.PLACES['village'] = m.PLACES['village'] + NEW['village']
spots['Darsuniskis'] = m.cell(24.12, 54.737); places.append(('castle', 'Darsuniskis', 'Darsuniskis'))
spots.update({'Nemunaitis': (112, 364), "Perun's Oak": (93, 912), 'Tauralaukis Stone': (48, 182)}); places += [('village', 'Nemunaitis', 'Nemunaitis'), ('pagan-altar', "Perun's Oak", "Perun's Oak"), ('pagan-altar', 'Tauralaukis Stone', 'Tauralaukis Stone')]
# Bielycia: castle in the Teutonic chronicles, the Grand Duke's in the 15th century. Birzai: first named 1455 (its castle is of 1586-89, so a village)
spots.update({'Bielycia': (141, 444), 'Birzai': (129, 126)}); places += [('castle', 'Bielycia', 'Bielycia'), ('village', 'Birzai', 'Birzai')]
ON_OLD = {'Velikiye Luki': ('castle', 262, 109), 'Opochka': ('castle', 220, 64), 'Voronich': ('castle', 225, 20), 'Heiligen Aa': ('village', 44, 147), 'Lukow': ('village', 74, 660)}
spots.update({n: (x, y) for n, (k, x, y) in ON_OLD.items()}); places += [(k, n, n) for n, (k, x, y) in ON_OLD.items()]
m.ROADS = []; m.draw(new_c, spots)
grid = [list(r) for r in (m.OUT / 'map.txt').read_text().split()]
for y in range(m.HEIGHT):   # bare rock: the Jura between Krakow and Jasna Gora, and the Holy Cross hills
    for x in range(m.WIDTH):
        lon, lat = m.WEST + x / 23, m.NORTH - (y - m.TOP) / 125
        jura = abs((lon - 19.35) * .64 + (lat - 50.62) * .62) < .09 and 50.15 < lat < 50.8 and lon < 19.95
        if grid[y][x] in ',.:stTg' and ((jura and m.noise(x, y, 2, 21) > .55) or (abs(lat - 50.88 + (lon - 20.9) * .12) < .06 and 20.3 < lon < 21.4 and m.noise(x, y, 2, 22) > .5)): grid[y][x] = 'r'
# the road from Rajgrod to Augustow goes with the village
RAJGROD = next((p['x'], p['y']) for p in old_w['places'] if p['name'] == 'Rajgrod')
for y in range(415, RAJGROD[1]):
    old_rows[y] = ''.join({'+': 'T', 'f': '-'}.get(c, c) if 78 < x < 92 else c for x, c in enumerate(old_rows[y]))
# the wilderness grows back over their fields
for p in OUT_:
    for y in range(p['y'] - 24, p['y'] + 25):
        for x in range(p['x'] - 6, p['x'] + 7):
            if math.hypot(x - p['x'], (y - p['y']) / 4) < 5.5 and old_rows[y][x] not in '~=-+fH*': old_rows[y] = old_rows[y][:x] + (grid[y][x] if grid[y][x] not in '~=-+fH*' else old_rows[y][x]) + old_rows[y][x + 1:]
turn = {'-': '=', 'f': 'H'}
towns = {(c['x'] + a, c['y'] + b) for c in old_w['cities'] for a in (-1, 0, 1) for b in (-1, 0, 1)}; stand = {(p['x'], p['y']) for p in old_w['places']}
R_ = [list(r) for r in old_rows]; on_old = lambda x, y: 0 <= x < OW and 0 <= y < OH
for r in m.GEOGRAPHY['rivers']:   # the lower Venta, and the Nemunas from the mouth of the Gauja, are great rivers
    pts = [tuple(p) for p in r['at']]
    if r['name'] == 'Venta': pts = [p for p in pts if p[1] > 56.75]
    elif r['name'] == 'Mūša': pts = [p for p in pts if p[0] < 23.80 and p[1] > 56.64]   # the Lielupe from Mitau down
    elif r['name'] == 'Sozh': pts = [p for p in pts if p[1] < 52.45]                     # from Gomel down
    elif r['name'] == 'Usha': pts = [p for p in pts if 24.6 < p[0] < 25.66 and p[1] < 53.95]
    else: continue
    for x, y in (m.line(pts) if pts else []):
        if on_old(x, y): R_[y][x] = turn.get(R_[y][x], R_[y][x])
# before 1697 the Lielupe joined the Daugava instead of running straight to the sea (vle.lt)
MUSA = next([tuple(p) for p in r['at']] for r in m.GEOGRAPHY['rivers'] if r['name'] == 'Mūša')
for x, y in m.line(MUSA):
    if y < 32 and x >= 108 and R_[y][x] in '-f': R_[y][x] = '+' if R_[y][x] == 'f' else ','
for x, y in m.line([sq(107.5, 30), sq(110, 29), sq(113.5, 28)]):
    if (x, y) not in stand and (x, y) not in towns and R_[y][x] not in '~=H*': R_[y][x] = 'H' if R_[y][x] in '+f' else '='
new_line = {c for s in [DUBYSA, GILIJA] + VERSION_6 for c in m.line(s)}
for x, y in [c for old in (OLD_DUBYSA, OLD_JURA, OLD_MINIJA, OLD_STREVA) for c in m.line(old)]:
    if (x, y) not in new_line and R_[y][x] in '-f': R_[y][x] = '+' if R_[y][x] == 'f' else (grid[y][x] if grid[y][x] not in '~=-+fH*' else ',')
for x, y in new_line:
    if (x, y) in stand or (x, y) in towns: print('river past', x, y); continue
    if R_[y][x] not in '~=H*-f': R_[y][x] = 'f' if R_[y][x] == '+' else '-'
# the great bogs of the Biebrza, widest from the mouth of the Netta down to the Narew
import math
BOG = {(x + i, y + k) for n, (x, y) in enumerate(m.line([(22.93, 53.59), (22.79, 53.52), (22.66, 53.49), (22.55, 53.45), (22.53, 53.40), (22.48, 53.33), (22.43, 53.23)]))
       for w in [2 + math.sin(n / 5)] for i in range(-3, 4) for k in range(-8, 9) if (i / w) ** 2 + (k / (3 * w)) ** 2 <= 1}
for x, y in BOG:
    if (x, y) not in stand and (x, y) not in towns and R_[y][x] not in '~=H*-f+': R_[y][x] = '%'
old_rows = [''.join(r) for r in R_]
seam = sum(1 for y in range(OH) for x in range(OW) if grid[y][x] != old_rows[y][x] and old_rows[y][x] not in '+fH*,')
TOROPETS = next(c for c in new_c if c['id'] == 'toropets'); walls = [(x, y) for x in range(TOROPETS['x'] - 2, TOROPETS['x'] + 3) for y in range(TOROPETS['y'] - 3, TOROPETS['y'] + 4) if grid[y][x] == '*']; assert walls
for y in range(OH): grid[y][:OW] = list(old_rows[y])
for x, y in walls: grid[y][x] = '*'
exits = {c['id']: tuple(c['exit']) for c in new_c + old_w['cities']}
allspots = {}
for p in old_w['places']: allspots.setdefault(p['name'], (p['x'], p['y']))
allspots.update(spots); allspots.update({'~Netta': (88, 432), '~Lipsk': (97, 434)})   # only bends that keep the road straight through the wilderness
before = sum(ch in '+fH' for r in old_rows for ch in r)
for road in ROADS:
    stops = [exits.get(s) or allspots[s] for s in road]
    for a, b in zip(stops, stops[1:]):
        for x, y in m.way(grid, a, b): grid[y][x] = {'=':'H','H':'H','-':'f','f':'f'}.get(grid[y][x], '+')
(m.OUT / 'map.txt').write_text('\n'.join(map(''.join, grid)) + '\n')
changed = [(x, y) for y in range(OH) for x in range(OW) if grid[y][x] != old_rows[y][x]]
print('old squares that differ:', len(changed), 'all road:', all(grid[y][x] in '+fH' for x, y in changed), '| terrain redrawn differently before the old map was laid back:', seam)
# keep apart, as the game needs it
keys = [(p['kind'], p['name'], f"{p['name']} @{p['x']},{p['y']}") for p in old_w['places']]; sp = {k: (p['x'], p['y']) for (_, _, k), p in zip(keys, old_w['places'])}; sp0 = dict(sp)
sp.update(spots); m.SET_APART = {"Dragon's Den": (14, 891), "King's Cave": (12, 878), "Lysa Gora": (45, 802), "Holy Cross": (43, 788)}; m.ROADS = ROADS
m.move_apart(old_w['cities'] + new_c, keys + places, sp)
assert all(sp[k] == v for k, v in sp0.items()), 'an old place moved'
w = dict(old_w); w['cities'] = old_w['cities'] + new_c
w['places'] = old_w['places'] + [dict(name=n, kind=k, x=sp[key][0], y=sp[key][1]) for k, n, key in places]
# a saved game keeps places by their number in this list, so the two new ones stand where the two taken out stood and every old place keeps its number
for old, name in [(p, p['to']) for p in OUT_]:
    p = next(p for p in w['places'] if p['name'] == name); w['places'].remove(p); w['places'].insert(NUMBER[id(old)], p)
assert all(a['name'] == b['name'] or i in NUMBER.values() and i in {NUMBER[id(p)] for p in OUT_} for i, (a, b) in enumerate(zip(FIRST, w['places']))), 'an old place changed its number'
towns_.fill(w)   # what a town needs to be played
ids.give(w, here / 'lithuania_ids.json', OUT_); ids.room(w)
w['about'] = "Prussia, Livonia, the Grand Duchy of Lithuania, Mazovia, southern Poland and Ruthenia around 1400. Made by tools/worlds/extend_lithuania.py; the terrain may be touched up by hand (docs/WORLDS.md)."
rows = lambda items: ',\n'.join('    ' + json.dumps(i, ensure_ascii=False) for i in items)
head = json.dumps({k: v for k, v in w.items() if k not in ('cities', 'places')}, ensure_ascii=False, indent=2)[:-2]
(m.OUT / 'world.json').write_text(f'{head},\n  "cities": [\n{rows(w["cities"])}\n  ],\n  "places": [\n{rows(w["places"])}\n  ]\n}}\n', encoding='utf-8')
print('towns', len(w['cities']), 'of 92; places', len(w['places']), 'of 322'); print('moved in from the edge:', MOVED)
