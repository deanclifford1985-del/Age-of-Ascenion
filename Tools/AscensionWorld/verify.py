"""Check the actual JSON imported by Unity. Uses only the Python standard library."""
from pathlib import Path
import heapq
import json
from collections import Counter

MAPS = Path(__file__).resolve().parents[2] / 'Assets' / 'AscensionWorld' / 'Resources'


def distances(cost, n, start):
    best = [float('inf')] * len(cost)
    best[start] = 0
    todo = [(0, start)]
    while todo:
        value, i = heapq.heappop(todo)
        if best[i] < value:
            continue
        for j in (i - 1, i + 1, i - n, i + n):
            if not 0 <= j < len(cost) or abs(i % n - j % n) > 1 or not cost[j]:
                continue
            new = value + cost[j]
            if new < best[j]:
                best[j] = new
                heapq.heappush(todo, (new, j))
    return best


def check(slot):
    m = json.loads((MAPS / f'AOAMap{slot}.json').read_text())
    n = m['n']
    assert n == 161 and m['lake'] == (slot == 12)
    for key in ['tiles', 'cost', 'height', 'soil']:
        values = m[key]
        assert len(values) == n*n and values == values[::-1], key
    costs = m['cost']
    assert all((t in (0, 5)) == (c > 0) for t, c in zip(m['tiles'], costs))
    start = m['home'] * n + 22
    assert costs[start] > 0
    west = distances(costs, n, start)
    east = distances(costs, n, len(costs) - 1 - start)
    assert west == east[::-1], 'travel mismatch'
    assert west[-1-start] < float('inf')
    points = {(s['x'], s['z'], s['k']) for s in m['sites']}
    assert len(points) == len(m['sites'])
    assert points == {(n-1-x, n-1-z, kind) for x, z, kind in points}
    counts = Counter(kind for x, z, kind in points)
    assert all(counts[k] == 2 for k in ('Chest', 'Crypt', 'Fish', 'Refugees', 'Ruins', 'Berries', 'Stone'))
    assert counts['Gold'] == counts['Deer'] == 4
    for x, z, kind in points:
        i = z*n + x
        assert 0 <= x < n and 0 <= z < n and west[i] < float('inf')
        if kind == 'Fish':
            assert any(m['tiles'][j] in (4,5) for j in [i-1,i+1,i-n,i+n] if 0 <= j < n*n and abs(j%n-x)<=1)
    if m['lake']:
        assert (80, 80, 'Island') in points
        assert all(costs[z*n+x] > 0 for x in range(72,89) for z in range(72,89))
        assert all(m['tiles'][80*n+x] == 5 for x in (60,100))
    return m['seed']


if __name__ == '__main__':
    if not __debug__:
        raise RuntimeError('Use normal Python with assertions enabled')
    for i in range(1, 13):
        print('Verified slot', i, 'seed', check(i))
