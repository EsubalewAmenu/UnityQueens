"""Author 365 distinct daily boards; freeze the campaign and verify all solutions."""
import sys,json,random,itertools,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_311_350 as g
root=g.ROOT;dest=root/'Assets/Resources/QueensDaily';dest.mkdir(exist_ok=True)
used={g.base.canonical(d['regions'],d['size']) for p in (root/'Assets/Resources/QueensLevels').glob('*.json') if (d:=json.loads(p.read_text()))}
seeds=[d for p in (root/'Assets/Resources/QueensLevels').glob('*.json') if (d:=json.loads(p.read_text()))['size']==6]
for id in range(1,366):
 p=dest/f'daily_{id:03d}.json'
 if p.exists():
  d=json.loads(p.read_text());used.add(g.base.canonical(d['regions'],6));continue
 rng=random.Random(2026102000+id*853)
 for attempt in range(50000):
  seed=rng.choice(seeds);reg=seed['regions'][:];sol=seed['solution'];fixed=set(sol)
  for _ in range(rng.randint(20,70)):
   c=rng.randrange(36)
   if c in fixed:continue
   opts=[reg[v] for v in g.base.neighbors(c,6) if reg[v]!=reg[c]]
   if not opts:continue
   old=reg[c];reg[c]=rng.choice(opts)
   if len(g.components([j for j,v in enumerate(reg) if v==old],6))!=1:reg[c]=old
  if sum(a!=b for a,b in zip(reg,seed['regions']))<6:continue
  steps=g.solve(reg,6)
  if not steps or not 2<=len(steps)-6<=12:continue
  key=g.base.canonical(reg,6)
  if key in used:continue
  if sum(len({reg[r*6+c] for r,c in enumerate(perm)})==6 for perm in g.PERMS[6])!=1:continue
  used.add(key)
  p.write_text(json.dumps(dict(id=id,revision=1,title='Daily Kingdom',size=6,regions=reg,solution=sol,givens=[],tutorial=False,introduction='A fresh daily kingdom. One queen per row, column, and color.'),indent=2)+'\n')
  p.with_suffix('.json.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens/daily/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  break
 else:raise RuntimeError(f'Daily {id} authoring failed')
 if id%50==0:print('Authored daily boards:',id,flush=True)
seen={g.base.canonical(d['regions'],d['size']) for p in (root/'Assets/Resources/QueensLevels').glob('*.json') if (d:=json.loads(p.read_text()))}
for p in sorted(dest.glob('*.json')):
 d=json.loads(p.read_text());reg=d['regions'];solutions=[]
 for perm in itertools.permutations(range(6)):
  if any(abs(perm[r]-perm[r-1])<=1 for r in range(1,6)):continue
  cells=[r*6+c for r,c in enumerate(perm)]
  if len({reg[c] for c in cells})==6:solutions.append(cells)
 steps=g.solve(reg,6);assert solutions==[d['solution']] and steps and 2<=len(steps)-6<=12
 key=g.base.canonical(reg,6);assert key not in seen;seen.add(key)
 assert not d['tutorial'] and not d['givens'] and len(reg)==36
 for k in range(6):assert len(g.components([c for c,v in enumerate(reg) if v==k],6))==1
assert len(list(dest.glob('*.json')))==365
(root/'Docs/daily-authoring-validation.txt').write_text('PASS: 365 connected 6×6 daily boards; exactly one independently enumerated solution each, rule-based hint finish, 2–12 exclusions, and no layouts duplicated under rotation, reflection, or color relabeling with each other or the campaign.\n')
print('PASS: 365 daily boards independently verified.')
