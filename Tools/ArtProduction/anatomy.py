"""Print normalized sections for non-human rig fitting and arm/wing clearance."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from rig import *
keys=sys.argv[sys.argv.index('--')+1:]
for k in keys:
    reset()
    ob=load_source(WD/'Incoming'/(k+'.glb'))
    v=points(ob)
    raw=np.round(np.ptp(v,axis=0),3)
    h=normalize(ob,-90)
    v=points(ob)
    print(k,raw)
    for y in [.025,.17,.29,.39,.49,.56,.64,.71,.79,.89]:
        q=v[abs(v[:,1]-y)<.024][:,[0,2]]
        if len(q)<1:continue
        pc=np.percentile(q,[2,50,98],axis=0)
        print(y,'x,z',np.round(pc.T,3).tolist())
