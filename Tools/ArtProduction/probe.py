from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from rig import *
keys=sys.argv[sys.argv.index('--')+1:]
reset()
for i,k in enumerate(keys):
    old=list(bpy.context.scene.objects)
    for v in old:v.hide_set(True)
    bpy.ops.import_scene.gltf(filepath=str((WD/'Incoming'/(k+'.glb')).resolve()))
    ob=next(ob for ob in bpy.context.scene.objects if ob.type=='MESH' and ob not in old)
    ob.data.transform(ob.matrix_world)
    ob.matrix_world=Matrix.Identity(4)
    h=normalize(ob)
    v=points(ob)
    print(k,ob.data.name[:5],h,tuples(np.ptp(v,axis=0)),[(n.image.name[:6],n.image.packed_file.data[:4].hex()) for n in ob.data.materials[0].node_tree.nodes if n.type=='TEX_IMAGE'])
    try:
        frame,dress=human(v,k)
        print('joints',str(list(map(tuples,frame.bind[:13]))))
        w=human_weights(ob,frame,dress)
        print('sums',np.max(np.abs(np.sum(w,axis=1)-1)),np.round(np.sum(w,axis=0)).astype(int).tolist())
    except Exception as e:print('Error',repr(e))
    ob.location.x=(i-(len(keys)-1)*.5)*.80
    for v in old:v.hide_set(False)
render(WD/'line.png',width=1750,height=540,scale=.80*len(keys),samples=4)
