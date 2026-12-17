"""Local Blender look-development render. Use with --background --factory-startup."""
from pathlib import Path
import bpy, sys, math
from mathutils import Matrix,Vector
from math import pi, radians
def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)

def look(pos,focus):
    return (Vector(focus)-Vector(pos)).to_track_quat('-Z','Y').to_euler()

def render(path,width=1600,height=650,target=(0,0,.50),scale=2.93,angle=4,cam_angle=0,samples=4):
    sc=bpy.context.scene
    camera=bpy.data.cameras.new('Portrait orthographic')
    cam=bpy.data.objects.new('Inspection',camera)
    sc.collection.objects.link(cam)
    cam.location=Vector(target)+Vector((5*math.sin(radians(cam_angle)),-5*math.cos(radians(cam_angle)),5*math.sin(radians(angle))))
    cam.rotation_euler=look(cam.location,target)
    cam.data.type='ORTHO'
    cam.data.ortho_scale=scale
    sc.camera=cam
    world=bpy.data.worlds.new('Cloud bounce')
    world.use_nodes=True
    sc.world=world
    for node in world.node_tree.nodes:
        if node.type=='BACKGROUND':
            node.inputs[0].default_value=(.42,.50,.65,1)
            node.inputs[1].default_value=.69
    for pos,energy,color,radius in [((-2.8,-4,4.7),500,(1,.88,.73),3.6),((2.7,-2.2,2.8),195,(.78,.89,1),2.9),((1,1.9,2.2),300,(1,.86,.71),2.1)]:
        lamp=bpy.data.lights.new('Silk','AREA')
        lamp.energy=energy
        lamp.color=color
        lamp.shape='DISK'
        lamp.size=radius
        obj=bpy.data.objects.new(lamp.name,lamp)
        sc.collection.objects.link(obj);obj.location=pos
        obj.rotation_euler=look(pos,target)
    bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.001))
    floor=bpy.context.object
    m=bpy.data.materials.new('Studio clay')
    m.use_nodes=True
    next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED').inputs['Base Color'].default_value=(.125,.158,.19,1)
    floor.data.materials.append(m)
    sc.render.engine='CYCLES'
    sc.cycles.samples=samples
    sc.cycles.use_denoising=True
    sc.cycles.max_bounces=2
    sc.render.resolution_x=width;sc.render.resolution_y=height;sc.render.resolution_percentage=100
    sc.render.image_settings.file_format='PNG'
    sc.render.filepath=str(path.resolve())
    sc.view_settings.view_transform='AgX'
    try:sc.view_settings.look='AgX - Medium High Contrast'
    except TypeError:pass
    bpy.ops.render.render(write_still=True)

def load_source(source):
    bpy.ops.import_scene.gltf(filepath=str(Path(source).resolve()))
    objs=[ob for ob in bpy.context.scene.objects if ob.type=='MESH']
    assert len(objs)==1
    ob=objs[0]
    ob.data.transform(ob.matrix_world)
    ob.matrix_world=Matrix.Identity(4)
    return ob

if __name__=='__main__':
    for name in sys.argv[sys.argv.index('--')+1:]:
        reset()
        ob=load_source(Path('Builds/Production/Incoming')/(name+'.glb'))
        r=-90 if ob.dimensions.x<ob.dimensions.y else 0
        for i,(heading,x) in enumerate([(0,-1.08),(-48,-.31),(-100,.32),(180,1.06)]):
            v=ob.copy()
            bpy.context.collection.objects.link(v)
            v.location=(x,0,.5)
            v.rotation_mode='XYZ'
            v.rotation_euler.z=radians(heading+r)
        ob.hide_render=True
        render(Path('Builds/Production')/(name+'-raw.png'),width=1560,height=625,scale=3.01,samples=4)
