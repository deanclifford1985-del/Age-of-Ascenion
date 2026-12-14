"""Build balanced exploration maps. Python 3 + numpy + scipy. Run from any directory."""
from pathlib import Path
import numpy as np, json,csv,heapq,sys
from scipy.ndimage import gaussian_filter, distance_transform_edt
ROOT=Path(__file__).resolve().parents[2]
N=161
z,x=np.indices((N,N))
def mirror(a):return a[::-1,::-1]
def dist(a,b):return np.hypot(x-a,z-b)
def paths(cost,start):
 d=np.full(cost.shape,1e9);d[start]=0; q=[(0,*start)]
 while q:
  w,j,i=heapq.heappop(q)
  if w>d[j,i]:continue
  for b,a in ((j+1,i),(j-1,i),(j,i-1),(j,i+1)):
   if 0<=a<N and 0<=b<N and cost[b,a]>0:
    u=w+cost[b,a]
    if u<d[b,a]:d[b,a]=u;heapq.heappush(q,(u,b,a))
 return d
def make(seed):
 rng=np.random.default_rng(seed)
 def field(scale):
  f=gaussian_filter(rng.normal(size=x.shape),scale);f+=mirror(f).copy()
  return (f-f.mean())/f.std()
 lake=seed%12==0
 h=field(9); woods=field(3.4); valley=field(14)
 a=rng.uniform(6,14); period=rng.uniform(12,24); river=80+a*np.sin((z-80)/period)
 r=dist(80,80); span=int(rng.integers(32,55)); start=int(rng.integers(42,100))
 home=np.minimum(dist(22,start),dist(138,160-start))
 water=abs(x-river)<3.6
 if lake:water=np.where(r<25,r>13,water)
 else:
  pond=dist(43,int(rng.integers(20,140)))<rng.integers(6,11)
  water|=pond|mirror(pond)
 water&=home>13
 wet=distance_transform_edt(~water)
 bridge=water&((abs(z-80)<=1)|(abs(abs(z-80)-span)<=1))
 soil=np.clip(54+valley*16+np.maximum(0,12-wet)*3-h*8,5,100).astype(int)
 tile=np.zeros_like(x)
 tile[(woods>.46)&(home>6)]=1
 tile[(h>1.15)&(home>11)]=2
 tile[(h>1.85)&(home>11)]=3
 # Carve three independent cross-map passage belts. Only the center crossing enters the island.
 corridor=(abs(z-80)<=2)|(abs(abs(z-80)-span)<=2)|(abs(x-22)<=1)|(abs(x-138)<=1)
 tile[corridor|((r<13)&lake)]=0
 tile[water]=4;tile[bridge]=5
 heights=np.clip(np.rint((h+1.3)*1.6),0,5).astype(int)
 heights[water]=0;heights[(r<13)&lake]=1
 cost=np.where(tile==0,10+heights,np.where(tile==5,12,0))
 cost[(tile==0)&(soil>80)]+=2
 d=paths(cost,(start,22)); other=paths(cost,(160-start,138))
 assert np.array_equal(d,mirror(other))
 assert all(np.all(cost[j-1:j+2,:]) for j in (80,80-span,80+span))
 assert np.all(cost[:,22]) and np.all(cost[:,138])
 sites=[]; free=(x<79)&(d<other)&(home>6)&(tile==0)
 def place(k,lo,hi,mask=True):
  nonlocal free
  rows=np.argwhere(free&(d>=lo)&(d<=hi)&mask)
  if not len(rows):raise ValueError(k)
  b,a=map(int,rows[rng.integers(len(rows))])
  for i,j in ((a,b),(160-a,160-b)):sites.append(dict(k=k,x=i,z=j))
  free&=(dist(a,b)>7)&(dist(160-a,160-b)>7)
 place('Berries',70,175);place('Stone',90,240);place('Gold',135,300)
 place('Deer',150,395,wet>3);place('Refugees',220,490);place('Chest',260,550)
 place('Ruins',360,740, distance_transform_edt(tile==0)>=3)
 place('Fish',300,990,wet==1);place('Crypt',520,1000,wet>2)
 place('Gold',480,1050);place('Deer',400,910)
 if lake:sites.append(dict(k='Island',x=80,z=80))
 assert all(d[s['z'],s['x']]<1e9 for s in sites)
 assert np.all(tile==mirror(tile)) and np.all(soil==mirror(soil))
 assert (tile==1).sum()>1800 and (tile>=2).sum()>1500
 assert np.any((d<200)&(distance_transform_edt(tile!=1)==1))
 assert np.any((d<450)&(soil>=70)&(cost>0))
 assert (np.count_nonzero((d<1e9)&(cost>0))/np.count_nonzero(cost))>.93
 def flat(v):return v.ravel().tolist()
 row=[seed, 'Crownmere' if lake else 'Riverlands',span,int((tile==1).sum()),int((tile==2).sum()),int((tile==3).sum()),int(d[80,80])]
 for k in ['Berries','Gold','Refugees','Chest','Ruins','Fish','Crypt']:
  row.append(int(min(d[s['z'],s['x']] for s in sites if s['k']==k)))
 return dict(seed=seed,n=N,home=start,lake=lake,tiles=flat(tile),height=flat(heights),cost=flat(cost),soil=flat(soil),sites=sites),row
def build(count=12):
 rows=[]; attempts=0; skipped=[]
 for i in range(1,count+1):
  for retry in range(100):
   seed=i+retry*120000; attempts+=1
   try:world,row=make(seed);break
   except (ValueError,AssertionError) as e:skipped.append(seed)
  else:raise RuntimeError(i)
  rows.append(row)
  if i<=12:(ROOT/'Assets/AscensionWorld/Resources'/f'AOAMap{i}.json').write_text(json.dumps(world,separators=(',',':')))
 with (Path(__file__).with_name("Audit.csv")).open('w',newline='') as f:
  w=csv.writer(f);w.writerow('Seed Region FordOffset Forest Cliff Peak Center Berries Gold Refugees Chest Ruins Fish Crypt'.split());w.writerows(rows)
 print(len(rows),'accepted of',attempts,'candidate maps. Rejected seeds:',skipped)
if __name__=="__main__":
 if not __debug__: raise RuntimeError("Enable assertions before generating maps")
 build(int(sys.argv[1]) if len(sys.argv)>1 else 12)
