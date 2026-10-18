"""Author connected, unique boards for the quiet center and two-color pairs.
Frozen earlier assets are never modified. Pair deductions follow simpler rules.
"""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_151_190 as previous
base=previous.base;ROOT=Path(__file__).resolve().parents[2]
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text();PERMS=previous.PERMS
SIX={195,201,202,203,205,210,215}
edge=previous.edge;center=previous.center;dist=previous.dist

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
   for c in cells(available&~b):
    if not all(conflicts[p]&(1<<c) for p in options):continue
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
  if not removal:return None
  steps.append(removal);available&=~(1<<removal['cell'])
 return None

FOCUS={191:'Two separated candidate sets narrow a central color.',192:'A row lock leads to a central column reservation.',193:'Three corner placements precede a broad central color.',194:'The central neck becomes a single only after its lobes are unavailable.',195:'A clean central rectangle and direct starter provide relief.',196:'Two central exclusions precede a border queen.',197:'A central boundary offset supplies a useful reservation.',198:'An explained central all-candidate exclusion resolves a boundary junction.',199:'A central exclusion in a returning color precedes its edge queen.',200:'A center-to-edge-to-center chain closes the chapter.',201:'Two upper colors reserve two rows and exclude a third color.',202:'A lower-row pair precedes a queen above it.',203:'Two differently shaped left-side colors share the same two rows.',204:'Unequal right-side shapes reserve two rows.',205:'An obvious row pair after short preparation, then singles.',206:'A preparatory exclusion reduces stepped colors to two rows.',207:'Two bent colors reserve two rows, excluding an outside candidate.',208:'A central row pair precedes an edge-region single.',209:'Colors at opposite edges reserve the same rows.',210:'A row pair and a line-to-color lock form the checkpoint.',211:'Separated live candidate pockets still form a row pair.',212:'A column reservation precedes the row pair.',213:'Two corner colors form a valid pair beside a third corner color.',214:'A region extends across extra rows; its live candidates define the pair.',215:'An obvious row pair with a short finish.',216:'A row pair leads to a line-to-color lock before the next queen.',217:'An asymmetric exclusion exposes the row pair.',218:'A row pair excludes candidates from three other colors.',219:'Separated colors reserve rows around a broad returning shape.',220:'Row pair and shared-touch exclusion lead to a final cascade.',221:'Two colors reserve two columns without selecting either queen.',222:'A lower column pair excludes a candidate near the top.',223:'Left-to-interior colors reserve two columns.',224:'A right-side column pair excludes an edge candidate.',225:'A clear column pair and short finish.',226:'A row deduction prepares the column pair.',227:'Bent connected shapes share two live columns.',228:'A central column pair precedes an outside-region single.',229:'Opposite-edge colors share two candidate columns.',230:'A column pair and a row reservation finish the checkpoint.'}

def matches(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen'];pairs=[s for s in notes if s['technique']=='pair']
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color'];near=[s for s in notes if s['technique']=='touch']
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 if len(notes)>(1 if id==195 else 6 if id in [205,215,225] else 20):return False
 if id<=200 and pairs:return False
 if id>=201:
  if not pairs or any(s['unit']!=('row' if id<=220 else 'column') for s in pairs):return False
  # These chapters genuinely need the new deduction, not a decorative alternative.
  if previous.logic.solve(reg,n):return False
 if id==191:
  return any(center(q['cell'],n) and len({s['unit'] for s in notes if reg[s['cell']]==reg[q['cell']] and steps.index(s)<steps.index(q)})>=2 for q in qs)
 if id==192:return any(s['unit']=='row' and any(t['unit']=='column' and t['key'] in [2,3,4] for t in locks[locks.index(s)+1:]) for s in locks)
 if id==193:
  return any(center(q['cell'],n) and len(cells[reg[q['cell']]])>=8 and sum(min(c['cell']//n,n-1-c['cell']//n)<=1 and min(c['cell']%n,n-1-c['cell']%n)<=1 for c in qs[:qs.index(q)])>=3 for q in qs)
 if id==194:
  return any(q['unit']=='region' and center(q['cell'],n) and len(parts:=previous.previous.components(set(cells[reg[q['cell']]])-{q['cell']},n))>=2 and sorted(map(len,parts))[-2]>=2 for q in qs)
 if id==195:
  return steps[0]['action']=='queen' and any(len(v)>=4 and any(center(c,n) for c in v) and len(v)==len({c//n for c in v})*len({c%n for c in v}) for v in cells.values())
 if id==196:return any(edge(q['cell'],n) and sum(center(s['cell'],n) for s in notes if steps.index(s)<steps.index(q))>=2 for q in qs)
 if id==197:return any(center(s['cell'],n) for s in locks)
 if id==198:return any(center(s['cell'],n) and len({reg[c] for c in base.neighbors(s['cell'],n)})>=3 for s in near+[s for s in notes if s['technique']=='mixed'])
 if id==199:return any(q['unit']=='region' and edge(q['cell'],n) and len(cells[reg[q['cell']]])>=7 and any(center(s['cell'],n) and reg[s['cell']]==reg[q['cell']] and steps.index(s)<steps.index(q) for s in notes) for q in qs)
 if id==200:return any(center(a['cell'],n) and edge(b['cell'],n) and center(c['cell'],n) for a,b,c in zip(steps,steps[1:],steps[2:]))
 if id==201:return pairs[0]['lines']==[0,1] and reg[0] in pairs[0]['regions']
 if id==202:return pairs[0]['lines']==[n-2,n-1] and any(q['cell']//n<n-2 and steps.index(q)>steps.index(pairs[0]) for q in qs)
 if id in [203,204]:return all(all(c%n<=(n//2) if id==203 else c%n>=n//2-1 for c in cells[k]) for k in pairs[0]['regions']) and len(cells[pairs[0]['regions'][0]])!=len(cells[pairs[0]['regions'][1]])
 if id in [205,215,225]:return len({(tuple(s['regions']),tuple(s['lines'])) for s in pairs})==1 and len(notes)<=6 and len([s for s in notes if s['technique']!='pair'])<=2
 if id in [206,217]:return steps.index(pairs[0])>0 and any(s['action']=='X' and s['technique']!='pair' for s in steps[:steps.index(pairs[0])])
 if id in [207,227]:return all(previous.elbow(cells[k],n) for k in pairs[0]['regions'])
 if id==208:return any(any(center(c,n) for c in s['options']) and any(q['unit']=='region' and edge(q['cell'],n) for q in steps[steps.index(s)+1:] if q['action']=='queen') for s in pairs)
 if id==228:
  states=previous.previous.analyze(reg,n,steps)
  return any(any(1<line<n-2 for line in s['lines']) and any(q['action']=='queen' and q['region_single'] and edge(q['cell'],n) for q in states[steps.index(s)+1:]) for s in pairs)
 if id in [209,229]:
  a,b=[cells[k] for k in pairs[0]['regions']]
  return (any(c%n==0 for c in a) and any(c%n==n-1 for c in b) or any(c%n==n-1 for c in a) and any(c%n==0 for c in b)) if id==209 else (any(c//n==0 for c in a) and any(c//n==n-1 for c in b) or any(c//n==n-1 for c in a) and any(c//n==0 for c in b))
 if id==210:return bool(reverse)
 if id==211:
  return any(len(previous.previous.components([c for c in s['options'] if reg[c]==k],n))>1 for s in pairs for k in s['regions'])
 if id==212:return any(s['unit']=='column' and steps.index(s)<steps.index(pairs[0]) for s in locks)
 if id==213:return len({reg[c] for c in [0,n-1,n*(n-1),n*n-1] if len(cells[reg[c]])<=6})>=3 and all(any(c in cells[k] for c in [0,n-1,n*(n-1),n*n-1]) for k in pairs[0]['regions'])
 if id==214:return any(len({c//n for c in cells[k]})>2 for k in pairs[0]['regions'])
 if id==216:
  return any(t.get('technique')=='line-color' and steps.index(t)<next((j for j in range(steps.index(s)+1,len(steps)) if steps[j]['action']=='queen'),len(steps)) for s in pairs for t in steps[steps.index(s)+1:])
 if id==218:
  return any(len({reg[t['cell']] for t in pairs if t['regions']==s['regions'] and t['lines']==s['lines']})>=3 for s in pairs)
 if id==219:return any(len(v)>=10 and any(c%n==0 for c in v) and any(c%n>=n-2 for c in v) for k,v in cells.items() if k not in pairs[0]['regions'])
 if id==220:return bool(near)
 if id==221:return True
 if id==222:return all(c//n>=n//2 for c in pairs[0]['options']) and pairs[0]['cell']//n<=1
 if id==223:return any(any(c%n==0 for c in cells[k]) for k in pairs[0]['regions']) and max(pairs[0]['lines'])>0
 if id==224:return pairs[0]['cell']%n==n-1
 if id==226:return any(s['unit']=='row' and steps.index(s)<steps.index(pairs[0]) for s in notes if s['technique']!='pair')
 if id==230:return any(s['unit']=='row' for s in locks)
 return True

def author(id,used):
 n=6 if id in SIX else 7;rng=random.Random(19123017+id*811)
 for attempt in range(600000):
  if attempt and attempt%20000==0:print(f"Searching Level {id}: {attempt} candidates",flush=True)
  sol=[r*n+c for r,c in enumerate(rng.choice(PERMS[n]))];reg=[-1]*(n*n);locked=set()
  def shape(k,cells):
   if any(reg[c]>=0 and reg[c]!=k for c in cells):return False
   for c in cells:reg[c]=k
   locked.add(k);return True
  # Work in row coordinates; transpose newly authored column boards only.
  transpose=id>=221
  if transpose:
   sol=sorted([(c%n)*n+c//n for c in sol])
  for k,c in enumerate(sol):reg[c]=k
  def bar(k,bent=False):
   r,c=divmod(sol[k],n);patterns=[]
   for j in base.neighbors(sol[k],n):
    if reg[j]<0:patterns.append([sol[k],j])
   if not patterns:return False
   cells=rng.choice(patterns)
   if bent:
    opts=[j for v in cells for j in base.neighbors(v,n) if reg[j]<0 and j not in cells and (j//n!=r if cells[0]//n==cells[1]//n else j%n!=c)]
    if not opts:return False
    cells.append(rng.choice(opts))
   return shape(k,cells)
  good=True
  if id>=201:
   row=0 if id in [201,213] else n-2 if id==202 else rng.randrange(n-1)
   a,b=row,row+1;ca,cb=sol[a]%n,sol[b]%n
   if id==204 and (ca<n//2-1 or cb<n//2-1):continue
   if id==229 and not ((ca<=1 and cb>=n-2) or (cb<=1 and ca>=n-2)):continue
   width=2
   def rectangle(k):
    col=sol[k]%n
    starts=[s for s in range(n-width+1) if s<=col<s+width and (id!=204 or s>=n//2-1) and (id!=229 or s in [0,n-2])]
    rng.shuffle(starts)
    for start in starts:
     cells=[r*n+c for r in [a,b] for c in range(start,start+width)]
     if any(reg[c]>=0 and reg[c]!=k for c in cells):continue
     # Unequal bends keep the pair visible without fixing either queen's row.
     if (id in [204,205,215,225] and k==a) or (id not in [204,205,215,225] and rng.random()<.8):
      removable=[c for c in cells if c!=sol[k]];rng.shuffle(removable)
      cells.remove(removable[0])
     if shape(k,cells):return True
    return False
   good=rectangle(a) and rectangle(b)
   if not good:continue
   if id in [206,212,214,217,226] or rng.random()<.2:
    # Extend a shape into a third row, then let a direct queen/lock remove that
    # arm. Region connectivity remains intact after its candidates disappear.
    k=rng.choice([a,b]);opts=[c for i,v in enumerate(reg) if v==k for c in base.neighbors(i,n) if reg[c]<0 and c//n not in [a,b]]
    if opts:
     c=rng.choice(opts);reg[c]=k
     other=c//n
     if other not in locked and id not in [212,226]:locked.add(other)
   if id in [205,215,225,208,228,211,213,218] or rng.random()<.5:
    opts=[k for k in range(n) if k not in locked]
    if id==211:opts=[k for k in opts if sol[k]%n in [1,n-2]] or opts
    if id in [208,228]:opts=[k for k in opts if edge(sol[k],n)] or opts
    if id==213:opts=[k for k in opts if min(sol[k]//n,n-1-sol[k]//n)<=1 and min(sol[k]%n,n-1-sol[k]%n)<=1] or opts
    if opts:locked.add(rng.choice(opts))
    if id==225:
     opts=[k for k in range(n) if k not in locked]
     if opts:locked.add(rng.choice(opts))
   if id in [212,226] or rng.random()<.25:
    opts=[k for k in range(n) if k not in locked]
    if opts:good=bar(rng.choice(opts),bent=id not in [212,226])
  elif id==194:
   opts=[k for k,c in enumerate(sol) if center(c,n)]
   if not opts:continue
   k=rng.choice(opts);r,c=divmod(sol[k],n)
   good=shape(k,[r*n+c,r*n+c-1,r*n+c+1,(r-1)*n+c-1,(r+1)*n+c+1]);locked.add(rng.choice([k for k in range(n) if k not in locked]))
  else:
   if id in [193,195,196,199,200] or rng.random()<.4:locked.add(rng.randrange(n))
   count=2 if id in [193,195,196] else 1
   for k in rng.sample([k for k in range(n) if k not in locked],count):
    if id==195:
     r,c=divmod(sol[k],n);rr=r-1 if r else r+1;cc=c-1 if c else c+1
     good=shape(k,[r*n+c,r*n+cc,rr*n+c,rr*n+cc])
    else:good=bar(k,bent=id in [196,197,198,199])
    if not good:break
  if not good:continue
  while -1 in reg:
   moves=[(j,v) for i,v in enumerate(reg) if v>=0 and v not in locked for j in base.neighbors(i,n) if reg[j]<0]
   if not moves:break
   j,v=rng.choice(moves);reg[j]=v
  if -1 in reg:continue
  if transpose:
   reg=[reg[c*n+r] for r in range(n) for c in range(n)];sol=sorted([(c%n)*n+c//n for c in sol])
  steps=solve(reg,n)
  if not steps or not matches(id,reg,n,steps):continue
  key=base.canonical(reg,n)
  if key in used:continue
  if sum(len({reg[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
  used.add(key);return n,reg,sol,steps,attempt
 raise RuntimeError(f'No authoring candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 191–230','','Forty normal puzzles with no fixed queens. Levels 191–200 finish The Quiet Center; 201–220 introduce two-color/two-row reservations; 221–230 introduce two-color/two-column reservations. Levels 195, 201–203, 205, 210, and 215 are 6×6; the other boards are 7×7.','','Each pair has two unfinished colors, each with candidates in both of the same two lines. Their queens must occupy different lines, reserving both lines without deciding either queen. The game explains both colors and both lines. Simpler hints retain priority. Every pair-chapter board needs at least one pair deduction to finish with the supported techniques.','','Level 216 refines the catalog timing: a short opening precedes the row-pair → line-to-color lock → next-queen chain, rather than requiring every deduction before the first placement. There are no fixed queens.','','Catalog geometry is refined into the connected partitions below. All are distinct under relabeling, rotation, and reflection. Traces follow runtime hint order and use live candidates without consulting the answer.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 191<=id<=230:continue
  n=d['size'];reg=d['regions'];pos=lambda c:f'R{c//n+1}C{c%n+1}'
  lines += [f"## Level {id} — {d['title']}",'',f'{n}×{n} · {n} queens · normal gameplay.','','**Verified focus:** '+FOCUS[id],'','```text',*[' '.join(chr(65+reg[r*n+c]) for c in range(n)) for r in range(n)],'```','','**Solution:** '+', '.join(map(pos,d['solution']))+'.','','**Deduction trace:**']
  for s in solve(reg,n):
   unit=f"{s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1}"
   if s['action']=='queen':why='only candidate in '+unit
   elif s['technique']=='reservation':why=f"region {chr(65+s['region'])} reserves {unit}"
   elif s['technique']=='pair':why=f"regions {' and '.join(chr(65+k) for k in s['regions'])} reserve {s['unit']}s {' and '.join(str(k+1) for k in s['lines'])}"
   elif s['technique']=='line-color':why=f"{unit} reserves region {chr(65+s['region'])}"
   elif s['technique']=='touch':why=f"every candidate in {unit} touches this square"
   else:why=f"every candidate in {unit} conflicts here ({', '.join(s['reasons'])})"
   lines.append(f"- {s['action']} at {pos(s['cell'])}: {why}.")
  lines.append('')
 (ROOT/'Docs/Levels191-230.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,231)), 'Consecutive 230-level campaign'
 seen=set();proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<191:
   assert solve(reg,n)==previous.logic.solve(reg,n), f"Earlier hint trace changed: {id}"
   continue
  assert n==(6 if id in SIX else 7) and not d['tutorial'] and not d['givens']
  assert len(reg)==n*n and set(reg)==set(range(n))
  for k in range(n):assert len(previous.previous.components([c for c,v in enumerate(reg) if v==k],n))==1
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
    if step['technique']=='pair':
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
    elif step['technique']=='pair':
     assert hint.startswith('Regions '+chr(65+step['regions'][0])+' and '+chr(65+step['regions'][1]))
     assert f"only in {step['unit']}s {step['lines'][0]+1} and {step['lines'][1]+1}." in hint
    elif step['technique']=='reservation':assert f"This {step['unit']} belongs to region {chr(65+step['region'])}" in hint
    else:
     assert hint.startswith('Every possible queen in '+unit+' ')
     assert ('This color belongs' in hint if step['technique']=='line-color' else ' touches ' in hint if step['technique']=='touch' else ' conflicts ' in hint)
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. Earlier 190 deduction traces unchanged. No rotated/reflected/color-relabeled duplicates across 230 levels (tutorial pair excepted).'
 if runtime:result+=' All new deduction traces match Unity runtime hints in target, technique, source, and order.'
 (ROOT/'Docs/levels191-230-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=191);parser.add_argument('--end',type=int,default=230);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 191<=args.start<=args.end<=230:parser.error('authoring range must stay within 191–230')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Follow the useful candidates from the center to the edges and back.' if id<=200 else 'Two colors confined to the same two rows reserve both rows for their queens.' if id<=220 else 'Two colors confined to the same two columns reserve both columns for their queens.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
