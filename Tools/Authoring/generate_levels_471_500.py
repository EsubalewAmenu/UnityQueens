"""Author and independently verify the final campaign Levels 471–500."""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_431_470 as previous
ROOT=Path(__file__).resolve().parents[2];DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
base=previous.base;solve=previous.solve;grouped_solve=previous.grouped_solve
components=previous.components;orientations=previous.orientations
edge=previous.edge;center=previous.center;dist=previous.dist;elbow=previous.elbow
verify_groups=previous.verify_groups;PERMS=previous.PERMS;seeds_for=previous.seeds_for
EIGHT={475,481,482,483,485,490,495}
def expected_size(id):return 8 if id in EIGHT else 9
FOCUS={
471:'A distant color subset reserves shared lines before a forced queen.',
472:'Both row and column subset reservations appear without a named-technique prompt.',
473:'Three compact corner colors accompany a useful pair or triple.',
474:'Separated live pockets in a connected neck region participate in a subset.',
475:'An immediate single and a short eight-queen finish provide relief.',
476:'A triple precedes a pair, then a color lock, then shared touching.',
477:'An asymmetric boundary supplies a preparatory exclusion before a subset.',
478:'A familiar all-candidate proof resolves an interior multi-region junction.',
479:'An interior deduction precedes a queen in the region supplying the opening clue.',
480:'A review checkpoint combines color locks, pairs, triples, and shared exclusions.',
481:'An upper-left color reservation starts an accessible final-chapter chain.',
482:'A lower triple precedes an upper color pair and a forced queen.',
483:'A left-edge reservation precedes an interior shared-candidate exclusion.',
484:'A right-side reservation precedes a distant row triple.',
485:'An immediate upper single offers a short, clean recovery.',
486:'A color pair precedes a triple and then a forced queen.',
487:'Bent colors support two different reservation types in sequence.',
488:'A central clue sends deductions outward before a later central queen.',
489:'Opposing edge subsets precede a middle-region queen.',
490:'An expert checkpoint gives early progress through three familiar techniques.',
491:'A distant triple precedes a pair and then a local touching deduction.',
492:'A sustained chain switches row and column axes and revisits a color.',
493:'Three compact corner colors interact with a central subset.',
494:'The final queen belongs to a connected neck region whose live pockets were separated earlier.',
495:'An immediate queen and a calm eight-queen finish precede the last five levels.',
496:'A sustained opening of known deductions leads to a cascade of queens.',
497:'A preparatory exclusion reveals a valid three-color reservation on an asymmetric board.',
498:'The last shared-candidate deduction resolves an interior boundary junction.',
499:'An edge reservation leads through an interior subset back to its original color.',
500:'Multiple justified opening groups lead through row, column, and region reasoning to four final forced crowns.'}

def matches_trace(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen']
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color']
 pairs=[s for s in notes if s['technique']=='pair'];triples=[s for s in notes if s['technique']=='triple'];lines=[s for s in notes if s['technique']=='line-pair']
 shared=[s for s in notes if s['technique'] in ['touch','mixed']];near=[s for s in notes if s['technique']=='touch'];subsets=pairs+triples+lines
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 before=lambda a,b:steps.index(a)<steps.index(b)
 targets=lambda s:s.get('cells',[s['cell']])
 corners=[0,n-1,n*(n-1),n*n-1]
 grouped=grouped_solve(reg,n)
 if not grouped:return False
 gn=[s for s in grouped if s['action']=='X'];first=next(i for i,s in enumerate(grouped) if s['action']=='queen')
 recovery=id in [475,485,495]
 if len(notes)>(6 if recovery else 45):return False
 if not recovery and (not 1<=first<=12 or not 5<=len(gn)<=18):return False
 if recovery:return steps[0]['action']=='queen' and len(notes)<=3 and (id!=485 or qs[0]['cell']//n<n//2)
 if id==471:return any(max(dist(a,b,n) for a in s['options'] for b in s['options'])>=5 for s in subsets)
 if id==472:return {'row','column'}<={s['unit'] for s in subsets}
 if id==473:return len({reg[c] for c in corners if len(cells[reg[c]])<=9})>=3 and bool(pairs+triples)
 if id==474:return any(any(len(components([c for c in s['options'] if reg[c]==k],n))>1 and any(len(components(set(cells[k])-{cut},n))>1 for cut in cells[k]) for k in s['regions']) for s in pairs+triples)
 if id==476:return any(before(a,b) and before(b,c) and before(c,d) for a in triples for b in pairs for c in locks for d in near)
 if id==477:return len({len(v) for v in cells.values()})>=6 and any(before(a,b) for a in notes for b in subsets if a is not b)
 if id==478:return any(center(c,n) and len({reg[v] for v in base.neighbors(c,n)})>=3 for s in shared for c in targets(s))
 if id==479:
  opening=notes[0]
  if opening['technique']=='reservation':color=opening['region']
  elif opening['unit']=='region':color=opening['key']
  else:return False
  return any(any(center(c,n) for c in targets(a)) and before(a,q) and reg[q['cell']]==color for a in notes[1:] for q in qs)
 if id==480:return bool(pairs) and bool(triples) and bool(locks) and bool(shared) and len({s['technique'] for s in notes})>=5
 if id==481:return notes[0]['technique']=='reservation' and any(c//n<=1 and c%n<=1 for c in notes[0]['options']) and first<=6
 if id==482:return any(any(c//n>=n-2 for c in a['options']) and before(a,b) and any(c//n<=1 for c in b['options']) and any(before(b,q) for q in qs) for a in triples for b in pairs) and first<=8
 if id==483:return any(any(c%n<=1 for c in a['options']) and before(a,b) and any(center(c,n) for c in targets(b)) for a in locks+reverse for b in shared) and first<=7
 if id==484:return any(any(c%n>=n-2 for c in a['options']) and before(a,b) and b['unit']=='row' and max(dist(c,d,n) for c in a['options'] for d in b['options'])>=5 for a in locks for b in triples)
 if id==486:return any(before(a,b) and any(before(b,q) for q in qs) for a in pairs for b in triples)
 if id==487:return any(a['technique']!=b['technique'] and before(a,b) and any(elbow(cells[k],n) for k in a.get('regions',[a.get('region',reg[a['cell']])])) for a in locks+reverse+subsets for b in locks+reverse+subsets)
 if id==488:return any(any(center(c,n) for c in a['options']) and before(a,b) and before(b,q) and any(edge(c,n) for c in targets(b)) and center(q['cell'],n) for a in notes for b in notes for q in qs if a is not b)
 if id==489:return any(any(c%n<=1 for c in a['options']) and any(c%n>=n-2 for c in b['options']) and before(a,q) and before(b,q) and q['unit']=='region' and center(q['cell'],n) for a in subsets for b in subsets for q in qs if a is not b)
 if id==490:return first<=6 and bool(subsets) and len({s['technique'] for s in notes})>=3
 if id==491:return any(max(dist(c,d,n) for c in a['options'] for d in a['options'])>=5 and before(a,b) and before(b,c) for a in triples for b in pairs for c in near)
 if id==492:return sum(a['unit']!=b['unit'] and a['unit']!='region' and b['unit']!='region' for a,b in zip(notes,notes[1:]))>=2 and any(reg[a['cell']]==reg[b['cell']] and before(a,b) for a in notes for b in notes if a is not b) and len(gn)>=9
 if id==493:return len({reg[c] for c in corners if len(cells[reg[c]])<=10})>=3 and any(any(center(c,n) for c in s['options']) for s in subsets)
 if id==494:
  color=reg[qs[-1]['cell']];mine=cells[color]
  return any(len(parts:=components(set(mine)-{cut},n))>=2 and sorted(map(len,parts))[-2]>=2 for cut in mine) and any(len(components([c for c in s['options'] if reg[c]==color],n))>1 for s in notes if any(reg[c]==color for c in s['options']))
 if id==496:return 5<=first<=10 and any(all(s['action']=='queen' for s in steps[i:i+3]) for i in range(steps.index(qs[0]),len(steps)-2)) and len({s['technique'] for s in notes})>=4
 if id==497:return bool(triples) and len({len(v) for v in cells.values()})>=6 and any(before(a,b) for a in notes for b in triples if a is not b)
 if id==498:return bool(shared) and any(center(c,n) and len({reg[v] for v in base.neighbors(c,n)})>=3 for c in targets(shared[-1]))
 if id==499:return any(any(edge(c,n) for c in a['options']) and before(a,b) and any(center(c,n) for c in b['options']) and before(b,q) and reg[q['cell']]==a['region'] for a in locks for b in subsets for q in qs)
 if id==500:return 4<=first<=9 and len(gn)<=16 and len({s['technique'] for s in notes})>=4 and {'row','column','region'}<={s['unit'] for s in notes} and bool(pairs) and bool(triples) and bool(locks) and all(s['action']=='queen' for s in steps[-4:])
 return True

def matches(id,reg,n,steps):
 if not matches_trace(id,reg,n,steps):return False
 grouped=grouped_solve(reg,n)
 return bool(grouped) and matches_trace(id,reg,n,grouped)

def author(id,used):
 n=expected_size(id);rng=random.Random(471500113+id*857);seeds=seeds_for(n)
 if id in [476,480,482,484,486,491,497,500]:seeds=[d for d in seeds if d['id']>=321]
 for attempt in range(700000):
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
  if id not in [475,485,495] and any(reg.count(k)==1 for k in range(n)):continue
  steps=solve(reg,n)
  if not steps:continue
  if id in [476,480,482,484,486,491,497,500] and not any(s.get('technique')=='triple' for s in steps):continue
  for oriented,queens in orientations(reg,sol,n):
   trace=steps if oriented==reg else solve(oriented,n)
   if not trace or not matches(id,oriented,n,trace):continue
   key=base.canonical(oriented,n)
   if key in used:continue
   if sum(len({oriented[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
   used.add(key);return n,oriented,queens,trace,attempt
 raise RuntimeError(f'No candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 471–500','','The final thirty normal campaign puzzles. Levels 471–480 finish The Grand Review; Levels 481–500 form The Final Kingdom. Levels 475, 481–483, 485, 490, and 495 are 8×8; the others are 9×9. Only Levels 1–2 remain tutorials.','','Geometric briefs are refined into the connected partitions below. Every board has one solution and differs from all earlier layouts under rotation, reflection, and color relabeling. Normal boards start with an explainable exclusion and have no singleton-color shortcuts. Recovery Levels 475, 485, and 495 provide immediate queens and shorter finishes.','','Level 500 combines multiple opening deductions with familiar row, column, and region reasoning, then ends with four forced crowns. No new rule or guessing is required. Individual and grouped walkthroughs are independently proved from live candidates and checked against Unity runtime hints.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 471<=id<=500:continue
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
 (ROOT/'Docs/Levels471-500.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,501)), 'Consecutive 500-level campaign'
 seen=set();proofs=0;group_proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<471:continue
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
 result=f'PASS: all 30 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. No rotated/reflected/color-relabeled duplicates across 500 levels (tutorial pair excepted).'
 result+=f' {group_proofs} grouped steps independently proved from live candidates.'
 if runtime:result+=' All new individual and grouped traces match Unity runtime hints in targets, technique, source, and order.'
 (ROOT/'Docs/levels471-500-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=471);parser.add_argument('--end',type=int,default=500);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 471<=args.start<=args.end<=500:parser.error('authoring range must stay within 471–500')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Study the live candidates and choose a useful deduction.' if id<481 else 'Bring together the patterns you know. One justified deduction opens the next.' if id<500 else 'Your final kingdom. Follow the live candidates, then place the last nine crowns.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions, {sum(s.get("technique")=="pair" for s in steps)} pairs',flush=True)
if __name__=='__main__':main()
