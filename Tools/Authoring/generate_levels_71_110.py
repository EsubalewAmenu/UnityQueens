"""Generate Levels 71–110 from the catalog; freeze all earlier shipped assets.
The solver mirrors runtime hint priority and records proofs for each deduction.
"""
import itertools,json,random,re,uuid
from pathlib import Path
import sys
sys.dont_write_bytecode=True
import generate_levels_31_70 as base
ROOT=Path(__file__).resolve().parents[2];RNG=random.Random(7111017)
DOC=(ROOT/'Docs/Queens500LevelIdeas.md').read_text()
PERMS={n:[p for p in itertools.permutations(range(n)) if all(abs(p[r]-p[r-1])>1 for r in range(1,n))] for n in [5,6]}
USED={base.canonical(d['regions'],d['size']) for p in (ROOT/'Assets/Resources/QueensLevels').glob('*.json') if (d:=json.loads(p.read_text()))['id']<=70}
SIX={84,*range(86,90),*range(91,95),*range(96,101),104,*range(106,110)}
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
  if not removal:return None
  steps.append(removal);available&=~(1<<removal['cell'])
 return None

def author(id):
 n=6 if id in SIX else 5
 for attempt in range(300000):
  sol=[r*n+c for r,c in enumerate(RNG.choice(PERMS[n]))];reg=[-1]*(n*n);locked=set()
  for k,c in enumerate(sol):reg[c]=k
  def shape(k,cells):
   if any(reg[c]>=0 and reg[c]!=k for c in cells):return False
   for c in cells:reg[c]=k
   locked.add(k);return True
  good=True
  if id<=80:
   ks=RNG.sample(range(n),2) if id in [76,80] else [RNG.randrange(n)]
   for k in ks:
    r,c=divmod(sol[k],n)
    patterns=[[rr*n+c for rr in range(start,start+2)] for start in range(n-1) if start<=r<start+2]
    cells=RNG.choice(patterns)
    if id in [72,74,76,77]:
     extra=[j for i in cells for j in base.neighbors(i,n) if reg[j]<0 and j not in cells]
     if not extra:good=False;break
     cells.append(RNG.choice(extra))
    if not shape(k,cells):good=False;break
   if id in [72,74,77]:locked.add(RNG.choice([k for k in range(n) if k not in locked]))
  elif id<=100:
   if id in [91,94,99]:pass
   else:
    k=RNG.randrange(n);r,c=divmod(sol[k],n)
    orientation='row' if id in [82,88,89] else 'column' if id in [83,84,92] else RNG.choice(['row','column'])
    length=3 if id==88 else 2
    if orientation=='row':patterns=[[r*n+cc for cc in range(start,start+length)] for start in range(n-length+1) if start<=c<start+length]
    else:patterns=[[rr*n+c for rr in range(start,start+length)] for start in range(n-length+1) if start<=r<start+length]
    cells=RNG.choice(patterns)
    if id in [86,87,96,97]:
     extra=[j for i in cells for j in base.neighbors(i,n) if reg[j]<0 and j not in cells]
     if not extra:continue
     cells.append(RNG.choice(extra))
    if not shape(k,cells):continue
   if id not in [91,94,99] and RNG.random()<(.8 if id in [85,95] else .45):
    choices=[k for k in range(n) if k not in locked]
    locked.add(RNG.choice(choices))
  else:
   # Seed a complete line in its solution queen's color and an outward arm.
   # Other queens are seeded outside that line, guaranteeing a legal reservation.
   if id in [103,104,107]:orientation='column'
   else:orientation=RNG.choice(['row','column']) if id in [108,109,110] else 'row'
   if id in [105,106,107] and RNG.random()<.7:
    locked.add(RNG.randrange(n)) # Visible preparatory single; random growth supplies the lock.
   else:
    if orientation=='row':k=(n-1 if id==102 else 0 if id==101 else RNG.randrange(n));r=sol[k]//n;cells=[r*n+c for c in range(n)]
    else:
     col=0 if id==103 else n-1 if id==104 else RNG.randrange(n);k=next(k for k,c in enumerate(sol) if c%n==col);cells=[r*n+col for r in range(n)]
    opts=[j for i in cells for j in base.neighbors(i,n) if reg[j]<0 and j not in cells]
    if not opts:continue
    cells.append(RNG.choice(opts))
    if not shape(k,cells):continue
  if not good:continue
  while -1 in reg:
   moves=[(j,v) for i,v in enumerate(reg) if v>=0 and v not in locked for j in base.neighbors(i,n) if reg[j]<0]
   if not moves:break
   j,v=RNG.choice(moves);reg[j]=v
  if -1 in reg or base.canonical(reg,n) in USED:continue
  if sum(len({reg[r*n+c] for r,c in enumerate(p)})==n for p in PERMS[n])!=1:continue
  steps=solve(reg,n)
  if not steps:continue
  queens=[s for s in steps if s['action']=='queen'];marks=[s for s in steps if s['action']=='X']
  columns=[s for s in marks if s.get('technique')=='reservation' and s['unit']=='column']
  rowlocks=[s for s in marks if s.get('technique')=='reservation' and s['unit']=='row']
  touches=[s for s in marks if s.get('technique')=='touch'];reverse=[s for s in marks if s.get('technique')=='line-color'];mixed=[s for s in marks if s.get('technique')=='mixed']
  if len(marks)>(8 if id in [81,82,83,84,101,102,103,104] else 15):continue
  if id<=80 and not columns:continue
  if id in [75,85,95,105] and len(marks)!=1:continue
  if id==75 and not columns:continue
  if id in [85,95] and not touches:continue
  if id==105 and not reverse:continue
  if id==71 and min(abs(queens[0]['cell']//n-c//n)+abs(queens[0]['cell']%n-c%n) for c,v in enumerate(reg) if v==columns[0]['region'])<3:continue
  if id==72 and not any(s['unit']=='row' and steps.index(s)<steps.index(columns[0]) for s in queens):continue
  if id==74 and not any(len(s['options'])==2 and abs(s['options'][0]//n-s['options'][1]//n)>1 for s in columns):continue
  if id in [76,80] and len({s['region'] for s in columns})<2:continue
  if id==76 and not any(s['unit']=='row' and steps.index(columns[0])<steps.index(s)<steps.index(columns[-1]) for s in queens):continue
  if id==77 and not any(len({c%n for c,v in enumerate(reg) if v==s['region']})>1 for s in columns):continue
  if id==78 and not any(len({v for c,v in enumerate(reg) if c%n==s['key'] and v!=s['region']})>=3 for s in columns):continue
  if id==79 and not any(s['unit']=='region' for s in queens):continue
  if 81<=id<=100 and id not in [91,94] and not touches:continue
  if id==81 and not any(len(s['options'])==2 and len({reg[c] for c in s['options']})==1 for s in touches):continue
  if id==82 and not any(len(s['options'])==2 and len({c//n for c in s['options']})==1 and s['cell']//n<s['options'][0]//n for s in touches):continue
  if id in [83,84] and not any(len(s['options'])==2 and len({c%n for c in s['options']})==1 and (s['cell']%n>s['options'][0]%n if id==83 else s['cell']%n<s['options'][0]%n) for s in touches):continue
  if id==86 and not any(len(s['options'])==2 and reg.count(reg[s['options'][0]])>=3 for s in touches):continue
  if id==87 and not any(len(s['options'])==2 and s['options'][0]//n!=s['options'][1]//n and s['options'][0]%n!=s['options'][1]%n for s in touches):continue
  if id==88 and not any(len(s['options'])==3 and (len({c//n for c in s['options']})==1 or len({c%n for c in s['options']})==1) for s in touches):continue
  if id==89 and not any(any(c//n in [0,n-1] or c%n in [0,n-1] for c in s['options']) for s in touches):continue
  if id==90 and not rowlocks:continue
  if id==91 and not any(len(s['options'])==2 and max(abs(s['options'][0]//n-s['options'][1]//n),abs(s['options'][0]%n-s['options'][1]%n))>=3 and 'same row' in s['reasons'] and 'same column' in s['reasons'] for s in mixed):continue
  if id==93 and len({(s['unit'],s['key']) for s in touches})<2:continue
  if id==94 and not any(len(s['reasons'])>=3 and 'same color' in s['reasons'] for s in mixed):continue
  if id==96 and not any(s['action']=='queen' for s in steps[steps.index(touches[0])+1:steps.index(touches[-1])]):continue
  if id==99 and not (len(steps)>=3 and steps[0].get('technique') in ['touch','mixed'] and steps[1].get('technique') in ['touch','mixed']):continue
  if id==100 and (not rowlocks or not columns or len(touches)<2):continue
  if id>=101 and not reverse:continue
  if id==101 and not any(s['unit']=='row' and s['key']<=1 for s in reverse):continue
  if id==102 and not any(s['unit']=='row' and s['key']==n-1 for s in reverse):continue
  if id in [103,104,107] and not any(s['unit']=='column' and (s['key']==0 if id==103 else s['key']==n-1 if id==104 else True) for s in reverse):continue
  if id in [106,107] and not any(steps.index(s)>0 for s in reverse):continue
  if id==108 and not any(1<=s['key']<=n-2 for s in reverse):continue
  if id==109 and len({(s['unit'],s['key']) for s in reverse})<2:continue
  if id==110 and not (columns or rowlocks):continue
  USED.add(base.canonical(reg,n));return n,reg,sol,steps,attempt
 raise RuntimeError(f'No candidate for Level {id}')

def main():
 lines=['# Queens: Color Kingdoms — Levels 71–110','','Forty normal puzzles, with no fixed queens or forced tutorial actions. Board sizes and titles follow the design catalog. Levels 71–80 finish column reservations; 81–100 introduce shared-neighbor and mixed all-candidate exclusions; 101–110 introduce line-to-color reservations.','', 'Exact geometry briefs are refined into the connected maps below. All layouts are unique under relabeling, rotation, and reflection relative to earlier levels. Traces use the runtime hint order; every move is justified without a guessed branch or consulting the stored solution.','']
 for id in range(71,111):
  n,reg,sol,steps,attempt=author(id);title=re.search(rf'### Level {id:03d} — (.*)',DOC).group(1)
  intro='Look for a color confined to one column. That column belongs to its queen.' if id<=80 else 'Check every candidate of a required queen. A square they all touch cannot hold another queen.' if id<=100 else 'If every candidate in a row or column has the same color, that line owns the color.'
  if id in [91,94,99]:intro='Compare every candidate of a required queen. Different positions can rule out the same square for different reasons.'
  path=ROOT/f'Assets/Resources/QueensLevels/level_{id:03d}.json';path.write_text(json.dumps(dict(id=id,revision=1,title=title,size=n,regions=reg,solution=sol,givens=[],introduction=intro,tutorial=False),indent=2)+'\n')
  meta=path.with_suffix('.json.meta')
  if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,f'queens-color-kingdoms/level/{id}').hex+'\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
  pos=lambda c:f'R{c//n+1}C{c%n+1}'
  lines.extend([f'## Level {id} — {title}','',f'{n}×{n} · {n} queens · normal gameplay.','','```text',*[' '.join(chr(65+reg[r*n+c]) for c in range(n)) for r in range(n)],'```','','**Solution:** '+', '.join(map(pos,sol))+'.','','**Deduction trace:**'])
  for s in steps:
   unit=f"{s['unit']} {chr(65+s['key']) if s['unit']=='region' else s['key']+1}"
   if s['action']=='queen':why='only candidate in '+unit
   elif s['technique']=='reservation':why=f"region {chr(65+s['region'])} reserves {unit} with {len(s['options'])} candidates"
   elif s['technique']=='line-color':why=f"{unit} reserves region {chr(65+s['region'])}"
   elif s['technique']=='touch':why=f"every candidate in {unit} touches this square"
   else:why=f"every candidate in {unit} conflicts here ({', '.join(s['reasons'])})"
   lines.append(f"- {s['action']} at {pos(s['cell'])}: {why}.")
  lines.append('');(ROOT/'Docs/Levels71-110.md').write_text('\n'.join(lines));print(f'Level {id}: {n}x{n}, {attempt} attempts, {len(steps)-n} exclusions',flush=True)
if __name__=='__main__':main()
