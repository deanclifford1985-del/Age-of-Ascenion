"""Blender to Unity character pipeline. Run from the Unity project root in a fresh
background Blender process. One source per body, independent of equipment and title.
The bind convention is metres relative to character height. Unity uses +Z forward.
"""
import sys, math, struct, json, hashlib, shutil, os
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
import bpy, bmesh, numpy as np
from mathutils import Vector, Matrix
from studio import reset,load_source,render

WD=Path('Builds/Production')
OUT=Path('Assets/LivingSettlement/Resources/Workshop')
ART=WD/'Blender'
OUT.mkdir(exist_ok=True,parents=True)
ART.mkdir(exist_ok=True,parents=True)
def S(lo,hi,x):
    u=np.clip((x-lo)/(hi-lo),0,1)
    return u*u*(3-2*u)
def X(v): return (-v.x,v.z,-v.y)
def B(v): return Vector((-v[0],-v[2],v[1]))
def points(ob):return np.array([X(v.co) for v in ob.data.vertices])
def tuples(v):return tuple(round(float(x),4) for x in v)

def normalize(ob,heading=None):
    mesh=ob.data
    v=points(ob)
    if heading is None:
        axis=0 if np.ptp(v[:,0])<np.ptp(v[:,2]) else 2
        boot=v[v[:,1]<v[:,1].min()+np.ptp(v[:,1])*.05]
        shin=v[(v[:,1]<v[:,1].min()+np.ptp(v[:,1])*.20)&(v[:,1]>v[:,1].min()+np.ptp(v[:,1])*.14)]
        direction=1 if np.median(boot[:,axis])>np.median(shin[:,axis]) else -1
        heading=({1:90,-1:-90} if axis==0 else {1:0,-1:180})[direction]
    mesh.transform(Matrix.Rotation(math.radians(heading),4,'Z'))
    v=points(ob)
    h=np.ptp(v[:,1])
    off=Vector(((v[:,0].min()+v[:,0].max())*.5,v[:,1].min(),(v[:,2].min()+v[:,2].max())*.5))
    mesh.transform(Matrix.Scale(1/h,4)@Matrix.Translation(-B(off)))
    bm=bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000008)
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    loose=[v for v in bm.verts if not v.link_faces]
    if loose:bmesh.ops.delete(bm,geom=loose,context='VERTS')
    bm.to_mesh(mesh)
    bm.free()
    for p in mesh.polygons:p.use_smooth=True
    mesh.update()
    return heading

class Frame:
    def __init__(self):
        self.names=[];self.bind=[];self.parents=[]
    def add(self,n,p,parent):
        self.names.append(n);self.bind.append(Vector(p));self.parents.append(parent)
        return len(self.names)-1
    def index(self,n):return self.names.index(n)
    def bone(self,n):return self.bind[self.index(n)]

def human(v,name):
    # Joints follow transverse contours. Arms have open space on the medial side.
    # Keep long skirts on the pelvis with a soft response to both thighs.
    name=name.removeprefix('Grove-')
    dress=name.split('-')[0] in ['Gatherer','Nymph','Cleric','GroveTender','Dryad','Archmage','Druid','GroveWarden']
    female=(dress and not name.startswith(('Archmage','Druid','GroveWarden'))) or name.startswith(('SettlerF','RangerF','Elf','WoodElf','Sprite'))
    x,y,z=v.T
    def mid(t):
        return (np.percentile(t,10)+np.percentile(t,90))/2
    def axis(h,limit,default=0):
        q=z[(abs(y-h)<.025)&(abs(x)<limit)]
        return mid(q) if len(q)>10 else default
    def limb(s,h,edge):
        j=(abs(y-h)<.022)&(x*s>edge)
        if np.sum(j)<5:raise RuntimeError(f'Check limb {name} {s} {h}')
        return Vector((mid(x[j]),h,mid(z[j])))
    f=Frame()
    hip=.523 if female else .505
    shoulder=.784 if female else .748
    ht=.855 if female else .816
    sprite=name.startswith('Sprite')
    if sprite:hip,shoulder,ht=.475,.684,.743
    if name.startswith(('Dryad','GroveTender','WoodElfWarrior')):hip,shoulder,ht=.519,.755,.823
    if name.startswith(('Archmage','Druid')):hip,shoulder,ht=.525,.755,.823
    f.add("Pelvis",(0,hip,axis(hip,.09)),-1)
    f.add("Spine",(0,hip+.068,axis(hip+.068,.08)),0)
    f.add("Chest",(0,shoulder-.08,axis(shoulder-.08,.078)),1)
    f.add("Neck",(0,ht-.028,axis(ht-.028,.045)),2)
    f.add("Head",(0,ht,axis(ht+.026,.065)),3)
    for s,side in [(1,'R'),(-1,'L')]:
        so=Vector(((.089 if female else .111)*s,shoulder,axis(shoulder,.11)))
        elbow=limb(s,.587 if sprite else .638 if name.startswith(('Dryad','GroveTender','WoodElfWarrior')) else .655 if female else .625,.120 if female else .151)
        wrist=limb(s,.523 if sprite else .557 if name.startswith(('Dryad','GroveTender','WoodElfWarrior')) else .572 if female else .527,.19 if female else .23)
        fingers=limb(s,.49 if sprite else .505 if female else .455,.195 if female else .245)
        ankle=limb(s,.082,.021)
        knee=limb(s,.242,.025)
        knee.z=max(knee.z,.008)
        leg=Vector((s*min(.076,abs(knee.x)*.74),hip-.044,axis(hip-.04,.08)))
        foot=ankle.copy();foot.z+=.071;foot.y=.029
        i=f.add('UpperArm.'+side,so,2)
        f.add('Forearm.'+side,elbow,i)
        f.add('Hand.'+side,wrist,i+1)
        f.add('Fingers.'+side,fingers,i+2)
        f.add('Thigh.'+side,leg,0)
        f.add('Shin.'+side,knee,i+4)
        f.add('Foot.'+side,ankle,i+5)
        f.add('Toe.'+side,foot,i+6)
    return f,dress

def segment(v,a,b):
    axis=np.array(b)-a
    return ((v-a)@axis)/max(axis@axis,1e-8)

def human_weights(ob,f,dress,skirt=False):
    v=points(ob);x,y,z=v.T;ax=abs(x)
    hip=f.bind[0].y
    arm=f.bind[5].y
    neck=f.bind[3].y
    head=f.bind[4].y
    w=np.zeros((len(v),len(f.names)))
    # Right and left masks are independent of a character's role and body proportions.
    forewidth=np.mean([abs(f.bind[6].x),abs(f.bind[14].x)])
    wrist=np.mean([abs(f.bind[7].x),abs(f.bind[15].x)])
    minor=forewidth<.17
    cuts=[.34,.46,.54,.61,arm-.073,arm-.036,arm,arm+.04,arm+.07]
    widths=[wrist*.79,wrist*.775,wrist*.74,forewidth*.72,
            forewidth*.65,.105 if minor else .123,.095 if minor else .115,.105 if minor else .121,.15]
    border=np.interp(y,cuts,widths)
    blur=np.interp(y,[.56,.667,arm],[.009,.014,.043])
    short_hands=dress and arm>=.765
    cuff=S(.426 if short_hands else .314,.455 if short_hands else .353,y)
    hands=S(border-blur,border+blur,ax)*(1-S(arm+.01,arm+.08,y))*cuff
    legs=(1-hands)*(1-S(hip-.114 if dress else hip-.12,hip+.009,y))
    trunk=1-hands-legs
    t1=S(hip+.022,hip+.127,y);t2=S(arm-.12,arm-.012,y)
    t3=S(neck-.02,neck+.035,y);t4=S(head-.014,head+.032,y)
    w[:,0]=trunk*(1-t1);w[:,1]=trunk*t1*(1-t2)
    w[:,2]=trunk*t1*t2*(1-t3);w[:,3]=trunk*t1*t2*t3*(1-t4);w[:,4]=trunk*t1*t2*t3*t4
    for i,s in [(5,1),(13,-1)]:
        a,b,c,d,h,k,j,toe=[np.array(p) for p in f.bind[i:i+8]]
        a1=S(.76,1.22,segment(v,a,b))
        a2=S(.82,1.16,segment(v,b,c))
        a3=S(.8,1.19,segment(v,c,d))
        l1=S(k[1]+.047,k[1]-.038,y)
        l2=S(j[1]+.038,j[1]-.023,y)
        l3=S(toe[2]-.014,toe[2]+.028,z)
        parts=hands*(x*s>=0)
        w[:,i]=parts*(1-a1);w[:,i+1]=parts*a1*(1-a2)
        w[:,i+2]=parts*a1*a2*(1-a3);w[:,i+3]=parts*a1*a2*a3
        width=np.interp(y,[.20,.28,.4,.46],[.018,.041,.067,.08]) if dress else .034
        if skirt:
            # The hem is a single panel. The lower edge must never be selected
            # by fingers or bound to one shin because of a fold at its side.
            panel=S(.235,.304,y)*(1-S(.407,.485,y))
            width=width*(1-panel)+.167*panel
            l1*=1-panel
        part=legs*S(-width,width,x*s)
        w[:,i+4]=part*(1-l1);w[:,i+5]=part*l1*(1-l2)
        w[:,i+6]=part*l1*l2*(1-l3);w[:,i+7]=part*l1*l2*l3
    # Laplacian relaxation across connected geometry, never from arm to nearby pouch.
    pairs=np.array([e.vertices[:] for e in ob.data.edges])
    l,r=np.concatenate([pairs,pairs[:,::-1]]).T
    neighbours=np.bincount(l,minlength=len(v)).clip(1)
    for iteration in range(3):
        avg=np.zeros_like(w)
        np.add.at(avg,l,w[r])
        w=w*.62+avg*(.38/neighbours[:,None])
    return w

def select(ob):
    bpy.ops.object.select_all(action='DESELECT')
    ob.select_set(True)
    bpy.context.view_layer.objects.active=ob

def skin(ob,fr,w):
    assert np.min(w)>-.00001 and np.max(abs(w.sum(axis=1)-1))<.00001
    groups=[ob.vertex_groups.new(name=n) for n in fr.names]
    for vid,row in enumerate(w):
        ids=row.argsort()[::-1][:4]
        weights=row[ids]
        weights[weights<.003]=0
        weights/=weights.sum()
        for i,q in zip(ids,weights):
            if q>0:groups[i].add([vid],float(q),'REPLACE')

def armature(ob,f,name):
    data=bpy.data.armatures.new(name+' rig')
    arm=bpy.data.objects.new(name+' rig',data)
    bpy.context.collection.objects.link(arm)
    select(arm)
    bpy.ops.object.mode_set(mode='EDIT')
    bones=[]
    for i,(p,par,n) in enumerate(zip(f.bind,f.parents,f.names)):
        b=data.edit_bones.new(n)
        b.head=B(p)
        b.tail=B(f.bind[i+1]) if i+1<len(f.names) and f.parents[i+1]==i else B(p)+Vector((0,0,.033))
        if (b.tail-b.head).length<.0001:b.tail=b.head+Vector((0,0,.025))
        if par>=0:b.parent=bones[par]
        bones.append(b)
    bpy.ops.object.mode_set(mode='OBJECT')
    data.display_type='STICK'
    ob.parent=arm
    ob.modifiers.new('Pose','ARMATURE').object=arm
    return arm

def reduce(ob,n):
    m=ob.copy()
    m.data=ob.data.copy()
    bpy.context.collection.objects.link(m)
    select(m)
    if len(ob.data.polygons)>n:
        collapse=m.modifiers.new('Quadric','DECIMATE')
        collapse.use_collapse_triangulate=True
        collapse.ratio=n/len(ob.data.polygons)
        bpy.ops.object.modifier_apply(modifier=collapse.name)
    m.data.update()
    return m

def write_lod(file,ob,frame):
    # Blender stores texture coordinates per corner. Split UV seams but retain
    # the smoothed geometry normal on both sides of the seam.
    m=ob.data
    m.calc_loop_triangles()
    stream=bytearray()
    lookup={}
    indices=[]
    uv=m.uv_layers.active.data
    groups=[frame.index(g.name) for g in ob.vertex_groups]
    for tri in m.loop_triangles:
        for li in reversed(tri.loops):
            vi=m.loops[li].vertex_index
            uv0=tuple(uv[li].uv)
            key=(vi,*uv0)
            if key not in lookup:
                v=m.vertices[vi]
                entries=sorted(((g.weight,groups[g.group]) for g in v.groups if g.weight>0),reverse=True)
                entries=(entries+[(0,0)]*4)[:4]
                ws,bs=zip(*entries)
                total=sum(ws)
                if total<=0:raise ValueError('Missing skin weights')
                lookup[key]=len(lookup)
                stream+=struct.pack('<8f4B4f',*X(v.co),*X(v.normal),*uv0,*bs,*(w/total for w in ws))
            indices.append(lookup[key])
    file.write(struct.pack('<II',len(lookup),len(indices)))
    file.write(stream)
    file.write(np.array(indices,dtype='<u4').tobytes())
    return len(lookup),len(indices)//3

def export(name,ob,fr,limits=(7200,1850)):
    with (OUT/(name+'.aoa')).open('wb') as file:
        file.write(struct.pack('<4sII',b'AOR1',len(fr.names),len(limits)+1))
        for n,p,b in zip(fr.names,fr.parents,fr.bind):
            label=n.encode('ascii')
            file.write(struct.pack('<B',len(label))+label+struct.pack('<i3f',p,*b))
        counts=[write_lod(file,ob,fr)]
        for target in limits:
            lod=reduce(ob,target)
            counts.append(write_lod(file,lod,fr))
            mesh=lod.data
            bpy.data.objects.remove(lod,do_unlink=True)
            bpy.data.meshes.remove(mesh)
    print(name,'triangles',*[x[1] for x in counts],'uv splits',*[x[0] for x in counts])
    return counts

def textures(name,ob):
    # Keep source PBR maps packed at full size in the Blender file. Downsample
    # texture data using Blender's color-space-aware filtering for the game.
    for node in ob.data.materials[0].node_tree.nodes:
        if node.type!='TEX_IMAGE':continue
        im=node.image
        normal=im.name.startswith('Normal')
        packed=im.name.startswith('ORM')
        size=512 if packed else 1024 if normal else 2048
        path=OUT/(name+('_n' if normal else '_orm' if packed else '_d')+'.jpg')
        tex=im.copy()
        tex.scale(size,size)
        tex.file_format='JPEG'
        tex.filepath_raw=str(path.resolve())
        tex.save(quality=95)
        bpy.data.images.remove(tex)

def smooth(ob,w,n=3):
    pairs=np.array([e.vertices[:] for e in ob.data.edges])
    l,r=np.concatenate([pairs,pairs[:,::-1]]).T
    neighbours=np.bincount(l,minlength=len(w)).clip(1)
    for i in range(n):
        avg=np.zeros_like(w)
        np.add.at(avg,l,w[r])
        w=w*.60+avg*(.4/neighbours[:,None])
    return w/w.sum(axis=1,keepdims=True).clip(1e-6)

def tree(ob,name):
    v=points(ob);x,y,z=v.T
    ax=abs(x)
    ancient='Ancient' in name
    final=name.endswith('IV')
    iron='Guardian' in name
    pelvis,shoulder,fore,wrist,brow=(.45,.65,.507,.394,.723) if final else (
        (.393,.594,.487,.361,.645) if ancient else (.485,.693,.531,.398,.777) if iron else (.454,.626,.501,.374,.689))
    f=Frame()
    cz=.046 if ancient else .006
    f.add('Pelvis',(0,pelvis,cz),-1)
    f.add('Spine',(0,pelvis+.049,cz),0)
    f.add('Chest',(0,shoulder-.044,cz),1)
    f.add('Neck',(0,brow-.05,cz+.02),2)
    f.add('Head',(0,brow,cz+.055),3)
    for s,d in [(1,'R'),(-1,'L')]:
        a=f.add('UpperArm.'+d,(s*(.149 if ancient else .118),shoulder,cz+.01),2)
        f.add('Forearm.'+d,(s*.244,fore,cz+.016),a)
        f.add('Hand.'+d,(s*.296,wrist,cz+.044),a+1)
        f.add('Fingers.'+d,(s*.312,wrist-.084,cz+.058),a+2)
        f.add('Thigh.'+d,(s*.071,pelvis-.013,cz),0)
        f.add('Shin.'+d,(s*.121,.234,cz+.03),a+4)
        f.add('Foot.'+d,(s*.164,.067,cz-.011),a+5)
        f.add('Toe.'+d,(s*.164,.021,cz+.084),a+6)
    f.add('Canopy',(0,brow,-.029),2)
    w=np.zeros((len(x),len(f.names)))
    canopy=S(brow-.042,brow+.056,y)*S(.084,.006,z)
    canopy=np.maximum(canopy,S(brow+.026,brow+.115,y))
    canopy=np.maximum(canopy,S(.212,.286,ax)*S(shoulder-.01,shoulder+.05,y))
    edge=np.interp(y,[.16,.265,wrist,fore,shoulder],[.244,.222,.184,.162,.13])
    upper=S(edge-.021,edge+.03,ax)*S(.136,.202,y)*(1-S(shoulder+.006,shoulder+.074,y))
    arm=upper*(1-canopy)
    # Do not bind the bark beard and ceremonial tabard to the legs.
    lower=(1-S(pelvis-.087,pelvis+.015,y))*S(.013,.07,ax)
    lower=np.maximum(lower,1-S(.06,.19,y))
    leg=(1-arm-canopy)*lower
    trunk=1-arm-leg-canopy
    spine=S(pelvis-.01,pelvis+.061,y);chest=S(shoulder-.101,shoulder-.022,y)
    throat=S(brow-.09,brow-.021,y);head=S(brow-.056,brow+.016,y)
    w[:,0]=trunk*(1-spine);w[:,1]=trunk*spine*(1-chest)
    w[:,2]=trunk*spine*chest*(1-throat)
    w[:,3]=trunk*spine*chest*throat*(1-head)
    w[:,4]=trunk*spine*chest*throat*head
    w[:,21]=canopy
    for a,s in [(5,1),(13,-1)]:
        armSide=arm*(x*s>0);legSide=leg*S(-.018,.018,x*s)
        b=S(fore+.037,fore-.038,y);c=S(wrist+.032,wrist-.023,y);d=S(wrist-.062,wrist-.115,y)
        w[:,a]=armSide*(1-b);w[:,a+1]=armSide*b*(1-c)
        w[:,a+2]=armSide*b*c*(1-d);w[:,a+3]=armSide*b*c*d
        knee=S(.292,.197,y);foot=S(.105,.023,y)
        w[:,a+4]=legSide*(1-knee);w[:,a+5]=legSide*knee*(1-foot)
        w[:,a+6]=legSide*knee*foot
    return f,smooth(ob,w)

def centaur(ob,name):
    elder='Elder' in name
    v=points(ob);x,y,z=v.T;ax=abs(x)
    f=Frame()
    f.add('Pelvis',(0,.440,.112),-1)
    f.add('Spine',(0,.526,.310),0)
    f.add('Chest',(0,.638,.330),1)
    f.add('Neck',(0,.73,.317),2)
    f.add('Head',(0,.76,.339),3)
    def centre(h,arm,sign,front=True):
        q=(abs(y-h)<.023)&(x*sign>0)
        if arm:q&=(z>.185)&(ax>(.165 if h<.559 else .136))
        elif front:q&=(z>.13)
        else:q&=(z<.08)&(z>-.256)
        a=v[q]
        if not len(a):raise ValueError('Missing link at '+str(h))
        m=(np.percentile(a,12,axis=0)+np.percentile(a,88,axis=0))*.5
        return (m[0],h,m[2])
    for s,side in [(1,'R'),(-1,'L')]:
        a=f.add('UpperArm.'+side,(s*(.105 if elder else .089),.701,.306),2)
        f.add('Forearm.'+side,centre(.578,True,s),a)
        f.add('Hand.'+side,centre(.48,True,s),a+1)
        f.add('Fingers.'+side,centre(.435,True,s),a+2)
        f.add('Thigh.'+side,(s*.083,.40,.316),0)
        f.add('Shin.'+side,centre(.213,False,s),a+4)
        f.add('Foot.'+side,centre(.072,False,s),a+5)
        f.add('Toe.'+side,centre(.03,False,s),a+6)
    for s,side in [(1,'R'),(-1,'L')]:
        a=f.add('Hip.'+side,(s*.081,.399,-.085),0)
        f.add('Hock.'+side,centre(.211,False,s,False),a)
        f.add('Pastern.'+side,centre(.070,False,s,False),a+1)
        f.add('Hind hoof.'+side,centre(.037,False,s,False),a+2)
    f.add('Tail',(0,.526,-.182),0)
    f.add('Switch',(0,.388,-.286),29)
    f.add('Mane',(0,.761,.247),4)
    w=np.zeros((len(x),len(f.names)))
    width=np.interp(y,[.38,.48,.54,.64,.716],[.169,.164,.141,.102,.105] if elder else [.152,.146,.126,.094,.084])
    arms=S(width-.02,width+.029,ax)*S(.335,.40,y)*S(.155,.24,z)*(1-S(.682,.766,y))
    mane=(1-arms)*S(.58,.682,y)*S(.28,.128,z)
    tail=(1-arms-mane)*S(-.168,-.243,z)
    rest=1-arms-mane-tail
    legs=rest*S(.424,.286,y)
    trunk=rest-legs
    turn=S(.483,.603,y)*S(.124,.25,z)
    rib=S(.564,.678,y);neck=S(.7,.748,y);head=S(.73,.783,y)
    w[:,0]=trunk*(1-turn);w[:,1]=trunk*turn*(1-rib);w[:,2]=trunk*turn*rib*(1-neck)
    w[:,3]=trunk*turn*rib*neck*(1-head);w[:,4]=trunk*turn*rib*neck*head
    for a,s in [(5,1),(13,-1)]:
        arm=arms*(x*s>=0)
        b=S(.62,.534,y);c=S(.511,.448,y);d=S(.448,.40,y)
        w[:,a]=arm*(1-b);w[:,a+1]=arm*b*(1-c);w[:,a+2]=arm*b*c*(1-d);w[:,a+3]=arm*b*c*d
        leg=legs*S(-.026,.026,x*s)
        k=S(.25,.168,y);foot=S(.098,.048,y)
        fore=S(.03,.193,z)
        for j,m in [(a+4,leg*fore),(21 if s==1 else 25,leg*(1-fore))]:
            w[:,j]=m*(1-k);w[:,j+1]=m*k*(1-foot);w[:,j+2]=m*k*foot
    w[:,29]=tail*S(.293,.475,y);w[:,30]=tail-w[:,29];w[:,31]=mane
    return f,smooth(ob,w)

def mounted(ob,name):
    # A horse with an independent rider in the saddle. The rider's upper
    # body follows the seat, while the horse neck and reins follow the barrel.
    v=points(ob);x,y,z=v.T;ax=abs(x)
    paladin='Paladin' in name
    f=Frame()
    f.add('Barrel',(0,.467,0),-1)
    f.add('Seat',(0,.59,-.044),0)
    f.add('Chest',(0,.761,-.064),1)
    f.add('Neck',(0,.834,-.069),2)
    f.add('Head',(0,.883,-.057),3)
    def landmark(h,d,front):
        pick=(abs(y-h)<.017)&(x*d>.018)
        pick&=((z>.105) if front else ((z<-.052)&(z>-.38)))
        selected=v[pick]
        if len(selected)<4:raise ValueError('Check mounted leg at '+str(h))
        m=(np.percentile(selected,9,axis=0)+np.percentile(selected,91,axis=0))*.5
        return (m[0],h,m[2])
    for d,side in [(1,'R'),(-1,'L')]:
        a=f.add('UpperArm.'+side,(d*.087,.808,-.065),2)
        if d>0:
            f.add('Forearm.R',(.108,.745,.07),a)
            f.add('Hand.R',(.085,.799 if paladin else .774,.162),a+1)
            f.add('Fingers.R',(.079,.836 if paladin else .792,.209),a+2)
        else:
            f.add('Forearm.L',(-.125,.69,-.09),a)
            f.add('Hand.L',(-.092,.657,.061),a+1)
            f.add('Fingers.L',(-.083,.67,.11),a+2)
        f.add('Shoulder.'+side,(d*.077,.403,.222),0)
        f.add('Knee.'+side,landmark(.188,d,True),a+4)
        f.add('Fetlock.'+side,landmark(.066,d,True),a+5)
        f.add('Hoof.'+side,landmark(.022,d,True),a+6)
    for d,side in [(1,'R'),(-1,'L')]:
        a=f.add('Haunch.'+side,(d*.079,.393,-.193),0)
        f.add('Hock.'+side,landmark(.19,d,False),a)
        f.add('Pastern.'+side,landmark(.065,d,False),a+1)
        f.add('Hind hoof.'+side,landmark(.022,d,False),a+2)
    f.add('Tail',(0,.511,-.313),0)
    f.add('Switch',(-.046,.378,-.413),29)
    f.add('Crest',(0,.493,.177),0)
    f.add('Muzzle',(0,.72,.345),31)
    f.add('Mantle',(0,.785,-.144),2)
    for d,side in [(1,'R'),(-1,'L')]:
        f.add('Stirrup.'+side,(d*.147,.468,.037),1)
    w=np.zeros((len(x),len(f.names)))
    mantle=(S(-.124,-.233,z)*S(.467,.61,y)) if paladin else 0
    tail=S(-.30,-.38,z)*(1-mantle)
    barrel=1-tail-mantle
    legs=barrel*(1-S(.244,.359,y))
    rest=barrel-legs
    # Free hand sits just behind the mane in projection.
    handSpace=S(.017,.065,x)*S(.668,.745,y)*(1-S(.206,.273,z))
    crest=rest*S(.101,.223,z)*S(.389,.574,y)*(1-handSpace)
    muzzle=S(.284,.404,z)*S(.49,.588,y)
    w[:,31]=crest*(1-muzzle)
    w[:,32]=crest*muzzle
    w[:,33]=mantle
    w[:,29]=tail*S(.276,.442,y)
    w[:,30]=tail-w[:,29]
    rider=rest-crest
    boots=rider*S(.135,.17,ax)*S(.287,.348,y)*(1-S(.48,.59,y))
    rider-=boots
    upper=rider*S(.53,.643,y)
    w[:,0]=rider-upper
    arms=upper*np.maximum(S(.065,.115,ax)*(1-S(.789,.876,y)),handSpace)
    torso=upper-arms
    t=S(.637,.757,y);u=S(.771,.843,y);b=S(.824,.891,y)
    w[:,1]=torso*(1-t);w[:,2]=torso*t*(1-u)
    w[:,3]=torso*t*u*(1-b);w[:,4]=torso*t*u*b
    for i,d in [(5,1),(13,-1)]:
        w[:,34 if d>0 else 35]=boots*(x*d>=0)
        arm=arms*(x*d>=0)
        el=S(.024,.095,z) if d>0 else S(.766,.665,y)
        wr=S(.123,.176,z) if d>0 else S(.023,.077,z)
        tip=S(.187,.228,z) if d>0 else S(.074,.118,z)
        w[:,i]=arm*(1-el);w[:,i+1]=arm*el*(1-wr)
        w[:,i+2]=arm*el*wr*(1-tip);w[:,i+3]=arm*el*wr*tip
        leg=legs*S(-.02,.02,x*d)
        k=S(.24,.146,y);foot=S(.092,.036,y)
        front=S(-.015,.077,z)
        for j,m in [(i+4,leg*front),(21 if d==1 else 25,leg*(1-front))]:
            w[:,j]=m*(1-k);w[:,j+1]=m*k*(1-foot)
            w[:,j+2]=m*k*foot
    return f,smooth(ob,w)

def process(name):
    reset()
    path=WD/'Incoming'/(name+'.glb')
    if not path.exists():path=Path('ArtSource')/('Grove' if name.startswith('Grove-') else 'Crown')/(name+'.glb')
    ob=load_source(path)
    ob.name=name
    cavalry=name.startswith(('MountedKnight','RoyalPaladin'))
    horse='Centaur' in name or cavalry
    heading=normalize(ob,0 if horse else -90 if name.startswith('Grove-') else None)
    if cavalry:fr,w=mounted(ob,name)
    elif horse:fr,w=centaur(ob,name)
    elif 'Treewalker' in name or 'BarkGuardian' in name:fr,w=tree(ob,name)
    else:
        fr,dress=human(points(ob),name)
        w=human_weights(ob,fr,dress,name.startswith(('Gatherer','Grove-Gatherer','Grove-GroveTender','Cleric','Archmage','Grove-Druid','Grove-Nymph','Grove-GroveWarden','Grove-WoodElfWarrior')))
    skin(ob,fr,w)
    counts=export(name,ob,fr)
    textures(name,ob)
    arm=armature(ob,fr,name)
    arm['SourceSHA256']=hashlib.sha256(path.read_bytes()).hexdigest()
    arm['SourceYaw']=heading
    arm['LODs']=str(counts)
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str((ART/(name+'.blend')).resolve()),compress=True)
    return ob,arm,fr

if __name__=='__main__':
    for name in sys.argv[sys.argv.index('--')+1:]:
        process(name)
