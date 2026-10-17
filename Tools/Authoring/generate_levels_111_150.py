"""Author the catalog's region-completion and short-chain chapters.
Frozen earlier assets are never modified. --start allows deterministic resumption.
"""
import argparse,itertools,json,random,re,sys,uuid
from pathlib import Path
sys.dont_write_bytecode=True
import generate_levels_71_110 as logic
base=logic.base;ROOT=Path(__file__).resolve().parents[2]
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
PERMS=logic.PERMS

def components(cells,n):
 left=set(cells);parts=[]
 while left:
  part={next(iter(left))};queue=list(part)
  while queue:
   for j in base.neighbors(queue.pop(),n):
    if j in left and j not in part:part.add(j);queue.append(j)
  left-=part;parts.append(part)
 return parts

def analyze(reg,n,steps):
 available=set(range(n*n));placed=[];result=[]
 for step in steps:
  s=dict(step);s['before']=set(available);s['placed']=tuple(placed);cell=s['cell'];color=reg[cell]
  s['region_single']=sum(reg[c]==color for c in available)==1
  result.append(s)
  if s['action']=='X':available.remove(cell)
  else:
   placed.append(cell)
   available={c for c in available if not (c//n==cell//n or c%n==cell%n or reg[c]==color or logic.touch(c,cell,n))}
 return result

def author(id,used):
 n=5 if id==115 else 6;rng=random.Random(11115017+id*801)
 for attempt in range(450000):
  sol=[r*n+c for r,c in enumerate(rng.choice(PERMS[n]))];reg=[-1]*(n*n);locked=set()
  for k,c in enumerate(sol):reg[c]=k
  def shape(k,cells):
   if any(reg[c]>=0 and reg[c]!=k for c in cells):return False
   for c in cells:reg[c]=k
   locked.add(k);return True
  def bar(k,axis,length=2,elbow=False):
   r,c=divmod(sol[k],n)
   patterns=[[r*n+cc for cc in range(start,start+length)] for start in range(n-length+1) if start<=c<start+length] if axis=='row' else [[rr*n+c for rr in range(start,start+length)] for start in range(n-length+1) if start<=r<start+length]
   patterns=[p for p in patterns if all(reg[c]<0 or reg[c]==k for c in p)]
   if not patterns:return False
   cells=rng.choice(patterns)
   if elbow:
    opts=[j for c in cells for j in base.neighbors(c,n) if reg[j]<0 and j not in cells and (j//n!=r if axis=='row' else j%n!=c%n)]
    if not opts:return False
    cells.append(rng.choice(opts))
   return shape(k,cells)
  good=True
  if id<=120:
   if id==115 and rng.random()<.85:locked.add(rng.randrange(n))
   else:
    k=rng.randrange(n);axis=rng.choice(['row','column'])
    cells=[k*n+c for c in range(n)] if axis=='row' else [r*n+sol[k]%n for r in range(n)]
    if axis=='column':
     col=sol[k]%n;cells=[r*n+col for r in range(n)]
    arm=[];head=rng.choice(cells)
    for _ in range(rng.randint(3,4) if id in [111,114] else rng.randint(1,3)):
     opts=[c for c in base.neighbors(head,n) if c not in cells and c not in arm and reg[c]<0]
     if not opts:break
     head=rng.choice(opts);arm.append(head)
    if not arm or not shape(k,cells+arm):continue
    if id==112:
     other=rng.choice([j for j in range(n) if j not in locked]);good=bar(other,'column')
   if id in [116,117] and good and rng.random()<.6:
    other=rng.choice([j for j in range(n) if j not in locked]);good=bar(other,rng.choice(['row','column']),elbow=True)
  elif id==125:
   choices=[k for k,c in enumerate(sol[:-1]) if c%n>=n-2 and sol[k+1]%n<=1]
   if not choices:continue
   k=rng.choice(choices);r=k;true=sol[k+1];col=true%n
   good=shape(k,[r*n+n-2,r*n+n-1]) and shape(k+1,[r*n,r*n+1,true])
  elif id==134:
   choices=[k for k,c in enumerate(sol) if 1<=c//n<n-1 and 1<=c%n<n-1]
   if not choices:continue
   k=rng.choice(choices);r,c=divmod(sol[k],n)
   good=shape(k,[sol[k],r*n+c-1,r*n+c+1,(r-1)*n+c-1,(r+1)*n+c+1])
   if good:locked.add(rng.choice([j for j in range(n) if j not in locked]))
  elif id==148:
   choices=[k for k,c in enumerate(sol) if c//n in [2,3] and c%n in [2,3]]
   if not choices:continue
   k=rng.choice(choices);locked.add(k)
   edge=rng.choice([0,n-1]);other=next(j for j,c in enumerate(sol) if c%n==edge)
   good=bar(other,'column',elbow=True)
  else:
   if id in [121,122,124,128,132,135,136,137,138,139,144,145,149] or rng.random()<.45:
    choices=[k for k in range(n) if id!=144 or sol[k]%n==n-1]
    locked.add(rng.choice(choices))
   if id==149:locked.add(rng.choice([k for k in range(n) if k not in locked]))
   ks=rng.sample([k for k in range(n) if k not in locked],2 if id in [133,135,136,146] else 1)
   for k in ks:
    good=bar(k,'row' if id in [141,142,144,146] else rng.choice(['row','column']),elbow=id in [126,127,131,136,137,139,146,147])
    if not good:break
  if not good:continue
  while -1 in reg:
   moves=[(j,v) for i,v in enumerate(reg) if v>=0 and v not in locked for j in base.neighbors(i,n) if reg[j]<0]
   if not moves:break
   j,v=rng.choice(moves);reg[j]=v
  if -1 in reg or base.canonical(reg,n) in used:continue
  if sum(len({reg[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
  steps=logic.solve(reg,n)
  if not steps:continue
  notes=[s for s in steps if s['action']=='X'];queens=[s for s in steps if s['action']=='queen']
  reverse=[s for s in notes if s['technique']=='line-color'];forward=[s for s in notes if s['technique']=='reservation'];touches=[s for s in notes if s['technique']=='touch']
  if len(notes)>(1 if id in [115,145] else 2 if id in [125,135,150] else 14):continue
  if id<=120 and not reverse:continue
  if id==115 and len(notes)!=1:continue
  if id==111 and not any(min(abs(s['cell']//n-c//n)+abs(s['cell']%n-c%n) for c in s['options'])>=3 for s in reverse):continue
  if id==112 and not any(s['unit']=='row' and any(f['unit']=='column' for f in steps[:steps.index(s)] if f.get('technique')=='reservation') for s in reverse):continue
  if id==113 and len({s['region'] for s in reverse})<2:continue
  if id==116 and not any(any(t.get('technique')=='reservation' for t in steps[steps.index(s)+1:steps.index(q)]) for s in reverse for q in queens if q['unit']=='region' and steps.index(q)>steps.index(s)):continue
  if id==118 and len({(s['unit'],s['key']) for s in reverse})<2:continue
  if id==119 and not touches:continue
  if id==120 and not forward:continue
  if id in [123,126] and not any(s['unit']=='column' if id==123 else True for s in forward):continue
  if id in [127,136] and not any(reg.count(k)==3 and len({c//n for c,v in enumerate(reg) if v==k})>1 and len({c%n for c,v in enumerate(reg) if v==k})>1 for k in range(n)):continue
  if id==129 and not (any(q['cell']%n==0 for q in queens) and any(q['cell']%n==n-1 for q in queens)):continue
  if id==130 and sum(q['unit']=='region' for q in queens)<3:continue
  if id==132 and not any(a['unit']=='region' and b['unit']=='row' and c['unit']=='column' for a,b,c in zip(queens,queens[1:],queens[2:])):continue
  if id==136 and not any(a['unit']==b['unit']==c['unit']=='region' for a,b,c in zip(queens,queens[1:],queens[2:])):continue
  if id==140 and (not touches or not any(q['unit']=='region' for q in queens) or not any(q['unit'] in ['row','column'] for q in queens)):continue
  if id==141 and not any(a.get('technique')=='reservation' and a['unit']=='row' and b['action']=='queen' and b['unit']=='column' for a,b in zip(steps,steps[1:])):continue
  if id==142 and not any(a['action']=='queen' and a['unit']=='column' and b.get('technique')=='reservation' and b['unit']=='row' for a,b in zip(steps,steps[1:])):continue
  if id==143 and not any(a.get('technique')=='line-color' and a['unit']=='column' and b['action']=='queen' and c['action']=='queen' and c['unit']=='region' and c['cell']%n<=1 for a,b,c in zip(steps,steps[1:],steps[2:])):continue
  if id==144 and not any(a['action']=='queen' and a['unit']=='region' and a['cell']%n==n-1 and b.get('technique')=='reservation' and b['unit']=='row' for a,b in zip(steps,steps[1:])):continue
  if id==145 and (steps[0]['action']!='queen' or steps[1]['action']!='queen'):continue
  if id==146 and not any(a['action']=='X' and b.get('technique')=='reservation' and b['unit']=='row' and c['action']=='queen' for a,b,c in zip(steps,steps[1:],steps[2:])):continue
  if id==147 and not any(a.get('technique')=='touch' and b.get('technique')=='line-color' for a,b in zip(steps,steps[1:])):continue
  if id==148 and not any(a['action']=='queen' and a['unit']=='region' and 2<=a['cell']//n<=3 and 2<=a['cell']%n<=3 and b.get('technique')=='reservation' and b['unit']=='column' and b['key'] in [0,n-1] for a,b in zip(steps,steps[1:])):continue
  if id==149 and sum(reg.count(k)==1 for k in range(n))<2:continue
  if id==150 and (len(notes)!=2 or notes[0]['technique'] not in ['reservation','line-color'] or notes[1]['technique'] not in ['touch','mixed']):continue
  detail=analyze(reg,n,steps)
  regionq=[s for s in detail if s['action']=='queen' and s['unit']=='region' and reg.count(reg[s['cell']])>=3]
  if 121<=id<=140 and not regionq:continue
  if id==114 and not any(len(components([c for c in s['before'] if reg[c]==s['region']],n))>1 for s in detail if s.get('technique')=='line-color'):continue
  if id==121 and not any(reg.count(reg[s['cell']])>=8 and len(s['placed'])>=2 for s in regionq):continue
  if id==122 and not any(s['cell']//n>=n-2 and (s['cell']%n in [0,n-1]) and sum(q//n<s['cell']//n for q in s['placed'])>=2 for s in regionq):continue
  if id==123 and not any(s['cell']%n<=1 and any(reg[f['cell']]==reg[s['cell']] for f in steps[:detail.index(s)] if f.get('technique')=='reservation' and f['unit']=='column') and any(logic.touch(c,q,n) for c,v in enumerate(reg) if v==reg[s['cell']] for q in s['placed']) for s in regionq):continue
  if id==124 and not any(s['cell']%n>=n-2 and any(c//n==q//n for c,v in enumerate(reg) if v==reg[s['cell']] for q in s['placed']) and any(c%n==q%n for c,v in enumerate(reg) if v==reg[s['cell']] for q in s['placed']) and any(abs(c//n-q//n)==1 and abs(c%n-q%n)==1 for c,v in enumerate(reg) if v==reg[s['cell']] for q in s['placed']) for s in regionq):continue
  if id==125 and not (len(notes)==2 and any(s['action']=='queen' and s['unit']=='region' for s in steps[steps.index(notes[-1])+1:])):continue
  if id==128 and not any(1<s['cell']//n<n-2 and 1<s['cell']%n<n-2 for s in regionq):continue
  if id==131 and not any(len(components([c for c in s['before'] if reg[c]==k],n))>1 for s in detail for k in range(n) if reg.count(k)>=6):continue
  if id==133:
   broad=next((i for i,s in enumerate(queens) if reg.count(reg[s['cell']])>=8),None)
   if broad is None or sum(reg.count(reg[s['cell']])<=4 for s in queens[:broad])<3:continue
  if id==134 and not any(len(parts:=components({c for c,v in enumerate(reg) if v==reg[s['cell']]}-{s['cell']},n))>=2 and sorted(map(len,parts))[-2]>=2 for s in regionq):continue
  if id==138 and not any(len({reg[c] for c in base.neighbors(s['cell'],n)})>=3 and len(s['placed'])>=2 for s in regionq):continue
  if id==139 and not any(reg.count(reg[s['cell']])>=7 and len({c//n for c,v in enumerate(reg) if v==reg[s['cell']] and c%n==0})>=2 and any(v==reg[s['cell']] and c%n>=2 for c,v in enumerate(reg)) for s in regionq):continue
  used.add(base.canonical(reg,n));return n,reg,sol,steps,attempt
 raise RuntimeError(f'No authoring candidate for Level {id}')

def write_docs():
 lines=['# Queens: Color Kingdoms — Levels 111–150','','Forty normal puzzles with no fixed queens or required tutorial actions. All boards are 6×6 except the 5×5 recovery at Level 115. Levels 111–120 complete line-to-color reservations, 121–140 focus on region completion, and 141–150 connect familiar deductions into short chains.','', 'Titles and dimensions follow the catalog. Geometry is refined into the connected partitions below; each is distinct from earlier levels under relabeling, rotation, and reflection. Every trace uses the runtime hint order without consulting the solution or guessing.','', '**Level 143 clarification:** A column-to-color elimination removes a candidate from a color that still has at least two candidates in the source column. It cannot directly create a region single. The implemented chain includes the resulting line single before the left-region single.','']
 for path in sorted((ROOT/'Assets/Resources/QueensLevels').glob('*.json')):
  d=json.loads(path.read_text());id=d['id']
  if not 111<=id<=150:continue
  n=d['size'];reg=d['regions'];pos=lambda c:f'R{c//n+1}C{c%n+1}'
  lines.extend([f"## Level {id} — {d['title']}",'',f'{n}×{n} · {n} queens · normal gameplay.','','```text',*[' '.join(chr(65+reg[r*n+c]) for c in range(n)) for r in range(n)],'```','','**Solution:** '+', '.join(map(pos,d['solution']))+'.','','**Deduction trace:**'])
  for s in logic.solve(reg,n):
   unit=f"{s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1}"
   if s['action']=='queen':why='only candidate in '+unit
   elif s['technique']=='reservation':why=f"region {chr(65+s['region'])} reserves {unit}"
   elif s['technique']=='line-color':why=f"{unit} reserves region {chr(65+s['region'])}"
   elif s['technique']=='touch':why=f"every candidate in {unit} touches this square"
   else:why=f"every candidate in {unit} conflicts here ({', '.join(s['reasons'])})"
   lines.append(f"- {s['action']} at {pos(s['cell'])}: {why}.")
  lines.append('')
 (ROOT/'Docs/Levels111-150.md').write_text('\n'.join(lines))

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--start',type=int,default=111);parser.add_argument('--end',type=int,default=150);args=parser.parse_args()
 if not 111<=args.start<=args.end<=150:parser.error('authoring range must stay within 111–150')
 used={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if not args.start<=(d:=json.loads(p.read_text()))['id']<=args.end}
 for id in range(args.start,args.end+1):
  n,reg,sol,steps,attempt=author(id,used);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='A row or column can reserve a color. Follow the consequences beyond that line.' if id<=120 else 'A large color can have just one legal square. Combine filled rows, columns, and neighbors.' if id<=140 else 'Follow the chain: an exclusion can open a line, then a color, then the next queen.'
  path=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';path.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=path.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  write_docs();print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions',flush=True)
if __name__=='__main__':main()
