#!/usr/bin/env python3
"""Draws the first draft of the eastern map, from Elbing and Riga to Smolensk and Pinsk: worlds/lithuania (docs/WORLDS.md).

    python3 tools/worlds/draw_lithuania.py            both files
    python3 tools/worlds/draw_lithuania.py --places   world.json alone: map.txt, once touched up by hand, is kept

Coast, lakes and the great rivers are Natural Earth's (lithuania_geography.json, public domain); towns and places stand at their
real longitude and latitude, at the scale of the game's map (23 columns to a degree east, 125 rows to a degree north). Woods,
marshes and fields are our own guess at the land around 1400. How far the Grand Duchy reached, and which of its towns to show, follows the
map "Lithuania at the Time of Vytautas the Great" in A. Šapoka, Lithuania Through the Ages (Munich, 1948); nothing is copied from its
drawing. Nothing is read from the original game.
"""
import heapq
import json
import math
import pathlib
import sys

# TOP is the row of 56.2 degrees north, where the first draft of this map began: its squares keep their woods and marshes
WEST, NORTH, TOP, WIDTH, HEIGHT = 19.15, 56.2, 126, 307, 676
HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parents[1] / "worlds" / "lithuania"
GEOGRAPHY = json.loads((HERE / "lithuania_geography.json").read_text(encoding="utf-8"))


def cell(lon, lat):
    return round((lon - WEST) * 23), round((NORTH - lat) * 125) + TOP


# where a river cannot be crossed but on a bridge
GREAT = {"Neman": lambda lon, lat: True, "Usha": lambda lon, lat: lon < 24.9, "Neris": lambda lon, lat: lon <= 25.4, "Pissa": lambda lon, lat: lon <= 21.3,
         "Daugava": lambda lon, lat: lon < 30.3, "Vistula": lambda lon, lat: True, "Bug": lambda lon, lat: lon < 22.7, "Narew": lambda lon, lat: lon < 21.6,
         "Pripyat": lambda lon, lat: lon > 26.2, "Dnipro": lambda lon, lat: lat < 54.53, "Byarezina": lambda lon, lat: lat < 53.2}
# rivers Natural Earth leaves out at this scale
STREAMS = [[(22.48, 55.72), (22.35, 55.50), (22.28, 55.25), (22.12, 55.08)],                 # Jura
           [(22.95, 55.85), (23.05, 55.60), (23.20, 55.40), (23.45, 55.26), (23.42, 55.07)],  # Dubysa
           [(21.85, 56.00), (21.62, 55.82), (21.45, 55.62), (21.38, 55.42)],                 # Minija
           [(20.15, 53.78), (20.07, 54.02), (20.13, 54.22), (19.88, 54.36), (19.75, 54.42)],  # Passarge
           [(22.30, 54.31), (22.01, 54.41), (21.80, 54.62)],                                 # Angerapp
           [(24.75, 54.68), (24.55, 54.74), (24.35, 54.81), (24.14, 54.81)]]                 # Streva

ORDER, LEAGUE, BISHOP, DUKE, POLAND = "Teutonic Knights", "Prussian League", "Bishop of Ermland", "Grand Duke Vytautas", "King of Poland"
LIVONIA, RIGA, MAZOVIA = "Livonian Order", "Archbishop of Riga", "Duke of Mazovia"
# id, name, longitude, latitude, the town of the game it is like (its number in the player's own copy), size, docks, whose it is, who
# would have it after an uprising, description, the town's own names
CITIES = [
    ("koenigsberg", "Königsberg", 20.51, 54.71, 39, 6, ["elbing", "memel", "kaunas"], ORDER, LEAGUE,
     "a seaport of three walled towns under the Order's great castle",
     dict(square="Altstädtischer Markt", townHall="Altstadt Rathaus", fortress="Ordensschloss", cathedral="Dom im Kneiphof", church="St.Nikolai",
          market="Kneiphof Markt", slum="Lastadie", pawnshop="Leihhaus", monastery="Löbenicht Kloster", inn="Bernsteinkrug")),
    ("memel", "Memel", 21.15, 55.71, 40, 3, ["koenigsberg", "kaunas", "riga"], ORDER, DUKE, "a small port of the Order before Samogitia, which calls it Klaipeda",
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
    ("kaunas", "Kaunas", 23.89, 54.90, 48, 5, ["memel", "koenigsberg", "vilnius", "grodno"], DUKE, ORDER, "a river port, Kauen to the Germans, where the Neris meets the Nemunas",
     dict(square="Market Square", townHall="Town Hall", fortress="Ducal Castle", church="St.Nicholas", market="River Market", slum="Raftsmen's Huts",
          pawnshop="Pawnshop", monastery="Franciscan Friary", inn="Raftsman")),
    ("grodno", "Grodno", 23.83, 53.68, 73, 5, ["kaunas"], DUKE, POLAND, "a stone castle high above the Nemunas, Gardinas to the Lithuanians",
     dict(square="Market Square", townHall="Town Hall", fortress="Old Castle", church="St.Boris and St.Gleb", market="Market", monastery="Orthodox Monastery",
          slum="Tanners' Quarter", inn="Bison")),
    ("merkine", "Merkine", 24.18, 54.16, 79, 3, ["kaunas", "grodno"], DUKE, POLAND, "a hunting seat of the Grand Dukes on a hill between two rivers",
     dict(square="Market Square", fortress="Ducal Castle", church="Parish Church", market="Market", inn="Hunting Horn")),
    ("lida", "Lida", 25.30, 53.885, 75, 3, [], DUKE, POLAND, "a small town by a square castle of brick and field stone",
     dict(square="Market Square", townHall="Elders' House", fortress="Brick Castle", church="Holy Cross", market="Market", monastery="Franciscan Friary",
          inn="Crossed Keys")),
    ("navahrudak", "Navahrudak", 25.83, 53.595, 14, 4, [], DUKE, POLAND, "an old Ruthenian town on a high hill, Naugardukas to the Lithuanians",
     dict(square="Market Square", townHall="Elders' House", fortress="Hill Castle", cathedral="St.Boris and St.Gleb", church="Church on the Hill",
          market="Market", monastery="Orthodox Monastery", inn="Red Boar")),
    ("asmena", "Asmena", 25.94, 54.42, 75, 3, [], DUKE, POLAND, "a trading town on the road from Vilnius to Ruthenia",
     dict(square="Market Square", townHall="Elders' House", fortress="Ducal Manor", church="Parish Church", market="Market", inn="Wayfarer")),
    ("ukmerge", "Ukmerge", 24.76, 55.25, 75, 3, [], DUKE, ORDER, "a town below a castle mound on the river Sventoji",
     dict(square="Market Square", townHall="Elders' House", fortress="Castle Mound", church="St.Peter and St.Paul", market="Market", inn="Linden")),
    ("kedainiai", "Kedainiai", 23.97, 55.29, 17, 3, [], DUKE, ORDER, "a market village grown into a town on the Nevezis",
     dict(square="Market Square", townHall="Elders' House", church="St.George", market="Market", inn="Honey Pot")),
    ("raseiniai", "Raseiniai", 23.12, 55.38, 75, 3, [], ORDER, "Elder of Samogitia", "the meeting place of the free men of Samogitia",
     dict(square="Meeting Ground", townHall="Elders' House", fortress="Stockade", church="Holy Grove", market="Market", inn="Horse and Saddle")),
    ("varniai", "Varniai", 22.37, 55.74, 75, 3, [], ORDER, "Elder of Samogitia", "a lakeside town where the old gods are not yet forgotten",
     dict(square="Market Square", townHall="Elders' House", fortress="Stockade", church="Holy Grove", market="Market",
          inn="Grass Snake")),
    # Livonia
    ("riga", "Riga", 24.106, 56.949, 46, 7, ["memel", "libau", "polotsk"], RIGA, LIVONIA, "the great Hanse port of Livonia, where Archbishop and Order quarrel",
     dict(square="Rathausplatz", townHall="Rathaus", fortress="Ordensschloss", cathedral="Mariendom", church="St.Peter", market="Dünamarkt", slum="Lastadie", pawnshop="Leihhaus", monastery="Dominikanerkloster", inn="Schwarzhäupter")),
    ("libau", "Libau", 21.01, 56.51, 40, 3, ["memel", "riga"], LIVONIA, RIGA, "a fishing port of the Livonian Order on the open sea",
     dict(square="Markt", townHall="Rathaus", church="St.Anna", market="Fischmarkt", inn="Heringskrug")),
    ("mitau", "Mitau", 23.72, 56.65, 45, 3, [], LIVONIA, RIGA, "a small town by the Order's castle on the river Aa",
     dict(square="Markt", townHall="Rathaus", fortress="Ordensburg", church="St.Trinitatis", market="Markt", inn="Aalkrug")),
    ("goldingen", "Goldingen", 21.97, 56.97, 45, 3, [], LIVONIA, RIGA, "a Hanse town beside the wide falls of the Windau",
     dict(square="Markt", townHall="Rathaus", fortress="Jesusburg", church="St.Katharinen", market="Markt", inn="Lachskrug")),
    ("kokenhusen", "Kokenhusen", 25.42, 56.64, 47, 3, [], RIGA, LIVONIA, "the Archbishop's town and castle above the Düna",
     dict(square="Markt", townHall="Rathaus", fortress="Bischofsburg", church="Pfarrkirche", market="Markt", inn="Fährkrug")),
    # the Ruthenian lands of the Grand Duchy
    ("polotsk", "Polotsk", 28.785, 55.485, 73, 6, ["riga", "vitebsk"], DUKE, POLAND, "an old Ruthenian city of merchants, on the Dvina road to Riga",
     dict(square="Market Square", townHall="Elders' House", fortress="Upper Castle", cathedral="St.Sophia", church="Holy Saviour", market="River Market", slum="Zapolotye", pawnshop="Pawnshop", monastery="St.Euphrosyne", inn="Wax and Honey")),
    ("vitebsk", "Vitebsk", 30.205, 55.19, 73, 5, ["polotsk"], DUKE, POLAND, "a city of wooden towers on the upper Dvina",
     dict(square="Market Square", townHall="Elders' House", fortress="Upper Castle", cathedral="Annunciation", church="Holy Ghost", market="Market", slum="Ferrymen's Huts", monastery="Orthodox Monastery", inn="White Horse")),
    ("smolensk", "Smolensk", 32.05, 54.78, 73, 6, ["orsha"], DUKE, "Prince of Smolensk", "a proud city on the Dnieper, taken by Vytautas and not yet quiet",
     dict(square="Market Square", townHall="Elders' House", fortress="Prince's Castle", cathedral="Dormition", church="St.Michael", market="River Market", slum="Boatmen's Quarter", pawnshop="Pawnshop", monastery="Orthodox Monastery", inn="Three Bears")),
    ("orsha", "Orsha", 30.42, 54.51, 75, 3, ["smolensk", "mohilev"], DUKE, POLAND, "a castle town where the Dnieper turns to the south",
     dict(square="Market Square", townHall="Elders' House", fortress="River Castle", church="St.Elias", market="Market", inn="Ferryman")),
    ("mohilev", "Mohilev", 30.345, 53.9, 75, 3, ["orsha"], DUKE, POLAND, "a small town on the high bank of the Dnieper",
     dict(square="Market Square", townHall="Elders' House", fortress="Wooden Castle", church="Holy Saviour", market="Market", inn="Lion's Grave")),
    ("mstislavl", "Mstislavl", 31.72, 54.02, 14, 4, [], "Prince of Mstislavl", DUKE, "the seat of Prince Lengvenis, brother of the King of Poland",
     dict(square="Market Square", townHall="Elders' House", fortress="Castle Hill", cathedral="St.Nicholas", church="Holy Trinity", market="Market", monastery="Orthodox Monastery", inn="Falcon")),
    ("minsk", "Minsk", 27.56, 53.9, 73, 5, [], DUKE, POLAND, "a Ruthenian town where the roads of the Grand Duchy meet",
     dict(square="Market Square", townHall="Elders' House", fortress="Old Castle", cathedral="Our Lady", church="St.Nicholas", market="Market", slum="Nyamiha", monastery="Ascension Monastery", inn="Crossroads")),
    ("borisov", "Borisov", 28.51, 54.24, 75, 3, [], DUKE, POLAND, "a town on the Berezina, on the road to Smolensk",
     dict(square="Market Square", townHall="Elders' House", fortress="Island Castle", church="Resurrection", market="Market", inn="Two Towers")),
    ("slutsk", "Slutsk", 27.55, 53.02, 14, 4, [], "Prince of Slutsk", DUKE, "a prince's town between the fields and the great marshes",
     dict(square="Market Square", townHall="Elders' House", fortress="Upper Castle", cathedral="Dormition", church="St.George", market="Market", monastery="Holy Trinity", inn="Golden Sash")),
    ("nesvizh", "Nesvizh", 26.68, 53.22, 75, 3, [], DUKE, POLAND, "a quiet town among ponds",
     dict(square="Market Square", townHall="Elders' House", fortress="Wooden Manor", church="Parish Church", market="Market", inn="Black Swan")),
    ("slonim", "Slonim", 25.32, 53.09, 75, 3, [], DUKE, POLAND, "an old town on the river Shchara",
     dict(square="Market Square", townHall="Elders' House", fortress="Wooden Castle", church="Holy Trinity", market="Market", inn="Heron")),
    ("volkovysk", "Volkovysk", 24.45, 53.16, 75, 3, [], DUKE, POLAND, "the Wolves' Town, where Jogaila was offered the crown of Poland",
     dict(square="Market Square", townHall="Elders' House", fortress="Castle Mound", church="St.Nicholas", market="Market", inn="Two Wolves")),
    ("brest", "Brest Litewski", 23.655, 52.085, 48, 5, ["warsaw"], DUKE, POLAND, "a market city on the Bug, at the gate of Poland",
     dict(square="Market Square", townHall="Town Hall", fortress="Tower Castle", cathedral="St.Nicholas", church="Holy Cross", market="Salt Market", slum="Marsh Quarter", pawnshop="Pawnshop", monastery="Augustinian Friary", inn="Birch Tree")),
    ("kobrin", "Kobrin", 24.36, 52.21, 14, 3, [], "Prince of Kobrin", DUKE, "a small princely seat at the edge of the marshes",
     dict(square="Market Square", townHall="Elders' House", fortress="Upper Castle", cathedral="Holy Saviour", church="St.Peter", market="Market", inn="Beaver")),
    ("pinsk", "Pinsk", 26.1, 52.115, 14, 4, [], "Prince of Pinsk", DUKE, "a town of fishermen and boats, with marsh on every side",
     dict(square="Market Square", townHall="Elders' House", fortress="Prince's Castle", cathedral="St.Demetrius", church="St.Barbara", market="Fish Market", slum="Boatmen's Huts", monastery="Franciscan Friary", inn="Loach")),
    ("mozyr", "Mozyr", 29.25, 52.05, 75, 3, [], DUKE, POLAND, "a town in steep hills above the Pripet",
     dict(square="Market Square", townHall="Elders' House", fortress="Hill Castle", church="St.Paraskeva", market="Market", inn="Ravine")),
    ("gomel", "Gomel", 31.0, 52.43, 75, 3, [], DUKE, POLAND, "a border town on the Sozh, looking towards Severia",
     dict(square="Market Square", townHall="Elders' House", fortress="Wooden Castle", church="St.Nicholas", market="Market", inn="Lynx")),
    ("bielsk", "Bielsk", 23.19, 52.77, 75, 3, [], DUKE, MAZOVIA, "a town on the road from Brest to Grodno",
     dict(square="Market Square", townHall="Elders' House", fortress="Castle Mound", church="Our Lady", market="Market", inn="Aurochs")),
    # Prussia south of the woods, and Mazovia
    ("neidenburg", "Neidenburg", 20.42, 53.36, 45, 3, [], ORDER, LEAGUE, "a small walled town under a tall castle, near Mazovia",
     dict(square="Markt", townHall="Rathaus", fortress="Ordensburg", church="Pfarrkirche", market="Markt", inn="Wilder Mann")),
    ("strasburg", "Strasburg", 19.4, 53.255, 45, 3, [], ORDER, LEAGUE, "a walled border town on the Drewenz",
     dict(square="Markt", townHall="Rathaus", fortress="Ordensburg", church="St.Katharinen", market="Markt", inn="Grenzkrug")),
    ("warsaw", "Warsaw", 21.01, 52.25, 81, 5, ["plock", "brest"], MAZOVIA, POLAND, "a young walled town of the Duke of Mazovia on the Vistula",
     dict(square="Market Square", townHall="Town Hall", fortress="Ducal Castle", cathedral="St.John", church="St.Mary", market="Market", slum="Fishermen's Huts", pawnshop="Pawnshop", monastery="Augustinian Friary", inn="Mermaid")),
    ("plock", "Plock", 19.7, 52.545, 81, 5, ["warsaw"], MAZOVIA, POLAND, "the old seat of the dukes and bishops of Mazovia",
     dict(square="Market Square", townHall="Town Hall", fortress="Ducal Castle", cathedral="Our Lady", church="St.Bartholomew", market="Market", monastery="Dominican Friary", slum="Raftsmen's Huts", inn="Bronze Doors")),
    ("pultusk", "Pultusk", 21.09, 52.7, 75, 3, [], "Bishop of Plock", MAZOVIA, "an island town of the Bishop of Plock on the Narew",
     dict(square="Market Square", townHall="Town Hall", fortress="Bishop's Castle", church="St.Mary", market="Market", inn="Pike")),
    ("lomza", "Lomza", 22.07, 53.18, 75, 3, [], MAZOVIA, POLAND, "a town of hunters and beekeepers on the Narew",
     dict(square="Market Square", townHall="Town Hall", fortress="Old Mound", church="St.Lawrence", market="Market", inn="Beehive")),
]

PLACES = {
    "castle": [("Tapiau", 21.05, 54.655), ("Labiau", 21.11, 54.86), ("Balga", 19.99, 54.545), ("Brandenburg", 20.26, 54.60), ("Lochstädt", 19.96, 54.72),
               ("Rossitten", 20.85, 55.155), ("Windenburg", 21.24, 55.335), ("Tilsit", 21.89, 55.07), ("Ragnit", 22.04, 55.03), ("Insterburg", 21.80, 54.655),
               ("Georgenburg", 22.74, 55.10), ("Gerdauen", 21.31, 54.36), ("Angerburg", 21.76, 54.23), ("Lötzen", 21.76, 54.045), ("Rhein", 21.53, 53.95),
               ("Lyck", 22.36, 53.82), ("Johannisburg", 21.80, 53.61), ("Seehesten", 21.27, 53.90), ("Ortelsburg", 20.99, 53.565), ("Osterode", 19.99, 53.70),
               ("Preussisch Holland", 19.68, 54.065), ("Preussisch Eylau", 20.64, 54.39), ("Fischhausen", 20.03, 54.75), ("Deutsch Eylau", 19.60, 53.58),
               ("Veliuona", 23.28, 55.09), ("Medininkai", 25.65, 54.54), ("Kreva", 26.20, 54.31), ("Punia", 24.10, 54.51), ("Alytus", 24.05, 54.40),
               ("Liskiava", 24.06, 54.085), ("Dubingiai", 25.44, 55.06), ("Seredzius", 23.42, 55.09), ("Utena", 25.60, 55.50), ("Uzpaliai", 25.58, 55.65),
               ("Upyte", 24.24, 55.65), ("Medvegalis", 22.40, 55.63), ("Kraziai", 22.69, 55.60),
               ("Tverai", 22.15, 55.73), ("Svyrius", 26.4, 54.85), ("Dünaburg", 26.72, 55.92), ("Dünamünde", 24.03, 57.06),
               ("Grobin", 21.17, 56.535), ("Hasenpoth", 21.6, 56.72), ("Kandau", 22.78, 57.035), ("Doblen", 23.28, 56.62),
               ("Segewold", 24.85, 57.165), ("Ascheraden", 24.9, 56.61), ("Selburg", 25.66, 56.58), ("Kreutzburg", 25.86, 56.51),
               ("Rositten", 27.33, 56.505), ("Ludsen", 27.72, 56.545), ("Berson", 26.03, 56.8), ("Braslav", 27.04, 55.64),
               ("Drysa", 27.94, 55.78), ("Ula", 29.25, 55.22), ("Lukoml", 29.08, 54.66), ("Drutsk", 29.68, 54.3),
               ("Zaslautis", 27.28, 54.01), ("Lahoysk", 27.85, 54.205), ("Kopyl", 27.09, 53.15), ("Kletsk", 26.64, 53.06),
               ("Kamenets", 23.81, 52.4), ("Mielnik", 23.04, 52.33), ("Drohiczyn", 22.66, 52.4), ("Suraz", 22.95, 52.95),
               ("Rajgrod", 22.69, 53.73), ("Wizna", 22.38, 53.19), ("Ciechanow", 20.62, 52.88), ("Czersk", 21.23, 51.955),
               ("Liw", 21.96, 52.385), ("Soldau", 20.18, 53.23), ("Willenberg", 20.9, 53.4), ("Bobruisk", 29.22, 53.14),
               ("Svislach", 28.98, 53.435), ("Rogachev", 30.05, 53.08), ("Rechitsa", 30.39, 52.365), ("Krichev", 31.71, 53.71),
               ("Propoisk", 31.0, 53.44), ("Chechersk", 30.92, 52.92), ("Turov", 27.735, 52.07), ("Surazh", 30.73, 55.41),
               ("Usvyat", 30.75, 55.745), ("Ozerishche", 30.0, 55.85), ("Sebezh", 28.485, 56.28), ("Maladzyechna", 26.85, 54.31)],
    "robber-castle": [("Wolfshorst", 20.20, 54.00), ("Krähennest", 21.70, 55.50), ("Bärenwinkel", 22.45, 54.70), ("Eulenstein", 20.90, 53.70),
                      ("Raven's Rest", 23.60, 55.62), ("Boar's Tusk", 24.70, 54.40), ("Black Stockade", 25.15, 54.15), ("Lynx Hill", 25.00, 55.75),
                      ("Heron's Nest", 26.6, 52.45), ("Wolf Island", 28.4, 52.35), ("Black Alder", 24.2, 52.75), ("Red Stockade", 28.2, 54.7),
                      ("Bear Ford", 31.1, 54.9), ("Terweten Ruin", 23.38, 56.47), ("Diebsinsel", 26.6, 56.4), ("Crow Hill", 30.9, 53.8),
                      ("Hangman's Hill", 21.4, 52.95), ("Stump Fort", 29.9, 52.7)],
    "monastery": [("Patollen", 20.72, 54.44), ("Heiligenbeil", 19.96, 54.47), ("Rössel", 21.15, 54.05), ("Wartenburg", 20.69, 53.83), ("Asveja", 25.75, 55.02),
                  ("Laurishava", 25.95, 53.75),
                  ("Czerwinsk", 20.31, 52.395), ("Pustynki", 31.9, 54.1)],
    "devils-stone": [("Teufelstein", 21.55, 54.35), ("Puntukas", 25.06, 55.48), ("Devil's Stone", 22.70, 55.90),
                     ("Devil's Stone", 27.6, 54.75), ("Devil's Stone", 25.9, 56.3)],
    "cave": [("Cave", 22.45, 54.30), ("Cave", 25.45, 54.80), ("Cave", 23.70, 54.30),
             ("Cave", 24.95, 57.1), ("Cave", 29.5, 52.2), ("Cave", 31.4, 54.6)],
    "mine": [("Palmnicken", 19.97, 54.87), ("Varena", 24.55, 54.24), ("Iron Marsh", 25.90, 54.00),
             ("Bog Iron", 27.9, 52.85), ("Bog Iron", 29.6, 55.6)],
    "tomb": [("Tomb", 20.36, 54.86), ("Tomb", 21.70, 55.75), ("Tomb", 24.40, 55.00), ("Tomb", 23.10, 54.45), ("Tomb", 25.60, 55.30),
             ("Tomb", 22.1, 56.8), ("Tomb", 28.95, 55.75), ("Tomb", 30.7, 54.2), ("Tomb", 26.0, 52.75), ("Tomb", 31.4, 52.8),
             ("Tomb", 22.4, 52.75)],
    "dragon-lair": [("Lair", 22.75, 54.60), ("Lair", 22.55, 55.35), ("Lair", 25.75, 55.35), ("Lair", 24.80, 53.95),
                    ("Lair", 28.75, 54.95), ("Lair", 27.1, 52.4), ("Lair", 26.7, 56.7), ("Lair", 31.5, 55.4)],
    "spring": [("Spring", 20.25, 54.20), ("Spring", 23.65, 55.45), ("Spring", 25.00, 54.45),
               ("Spring", 28.1, 53.9), ("Spring", 30.4, 55.6), ("Spring", 24.0, 52.6), ("Spring", 25.1, 56.8)],
    "lake": [("Lake Mauer", 21.58, 54.10), ("Lake Vistytis", 22.68, 54.42), ("Lake Plateliai", 21.88, 56.04), ("Lake Dusia", 23.62, 54.30),
             ("Lake Narach", 26.9, 54.86), ("Lake Svityaz", 25.93, 53.435), ("Lake Drysvyaty", 26.7, 55.6),
             ("Lake Lubahn", 26.9, 56.7), ("Lake Lepel", 28.7, 54.87), ("Knyaz-Lake", 27.8, 52.27)],
    "shrine": [("St.Adalbert", 19.99, 54.79), ("Holy Linden", 21.22, 54.03), ("Shrine", 21.35, 54.50), ("Shrine", 24.55, 54.80), ("Shrine", 25.60, 54.05),
               ("Boris' Stone", 28.55, 55.53), ("Rahvalod's Stone", 29.95, 54.45), ("Shrine", 26.4, 53.6), ("Shrine", 24.1, 56.75),
               ("Shrine", 30.6, 52.75)],
    "hermit-cave": [("Hermitage", 20.13, 54.91), ("Hermitage", 24.90, 55.05), ("Hermitage", 21.95, 53.98),
                    ("Hermitage", 27.3, 55.3), ("Hermitage", 28.6, 52.15), ("Hermitage", 31.3, 54.35), ("Hermitage", 22.5, 57.0)],
    "pagan-altar": [("Rambynas", 21.98, 55.105), ("Romowe", 21.68, 54.45), ("Birute's Hill", 21.10, 55.92), ("Old Altar", 23.72, 54.97), ("Kukaveitis", 24.98, 54.92), ("Kernave", 24.85, 54.89),
                    ("Sacred Grove", 23.45, 55.80),
                    ("Perun's Oak", 24.6, 52.45), ("Elks' Hill", 22.95, 56.85), ("Veles' Stone", 29.4, 55.0), ("Thunder Hill", 25.9, 56.75)],
    "sabbat-site": [("Galtgarben", 20.24, 54.82), ("Satrija", 22.57, 55.86), ("Hexenmoor", 21.55, 54.22), ("Bald Hill", 25.80, 54.75),
                    ("Lysaya Hill", 27.4, 54.18), ("Bald Hill", 30.95, 54.7), ("Blauberg", 25.3, 56.95), ("Bald Hill", 25.1, 52.4)],
    "village": [("Rudau", 20.53, 54.86), ("Germau", 20.05, 54.83), ("Schaaken", 20.68, 54.88), ("Frauenburg", 19.70, 54.345), ("Tolkemit", 19.55, 54.31),
                ("Friedland", 21.02, 54.45), ("Zinten", 20.28, 54.45), ("Creuzburg", 20.48, 54.50), ("Mehlsack", 20.13, 54.25), ("Wormditt", 20.14, 54.11),
                ("Guttstadt", 20.40, 53.99), ("Bischofsburg", 20.96, 53.86), ("Sensburg", 21.31, 53.855), ("Mohrungen", 19.93, 53.92), ("Saalfeld", 19.63, 53.85),
                ("Heydekrug", 21.52, 55.35), ("Prökuls", 21.40, 55.56), ("Norkitten", 21.52, 54.60), ("Gumbinnen", 22.20, 54.58), ("Goldap", 22.32, 54.32),
                ("Palanga", 21.10, 55.89), ("Kretinga", 21.26, 55.87), ("Telsiai", 22.25, 55.98), ("Luoke", 22.52, 55.89), ("Siauliai", 23.32, 55.93),
                ("Taurage", 22.33, 55.25), ("Kaltinenai", 22.45, 55.56), ("Ariogala", 23.49, 55.27), ("Betygala", 23.36, 55.37), ("Vilkija", 23.59, 55.07),
                ("Seta", 24.25, 55.28), ("Krekenava", 24.10, 55.55), ("Panevezys", 24.37, 55.73), ("Rokiskis", 25.58, 55.96), ("Anyksciai", 25.11, 55.525),
                ("Moletai", 25.42, 55.23), ("Maisiagala", 25.06, 54.87), ("Nemencine", 25.50, 54.85), ("Svencionys", 26.12, 55.13), ("Birstonas", 24.05, 54.61),
                ("Eisiskes", 25.00, 54.17), ("Halsany", 26.01, 54.26), ("Iwye", 25.78, 53.93), ("Skidel", 24.25, 53.59), ("Seirijai", 23.82, 54.23),
                ("Augustow", 22.95, 53.86), ("Aukstadvaris", 24.53, 54.58), ("Salcininkai", 25.39, 54.31),
                ("Goniadz", 22.74, 53.49), ("Ostroleka", 21.57, 53.085), ("Tykocin", 22.77, 53.205), ("Gilgenburg", 19.99, 53.43),
                ("Rypin", 19.41, 53.065), ("Sierpc", 19.67, 52.855), ("Mir", 26.47, 53.45), ("Dubrovna", 30.68, 54.575),
                ("Streshin", 30.12, 52.72), ("David-Gorodok", 27.22, 52.055), ("Radoshkovichi", 27.24, 54.155), ("Nevel", 29.93, 56.02),
                ("Smorgon", 26.395, 54.48), ("Vileika", 26.92, 54.49), ("Hlybokaye", 27.69, 55.14), ("Casniki", 29.17, 54.86),
                ("Cereja", 29.33, 54.62), ("Tolochin", 29.69, 54.41), ("Shklov", 30.29, 54.215), ("Bykhov", 30.25, 53.52),
                ("Igumen", 28.42, 53.71), ("Rakov", 27.05, 53.97), ("Koydanava", 27.155, 53.685), ("Bialowieza", 23.87, 52.7),
                ("Pruzhany", 24.46, 52.555), ("Lahishyn", 25.99, 52.34), ("Lyakhavichy", 26.265, 53.04), ("Tuckum", 23.15, 56.965),
                ("Zabeln", 22.6, 57.05), ("Frauenburg", 22.5, 56.67), ("Velizh", 31.2, 55.6), ("Rudnia", 31.1, 54.95),
                ("Cherikov", 31.38, 53.57), ("Petrikov", 28.49, 52.13), ("Zhlobin", 30.03, 52.89), ("Nur", 22.32, 52.67),
                ("Garwolin", 21.62, 51.9)],
}

# the places the stories name (docs/WORLDS.md "Stories"), with their ids: an id never changes once players have it
IDS = {"Betygala": "betygala", "Birute's Hill": "birutes-hill", "Kernave": "kernave", "Kukaveitis": "kukaveitis", "Maisiagala": "maisiagala", "Ragnit": "ragnit", "Rambynas": "rambynas", "Raven's Rest": "ravens-rest", "Satrija": "satrija", "St.Adalbert": "st-adalbert"}

# the towns that a story gives to their ruler for a time. The Order held Samogitia from the treaty of Salynas (1398), but for the years of the uprisings
CHANGES_HANDS = {"raseiniai", "varniai"}

# set by hand: Tolkemit and Frauenburg stay west of Braunsberg along the lagoon, and Segewold comes down from the edge, where the party cannot walk
SET_APART = {"Tolkemit": (7, 366), "Frauenburg": (11, 360), "Segewold": (131, 9)}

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
         ["vilnius", "Salcininkai", "lida", "navahrudak"], ["merkine", "Varena", "Eisiskes", "lida"], ["grodno", "Skidel", "lida"], ["kedainiai", "Krekenava", "Panevezys"],
         # Livonia
         ["memel", "Palanga", "libau", "Grobin", "Hasenpoth", "goldingen", "Zabeln", "Kandau", "Tuckum", "riga"], ["riga", "Dünamünde"], ["riga", "Segewold"],
         ["riga", "mitau", "Doblen", "Frauenburg 77", "goldingen"], ["riga", "Ascheraden", "kokenhusen", "Kreutzburg", "Dünaburg"],
         ["Kreutzburg", "Rositten", "Ludsen"], ["mitau", "Siauliai"], ["Dünaburg", "Braslav", "Svencionys"],
         # the Dvina and the Dnieper
         ["Dünaburg", "Drysa", "polotsk", "Ula", "vitebsk", "Rudnia", "smolensk"], ["polotsk", "Sebezh"], ["polotsk", "Nevel"], ["vitebsk", "Surazh", "Velizh"],
         ["polotsk", "Hlybokaye", "Svencionys"], ["vitebsk", "orsha"], ["orsha", "Dubrovna", "smolensk", "mstislavl", "Krichev", "Cherikov", "Propoisk"],
         ["Kreva", "Maladzyechna", "Radoshkovichi", "Zaslautis", "minsk", "borisov", "Tolochin", "orsha"], ["borisov", "Lukoml", "Casniki", "Ula"],
         ["orsha", "Shklov", "mohilev", "Bykhov", "Rogachev", "Zhlobin", "Rechitsa", "gomel"], ["mohilev", "mstislavl"], ["Propoisk", "Chechersk", "gomel"],
         ["asmena", "Smorgon", "Vileika"], ["Smorgon", "Svyrius", "Svencionys"],
         # the southern towns
         ["minsk", "Koydanava", "Mir", "navahrudak", "slonim", "volkovysk", "grodno"], ["Mir", "nesvizh", "Kletsk", "slutsk", "Bobruisk", "Rogachev"], ["minsk", "Igumen", "Bobruisk"],
         ["slonim", "Pruzhany", "kobrin", "brest", "Kamenets", "bielsk", "Suraz", "grodno"], ["kobrin", "pinsk", "David-Gorodok", "Turov", "Petrikov", "mozyr", "Rechitsa"],
         ["slutsk", "Kopyl"], ["pinsk", "Lahishyn", "Kletsk"],
         # Mazovia
         ["brest", "Mielnik", "Drohiczyn", "Liw", "warsaw"], ["bielsk", "Drohiczyn"], ["warsaw", "pultusk", "Ostroleka", "lomza", "Wizna", "Goniadz", "Rajgrod", "Augustow"],
         ["warsaw", "Czerwinsk", "plock", "Sierpc", "Rypin", "strasburg", "Osterode"], ["pultusk", "Ciechanow", "Soldau", "neidenburg", "allenstein"], ["warsaw", "Czersk"],
         ["Wizna", "Tykocin", "Suraz"]]

# longitude, latitude, reach in degrees, how much more wood, how much more marsh
LAND = [(22.55, 54.35, 1.0, .50, .06), (22.7, 53.7, .9, .45, .12), (23.4, 54.1, .6, .35, .02), (22.3, 54.95, .5, .30, .05), (22.0, 55.5, .6, .18, .10),
        (24.5, 54.15, .55, .42, .02), (21.6, 53.7, .5, .30, .05), (21.45, 55.18, .3, .05, .40), (24.9, 53.6, .5, .15, .15), (23.0, 55.75, .5, .10, .12),
        (26.0, 55.4, .7, .22, .06), (25.0, 55.9, .7, .12, .12), (20.9, 54.35, .9, -.18, -.05), (20.2, 54.8, .6, -.10, 0), (19.5, 54.1, .6, -.25, .10),
        (23.9, 55.45, .6, -.25, 0), (25.3, 54.7, .45, -.05, 0), (24.0, 54.9, .35, -.05, 0), (25.7, 53.8, .6, -.08, 0),
        # the Pripet marshes; the great forest of Bialowieza; the woods before Smolensk; Livonia; Mazovia
        (25.3, 52.35, .9, .02, .22), (26.8, 52.3, 1.0, .02, .30), (28.4, 52.3, 1.0, .06, .26), (29.6, 52.6, .7, .12, .12), (23.9, 52.75, .5, .45, .04),
        (31.3, 55.1, 1.0, .25, .08), (29.3, 54.6, .9, .16, .06), (28.6, 53.6, .7, .20, .10), (30.6, 53.4, .8, .05, .02), (29.0, 56.2, 1.0, .15, .12),
        (26.6, 56.7, .6, .05, .25), (25.0, 56.3, .6, .18, .06), (22.4, 57.0, .7, .15, .04), (23.7, 56.5, .5, -.22, 0), (28.7, 55.3, .5, -.08, 0),
        (21.6, 53.2, .6, .25, .06), (20.6, 52.6, 1.0, -.20, 0), (26.9, 53.5, .7, -.12, 0), (32.0, 54.0, .6, -.05, 0)]


def inside(polygon, x, y):
    odd = False
    for (x1, y1), (x2, y2) in zip(polygon, polygon[1:] + polygon[:1]):
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1) + x1:
            odd = not odd
    return odd


def noise(x, y, size, salt):
    """Smooth, repeatable noise from 0 to 1."""
    y -= TOP
    def at(i, j):
        n = (i * 374761393 + j * 668265263 + salt * 982451653) & 0xFFFFFFFF
        n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
        return ((n ^ (n >> 16)) & 0xFFFF) / 0xFFFF
    u, v = x / size, y / (size * 3)
    i, j = math.floor(u), math.floor(v)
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
            lon, lat = WEST + (x + (y % 2) / 2) / 23, NORTH - (y - TOP) / 125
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
            if grid[y][x] == "%" and 21.2 < WEST + x / 23 < 21.7 and 55.0 < NORTH - (y - TOP) / 125 < 55.4 and noise(x, y, 2, 6) > .45:
                grid[y][x] = "m"

    def flow(points, mark):
        if not points:
            return
        for x, y in line(points):
            if on_map(x, y) and grid[y][x] not in ("~", "="):
                grid[y][x] = mark
    for river in GEOGRAPHY["rivers"] + [dict(name="", at=s) for s in STREAMS]:
        at = [tuple(p) for p in river["at"]]
        flow(at, "-")
        if river["name"] in GREAT:
            flow([p for p in at if GREAT[river["name"]](*p)], "=")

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


def crowds(kind, at, other):
    """Whether stepping onto a place at one square may open the other: the game takes the first place in its list that is near enough,
    not the nearest, and looks four squares around on a village's ground and one square around on any other place's."""
    reach = 4 if kind == "village" else 1
    return at[0] - reach - 1 <= other[0] <= at[0] + reach + 1 and at[1] - reach <= other[1] <= at[1] + reach + 1


def move_apart(cities, places, spots):
    """Moves places that stand too close together, the shortest way first, each to a free square. The terrain stays: a place on a road stays on it."""
    grid = (OUT / "map.txt").read_text(encoding="utf-8").splitlines()
    roads, dry = "+fH", ".;,:_glsStT"
    stops = {s for road in ROADS for s in road}
    kinds = {key: kind for kind, _, key in places}
    towns = [(c["x"], c["y"]) for c in cities]
    taken = {(sx, sy) for x, y in towns for sx in range(x - 1, x + 2) for sy in range(y - 1, y + 2)} | {tuple(c["exit"]) for c in cities}

    def crowded(key, at):
        """What a place would stand too close to at a square."""
        return [t for t in towns if crowds(kinds[key], at, t)] + [k for k in kinds if k != key and (crowds(kinds[key], at, spots[k]) or crowds(kinds[k], spots[k], at))]

    def way_out(key):
        """The nearest free square for a place: how far, which and where."""
        x, y = spots[key]
        on_road = key in stops and any(grid[b][a] in roads for a, b in [(x, y)] + around(x, y) if on_map(a, b))
        near = sorted((math.hypot(a - x, (b - y) / 4), a, b) for a in range(x - 7, x + 8) for b in range(y - 20, y + 21)
                      if on_map(a, b) and grid[b][a] in (roads if on_road else dry) and (a, b) not in taken)
        return next(((far, key, (a, b)) for far, a, b in near if not crowded(key, (a, b))), (math.inf, key, None))

    spots.update((key, at) for key, at in SET_APART.items())
    while close := {k for key in kinds if (by := crowded(key, spots[key])) for k in [key, *by] if k in kinds}:
        far, key, to = min(map(way_out, sorted(close)))
        if to is None:
            sys.exit(f"no free square for any of {sorted(close)}")
        print(f"{key}: {spots[key]} -> {to}")
        spots[key] = to


def main():
    cities = []
    for id_, name, lon, lat, like, size, docks, leader, ruler, description, names in CITIES:
        x, y = cell(lon, lat)
        cities.append(dict(id=id_, name=name, like=like, x=x, y=y, exit=None, size=size, docks=docks, description=description,
                           names=dict(leader=leader, ruler=ruler, **names)) | ({"changesHands": True} if id_ in CHANGES_HANDS else {}))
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
    move_apart(cities, places, spots)
    places = [dict(name=name, kind=kind, x=spots[key][0], y=spots[key][1]) | ({"id": IDS[key]} if key in IDS else {}) for kind, name, key in places]

    world = dict(about="Prussia, Livonia and the Grand Duchy of Lithuania around 1400: a first draft. Made by tools/worlds/draw_lithuania.py; the terrain may be touched up by hand (docs/WORLDS.md).",
                 id="lithuania", number=2, name="Prussia and Lithuania", map="map.txt", crossings=[dict(city="koenigsberg", homeCity=39)])
    head = json.dumps(world, ensure_ascii=False, indent=2)[:-2]

    def rows(items):
        return ",\n".join("    " + json.dumps(i, ensure_ascii=False) for i in items)
    (OUT / "world.json").write_text(f'{head},\n  "cities": [\n{rows(cities)}\n  ],\n  "places": [\n{rows(places)}\n  ]\n}}\n', encoding="utf-8")


if __name__ == "__main__":
    main()
