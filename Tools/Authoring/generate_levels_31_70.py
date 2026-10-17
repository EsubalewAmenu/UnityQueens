"""Author connected, unique boards with a verified rule-only solve trace.
Runs deterministically from the first 30 frozen levels. Never changes their assets.
"""
import itertools,json,random,re,uuid
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
RNG=random.Random(31701017)
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
PERMS={n:[p for p in itertools.permutations(range(n)) if all(abs(p[r]-p[r-1])>1 for r in range(1,n))] for n in [4,5]}
def neighbors(i,n):
 r,c=divmod(i,n)
 return [rr*n+cc for rr,cc in [(r-1,c),(r+1,c),(r,c-1),(r,c+1)] if 0<=rr<n and 0<=cc<n]
def canonical(reg,n):
 variants=[]
 for flip in [0,1]:
  for turn in range(4):
   vals=[0]*len(reg)
   for i,v in enumerate(reg):
    r,c=divmod(i,n)
    if flip:c=n-1-c
    for _ in range(turn):r,c=c,n-1-r
    vals[r*n+c]=v
   labels={};variants.append(tuple(labels.setdefault(v,len(labels)) for v in vals))
 return n,min(variants)
def solve(reg,n):
 rows=[sum(1<<(r*n+c) for c in range(n)) for r in range(n)]
 cols=[sum(1<<(r*n+c) for r in range(n)) for c in range(n)]
 colors=[sum(1<<i for i,v in enumerate(reg) if v==k) for k in range(n)]
 units=[('row',k,b) for k,b in enumerate(rows)]+[('column',k,b) for k,b in enumerate(cols)]+[('region',k,b) for k,b in enumerate(colors)]
 conflicts=[]
 for i in range(n*n):
  r,c=divmod(i,n);touch=sum(1<<(rr*n+cc) for rr in range(max(0,r-1),min(n,r+2)) for cc in range(max(0,c-1),min(n,c+2)))
  conflicts.append(rows[r]|cols[c]|colors[reg[i]]|touch)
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
   for c in cells(available&~b):
    if all(conflicts[p]&(1<<c) for p in cells(opts)):
     removal=dict(action='X',cell=c,unit=kind,key=k,technique='exclusion');break
   if removal:break
  if not removal:return None
  steps.append(removal);available&=~(1<<removal['cell'])
 return None
USED={canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if (d:=json.loads(p.read_text()))['id']<=30}
def neck(reg,n):
 for k in range(n):
  cells={i for i,v in enumerate(reg) if v==k}
  for cut in cells:
   remaining=cells-{cut};parts=[]
   while remaining:
    part={next(iter(remaining))};queue=list(part)
    while queue:
     for j in neighbors(queue.pop(),n):
      if j in remaining and j not in part:part.add(j);queue.append(j)
    remaining-=part;parts.append(len(part))
   if len(parts)>=2 and sorted(parts)[-2]>=2:return True
 return False

def author(id):
 n=4 if id==35 else 5;axis='row' if 41<=id<=60 else 'column' if id>=61 else None
 for attempt in range(180000):
  sol=[r*n+c for r,c in enumerate(RNG.choice(PERMS[n]))];reg=[-1]*(n*n);locked=set()
  for k,c in enumerate(sol):reg[c]=k
  def shape(k,cells):
   if any(reg[c]>=0 and reg[c]!=k for c in cells):return False
   for c in cells:reg[c]=k
   locked.add(k);return True
  if id<=40:
   if id!=34:locked.add(RNG.randrange(n))
   if id==33:
    for k in RNG.sample([k for k in range(n) if k not in locked],2):
     cells=[sol[k]]
     for _ in range(2):
      opts=[c for a in cells for c in neighbors(a,n) if reg[c]<0]
      if not opts:break
      c=RNG.choice(opts);cells.append(c);reg[c]=k
     locked.add(k)
   if id==36:
    for k in RNG.sample([k for k in range(n) if k not in locked],2):
     r,c=divmod(sol[k],n);patterns=[[sol[k],(r+dr)*n+c,r*n+c+dc] for dr,dc in itertools.product([-1,1],repeat=2) if 0<=r+dr<n and 0<=c+dc<n]
     possible=[p for p in patterns if all(reg[c]<0 or reg[c]==k for c in p)]
     if possible:shape(k,RNG.choice(possible))
  else:
   chosen=RNG.randrange(n)
   if id in [41,43]:chosen=RNG.choice([0,1])
   if id in [42,44]:chosen=RNG.choice([3,4])
   if id in [48]:chosen=RNG.choice([1,2,3])
   if id in [61,63]:chosen=next(k for k,c in enumerate(sol) if c%n==0)
   if id==64:chosen=next(k for k,c in enumerate(sol) if c%n==4)
   if id==68:chosen=next(k for k,c in enumerate(sol) if c%n==2)
   multi=id in [49,56,60,69]
   if id in [49,60]:ks=[0,4]
   elif id==69:ks=[next(k for k,c in enumerate(sol) if c%n==edge) for edge in [0,4]]
   elif id==56:ks=RNG.sample(range(n),2)
   else:ks=[chosen]
   good=True
   for k in ks:
    r,c=divmod(sol[k],n);length=2
    bases=[]
    if axis=='row':bases=[[r*n+cc for cc in range(start,start+length)] for start in range(n-length+1) if start<=c<start+length]
    else:bases=[[rr*n+c for rr in range(start,start+length)] for start in range(n-length+1) if start<=r<start+length]
    base=RNG.choice(bases)
    if id in [46,47,57,66,67] or (id==56 and k==ks[1]):
     elbows=[j for a in base for j in neighbors(a,n) if j not in base and reg[j]<0]
     if not elbows:good=False;break
     base.append(RNG.choice(elbows))
    if not shape(k,base):good=False;break
   if not good:continue
   if id in [46,47,57,66,67]:
    other=RNG.choice([k for k in range(n) if k not in locked]);locked.add(other)
  while -1 in reg:
   moves=[(j,v) for i,v in enumerate(reg) if v>=0 and v not in locked for j in neighbors(i,n) if reg[j]<0]
   if not moves:break
   j,v=RNG.choice(moves);reg[j]=v
  if -1 in reg or canonical(reg,n) in USED:continue
  solutions=[p for p in PERMS[n] if len({reg[r*n+c] for r,c in enumerate(p)})==n]
  if len(solutions)!=1:continue
  steps=solve(reg,n)
  if not steps:continue
  qs=[s for s in steps if s['action']=='queen'];notes=[s for s in steps if s['action']=='X'];locks=[s for s in notes if s.get('technique')=='reservation' and s['unit']==axis]
  if axis and not locks:continue
  if len(notes)> (2 if id in [45,55,65] else 6 if id in [41,42,43,44,61,62,63,64] else 10 if axis else 4):continue
  if id in [45,55,65] and (steps[0].get('technique')!='reservation' or any(s['action']=='X' for s in steps[1:])):continue
  if id in [56,60,69] and len({(s['region'],s['key']) for s in locks})<2:continue
  if id in [46,47,57,66,67] and not any(len({(c//n if axis=='row' else c%n) for c,v in enumerate(reg) if v==s['region']})>1 for s in locks):continue
  if id==52 and not any(s['unit']=='column' for s in qs if steps.index(s)<steps.index(locks[0])):continue
  if id==58 and not any(len({reg[c] for c in range(n*n) if c//n==s['key'] and reg[c]!=s['region']})>=3 for s in locks):continue
  if id==54 and not any(len(s['options'])==2 for s in locks):continue
  if id==62 and not any(max(c//n for c,v in enumerate(reg) if v==s['region'])==4 for s in locks):continue
  if id==31 and (steps[1]['action']!='queen' or reg.count(reg[qs[1]['cell']])<6):continue
  if id==34 and not any(reg.count(reg[s['cell']])<=4 for s in notes):continue
  if id==37 and not any(reg.count(reg[s['cell']])>=6 and (s['cell']//n in [0,n-1] or s['cell']%n in [0,n-1]) for s in qs):continue
  if id in [39,59] and not any(len({c//n for c,v in enumerate(reg) if v==k and c%n==0})>=2 and any(v==k and c%n>=2 for c,v in enumerate(reg)) for k in range(n)):continue
  if id==41 and not any(s['key']<=1 and min(c%n for c,v in enumerate(reg) if v==s['region'])<=1 for s in locks):continue
  if id==61 and not any(min(c//n for c,v in enumerate(reg) if v==s['region'])<=1 for s in locks):continue
  if id==43 and qs[0]['cell']%n!=0:continue
  if id==44 and qs[0]['cell']%n<3:continue
  if id==48 and not (qs[0]['cell']//n in [0,n-1] or qs[0]['cell']%n in [0,n-1]):continue
  if id==51 and min(abs(qs[0]['cell']//n-c//n)+abs(qs[0]['cell']%n-c%n) for c,v in enumerate(reg) if v==locks[0]['region'])<3:continue
  if id==54 and not neck(reg,n):continue
  if id==56:
   first=locks[0];later=next((s for s in locks if s['region']!=first['region']),None)
   if later is None or len({c//n for c,v in enumerate(reg) if v==later['region']})<2:continue
   if any(s['action']=='queen' for s in steps[steps.index(first)+1:steps.index(later)]):continue
  if id==60 and any(s['action']=='X' for s in steps[steps.index(locks[-1])+1:]):continue
  if id==68 and not any(any(c//n<=1 and c%n==s['key'] and v!=s['region'] for c,v in enumerate(reg)) and any(c//n>=3 and c%n==s['key'] and v!=s['region'] for c,v in enumerate(reg)) for s in locks):continue
  if id==33:
   compact=[{i for i,v in enumerate(reg) if v==k} for k in range(n) if reg.count(k)<=4]
   corners=[0,n-1,n*(n-1),n*n-1]
   if sum(any(any(abs(i//n-corner//n)<=1 and abs(i%n-corner%n)<=1 for i in cells) for cells in compact) for corner in corners)<3:continue
  if id==34 and (not notes or not neck(reg,n)):continue
  if id in [35,39,40] and notes:continue
  USED.add(canonical(reg,n));return n,reg,sol,steps,attempt
 raise RuntimeError(f'No authoring candidate for Level {id}')

def main():
 lines=['# Queens: Color Kingdoms — Levels 31–70','','Forty normal puzzles, starting empty. Titles and dimensions follow the design catalog: Level 35 is a 4×4 recovery; the other new boards are 5×5. Levels 41–60 develop row reservations and Levels 61–70 introduce column reservations. All layouts are unique under color relabeling and square symmetries relative to the earlier campaign.','', 'Each trace below follows the runtime hint priority: singles, explicit region-to-line reservations, then all-candidate exclusions. No stored solution or guessed branch is used to find a move. The geometry briefs are adapted into connected playable partitions; the maps are the authoritative implemented designs.','']
 for id in range(31,71):
  n,reg,sol,steps,attempt=author(id);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Read each connected color and look for its last safe square.' if id<=40 else 'A color confined to one row reserves that row. Use its candidates to rule out other colors.' if id<=60 else 'A color confined to one column reserves that column. Check which other squares it rules out.'
  data=dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False)
  path=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';path.write_text(json.dumps(data,indent=2)+'\n')
  meta=path.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  pos=lambda c:f'R{c//n+1}C{c%n+1}'
  lines.extend([f'## Level {id} — {title}','',f'{n}×{n} · {n} queens · no fixed queens.','','```text',*[' '.join(chr(65+reg[r*n+c]) for c in range(n)) for r in range(n)],'```','','**Solution:** '+', '.join(map(pos,sol))+'.','','**Deduction trace:**'])
  for s in steps:
   if s['action']=='queen':why=f"only candidate in {s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1}"
   elif s.get('technique')=='reservation':why=f"region {chr(65+s['region'])} reserves {s['unit']} {s['key']+1} with {len(s['options'])} candidates"
   else:why=f"every candidate in {s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1} conflicts with this square"
   lines.append(f"- {s['action']} at {pos(s['cell'])}: {why}.")
  lines.append('');print(f"Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions",flush=True)
  # Preserve the authored inventory and traces even if a later brief needs refinement.
  (ROOT/'Docs/Levels31-70.md').write_text('\n'.join(lines))
if __name__=='__main__':main()
