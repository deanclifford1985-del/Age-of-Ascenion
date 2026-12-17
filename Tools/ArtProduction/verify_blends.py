"""Reopen the editable sources in a factory Blender instance. Never save them."""
import csv
from hashlib import sha256
from pathlib import Path
import struct
import bpy

ROOT = Path(__file__).resolve().parents[2]
CACHE = ROOT / 'Builds/Production'
RUNTIME = ROOT / 'Assets/LivingSettlement/Resources/Workshop'


def require(value, message):
    if not value:
        raise RuntimeError(message)


def verify(path):
    name = path.stem
    bpy.ops.wm.open_mainfile(filepath=str(path), load_ui=False, use_scripts=False)
    objects = list(bpy.context.scene.objects)
    meshes = [ob for ob in objects if ob.type == 'MESH']
    arms = [ob for ob in objects if ob.type == 'ARMATURE']
    suffix = 'Grove' if name.startswith('Grove-') else 'Crown'
    source = ROOT / 'ArtSource' / suffix / (name + '.glb')
    assembly = name.startswith(('Trebuchet-', 'Catapult-')) or name == 'Crown-B01'
    fixed = name in ('Crown-Shed', 'Crown-Camp')
    require(len(arms) == (0 if fixed else 1), name + ' armature count')
    require(len(meshes) == (3 if assembly else 1), name + ' mesh count')
    require(not bpy.data.libraries, name + ' linked data')
    images = set()
    for ob in meshes:
        require(len(ob.data.vertices) and len(ob.data.polygons), name + ' empty mesh')
        require(ob.data.uv_layers.active and ob.data.materials, name + ' missing UVs or materials')
        require(all(v.groups for v in ob.data.vertices), name + ' unweighted vertex')
        for mat in ob.data.materials:
            for node in mat.node_tree.nodes:
                if node.type == 'TEX_IMAGE':
                    image = node.image
                    require(image and image.packed_file, name + ' unpacked texture')
                    require(min(image.size) > 0, name + ' unreadable texture')
                    images.add(image.name)
    require(len(images) >= 3, name + ' expected base color, normal and material data')
    if not assembly:
        digest = sha256(source.read_bytes()).hexdigest()
        require(any(ob.get('SourceSHA256') == digest for ob in objects), name + ' input mismatch')
    bones = len(arms[0].data.bones) if arms else 0
    if arms:
        rigged = [ob for ob in meshes if any(mod.type == 'ARMATURE' and mod.object == arms[0]
                                             for mod in ob.modifiers)]
        require(len(rigged) == 1, name + ' expected one skinned source mesh')
        require(all(b.name in rigged[0].vertex_groups for b in arms[0].data.bones),
                name + ' missing bone groups')
    runtime = RUNTIME / (name + '.aoa')
    with runtime.open('rb') as f:
        magic, count, lod = struct.unpack('<4sII', f.read(12))
        require(magic == b'AOR1' and lod == 3 and count == max(bones, 1), name + ' runtime header')
        for i in range(count):
            joint = f.read(f.read(1)[0]).decode('ascii')
            f.read(16)
            if arms:
                require(joint in arms[0].data.bones, name + ' missing ' + joint)
    return (name, len(meshes), bones, len(images), lod, sha256(path.read_bytes()).hexdigest(),
            sha256(runtime.read_bytes()).hexdigest())


if __name__ == '__main__':
    files = sorted((CACHE / 'Blender').glob('*.blend'))
    require(files and {f.stem for f in files} == {p.stem for p in RUNTIME.glob('*.aoa')},
            'Regenerate missing Blender sources in a clean export directory')
    rows = [verify(p) for p in files]
    with (CACHE / 'BlenderAudit.csv').open('w', encoding='utf-8', newline='') as out:
        writer = csv.writer(out, lineterminator='\n')
        writer.writerow(['Asset', 'Meshes', 'Bones', 'Packed textures', 'Runtime LODs',
                         'Blender SHA256', 'Unity AOR1 SHA256'])
        writer.writerows(rows)
    print('VERIFIED', len(rows), 'files,', sum(row[2] > 0 for row in rows), 'armatures,',
          sum(row[3] for row in rows), 'packed textures')
