"""Run from repository root with Python 3.10+."""
from pathlib import Path
import json, re, sys, graphlib, csv
root = Path('Assets/Game')
assemblies = [json.loads(p.read_text()) for p in root.rglob('*.asmdef')]
graph = {a['name']: {r for r in a['references'] if r.startswith('Foundation.')} for a in assemblies}
assert len(graph) == len(assemblies)
assert all(deps <= graph.keys() for deps in graph.values())
assert not graph['Foundation.Core']
list(graphlib.TopologicalSorter(graph).static_order())
for scene in ('Bootstrap','Gameplay'):
    path = Path('Assets/Scenes/'+scene+'.unity')
    assert path.exists()
    assert Path(str(path)+'.meta').read_text().splitlines()[1] in Path('ProjectSettings/EditorBuildSettings.asset').read_text()
assert (root/'Bootstrap/Session.cs.meta').read_text().splitlines()[1] in Path('Assets/Scenes/Bootstrap.unity').read_text()
rows = [line.split('|') for line in (root/'UI/Resources/English.txt').read_text(encoding='utf8').splitlines()]
assert all(len(r)==3 and all(r) for r in rows)
keys = {r[0] for r in rows}
assert len(keys)==len(rows)
used = set(re.findall(r'["\']([a-z]+\.[a-z]+)["\']', (root/'UI/LoadingView.cs').read_text()))
used |= set(Path('Tools/scenarios.txt').read_text().split())
assert keys == used, (keys-used,used-keys)
for key,text,note in rows:
    assert re.fullmatch('[a-z]+(?:[.][a-z]+)+',key)
    assert not re.search(r'Exception|TODO|https?://|[A-Z]:\\|HTTP|[{}](?!0:N0)|_',text.replace('{0:N0}',''))
    assert text.count('{0:N0}') == int(key.startswith('save.slots.'))
if '--extract' in sys.argv:
    Path('Results').mkdir(exist_ok=True)
    with open('Results/English.csv','w',encoding='utf-8-sig',newline='') as f:
        writer = csv.writer(f)
        writer.writerow(['id','English','context'])
        writer.writerows(rows)
print(len(graph),'acyclic assemblies, scene links and',len(keys),'messages OK')
