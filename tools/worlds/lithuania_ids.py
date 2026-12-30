"""The fixed ids of the eastern map's towns and places (lithuania_ids.json). Every one has its own id, never changed and never used again.
lithuania_ids.json is a register: only add to it. A place taken out of the map stays in it, marked "retired". To rename a place, change "name" here and in the map, not "id"."""
import json, math, re, unicodedata
from collections import Counter
def plain(name):
    s = unicodedata.normalize('NFKD', name.replace('ß', 'ss').replace('ł', 'l').replace('Ł', 'L')).encode('ascii', 'ignore').decode().lower().replace("'", '')
    return re.sub('[^a-z0-9]+', '-', s).strip('-')
def give(world, path, retired=()):
    """Puts the registered id on every place, registers new towns and places, and marks those taken out."""
    reg = json.load(open(path, encoding='utf-8')) if path.exists() else []
    used = {r['id'] for r in reg}; free = [r for r in reg if r['kind'] != 'town' and not r.get('retired')]; new = []
    def register(id_, kind, p, **more):
        if id_ in used: raise SystemExit(f'the id {id_} is already used: {p["name"]} needs another')
        used.add(id_); reg.append(dict(id=id_, kind=kind, name=p['name'], x=p['x'], y=p['y'], **more)); new.append(id_)
    towns = {r['id']: r for r in reg if r['kind'] == 'town'}
    for c in world['cities']:
        if c['id'] in towns: towns.pop(c['id']).update(x=c['x'], y=c['y'])
        else: register(c['id'], 'town', c)
    if left := [i for i, r in towns.items() if not r.get('retired')]: raise SystemExit(f'towns gone from the map without being retired: {left}')
    many = Counter(p['name'] for p in world['places']); waiting = []
    # nearest pairs first, so that places of the same name (Lair, Cave) keep their own ids when one moves
    pairs = sorted(((math.hypot(p['x'] - r['x'], (p['y'] - r['y']) / 4), i, j) for i, p in enumerate(world['places']) for j, r in enumerate(free) if (p['name'], p['kind']) == (r['name'], r['kind'])))
    mine, done = {}, set()
    for far, i, j in pairs:
        if i not in mine and j not in done:
            if far > 12: raise SystemExit(f'{free[j]["id"]} would jump {far:.0f} squares: move it in lithuania_ids.json by hand if that is meant')
            mine[i] = free[j]; done.add(j)
    if left := [r['id'] for j, r in enumerate(free) if j not in done]: raise SystemExit(f'places gone from the map without being retired: {left}')
    for i, p in enumerate(world['places']):
        if i in mine: mine[i].update(x=p['x'], y=p['y']); p['id'] = mine[i]['id']; continue
        if 'id' not in p:
            base = plain(p['name']); p['id'] = base
            if many[p['name']] > 1 or base in used: p['id'] = next(f'{base}-{n}' for n in range(1, 999) if f'{base}-{n}' not in used)
        register(p['id'], p['kind'], p)
    for p in retired:
        if not any(r['name'] == p['name'] and r['kind'] == p['kind'] and r.get('retired') for r in reg): register(plain(p['name']), p['kind'], p, retired=True)
    path.write_text('[\n' + ',\n'.join('  ' + json.dumps(r, ensure_ascii=False) for r in reg) + '\n]\n', encoding='utf-8')
    all_ = [c['id'] for c in world['cities']] + [p['id'] for p in world['places']]
    assert len(set(all_)) == len(all_) and all(re.fullmatch('[a-z][a-z0-9-]*', i) for i in all_)
    print('ids', len(all_), 'registered', len(reg), 'new this time', len(new))
def room(world):
    """Villages with anything inside five columns and four rows, where the game may open the neighbour instead (the 1992 rule, OverlandTravel.PlaceAt)."""
    P = [(c['name'], c['x'], c['y']) for c in world['cities']] + [(p['name'], p['x'], p['y']) for p in world['places']]
    bad = [(v['name'], n) for v in world['places'] if v['kind'] == 'village' for n, x, y in P if (x, y) != (v['x'], v['y']) and abs(x - v['x']) <= 5 and abs(y - v['y']) <= 4]
    if bad: raise SystemExit(f'too close to a village: {bad}')
    print('every village has room around it')
