"""Inspect delivered assets in a fresh background process without modifying the user's scene."""
import sys, bpy, numpy as np
from pathlib import Path

for path in sys.argv[sys.argv.index('--')+1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(Path(path).resolve()))
    for obj in bpy.context.scene.objects:
        print("NODE",obj.name, obj.type, tuple(round(v,3) for v in obj.dimensions))
        if obj.type!='MESH':continue
        verts=np.array([tuple(obj.matrix_world@v.co) for v in obj.data.vertices])
        print("MESH",len(verts),len(obj.data.polygons),len(obj.data.uv_layers),len(obj.data.materials),len(obj.vertex_groups))
        lo=verts.min(axis=0); hi=verts.max(axis=0)
        print("BOUNDS",lo,hi)
        for m in obj.data.materials:
            print("IMAGES",m.name,[(n.image.name,tuple(n.image.size),n.image.colorspace_settings.name) for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image])
        norm=(verts-(lo+hi)*.5)/(hi[2]-lo[2])
        norm[:,2]+=.5
        for h in [.02,.1,.2,.3,.4,.5,.6,.7,.8,.9,.98]:
            q=norm[abs(norm[:,2]-h)<.015]
            if len(q):
                print(h, "xz range",np.around(q.min(0)[:2],3),np.around(q.max(0)[:2],3))
