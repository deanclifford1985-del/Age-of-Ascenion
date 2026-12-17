"""Fit horse, rider and grip landmarks in normalized Unity coordinates."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from rig import *

for name in sys.argv[sys.argv.index('--')+1:]:
    reset()
    ob=load_source(Path('ArtSource/Crown')/(name+'.glb'))
    normalize(ob,0)
    v=points(ob)
    x,y,z=v.T
    print(name)
    for h in [.025,.075,.17,.285,.36,.43,.53,.637,.686,.72,.78,.81,.87,.93]:
        p=abs(y-h)<.019
        vals=[]
        for k in range(-5,6):
            subset=p&(z>k*.10-.05)&(z<(k+.5)*.10)
            if subset.sum()<4:continue
            vals.append(str(k)+':'+','.join(str(round(float(a)*100)) for a in np.percentile(x[subset],[7,93])))
        print(h,' '.join(vals))
