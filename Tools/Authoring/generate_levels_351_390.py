"""Author and independently verify Levels 351–390 and grouped solve traces."""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_311_350 as previous
base=previous.base;ROOT=Path(__file__).resolve().parents[2]
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text();PERMS=previous.PERMS
solve=previous.solve;components=previous.components
edge=previous.edge;center=previous.center;dist=previous.dist;touch=previous.touch
orientations=previous.previous.previous.orientations
elbow=previous.previous.previous.previous.previous.elbow

def grouped_solve(reg,n):
 rows=[sum(1<<(r*n+c) for c in range(n)) for r in range(n)]
 cols=[sum(1<<(r*n+c) for r in range(n)) for c in range(n)]
 colors=[sum(1<<i for i,v in enumerate(reg) if v==k) for k in range(n)]
 units=[('row',k,b) for k,b in enumerate(rows)]+[('column',k,b) for k,b in enumerate(cols)]+[('region',k,b) for k,b in enumerate(colors)]
 conflicts=[]
 for i in range(n*n):
  r,c=divmod(i,n);near=sum(1<<(rr*n+cc) for rr in range(max(0,r-1),min(n,r+2)) for cc in range(max(0,c-1),min(n,c+2)))
  conflicts.append(rows[r]|cols[c]|colors[reg[i]]|near)
 available=(1<<(n*n))-1;placed=0;steps=[]
 def cells(bits):
  result=[]
  while bits:
   bit=bits&-bits;result.append(bit.bit_length()-1);bits-=bit
  return result
 def group(step):
  options=step['options'];kind=step['technique'];axis=step['unit'];key=step['key']
  possible=cells(available)
  if kind=='reservation':return [c for c in possible if reg[c]!=step['region'] and (c//n if axis=='row' else c%n)==key]
  if kind in ['pair','triple']:return [c for c in possible if reg[c] not in step['regions'] and (c//n if axis=='row' else c%n) in step['lines']]
  if kind=='line-pair':return [c for c in possible if (c//n if axis=='row' else c%n) not in step['keys'] and (c%n if axis=='row' else c//n) in step['lines']]
  source=rows[key] if axis=='row' else cols[key] if axis=='column' else colors[key]
  outside=[c for c in possible if not source&(1<<c)]
  if kind=='line-color':return [c for c in outside if reg[c]==step['region']]
  if kind=='touch':return [c for c in outside if all(touch(c,v,n) for v in options)]
  return [c for c in outside if all(conflicts[v]&(1<<c) for v in options)]
 for _ in range(n*n*3):
  if placed.bit_count()==n:return steps
  remaining=[(kind,k,b,b&available) for kind,k,b in units if not b&placed]
  if any(not opts for kind,k,b,opts in remaining):return None
  single=next(((kind,k,opts.bit_length()-1) for kind,k,b,opts in remaining if opts.bit_count()==1),None)
  if single:
   kind,k,c=single;steps.append(dict(action='queen',cell=c,cells=[c],unit=kind,key=k));placed|=1<<c;available&=~conflicts[c];continue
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
  if lock:
   lock['cells']=group(lock);steps.append(lock);available&=~sum(1<<c for c in lock['cells']);continue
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
  if not removal:
   unfinished=[k for k in range(n) if not colors[k]&placed]
   for axis,bands in [('row',rows),('column',cols)]:
    masks={k:sum(1<<line for line,band in enumerate(bands) if colors[k]&available&band) for k in unfinished}
    for trio in itertools.combinations(unfinished,3):
     union=masks[trio[0]]|masks[trio[1]]|masks[trio[2]]
     if union.bit_count()!=3:continue
     lines=[k for k in range(n) if union&(1<<k)]
     targets=available&(bands[lines[0]]|bands[lines[1]]|bands[lines[2]])&~(colors[trio[0]]|colors[trio[1]]|colors[trio[2]])
     if targets:
      options=[c for k in trio for c in cells(colors[k]&available)]
      removal=dict(action='X',cell=(targets&-targets).bit_length()-1,unit=axis,key=lines[0],regions=list(trio),lines=lines,technique='triple',options=options);break
    if removal:break
  if not removal:return None
  removal['cells']=group(removal);steps.append(removal);available&=~sum(1<<c for c in removal['cells'])
 return None

FOCUS={
351:'Separated candidate pockets jointly reserve three columns.',
352:'A row lock removes an extra live column before the column triple.',
353:'A valid three-color subset is found among four compact edge possibilities.',
354:'A connected neck contributes two live columns to the three-column union.',
355:'One clear column-triple relationship and a shorter recovery finish.',
356:'A column triple leads to a row color-pair and a forced queen.',
357:'A preparatory exclusion reveals the three-column reservation.',
358:'A column triple removes candidates from several other colors near the interior.',
359:'A long returning color enters a column triple through separated pockets.',
360:'A column triple combines with a row reservation and touching deductions.',
361:'A region-row pair precedes a row-to-column line pair.',
362:'A lower column color-pair precedes an upper row reservation.',
363:'A left-side line-to-color lock precedes a row triple.',
364:'A right-side column triple precedes a region single on the left.',
365:'One familiar pair and a short recovery trace.',
366:'A color reservation precedes a subset deduction.',
367:'Bent colors reserve lines before a line-line pair becomes useful.',
368:'A central triple precedes a line-to-color lock on an outer line.',
369:'Edge color-pairs precede an interior forced queen.',
370:'Two different subset types form a compact checkpoint.',
371:'A separated color-pair precedes a line pair.',
372:'Both row-based and column-based subsets occur before the next queen.',
373:'Three compact corner colors offer several candidates for a useful subset.',
374:'Separated live pockets in a connected color jointly reserve lines.',
375:'A pair-to-lock recovery with a short follow-up.',
376:'A triple creates a pair and then a color-to-line reservation.',
377:'An earlier exclusion prepares the next subset relationship.',
378:'A subset clears an interior junction before shared touching.',
379:'A long returning color participates in linked row and column subsets.',
380:'Row, column, and color reservations combine in one logical chain.',
381:'An edge lock leads through a region single and pair to an interior queen.',
382:'A lower region single starts a sustained chain ending near the top.',
383:'A left-column reservation precedes a row pair on the right.',
384:'A right-side touching exclusion precedes a left-side color lock.',
385:'A short familiar grouped chain offers relief.',
386:'Successive row and column reservations link the solve.',
387:'A bent color pair leads through a shared exclusion to another pair.',
388:'A central single sends two subsequent deductions outward.',
389:'Edge deductions precede a central triple.',
390:'Four established deduction techniques form a sustained checkpoint.'}

def matches_trace(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen']
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color']
 pairs=[s for s in notes if s['technique']=='pair'];triples=[s for s in notes if s['technique']=='triple'];lines=[s for s in notes if s['technique']=='line-pair']
 subsets=pairs+triples+lines;near=[s for s in notes if s['technique']=='touch'];cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 if len(notes)>(9 if id in [355,365,375,385] else 17 if id==370 else 29):return False
 before=lambda a,b:steps.index(a)<steps.index(b)
 column=[s for s in triples if s['unit']=='column']
 if id<=360 and (not column or previous.previous.solve(reg,n)):return False
 if 361<=id<=380 and not subsets:return False
 if id>=381:
  groups=grouped_solve(reg,n)
  if not groups:return False
  group_notes=[s for s in groups if s['action']=='X']
  if id==385:return 2<=len(group_notes)<=4
  if not 6<=len(group_notes)<=13 or len({s['technique'] for s in group_notes})<3:return False
  if next(i for i,s in enumerate(groups) if s['action']=='queen')>6:return False
 if id in [351,359]:return any(any(len(components([c for c in s['options'] if reg[c]==k],n))>1 and (id!=359 or len(cells[k])>=8) for k in s['regions']) for s in column)
 if id==352:return any(before(a,b) and a['unit']=='row' and any(len({c%n for c in cells[k]})>3 for k in b['regions']) for a in locks for b in column)
 if id==353:return sum(len(cells[k])<=6 and any(edge(c,n) for c in cells[k]) for k in range(n))>=4
 if id==354:return any(any(len({c%n for c in s['options'] if reg[c]==k})==2 and any(len(components(set(cells[k])-{c},n))>1 for c in cells[k]) for k in s['regions']) for s in column)
 if id==355:return len({(tuple(s['regions']),tuple(s['lines'])) for s in column})==1
 if id==356:return any(before(a,b) and b['unit']=='row' and any(before(b,q) for q in qs) for a in column for b in pairs)
 if id==357:return any(before(a,b) for a in notes for b in column if a is not b)
 if id==358:return any(len({reg[c] for t in column if t['regions']==s['regions'] and t['lines']==s['lines'] for c in t.get('cells',[t['cell']])})>=2 and any(center(c,n) for t in column for c in t.get('cells',[t['cell']])) for s in column)
 if id==360:return bool(near) and any(s['unit']=='row' for s in locks)
 if id==361:return any(a['unit']=='row' and b['unit']=='row' and before(a,b) for a in pairs for b in lines)
 if id==362:return any(a['unit']=='column' and any(c//n>=n//2 for c in a['options']) and b['unit']=='row' and b['key']<n//2 and before(a,b) for a in pairs for b in locks)
 if id==363:return any(before(a,b) and (a['cell']%n<=2 or any(c%n<=1 for c in a['options'])) and b['unit']=='row' for a in reverse for b in triples)
 if id==364:return any(any(c%n>=n-2 for c in a['options']) and before(a,q) and q['unit']=='region' and q['cell']%n<=2 for a in column for q in qs)
 if id==365:return bool(pairs)
 if id==366:return any(before(a,b) for a in locks for b in subsets)
 if id==367:return bool(lines) and any(any(elbow(cells[k],n) for k in a.get('regions',[a.get('region',reg[a['cell']])])) and before(a,b) for a in locks+pairs for b in lines)
 if id==368:return any(any(center(c,n) for c in a['options']) and before(a,b) and (b['key'] in [0,n-1] or edge(b['cell'],n)) for a in triples for b in reverse)
 if id==369:return any(any(edge(c,n) for c in a['options']) and before(a,q) and center(q['cell'],n) for a in pairs for q in qs)
 if id==370:return len({s['technique'] for s in subsets})>=2
 if id==371:return any(max(dist(a,b,n) for a in s['options'] for b in s['options'])>=4 and before(s,l) for s in pairs for l in lines)
 if id==372:return any(a['unit']!=b['unit'] and before(a,b) and not any(before(a,q) and before(q,b) for q in qs) for a in subsets for b in subsets)
 if id==373:return len({reg[c] for c in [0,n-1,n*(n-1),n*n-1] if len(cells[reg[c]])<=9})>=3
 if id==374:return any(any(len(components([c for c in s['options'] if reg[c]==k],n))>1 for k in s['regions']) for s in pairs+triples)
 if id==375:return any(before(a,b) for a in pairs for b in locks+reverse)
 if id==376:return any(before(a,b) and before(b,c) for a in triples for b in pairs for c in locks)
 if id==377:return len({s['technique'] for s in subsets})>=2 and any(before(a,b) for a in notes for b in subsets if a is not b)
 if id==378:return any(any(center(v,n) and len({reg[c] for c in base.neighbors(v,n)})>=3 for v in a.get('cells',[a['cell']])) and before(a,b) for a in subsets for b in near)
 if id==379:return {'row','column'}<={s['unit'] for s in subsets} and any(any(len(cells[k])>=8 for k in s['regions']) for s in pairs+triples)
 if id==380:return {'row','column'}<={s['unit'] for s in locks+subsets} and bool(reverse)
 if id==381:return any(any(edge(c,n) for c in a['options']) and before(a,b) and before(b,c) and before(c,d) and b['unit']=='region' and center(d['cell'],n) for a in locks for b in qs for c in pairs for d in qs)
 if id==382:return qs[0]['unit']=='region' and qs[0]['cell']//n>=n//2 and any(q['cell']//n<=1 for q in qs[1:])
 if id==383:return any(a['unit']=='column' and a['key']<=1 and before(a,b) and b['unit']=='row' and any(c%n>=n-2 for c in b['options']) for a in locks for b in pairs)
 if id==384:return any(a['cell']%n>=n-2 and before(a,b) and b['cell']%n<=2 for a in near for b in locks+reverse)
 if id==386:return {'row','column'}<={s['unit'] for s in locks} and len(locks)>=3
 if id==387:return any(any(elbow(cells[k],n) for k in a['regions']) and before(a,b) and before(b,c) and a['regions']!=c['regions'] for a in pairs for b in near+[s for s in notes if s['technique']=='mixed'] for c in pairs)
 if id==388:return any(center(q['cell'],n) and len([s for s in notes if before(q,s) and edge(s['cell'],n)])>=2 for q in qs)
 if id==389:return any(any(center(c,n) for c in b['options']) and len([a for a in locks+near if before(a,b) and edge(a['cell'],n)])>=2 for b in triples)
 if id==390:return len({s['technique'] for s in notes})>=4
 return True

def matches(id,reg,n,steps):
 if not matches_trace(id,reg,n,steps):return False
 grouped=grouped_solve(reg,n)
 return bool(grouped) and matches_trace(id,reg,n,grouped)

def expanded_seeds():
 result=[]
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text())
  if d['size']==8:result.append(d)
  elif d['size']==7 and 201<=d['id']<=270:
   for reg,sol in orientations(d['regions'],d['solution'],7):
    if sol[-1]%7>=6:continue
    out=[reg[min(r,6)*7+min(c,6)] for r in range(8) for c in range(8)];out[63]=7
    result.append(dict(id=d['id'],regions=out,solution=[c//7*8+c%7 for c in sol]+[63],size=8))
 return result

def author(id,used):
 n=8;rng=random.Random(35139029+id*857);seeds=expanded_seeds()
 if id in [361,367,371]:seeds=[d for d in seeds if 241<=d['id']<=260]
 elif id<=360 or id in [363,364,368,376,389]:seeds=[d for d in seeds if d['id']>=321]
 elif id in [365,375,385]:seeds=[d for d in seeds if d['id']>=301]
 for attempt in range(400000):
  if attempt and attempt%5000==0:print(f'Searching Level {id}: {attempt} partitions',flush=True)
  seed=rng.choice(seeds);reg=seed['regions'][:];original=reg[:];sol=seed['solution'][:];fixed=set(sol)
  for _ in range(rng.randint(40,115)):
   cell=rng.randrange(64)
   if cell in fixed:continue
   old=reg[cell];opts=[reg[c] for c in base.neighbors(cell,8) if reg[c]!=old]
   if not opts:continue
   reg[cell]=rng.choice(opts)
   if len(components([c for c,v in enumerate(reg) if v==old],8))!=1:reg[cell]=old
  if sum(a!=b for a,b in zip(original,reg))<10 or len({a for a,b in zip(original,reg) if a!=b})<3:continue
  steps=solve(reg,8)
  if not steps:continue
  if id<=360 and not any(s.get('technique')=='triple' for s in steps):continue
  if id in [361,367,371] and not any(s.get('technique')=='line-pair' for s in steps):continue
  for oriented,queens in orientations(reg,sol,8):
   trace=steps if oriented==reg else solve(oriented,8)
   if not trace or not matches(id,oriented,8,trace):continue
   key=base.canonical(oriented,8)
   if key in used:continue
   if sum(len({oriented[r*8+c] for r,c in enumerate(p)})==8 for p in PERMS[8])!=1:continue
   used.add(key);return 8,oriented,queens,trace,attempt
 raise RuntimeError(f'No candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 351–390','','Forty normal 8×8 puzzles without fixed queens. Levels 351–360 finish Three Colors, Three Columns; Levels 361–380 combine familiar subset techniques in Crossroads; Levels 381–390 start Long, Fair Chains. No new rule or guessing is required.','','Exact geometric briefs are refined into the verified connected partitions below. Every partition differs from all earlier boards under rotation, reflection, and color relabeling. Recovery levels 355, 365, 375, and 385 have shorter paths. Except for recovery Level 385, long-chain boards require six or more grouped exclusions across at least three techniques; their first queen arrives within six grouped deductions.','','Each legacy trace is independently proved from live candidates and checked against runtime hint order. The grouped walkthrough shows the player-facing decision path: one hint covers every related exclusion from the same proof.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 351<=id<=390:continue
  n=d['size'];reg=d['regions'];pos=lambda c:f'R{c//n+1}C{c%n+1}'
  lines += [f"## Level {id} — {d['title']}",'',f'{n}×{n} · {n} queens · normal gameplay.','','**Verified focus:** '+FOCUS[id],'','```text',*[' '.join(chr(65+reg[r*n+c]) for c in range(n)) for r in range(n)],'```','','**Solution:** '+', '.join(map(pos,d['solution']))+'.','','**Deduction trace:**']
  for s in solve(reg,n):
   unit=f"{s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1}"
   if s['action']=='queen':why='only candidate in '+unit
   elif s['technique']=='reservation':why=f"region {chr(65+s['region'])} reserves {unit}"
   elif s['technique']=='line-pair':why=f"{s['unit']}s {' and '.join(str(k+1) for k in s['keys'])} reserve {'columns' if s['unit']=='row' else 'rows'} {' and '.join(str(k+1) for k in s['lines'])}"
   elif s['technique'] in ['pair','triple']:why=f"regions {' and '.join(chr(65+k) for k in s['regions'])} reserve {s['unit']}s {' and '.join(str(k+1) for k in s['lines'])}"
   elif s['technique']=='line-color':why=f"{unit} reserves region {chr(65+s['region'])}"
   elif s['technique']=='touch':why=f"every candidate in {unit} touches this square"
   else:why=f"every candidate in {unit} conflicts here ({', '.join(s['reasons'])})"
   lines.append(f"- {s['action']} at {pos(s['cell'])}: {why}.")
  lines += ['', '**Grouped walkthrough:**']
  for s in grouped_solve(reg,n):
   if s['action']=='queen':lines.append('- Place queen at '+pos(s['cell'])+'.')
   else:
    if s['technique']=='reservation':source='region '+chr(65+s['region'])+' reserves '+s['unit']+' '+str(s['key']+1)
    elif s['technique'] in ['pair','triple']:source='regions '+', '.join(chr(65+k) for k in s['regions'])+' reserve '+s['unit']+'s '+', '.join(str(k+1) for k in s['lines'])
    elif s['technique']=='line-pair':source=s['unit']+'s '+', '.join(str(k+1) for k in s['keys'])+' reserve '+('columns ' if s['unit']=='row' else 'rows ')+', '.join(str(k+1) for k in s['lines'])
    else:source=s['technique']+' deduction from '+s['unit']+' '+(chr(65+s['key']) if s['unit']=='region' else str(s['key']+1))
    lines.append('- Mark X at '+', '.join(map(pos,s['cells']))+' — '+source+'.')
  lines.append('')
 (ROOT/'Docs/Levels351-390.md').write_text('\n'.join(lines))

def verify_groups(d,runtime):
 n=d['size'];reg=d['regions'];steps=grouped_solve(reg,n);available=set(range(n*n));queens=[];count=0
 exported=json.loads((ROOT/f"Docs/level-{d['id']}-grouped-deductions.json").read_text())['moves'] if runtime else None
 if runtime:assert len(exported)==len(steps)
 coord=lambda c,axis:c//n if axis=='row' else c%n
 def conflict(a,b):return a//n==b//n or a%n==b%n or reg[a]==reg[b] or touch(a,b,n)
 for i,step in enumerate(steps):
  targets=set(step['cells']);axis=step['unit'];k=step['key'];assert targets and targets<=available
  if step['action']=='queen':
   options={v for v in available if (reg[v]==k if axis=='region' else coord(v,axis)==k)}
   assert options==targets and len(targets)==1
   q=step['cell'];queens.append(q);available={v for v in available if not conflict(q,v)}
  else:
   kind=step['technique'];options=set(step['options']);assert len(options)>=2 and not targets&set(d['solution'])
   prefix=kind;key='';row=axis=='row';a=0 if row else 1
   if kind in ['pair','triple']:
    colors=step['regions'];lines=step['lines'];assert len(colors)==len(lines)==(2 if kind=='pair' else 3)
    assert not any(reg[q] in colors for q in queens)
    assert options=={v for v in available if reg[v] in colors}
    assert {coord(v,axis) for v in options}==set(lines)
    if kind=='pair':assert all({coord(v,axis) for v in options if reg[v]==color}==set(lines) for color in colors)
    expected={v for v in available if reg[v] not in colors and coord(v,axis) in lines}
    key=kind+':'+str(a)+':'+':'.join(map(str,colors))+':'+','.join(map(str,lines)) if kind=='pair' else kind+':'+str(a)+':'+','.join(map(str,colors))+':'+','.join(map(str,lines))
   elif kind=='line-pair':
    sources=step['keys'];lines=step['lines'];other='column' if row else 'row'
    assert not any(coord(q,axis) in sources for q in queens)
    assert options=={v for v in available if coord(v,axis) in sources}
    assert all({coord(v,other) for v in options if coord(v,axis)==source}==set(lines) for source in sources)
    expected={v for v in available if coord(v,axis) not in sources and coord(v,other) in lines}
    key=kind+':'+str(a)+':'+':'.join(map(str,sources))+':'+','.join(map(str,lines))
   elif kind=='reservation':
    color=step['region'];assert not any(reg[q]==color for q in queens)
    assert options=={v for v in available if reg[v]==color} and all(coord(v,axis)==k for v in options)
    expected={v for v in available if reg[v]!=color and coord(v,axis)==k}
    key=kind+':'+str(color)+':'+str(a)+':'+str(k)
   else:
    unit=lambda v:reg[v]==k if axis=='region' else coord(v,axis)==k
    assert not any(unit(q) for q in queens)
    assert options=={v for v in available if unit(v)}
    outside={v for v in available if not unit(v)}
    source=axis+' '+(chr(65+k) if axis=='region' else str(k+1))
    if kind=='line-color':
     color=step['region'];assert all(reg[v]==color for v in options)
     expected={v for v in outside if reg[v]==color};key=kind+':'+source+':'+str(color)
    elif kind=='touch':expected={v for v in outside if all(touch(v,c,n) for c in options)};key=kind+':'+source
    else:expected={v for v in outside if all(conflict(v,c) for c in options)};key='conflict:'+source
   assert targets==expected,f"Unproved grouped exclusion: {d['id']}"
   available-=targets
   if runtime:assert exported[i]['key']==key,(d['id'],key,exported[i]['key'])
  if runtime:assert exported[i]['markX']==(step['action']=='X') and sorted(exported[i]['cells'])==sorted(targets),(d['id'],i)
  count+=1
 assert set(queens)==set(d['solution'])
 return count

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,391)), 'Consecutive 390-level campaign'
 seen=set();proofs=0;group_proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<351:continue
  assert n==8 and not d['tutorial'] and not d['givens']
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
    elif step['technique']=='triple':
     trio=step['regions'];lines=step['lines'];assert len(set(trio))==3 and len(set(lines))==3
     assert not any(reg[q] in trio for q in queens)
     options=[v for v in available if reg[v] in trio]
     assert sorted({v//n if step['unit']=='row' else v%n for v in options})==lines
     assert all(len([v for v in options if reg[v]==k])>=2 for k in trio)
     assert reg[c] not in trio and (c//n if step['unit']=='row' else c%n) in lines
     assert set(options)==set(step['options'])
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
  group_proofs+=verify_groups(d,runtime)
  if runtime:
   hints=(ROOT/f'Docs/level-{id}-deductions.txt').read_text().splitlines();assert len(hints)==len(steps)
   for step,hint in zip(steps,hints):
    m=re.search(r'R(\d+) C(\d+)',hint);assert m and (int(m[1])-1)*n+int(m[2])-1==step['cell'], f'Runtime target mismatch: {id}'
    unit=f"{step['unit']} {chr(65+step['key']) if step['unit']=='region' else step['key']+1}"
    if step['action']=='queen':assert hint.startswith('Only ') and f'in {unit}.' in hint
    elif step['technique']=='line-pair':
     source='Rows' if step['unit']=='row' else 'Columns';destination='columns' if step['unit']=='row' else 'rows'
     assert hint.startswith(f"{source} {step['keys'][0]+1} and {step['keys'][1]+1} each have candidates only in {destination} {step['lines'][0]+1} and {step['lines'][1]+1}.")
    elif step['technique']=='triple':
     names=', '.join(chr(65+k) for k in step['regions'][:2])+' and '+chr(65+step['regions'][2])
     lines=', '.join(str(k+1) for k in step['lines'][:2])+' and '+str(step['lines'][2]+1)
     assert hint.startswith(f"Regions {names} have candidates only in {step['unit']}s {lines}.")
    elif step['technique']=='pair':
     assert hint.startswith('Regions '+chr(65+step['regions'][0])+' and '+chr(65+step['regions'][1]))
     assert f"only in {step['unit']}s {step['lines'][0]+1} and {step['lines'][1]+1}." in hint
    elif step['technique']=='reservation':assert f"This {step['unit']} belongs to region {chr(65+step['region'])}" in hint
    else:
     assert hint.startswith('Every possible queen in '+unit+' ')
     assert ('This color belongs' in hint if step['technique']=='line-color' else ' touches ' in hint if step['technique']=='touch' else ' conflicts ' in hint)
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. No rotated/reflected/color-relabeled duplicates across 390 levels (tutorial pair excepted).'
 result+=f' {group_proofs} grouped steps independently proved from live candidates.'
 if runtime:result+=' All new individual and grouped traces match Unity runtime hints in targets, technique, source, and order.'
 (ROOT/'Docs/levels351-390-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=351);parser.add_argument('--end',type=int,default=390);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 351<=args.start<=args.end<=390:parser.error('authoring range must stay within 351–390')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Count the live columns of three colors together. Their queens reserve that set of columns.' if id<=360 else 'Connect familiar row, column, and color reservations. Each deduction opens the next.' if id<=380 else 'Follow one clear deduction at a time. Grouped hints explain each link in the chain.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
