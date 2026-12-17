"""Crown wheelwright kit for B01 and the two Crown siege rows.

Run through Blender with --background --factory-startup --python wheelwright.py
-- B01 Catapult Trebuchet. The profile, binding and three mesh resolutions are
authored together. Each machine uses one shared procedural material atlas.
"""
import sys, math, struct
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from rig import WD,OUT,ART,Frame,B,write_lod,armature
from studio import reset,render
from math import pi,sin,cos,sqrt
import bpy,numpy as np
from mathutils import Vector

OAK,PINE,WALNUT,END,STEEL,IRON,GOLD,BRONZE,BLUE,IVORY,ROPE,LEATHER,SLATE,GEM,LAMP,NAVY=range(16)
# Colors in display space. Swatches are repeated by UV island, never per object.
recipes=[(0xac632f,.56,0),(0xe89b50,.54,0),(0x693520,.61,0),(0xe0a563,.59,0),
         (0xa8adba,.34,.74),(0x464357,.48,.69),(0xffb624,.27,.78),(0xa56330,.37,.67),
         (0x2353b8,.79,0),(0xffebc5,.69,0),(0xc8894c,.74,0),(0x7c3e20,.57,0),
         (0x8e8390,.86,.08),(0x2493ed,.15,.27),(0xffe887,.27,.05),(0x182e69,.73,0)]

def material(create):
    name='Crown-Workshop'
    if create:
        # Bake longitudinal oak fibres, end grain, coarse canvas, hammered metal
        # and cut stone at a common texel density, in Blender's data blocks.
        n=512
        v,u=np.mgrid[0:n,0:n].astype(np.float32)/n
        rng=np.random.default_rng(83)
        atlas=np.ones((4*n,4*n,4),dtype=np.float32)
        normal=atlas.copy()
        surface=atlas.copy()
        for i,(tint,rough,metal) in enumerate(recipes):
            x=u-.485;y=v-.516
            noise=rng.normal(size=x.shape).astype('f')
            n1=sum(np.sin(u*k*3.7+np.cos(v*k*1.8)+k*.23)*np.cos(v*k*2.3-u*k*.7) for k in [2,5,7,19,41])*.2
            r=np.hypot(x*1.07,y)+.012*n1
            light=1+.095*n1+.015*noise
            relief=.03*n1+.002*noise
            if i<=3:
                knot=np.exp(-98*((x+.13)**2+(y-.145)**2*.12))
                cut=53*(u+.016*np.sin(v*6+u*9)+.055*knot+.014*n1)+.24*np.sin(u*11)
                if i==END:cut=27*r
                fibre=.45*np.sin(cut*6.28)+.24*np.sin(cut*12.56)+.55*np.sin(cut*1.21)
                line=np.maximum(.0,np.sin(cut*2.35+np.sin(v*4)))**9
                light+=fibre*.095-.182*line-.06*knot+.094*np.sin(cut*.61+.6)
                relief+=.039*fibre-.048*line
            elif i in (GOLD,STEEL,IRON,BRONZE):
                scratch=(np.sin(u*376+v*277+n1*3)>.987)*np.maximum(0,n1)
                light+=.085*np.sin(v*5+.17*np.sin(u*6))+.064*scratch
                relief+=scratch*.021
            elif i in (BLUE,IVORY,NAVY,ROPE):
                weave=np.sin(u*606)*np.sin(v*613)
                light+=.04*weave-.15*np.abs(x)**1.3
                relief+=.005*weave
                if i==ROPE:
                    twist=np.sin((v*14-u*1.55)*6.28)
                    light+=.14*twist; relief+=.05*twist
            elif i==SLATE:
                light+=np.round(n1*5)*.059
                relief+=.165*n1
            elif i==LAMP:light+=.27*(1-r)
            # Padded UV rectangles prevent neighbouring swatches bleeding at range.
            sy,sx=divmod(i,4)
            cell=np.s_[sy*n:sy*n+n,sx*n:sx*n+n,:3]
            color=np.array([tint>>16,(tint>>8)&255,tint&255])/255
            srgb=np.clip(color[None,None,:]*light[...,None],0,1)
            atlas[cell]=np.where(srgb<=.04045,srgb/12.92,((srgb+.055)/1.055)**2.4)
            gy,gx=np.gradient(relief)
            norm=np.stack((-gx*2,-gy*2,np.ones_like(gy)),axis=-1)
            normal[cell]=.5+.5*norm/np.linalg.norm(norm,axis=2,keepdims=True)
            surface[cell]=np.stack((.925+.06*n1,rough+.067*n1+noise*.006,np.full_like(u,metal)),axis=-1)
        for code,data,res in (('d',atlas,2048),('n',normal,1024),('orm',surface,512)):
            path=OUT/(name+'_'+code+'.jpg')
            im=bpy.data.images.new(name+code,width=n*4,height=n*4,alpha=False,float_buffer=True)
            im.colorspace_settings.name='Linear Rec.709' if code=='d' else 'Non-Color'
            im.pixels.foreach_set(data.ravel())
            im.update()
            if res!=n*4:im.scale(res,res)
            im.file_format='JPEG'
            im.filepath_raw=str(path.resolve())
            im.save(quality=96)
            bpy.data.images.remove(im)
    mat=bpy.data.materials.new(name)
    mat.use_nodes=True
    nodes=mat.node_tree.nodes
    wire=mat.node_tree.links.new
    bs=next(n for n in nodes if n.type=='BSDF_PRINCIPLED')
    for j,code in enumerate(('d','n','orm')):
        src=nodes.new('ShaderNodeTexImage')
        src.image=bpy.data.images.load(str((OUT/(name+'_'+code+'.jpg')).resolve()))
        src.location=(-690,260-j*278)
        if code!='d':src.image.colorspace_settings.name='Non-Color'
        src.image.pack()
        if code=='d':wire(src.outputs[0],bs.inputs['Base Color'])
        if code=='n':
            g=nodes.new('ShaderNodeNormalMap');g.location=(-360,-68)
            wire(src.outputs[0],g.inputs['Color']);wire(g.outputs[0],bs.inputs['Normal'])
        if code=='orm':
            g=nodes.new('ShaderNodeSeparateColor');g.location=(-360,-335)
            wire(src.outputs[0],g.inputs[0])
            wire(g.outputs[1],bs.inputs['Roughness']);wire(g.outputs[2],bs.inputs['Metallic'])
    return mat

def V(x=0,y=0,z=0):return Vector((x,y,z))
X=V(1);Y=V(0,1);Z=V(0,0,1)

class Joinery:
    def __init__(self,name,fr,lod,rank):
        self.name=name
        self.f=fr
        self.verts=[];self.polys=[];self.uv=[];self.owner=[]
        self.j=0;self.lod=lod;self.r=rank
        self.near=lod==0;self.far=lod==2

    def face(self,p,c,normal,uv=None):
        if uv is None:
            uv=[(.01,.01),(.98,.01),(.98,.98),(.01,.98)][:len(p)]
        # A concave heraldic outline can start at a reflex corner. Use its
        # signed area to keep the entire lion facing out under Unity culling.
        area=sum(((p[i]-p[0]).cross(p[i+1]-p[0]) for i in range(1,len(p)-1)),V())
        if area.dot(normal)<0:
            p=p[::-1];uv=uv[::-1]
        start=len(self.verts)
        self.verts.extend(B(a) for a in p[::-1])
        self.polys.append(list(range(start,start+len(p))))
        self.owner.extend([self.j]*len(p))
        self.uv.extend([((c%4+.06+.88*u)*.25,(c//4+.06+.88*v)*.25) for u,v in uv[::-1]])

    def shell(self,a,b,profile,c,tip=None,guide=None,end=None):
        # Extrude a rectangular, chamfered, or circular cross section.
        d=(b-a).normalized()
        if guide is None:guide=Y if abs(d.y)<.95 else Z
        right=guide.cross(d).normalized()
        top=d.cross(right)
        def ring(center,loop):return [center+right*x+top*y for x,y in loop]
        aa=ring(a,profile)
        bb=ring(b,tip or profile)
        n=len(aa)
        for i in range(n):
            h=(i+1)%n
            self.face([aa[i],aa[h],bb[h],bb[i]],c,aa[i]+aa[h]-2*a)
        for center,loop,dir in [(a,aa,-d),(b,bb,d)]:
            if len(loop)==4:self.face(loop,end if end is not None else c,dir)
            else:
                radius=max((v-center).length for v in loop)
                uv=[((v-center).dot(right)*.48/radius+.5,(v-center).dot(top)*.48/radius+.5) for v in loop]
                self.face(loop,end if end is not None else c,dir,uv)

    def timber(self,a,b,w,c=OAK,h=None,guide=None,bevel=True):
        x=w*.5;y=(h or w)*.5
        k=min(x,y)*.19
        loop=[(-x,-y),(x,-y),(x,y),(-x,y)]
        if self.near and bevel:loop=[(-x+k,-y),(x-k,-y),(x,-y+k),(x,y-k),(x-k,y),(-x+k,y),(-x,y-k),(-x,-y+k)]
        self.shell(a,b,loop,c,guide=guide,end=END if c in (OAK,WALNUT,PINE) else c)

    def round(self,a,b,r,c,r2=None,n=10):
        def loop(radius):
            count=max(5,int(n*[1,.74,.50][self.lod]))
            return [(cos(i*2*pi/count)*radius,sin(i*2*pi/count)*radius) for i in range(count)]
        self.shell(a,b,loop(r),c,loop(r2 if r2 else r))

    def line(self,points,r,c,n=7):
        for a,b in zip(points,points[1:]):self.round(a,b,r,c,n=n)

    def finish(self,mat):
        mesh=bpy.data.meshes.new(self.name)
        mesh.from_pydata(self.verts,[],self.polys)
        mesh.update()
        assert len(mesh.loops)==len(self.uv)
        uv=mesh.uv_layers.new(name='Grain')
        uv.data.foreach_set('uv',np.asarray(self.uv,dtype=np.float32).ravel())
        ob=bpy.data.objects.new(self.name,mesh)
        bpy.context.collection.objects.link(ob)
        mesh.materials.append(mat)
        groups=[ob.vertex_groups.new(name=n) for n in self.f.names]
        for i,g in enumerate(groups):
            vertices=[j for j,b in enumerate(self.owner) if i==b]
            if vertices:g.add(vertices,1,'REPLACE')
        return ob

    def wheel(self,p,s,r,w,royal=False):
        # Spoked ash wheels, segmented felloes, continuous iron tire and hub.
        n=[28,16,10][self.lod]
        axis=X*s
        def radial(t):return Y*cos(t)+Z*sin(t)
        for i in range(n):
            a=radial(2*pi*i/n);b=radial(2*pi*(i+1)/n)
            def patch(r1,r2,lo,hi,c,normal):
                self.face([p+a*r1+axis*lo,p+b*r1+axis*lo,p+b*r2+axis*hi,p+a*r2+axis*hi],c,normal)
            patch(r,r,-w,w,IRON,a+b)
            patch(r*.682,r*.682,-w,w,WALNUT,-a-b)
            for d in (-1,1):
                patch(r*.682,r*.855,d*w,d*w,OAK if i%5 else PINE,axis*d)
                patch(r*.855,r,d*w,d*w,GOLD if royal and self.r==4 else STEEL,axis*d)
            if i%4==0 and self.near:
                c=p+a*r*.923+axis*w
                self.round(c,c+axis*.005,r*.047,BRONZE if not royal else GOLD,n=6)
        for i in range(8 if not self.far else 6):
            t=2*pi*i/(8 if not self.far else 6)
            normal=radial(t)
            self.timber(p+normal*r*.15,p+normal*r*.742,r*(.146 if not self.far else .218),
                        GOLD if royal else PINE,w*1.33,axis,False)
            if self.near and royal:
                self.round(p+normal*r*.22+axis*w,p+normal*r*.643+axis*w,r*.092,GOLD,.002,n=6)
        self.round(p-axis*w*1.4,p+axis*w*1.32,r*.34,WALNUT,n=12)
        self.round(p+axis*w*1.25,p+axis*w*1.86,r*.302,GOLD if royal else BRONZE,r*.213,12)
        self.round(p+axis*w*1.84,p+axis*w*2.07,r*.194,GEM if royal else IRON,r*.153,8)

    def shield(self,p,normal,w,royal=True,crest=True):
        # The same rampant lion as the civilian shoulder clasp, in relief.
        side=Y.cross(normal)
        def pos(x,y,z=0):return p+(x*side+y*Y+z*normal)*w
        for rad,z,c in [(1,0,GOLD if royal else IVORY),(.867,.017,BLUE)]:
            loop=[(-.50,.47),(-.427,.526),(.427,.526),(.50,.47),(.44,-.28),(.27,-.453),(0,-.596),(-.27,-.453),(-.44,-.28)]
            self.face([pos(x*rad,y*rad,z) for x,y in loop],c,normal,[(.5+x,.47+y*.78) for x,y in loop])
        if not crest:return
        def relief(loop,c=GOLD,z=.036):
            self.face([pos(x,y,z) for x,y in loop],c,normal,[(x+.5,y+.55) for x,y in loop])
        relief([(-.283,.222),(-.23,.258),(-.187,.333),(-.072,.32),(.019,.23),
                (.071,.026),(.093,-.069),(.19,-.216),(.127,-.331),(.031,-.305),(.066,-.253),
                (-.043,-.16),(-.127,-.19),(-.176,-.312),(-.289,-.294),(-.262,-.247),(-.23,-.229),
                (-.20,-.101),(-.078,-.029),(-.076,.016),(-.204,-.004),(-.323,.059),(-.312,.12),
                (-.202,.087),(-.146,.114),(-.216,.116),(-.279,.135),(-.25,.176),(-.183,.187)])
        relief([(-.15,.162),(-.271,.149),(-.335,.266),(-.317,.317),(-.274,.255),(-.239,.209),(-.108,.232)],GOLD,.040)
        if self.far:return
        tail=[pos(x,y,.05) for x,y in [(.037,-.082),(.182,-.008),(.297,.176),(.259,.286),(.16,.237)]]
        self.line(tail,w*.027,GOLD,6)
        relief([(.237,.244),(.138,.18),(.123,.311),(.186,.283)],GOLD,.055)
        relief([(-.198,.338),(-.23,.409),(-.16,.374),(-.14,.422),(-.104,.382),(-.039,.402),(-.056,.332)],GOLD,.048)
        relief([(-.199,.257),(-.148,.279),(-.166,.244)],IRON,.061)

    def barrel(self,p,r,h):
        n=[12,9,7][self.lod]
        for i in range(n):
            def pt(j,f):return p+Y*h*f+V(sin(j*2*pi/n),0,cos(j*2*pi/n))*r*(1-.159*abs(f*2-1))
            for a,b in [(0,.5),(.5,1)]:
                self.face([pt(i,a),pt(i+1,a),pt(i+1,b),pt(i,b)],OAK if i%4 else PINE,pt(i,0)-p)
        self.round(p+Y*h*.968,p+Y*h,r*.84,END,n=n)
        for a in ([.09,.31,.68,.89] if self.near else [.1,.86]):
            self.round(p+Y*h*a,p+Y*h*(a+.063),r*(1.05-.13*abs(a*2-1)),IRON,n=n)

    def pennant(self,p,h):
        self.round(p,p+Y*h,.009,WALNUT,.006)
        self.round(p+Y*h*.94,p+Y*(h+.037),.023,GOLD,.002,6)
        n=10 if not self.far else 4
        for i in range(n):
            def flag(t,k):
                return p+V(sin(t*8)*.019,h-.038-.088*k*(1-.52*t)+.025*sin(t*6),-.29*t)
            a=i/n;b=(i+1)/n
            for d in (-1,1):
                self.face([flag(a,0),flag(a,1),flag(b,1),flag(b,0)],BLUE,X*d)
        for i in range(2):self.round(p+Y*(h-.054-i*.065),p+Y*(h-.045-i*.065),.014,GOLD,n=7)

    def crate(self,p,r,h):
        self.timber(p,p+Y*h,r,OAK,r,bevel=False)
        for s in (-1,1):
            z=p+Z*r*.506*s
            self.timber(z-X*r*.427+Y*.021,z+X*r*.427+Y*(h-.021),.026,PINE,.014,Z,False)
            for t in (-1,1):
                j=z+X*r*.454*t
                self.timber(j,j+Y*h,.023,WALNUT,.018,Z,False)
            self.timber(p+X*r*s*.325+Y*h-Z*.52*r,p+X*r*s*.325+Y*h+Z*.52*r,.017,LEATHER,.013)

    def wagon(self):
        # B01. A traveling treasury, with its front at +Z and a storage hatch at the rear.
        for d in (-1,1):
            axle=V(0,.17,.33*d)
            self.round(axle-X*.361,axle+X*.361,.031,IRON)
            self.j=self.f.index('Front axle' if d==1 else 'Rear axle')
            for s in (-1,1):self.wheel(axle+X*.36*s,s,.17,.029)
            self.j=0
            a=V(.207*d,.227,0)
            self.timber(a-Z*.503,a+Z*.554,.069,WALNUT,.098)
            # Splayed shafts and straps with brass ferrules.
            c=a+Z*.501
            e=c+V(.029*d,-.183,.235)
            self.round(c,e,.021,OAK,.015)
            self.round(e,e+(e-c)*.08,.018,BRONZE)
        for i in range(10):
            z=Z*(i-4.5)*.099
            self.timber(z+Y*.283-X*.321,z+Y*.283+X*.321,.097,PINE if i%3 else OAK,.039)
        for d in (-1,1):
            side=X*d
            for i in range(4):
                p=V(.303*d,.318+i*.056)
                self.timber(p-Z*.482,p+Z*.492,.034,WALNUT if i==0 else PINE if i==3 else OAK,.054)
            for j in (-1,0,1):
                p=V(.326*d,.303,.444*j)
                self.timber(p,p+Y*.236,.04,WALNUT,.042)
                if self.far:continue
                for f in (.01,.178):
                    o=p+Y*f
                    self.timber(o,o+Y*.05,.049,BRONZE,.05)
                    self.round(o+Y*.025+side*.018,o+Y*.025+side*.03,.011,GOLD,n=6)
            self.shield(V(.353*d,.42,-.023),side,.24)
            for j in (-1,1):
                p=V(.31*d,.528,.461*j)
                self.round(p,p+Y*.049,.024,GOLD,.006,n=7)
            self.barrel(V(d*.201,.309,.297),.095,.203)
            self.crate(V(d*.146,.309,-.346),.208,.167)
        self.crate(V(0,.302,.283),.172,.125)
        # Dark space and canvas flaps inside two striped, barrel-vaulted hoops.
        for i in range(3):
            p=V(0,.336+i*.054,-.484)
            self.timber(p-X*.29,p+X*.29,.035,OAK,.05)
        for h in (.347,.437):
            self.timber(V(-.277,h,-.512),V(.277,h,-.512),.021,WALNUT,.031)
        for d in (-1,1):
            for i in range(3):
                p=V(.22*d,.328+i*.054,.47)
                self.timber(p-X*.082,p+X*.082,.033,OAK,.049)
        self.j=3
        n=[27,18,10][self.lod]; panels=9
        def arc(a,v,offset=0):
            t=(a-.5)*pi
            f=abs(sin(pi*v*panels))
            s=offset+.007*f
            return V((.339+s)*sin(t),.517+(.363+s)*cos(t)-.024*(1-abs(2*v-1)),(v-.5)*.932)
        for i in range(n):
            a=i/n;b=(i+1)/n
            normal=V(sin((a-.5)*pi),cos((a-.5)*pi))
            for j in range(panels):
                for k in range(2 if self.near else 1):
                    u=(j+(k*.5 if self.near else 0))/panels
                    v=u+(.5 if self.near else 1)/panels
                    self.face([arc(a,u),arc(b,u),arc(b,v),arc(a,v)],IVORY if j%2 else BLUE,normal)
                    if not self.far:self.face([arc(a,u,-.009),arc(b,u,-.009),arc(b,v,-.009),arc(a,v,-.009)],NAVY if j%2==0 else LEATHER,-normal)
        for v in ([0,2/9,4/9,7/9,1] if self.near else [0,1]):
            self.line([arc(i/n,v,.006) for i in range(n+1)],.013 if v in (0,1) else .006,
                      GOLD if v==0 or v==1 else LEATHER,n=6)
        for d in (-1,1):
            for j in range(9):
                x=.339*d;z=(j-4)*.932/9
                p=V(x,arc(0,(j+.5)/9).y,z)
                a=p-Z*.05;b=p+Z*.05;t=p-Y*(.054 if j%2 else .076)
                self.face([a,b,t],IVORY if j%2 else BLUE,X*d)
                if self.near:self.line([a,t,b],.004,GOLD,5)
            for s in (-1,1):
                p=V(.32*d,.517,.47*s)
                self.face([p,p+Y*.154-X*d*.057,p+Y*.262-X*d*.118,p-X*d*.065-Y*.055],BLUE,Z*s)
                if not self.far:self.line([p,p+Y*.14-X*d*.024,p+Y*.283-X*d*.155],.029,IVORY,8)
        self.j=0
        # Road lantern carried on a sprung bracket.
        p=V(-.277,.62,.44)
        self.line([p-Y*.13,p+Y*.139,p+Y*.125+Z*.146],.012,IRON)
        self.j=4
        p+=Z*.137+Y*.011
        self.round(p,p+Y*.106,.046,LAMP,.044,8)
        for d in (-1,1):self.round(p+X*.041*d,p+X*.041*d+Y*.11,.006,BRONZE,n=6)
        self.round(p-Y*.015,p,.035,BRONZE,.056,8)
        self.round(p+Y*.091,p+Y*.128,.064,BRONZE,.017,8)
        self.j=0
        self.pennant(V(.278,.49,-.431),.426)

def make(name,slot,rank,create,preview):
    reset()
    mat=material(create)
    f=Frame()
    f.add('Body',(0,0,0),-1)
    if slot=='B01':
        f.add('Front axle',(0,.17,.33),0)
        f.add('Rear axle',(0,.17,-.33),0)
        f.add('Hoops',(0,.52,0),0)
        f.add('Lamp',(-.277,.757,.577),0)
    else:
        from engines import siege_frame,siege
        siege_frame(f,slot)
    parts=[]
    counts=[]
    with (OUT/(name+'.aoa')).open('wb') as fp:
        fp.write(struct.pack('<4sII',b'AOR1',len(f.names),3))
        for n,p,b in zip(f.names,f.parents,f.bind):
            item=n.encode('ascii')
            fp.write(struct.pack('<B',len(item))+item+struct.pack('<i3f',p,*b))
        for lod in range(3):
            w=Joinery(name+' LOD '+str(lod),f,lod,rank)
            if slot=='B01':w.wagon()
            else:siege(w,slot)
            obj=w.finish(mat)
            parts.append(obj)
            counts.append(write_lod(fp,obj,f))
            obj.hide_render=lod>0
            obj.hide_set(lod>0)
    print(name,counts)
    arm=armature(parts[0],f,name)
    arm['Crown']=slot
    arm['Detail']=str(counts)
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str((ART/(name+'.blend')).resolve()),compress=True)
    if preview:render(WD/(name+'-bench.png'),880,690,(0,0,.43),1.92,16,-37,5)

if __name__=='__main__':
    args=sys.argv[sys.argv.index('--')+1:]
    bake='bake' in args or not (OUT/'Crown-Workshop_d.jpg').exists()
    for slot in args:
        if slot in ('bake','review'):continue
        if slot=='B01':make('Crown-B01',slot,1,bake,'review' in args)
        else:
            for i,label in enumerate(['I','II','III','IV']):
                make(slot+'-'+label,slot,i+1,bake and i==0,'review' in args and i in [0,3])
        bake=False
