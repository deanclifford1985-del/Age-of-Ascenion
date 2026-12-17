"""Prepare the Crown building kit. Geometry is centered on the reserved plot."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from rig import *
keys=['Crown-Camp','Crown-Shed']
if 'preview' in sys.argv or 'fixed' in sys.argv:
    reset()
    for j,k in enumerate(keys):
        old=list(bpy.context.scene.objects)
        bpy.ops.import_scene.gltf(filepath=str((WD/'Incoming'/(k+'.glb')).resolve()))
        ob=next(ob for ob in bpy.context.scene.objects if ob.type=='MESH' and ob not in old)
        ob.data.transform(ob.matrix_world)
        ob.matrix_world=Matrix.Identity(4)
        normalize(ob,0)
        print(k,tuples(np.ptp(points(ob),axis=0)))
        for i in range(4):
            view=ob.copy()
            bpy.context.collection.objects.link(view)
            view.location=((i-1.5)*1.54,.86 if j==0 else -.86,0)
            view.rotation_mode='XYZ';view.rotation_euler.z=math.radians(i*90)
        ob.hide_render=True
    render(WD/'Buildings.png',width=1570,height=710,scale=6.35,angle=38,samples=4)

else:
    for k in keys:
        reset()
        path=WD/'Incoming'/(k+'.glb')
        if not path.exists():path=Path('ArtSource/Crown')/(k+'.glb')
        ob=load_source(path)
        ob.name=k
        normalize(ob,-90)
        v=points(ob)
        # The same binary importer preserves the UV seams and PBR maps. The
        # renderer uses a MeshFilter, so no animation updates are required.
        frame=Frame()
        frame.add('Foundation',(0,0,0),-1)
        skin(ob,frame,np.ones((len(v),1)))
        export(k,ob,frame,(8200,2200))
        textures(k,ob)
        ob['SourceSHA256']=hashlib.sha256(path.read_bytes()).hexdigest()
        bpy.context.preferences.filepaths.save_version=0
        bpy.ops.wm.save_as_mainfile(filepath=str((ART/(k+'.blend')).resolve()),compress=True)
