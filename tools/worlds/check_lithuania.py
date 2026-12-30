"""Has every town of the eastern map the harbour, castle and cathedral that its names and ports promise? What a town has comes from the town of the game it is
like, so this needs the player's own copy.   python3 tools/worlds/check_lithuania.py <game folder>"""
import json, pathlib, struct, sys
d = (pathlib.Path(sys.argv[1]) / 'DARKLAND.CTY').read_bytes(); bad = 0
w = json.loads((pathlib.Path(__file__).resolve().parents[2] / 'worlds/lithuania/world.json').read_text(encoding='utf-8'))
for i, c in enumerate(w['cities']):
    b = struct.unpack('<H', d[1 + 622 * c['like'] + 0x5e:][:2])[0]
    for what, bit, has in (('harbour', 0x800, bool(c['docks'])), ('castle', 4, 'fortress' in c['names']), ('cathedral', 0x10, 'cathedral' in c['names'])):
        if bool(b & bit) != has: bad += 1; print(i, c['id'], what, 'in the model' if b & bit else 'only in the names')
    for k in ('leader', 'ruler', 'square', 'townHall', 'church', 'market', 'inn'):
        if k not in c['names']: bad += 1; print(c['id'], 'has no', k)
print('towns that do not fit:', bad)
