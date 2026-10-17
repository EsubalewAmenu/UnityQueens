"""Deterministic authoring for the catalog's chains, edges, and quiet center.
Earlier boards are frozen. Each accepted partition must match its focus, have
one solution, and finish using the same deduction order as the runtime hints.
"""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_111_150 as previous
logic=previous.logic;base=previous.base;ROOT=Path(__file__).resolve().parents[2]
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
SEVEN={184,186,187,188,189}
PERMS={**logic.PERMS,7:[p for p in itertools.permutations(range(7)) if all(abs(p[i]-p[i-1])>1 for i in range(1,7))]}
FOCUS={
151:'A distant second deduction follows the opening clue.',152:'Horizontal and vertical exclusions precede the first queen.',153:'An edge single leads through a central reservation to another corner.',154:'A connected neck remains part of its color while live candidates separate.',155:'Two clear exclusions and a short singles finish.',156:'Three exclusions precede the first queen; connected elbows supply the chain.',157:'An asymmetric boundary supports a reservation followed by a queen.',158:'A line reservation leads into a shared-touch exclusion near a boundary junction.',159:'Excluding one end of a returning color leaves a distant forced queen.',160:'The finale crosses both axes and at least three colors.',
161:'An upper-left color reserves the top row.',162:'A bottom-edge shared-touch exclusion opens an interior queen.',163:'A left-edge color reserves the first column.',164:'A right-side shared-touch exclusion opens a column single.',165:'Two easy edge openings and at most one exclusion.',166:'A preparatory exclusion leads into an edge reservation and inward placement.',167:'A corner elbow narrows into a line reservation.',168:'An edge color opens before the compact central region.',169:'Unequal opposing edge colors open from the shallower shape.',170:'Both sides contribute placements before the center is completed.',171:'An edge reservation has a consequence near the opposite edge.',172:'An edge row reservation precedes an edge column reservation.',173:'Three compact corner colors offer one initial region single.',174:'An unavailable neck separates live candidates without disconnecting the region.',175:'One edge reservation, then singles.',176:'Bent edge colors interact across both axes.',177:'An edge exclusion breaks the balance before a forced placement.',178:'An edge clue precedes a queen at an interior boundary junction.',179:'A returning edge color finishes at an inward candidate.',180:'Three edge interactions precede a final central queen.',
181:'A center-adjacent color reserves a row out to the left edge.',182:'A lower-center pair excludes an upper-center candidate.',183:'A central column reservation narrows a color extending from the left edge.',184:'A right-to-center color supports a shared-touch exclusion in the middle.',185:'One central reservation, then easy outer singles.',186:'A stepped central elbow supplies a line reservation after a preparatory exclusion.',187:'Central elbows lead to an outside region single.',188:'A surrounding line reserves a compact central color before it is placed.',189:'Two edge reservations precede a forced central queen.',190:'Row reservation, color reservation, and local touching resolve the center.'}

def edge(c,n):return c//n in [0,n-1] or c%n in [0,n-1]
def center(c,n):return 1<c//n<n-2 and 1<c%n<n-2
def dist(a,b,n):return abs(a//n-b//n)+abs(a%n-b%n)
def elbow(cells,n):return len(cells)>=3 and len({c//n for c in cells})>1 and len({c%n for c in cells})>1

def matches(id,reg,n,steps):
 notes=[s for s in steps if s['action']=='X'];qs=[s for s in steps if s['action']=='queen']
 locks=[s for s in notes if s['technique']=='reservation'];reverse=[s for s in notes if s['technique']=='line-color'];touch=[s for s in notes if s['technique']=='touch']
 cells={k:[c for c,v in enumerate(reg) if v==k] for k in range(n)}
 edge_locks=[s for s in locks if any(edge(c,n) for c in s['options'])]
 detail=previous.analyze(reg,n,steps)
 # Keep normal chains modest, and deliberately shorten the recovery levels.
 if len(notes)>(1 if id in [165,175,185] else 2 if id==155 else 16):return False
 if id not in [165,168,169,170,173,179,187] and not notes:return False
 if id<=160 and id!=155 and not any(a['action']=='X' and b['action']=='queen' for a,b in zip(steps,steps[1:])):return False
 if id==151:return len(steps)>1 and dist(steps[0]['cell'],steps[1]['cell'],n)>=4
 if id==152:
  opening=steps[:steps.index(qs[0])];return len(opening)>=2 and {s['unit'] for s in opening}>={'row','column'}
 if id==153:
  return edge(qs[0]['cell'],n) and any(center(s['cell'],n) and any(edge(q['cell'],n) and min(q['cell']//n,n-1-q['cell']//n)<=1 and min(q['cell']%n,n-1-q['cell']%n)<=1 for q in steps[steps.index(s)+1:] if q['action']=='queen') for s in locks)
 if id in [154,174]:
  return any(len(parts:=previous.components(set(cells[k])-{cut},n))>=2 and sorted(map(len,parts))[-2]>=2 and cut not in s['before'] and len(previous.components(set(cells[k])&s['before'],n))>=2 for s in detail for k in range(n) for cut in cells[k])
 if id==155:return len(notes)==2 and any(a['action']=='X' and b['action']=='queen' for a,b in zip(steps,steps[1:]))
 if id==156:return all(s['action']=='X' for s in steps[:3]) and sum(elbow(c,n) and len(c)<=5 for c in cells.values())>=2
 if id==157:return any(a.get('technique')=='reservation' and b['action']=='queen' for a,b in zip(steps,steps[1:]))
 if id==158:return any(a.get('technique')=='reservation' and b.get('technique')=='touch' and len({reg[c] for c in base.neighbors(b['cell'],n)})>=3 for a,b in zip(steps,steps[1:]))
 if id==159:return any(s['action']=='queen' and s['unit']=='region' and any(edge(c,n) for c in cells[reg[s['cell']]]) and any(t['action']=='X' and reg[t['cell']]==reg[s['cell']] and dist(t['cell'],s['cell'],n)>=3 for t in steps[:i]) for i,s in enumerate(steps))
 if id==160:return {'row','column'}<={s['unit'] for s in notes} and len({reg[s['cell']] for s in notes})>=3 and len(notes)>=3
 if id==161:return any(s['unit']=='row' and s['key']==0 and reg[0]==s['region'] for s in locks)
 if id==162:return any(s['technique']=='touch' and all(c//n>=n-2 for c in s['options']) and b['action']=='queen' and not edge(b['cell'],n) for s,b in zip(steps,steps[1:]) if s['action']=='X')
 if id==163:return any(s['unit']=='column' and s['key']==0 for s in locks)
 if id==164:return any(a.get('technique')=='touch' and a['cell']%n>=n-2 and b['action']=='queen' and b['unit']=='column' for a,b in zip(steps,steps[1:]))
 if id==165:return all(s['action']=='queen' and edge(s['cell'],n) for s in steps[:2])
 if id==166:return any(steps.index(s)>0 and steps[steps.index(s)-1]['action']=='X' for s in edge_locks) and any(not edge(q['cell'],n) for q in qs)
 if id==167:return any(elbow(cells[s['region']],n) and len(cells[s['region']])<=5 and any(c in cells[s['region']] for c in [0,n-1,n*(n-1),n*n-1]) for s in locks)
 if id==168:return edge(qs[0]['cell'],n) and any(center(q['cell'],n) and 2<=len(cells[reg[q['cell']]])<=5 for q in qs[1:])
 if id==169:
  k=reg[qs[0]['cell']];mine=cells[k]
  return len(mine)<=3 and (all(c%n<=1 for c in mine) and any(3<len(v)<=7 and all(c%n>=n-2 for c in v) for v in cells.values()) or all(c%n>=n-2 for c in mine) and any(3<len(v)<=7 and all(c%n<=1 for c in v) for v in cells.values()))
 if id==170:return any(q['cell']%n==0 for q in qs[:3]) and any(q['cell']%n==n-1 for q in qs[:3]) and any(center(q['cell'],n) for q in qs[3:])
 if id==171:return any(any(min(dist(q['cell'],c,n) for c in s['options'])>=4 for q in steps[steps.index(s)+1:] if q['action']=='queen') for s in edge_locks)
 if id==172:return any(s['unit']=='row' and s['key'] in [0,n-1] and any(t['unit']=='column' and t['key'] in [0,n-1] for t in locks[locks.index(s)+1:]) for s in locks)
 if id==173:
  corners=[0,n-1,n*(n-1),n*n-1];colors={reg[c] for c in corners if len(cells[reg[c]])<=5}
  return len(colors)>=3 and sum(len(cells[k])==1 for k in colors)==1 and reg[qs[0]['cell']] in colors
 if id==175:return len(notes)==1 and bool(edge_locks)
 if id==176:return {'row','column'}<={s['unit'] for s in edge_locks} and sum(elbow(c,n) and len(c)<=5 and any(edge(v,n) for v in c) for c in cells.values())>=2
 if id==177:return any(a['action']=='X' and edge(a['cell'],n) and b['action']=='queen' for a,b in zip(steps,steps[1:]))
 if id==178:return edge(qs[0]['cell'],n) and any(not edge(q['cell'],n) and len({reg[c] for c in base.neighbors(q['cell'],n)})>=3 for q in qs[1:])
 if id==179:return any(s['action']=='queen' and s['unit']=='region' and not edge(s['cell'],n) and len(cells[reg[s['cell']]])>=7 and len({c//n for c in cells[reg[s['cell']]] if c%n==0})>=2 and max(c%n for c in cells[reg[s['cell']]])>=2 for s in steps)
 if id==180:return center(qs[-1]['cell'],n) and len([s for s in notes if edge(s['cell'],n) or any(edge(c,n) for c in s['options'])])>=3
 if id==181:return any(s['unit']=='row' and s['key'] in [1,2] and s['cell']%n==0 and any(c%n in [2,3] for c in s['options']) and len(cells[s['region']])<=5 for s in locks)
 if id==182:return any(len(s['options'])==2 and all(c//n>=n//2 and 1<c%n<n-2 for c in s['options']) and s['cell']//n<n//2 and 1<s['cell']%n<n-2 for s in notes)
 if id==183:return any(s['unit']=='column' and 1<s['key']<n-2 and any(c%n==0 for c in cells[reg[s['cell']]]) for s in locks)
 if id==184:return any(center(s['cell'],n) and s['unit']=='region' and any(c%n==n-1 for c in cells[s['key']]) and any(center(c,n) for c in cells[s['key']]) for s in touch)
 if id==185:return len(notes)==1 and any(any(center(c,n) for c in s['options']) for s in locks)
 if id==186:return any(steps.index(s)>0 and steps[steps.index(s)-1]['action']=='X' and elbow(cells[s['region']],n) and any(center(c,n) for c in cells[s['region']]) and len(cells[s['region']])<=6 for s in locks)
 if id==187:return sum(elbow(c,n) and len(c)<=6 and any(center(v,n) for v in c) for c in cells.values())>=2 and any(q['unit']=='region' and edge(q['cell'],n) for q in qs[1:])
 if id==188:return any(2<=len(cells[reg[s['cell']]])<=5 and any(center(c,n) for c in cells[reg[s['cell']]]) and reg[qs[0]['cell']]!=reg[s['cell']] for s in reverse)
 if id==189:return len({s['region'] for s in edge_locks})>=2 and any(center(q['cell'],n) and len([s for s in edge_locks if steps.index(s)<steps.index(q)])>=2 for q in qs)
 if id==190:return any(s['unit']=='row' for s in locks) and bool(reverse) and bool(touch) and any(center(q['cell'],n) for q in qs)
 return True

def author(id,used):
 n=7 if id in SEVEN else 6;rng=random.Random(15119017+id*809)
 for attempt in range(500000):
  sol=[r*n+c for r,c in enumerate(rng.choice(PERMS[n]))];reg=[-1]*(n*n);locked=set()
  for k,c in enumerate(sol):reg[c]=k
  def shape(k,cells):
   if any(reg[c]>=0 and reg[c]!=k for c in cells):return False
   for c in cells:reg[c]=k
   locked.add(k);return True
  def bar(k,axis=None,bent=False,length=2):
   axis=axis or rng.choice(['row','column']);r,c=divmod(sol[k],n)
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
  if id in [154,174]:
   choices=[k for k,c in enumerate(sol) if 0<c//n<n-1 and 0<c%n<n-1]
   if not choices:continue
   k=rng.choice(choices);r,c=divmod(sol[k],n)
   good=shape(k,[r*n+c,r*n+c-1,r*n+c+1,(r-1)*n+c-1,(r+1)*n+c+1])
   locked.add(rng.choice([k for k in range(n) if k not in locked]))
  elif id==161:
   k=0;length=sol[k]%n+1
   if not 2<=length<=4:continue
   good=shape(k,list(range(length)))
  elif id==163:
   k=next(k for k,c in enumerate(sol) if c%n==0);good=bar(k,'column')
  elif id==173:
   corners=[0,n-1,n*(n-1),n*n-1];rng.shuffle(corners)
   for i,corner in enumerate(corners[:3]):
    k=min(range(n),key=lambda k:dist(sol[k],corner,n))
    if k in locked:good=False;break
    r,c=divmod(corner,n);rr,cc=divmod(sol[k],n)
    if abs(r-rr)>1 or abs(c-cc)>1:good=False;break
    if i==0:
     if corner!=sol[k]:good=False;break
     locked.add(k)
    else:
     cells=[r*n+c,r*n+cc,rr*n+cc];cells=list(dict.fromkeys(cells))
     if len(cells)<2:good=False;break
     good=shape(k,cells)
     if not good:break
  elif id==184:
   # A returning right-hand color: long enough to reach the center, with its
   # live two-square tip exposed only after a preparatory edge placement.
   k=rng.randrange(1,n-1);r,c=divmod(sol[k],n)
   if c<n//2:continue
   cells=[r*n+cc for cc in range(c,n)]
   cells += [(r+1)*n+n-1] if r+1<n else []
   good=shape(k,cells)
  else:
   singleton_ids={151,153,155,157,159,165,168,169,170,175,177,178,179,180,185,187,188}
   if id in singleton_ids or rng.random()<.25:
    choices=list(range(n))
    if id in [153,165,168,170,178]:choices=[k for k,c in enumerate(sol) if edge(c,n)]
    if id==169:choices=[k for k,c in enumerate(sol) if c%n in [0,n-1]]
    if id in [185,188]:choices=[k for k,c in enumerate(sol) if not center(c,n)]
    locked.add(rng.choice(choices))
   if id in [165,170]:
    choices=[k for k in range(n) if k not in locked and edge(sol[k],n)]
    locked.add(rng.choice(choices))
   count=2 if id in [156,167,169,172,176,187,189] else 1
   for k in rng.sample([k for k in range(n) if k not in locked],count):
    axis='row' if id in [181] else 'column' if id in [183] else None
    good=bar(k,axis,bent=id in [156,158,166,167,174,176,179,186,187,189],length=2)
    if not good:break
  if not good:continue
  while -1 in reg:
   moves=[(j,v) for i,v in enumerate(reg) if v>=0 and v not in locked for j in base.neighbors(i,n) if reg[j]<0]
   if not moves:break
   j,v=rng.choice(moves);reg[j]=v
  if -1 in reg:continue
  # Trace before enumeration: a sound complete trace already fixes all queens;
  # an independent exhaustive count still guards each accepted authoring result.
  steps=logic.solve(reg,n)
  if not steps or not matches(id,reg,n,steps):continue
  key=base.canonical(reg,n)
  if key in used:continue
  if sum(len({reg[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
  used.add(key);return n,reg,sol,steps,attempt
 raise RuntimeError(f'No authoring candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 151–190','','Forty normal puzzles with no fixed queens or required tutorial actions. Levels 151–160 finish Small Chain Reactions; 161–180 explore Along the Edges; 181–190 begin The Quiet Center. Levels 184 and 186–189 are 7×7; all others are 6×6. Recovery levels 155, 165, 175, and 185 have shorter deduction traces.','','The catalog supplies titles, dimensions, and reasoning goals. The verified connected partitions below refine its geometric briefs. Every board is unique under color relabeling, rotation, and reflection, and every trace follows runtime hint priority without consulting the answer.','', 'For Level 181, the center-adjacent row reaches the left edge near the corner; sharing a row cannot reach a literal corner on a different row. Shape words describe connected regions, while deductions use only live candidates.','']
 for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(p.read_text());id=d['id']
  if not 151<=id<=190:continue
  n=d['size'];reg=d['regions'];pos=lambda c:f'R{c//n+1}C{c%n+1}'
  lines += [f"## Level {id} — {d['title']}",'',f'{n}×{n} · {n} queens · normal gameplay.','', '**Verified focus:** '+FOCUS[id],'','```text',*[' '.join(chr(65+reg[r*n+c]) for c in range(n)) for r in range(n)],'```','','**Solution:** '+', '.join(map(pos,d['solution']))+'.','','**Deduction trace:**']
  for s in logic.solve(reg,n):
   unit=f"{s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1}"
   if s['action']=='queen':why='only candidate in '+unit
   elif s['technique']=='reservation':why=f"region {chr(65+s['region'])} reserves {unit}"
   elif s['technique']=='line-color':why=f"{unit} reserves region {chr(65+s['region'])}"
   elif s['technique']=='touch':why=f"every candidate in {unit} touches this square"
   else:why=f"every candidate in {unit} conflicts here ({', '.join(s['reasons'])})"
   lines.append(f"- {s['action']} at {pos(s['cell'])}: {why}.")
  lines.append('')
 (ROOT/'Docs/Levels151-190.md').write_text('\n'.join(lines))

def verify(runtime=False):
 """Enumerate independently, prove deductions from candidates, and compare Unity."""
 levels=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json'))]
 assert [d['id'] for d in levels]==list(range(1,191)), 'Consecutive 190-level campaign'
 seen=set();proofs=0
 for d in levels:
  id=d['id'];n=d['size'];reg=d['regions'];key=base.canonical(reg,n)
  if id>=11:assert key not in seen, f'Recycled layout: {id}'
  seen.add(key)
  if id<151:continue
  assert n==(7 if id in SEVEN else 6) and not d['tutorial'] and not d['givens']
  assert len(reg)==n*n and set(reg)==set(range(n))
  for k in range(n):assert len(previous.components([c for c,v in enumerate(reg) if v==k],n))==1
  solutions=[]
  for p in itertools.permutations(range(n)):
   if any(abs(p[r]-p[r-1])<=1 for r in range(1,n)):continue
   cells=[r*n+c for r,c in enumerate(p)]
   if len({reg[c] for c in cells})==n:solutions.append(cells)
  assert solutions==[d['solution']], f'Independent solution enumeration: {id}'
  steps=logic.solve(reg,n);assert steps and matches(id,reg,n,steps), f'Catalog focus: {id}'
  available=set(range(n*n));queens=[]
  def conflicts(a,b):return a//n==b//n or a%n==b%n or reg[a]==reg[b] or max(abs(a//n-b//n),abs(a%n-b%n))<=1
  for step in steps:
   c=step['cell'];assert c in available
   if step['action']=='queen':
    unit=[v for v in available if (v//n==step['key'] if step['unit']=='row' else v%n==step['key'] if step['unit']=='column' else reg[v]==step['key'])]
    assert unit==[c], f'Unproved single: {id}'
    queens.append(c);available={v for v in available if not conflicts(c,v)}
   else:
    if step['technique']=='reservation':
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
    elif step['technique']=='reservation':assert f"This {step['unit']} belongs to region {chr(65+step['region'])}" in hint
    else:
     assert hint.startswith('Every possible queen in '+unit+' ')
     assert ('This color belongs' in hint if step['technique']=='line-color' else ' touches ' in hint if step['technique']=='touch' else ' conflicts ' in hint)
 result=f'PASS: all 40 new boards independently enumerated; one solution each, connected regions, correct dimensions, empty normal starts, and verified catalog focuses. {proofs} deductions proved from live candidates. No rotated/reflected/color-relabeled duplicates across 190 levels (tutorial pair excepted).'
 if runtime:result+=' All new deduction traces match Unity runtime hints in target, technique, source, and order.'
 (ROOT/'Docs/levels151-190-authoring-validation.txt').write_text(result+'\n');print(result)

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=151);parser.add_argument('--end',type=int,default=190);parser.add_argument('--verify',action='store_true');parser.add_argument('--runtime',action='store_true');args=parser.parse_args()
 if args.verify:verify(args.runtime);return
 if not 151<=args.start<=args.end<=190:parser.error('authoring range must stay within 151–190')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Follow each deduction to the next useful row, column, or color.' if id<=160 else 'Edge colors constrain their inward neighbors. The same rules apply everywhere.' if id<=180 else 'Look for the useful central candidates among the surrounding boundaries.'
  p=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';p.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=p.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions',flush=True)
if __name__=='__main__':main()
