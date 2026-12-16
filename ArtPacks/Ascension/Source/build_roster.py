import bpy, math, os, sys, json, random, numpy as np
from mathutils import Vector as V
from math import sin,cos,pi,sqrt
from pathlib import Path
base=Path(__file__).parent
out=base/'Ascension'
for d in ('Models','Source','Art','Rules'):
    (out/d).mkdir(exist_ok=True,parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
bpy.context.preferences.filepaths.save_version=0
colors='182039 303652 543222 8d5031 c07b42 eeba71 cb8421 ffd056 fff1a3 c3cedb f3f6ff 687992 132d78 1855ca 429afa 401754 8425ac ca60ee 174a48 23bfa8 8bffe2 b74636 f06c40 eca570 f3c397 873e2b b96840 552b28 33202a fcf0cf e1c17e ffe18a 376041 76b643 afd638 ae3467 f973aa 713429 9d6145 30212b 727afc c4f8ff 344660 6d377f 9eaece b47741 9888c8 eab0ff'.split()
ink,slate,dark,hide,wood,wheat,brass,gold,shine,iron,white,steel,navy,blue,sky,plum,purple,lilac,pine,jade,mint,red,fire,skin,peach,umber,tan,auburn,black,cream,straw,sun,leaf,lime,pear,berry,pink,bark,cedar,night,volt,ice,gun,iris,silver,oak,lav,lightpink=range(48)
# 8 x 6 shared gradient swatches, padded for texture filtering
a=np.zeros((768,1024,4),dtype=np.float32);Y,X=np.mgrid[:128,:128]
for i,c in enumerate(colors):
    rgb=np.array([int(c[k:k+2],16)/255 for k in (0,2,4)])
    ramp=.73+.39*Y/128+.035*np.cos((X-64)/28)+.012*np.sin(X*.46+Y*.21)
    a[(i//8)*128:(i//8+1)*128,(i%8)*128:(i%8+1)*128,:3]=np.clip(rgb*ramp[:,:,None],0,1)
a[:,:,3]=1
atlas=bpy.data.images.new('AscensionPalette',1024,768)
atlas.pixels.foreach_set(a.ravel());atlas.filepath_raw=str(out/'Models/AscensionPalette.png');atlas.file_format='PNG';atlas.save()
mat=bpy.data.materials.new('AscensionPalette');mat.use_nodes=True
nodes=mat.node_tree.nodes;tex=nodes.new('ShaderNodeTexImage');tex.image=atlas;tex.location=(-420,280)
bs=nodes.get('Principled BSDF');mat.node_tree.links.new(tex.outputs[0],bs.inputs['Base Color']);bs.inputs['Roughness'].default_value=.41
def reset():
    global verts,faces,uv,groups,bones,part,parts
    verts=[];faces=[];uv=[];groups={};bones={};part='Root';parts=[]
    bone('Root',(0,0,0),(0,0,.28),None)
def bone(name,start,end,parent='Root'):
    global part
    bones[name]=(start,end,parent);part=name
def patch(rows,c,wrap=False,cap=False,flip=False):
    k=len(verts);n=len(rows[0]);m=len(rows)
    for j,row in enumerate(rows):
        for i,p in enumerate(row):
            groups.setdefault(part,[]).append(len(verts))
            verts.append(tuple(p));uv.append(((c%8+.12+.76*i/(n-1))/8,(c//8+.14+.72*j/(m-1))/6))
    for j in range(m-1):
        for i in range(n if wrap else n-1):
            t=k+j*n+i;u=k+j*n+(i+1)%n
            f=(t,u,u+n,t+n);faces.append(f[::-1] if flip else f)
    if cap:
        faces.extend([tuple(range(k,k+n))[::-1],tuple(range(k+(m-1)*n,k+m*n))])
def loop(n):return [2*pi*i/n for i in range(n)]
def oval(p,r,c,n=16,m=10):
    x,y,z=p;rx,ry,rz=r
    patch([[(x+rx*cos(t)*cos(b),y+ry*sin(t)*cos(b),z+rz*sin(b)) for t in loop(n)] for b in np.linspace(-1.56,1.56,m+1)],c,True,True)
def lathe(x,y,rows,c,n=24,fold=0):
    patch([[(x+rx*cos(t)*(1+fold*cos(8*t)),y+ry*sin(t)*(1+fold*cos(8*t)),z) for t in loop(n)] for z,rx,ry in rows],c,True,True)
def tube(points,r,c,n=10):
    pts=list(map(V,points));R=r if isinstance(r,(tuple,list)) else [r]*len(pts);rows=[];u=None
    for i,p in enumerate(pts):
        axis=(pts[min(len(pts)-1,i+1)]-pts[max(i-1,0)]).normalized()
        if u is None:u=axis.orthogonal().normalized()
        v=axis.cross(u).normalized();u=v.cross(axis).normalized()
        rows.append([p+R[i]*(cos(t)*u+sin(t)*v) for t in loop(n)])
    patch(rows,c,True,True)
def rod(a,b,r,c,n=10):tube([a,b],r,c,n)
def rim(p,r,w,c,vertical=False,n=26):
    x,y,z=p
    pts=[(x+r*cos(t),y if vertical else y+r*sin(t),z+r*sin(t) if vertical else z) for t in loop(n)]
    tube(pts+[pts[0]],w,c,7)
def blade(a,b,width,c,depth=.025):
    a,b=V(a),V(b);d=b-a;u=d.cross(V((0,-1,0))).normalized();v=d.normalized().cross(u)
    patch([[a+d*f+u*width*w*cos(t)+v*depth*w*sin(t) for t in loop(6)] for f,w in [(0,.13),(.32,.95),(.55,1),(.8,.55),(1,.015)]],c,True,True)
def gem(p,r,c):
    x,y,z=p;lathe(x,y,[(z-r*1.55,.001,.001),(z-r*.2,r,r*.78),(z+r*.4,r*.89,r*.7),(z+r*1.55,.001,.001)],c,6)
def line(points,w,c):
    tube(points,w,c,7)
def star(x,y,z,r,c):
    for i in range(4):
        t=i*pi/4;d=r*(.66 if i%2 else 1)
        blade((x-d*sin(t),y,z-d*cos(t)),(x+d*sin(t),y,z+d*cos(t)),d*.155,c,.012)
def antler(x,y,z,s,k,c):
    def p(dx,dz):return (x+s*k*dx,y+k*.06*dz,z+k*dz)
    tube([p(0,0),p(.14,.09),p(.23,.23),p(.21,.38)],[.039*k,.03*k,.019*k,.001],c)
    for a,b,d,e in [(.11,.07,.09,.26),(.195,.18,.33,.31),(.22,.26,.16,.36)]:
        rod(p(a,b),p(d,e),(.021*k,.001),c)
def motif(x,y,z,k,c,nature):
    if nature:
        blade((x,y,z-.12*k),(x,y,z+.045*k),.045*k,c)
        for s in [-1,1]:antler(x,y,z,s,k*.43,c)
    else:star(x,y,z,k*.11,c)
def belt(z,rx,ry,c,h=.055,y=0,x=0):
    lathe(x,y,[(z-h*.5,rx*.97,ry*.97),(z-h*.35,rx,ry),(z+h*.35,rx,ry),(z+h*.5,rx*.97,ry*.97)],c)
def shoe(s):
    x=.148*s;y=-.075*s
    bone('Thigh'+str(s),(x,0,.92),(x,y-.035,.51),'Hip')
    tube([(x,0,.94),(x,0,.815),(x,y-.02,.63),(x,y-.035,.49)],[.103,.128,.11,.088],slate,14)
    bone('Boot'+str(s),(x,y-.035,.51),(x,y,.09),'Thigh'+str(s))
    tube([(x,y,.1),(x,y,.21),(x,y-.01,.35),(x,y-.035,.5)],[.087,.082,.105,.094],dark,16)
    belt(.428,.111,.113,hide,.08,y-.032,x)
    belt(.454,.113,.116,trim,.018,y-.032,x)
    oval((x,y-.063,.092),(.107,.18,.092),hide)
    oval((x,y-.065,.045),(.11,.185,.042),dark)
    if martial:
        oval((x,y-.101,.48),(.096,.062,.112),metal)
        blade((x,y-.086,.14),(x,y-.139,.48),.065,metal)
def cape(z,w,l,c,split=0):
    rows=[]
    for j in range(13):
        f=1-j/12
        rows.append([((w*(.64+.45*f))*t,.115+.315*f+.07*cos(3*pi*t)*f+.065*(1-t*t),z-l*f+.06*f*sin(3*pi*t)+split*f*max(0,1-abs(t)*4)) for t in np.linspace(-1,1,33)])
    patch(rows,c,flip=True);line(rows[0],.018,trim)
    for i in (0,-1):line([r[i] for r in rows],.013,trim)
def face(h):
    global part
    bone('Head',(0,0,h-.22),(0,0,h+.23),'Chest')
    oval((0,.017,h-.005),(.19,.177,.184),hair,24,16)
    lathe(0,-.038,[(h-.19,.065,.087),(h-.155,.126,.138),(h-.085,.167,.16),(h+.01,.186,.177),(h+.126,.18,.145),(h+.19,.12,.11)],flesh)
    for s in [-1,1]:
        oval((s*.171,-.029,h-.045),(.044,.04,.075),flesh)
        if nat:
            tube([(s*.147,-.01,h-.067),(s*.24,.005,h+.005),(s*.348,.05,h+.124)],[.055,.045,.002],flesh)
            oval((s*.218,-.031,h-.04),(.021,.017,.029),gold)
        x=.075*s
        oval((x,-.195,h-.017),(.041,.013,.018),cream)
        oval((x,-.204,h-.014),(.018,.009,.02),pine if nat else navy)
        oval((x,-.212,h-.014),(.01,.006,.014),ink)
        oval((x-.006,-.218,h-.006),(.005,.003,.006),white,8,5)
        tube([(s*.023,-.215,h+.02),(s*.095,-.203,h+.05),(s*.148,-.167,h+.04)],[.013,.022,.005],hair)
        if not martial:tube([(s*.15,-.097,h+.063),(s*.164,-.12,h+.01),(s*.154,-.133,h-.105)],[.026,.025,.004],hair)
    tube([(0,-.196,h+.02),(0,-.227,h-.052),(0,-.21,h-.063)],[.013,.032,.024],flesh)
    line([(-.046,-.196,h-.117),(0,-.201,h-.114),(.046,-.196,h-.117)],.007,auburn)
    if beard:
        for i in range(-3,4):
            t=i/3
            tube([(.138*t,-.14+.039*abs(t),h-.079),(.12*t,-.158,h-.164),(.063*t,-.216,h-(.41 if magic else .267)+abs(t)*.09)],[.044,.064,.003],hair)
        for s in [-1,1]:tube([(0,-.22,h-.094),(.06*s,-.217,h-.103),(.117*s,-.189,h-.154)],[.016,.029,.003],hair)
    else:
        for s in [-1,1]:
            tube([(.125*s,.085,h+.116),(.173*s,.1,h-.097),(.185*s,.084,h-.285),(.23*s,.06,h-.38)],[.08,.071,.041,.001],hair)
    if role not in ('Civilian','Lumberjack'):return
    if martial or magic:return
    for i in range(-2,3):
        x=i*.056
        tube([(x-.041,-.043,h+.205),(x,-.128,h+.16),(x+.054,-.183+.042*abs(i),h+.067+.015*abs(i))],[.053,.059,.002],hair)

def hat(h):
    if role in ('Civilian','Lumberjack'):
        oval((0,.018,h+.116),(.212,.191,.156),hair,20,14)
    if role in ('Melee','General','Elara','Thorn','Knight','Michael'):
        lathe(0,0,[(h+.053,.222,.222),(h+.137,.219,.211),(h+.227,.178,.177),(h+.28,.113,.118),(h+.299,.008,.008)],metal)
        belt(h+.074,.228,.227,trim,.042)
        for s in [-1,1]:
            blade((s*.145,-.159,h-.16),(s*.201,-.134,h+.135),.051,metal)
            if nat:antler(.122*s,-.006,h+.141,s,1.13 if hero else .83,gold)
            elif hero or leader:
                for i in range(3):
                    blade((s*.163,-.054,h+.045+i*.026),(s*(.34-i*.043),-.008,h+.229+i*.061),.046,shine if i%2 else gold)
        if not nat and role!='Michael':
            tube([(0,0,h+.248),(0,.023,h+.377),(0,.163,h+.428),(0,.344,h+.34),(0,.42,h+.16)],[.038,.063,.084,.071,.002],accent,16)
        if role in ['Melee','Knight']:
            oval((0,-.078,h-.005),(.203,.179,.068),ink)
            for sign in (-1,1):
                blade((sign*.031,-.259,h-.018),(sign*.147,-.202,h+.009),.009,sky)
            blade((0,-.252,h-.087),(0,-.229,h+.08),.028,trim)
            lathe(0,-.047,[(h-.18,.101,.156),(h-.099,.172,.193),(h-.043,.19,.192)],metal)
            for i in range(-2,3):rod((.041*i,-.242+.009*i*i,h-.06),(.035*i,-.233+.009*i*i,h-.121),.007,ink)
        gem((0,-.23,h+.072),.042,accent)
    elif role in ('Archer','Gatherer','Mira'):
        lathe(0,.01,[(h+.062,.225,.224),(h+.167,.215,.206),(h+.255,.141,.132),(h+.32,.013,.012)],team)
        for s in [-1,1]:
            tube([(0,-.221,h+.06),(s*.147,-.168,h+.092),(s*.216,-.076,h-.052),(s*.198,-.054,h-.196)],[.024,.028,.029,.052],accent)
        for j in range(2):blade((.151,-.126,h+.135),(.292+j*.072,-.08,h+.455-j*.105),.052,mint if nat else cream)
    elif role in ('Farmer','Fisher'):
        rad=.375 if role=='Farmer' else .29
        lathe(0,0,[(h+.049,rad,.92*rad),(h+.077,rad,.92*rad),(h+.16,.2,.2),(h+.215,.17,.17),(h+.252,.062,.062)],straw if role=='Farmer' else team)
        belt(h+.145,.226,.221,team if role=='Farmer' else accent,.045)
        for i in range(4):blade((.11,-.2,h+.13),(.23+.045*i,-.171,h+.37-.055*i),.029,lime if nat else gold)
    elif magic or role=='Orin':
        if nat:
            for s in [-1,1]:
                antler(.1*s,0,h+.139,s,1.28 if hero else 1.03,brass)
                for i in range(4):blade((s*.066,-.115,h+.123),(s*(.156+i*.059),-.1,h+.389-i*.082),.058,lilac if i%2 else jade)
        else:
            lathe(0,0,[(h+.055,.298,.298),(h+.09,.279,.279),(h+.134,.219,.219),(h+.28,.152,.152),(h+.43,.085,.085),(h+.58,.004,.004)],team,32)
            rim((0,0,h+.072),.289,.017,gold)
        belt(h+.108,.225,.221,trim,.038)
        gem((0,-.223,h+.13),.048,accent)
        if hero:
            rim((0,0,h+.474),.25,.015,accent)
            for t in loop(6):gem((.25*cos(t),.25*sin(t),h+.48),.037,ice if not nat else lightpink)
    elif role in ('Builder','Miner'):
        lathe(0,0,[(h+.044,.25,.248),(h+.078,.251,.25),(h+.1,.207,.209),(h+.19,.185,.18),(h+.24,.099,.114)],brass if role=='Builder' else steel)
        belt(h+.1,.222,.222,team,.045)
        if role=='Miner':
            oval((0,-.218,h+.108),(.081,.037,.079),dark)
            oval((0,-.247,h+.108),(.061,.024,.059),sun)
    else:
        belt(h+.087,.214,.215,team,.068)
        if role=='Lumberjack':
            tube([(.112,.166,h+.094),(.252,.195,h+.06),(.309,.23,h-.112)],[.037,.051,.003],team)
    if nat and not magic and not martial:
        for i in range(3):blade((-.17,-.114,h+.111),(-.276-i*.041,-.091,h+.308-i*.063),.048,accent if i==0 else leaf)
def torso(Z):
    global part
    bone('Hip',(0,0,Z+.83),(0,0,Z+1.065))
    bottom=.225 if magic else (.55 if leader else .733)
    r=.372 if magic else .296
    lathe(0,0,[(Z+bottom,r,.89*r),(Z+bottom+.065,r,.878*r),(Z+.92,.235,.174),(Z+1.041,.206,.148)],secondary,32,.046)
    lathe(0,0,[(Z+bottom+.025,r+.004,.89*r+.005),(Z+bottom+.052,r+.004,.89*r+.005)],trim,32,.046)
    if magic:
        for i in range(7):
            t=i*pi/4
            blade((.372*sin(t),-.343*cos(t),Z+.285),(.282*sin(t),-.256*cos(t),Z+.698),.056,accent)
    bone('Chest',(0,0,Z+1.065),(0,0,Z+1.5),'Hip')
    lathe(0,0,[(Z+.965,.22,.163),(Z+1.09,.212,.153),(Z+1.29,.274,.2),(Z+1.4,.28,.164),(Z+1.473,.129,.12)],metal if martial else team,28)
    belt(Z+1.008,.241,.192,dark,.084)
    oval((0,-.192,Z+1.008),(.063,.019,.061),brass);gem((0,-.214,Z+1.012),.028,accent)
    if martial or magic or role=='Archer' or hero:
        cape(Z+1.429,.47 if leader or hero else .357,1.24 if leader or hero else (.814 if martial else .575),team,.23 if nat else 0)
    else:
        tube([(-.212,-.111,Z+1.423),(-.102,-.196,Z+1.31),(.108,-.169,Z+1.124),(.19,-.096,Z+1.04)],.034,hide)
        oval((-.19,-.145,Z+.94),(.08,.066,.106),hide)
        oval((-.19,-.199,Z+.976),(.08,.025,.042),wood)
        oval((-.19,-.225,Z+.972),(.014,.008,.015),gold)
    if role in ('Builder','Farmer','Miner','Lumberjack'):
        patch([[(x*w,-dep+.048*x*x,Z+z) for x in np.linspace(-1,1,11)] for z,w,dep in [(.663,.208,.274),(.877,.19,.195),(.956,.15,.18)]],hide if role!='Farmer' else cream)
    if magic:
        for s in [-1,1]:
            line([(s*.092,-.161,Z+1),(s*.104,-.211,Z+.793),(s*.131,-.256,Z+.576),(s*.165,-.305,Z+.244)],.012,gold)
        for j in range(3):gem((0,-.197-.022*j,Z+.89-.113*j),.028,gold)
    if role in ('Builder','Miner'):
        for x in (-.095,.095):
            rod((x,-.201,Z+.842),(x,-.229,Z+.73),.033,wood)
            belt(Z+.766,.042,.045,brass,.04,-.222,x)
    for s in (-1,1):
        if martial or magic:
            tube([(s*.211,-.094,Z+1.429),(s*.134,-.182,Z+1.34),(0,-.205,Z+1.202)],.018,trim)
        if nat:
            for i in range(3):
                blade((.14*s,-.113,Z+1.34),((.342+.053*i)*s,-.089,Z+1.563-i*.067),.067,purple if i==1 else jade)
    if martial or magic:motif(0,-.218,Z+1.296,.731,trim,nat)
    belt(Z+1.445,.216,.172,team,.088)
    belt(Z+1.472,.217,.174,trim,.014)
    gem((0,-.18,Z+1.417),.036,accent)
    face(Z+1.657);hat(Z+1.657)
def arm(s,Z):
    global part
    hand=V((s*.441,-.282,Z+1.12))
    if s<0:hand=V((s*.403,-.192,Z+.938))
    if role=='Civilian' or (s<0 and role in ('Farmer','Lumberjack','Miner','Gatherer','Fisher','Builder','Orin')):hand=V((s*.375,-.149,Z+.884))
    if s>0 and magic:hand=V((.531,-.24,Z+1.118))
    if s<0 and magic:hand=V((s*.53,-.31,Z+1.302))
    if role=='Archer' and s<0:hand=V((s*.365,-.312,Z+1.108))
    a=(s*.249,0,Z+1.367);e=(s*.386,-.027,Z+1.11)
    bone('Arm'+str(s),a,e,'Chest')
    tube([a,(s*.33,0,Z+1.287),e],[.102,.109,.075],team if martial else cream,14)
    oval((s*.299,0,Z+1.371),(.161,.196,.128) if martial else (.123,.137,.097),metal if martial else team,20)
    belt(Z+1.354,.169 if martial else .129,.191 if martial else .134,trim,.028,0,s*.299)
    if hero or leader:
        oval((s*.294,0,Z+1.437),(.176,.199,.096),trim,20)
        gem((s*.312,-.187,Z+1.424),.043,accent)
    bone('Forearm'+str(s),e,hand,'Arm'+str(s))
    a=V(e);delta=hand-a
    tube([a,a+delta*.42,a+delta*.85,hand],[.081,.089,.069,.055],metal if martial else hide,14)
    for f in [.28,.8]:rod(a+delta*f,a+delta*(f+.094),.093 if f<.5 else .076,trim)
    oval(hand,(.074,.068,.082),dark if martial else flesh)
    oval(hand+V((-s*.046,-.032,.023)),(.031,.041,.048),hide if martial else flesh)
    return hand

def shield(p):
    x,y,z=p;y-=.132;z+=.156
    for i,c in enumerate((trim,team,secondary)):
        size=[1,.895,.72][i]
        rows=[]
        for dz,w in [(-.418,.008),(-.282,.132),(-.09,.233),(.223,.263),(.315,.207),(.365,.013)]:
            rows.append([(x+t*w*size,y-.024*i+.059*t*t*size,z+dz*size) for t in np.linspace(-1,1,11)])
        patch(rows,c);line([r[0] for r in rows]+[r[-1] for r in rows[::-1]],.014,c)
    motif(x,y-.082,z+.021,1.76,white if not hero else shine,nat)
    for s in [-1,1]:oval((x+s*.175,y-.031,z+.177),(.023,.016,.023),gold)
def bow(p):
    x,y,z=p;y-=.055
    for s in [-1,1]:
        tube([(x,y,z),(x+.126,y,z+s*.225),(x+.125,y,z+s*.441),(x-.016,y,z+s*.641),(x+.031,y,z+s*.742)],[.028,.046,.034,.021,.007],brass if nat else wood)
        rod((x-.016,y,z+s*.641),(x-.205,y,z),.006,cream,6)
        blade((x+.114,y,z+s*.368),(x+.229,y,z+s*.539),.043,accent)
        gem((x+.094,y,z+s*.478),.042,gold)
    rod((x,y,z-.106),(x,y,z+.106),.039,dark)
def staff(p):
    x,y,z=p;z+=.824;x+=.092
    tube([(x-.1,y,.055),(x-.092,y,z-.824),(x,y,z)],[.026,.032,.045],dark)
    for t in [.085,z-.214,z-.107]:
        dx=-.1 if t<.1 else -.092*(z-t)/.824
        rod((x+dx,y,t),(x+dx,y,t+.068),.049,gold)
    for s in [-1,1]:
        tube([(x,y,z-.136),(x+s*.121,y,z+.012),(x+s*.151,y,z+.17),(x+s*.109,y,z+.284)],[.044,.039,.022,.002],gold)
        if nat:antler(x+s*.051,y,z-.074,s,.86,wood)
    gem((x,y,z+.122),.089,mint if nat else (ice if hero else fire))
    if hero:
        rim((x,y,z+.13),.202,.014,trim,True)
        if not nat:line([(x+.036,y-.09,z+.36),(x-.065,y-.09,z+.121),(x+.063,y-.09,z+.133),(x-.049,y-.09,z-.073)],.02,volt)
def pack(z):
    x,y=0,.235
    lathe(x,y,[(z+.884,.126,.122),(z+1.122,.198,.155),(z+1.397,.222,.195)],wood,20)
    for i in range(7):belt(z+.92+i*.073,.15+.013*i,.132+.012*i,dark if i%2 else straw,.02,y,x)
    for j,t in enumerate(loop(11)):
        oval((x+.156*cos(t),y+.137*sin(t),z+1.417+.024*sin(4*t)),(.064,.063,.063),red if j%2 else berry)
        blade((x+.131*cos(t),y+.132*sin(t),z+1.42),(x+.29*cos(t),y+.24*sin(t),z+1.61),.051,lime)
def gear(p):
    x,y,z=p;y-=.041
    if role=='Archer':bow(p)
    elif magic:staff(p)
    elif role in ('Knight','General','Thorn'):
        top=z+1.373
        rod((x,y,.34),(x,y,top),.027,dark)
        gem((x,y,top),.072,trim)
        rod((x-.09,y,top-.121),(x+.614,y,top-.121),.022,gold)
        rows=[[(x+.025+.531*t,y+.067*sin(t*6+f),top-.135-.743*f+.163*f*abs(t*2-1)) for t in np.linspace(0,1,20)] for f in np.linspace(1,0,15)]
        patch(rows,team);line(rows[0],.02,gold)
        for i in (0,-1):line([r[i] for r in rows],.013,gold)
        motif(x+.296,y-.09,top-.426,1.61,cream,nat)
    elif role in ('Melee','Elara','Michael'):
        d=V((.374,0,.928));a=V((x,y,z));u=V((d.z,0,-d.x))
        rod(a-d*.218,a+d*.217,.036,dark)
        gem(a-d*.225,.056,gold)
        tube([a+.094*d-.172*u,a+.145*d,a+.094*d+.172*u],[.017,.049,.017],gold)
        length=1.159 if hero else .918
        patch([[a+d*t+u*w*cos(b)+V((0,.035,0))*sin(b) for b in loop(4)] for t,w in [(.16,.052),(.222,.091),(length-.18,.066),(length,.001)]],white,True,True)
        rod(a+d*.21+V((0,-.036,0)),a+d*(length-.136)+V((0,-.027,0)),.012,accent)
    elif role=='Mira':
        rim((x,y,z+.147),.18,.024,brass,True)
        star(x,y-.011,z+.147,.162,shine)
        gem((x,y-.037,z+.147),.052,mint)
        rod((x,y,z-.18),(x,y,z+.006),.029,hide)
    elif role=='Fisher':
        tube([(x,y,z-.351),(x,y,z),(x+.135,y,z+.712),(x+.36,y,z+1.109),(x+.661,y,z+1.208)],[.031,.029,.021,.014,.006],wood)
        rod((x+.66,y,z+1.21),(x+.67,y,z+.313),.004,cream)
        oval((x+.67,y,z+.319),(.044,.045,.084),fire)
        rim((x,y-.037,z+.14),.07,.018,gold,True)
    elif role=='Gatherer':
        lathe(x,y,[(z-.36,.111,.103),(z-.16,.188,.166)],wheat)
        rim((x,y,z-.16),.17,.018,dark)
        line([(x+.167*cos(t),y,z-.162+.165*sin(t)) for t in np.linspace(0,pi,21)],.013,wood)
        for t in loop(7):oval((x+.092*cos(t),y+.085*sin(t),z-.142),(.055,.051,.05),berry if nat else red)
    elif role in ('Lumberjack','Builder','Miner','Farmer','Orin'):
        h=z+(.542 if role!='Farmer' else .784)
        rod((x,y,.148 if role in ('Farmer','Orin') else z-.398),(x,y,h+.065),.031,wood)
        if role=='Builder':
            tube([(x-.139,y,h),(x-.102,y,h),(x+.101,y,h),(x+.159,y,h)],[.096,.11,.11,.097],oak,12)
            for a in [-.09,.096]:rod((x+a,y,h),(x+a+.026,y,h),.117,brass,12)
        if role=='Miner':
            tube([(x-.344,y,h-.166),(x-.163,y,h-.019),(x,y,h),(x+.144,y,h-.019),(x+.34,y,h-.15)],[.002,.044,.055,.041,.002],iron,10)
        if role=='Lumberjack':
            for i in [-1,1]:
                tube([(x,y,h),(x+.116*i,y,h+.019),(x+.213*i,y,h+.037)], [.043,.068,.138],steel,8)
                rod((x+.212*i,y,h+.037),(x+.246*i,y,h+.04),(.142,.157),iron,8)
        if role=='Farmer':
            rod((x-.161,y,h-.25),(x+.161,y,h-.25),.024,brass)
            for a in [-.151,0,.151]:rod((x+a,y,h-.25),(x+a,y,h+.145),(.029,.008),wheat,8)
        if role=='Orin':
            rim((x,y,h),.194,.026,gold,True);star(x,y-.025,h,.169,shine)
        belt(h,.052,.052,trim,.116,y,x)
def horse(mounted):
    global part
    # Horse faces -Y. A centaur's torso rises at its withers.
    off=0 if mounted else .373
    bone('Barrel',(0,off+.371,1),(0,off-.369,1.06))
    oval((0,off,1.002),(.327,.691,.343),cedar,26,14)
    for s in (-1,1):
        for j in [-1,1]:
            x=s*.181;y=off+j*.407;f=s*j*.115
            part='Barrel';oval((x,y,1.016),(.18,.309,.323),cedar)
            nm='Leg%d.%d'%(s,j);k=(x,y+f+j*.074,.541)
            bone(nm,(x,y,1.023),k,'Barrel')
            tube([(x,y,1.061),(x,y,.839),k],[.126,.133,.063],cedar)
            bone('Pastern'+nm,k,(x,y+f,.073),nm)
            tube([k,(x,y+f,.24),(x,y+f-.026,.091)],[.072,.048,.071],bark)
            oval((x,y+f-.059,.078),(.083,.119,.076),black)
            rod((x,y+f,.204),(x,y+f,.271),.064,brass)
        part='Barrel'
        oval((s*.291,off+.003,1.045),(.055,.354,.264),team)
        line([(s*.325,off-.23,.961),(s*.349,off,.803),(s*.331,off+.24,.945)],.025,gold)
    tube([(0,off+.509,1.179),(0,off+.817,.997),(.061,off+.867,.619),(.137,off+.982,.401)],[.075,.115,.106,.003],secondary)
    if mounted:
        tube([(0,-.435,1.062),(0,-.566,1.326),(0,-.74,1.65)],[.264,.22,.152],wood,16)
        tube([(0,-.69,1.666),(0,-.866,1.603),(0,-1.069,1.387)],[.147,.166,.097],cedar,16)
        for s in [-1,1]:
            blade((s*.076,-.736,1.701),(s*.118,-.73,1.913),.056,cedar)
            oval((s*.138,-.899,1.619),(.024,.032,.031),ink)
            line([(s*.131,-.688,1.71),(s*.17,-.811,1.549),(s*.091,-1.079,1.392)],.022,gold)
            line([(s*.162,-.81,1.556),(s*.222,-.44,1.281),(s*.344,-.158,1.52)],.016,dark)
            oval((s*.348,-.032,1.19),(.091,.202,.159),blue)
            oval((s*.364,-.111,.999),(.094,.139,.127),dark)
        for i in range(8):blade((0,-.376-i*.045,1.23+i*.062),(0,-.19-i*.052,1.429+i*.054),.091,navy)

def tree():
    global part
    for s in (-1,1):
        bone('Rootfoot'+str(s),(s*.27,0,1.43),(s*.54,0,.14))
        for i in [-1,0,1]:
            tube([(s*.24,0,1.48),(s*.451,.125*i,.789),(s*.539,.159*i,.24),(s*(.688+.174*i),-.284+.41*i,.04)],[.18,.141,.126,.01],bark if i==0 else oak)
        bone('Bough'+str(s),(s*.342,0,2.157),(s*1.114,0,1.562))
        tube([(s*.291,0,2.137),(s*.739,0,2.19),(s*1.105,0,1.535),(s*1.319,-.183,1.143)],[.281,.292,.173,.163],cedar,14)
        oval((s*.748,0,2.153),(.369,.387,.231),team)
        belt(2.102,.374,.386,gold,.048,0,s*.748)
        for i in range(4):
            tube([(s*1.301,-.214,1.203),(s*(1.105+.134*i),-.306,.938),(s*(1.039+.144*i),-.401,.781+.079*i)],[.082,.059,.005],wood)
        for i in [0,1,2]:
            blade((s*.401,-.138,1.92),(s*(.859+.145*i),-.172,2.69-.198*i),.143,gold if i==0 else bark)
    bone('Chest',(0,0,1.12),(0,0,2.4))
    lathe(0,0,[(.99,.49,.344),(1.439,.383,.324),(2.074,.689,.383),(2.371,.459,.35),(2.967,.339,.29)],cedar,24,.109)
    for t in loop(11):
        tube([(.514*cos(t),.351*sin(t),1.044),(.411*cos(t+.246),.327*sin(t+.246),1.536),(.685*cos(t),.384*sin(t),2.12),(.85*cos(t),.473*sin(t),2.81)],[.037,.061,.088,.006],bark)
    oval((0,-.343,1.921),(.393,.098,.338),team)
    motif(0,-.473,1.951,2.31,cream,True)
    bone('Head',(0,0,2.24),(0,0,3.213),'Chest')
    for s in [-1,1]:
        antler(.11*s,-.303,2.52,s,1.764,gold)
        blade((s*.025,-.427,2.402),(s*.233,-.401,2.52),.046,mint)
        tube([(s*.046,-.42,2.511),(s*.238,-.393,2.661),(s*.58,-.267,2.704)],[.047,.092,.003],wood)
    for i in range(-3,4):blade((.078*i,-.344,2.39),(.061*i,-.38,2.065+.045*abs(i)),.074,oak)
    for i in range(27):
        t=2.39996*i;r=sqrt(i/27)
        x=1.064*r*cos(t);y=.722*r*sin(t);z=3.394-.519*r
        if i%2==0:rod((0,0,2.39),(x,y,z),(.115,.04),bark)
        oval((x,y,z),(.35,.266,.171),[iris,purple,lilac,berry][i%4],12,8)
        for j in range(4):
            t2=t+j*1.57
            blade((x,y,z+.09),(x+.374*cos(t2),y+.291*sin(t2),z+.035),.092,[lilac,pink,purple,lightpink][j])
def wings():
    for s in [-1,1]:
        bone('Wing'+str(s),(s*.137,.18,1.37),(s*.924,.24,2.02),'Chest')
        for j in range(3):
            for i in range(9):
                f=i/8;start=(s*(.145+.389*f),.237-j*.059,1.309+.454*f)
                end=(s*(.584+.81*f-.201*j),.41-j*.074,.441+1.943*f+.189*j*(1-f))
                blade(start,end,.141-.012*j,[silver,white,cream][j],.044)
        line([(s*.155,.051,1.37),(s*.354,.075,1.774),(s*.711,.078,2.067),(s*.986,.074,2.341)],.033,gold)
    rim((0,.118,1.872),.391,.023,shine,True)
    for t in loop(12):gem((.393*cos(t),.118,1.872+.393*sin(t)),.026,gold)
def assemble(name):
    global part,role,nat,team,secondary,accent,trim,metal,flesh,hair,hero,magic,martial,leader,beard
    reset();faction,role=name.split('_');nat=faction=='Grove'
    hero=role in ['Elara','Orin','Mira','Thorn','Michael','Ilyon']
    magic=role in ['Caster','Orin','Ilyon']
    leader=role in ['Knight','General','Thorn','Elara']
    martial=leader or role in ['Michael','Melee']
    team,secondary,accent=(purple,plum,jade) if nat else (blue,navy,sky)
    if role=='Thorn':team,secondary,accent=plum,jade,mint
    if role=='Michael':team,secondary,accent=white,cream,sky
    if role=='Mira':team,secondary,accent=pine,navy,sun
    if role=='Orin':team,secondary,accent=navy,volt,ice
    if role=='Ilyon':team,secondary,accent=plum,iris,mint
    trim=gold if hero or martial or magic else (mint if nat else wheat)
    metal=gold if hero or leader else (iris if nat else iron)
    idx=names.index(name);flesh=[peach,tan,skin,umber][idx%4];hair=[black,auburn,straw,dark][idx%4]
    if nat:hair=cream if idx%2 else straw
    if magic or role=='General':hair=white
    beard=role in ['Orin','Lumberjack','Miner','General','Caster','Fisher'] and not nat
    mounted=role=='Knight';centaur=nat and role in ('Melee','General','Thorn')
    z=.45 if mounted else (.294 if centaur else 0)
    if role=='Treewalker':tree()
    else:
        torso(z)
        if mounted or centaur:horse(mounted)
        else:
            for s in [-1,1]:shoe(s)
        if role in ['Gatherer','Mira']:part='Chest';pack(z)
        if role=='Lumberjack':
            part='Chest'
            for i in range(3):
                y=.21+.092*(i%2)
                h=1.24+.129*i
                rod((-.355,y,h-.13),(.349,y,h+.151),.086,bark,12)
                for k in (-.224,.166):
                    rod((k,y,h+.4*k),(k+.038,y,h+.4*k+.016),.091,brass,12)
                rod((.344,y,h+.149),(.359,y,h+.156),.075,wheat,12)
                rod((-.369,y,h-.136),(-.352,y,h-.13),.075,straw,12)
        if role=='Builder':
            part='Chest'
            for i in (0,1):
                x=-.211+.144*i
                rod((x+.136,.236,.884),(x-.119,.23,1.71-.096*i),.062,cream,14)
                rod((x,.233,1.299-.048*i),(x-.028,.233,1.394-.048*i),.071,team,14)
                rim((x-.119,.23,1.71-.096*i),.038,.009,oak)
        if role=='Fisher':
            part='Chest'
            rim((-.223,.196,1.52),.212,.018,wheat,True)
            for i in range(8):
                t=i*pi/4
                tube([(-.223+.209*cos(t),.196,1.52+.209*sin(t)),(-.223+.137*cos(t),.362,1.44+.124*sin(t)),(-.223,.405,1.304)],.008,cream,5)
            rod((-.223,.2,1.312),(.123,.218,.825),.023,wood)
        if role=='Miner':
            part='Chest'
            lathe(0,.223,[(.913,.137,.101),(1.396,.183,.164)],gun,8)
            belt(1.393,.19,.17,brass,.039,.223)
            for i in range(4):gem((.118*cos(i*1.57),.225+.09*sin(i*1.57),1.424),.081,gold if i%2 else iron)
        if role=='Archer':
            part='Chest'
            for j in range(3):
                blade((-.15,.11,1.74),(-.304-j*.048,.231,2.028-.061*j),.044,cream if j%2 else team)

        if role=='Archer':
            part='Chest'
            rod((-.144,.25,.893),(.254,.168,1.573),(.087,.119),dark)
            for i in range(5):
                x=.215+.036*i
                rod((x,.176,1.554),(x+.135,.127,1.791+.025*(i%2)),.012,wood,6)
                blade((x+.076,.127,1.703),(x+.163,.127,1.863),.031,trim)
        h=arm(1,z);gear(h)
        h=arm(-1,z)
        if martial and role!='Knight':shield(h)
        if magic:
            oval(h+V((0,0,.158)),(.096,.096,.096),mint if nat else (ice if hero else fire))
            rim(h+V((0,0,.158)),.137,.01,accent)
        if role=='Michael':wings()
        if role=='Thorn':
            part='Head'
            for s in [-1,1]:
                for j in range(6):
                    blade((s*.088,.041,z+1.798),(s*(.19+.062*j),.096,z+2.336-.069*j),.074,[jade,mint,pine][j%3],.032)
            part='Barrel'
            for j in range(7):
                blade((0,.714,1.236),((j-3)*.13,1.043,1.717-.058*abs(3-j)),.092,jade if j%2 else mint)
            part='Forearm1'
            for j in range(7):
                t=j*2*pi/7
                blade((.438,-.318,z+2.475),(.438+.19*sin(t),-.318,z+2.475+.19*cos(t)),.057,mint,.019)
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update()
    obj=bpy.data.objects.new(name,mesh);sc.collection.objects.link(obj);mesh.materials.append(mat)
    u=mesh.uv_layers.new(name='Atlas')
    ids=np.empty(len(mesh.loops),dtype=np.int32);mesh.loops.foreach_get('vertex_index',ids)
    u.data.foreach_set('uv',np.array(uv,dtype='f')[ids].ravel())
    mesh.polygons.foreach_set('use_smooth',np.array([len(f)==4 for f in faces],dtype=bool))
    rig=bpy.data.objects.new(name+'_Rig',bpy.data.armatures.new(name+'_Rig'));sc.collection.objects.link(rig)
    bpy.context.view_layer.objects.active=rig;rig.select_set(True);bpy.ops.object.mode_set(mode='EDIT')
    for key,(a,b,parent) in bones.items():
        bn=rig.data.edit_bones.new(key);bn.head=a;bn.tail=b
        if parent:bn.parent=rig.data.edit_bones[parent]
    bpy.ops.object.mode_set(mode='OBJECT')
    for k,g in groups.items():obj.vertex_groups.new(name=k).add(g,1,'REPLACE')
    obj.parent=rig;obj.modifiers.new('Pose','ARMATURE').object=rig
    rig.data.display_type='STICK';rig.show_in_front=False
    return obj,rig
roles=['Civilian','Lumberjack','Gatherer','Farmer','Fisher','Builder','Miner','Melee','Archer','Caster','General']
names=[f+'_'+r for f in ('Crown','Grove') for r in roles]+['Crown_Knight','Grove_Treewalker','Crown_Elara','Crown_Orin','Grove_Thorn','Grove_Ilyon','Free_Mira','Free_Michael']

def setup():
    sc.render.engine='CYCLES';sc.cycles.samples=5;sc.cycles.max_bounces=2;sc.cycles.use_denoising=True
    sc.view_settings.view_transform='AgX';sc.view_settings.look='AgX - Medium High Contrast'
    sc.render.film_transparent=True
    sc.world=bpy.data.worlds.new('World');sc.world.color=(.355,.401,.523)
    cam=bpy.data.objects.new('Hero cam',bpy.data.cameras.new('View'));sc.collection.objects.link(cam);sc.camera=cam;cam.data.type='ORTHO'
    for p,energy,color,size in [((-4,-4,6),485,(1,.86,.68),4),((4,-3,4),176,(.65,.8,1),5),((1,2,4),540,(1,.88,.65),3)]:
        light=bpy.data.lights.new('Softbox','AREA');light.energy=energy;light.color=color;light.shape='DISK';light.size=size
        obj=bpy.data.objects.new('Light',light);sc.collection.objects.link(obj);obj.location=p;obj.rotation_euler=(V((0,0,1))-V(p)).to_track_quat('-Z','Y').to_euler()
def render(name,rig,high=False):
    cam=sc.camera
    d=V((.43,-1,.39 if not high else 1.43)).normalized()
    cam.rotation_euler=(-d).to_track_quat('-Z','Y').to_euler()
    q=cam.rotation_euler.to_matrix().transposed()
    pts=np.array([tuple(q@V(p)) for p in verts])
    center=(pts.min(0)+pts.max(0))/2
    cam.location=q.transposed()@V(center)+d*10
    cam.data.ortho_scale=max(2.73,1.13*max(np.ptp(pts,axis=0)[:2]))
    sc.render.resolution_x=sc.render.resolution_y=256 if high else 720
    sc.render.resolution_percentage=100
    sc.render.filepath=str(out/'Art'/(name+('_RTS' if high else '')+'.png'))
    bpy.ops.render.render(write_still=True)
def run():
    args=sys.argv[sys.argv.index('--')+1:]
    setup();manifest=[]
    for i,name in enumerate(names):
        if args and name not in args and 'export' not in args and 'all' not in args:continue
        bpy.ops.object.select_all(action='DESELECT')
        obj,rig=assemble(name)
        print('MODEL',name,len(verts),flush=True)
        obj.select_set(True)
        if 'export' in args or 'all' in args or 'repair' in args:
            bpy.ops.export_scene.fbx(filepath=str(out/'Models'/(name+'.fbx')),use_selection=True,add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',path_mode='RELATIVE',use_mesh_modifiers=False)
        manifest.append(dict(id=name,triangles=sum(len(f)-2 for f in faces),joints=len(bones),height=round(max(p[2] for p in verts),2)))
        if 'export' not in args or role in ('Lumberjack','Miner','Builder','Fisher','Archer','Orin','Caster','Ilyon'):
            render(name,rig);render(name,rig,True)
        obj.hide_render=True;rig.location=((i%6-2.5)*3.75,(i//6)*4,0)
    if 'all' in args or 'export' in args:
        for o in sc.objects:o.hide_render=False
        atlas.pack()
        (out/'Models/manifest.json').write_text(json.dumps(manifest,indent=2))
        bpy.ops.object.select_all(action='DESELECT')
        bpy.ops.wm.save_as_mainfile(filepath=str(out/'Source/Ascension.blend'),compress=True)
run()
