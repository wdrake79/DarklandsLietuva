"""What the 42 towns of the extended map need besides their square: the town of the game each is like (its number in the player's own copy), ports, one line about it and the names in it.
Castles, churches and events are real; inns, markets and poor quarters without a source are invented. Lords called by office where the family changed."""
SQ = dict(square='Market Square', townHall='Town Hall', market='Market')            # Polish and Ruthenian towns under German law
EL = dict(square='Market Square', townHall="Elders' House", market='Market')        # as the Ruthenian towns of the old map
K, G, MZ = 'King of Poland', 'Grand Duke Vytautas', 'Duke of Mazovia'
def t(like, desc, base, ruler, leader=None, docks=(), **n): return dict(like=like, description=desc, docks=list(docks), leader=leader, names={'ruler': ruler, **base, **n})
TOWNS = {
 'krakow': t(70, "the crowned city of Poland, with its castle on Wawel hill", SQ, 'Voivode of Krakow', docks=['sandomierz'], square='Main Market', fortress='Wawel Castle', cathedral='St.Stanislaus', church='Our Lady', market='Cloth Hall', slum='Piasek', pawnshop='Pawnshop', monastery='Dominican Friary', inn='White Eagle', mint='Royal Mint', university='Studium'),
 'sandomierz': t(73, "a walled river town on a high bank above the Vistula", SQ, 'Voivode of Sandomierz', docks=['krakow', 'kazimierz'], fortress='Royal Castle', church='Our Lady', slum="Raftsmen's Huts", monastery='Dominican Friary', inn='Opatow Gate'),
 'lublin': t(75, "a trading town on the king's road from Krakow to Lithuania", SQ, 'Starosta of Lublin', fortress='Lublin Castle', church='St.Michael', slum='Under the Castle', monastery='Dominican Friary', inn='Goat and Vine'),
 'radom': t(75, "a royal town where the lords of Poland meet", SQ, 'Starosta of Radom', fortress='Royal Castle', church='St.John', inn='Two Oaths'),
 'kielce': t(17, "the town of the Bishops of Krakow, below the Holy Cross hills", SQ, 'Canons of Kielce', church='Our Lady', inn='Tusk'),
 'opatow': t(75, "a small town on the road to Sandomierz, with an old stone church", SQ, 'Voivode of Sandomierz', leader='Bishop of Lebus', fortress="Bishop's House", church='St.Martin', inn='Stone Knight'),
 'wislica': t(75, "an old town among marshes, where King Casimir gave his laws", SQ, 'Starosta of Wislica', fortress='Royal Castle', church='Our Lady', inn='Smiling Madonna'),
 'piotrkow': t(75, "a walled town where the knights of Poland hold their assemblies", SQ, 'Starosta of Piotrkow', fortress="King's House", church='St.James', monastery='Dominican Friary', inn='Speaker'),
 'tarnow': t(75, "a hill town of the lords of Tarnow, on the road to Ruthenia", SQ, 'Voivode of Krakow', leader='Lord of Tarnow', fortress="St.Martin's Hill", church='Our Lady', inn='Star and Crescent'),
 'opoczno': t(75, "a small town with a castle of King Casimir's, on the Drzewiczka", SQ, 'Starosta of Opoczno', fortress='Royal Castle', church='St.Bartholomew', inn='Esterka'),
 'kazimierz': t(40, "a river town under a castle and a watchtower, on the Vistula", SQ, 'Starosta of Kazimierz', docks=['sandomierz', 'warsaw'], fortress='Royal Castle', church='St.John', slum="Raftsmen's Huts", inn='Rooster'),
 'rzeszow': t(75, "a young town on the Wislok, on the road from Krakow to Lwow", SQ, 'Starosta of Ruthenia', leader='Lord of Rzeszow', fortress='Old Castle', church='St.Stanislaus', inn='Two Wells'),
 'jaroslaw': t(75, "a town above the San, known for its fairs", SQ, 'Starosta of Ruthenia', leader='Lord of Jaroslaw', fortress='Castle Hill', church='Our Lady', inn='Fair Day'),
 'przemysl': t(14, "an old hill city on the San, with a bishop for each of two rites", SQ, 'Starosta of Przemysl', fortress='Casimir Castle', cathedral='St.John', church='St.Peter', slum='Across the San', monastery='Franciscan Friary', inn='Black Bear'),
 'lwow': t(14, "the great market of Ruthenia, of Germans, Poles, Armenians and Jews", SQ, 'Starosta of Ruthenia', fortress='High Castle', cathedral='Our Lady', church='St.John', slum='Zhovkva Suburb', pawnshop='Pawnshop', monastery='Dominican Friary', inn='Golden Lion'),
 'chelm': t(14, "a town on a hill of white chalk, with a famous icon of Our Lady", SQ, 'Starosta of Chelm', fortress='Castle Mound', cathedral='Our Lady', church='All Saints', slum='Chalk Pits', monastery='Dominican Friary', inn='White Bear'),
 'krasnystaw': t(75, "a new royal town between ponds on the Wieprz", SQ, 'Starosta of Chelm', fortress='Royal Castle', church='Holy Trinity', inn='Carp'),
 'hrubieszow': t(75, "a small town between two arms of the Huczwa", SQ, 'Starosta of Chelm', fortress='Royal Manor', church='Our Lady', monastery='Dominican Friary', inn='Garland'),
 'parczew': t(75, "a border town where the lords of Poland and Lithuania meet", SQ, 'Starosta of Lublin', fortress='Royal Manor', church='St.John', inn='Two Crowns'),
 'rawa': t(75, "a town with a brick castle of the dukes of Mazovia", SQ, K, fortress='Ducal Castle', church='St.Peter', inn='Red Tower'),
 'luboml': t(75, "a small town among woods and lakes, on the road to Lithuania", SQ, 'Starosta of Chelm', fortress='Royal Manor', church='Holy Trinity', inn='Lake Reed'),
 'horodlo': t(75, "a small castle town on the Bug, between Poland and Volhynia", SQ, K, fortress='Castle Mound', church='Our Lady', inn='Boar and Ferry'),
 'belz': t(75, "an old princely town among wet meadows", SQ, K, fortress='Wooden Castle', church='Our Lady', monastery='Dominican Friary', inn='Water Meadow'),
 'sokal': t(75, "a small town on the Bug, named for the falcon", SQ, K, fortress='Castle Mound', church='St.Michael', inn='Falcon and Glove'),
 'volodymyr': t(14, "the old capital of Volhynia, that kings once ruled from", EL, K, fortress='Earth Rampart', cathedral='Dormition', church='St.Basil', slum='Luha Meadows', monastery='Holy Apostles', inn='Old Prince'),
 'lutsk': t(14, "the Grand Duke's chief city in Volhynia, behind three high towers", EL, K, fortress="Lubart's Castle", cathedral='St.John', church='St.Demetrius', slum='Styr Island', pawnshop='Pawnshop', monastery='Dominican Friary', inn='Three Towers'),
 'kremenets': t(75, "a town in a deep valley under a castle on a steep rock", EL, K, fortress='Rock Castle', church='St.Nicholas', inn='Flint and Steel'),
 'dubno': t(75, "a castle town of the princes of Ostroh, in a bend of the Ikva", EL, G, fortress='Wooden Castle', church='Holy Saviour', inn='Oak and Acorn'),
 'ostroh': t(14, "the seat of the Princes of Ostroh, on a hill above the Horyn", EL, G, fortress='Stone Tower', cathedral='Epiphany', church='St.Nicholas', slum='Horyn Bank', monastery='Dominican Friary', inn='Archer and Star'),
 'zaslav': t(75, "a small town of the Ostroh princes on the upper Horyn", EL, G, fortress='Old Castle', church='St.John', inn='Two Banks'),
 'dubrovytsia': t(75, "a princely town in the woods on the lower Horyn", EL, G, fortress='Wooden Castle', church='Our Lady', inn='Oak Raft'),
 'korets': t(75, "a border town with a castle above the Korchyk", EL, G, fortress='Korets Castle', church='St.Nicholas', inn='Ravine Bridge'),
 'kiev': t(72, "the mother of the cities of Rus, still half in ruins", EL, 'Prince of Kiev', docks=['mohilev', 'chernihiv'], square='Market Square', fortress='Wooden Castle', cathedral='St.Sophia', church='Pyrohoshcha', market='Podil Market', slum="Potters' Quarter", pawnshop='Pawnshop', monastery='Caves Monastery', inn='Golden Gate'),
 'zhytomyr': t(75, "a castle town on the Teteriv, near the edge of the steppe", EL, 'Prince of Kiev', fortress='Wooden Castle', church='Holy Saviour', inn='Rye Sheaf'),
 'ovruch': t(75, "an old town in the forests north of Kiev, where Prince Oleg fell", EL, 'Prince of Kiev', fortress='Castle Mound', church='St.Basil', inn='Red Stone'),
 'chernihiv': t(4, "an old princely city of white churches above the Desna", EL, 'Prince of Severia', docks=['kiev', 'novhorod-siversky'], fortress='Old Rampart', cathedral='Holy Saviour', church='Good Friday', slum='Desna Meadows', monastery='Yelets Monastery', inn='Black Tomb'),
 'pereiaslav': t(75, "an old border city, small now, facing the open steppe", EL, 'Prince of Kiev', fortress='Old Rampart', church='St.Michael', inn='Last Hearth'),
 'novhorod-siversky': t(4, "an old princely seat on the high bank of the Desna", EL, G, leader='Prince of Severia', docks=['chernihiv'], fortress='Castle Hill', cathedral='Dormition', church='St.Nicholas', slum='Ferry Huts', monastery='Holy Saviour', inn="Igor's Horse"),
 'starodub': t(75, "a princely town in the woods of Severia, named for an old oak", EL, G, fortress='Castle Mound', church='Nativity', inn='Old Oak'),
 'roslavl': t(75, "a small border town on the road from Smolensk to Severia", EL, 'Prince of Smolensk', fortress='Castle Mound', church='Holy Saviour', inn='Bear and Bees'),
 'bely': t(75, "a border castle in the forests north of Smolensk", EL, 'Prince of Smolensk', fortress='Wooden Castle', church='St.Peter', inn='White Fox'),
 'toropets': t(75, "an old town on a lake, where Alexander Nevsky was married", EL, 'Prince of Smolensk', fortress='Old Rampart', church='St.George', inn='Wedding Cup'),
}
# old towns whose ships now go on to the new ones
DOCKS = {'warsaw': 'kazimierz', 'mohilev': 'kiev'}
# old towns whose model lacks what the town is said to have: a cathedral that cannot be entered (Riga, Polotsk, Vitebsk, Smolensk, Brest, Minsk), a harbour that is not there
# (Orsha, Mohilev) or has no ships (Minsk), a cathedral without a name (Kokenhusen). The first draft had these mistakes.
LIKE = {'riga': 39, 'polotsk': 38, 'smolensk': 38, 'vitebsk': 4, 'brest': 81, 'minsk': 14, 'orsha': 40, 'mohilev': 40, 'kokenhusen': 45}
def fill(w):
    c = {x['id']: x for x in w['cities']}
    assert {i for i, x in c.items() if 'like' not in x or i in TOWNS} == set(TOWNS)
    for i, d in TOWNS.items():
        x = c[i]; x.update(like=d['like'], docks=d['docks'], description=d['description'])
        x['names'] = {'leader': d['leader'] or x['names']['leader'], **d['names']}
    for i, n in LIKE.items(): c[i]['like'] = n
    for i, port in DOCKS.items():
        if port not in c[i]['docks']: c[i]['docks'] = c[i]['docks'] + [port]
    for i, x in c.items():
        for port in x['docks']: assert i in c[port]['docks'] or i not in TOWNS and port not in TOWNS, (i, port)
