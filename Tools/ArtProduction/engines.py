"""Crown-Siege rows 1 and 2. Model close, intermediate and far meshes
with a common wheelwright palette and articulated hardware. No combat logic."""
from wheelwright import V,X,Y,Z,OAK,PINE,WALNUT,END,STEEL,IRON,GOLD,BRONZE,BLUE,IVORY,ROPE,LEATHER,SLATE,GEM,LAMP,NAVY
from math import sin,cos,pi
from mathutils import Vector

def siege_frame(f,slot):
    if slot=='Catapult':
        f.add('Arm',V(0,.226,.252),0)
        f.add('Front axle',V(0,.14,.404),0)
        f.add('Rear axle',V(0,.14,-.377),0)
        f.add('Winch',V(0,.247,-.326),0)
        f.add('Pennant',V(0,.645,.248),0)
    elif slot=='Trebuchet':
        f.add('Arm',V(0,.789,0),0)
        f.add('Weight',V(0,.847,-.427),1)
        f.add('Sling',V(0,.683,.777),1)
        f.add('Winch',V(0,.212,-.041),0)
        f.add('Pennant',V(0,.86,0),1)
    else:raise ValueError(slot)

def stone(w,p,r):
    # Continuous broken contours keep the load distinct from a cast-iron ball.
    n=[11,8,6][w.lod]
    def at(j,k):
        a=j*2*pi/n+k*.31
        h=[-.98,-.6,.03,.642,.945][k]
        width=[.302,.835,.98,.858,.341][k]*(1+.061*cos(j*2*pi*3/n+2*k))
        return p+V(cos(a)*width,h+.079*sin(3*a+k),sin(a)*width*.963)*r
    for k in range(4):
        for j in range(n):
            a,b,c,d=at(j,k),at(j+1,k),at(j+1,k+1),at(j,k+1)
            w.face([a,b,c],SLATE,b-p);w.face([a,c,d],SLATE,d-p)
    for k in (0,4):
        loop=[at(i,k) for i in range(n)]
        w.face(loop,SLATE,Y*(k-2),[(.5+(a.x-p.x)/r,.5+(a.z-p.z)/r) for a in loop])

def wraps(w,a,b,radius,material=ROPE,turns=9):
    if not w.near:
        w.round(a,b,radius,material,n=10)
        return
    v=b-a
    width=v.length/turns
    axis=v.normalized()
    x=axis.cross(Y if abs(axis.y)<.85 else Z).normalized()
    z=axis.cross(x)
    sweep=[]
    n=turns*10
    for j in range(n+1):
        q=j*pi*.2
        sweep.append(a+v*(j/n)+(x*cos(q)+z*sin(q))*(radius-width*.31))
    w.line(sweep,width*.566,material,n=5)

def head(w,p,scale):
    # Cast lion's head for the last rank. The overlapping plates form the mane.
    def local(x,y,z=0):return p+V(x,y,z)*scale
    def lens(x,y,z,r,c,height):
        w.round(local(x,y,z),local(x,y,z+height),r*scale,c,r*.72*scale,8)
    lens(0,0,0,.47,GOLD,.25)
    if not w.far:
        for i in range(16):
            a=i*pi/8
            t=V(cos(a),sin(a),0)
            b=p+(t*.359+Z*.13)*scale
            end=p+(t*(.586+.081*cos(6*a))-Y*.063+Z*.161)*scale
            w.round(b,end,scale*.117,BRONZE if i%2 else GOLD,.004,7)
    for d in (-1,1):
        lens(.265*d,.235,.11,.158,GOLD,.081)
        lens(.174*d,-.095,.196,.154,GOLD,.118)
        lens(.147*d,.085,.24,.071,IRON,.029)
        if w.near:
            lens(.141*d,.087,.269,.033,GEM,.019)
            w.round(local(.038*d,.124,.31),local(.258*d,.19,.235),scale*.06,GOLD,.009)
    lens(0,-.083,.264,.12,BRONZE,.109)
    w.round(local(0,-.22,.254),local(0,-.506,.225),scale*.185,GOLD,.008)

def finial(w,p,r):
    w.round(p,p+Y*r*.371,r,GOLD,.72*r,8)
    w.round(p+Y*r*.35,p+Y*r*1.37,r*.728,GOLD,r*.093,6)
    if w.r==4 and not w.far:
        for i in range(5):
            a=i*2*pi/5
            n=V(sin(a),0,cos(a))
            w.round(p+n*r*.557,p+(n*1.052+Y*1.111)*r,.29*r,GOLD,.001,n=5)

def bolts(w,p,n,big=False):
    if w.far:return
    r=.026 if big else .015
    w.round(p,p+n*.013,r,GOLD if w.r>=3 else STEEL,r*.866,8)
    if w.near:w.round(p+n*.012,p+n*.016,r*.521,GEM if w.r==4 else IRON,n=6)

def catapult(w):
    r=w.r;rich=r>=3
    metal=GOLD if rich else STEEL
    for i in [2,3]:
        axle=w.f.bind[i]
        w.round(axle-X*.36,axle+X*.36,.034,IRON)
        w.j=i
        for d in (-1,1):w.wheel(axle+d*X*.349,d,.14,.037,rich)
        w.j=0
        w.timber(axle-X*.313+Y*.084,axle+X*.313+Y*.084,.085,OAK,.084)
    for d in (-1,1):
        side=X*d
        mid=side*.248+Y*.244
        w.timber(mid-Z*.502,mid+Z*.507,.089,WALNUT if r==4 else OAK,.104)
        w.timber(mid+Y*.051-Z*.483,mid+Y*.051+Z*.475,.092,PINE,.018)
        for z in [-.438,.449]:
            a=mid+Z*z
            w.timber(a-Z*.054,a+Z*.054,.109,STEEL if r<4 else GOLD,.13)
            bolts(w,a+side*.055,side)
            if r>=2 and not w.far:w.round(a+Y*.062,a+Y*.076,.025,metal,n=8)
        top=side*.191+V(0,.586,.217)
        for z in [-.023,.417]:
            a=mid+Z*z
            w.timber(a,top,.079,OAK,.095,side)
            if r>=2:
                w.timber(a.lerp(top,.079),a.lerp(top,.231),.091,metal,.108,side)
                bolts(w,a.lerp(top,.157)+side*.051,side)
        w.timber(top-Y*.056,top+Y*.066,.136,metal,.126)
        bolts(w,top+side*.068,side,True)
        w.shield(mid+V(0,-.045,-.172)+side*.066,side,.253,rich)
        if rich:
            finial(w,top+Y*.063,.046)
            w.shield(top+V(0,-.097,.118),Z,.124,True)
    bar=V(0,.586,.217)
    w.timber(bar-X*.267,bar+X*.267,.114,OAK if r<4 else PINE,.108)
    if rich:
        w.shield(V(0,.298,.537),Z,.262,True)
        if r==4:head(w,V(0,.364,.575),.206)
    if not w.far:
        wraps(w,V(-.159,.226,.252),V(.159,.226,.252),.053,ROPE,14)
    w.j=4
    m=w.f.bind[4]
    w.round(m-X*.321,m+X*.321,.033,WALNUT,n=12)
    wraps(w,m-X*.14,m+X*.14,.051,ROPE,11)
    for d in (-1,1):w.round(m+X*.279*d,m+X*.326*d,.048,metal,n=8)
    w.j=5
    w.pennant(w.f.bind[5]-Y*.035,.329)
    w.j=1
    root=w.f.bind[1];cup=V(0,.646,-.494)
    d=cup-root
    a=d.normalized()
    w.round(root-a*.091,cup,.053,OAK,.043,12)
    for i in [.054,.58,.884]:
        w.round(root+i*d,root+(i+.04)*d,.061,metal if i>.7 else LEATHER,n=9)
    wraps(w,root+d*.393,root+d*.533,.057)
    # Layered iron socket and open bowl with a gold lip at higher ranks.
    w.round(cup-Y*.094,cup-Y*.017,.052,WALNUT,.142,16)
    w.round(cup-Y*.032,cup+Y*.021,.14,BRONZE,.153,16)
    w.round(cup+Y*.012,cup+Y*.041,.154,metal,.15,16)
    stone(w,cup+Y*.051,.128)
    w.j=0

def trebuchet(w):
    r=w.r;royal=r>=3
    metal=GOLD if royal else STEEL if r==2 else BRONZE
    # Twin braced A frames, through-pinned feet and transverse bed.
    for d in (-1,1):
        p=X*.214*d
        w.timber(p-Z*.535+Y*.047,p+Z*.535+Y*.047,.103,OAK,.092)
        for s in (-1,1):
            base=p+Y*.082+Z*.379*s
            apex=p+Y*.798
            w.timber(base,apex,.072,PINE if r<4 else OAK,.09,X)
            if r>=2:
                for j in [.04,.536,.854]:
                    q=base.lerp(apex,j)
                    w.timber(q,base.lerp(apex,j+.094),.091,STEEL if j<.4 else metal,.11,X)
                    bolts(w,q+V(.058*d,.033,-s*.018),X*d)
                a=base-Y*.038+Z*.073*s
                w.timber(a-Z*.072,a+Z*.072,.128,metal,.088)
                if r>=3:w.timber(a-Z*.082-Y*.03,a+Z*.082-Y*.03,.158,IRON,.034)
            if r==4:
                end=base+Z*.067*s
                if s>0:head(w,end+Y*.056,.142)
                else:finial(w,end,.039)
                b=base.lerp(apex,.838)+Z*.047*s
                t=base.lerp(apex,.189)+Z*.062*s
                w.timber(b,t,.081,BLUE,.029,X)
                for k in (-1,1):w.line([b+X*.036*k,t+X*.036*k],.005,GOLD,6)
        mid=p+Y*.397
        w.timber(mid-Z*.197,mid+Z*.197,.069,WALNUT,.058)
        if r>=3:
            w.shield(p+X*.051*d+V(0,.365,.025),X*d,.251,True)
            w.shield(p+X*.051*d+V(0,.612,.012),X*d,.134,True)
        else:w.shield(p+X*.053*d+V(0,.343),X*d,.196,True)
        hub=p+Y*.79
        w.timber(hub+Z*.077,hub-Z*.077,.098,STEEL if r>=2 else OAK,.127)
        w.round(hub,hub+X*.084*d,.052,metal,.041,10)
        bolts(w,hub+X*.081*d,X*d,True)
        if r>=3:finial(w,hub+Y*.057,.045)
    for d in (-1,1):
        p=Y*.053+Z*.328*d
        w.timber(p-X*.329,p+X*.329,.076,WALNUT,.068)
        if not w.far:
            for k in (-1,1):
                q=p+X*.296*k
                w.timber(q-X*.036,q+X*.036,.091,metal,.081)
                bolts(w,q+X*.036*k,X*k)
    # Bearings tie the windlass to both sills.
    for d in (-1,1):
        base=V(.214*d,.053,-.041)
        w.timber(base,base+Y*.185,.059,WALNUT,.063)
        w.round(base+Y*.159,base+Y*.159+X*d*.056,.042,metal,.036,8)
        bolts(w,base+Y*.159+X*d*.056,X*d)
    w.j=4
    p=w.f.bind[4]
    w.round(p-X*.229,p+X*.229,.027,WALNUT)
    wraps(w,p-X*.091,p+X*.091,.045,ROPE,8)
    w.j=1
    front=w.f.bind[3];rear=w.f.bind[2]
    axis=(front-rear).normalized()
    w.round(rear-axis*.063,front+axis*.059,.055,OAK,.036,12)
    w.round(V(-.262,.789),V(.254,.789),.034,IRON)
    for k in [-.016,.033,.224,.317,.418,.61,.933,1.012]:
        p=rear.lerp(front,k)
        w.round(p-axis*.017,p+axis*.017,.064-.017*k,metal,.062-.018*k,10)
    if r>=3:
        w.round(front+axis*.054,front+axis*.145,.074,GOLD,.001,6)
        w.shield(front.lerp(rear,.386)+X*.061-Y*.112,X,.219,True)
        w.shield(front.lerp(rear,.386)-X*.061-Y*.112,-X,.219,True)
    if not w.far:wraps(w,rear.lerp(front,.712),rear.lerp(front,.797),.051)
    w.j=5
    w.pennant(w.f.bind[5]-Y*.046,.238)
    w.j=2
    # Suspended counterweight can pivot independently of the beam.
    box=rear-Y*.321
    for d in (-1,1):
        for k in (-1,1):
            w.timber(rear+X*.027*d,box+V(.132*d,.102,.093*k),.026,WALNUT)
        w.timber(box+X*.134*d-Y*.114,box+X*.134*d+Y*.115,.029,metal,.235)
        for j in [-.089,0,.094]:
            a=box+V(0,j,.123*d)
            w.timber(a-X*.153,a+X*.153,.025,metal if j!=0 else OAK,.029)
    w.timber(box-Y*.114,box+Y*.114,.251,SLATE,.214)
    if r>=3:
        for d in (-1,1):w.shield(box+X*.165*d,X*d,.162,True)
    w.j=3
    load=front+V(0,-.425,-.055)
    for d in (-1,1):
        a=front-axis*(.034 if d==1 else .209)
        b=load+V(.022*d,0,.092*d)
        w.line([a,b],.009,ROPE,7)
        if not w.far:wraps(w,a,a.lerp(b,.114),.015,ROPE,4)
        w.round(b,b+Y*.019,.011,metal,n=7)
    w.round(load-Y*.081,load-Y*.011,.046,LEATHER,.098,11)
    w.round(load-Y*.014,load,.101,metal,.098,11)
    stone(w,load,.072)
    w.j=0

def siege(w,slot):
    if slot=='Catapult':catapult(w)
    else:trebuchet(w)
