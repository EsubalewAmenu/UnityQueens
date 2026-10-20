"""Author and verify campaign Levels 391–430, including the first nine-queen boards."""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_351_390 as previous
ROOT=Path(__file__).resolve().parents[2];DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
base=previous.base;solve=previous.solve;grouped_solve=previous.grouped_solve
components=previous.components;orientations=previous.orientations
edge=previous.edge;center=previous.center;dist=previous.dist;elbow=previous.elbow
verify_groups=previous.verify_groups
SEVEN={401,402,403,405,410,415};NINE={424,426,427,428,429}
PERMS={**previous.PERMS,9:[p for p in itertools.permutations(range(9)) if all(abs(p[r]-p[r-1])>1 for r in range(1,9))]}
def expected_size(id):return 7 if id in SEVEN else 9 if id in NINE else 8
FOCUS={
391:'A subset links distant candidate pockets through shared lines.',
392:'Successive useful deductions switch between row and column axes.',
393:'A corner queen leads through an interior deduction to another corner.',
394:'A connected neck region becomes forced late in the solve.',
395:'An immediate queen and three early forced placements offer relief.',
396:'At least five grouped exclusions precede the second queen.',
397:'An asymmetric connected boundary starts a non-circular chain.',
398:'An interior junction supports a deduction in a sustained chain.',
399:'A long returning color links an edge deduction to an interior placement.',
400:'Pairs, color locks, and singles form a sustained chapter finale.',
401:'A corner-adjacent color pair excludes an interior candidate.',
402:'A lower three-color reservation clears an upper candidate.',
403:'A left-side shared exclusion precedes a line-to-line pair.',
404:'A right-side color pair precedes a forced queen.',
405:'An immediate queen starts a short seven-queen recovery.',
406:'Two color-to-line reservations form a compact chain.',
407:'A bent color pair precedes a local touching exclusion.',
408:'A central candidate set participates in a three-color line reservation.',
409:'A subset joins live candidates on opposing sides.',
410:'A seven-queen board uses a pair or triple before its singles finish.',
411:'Separated color candidates reserve lines and exclude a middle-band target.',
412:'Both row and column reservations appear on a compact board.',
413:'Three compact corner colors accompany a useful subset deduction.',
414:'A connected region has separated live candidate pockets in a subset.',
415:'A familiar color pair and short seven-queen finish offer relief.',
416:'A triple precedes a color pair near the center.',
417:'An asymmetric boundary prepares a later subset deduction.',
418:'All candidates in a live unit exclude a target at an interior junction.',
419:'A returning color connects two reservations across the board.',
420:'Compact connected shapes combine at least three established techniques.',
421:'An immediate upper-left region single offers a comfortable entry.',
422:'A bottom-edge color lock precedes upper forced queens.',
423:'A left-column reservation leads into broad-region singles.',
424:'A right-side color lock opens the first nine-queen board.',
425:'An immediate upper queen starts a short recovery.',
426:'A preparatory exclusion leads to two familiar line reservations.',
427:'A bent color is confined to a line after an earlier exclusion.',
428:'An early central region single precedes outer forced queens.',
429:'Color locks on opposing edges open the nine-queen middle.',
430:'A color pair precedes a generous finish of forced placements.'}

def matches_trace(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen']
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color']
 pairs=[s for s in notes if s['technique']=='pair'];triples=[s for s in notes if s['technique']=='triple'];lines=[s for s in notes if s['technique']=='line-pair']
 shared=[s for s in notes if s['technique'] in ['touch','mixed']];subsets=pairs+triples+lines
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 before=lambda a,b:steps.index(a)<steps.index(b)
 corners=[0,n-1,n*(n-1),n*n-1]
 corner=lambda c:min(c//n,n-1-c//n)<=1 and min(c%n,n-1-c%n)<=1
 targets=lambda s:s.get('cells',[s['cell']])
 if len(notes)>(9 if id in [395,405,415,425] else 20 if id>=421 else 35):return False
 if 391<=id<=400 and id!=395:
  grouped=grouped_solve(reg,n)
  if not grouped:return False
  gn=[s for s in grouped if s['action']=='X']
  if not 6<=len(gn)<=15 or len({s['technique'] for s in gn})<3:return False
  if next(i for i,s in enumerate(grouped) if s['action']=='queen')>7:return False
 if id==391:return any(max(dist(a,b,n) for a in s['options'] for b in s['options'])>=5 for s in subsets)
 if id==392:return sum(a['unit']!=b['unit'] and a['unit']!='region' and b['unit']!='region' for a,b in zip(notes,notes[1:]))>=2
 if id==393:return corner(qs[0]['cell']) and any(center(c,n) for s in notes for c in targets(s)) and any(corner(q['cell']) and dist(qs[0]['cell'],q['cell'],n)>=n-1 for q in qs[1:])
 if id==394:return any(q in qs[-3:] and any(len(components(set(cells[reg[q['cell']]])-{cut},n))>1 for cut in cells[reg[q['cell']]]) for q in qs)
 if id==395:return steps[0]['action']=='queen' and all(s['action']=='queen' for s in steps[:3]) and len(notes)<=5
 if id==396:return sum(s['action']=='X' for s in steps[:steps.index(qs[1])])>=5 and sum(elbow(v,n) for v in cells.values())>=2
 if id==397:return bool(notes) and len({len(v) for v in cells.values()})>=5 and bool(subsets)
 if id==398:return any(center(c,n) and len({reg[v] for v in base.neighbors(c,n)})>=3 for s in notes for c in targets(s))
 if id==399:return any(len(cells[reg[q['cell']]])>=8 and center(q['cell'],n) and any(before(s,q) and reg[s['cell']]==reg[q['cell']] and edge(s['cell'],n) for s in notes) for q in qs)
 if id==400:return bool(pairs) and bool(locks) and len({s['technique'] for s in notes})>=4
 if id==401:return any(any(corner(c) for c in s['options']) and any(center(c,n) for c in targets(s)) for s in pairs)
 if id==402:return any(any(c//n>=n-2 for c in s['options']) and any(c//n<n//2 for c in targets(s)) for s in triples)
 if id==403:return any(any(c%n<=1 for c in targets(a)) and before(a,b) for a in shared for b in lines)
 if id==404:return any(any(c%n>=n-2 for c in a['options']) and any(before(a,q) for q in qs) for a in pairs)
 if id==405:return steps[0]['action']=='queen' and len(notes)<=3
 if id==406:return len(locks)>=2
 if id==407:return any(any(elbow(cells[k],n) for k in a['regions']) and before(a,b) for a in pairs for b in shared if b['technique']=='touch')
 if id==408:return any(any(center(c,n) for c in s['options']) for s in triples)
 if id==409:return any(any(c%n<=1 for c in s['options']) and any(c%n>=n-2 for c in s['options']) or any(c//n<=1 for c in s['options']) and any(c//n>=n-2 for c in s['options']) for s in subsets)
 if id==410:return bool(pairs+triples)
 if id==411:return any(max(dist(a,b,n) for a in s['options'] for b in s['options'])>=5 and any(center(c,n) for c in targets(s)) for s in pairs)
 if id==412:return {'row','column'}<={s['unit'] for s in locks+subsets}
 if id==413:return len({reg[c] for c in corners if len(cells[reg[c]])<=9})>=3 and bool(subsets)
 if id==414:return any(any(len(components([c for c in s['options'] if reg[c]==k],n))>1 for k in s['regions']) for s in pairs+triples)
 if id==415:return bool(pairs) and len(notes)<=9
 if id==416:return any(before(a,b) and any(center(c,n) for c in b['options']) for a in triples for b in pairs)
 if id==417:return any(before(a,b) for a in notes for b in subsets if a is not b)
 if id==418:return any(center(c,n) and len({reg[v] for v in base.neighbors(c,n)})>=3 for s in shared for c in targets(s))
 if id==419:return len(locks)>=2 and any(len(cells[s['region']])>=8 and any(edge(c,n) for c in cells[s['region']]) and any(center(c,n) for c in cells[s['region']]) for s in locks)
 if id==420:return bool(subsets) and len({s['technique'] for s in notes})>=3
 if id==421:return steps[0]['action']=='queen' and qs[0]['unit']=='region' and qs[0]['cell']//n<=1 and qs[0]['cell']%n<=1
 if id==422:return any(any(c//n>=n-2 for c in a['options']) and any(before(a,q) and q['cell']//n<n//2 for q in qs) for a in locks)
 if id==423:return any(s['unit']=='column' and s['key']<=1 for s in locks)
 if id==424:return any(any(c%n>=n-2 for c in s['options']) for s in locks)
 if id==425:return steps[0]['action']=='queen' and qs[0]['cell']//n<n//2 and len(notes)<=3
 if id==426:return len(locks)>=2 and any(before(a,b) for a in notes for b in locks if a is not b)
 if id==427:return any(elbow(cells[b['region']],n) and any(before(a,b) for a in notes if a is not b) for b in locks)
 if id==428:return qs[0]['unit']=='region' and center(qs[0]['cell'],n) and steps.index(qs[0])<=2 and any(edge(q['cell'],n) for q in qs[1:])
 if id==429:return any(any(c%n<=1 for c in a['options']) and any(c%n>=n-2 for c in b['options']) or any(c//n<=1 for c in a['options']) and any(c//n>=n-2 for c in b['options']) for a in locks for b in locks if a is not b)
 if id==430:return bool(pairs) and len(notes)<=15
 return True

def matches(id,reg,n,steps):
 if not matches_trace(id,reg,n,steps):return False
 grouped=grouped_solve(reg,n)
 return bool(grouped) and matches_trace(id,reg,n,grouped)

def seeds_for(n):
 data=[json.loads(p.read_text()) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json')]
 if n!=9:return [d for d in data if d['size']==n]
 result=[]
 for d in data:
  if d['size']!=8:continue
  for reg,sol in orientations(d['regions'],d['solution'],8):
   if sol[-1]%8>=7:continue
   out=[reg[min(r,7)*8+min(c,7)] for r in range(9) for c in range(9)];out[80]=8
   result.append(dict(id=d['id'],regions=out,solution=[c//8*9+c%8 for c in sol]+[80],size=9))
 return result

def author(id,used):
 n=expected_size(id);rng=random.Random(39143073+id*857);seeds=seeds_for(n)
 if id in [402,408,416]:seeds=[d for d in seeds if d['id']>=321]
 elif id==403:seeds=[d for d in seeds if 241<=d['id']<=260]
 elif id<=400 and id!=395:seeds=[d for d in seeds if d['id']>=301]
 for attempt in range(500000):
  if attempt and attempt%5000==0:print(f'Searching Level {id}: {attempt} partitions',flush=True)
  seed=rng.choice(seeds);reg=seed['regions'][:];original=reg[:];sol=seed['solution'][:];fixed=set(sol)
  for _ in range(rng.randint(40,115)):
   cell=rng.randrange(n*n)
   if cell in fixed:continue
   old=reg[cell];opts=[reg[c] for c in base.neighbors(cell,n) if reg[c]!=old]
   if not opts:continue
   reg[cell]=rng.choice(opts)
   if len(components([c for c,v in enumerate(reg) if v==old],n))!=1:reg[cell]=old
  if sum(a!=b for a,b in zip(original,reg))<10 or len({a for a,b in zip(original,reg) if a!=b})<3:continue
  steps=solve(reg,n)
  if not steps:continue
  if id in [402,408,416] and not any(s.get('technique')=='triple' for s in steps):continue
  if id==403 and not any(s.get('technique')=='line-pair' for s in steps):continue
  for oriented,queens in orientations(reg,sol,n):
   trace=steps if oriented==reg else solve(oriented,n)
   if not trace or not matches(id,oriented,n,trace):continue
   key=base.canonical(oriented,n)
   if key in used:continue
   if sum(len({oriented[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
   used.add(key);return n,oriented,queens,trace,attempt
 raise RuntimeError(f'No candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 391–430','','Forty normal puzzles without fixed queens. Levels 391–400 finish Long, Fair Chains; 401–420 explore Small Board, Big Logic; 421–430 begin Wide Open Kingdoms. Levels 401–403, 405, 410, and 415 are 7×7; Levels 424 and 426–429 introduce 9×9; the rest are 8×8.','','The geometric briefs are refined into connected partitions below. Every board has one solution and differs from every earlier board under rotation, reflection, and color relabeling. Recovery Levels 395, 405, 415, and 425 offer shorter paths. Larger boards give early progress through familiar deductions.','','Individual and grouped walkthroughs are independently proved from live candidates and compared against Unity runtime hints. No guessing or new game rule is required.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 391<=id<=430:continue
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
 (ROOT/'Docs/Levels391-430.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,431)), 'Consecutive 430-level campaign'
 seen=set();proofs=0;group_proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<391:continue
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
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. No rotated/reflected/color-relabeled duplicates across 430 levels (tutorial pair excepted).'
 result+=f' {group_proofs} grouped steps independently proved from live candidates.'
 if runtime:result+=' All new individual and grouped traces match Unity runtime hints in targets, technique, source, and order.'
 (ROOT/'Docs/levels391-430-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=391);parser.add_argument('--end',type=int,default=430);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 391<=args.start<=args.end<=430:parser.error('authoring range must stay within 391–430')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Follow one justified deduction at a time. Each reservation opens the next.' if id<=400 else 'Compact shapes can share powerful candidate relationships. Count the live lines.' if id<=420 else 'Look for a clear single or a familiar line reservation. Build steady progress.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
