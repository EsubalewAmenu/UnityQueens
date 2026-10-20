"""Replace the lengthy Long Return opening with a shorter verified row triple."""
import sys,json,random
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_311_350 as g
root=g.ROOT
current=json.loads((root/'Assets/Resources/QueensLevels/level_339.json').read_text())
if current['revision']>=2:
 steps=g.solve(current['regions'],8)
 assert steps and len(steps)<=22 and g.matches(339,current['regions'],8,steps)
 print('Level 339 already uses the verified shorter revision.');sys.exit(0)
rng=random.Random(33920261018)
used={g.base.canonical(d['regions'],d['size']) for p in (root/'Assets/Resources/QueensLevels').glob('*.json') if (d:=json.loads(p.read_text()))['id']!=339}
seeds=[json.loads((root/f'Assets/Resources/QueensLevels/level_{i}.json').read_text()) for i in [329,331,334,339]]
for attempt in range(300000):
 if attempt and attempt%5000==0:print('Searching clearer 339:',attempt,flush=True)
 seed=rng.choice(seeds);reg=seed['regions'][:];sol=seed['solution'];fixed=set(sol)
 for _ in range(rng.randint(30,95)):
  c=rng.randrange(64)
  if c in fixed:continue
  opts=[reg[v] for v in g.base.neighbors(c,8) if reg[v]!=reg[c]]
  if not opts:continue
  old=reg[c];reg[c]=rng.choice(opts)
  if len(g.components([i for i,v in enumerate(reg) if v==old],8))!=1:reg[c]=old
 if sum(a!=b for a,b in zip(reg,seed['regions']))<8:continue
 steps=g.solve(reg,8)
 if not steps or len(steps)>22 or next(i for i,s in enumerate(steps) if s['action']=='queen')>6:continue
 if not g.matches(339,reg,8,steps) or g.base.canonical(reg,8) in used:continue
 assert sum(len({reg[r*8+c] for r,c in enumerate(p)})==8 for p in g.PERMS[8])==1
 p=root/'Assets/Resources/QueensLevels/level_339.json';d=json.loads(p.read_text());d.update(revision=2,regions=reg,solution=sol)
 p.write_text(json.dumps(d,indent=2)+'\n');g.write_docs()
 print('Revision 2:',len(steps)-8,'exclusions; first queen after',next(i for i,s in enumerate(steps) if s['action']=='queen'),'exclusions;',attempt,'attempts',flush=True);break
else:raise RuntimeError('No clearer revision found')
