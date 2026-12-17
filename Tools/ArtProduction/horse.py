from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from rig import *
for k in sys.argv[sys.argv.index('--')+1:]:
    reset()
    ob=load_source(WD/'Incoming'/(k+'.glb'))
    normalize(ob,0)
    v=points(ob)
    x,y,z=v.T
    print(k)
    for h in [.04,.09,.16,.235,.30,.35,.43,.52,.62,.72]:
        p=abs(y-h)<.023
        first=(-.3<z)&(z<.10) if h<.36 else (z>.17)&(abs(x)>.155)
        second=(z>.115) if h<.36 else (z>.19)&(abs(x)<.12)
        parts=[]
        for section in [first,second]:
            q=v[p&section&(x>0)]
            if len(q)>0:parts.append(tuples((np.percentile(q,12,axis=0)+np.percentile(q,88,axis=0))/2))
        print(h,parts)
