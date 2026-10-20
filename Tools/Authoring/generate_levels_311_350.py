"""Author and verify Levels 311–350, including three-color line reservations."""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_271_310 as previous
base=previous.base;ROOT=Path(__file__).resolve().parents[2]
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text();PERMS=previous.PERMS
components=previous.components;analyze=previous.analyze
edge=previous.edge;center=previous.center;dist=previous.dist;touch=previous.touch
SEVEN={315,321,322,323,325,330,335}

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
 def cells(bits):
  result=[]
  while bits:
   bit=bits&-bits;result.append(bit.bit_length()-1);bits-=bit
  return result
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
  steps.append(removal);available&=~(1<<removal['cell'])
 return None

FOCUS={
311:'Separated colors form a pair before the first queen; every region has at least three cells.',
312:'Horizontal and vertical reservations both precede the first single.',
313:'Three corner-adjacent colors remain broad; candidate lines supply the opening.',
314:'A connected neck survives while a line reservation narrows its live candidates.',
315:'A clear line reservation and a shorter recovery trace without tiny colors.',
316:'A color pair leads to a lock and shared touching before the opening queen.',
317:'An unequal boundary exposes an opening reservation.',
318:'A multi-color junction supplies an all-candidate exclusion before the first queen.',
319:'An extended edge color participates in the opening reservation chain.',
320:'An edge reservation and an interior interaction open the no-tiny-color finale.',
321:'Three colors reserve three rows and exclude an outside color near the upper-left.',
322:'A lower three-row reservation precedes a queen above the reserved rows.',
323:'Unequal left-side shapes jointly reserve three rows.',
324:'A right-side trio removes candidates from its three-row set.',
325:'One visible row-triple relationship and a shorter singles finish.',
326:'A two-color pair precedes the three-color row reservation.',
327:'Two bent colors and a third region jointly reserve three rows.',
328:'A triple through the middle of the board precedes an edge single.',
329:'Separated colors share a three-row union.',
330:'A row triple is followed by a straightforward color lock.',
331:'Separated live candidate pockets contribute to a three-row union.',
332:'A column reservation precedes and prepares a row triple.',
333:'A fourth compact possibility surrounds the valid three-color set.',
334:'A connected color extends beyond the triple rows; only its live candidates count.',
335:'A clean row triple and short follow-up provide a recovery.',
336:'A row triple is followed by a two-color pair.',
337:'An earlier exclusion removes the extra row and exposes a triple.',
338:'One row-triple relationship removes candidates from multiple other colors.',
339:'A long connected color enters a triple through separated live pockets.',
340:'A row triple, pair, and forced placement cascade close the chapter.',
341:'Three colors reserve three columns and exclude a fourth color.',
342:'A lower column trio precedes a queen near the top.',
343:'Three left-side shapes jointly reserve three columns.',
344:'A right-side column triple narrows a broad outside color.',
345:'One visible column-triple relationship and a shorter follow-up.',
346:'A row reservation prepares the three-column set.',
347:'Bent colors and a third connected shape jointly reserve three columns.',
348:'A central triple precedes an outside region single.',
349:'Separated edge colors contribute to one three-column reservation.',
350:'A column triple and a line-to-color lock complete the checkpoint.'}

def matches(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen']
 opening=steps[:steps.index(qs[0])]
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color']
 pairs=[s for s in notes if s['technique']=='pair'];triples=[s for s in notes if s['technique']=='triple']
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 if len(notes)>(9 if id in [315,325,335,345] else 29):return False
 if id<=320:
  if min(map(len,cells.values()))<3 or not opening:return False
  if id==311:return any(s.get('technique')=='pair' and max(dist(a,b,n) for a in s['options'] for b in s['options'])>=4 for s in opening)
  if id==312:return {'row','column'}<={s['unit'] for s in opening if s.get('technique')=='reservation'}
  if id==313:return len({reg[c] for c in [0,n-1,n*(n-1),n*n-1] if 3<=len(cells[reg[c]])<=8})>=3
  if id==314:return base.neck(reg,n) and bool(locks)
  if id==315:return bool(locks)
  if id==316:return any(steps.index(a)<steps.index(b)<steps.index(c) for a in pairs for b in locks+reverse for c in opening if c.get('technique')=='touch')
  if id==317:return any(s.get('technique')=='reservation' for s in opening)
  if id==318:return any(s.get('technique') in ['touch','mixed'] and len({reg[c] for c in base.neighbors(s['cell'],n)})>=3 for s in opening)
  if id==319:return any(s.get('technique')=='reservation' and any(len(cells[reg[c]])>=8 and edge(c,n) for c in s['options']) for s in opening)
  if id==320:return any(s.get('technique')=='reservation' and any(edge(c,n) for c in s['options']) for s in opening) and any(s.get('technique') in ['touch','mixed','line-color'] and center(s['cell'],n) for s in opening)
 axis='row' if id<=340 else 'column'
 triples=[s for s in triples if s['unit']==axis]
 if not triples:return False
 # The chapter technique must actually be needed, not an optional shortcut.
 if previous.solve(reg,n):return False
 first=triples[0];idx=steps.index(first)
 states=None
 def before(s):return steps.index(s)<idx
 def after(s):return steps.index(s)>idx
 if id==321:return any(any(c//n<=2 and c%n<=2 for c in s['options']) for s in triples)
 if id==322:return any(min(s['lines'])>=n//2 and any(q['cell']//n<min(s['lines']) and steps.index(q)>steps.index(s) for q in qs) for s in triples)
 if id==323:return any(any(c%n<=1 for c in s['options']) for s in triples)
 if id==324:return any(any(c%n>=n-2 for c in s['options']) for s in triples)
 if id in [325,335,345]:return len({(tuple(s['regions']),tuple(s['lines'])) for s in triples})==1
 if id==326:return any(before(s) for s in pairs)
 if id in [327,347]:return any(sum(previous.previous.previous.previous.elbow(cells[k],n) for k in s['regions'])>=2 for s in triples)
 if id==328:return any(any(center(c,n) for c in s['options']) and any(edge(q['cell'],n) and steps.index(q)>steps.index(s) for q in qs) for s in triples)
 if id in [329,349]:return any(max(dist(a,b,n) for a in s['options'] for b in s['options'])>=n-2 and (id!=349 or sum(any(edge(c,n) for c in cells[k]) for k in s['regions'])>=2) for s in triples)
 if id==330:return any(after(s) for s in locks)
 if id in [331,339]:return any(any(len(components([c for c in s['options'] if reg[c]==k],n))>1 and (id!=339 or len(cells[k])>=8) for k in s['regions']) for s in triples)
 if id==332:return any(before(s) and s['unit']=='column' for s in locks)
 if id==333:return sum(len(cells[k])<=6 and any(edge(c,n) for c in cells[k]) for k in range(n))>=4
 if id==334:return any(any(len({c//n for c in cells[k]})>3 for k in s['regions']) for s in triples)
 if id==336 or id==340:return any(after(s) for s in pairs)
 if id==337:return any(s['action']=='X' for s in steps[:idx]) and any(len({c//n for c in cells[k]})>3 for k in first['regions'])
 if id==338:return any(len({reg[t['cell']] for t in triples if t['regions']==s['regions'] and t['lines']==s['lines']})>=2 for s in triples)
 if id==341:return True
 if id==342:return any(any(c//n>=n-2 for c in s['options']) and any(q['cell']//n<=1 and steps.index(q)>steps.index(s) for q in qs) for s in triples)
 if id==343:return any(max(s['lines'])<=n//2 for s in triples)
 if id==344:return any(min(s['lines'])>=n//2-1 and len(cells[reg[s['cell']]])>=7 for s in triples)
 if id==346:return any(before(s) and s['unit']=='row' for s in locks)
 if id==348:return any(any(center(c,n) for c in s['options']) and any(q['unit']=='region' and steps.index(q)>steps.index(s) for q in qs) for s in triples)
 if id==350:return bool(reverse)
 return True

def author(id,used):
 n=7 if id in SEVEN else 8;rng=random.Random(35031123+id*839)
 seeds=[d for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')) if (d:=json.loads(p.read_text()))['size']==n and (301<=d['id']<=320 if id<=320 else 201<=d['id']<=350)]
 if id<=320:seeds=[d for d in seeds if min(d['regions'].count(k) for k in range(n))>=3]
 for attempt in range(500000):
  if attempt and attempt%5000==0:print(f'Mutating Level {id}: {attempt} connected partitions',flush=True)
  seed=rng.choice(seeds);reg=seed['regions'][:];original=reg[:];sol=seed['solution'][:];fixed=set(sol)
  for _ in range(rng.randint(35,105)):
   cell=rng.randrange(n*n)
   if cell in fixed:continue
   old=reg[cell]
   if id<=320 and reg.count(old)<=3:continue
   options=[reg[v] for v in base.neighbors(cell,n) if reg[v]!=old]
   if not options:continue
   reg[cell]=rng.choice(options)
   if len(components([c for c,v in enumerate(reg) if v==old],n))!=1:reg[cell]=old
  if sum(a!=b for a,b in zip(reg,original))<8 or len({a for a,b in zip(reg,original) if a!=b})<3:continue
  # Explore orientations only after the costly logical solve succeeds.
  steps=previous.solve(reg,n) if id<=320 else solve(reg,n)
  if not steps:continue
  if id>=321 and (not any(s.get('technique')=='triple' for s in steps) or previous.solve(reg,n)):continue
  for oriented,queens in previous.previous.orientations(reg,sol,n):
   trace=steps if oriented==reg else solve(oriented,n)
   if not trace or not matches(id,oriented,n,trace):continue
   key=base.canonical(oriented,n)
   if key in used:continue
   if sum(len({oriented[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
   used.add(key);return n,oriented,queens,trace,attempt
 raise RuntimeError(f'No mutation candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 311–350','','Forty normal puzzles without fixed queens. Levels 311–320 finish No Tiny Shortcuts; 321–340 introduce three-color row reservations; 341–350 introduce three-color column reservations. Levels 315, 321–323, 325, 330, and 335 are 7×7; the others are 8×8. Every color in Levels 311–320 has at least three cells.','','A triple counts three unfinished colors whose live candidates occupy only three rows or columns. Their three queens reserve that set, excluding other colors there. The colors need not each span all three lines. Earlier singles, reservations, all-candidate exclusions, and pairs remain preferred. Each new triple board requires its chapter technique to complete the recorded logical solve.','','Exact geometric briefs are refined into the independently verified partitions below. All layouts differ under rotation, reflection, and color relabeling. Recovery levels 315, 325, 335, and 345 keep shorter traces. Every recorded move follows the runtime hint order and is proved from live candidates without consulting the stored solution.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 311<=id<=350:continue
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
  lines.append('')
 (ROOT/'Docs/Levels311-350.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,351)), 'Consecutive 350-level campaign'
 seen=set();proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<311:
   assert solve(reg,n)==previous.solve(reg,n), f"Earlier hint trace changed: {id}"
   continue
  assert n==(7 if id in SEVEN else 8) and not d['tutorial'] and not d['givens']
  if 311<=id<=320:assert min(reg.count(k) for k in range(n))>=3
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
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. Earlier 310 deduction traces unchanged. No rotated/reflected/color-relabeled duplicates across 350 levels (tutorial pair excepted).'
 if runtime:result+=' All new deduction traces match Unity runtime hints in target, technique, source, and order.'
 (ROOT/'Docs/levels311-350-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=311);parser.add_argument('--end',type=int,default=350);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 311<=args.start<=args.end<=350:parser.error('authoring range must stay within 311–350')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Every color has at least three cells. Find a reservation or shared exclusion to start.' if id<=320 else 'Three colors can reserve three rows. Count their live candidate rows together.' if id<=340 else 'Three colors can reserve three columns. Count their live candidate columns together.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
