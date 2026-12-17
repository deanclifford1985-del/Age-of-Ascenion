"""Orthographic proportion check for alternative anatomies."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from rig import *
keys=sys.argv[sys.argv.index('--')+1:]
reset()
for i,k in enumerate(keys):
    old=list(bpy.context.scene.objects)
    bpy.ops.import_scene.gltf(filepath=str((WD/'Incoming'/(k+'.glb')).resolve()))
    ob=next(ob for ob in bpy.context.scene.objects if ob.type=='MESH' and ob not in old)
    ob.data.transform(ob.matrix_world)
    ob.matrix_world=Matrix.Identity(4)
    horse='Centaur' in k or k.startswith(('RoyalPaladin','MountedKnight'))
    h=normalize(ob,0 if horse else -90)
    v=points(ob)
    print(k,tuples(np.ptp(v,axis=0)),tuples(np.median(v[v[:,1]>.7],axis=0)))
    ob.location.x=(i-(len(keys)-1)*.5)*.96
    ob.rotation_mode='XYZ'
    if horse:ob.rotation_euler.z=math.radians(-47)
render(WD/(keys[0]+'-forms.png'),width=480*len(keys),height=600,scale=.96*len(keys),samples=4)
