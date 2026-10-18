"""Reproduce the clearer revision-2 Bent Ribbon board after campaign authoring."""
import sys,json,random
from pathlib import Path
sys.dont_write_bytecode=True;sys.path.insert(0,str(Path(__file__).resolve().parent))
import generate_levels_231_270 as g
root=g.ROOT;rng=random.Random(2272026)
used={g.base.canonical(d['regions'],d['size']) for p in (root/'Assets/Resources/QueensLevels').glob('*.json') if (d:=json.loads(p.read_text()))['id']!=227}
seed=json.loads((root/'Assets/Resources/QueensLevels/level_225.json').read_text())
for attempt in range(150000):
 reg=seed['regions'][:];sol=seed['solution'];before=reg[:]
 for _ in range(rng.randint(20,50)):
  c=rng.randrange(49)
  if c in sol:continue
  opts=[reg[v] for v in g.base.neighbors(c,7) if reg[v]!=reg[c]]
  if not opts:continue
  old=reg[c];reg[c]=rng.choice(opts)
  if len(g.components([i for i,v in enumerate(reg) if v==old],7))!=1:reg[c]=old
 if sum(a!=b for a,b in zip(before,reg))<7:continue
 steps=g.solve(reg,7)
 if not steps or len(steps)>17 or not g.previous.matches(227,reg,7,steps):continue
 if any(s.get('technique')=='line-pair' for s in steps):continue
 if g.base.canonical(reg,7) in used:continue
 p=root/'Assets/Resources/QueensLevels/level_227.json';d=json.loads(p.read_text());d.update(revision=2,regions=reg,solution=sol);p.write_text(json.dumps(d,indent=2)+'\n')
 g.previous.write_docs()
 print('Repaired 227: revision 2,',len(steps)-7,'exclusions,',attempt,'attempts',flush=True);break
else:raise RuntimeError('No repair candidate')
