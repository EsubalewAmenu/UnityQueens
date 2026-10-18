"""Verified authoring for column pairs, line pairs, and boundary deductions.
Earlier assets are frozen. --verify independently proves all new solve traces.
"""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_191_230 as previous
base=previous.base;ROOT=Path(__file__).resolve().parents[2]
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text();PERMS=previous.PERMS
edge=previous.edge;center=previous.center;dist=previous.dist
components=previous.previous.previous.components
analyze=previous.previous.previous.analyze

def touch(a,b,n):return abs(a//n-b//n)<=1 and abs(a%n-b%n)<=1

def solve(reg,n):
 rows=[sum(1<<(r*n+c) for c in range(n)) for r in range(n)]
 cols=[sum(1<<(r*n+c) for r in range(n)) for c in range(n)]
 colors=[sum(1<<i for i,v in enumerate(reg) if v==k) for k in range(n)]
 units=[('row',k,b) for k,b in enumerate(rows)]+[('column',k,b) for k,b in enumerate(cols)]+[('region',k,b) for k,b in enumerate(colors)]
 conflicts=[]
 for i in range(n*n):
  r,c=divmod(i,n);near=sum(1<<(rr*n+cc) for rr in range(max(0,r-1),min(n,r+2)) for cc in range(max(0,c-1),min(n,c+2)))
  conflicts.append(rows[r]|cols[c]|colors[reg[i]]|near)
 available=(1<<(n*n))-1;placed=0;steps=[]
 def cells(bits):return [i for i in range(n*n) if bits&(1<<i)]
 for _ in range(n*n*3):
  if placed.bit_count()==n:return steps
  remaining=[(kind,k,b,b&available) for kind,k,b in units if not b&placed]
  if any(not opts for kind,k,b,opts in remaining):return None
  single=next(((kind,k,opts.bit_length()-1) for kind,k,b,opts in remaining if opts.bit_count()==1),None)
  if single:
   kind,k,c=single;steps.append(dict(action='queen',cell=c,unit=kind,key=k));placed|=1<<c;available&=~conflicts[c];continue
  lock=None
  for color,b in enumerate(colors):
   if b&placed:continue
   opts=cells(b&available)
   if len(opts)<2:continue
   for kind,bands,coord in [('row',rows,lambda c:c//n),('column',cols,lambda c:c%n)]:
    line=coord(opts[0])
    if any(coord(c)!=line for c in opts):continue
    targets=available&bands[line]&~b
    if targets:
     c=(targets&-targets).bit_length()-1
     lock=dict(action='X',cell=c,unit=kind,key=line,region=color,technique='reservation',options=opts);break
   if lock:break
  if lock:steps.append(lock);available&=~(1<<lock['cell']);continue
  removal=None
  for kind,k,b,opts in remaining:
   options=cells(opts)
   shared=available&~b
   for option in options:shared&=conflicts[option]
   for c in cells(shared):
    color=reg[options[0]];reasons=[]
    if any(p//n==c//n for p in options):reasons.append('same row')
    if any(p%n==c%n for p in options):reasons.append('same column')
    if any(reg[p]==reg[c] for p in options):reasons.append('same color')
    if any(touch(p,c,n) for p in options):reasons.append('touching')
    tech='line-color' if kind!='region' and all(reg[p]==color for p in options) and reg[c]==color else 'touch' if all(touch(p,c,n) for p in options) else 'mixed'
    removal=dict(action='X',cell=c,unit=kind,key=k,region=color,technique=tech,options=options,reasons=reasons);break
   if removal:break
  if not removal:
   for axis in ['row','column']:
    for first in range(n):
     if colors[first]&placed:continue
     opts=cells(colors[first]&available);lines=sorted({c//n if axis=='row' else c%n for c in opts})
     if len(lines)!=2:continue
     for second in range(first+1,n):
      if colors[second]&placed:continue
      other=cells(colors[second]&available)
      if sorted({c//n if axis=='row' else c%n for c in other})!=lines:continue
      targets=[c for c in cells(available) if reg[c] not in [first,second] and (c//n if axis=='row' else c%n) in lines]
      if targets:
       removal=dict(action='X',cell=targets[0],unit=axis,key=lines[0],regions=[first,second],lines=lines,technique='pair',options=opts+other);break
     if removal:break
    if removal:break
  if not removal:
   for axis,bands in [('row',rows),('column',cols)]:
    for first in range(n):
     if bands[first]&placed:continue
     opts=cells(bands[first]&available);lines=sorted({c%n if axis=='row' else c//n for c in opts})
     if len(lines)!=2:continue
     for second in range(first+1,n):
      if bands[second]&placed:continue
      other=cells(bands[second]&available)
      if sorted({c%n if axis=='row' else c//n for c in other})!=lines:continue
      targets=[c for c in cells(available) if (c//n if axis=='row' else c%n) not in [first,second] and (c%n if axis=='row' else c//n) in lines]
      if targets:
       removal=dict(action='X',cell=targets[0],unit=axis,key=first,keys=[first,second],lines=lines,technique='line-pair',options=opts+other);break
     if removal:break
    if removal:break
  if not removal:return None
  steps.append(removal);available&=~(1<<removal['cell'])
 return None

FOCUS={231:'Separated candidate pockets still reserve two columns.',232:'A row-to-color lock precedes the column pair.',233:'Two colors form a pair beside a third compact color.',234:'An unavailable connector remains part of its color while candidates form a pair.',235:'One clear column-pair relationship and a short finish.',236:'A column pair leads to a row single and another reservation.',237:'A preparatory exclusion completes a column pair.',238:'A column pair excludes candidates from multiple other colors.',239:'A returning color loses candidates in both reserved columns.',240:'Column and row color-pairs lead to a singles finish.',241:'Two rows reserve two columns and exclude another row.',242:'A lower row pair precedes an upper-region queen.',243:'A line pair links a left-side clue to an exclusion near the opposite edge.',244:'A right-side clue forms a line pair that narrows a broad left-hand color.',245:'A visible line pair and a short singles finish.',246:'A color reservation precedes a two-row/two-column pair.',247:'The paired rows have several colors; the deduction comes from lines.',248:'A central line pair precedes an outer-color single.',249:'Separated rows form a pair with exclusions through the middle.',250:'A line pair is followed by a color reservation.',251:'Distant rows with different color compositions still form a pair.',252:'The transpose: two columns reserve two rows.',253:'A color pair and a line pair occur on the same board.',254:'Gaps between candidate columns do not invalidate the pair.',255:'A compact line pair provides a recovery puzzle.',256:'A line pair creates a color single before an all-candidate exclusion.',257:'A preparatory exclusion completes the line pair.',258:'Several colors occur across both paired rows.',259:'A line pair removes separated candidates of a long connected color.',260:'Line pair, color pair, and local touching close the chapter.',261:'All candidates of a corner color exclude an outside target.',262:'A lower color rules out a candidate above its boundary.',263:'A left-side color excludes an inward square using row and touch conflicts.',264:'A right-side mixed-color row uses column and color conflicts.',265:'One clear boundary interaction with a short finish.',266:'A bent color collectively rules out an outside square.',267:'Two connected elbows interact through an all-candidate deduction.',268:'All candidates of a central color must be considered together.',269:'Colors extending from opposite edges interact across their boundary.',270:'A pair reservation is followed by a boundary deduction.'}

def matches(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen']
 pairs=[s for s in notes if s['technique']=='pair'];lines=[s for s in notes if s['technique']=='line-pair']
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color'];near=[s for s in notes if s['technique']=='touch']
 boundary=[s for s in notes if s['technique'] in ['touch','mixed'] and s['unit']=='region']
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 if len(notes)>(6 if id==235 else 8 if id in [245,255] else 5 if id==265 else 23):return False
 if id<=240:
  if not any(s['unit']=='column' for s in pairs) or lines or previous.previous.logic.solve(reg,n):return False
 if 241<=id<=260:
  if not lines or previous.solve(reg,n):return False
 if 261<=id<=269 and not boundary and id!=264:return False
 if id==231:return any(s['unit']=='column' and (any(len(components([c for c in s['options'] if reg[c]==k],n))>1 for k in s['regions']) or max(dist(a,b,n) for a in s['options'] for b in s['options'])>=5) for s in pairs)
 if id==232:return any(s['unit']=='row' and steps.index(s)<steps.index(pairs[0]) for s in reverse)
 if id==233:return sum(len(v)<=5 for v in cells.values())>=3
 if id==234:
  return any(any(c not in s['options'] and len(components(set(cells[k])-{c},n))>1 for c in cells[k]) for s in pairs for k in s['regions'])
 if id in [235,245,255]:
  deductions=pairs if id==235 else lines
  return len({(s['unit'],tuple(s.get('regions',s.get('keys',[]))),tuple(s['lines'])) for s in deductions})==1
 if id==236:return any(a.get('technique')=='pair' and b['action']=='queen' and b['unit']=='row' and c.get('technique') in ['reservation','line-color','pair'] for a,b,c in zip(steps,steps[1:],steps[2:]))
 if id==237:return any(s['action']=='X' for s in steps[:steps.index(pairs[0])])
 if id==238:return any(len({reg[t['cell']] for t in pairs if t['regions']==s['regions'] and t['lines']==s['lines']})>=2 for s in pairs)
 if id==239:return any(len(cells[reg[s['cell']]])>=8 and any(reg[t['cell']]==reg[s['cell']] and t['cell']%n!=s['cell']%n and t['lines']==s['lines'] for t in pairs) for s in pairs)
 if id==240:return {'row','column'}<={s['unit'] for s in pairs}
 if id==241:return any(s['unit']=='row' for s in lines)
 if id==242:return any(s['unit']=='row' and min(s['keys'])>=n//2 and any(q['cell']//n<min(s['keys']) and steps.index(q)>steps.index(s) for q in qs) for s in lines)
 if id==243:return any(s['unit']=='row' and min(s['lines'])<=1 and s['cell']%n>=n-2 and any(any(c%n==0 for c in cells[reg[v]]) for v in s['options']) for s in lines)
 if id==244:return any(s['unit']=='row' and max(s['lines'])>=n-2 and len(cells[reg[s['cell']]])>=7 and any(c%n==0 for c in cells[reg[s['cell']]]) and any(any(c%n==n-1 for c in cells[reg[v]]) for v in s['options']) for s in lines)
 if id==246:return any(steps.index(s)<steps.index(lines[0]) for s in locks+reverse)
 if id in [247,258]:return any(s['unit']=='row' and len({reg[c] for c in s['options']})>=3 for s in lines)
 if id==248:
  states=analyze(reg,n,steps)
  return any(any(1<k<n-2 for k in s['keys']+s['lines']) and any(q['action']=='queen' and q['region_single'] and edge(q['cell'],n) for q in states[steps.index(s)+1:]) for s in lines)
 if id in [249,251]:return any(s['unit']=='row' and s['keys'][1]-s['keys'][0]>=(3 if id==249 else 4) and set(reg[c] for c in s['options'] if c//n==s['keys'][0])!=set(reg[c] for c in s['options'] if c//n==s['keys'][1]) for s in lines)
 if id==250:return any(steps.index(t)>steps.index(s) for s in lines for t in locks+reverse)
 if id==252:return any(s['unit']=='column' for s in lines)
 if id==253:return bool(pairs)
 if id==254:return any(s['unit']=='row' and s['lines'][1]-s['lines'][0]>=3 for s in lines)
 if id==256:
  states=analyze(reg,n,steps)
  return any(q['action']=='queen' and q['region_single'] and any(steps.index(s)<i for s in lines) and any(t.get('technique') in ['mixed','touch'] for t in steps[i+1:]) for i,q in enumerate(states))
 if id==257:return any(s['action']=='X' for s in steps[:steps.index(lines[0])])
 if id==259:return any(len(cells[reg[s['cell']]])>=8 and any(t['technique']=='line-pair' and reg[t['cell']]==reg[s['cell']] and dist(t['cell'],s['cell'],n)>=3 for t in lines if t!=s) for s in lines)
 if id==260:return bool(pairs) and bool(near)
 if id==261:return any(any(c in cells[s['key']] for c in [0,n-1,n*(n-1),n*n-1]) for s in boundary)
 if id==262:return any(all(c//n>=n-2 for c in s['options']) and s['cell']//n<n-2 for s in boundary)
 if id==263:return any(s['technique']=='mixed' and 'same row' in s['reasons'] and 'touching' in s['reasons'] and any(c%n==0 for c in cells[s['key']]) and s['cell']%n>=2 for s in boundary)
 if id==264:return any(s['technique']=='mixed' and s['unit'] in ['row','column'] and s['cell']%n>=n-3 and 'same column' in s['reasons'] and 'same color' in s['reasons'] for s in notes)
 if id==265:return len(boundary)==1
 if id==266:return any(previous.previous.elbow(cells[s['key']],n) for s in boundary)
 if id==267:return any(previous.previous.elbow(cells[s['key']],n) and previous.previous.elbow(cells[reg[s['cell']]],n) and len(cells[s['key']])<=6 and len(cells[reg[s['cell']]])<=6 for s in boundary)
 if id==268:return any(center(s['cell'],n) and s['technique']=='mixed' for s in boundary)
 if id==269:return any(any(c%n==0 for c in cells[s['key']]) and any(c%n==n-1 for c in cells[reg[s['cell']]]) or any(c%n==n-1 for c in cells[s['key']]) and any(c%n==0 for c in cells[reg[s['cell']]]) for s in boundary)
 if id==270:return any(steps.index(t)>steps.index(s) for s in pairs+lines for t in boundary)
 return True

# A clear first line-pair board, authored and independently verified before
# the remaining variations. Its connected partition changes eleven cells and
# four colors from its initial construction seed.
CURATED_FIRST = {'regions': [3, 3, 2, 2, 2, 5, 5, 3, 3, 2, 5, 5, 5, 5, 3, 3, 5, 5, 4, 5, 5, 3, 3, 1, 3, 3, 6, 6, 3, 1, 1, 3, 3, 3, 6, 3, 3, 1, 3, 6, 6, 6, 0, 3, 3, 3, 6, 6, 6], 'solution': [5, 9, 18, 27, 29, 38, 42]}

def orientations(reg,sol,n):
 for flip in range(2):
  for turn in range(4):
   out=[0]*(n*n);positions={}
   for cell,color in enumerate(reg):
    r,c=divmod(cell,n)
    if flip:c=n-1-c
    for _ in range(turn):r,c=c,n-1-r
    target=r*n+c;out[target]=color;positions[cell]=target
   yield out,sorted(positions[c] for c in sol)

def author_line(id,used):
 n=7;rng=random.Random(24127017+id*823)
 seeds=[d for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')) if (d:=json.loads(p.read_text()))['size']==7 and 201<=d['id']<=240]
 if id in [245,255]:seeds=[d for d in seeds if d['id'] in [225,235]]
 for attempt in range(700000):
  if attempt and attempt%10000==0:print(f'Searching line-pair Level {id}: {attempt} partitions',flush=True)
  if id==241 and attempt==0:
   reg=CURATED_FIRST['regions'][:];sol=CURATED_FIRST['solution'][:]
  else:
   seed=rng.choice(seeds);reg=seed['regions'][:];before=reg[:];sol=seed['solution'];fixed=set(sol)
   for _ in range(rng.randint(30,85)):
    cell=rng.randrange(n*n)
    if cell in fixed:continue
    options=[reg[v] for v in base.neighbors(cell,n) if reg[v]!=reg[cell]]
    if not options:continue
    old=reg[cell];reg[cell]=rng.choice(options)
    if len(components([c for c,v in enumerate(reg) if v==old],n))!=1:reg[cell]=old
   if sum(a!=b for a,b in zip(reg,before))<10 or len({a for a,b in zip(before,reg) if a!=b})<3:continue
  steps=solve(reg,n)
  if not steps or not any(s.get('technique')=='line-pair' for s in steps) or previous.solve(reg,n):continue
  for oriented,queens in orientations(reg,sol,n):
   trace=steps if oriented==reg else solve(oriented,n)
   if not trace or not matches(id,oriented,n,trace):continue
   key=base.canonical(oriented,n)
   if key in used:continue
   if sum(len({oriented[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
   used.add(key);return n,oriented,queens,trace,attempt
 raise RuntimeError(f'No line-pair candidate for Level {id}')

def author(id,used):
 if 241<=id<=260:return author_line(id,used)
 n=7;rng=random.Random(23127017+id*821)
 for attempt in range(600000):
  if attempt and attempt%25000==0:print(f'Searching Level {id}: {attempt} candidates',flush=True)
  perm=rng.choice(PERMS[n])
  sol=[r*n+c for r,c in enumerate(perm)];reg=[-1]*(n*n);locked=set()
  for k,c in enumerate(sol):reg[c]=k
  def shape(k,cells):
   if any(reg[c]>=0 and reg[c]!=k for c in cells):return False
   for c in cells:reg[c]=k
   locked.add(k);return True
  def bar(k,bent=False,length=2):
   r,c=divmod(sol[k],n);axis=rng.choice(['row','column']);patterns=[[r*n+cc for cc in range(a,a+length)] for a in range(n-length+1) if a<=c<a+length] if axis=='row' else [[rr*n+c for rr in range(a,a+length)] for a in range(n-length+1) if a<=r<a+length]
   rng.shuffle(patterns)
   for cells in patterns:
    if any(reg[v]>=0 and reg[v]!=k for v in cells):continue
    if bent:
     opts=[j for v in cells for j in base.neighbors(v,n) if reg[j]<0 and j not in cells and (j//n!=r if axis=='row' else j%n!=c)]
     if not opts:continue
     cells.append(rng.choice(opts))
    return shape(k,cells)
   return False
  good=True;transpose=id<=240
  if id<=240 or id==270:
   row=rng.randrange(n-1);a,b=row,row+1
   for k in [a,b]:
    col=sol[k]%n;starts=[s for s in range(n-1) if s<=col<s+2];rng.shuffle(starts);ok=False
    for start in starts:
     cells=[r*n+c for r in [a,b] for c in range(start,start+2)]
     if any(reg[c]>=0 and reg[c]!=k for c in cells):continue
     if id!=235 or k==a:
      choices=[c for c in cells if c!=sol[k]];cells.remove(rng.choice(choices))
     ok=shape(k,cells);break
    if not ok:good=False;break
   if not good:continue
   if id in [234,237] or rng.random()<.2:
    k=rng.choice([a,b]);opts=[c for i,v in enumerate(reg) if v==k for c in base.neighbors(i,n) if reg[c]<0 and c//n not in [a,b]]
    if opts:
     c=rng.choice(opts);reg[c]=k
     if c//n not in locked and id!=237:locked.add(c//n)
   if id==235 or rng.random()<.5:
    opts=[k for k in range(n) if k not in locked]
    if opts:locked.add(rng.choice(opts))
    if id==235:
     opts=[k for k in range(n) if k not in locked]
     if opts:locked.add(rng.choice(opts))
   if id in [232,233,240,270] or rng.random()<.25:
    opts=[k for k in range(n) if k not in locked]
    if opts:good=bar(rng.choice(opts),bent=id in [233,240,270])
  else:
   if id in [261,262,263]:
    corner=rng.choice([0,n-1]) if id==261 else None
    opts=[k for k,c in enumerate(sol) if c//n>=n-2] if id==262 else [k for k,c in enumerate(sol) if c%n<=1] if id==263 else [k for k,c in enumerate(sol) if dist(c,corner,n)<=2]
    if not opts:continue
    k=rng.choice(opts);good=bar(k,bent=True)
   else:
    if id==265 or rng.random()<.55:locked.add(rng.randrange(n))
    if id==265:
     for _ in range(2):locked.add(rng.choice([k for k in range(n) if k not in locked]))
    for k in rng.sample([k for k in range(n) if k not in locked],2 if id in [266,267] else 1):
     good=bar(k,bent=True)
     if not good:break
  if not good:continue
  while -1 in reg:
   moves=[(j,v) for i,v in enumerate(reg) if v>=0 and v not in locked for j in base.neighbors(i,n) if reg[j]<0]
   if not moves:break
   j,v=rng.choice(moves);reg[j]=v
  if -1 in reg:continue
  if transpose:reg=[reg[c*n+r] for r in range(n) for c in range(n)];sol=sorted([(c%n)*n+c//n for c in sol])
  steps=solve(reg,n)
  if not steps or not matches(id,reg,n,steps):continue
  key=base.canonical(reg,n)
  if key in used:continue
  if sum(len({reg[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
  used.add(key);return n,reg,sol,steps,attempt
 raise RuntimeError(f'No authoring candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 231–270','','Forty normal 7×7 puzzles with no fixed queens. Levels 231–240 finish Two Colors, Two Columns; 241–260 introduce pairs formed by rows or columns; 261–270 explore combined conflicts across color boundaries. Recovery levels 235, 245, 255, and 265 have deliberately shorter traces.','','A line pair has two unfinished rows with candidates in exactly the same two columns, or two unfinished columns confined to the same two rows. The pair reserves those opposite lines without choosing either queen. Hints name both source lines and both reserved lines. Simpler deductions retain priority. Every line-pair chapter board needs this new technique to finish using the supported rules.','','Level 264 clarification: color conflict cannot connect a single-color source region to a target outside that region. Its right-side candidate set is therefore a mixed-color line; its candidates exclude the target using column and color conflicts.','','The catalog supplies geometric briefs. The connected partitions below refine those shapes into individually verified boards, distinct under rotation, reflection, and color relabeling. The traces use live candidates without consulting the solution.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 231<=id<=270:continue
  n=d['size'];reg=d['regions'];pos=lambda c:f'R{c//n+1}C{c%n+1}'
  lines += [f"## Level {id} — {d['title']}",'',f'{n}×{n} · {n} queens · normal gameplay.','','**Verified focus:** '+FOCUS[id],'','```text',*[' '.join(chr(65+reg[r*n+c]) for c in range(n)) for r in range(n)],'```','','**Solution:** '+', '.join(map(pos,d['solution']))+'.','','**Deduction trace:**']
  for s in solve(reg,n):
   unit=f"{s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1}"
   if s['action']=='queen':why='only candidate in '+unit
   elif s['technique']=='reservation':why=f"region {chr(65+s['region'])} reserves {unit}"
   elif s['technique']=='line-pair':why=f"{s['unit']}s {' and '.join(str(k+1) for k in s['keys'])} reserve {'columns' if s['unit']=='row' else 'rows'} {' and '.join(str(k+1) for k in s['lines'])}"
   elif s['technique']=='pair':why=f"regions {' and '.join(chr(65+k) for k in s['regions'])} reserve {s['unit']}s {' and '.join(str(k+1) for k in s['lines'])}"
   elif s['technique']=='line-color':why=f"{unit} reserves region {chr(65+s['region'])}"
   elif s['technique']=='touch':why=f"every candidate in {unit} touches this square"
   else:why=f"every candidate in {unit} conflicts here ({', '.join(s['reasons'])})"
   lines.append(f"- {s['action']} at {pos(s['cell'])}: {why}.")
  lines.append('')
 (ROOT/'Docs/Levels231-270.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,271)), 'Consecutive 270-level campaign'
 seen=set();proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<231:
   assert solve(reg,n)==previous.solve(reg,n), f"Earlier hint trace changed: {id}"
   continue
  assert n==7 and not d['tutorial'] and not d['givens']
  assert len(reg)==n*n and set(reg)==set(range(n))
  for k in range(n):assert len(components([c for c,v in enumerate(reg) if v==k],n))==1
  solutions=[]
  for p in itertools.permutations(range(n)):
   if any(abs(p[r]-p[r-1])<=1 for r in range(1,n)):continue
   cells=[r*n+c for r,c in enumerate(p)]
   if len({reg[c] for c in cells})==n:solutions.append(cells)
  assert solutions==[d['solution']], f'Independent solution enumeration: {id}'
  steps=solve(reg,n);assert steps and matches(id,reg,n,steps), f'Catalog focus: {id}'
  available=set(range(n*n));queens=[]
  def conflicts(a,b):return a//n==b//n or a%n==b%n or reg[a]==reg[b] or max(abs(a//n-b//n),abs(a%n-b%n))<=1
  for step in steps:
   c=step['cell'];assert c in available
   if step['action']=='queen':
    unit=[v for v in available if (v//n==step['key'] if step['unit']=='row' else v%n==step['key'] if step['unit']=='column' else reg[v]==step['key'])]
    assert unit==[c], f'Unproved single: {id}'
    queens.append(c);available={v for v in available if not conflicts(c,v)}
   else:
    if step['technique']=='line-pair':
     first,second=step['keys'];lines=step['lines'];row=step['unit']=='row'
     assert first<second and len(set(lines))==2
     assert not any((q//n if row else q%n) in [first,second] for q in queens)
     options=[v for v in available if (v//n if row else v%n) in [first,second]]
     for key in [first,second]:
      live=[v for v in options if (v//n if row else v%n)==key]
      assert len(live)==2 and sorted(v%n if row else v//n for v in live)==lines
     assert (c//n if row else c%n) not in [first,second] and (c%n if row else c//n) in lines
     assert set(options)==set(step['options']) and len(options)==4
     available.remove(c);proofs+=1;continue
    elif step['technique']=='pair':
     first,second=step['regions'];lines=step['lines'];assert first!=second and len(set(lines))==2
     assert not any(reg[q] in [first,second] for q in queens)
     options=[v for v in available if reg[v] in [first,second]]
     for color in [first,second]:
      assert sorted({v//n if step['unit']=='row' else v%n for v in options if reg[v]==color})==lines
     assert reg[c] not in [first,second] and (c//n if step['unit']=='row' else c%n) in lines
     assert set(options)==set(step['options']) and len(options)>=4
     available.remove(c);proofs+=1;continue
    elif step['technique']=='reservation':
     options=[v for v in available if reg[v]==step['region']]
     assert reg[c]!=step['region'] and all((v//n==c//n if step['unit']=='row' else v%n==c%n) for v in options)
    else:
     options=[v for v in available if (v//n==step['key'] if step['unit']=='row' else v%n==step['key'] if step['unit']=='column' else reg[v]==step['key'])]
     assert c not in options
    assert len(options)>=2 and set(options)==set(step['options']) and all(conflicts(c,v) for v in options), f'Unproved exclusion: {id}'
    available.remove(c)
   proofs+=1
  assert set(queens)==set(solutions[0])
  if runtime:
   hints=(ROOT/f'Docs/level-{id}-deductions.txt').read_text().splitlines();assert len(hints)==len(steps)
   for step,hint in zip(steps,hints):
    m=re.search(r'R(\d+) C(\d+)',hint);assert m and (int(m[1])-1)*n+int(m[2])-1==step['cell'], f'Runtime target mismatch: {id}'
    unit=f"{step['unit']} {chr(65+step['key']) if step['unit']=='region' else step['key']+1}"
    if step['action']=='queen':assert hint.startswith('Only ') and f'in {unit}.' in hint
    elif step['technique']=='line-pair':
     source='Rows' if step['unit']=='row' else 'Columns';destination='columns' if step['unit']=='row' else 'rows'
     assert hint.startswith(f"{source} {step['keys'][0]+1} and {step['keys'][1]+1} each have candidates only in {destination} {step['lines'][0]+1} and {step['lines'][1]+1}.")
    elif step['technique']=='pair':
     assert hint.startswith('Regions '+chr(65+step['regions'][0])+' and '+chr(65+step['regions'][1]))
     assert f"only in {step['unit']}s {step['lines'][0]+1} and {step['lines'][1]+1}." in hint
    elif step['technique']=='reservation':assert f"This {step['unit']} belongs to region {chr(65+step['region'])}" in hint
    else:
     assert hint.startswith('Every possible queen in '+unit+' ')
     assert ('This color belongs' in hint if step['technique']=='line-color' else ' touches ' in hint if step['technique']=='touch' else ' conflicts ' in hint)
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. Earlier 230 deduction traces unchanged. No rotated/reflected/color-relabeled duplicates across 270 levels (tutorial pair excepted).'
 if runtime:result+=' All new deduction traces match Unity runtime hints in target, technique, source, and order.'
 (ROOT/'Docs/levels231-270-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=231);parser.add_argument('--end',type=int,default=270);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 231<=args.start<=args.end<=270:parser.error('authoring range must stay within 231–270')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Two colors confined to the same two columns reserve both columns.' if id<=240 else 'Two rows can reserve two columns; two columns can reserve two rows. Follow their live candidates.' if id<=260 else 'Consider every candidate across a color boundary: rows, columns, and touching work together.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
