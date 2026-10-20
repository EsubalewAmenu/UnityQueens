"""Author and independently verify campaign Levels 431–470."""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_391_430 as previous
ROOT=Path(__file__).resolve().parents[2];DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
base=previous.base;solve=previous.solve;grouped_solve=previous.grouped_solve
components=previous.components;orientations=previous.orientations
edge=previous.edge;center=previous.center;dist=previous.dist;elbow=previous.elbow
verify_groups=previous.verify_groups;PERMS=previous.PERMS
EIGHT={435,441,442,443,445,450,455,461,462,463,465,470}
def expected_size(id):return 8 if id in EIGHT else 9
FOCUS={
431:'Distant live color candidates share a column reservation.',
432:'Row and column color reservations alternate on spacious shapes.',
433:'Three compact corner-adjacent colors offer several starting clues.',
434:'Direct shared exclusions resolve a broad connected region with a neck.',
435:'An immediate single and a shorter eight-queen finish provide relief.',
436:'A bent color pair precedes three consecutive queen placements.',
437:'An asymmetric boundary supports a familiar color-to-line lock.',
438:'An interior junction is excluded because every candidate in a unit touches it.',
439:'A long edge-to-interior color is narrowed through familiar reservations.',
440:'A color pair and a lock lead to a cascade of forced queens.',
441:'A corner-adjacent triple precedes a distant pair before the first queen.',
442:'A lower color pair precedes a line-to-color lock and a triple.',
443:'A left-side subset precedes a right-side all-candidate exclusion.',
444:'A right-side triple precedes another reservation near the interior.',
445:'One familiar pair and a short eight-queen finish provide relative relief.',
446:'Two separately proved reservations interact through overlapping live lines.',
447:'Bent colors participate in a pair, then a triple, then shared touching.',
448:'A central triple precedes a line-to-color lock.',
449:'Opposing edge subsets precede a middle-region single.',
450:'Two advanced reservations precede a forced queen.',
451:'A separated triple precedes a different distant color pair.',
452:'Row, column, and line-to-line reservations occur in one solve.',
453:'A three-color reservation is found among four compact edge colors.',
454:'Separated live color pockets participate in successive subsets.',
455:'A familiar subset offers a shorter expert recovery.',
456:'Exactly three grouped exclusions reveal the first queen.',
457:'An asymmetric connected boundary supports a valid advanced subset.',
458:'Mixed row, column, and touching coverage excludes a central junction.',
459:'A returning color participates in two distinct subset relationships.',
460:'A sustained expert chain combines at least four explainable techniques.',
461:'A corner clue starts the review without a named technique prompt.',
462:'A lower source region starts a chain mixing shared exclusions and reservations.',
463:'A left-side color reservation and a line-to-color lock both occur.',
464:'Right-side shared touching precedes a color pair.',
465:'An immediate queen and short eight-queen path provide recovery.',
466:'Row color locks combine with a region pair.',
467:'Bent connected shapes combine a line pair and shared-candidate coverage.',
468:'A central three-color reservation precedes outer forced queens.',
469:'Color reservations on opposing edges provide two useful clues.',
470:'Singles, color locks, and a pair form a compact review checkpoint.'}

def matches_trace(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen']
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color']
 pairs=[s for s in notes if s['technique']=='pair'];triples=[s for s in notes if s['technique']=='triple'];lines=[s for s in notes if s['technique']=='line-pair']
 shared=[s for s in notes if s['technique'] in ['touch','mixed']];near=[s for s in notes if s['technique']=='touch'];subsets=pairs+triples+lines
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 before=lambda a,b:steps.index(a)<steps.index(b)
 targets=lambda s:s.get('cells',[s['cell']])
 corners=[0,n-1,n*(n-1),n*n-1]
 corner=lambda c:min(c//n,n-1-c//n)<=1 and min(c%n,n-1-c%n)<=1
 if len(notes)>(9 if id in [435,445,455,465] else 25 if id<=440 else 45):return False
 grouped=grouped_solve(reg,n)
 if not grouped:return False
 gn=[s for s in grouped if s['action']=='X'];first=next(i for i,s in enumerate(grouped) if s['action']=='queen')
 if id<=440 and id!=435 and (len(gn)>11 or first>4):return False
 if 441<=id<=460 and id not in [445,455]:
  if not 2<=first<=12 or not 5<=len(gn)<=19:return False
 if id==431:return any(s['unit']=='column' and max(dist(a,b,n) for a in s['options'] for b in s['options'])>=5 for s in pairs+triples)
 if id==432:return {'row','column'}<={s['unit'] for s in locks}
 if id==433:return len({reg[c] for c in corners if len(cells[reg[c]])<=9})>=3 and sum(corner(q['cell']) for q in qs[:4])>=2
 if id==434:return any(any(before(s,q) and reg[s['cell']]==reg[q['cell']] for s in shared) and len(cells[reg[q['cell']]])>=8 and any(len(components(set(cells[reg[q['cell']]])-{cut},n))>1 for cut in cells[reg[q['cell']]]) for q in qs)
 if id==435:return steps[0]['action']=='queen' and len(notes)<=3
 if id==436:return any(any(elbow(cells[k],n) for k in p['regions']) and any(before(p,a) and all(s['action']=='queen' for s in steps[i:i+3]) for i,a in enumerate(steps[:-2])) for p in pairs)
 if id==437:return bool(locks) and len({len(v) for v in cells.values()})>=5
 if id==438:return any(center(c,n) and len({reg[v] for v in base.neighbors(c,n)})>=3 for s in near for c in targets(s))
 if id==439:return any(len(cells[s['region']])>=9 and any(edge(c,n) for c in cells[s['region']]) and any(center(c,n) for c in cells[s['region']]) for s in locks)
 if id==440:return bool(pairs) and bool(locks) and any(all(s['action']=='queen' for s in steps[i:i+3]) for i in range(len(steps)-2))
 if id==441:return any(any(corner(c) for c in a['options']) and before(a,b) and before(b,qs[0]) and max(dist(c,d,n) for c in b['options'] for d in b['options'])>=4 for a in triples for b in pairs)
 if id==442:return any(any(c//n>=n-2 for c in a['options']) and before(a,b) and before(b,c) for a in pairs for b in reverse for c in triples)
 if id==443:return any(any(c%n<=1 for c in a['options']) and before(a,b) and any(c%n>=n-2 for c in targets(b)) for a in subsets for b in shared)
 if id==444:return any(any(c%n>=n-2 for c in a['options']) and before(a,b) and any(center(c,n) for c in b['options']) for a in triples for b in locks+reverse+pairs)
 if id==445:return bool(pairs) and len(notes)<=9
 if id==446:return any(before(a,b) and set(a['options'])&set(b['options']) for a in locks+reverse+subsets for b in locks+reverse+subsets if a is not b)
 if id==447:return any(any(elbow(cells[k],n) for k in a['regions']) and before(a,b) and before(b,c) for a in pairs for b in triples for c in near)
 if id==448:return any(any(center(c,n) for c in a['options']) and before(a,b) for a in triples for b in reverse)
 if id==449:return any(any(c%n<=1 for c in a['options']) and any(c%n>=n-2 for c in b['options']) and before(a,q) and before(b,q) and q['unit']=='region' and center(q['cell'],n) for a in subsets for b in subsets for q in qs if a is not b)
 if id==450:return len(subsets)>=2 and any(before(a,q) and before(b,q) for a in subsets for b in subsets for q in qs if a is not b)
 if id==451:return any(max(dist(c,d,n) for c in a['options'] for d in a['options'])>=5 and before(a,b) and max(dist(c,d,n) for c in b['options'] for d in b['options'])>=5 for a in triples for b in pairs)
 if id==452:return bool(lines) and {'row','column'}<={s['unit'] for s in locks+pairs+triples}
 if id==453:return bool(triples) and sum(len(v)<=7 and any(edge(c,n) for c in v) for v in cells.values())>=4
 if id==454:return len(subsets)>=2 and any(any(len(components([c for c in s['options'] if reg[c]==k],n))>1 for k in s['regions']) for s in pairs+triples)
 if id==455:return bool(subsets) and len(notes)<=9
 if id==456:return first==3 and len({s['technique'] for s in gn})>=3 and sum(elbow(v,n) for v in cells.values())>=2
 if id==457:return bool(subsets) and len({len(v) for v in cells.values()})>=5
 if id==458:return any(center(c,n) and len({reg[v] for v in base.neighbors(c,n)})>=3 and any(v//n==c//n for v in s['options']) and any(v%n==c%n for v in s['options']) and any(max(abs(v//n-c//n),abs(v%n-c%n))<=1 for v in s['options']) for s in shared if s['technique']=='mixed' for c in targets(s))
 if id==459:return any(k in b.get('regions',[]) and a['regions']!=b.get('regions',[]) and len(cells[k])>=9 and any(edge(c,n) for c in cells[k]) and any(center(c,n) for c in cells[k]) for a in pairs+triples for k in a['regions'] for b in pairs+triples if before(a,b))
 if id==460:return bool(triples) and bool(pairs) and len(gn)>=9 and len({s['technique'] for s in notes})>=4
 if id==461:return (corner(steps[0]['cell']) or any(corner(c) for c in steps[0].get('options',[]))) and len({s['technique'] for s in notes})>=2
 if id==462:return steps[0]['action']=='X' and any(c//n>=n-2 for c in steps[0]['options']) and bool(shared) and bool(locks)
 if id==463:return any(s['unit']=='column' and s['key']<=1 for s in locks) and bool(reverse)
 if id==464:return any(any(c%n>=n-2 for c in targets(a)) and before(a,b) for a in near for b in pairs)
 if id==465:return steps[0]['action']=='queen' and len(notes)<=3
 if id==466:return any(s['unit']=='row' for s in locks) and bool(pairs)
 if id==467:return bool(lines) and bool(shared) and sum(elbow(v,n) for v in cells.values())>=2
 if id==468:return any(any(center(c,n) for c in a['options']) and any(before(a,q) and edge(q['cell'],n) for q in qs) for a in triples)
 if id==469:return any(any(c%n<=1 for c in a['options']) and any(c%n>=n-2 for c in b['options']) or any(c//n<=1 for c in a['options']) and any(c//n>=n-2 for c in b['options']) for a in locks for b in locks if a is not b)
 if id==470:return bool(pairs) and bool(locks) and len(notes)<=20
 return True

def matches(id,reg,n,steps):
 if not matches_trace(id,reg,n,steps):return False
 grouped=grouped_solve(reg,n)
 return bool(grouped) and matches_trace(id,reg,n,grouped)

def seeds_for(n):
 data=[json.loads(p.read_text()) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json')]
 result=[d for d in data if d['size']==n]
 if n!=9:return result
 for d in data:
  if d['size']!=8:continue
  for reg,sol in orientations(d['regions'],d['solution'],8):
   if sol[-1]%8>=7:continue
   out=[reg[min(r,7)*8+min(c,7)] for r in range(9) for c in range(9)];out[80]=8
   result.append(dict(id=d['id'],regions=out,solution=[c//8*9+c%8 for c in sol]+[80],size=9))
 return result

def author(id,used):
 n=expected_size(id);rng=random.Random(43147097+id*857);seeds=seeds_for(n)
 if id in [441,442,444,447,448,451,453,460,468]:seeds=[d for d in seeds if d['id']>=321]
 elif id in [452,467]:seeds=[d for d in seeds if d['id'] in [241,242,243,244,245,246,247,248,249,250,251,252,253,254,255,256,257,258,259,260,361,367,371,403]]
 elif 441<=id<=460 and id not in [445,455]:seeds=[d for d in seeds if d['id']>=301]
 for attempt in range(600000):
  if attempt and attempt%5000==0:print(f'Searching Level {id}: {attempt} partitions',flush=True)
  seed=rng.choice(seeds);reg=seed['regions'][:];original=reg[:];sol=seed['solution'][:];fixed=set(sol)
  for _ in range(rng.randint(45,150)):
   cell=rng.randrange(n*n)
   if cell in fixed:continue
   old=reg[cell];opts=[reg[c] for c in base.neighbors(cell,n) if reg[c]!=old]
   if not opts:continue
   reg[cell]=rng.choice(opts)
   if len(components([c for c,v in enumerate(reg) if v==old],n))!=1:reg[cell]=old
  if sum(a!=b for a,b in zip(original,reg))<10 or len({a for a,b in zip(original,reg) if a!=b})<3:continue
  if 441<=id<=460 and id not in [445,455] and any(reg.count(k)==1 for k in range(n)):continue
  steps=solve(reg,n)
  if not steps:continue
  if id in [441,442,444,447,448,451,453,460,468] and not any(s.get('technique')=='triple' for s in steps):continue
  if id in [452,467] and not any(s.get('technique')=='line-pair' for s in steps):continue
  for oriented,queens in orientations(reg,sol,n):
   trace=steps if oriented==reg else solve(oriented,n)
   if not trace or not matches(id,oriented,n,trace):continue
   key=base.canonical(oriented,n)
   if key in used:continue
   if sum(len({oriented[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
   used.add(key);return n,oriented,queens,trace,attempt
 raise RuntimeError(f'No candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 431–470','','Forty normal puzzles without fixed queens. Levels 431–440 finish Wide Open Kingdoms; 441–460 introduce Royal Reasoning; 461–470 begin The Grand Review. Levels 435, 441–443, 445, 450, 455, 461–463, 465, and 470 are 8×8; the others are 9×9.','','The geometric briefs are refined into connected partitions below. Every board has one solution and differs from all earlier boards under rotation, reflection, and color relabeling. Recovery Levels 435, 445, 455, and 465 have shorter paths. Normal Royal Reasoning boards require multiple grouped deductions before the first queen, with no singleton-color shortcut.','','Individual and grouped walkthroughs are independently proved from live candidates and compared with Unity hints. Every exclusion has a direct explanation; no guessing or new game rule is required.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 431<=id<=470:continue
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
 (ROOT/'Docs/Levels431-470.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,471)), 'Consecutive 470-level campaign'
 seen=set();proofs=0;group_proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<431:continue
  assert n==expected_size(id) and not d['tutorial'] and not d['givens']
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
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. No rotated/reflected/color-relabeled duplicates across 470 levels (tutorial pair excepted).'
 result+=f' {group_proofs} grouped steps independently proved from live candidates.'
 if runtime:result+=' All new individual and grouped traces match Unity runtime hints in targets, technique, source, and order.'
 (ROOT/'Docs/levels431-470-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=431);parser.add_argument('--end',type=int,default=470);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 431<=args.start<=args.end<=470:parser.error('authoring range must stay within 431–470')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Look for a clear single or familiar reservation. Build steady progress.' if id<=440 else 'Combine proven candidate relationships. Every exclusion must have a reason.' if id<=460 else 'Study the live candidates and choose a useful deduction.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
