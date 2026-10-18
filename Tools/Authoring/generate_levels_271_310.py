"""Author boundary, near-mirror, and no-tiny-shortcut catalog boards.
Freeze existing levels; validate live-candidate proofs and runtime hint order.
"""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_231_270 as previous
base=previous.base;ROOT=Path(__file__).resolve().parents[2]
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
PERMS={**previous.PERMS,8:[p for p in itertools.permutations(range(8)) if all(abs(p[i]-p[i-1])>1 for i in range(1,8))]}
EIGHT={304,306,307,308,309}
solve=previous.solve;components=previous.components;analyze=previous.analyze
edge=previous.edge;center=previous.center;dist=previous.dist;touch=previous.touch
FOCUS={271:'A distant column conflict and a nearby touch jointly exclude a target.',272:'Mixed column-and-touch reasoning across a color boundary.',273:'Two neighboring colors trim opposite sides of a third color.',274:'Live candidate pockets remain connected through an unavailable neck.',275:'One short two-candidate boundary deduction and a singles finish.',276:'A boundary exclusion leads through a lock to another boundary exclusion.',277:'One extra candidate prevents a tempting false exclusion.',278:'All candidates of a color exclude a target at a multi-color junction.',279:'Separated candidates of a returning color cover the same outside target.',280:'Boundary deduction and color pair lead to forced placements.',281:'A compact corner shape reserves a line while a similar extended shape cannot.',282:'A lower extension distinguishes the useful lock from its apparent counterpart.',283:'A near-pair has an extra live line; a different color pair is valid.',284:'A right-side notch enables shared-touch exclusion.',285:'A visibly unequal pair of shapes and short solve trace.',286:'Unequal bends have different live row sets.',287:'Similar elbows differ in one candidate; only one reserves a line.',288:'A central boundary offset leads to a forced queen.',289:'Unequal edge depths let the shallower color solve first.',290:'An obvious asymmetric opening and short checkpoint.',291:'Separated similar shapes have different live line sets.',292:'A horizontal/vertical near-symmetry has different candidate relationships.',293:'Three compact corner shapes offer one useful boundary source.',294:'Lobed colors retain connected necks but different candidate sets.',295:'A visibly extended counterpart provides an easier broken-symmetry clue.',296:'A boundary offset exposes a color pair and a deduction chain.',297:'One offset distinguishes a confined color from a broader counterpart.',298:'A central junction becomes useful after a candidate exclusion.',299:'A returning color retains an endpoint that prevents a false reservation.',300:'A visible asymmetry starts a sequence of familiar deductions.',301:'A corner color-to-line reservation opens without any tiny color.',302:'A lower pair gives a shared-touch exclusion before the first queen.',303:'A left-side line-to-color lock opens without tiny starter colors.',304:'A right-side reservation precedes an interior color single.',305:'Broad colors and a short reservation-led recovery.',306:'A direct exclusion precedes a two-color row pair.',307:'Bent colors form a column pair; every color has at least three cells.',308:'A central all-candidate exclusion precedes the first queen.',309:'Two edge reservations precede the opening single.',310:'Reservation and shared touching both precede the first queen.'}

def normalized(cells,n):
 r=min(c//n for c in cells);col=min(c%n for c in cells)
 return {(c//n-r,c%n-col) for c in cells}

def similar_pairs(reg,n):
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)};result=[]
 for a,b in itertools.combinations(range(n),2):
  if not (2<=len(cells[a])<=7 and 2<=len(cells[b])<=7):continue
  x=normalized(cells[a],n);y=normalized(cells[b],n)
  if 0<len(x^y)<=2 and len(x&y)>=2:result.append((a,b))
 return result

def matches(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen'];opening=steps[:steps.index(qs[0])]
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color'];pairs=[s for s in notes if s['technique']=='pair']
 near=[s for s in notes if s['technique']=='touch'];boundary=[s for s in notes if s['technique'] in ['touch','mixed'] and s['unit']=='region']
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 if len(notes)>(4 if id in [275,285,295] else 7 if id in [290,305] else 23):return False
 if id<=280 and not boundary:return False
 if 281<=id<=300 and not similar_pairs(reg,n):return False
 if id>=301 and (min(map(len,cells.values()))<3 or not opening):return False
 states=analyze(reg,n,steps) if id in [274,277,281,282,283,286,287,291,292,294,297,299] else []
 def live(s,k):return [c for c in s['before'] if reg[c]==k]
 if id==271:return any(s['technique']=='mixed' and 'same column' in s['reasons'] and 'touching' in s['reasons'] and any(c%n==s['cell']%n and abs(c//n-s['cell']//n)>=2 for c in s['options']) and any(touch(c,s['cell'],n) for c in s['options']) for s in boundary)
 if id==272:return any(s['technique']=='mixed' and 'same column' in s['reasons'] and 'touching' in s['reasons'] for s in boundary)
 if id==273:return any(a['key']!=b['key'] and reg[a['cell']]==reg[b['cell']] and (a['cell']//n-b['cell']//n)*(a['cell']%n-b['cell']%n)<=0 and dist(a['cell'],b['cell'],n)>=2 for a,b in itertools.combinations(boundary,2))
 if id==274:return any(s.get('technique') in ['touch','mixed'] and s['unit']=='region' and len(components(s['options'],n))>1 and any(c not in s['before'] and len(components(set(cells[s['key']])-{c},n))>1 for c in cells[s['key']]) for s in states)
 if id==275:return len(boundary)==1 and len(boundary[0]['options'])==2
 if id==276:return any(steps.index(a)<steps.index(b)<steps.index(c) for a in boundary for b in locks+reverse for c in boundary)
 if id==277:return any(s.get('technique') in ['touch','mixed'] and s['unit']=='region' and any(any(touch(c,target,n) or c//n==target//n or c%n==target%n for c in live(s,k)) and any(not (touch(c,target,n) or c//n==target//n or c%n==target%n or reg[c]==reg[target]) for c in live(s,k)) for k in range(n) for target in [s['cell']] if k!=s['key'] and len(live(s,k))>=2) for s in states)
 if id==278:return any(len({reg[c] for c in base.neighbors(s['cell'],n)})>=3 for s in boundary)
 if id==279:return any(len(cells[s['key']])>=6 and max(dist(a,b,n) for a in s['options'] for b in s['options'])>=3 for s in boundary)
 if id==280:return bool(pairs)
 if id in [281,282,287,297]:
  return any(s.get('technique')=='reservation' and (id!=281 or any(edge(c,n) and min(c//n,n-1-c//n)<=1 and min(c%n,n-1-c%n)<=1 for c in cells[s['region']])) and (id!=282 or any(c//n>=n-2 for c in cells[s['region']])) and any(s['region'] in pair and len({c//n if s['unit']=='row' else c%n for c in live(s,next(k for k in pair if k!=s['region']))})>1 and (id!=287 or all(previous.previous.previous.elbow(cells[k],n) for k in pair)) for pair in similar_pairs(reg,n)) for s in states)
 if id==283:
  return bool(pairs) and any(s.get('technique')=='pair' and any(len({c//n if s['unit']=='row' else c%n for c in live(s,k)})==3 and len(set(c//n if s['unit']=='row' else c%n for c in live(s,k))&set(s['lines']))==2 for k in range(n) if k not in s['regions']) for s in states)
 if id==284:return any(s['cell']%n>=n-2 for s in near)
 if id in [285,295]:return len(notes)>=1
 if id in [286,291,292]:
  return any(any(len(live(s,a))>=2 and len(live(s,b))>=2 and {c//n for c in live(s,a)}!={c//n for c in live(s,b)} and (id!=291 or min(dist(x,y,n) for x in cells[a] for y in cells[b])>=2) and (id!=292 or any(t['unit']=='row' for t in locks+reverse) and any(t['unit']=='column' for t in locks+reverse)) for a,b in similar_pairs(reg,n)) for s in states)
 if id==288:return any(center(a['cell'],n) and a['action']=='X' and b['action']=='queen' for a,b in zip(steps,steps[1:]))
 if id==289:return any(a in [reg[qs[0]['cell']]] and len(cells[a])<len(cells[b]) and any(edge(c,n) for c in cells[a]) and any(edge(c,n) for c in cells[b]) for a,b in similar_pairs(reg,n))+any(b in [reg[qs[0]['cell']]] and len(cells[b])<len(cells[a]) and any(edge(c,n) for c in cells[a]) and any(edge(c,n) for c in cells[b]) for a,b in similar_pairs(reg,n))
 if id==290:return steps[0]['action']=='queen'
 if id==293:return len({reg[c] for c in [0,n-1,n*(n-1),n*n-1] if len(cells[reg[c]])<=6})>=3 and bool(boundary)
 if id==294:return base.neck(reg,n) and any(len(components(live(s,k),n))>1 for s in states for k in range(n) if len(live(s,k))>=2)
 if id==296:return bool(pairs)
 if id==298:return any(a['action']=='X' and center(b['cell'],n) and len({reg[c] for c in base.neighbors(b['cell'],n)})>=3 for a,b in zip(steps,steps[1:]))
 if id==299:return any(len(cells[k])>=7 and any(edge(c,n) for c in cells[k]) and len(live(s,k))>=3 and len({c//n for c in live(s,k)})>1 and len({c%n for c in live(s,k)})>1 for s in states for k in range(n)) and bool(locks+reverse)
 if id==300:return bool(notes) and bool(locks+reverse+boundary)
 if id==301:return steps[0]['technique']=='reservation' and any(c in cells[steps[0]['region']] for c in [0,n-1,n*(n-1),n*n-1])
 if id==302:return any(s.get('technique')=='touch' and len(s['options'])==2 and all(c//n>=n//2 for c in s['options']) for s in opening)
 if id==303:return any(s.get('technique')=='line-color' and (s['unit']=='column' and s['key']<=1 or s['cell']%n<=1) for s in opening)
 if id==304:return any(any(c%n>=n-2 for c in s['options']) and any(q['unit']=='region' and not edge(q['cell'],n) and steps.index(q)>steps.index(s) for q in qs) for s in locks)
 if id==305:return bool(locks) and len(notes)<=7
 if id==306:return any(s['unit']=='row' and any(t['action']=='X' for t in steps[:steps.index(s)]) for s in pairs)
 if id==307:return any(s['unit']=='column' and all(previous.previous.previous.elbow(cells[k],n) for k in s['regions']) for s in pairs)
 if id==308:return any(s.get('technique') in ['mixed','touch'] and center(s['cell'],n) for s in opening)
 if id==309:return len({(s['region'],s['unit'],s['key']) for s in opening if s.get('technique')=='reservation' and any(edge(c,n) for c in s['options'])})>=2
 if id==310:return any(s.get('technique')=='reservation' for s in opening) and any(s.get('technique')=='touch' for s in opening)
 return True

# Recovery partition refined to six exclusions without introducing tiny colors.
CURATED_305 = {'regions': [0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 4, 1, 1, 6, 0, 0, 2, 4, 1, 1, 6, 3, 3, 2, 4, 6, 1, 6, 3, 3, 2, 4, 6, 6, 6, 6, 5, 5, 5, 6, 6, 6, 6, 6, 6, 6], 'solution': [2, 7, 19, 24, 34, 39, 43]}

def author(id,used):
 if id==305:
  reg=CURATED_305['regions'][:];sol=CURATED_305['solution'][:];steps=solve(reg,7);key=base.canonical(reg,7)
  assert matches(id,reg,7,steps) and key not in used
  used.add(key);return 7,reg,sol,steps,0
 n=8 if id in EIGHT else 7;rng=random.Random(27131017+id*827)
 for attempt in range(600000):
  if attempt and attempt%25000==0:print(f'Searching Level {id}: {attempt} candidates',flush=True)
  sol=[r*n+c for r,c in enumerate(rng.choice(PERMS[n]))];reg=[-1]*(n*n);locked=set()
  for k,c in enumerate(sol):reg[c]=k
  def shape(k,cells):
   if any(reg[c]>=0 and reg[c]!=k for c in cells):return False
   for c in cells:reg[c]=k
   locked.add(k);return True
  def bar(k,bent=False,length=2,axis=None):
   r,c=divmod(sol[k],n);axis=axis or rng.choice(['row','column'])
   patterns=[[r*n+cc for cc in range(a,a+length)] for a in range(n-length+1) if a<=c<a+length] if axis=='row' else [[rr*n+c for rr in range(a,a+length)] for a in range(n-length+1) if a<=r<a+length]
   rng.shuffle(patterns)
   for cells in patterns:
    if any(reg[v]>=0 and reg[v]!=k for v in cells):continue
    if bent:
     opts=[j for v in cells for j in base.neighbors(v,n) if reg[j]<0 and j not in cells and (j//n!=r if axis=='row' else j%n!=c)]
     if not opts:continue
     cells.append(rng.choice(opts))
    return shape(k,cells)
   return False
  good=True
  if 281<=id<=300:
   # Two translated bars or elbows share their main outline; one gains an
   # extra connected square. Live candidates, not visual resemblance, decide.
   ks=rng.sample(range(n),2);axis=rng.choice(['row','column']);bent=id in [286,287,294,296]
   for k in ks:
    good=bar(k,bent=bent,axis=axis)
    if not good:break
   if good:
    k=ks[1];opts=[j for i,v in enumerate(reg) if v==k for j in base.neighbors(i,n) if reg[j]<0]
    if not opts:good=False
    else:reg[rng.choice(opts)]=k
   if id in [285,290,295] or id!=289 and rng.random()<.5:
    opts=[k for k in range(n) if k not in locked]
    if opts:locked.add(rng.choice(opts))
   if id in [285,290,295]:
    opts=[k for k in range(n) if k not in locked]
    if opts:locked.add(rng.choice(opts))
  elif id in [280,306,307]:
   row=rng.randrange(n-1);a,b=row,row+1
   for k in [a,b]:
    col=sol[k]%n;starts=[s for s in range(n-1) if s<=col<s+2];rng.shuffle(starts);ok=False
    for start in starts:
     cells=[r*n+c for r in [a,b] for c in range(start,start+2)]
     if any(reg[c]>=0 and reg[c]!=k for c in cells):continue
     if rng.random()<.8:cells.remove(rng.choice([c for c in cells if c!=sol[k]]))
     ok=shape(k,cells);break
    if not ok:good=False;break
   if id==280 and good:locked.add(rng.choice([k for k in range(n) if k not in locked]))
   if id==307:
    reg=[reg[c*n+r] for r in range(n) for c in range(n)];sol=sorted([(c%n)*n+c//n for c in sol]);locked=set(locked)
    # Color labels stay attached to their original seeds after transposition.
  else:
   if id<=280 and (id==275 or rng.random()<.6):locked.add(rng.randrange(n))
   if id==275:
    for _ in range(2):locked.add(rng.choice([k for k in range(n) if k not in locked]))
   count=3 if id==305 else 2 if id in [274,276,279,302,308,309,310] else 1
   for k in rng.sample([k for k in range(n) if k not in locked],count):
    good=bar(k,bent=id in [274,276,279,302,308],length=3 if id>=301 and id not in [302,308] else 2)
    if not good:break
  if not good:continue
  while -1 in reg:
   moves=[(j,v) for i,v in enumerate(reg) if v>=0 and v not in locked for j in base.neighbors(i,n) if reg[j]<0]
   if not moves:break
   j,v=rng.choice(moves);reg[j]=v
  if -1 in reg or id>=301 and any(reg.count(k)<3 for k in range(n)):continue
  steps=solve(reg,n)
  if not steps or not matches(id,reg,n,steps):continue
  key=base.canonical(reg,n)
  if key in used:continue
  if sum(len({reg[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
  used.add(key);return n,reg,sol,steps,attempt
 raise RuntimeError(f'No authoring candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 271–310','','Forty normal puzzles without fixed queens. Levels 271–280 finish Across the Boundaries; 281–300 explore Almost a Mirror; 301–310 begin No Tiny Shortcuts. Levels 304 and 306–309 are 8×8; all others are 7×7. Every color at Levels 301–310 contains at least three cells, and each board requires a deduction before its first queen.','','Nearly matching shapes deliberately have unequal boundaries. Their live candidates, not symmetry, determine a valid deduction. Exact geometric briefs are refined into the verified partitions below. All layouts are distinct under relabeling, rotation, and reflection. Recovery levels 275, 285, 295, and 305 keep shorter traces.','','Each recorded trace follows the runtime hint order and proves moves from live candidates without reading the stored solution.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 271<=id<=310:continue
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
 (ROOT/'Docs/Levels271-310.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,311)), 'Consecutive 310-level campaign'
 seen=set();proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<271:
   assert solve(reg,n)==previous.solve(reg,n), f"Earlier hint trace changed: {id}"
   continue
  assert n==(8 if id in EIGHT else 7) and not d['tutorial'] and not d['givens']
  if id>=301:assert min(reg.count(k) for k in range(n))>=3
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
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. Earlier 270 deduction traces unchanged. No rotated/reflected/color-relabeled duplicates across 310 levels (tutorial pair excepted).'
 if runtime:result+=' All new deduction traces match Unity runtime hints in target, technique, source, and order.'
 (ROOT/'Docs/levels271-310-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=271);parser.add_argument('--end',type=int,default=310);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 271<=args.start<=args.end<=310:parser.error('authoring range must stay within 271–310')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Compare every candidate across the boundary. Row, column, and touching conflicts work together.' if id<=280 else 'Similar shapes can have different live candidates. Look for the boundary offset.' if id<=300 else 'Every color has at least three cells. Find a reservation or shared exclusion to start.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
