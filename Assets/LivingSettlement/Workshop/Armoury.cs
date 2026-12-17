using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
        static void Heraldry(Sculpt s,Part part,Costume c)
        {
            int r=c.rank;
            switch(part)
            {
                case Part.Sword:Sword(s,c);break;
                case Part.Shield:Shield(s,c);break;
                case Part.Banner:Standard(s,c);break;
                case Part.Tome:Book(s,r);break;
                case Part.Sun:Sun(s,r);break;
                case Part.Staff:Staff(s,c);break;
                case Part.Water:Lotus(s,r);break;
                case Part.Lance:Lance(s,r);break;
                case Part.Chamfron:Barding(s,c);break;
                case Part.Plume:CrownPiece(s,new Costume("Royal Guard",r));break;
                default:GroveTool(s,part,c);break;
            }
        }

        static void Sword(Sculpt s,Costume c)
        {
            int rank=c.rank;
            s.Band(-Y*.082f,Y*.076f,.013f,Hide);
            s.Bead(-Y*.09f,V(.024f,.03f,.021f),Gold);
            if(rank>=2)s.Oval(-Y*.09f+Z*.016f,.013f,c.grove?Jade:Blue);
            for(int d=-1;d<=1;d+=2)
            {
                s.Sweep(new[]{Y*.052f,V(d*.061f,.073f),V(d*.083f,.097f),V(d*.089f,.111f)},
                    new[]{.019f,.015f,.0135f,.003f},Gold,8);
                if(rank>2)s.Leaflet(Y*.067f,V(.079f*d,.127f),Y,.013f,Gilt);
            }
            bool curved=c.grove;
            Vector3 Edge(float t,float side)
            {
                float w=(curved?.048f:.039f)*Lerp(1,.65f,t)*(1-SmoothStep(0,1,InverseLerp(.8f,1,t)));
                return V(w*side+(curved?-.13f*t*t*t:0),.072f+.465f*t,(1-Abs(side))*.0105f);
            }
            int n=s.low?4:13;
            for(int i=0;i<n;i++)
            {
                float v=i/(float)n,t=(i+1f)/n;
                for(int d=-1;d<=1;d+=2)
                {
                    int p=s.Count;
                    s.Flat(Edge(v,0),Edge(v,.73f*d),Edge(t,.73f*d),Edge(t,0),d>0?Steel:0xb3c4d8);
                    s.Flat(Edge(v,.73f*d),Edge(v,d),Edge(t,d),Edge(t,.73f*d),rank==4?Gilt:Ice);
                    if(d<0)s.Reverse(p);
                    Vector3 Back(float k,int a)=>Vector3.Scale(Edge(k,a),V(1,1,-1));
                    p=s.Count;
                    s.Flat(Back(v,d),Back(v,0),Back(t,0),Back(t,d),d>0?Ice:Steel);
                    if(d<0)s.Reverse(p);
                }
            }
            if(rank>1)s.Leaflet(Y*.071f+Z*.011f,Y*.206f+Z*.012f,X,.015f,Gold,.5f);
            s.Bead(Y*.070f,V(.028f,.024f,.018f),Gold);
            if(rank>2)s.Oval(Y*.067f+Z*.019f,.013f,c.grove?Jade:0x2679e0);
        }

        static void Shield(Sculpt s,Costume c)
        {
            int r=c.rank;
            bool bark=c.role=="Bark Guardian",round=c.role=="Swordsman"&&r<4;
            int n=s.low?14:32;
            float wide=bark?.209f:round?.18f:c.grove?.146f:.178f;
            float tall=bark?.321f:round?.18f:c.grove?.224f:.302f;
            float offset=bark?.128f:.082f;
            int front=c.grove?Violet:Blue, rim=r>=2?Gold:c.grove?Honey:Steel;
            Vector3 Point(float t,float radius)
            {
                float x=Sin(t),y=Cos(t);
                if(!round)
                {
                    x=Sign(x)*Pow(Abs(x),.82f);
                    if(y>0)y=(1-Abs(x)*.19f)*.75f+.25f*y;
                    else x*=1+y*y*.60f;
                    if(y<0)x*=Pow(1+y*.819f,.63f);
                    y-=.04f;
                }
                return V(radius*x*wide,radius*y*tall,offset+.042f*(1-radius*radius));
            }
            for(int j=0;j<n;j++)
            {
                float a=PI*2*j/n,b=PI*2*(j+1)/n;
                Vector3 p=Point(a,.86f),q=Point(b,.86f);
                Vector3 u=Point(a,1),v=Point(b,1);
                int color=r>1?front:c.grove?Bark:round?j%2==0?Hide:Honey:Sin(2*a)>.001f?Blue:Linen;
                s.Flat(Point(0,0),Point(0,0),q,p,color,.94f);
                s.Flat(p,q,v,u,rim);
                s.Flat(u,v,v-Z*.031f,u-Z*.031f,Bronze);
                s.Flat(u-Z*.031f,v-Z*.031f,Z*(offset-.014f),Z*(offset-.014f),Bark);
                if(!s.low&&j%4==0)s.Oval(Point(a,.93f)+Z*.003f,.009f,r>1?Gilt:Iron);
                if(c.grove&&(j%2==0||bark))
                {
                    var l=Point(a,r>1?.84f:.64f);
                    var t=Point(a-.44f,r>1?1:.87f);
                    s.Leaflet(l,t,t-Z*offset,r>1?.021f:.046f,r>=3?Gold:Leaf,.55f);
                }
            }
            var center=Z*(offset+.044f);
            s.Cord(.013f,Hide,-Y*.083f+Z*offset,-Y*.057f,Y*.057f,Y*.083f+Z*offset);
            if(r>1)
            {
                Crest(s,center,Q(),bark?.235f:round?.19f:c.grove?.16f:.209f,c.grove);
                if(r>=3)
                {
                    s.Leaflet(center+Y*(tall*.73f),center+Y*(tall*1.07f),X,.037f,Gold);
                    s.Oval(center+Y*(tall*.906f)+Z*.013f,.018f,c.grove?Jade:Blue);
                }
            }
            else if(round)
            {
                s.Bead(center,V(.067f,.067f,.022f),Iron);
                s.Bead(center+Z*.011f,V(.052f,.052f,.037f),Steel);
            }
            else if(c.grove)
            {
                s.Cord(.018f,OakDark,center-Y*(.88f*tall),center+Z*.01f,center+Y*(tall*.81f));
                for(int j=0;j<5;j++)for(int d=-1;d<=1;d+=2)
                {
                    var start=center+Y*((j*.25f-.719f)*tall)+Z*.015f;
                    var stop=start+V(d*wide*(1-.41f*Abs(2-j)*.5f),tall*.369f,-.02f);
                    if(bark)s.Cord(.011f,Honey,start,stop);
                    else s.Leaflet(start,stop,Y,.063f,j%2==0?0x6e9c28:0xa0bf37,.51f);
                }
            }
        }
        const int OakDark=0x67331d;

        static void Standard(Sculpt s,Costume c)
        {
            int rank=c.rank,cloth=c.grove?Violet:Blue;
            s.Turn(-Y*.483f,Y*.548f,.015f,.012f,rank>2?Bronze:Bark,9);
            for(int d=-1;d<=1;d+=2)
            {
                s.Turn(Y*(d>0?.505f:-.475f),Y*(d>0?.635f:-.555f),.027f,.003f,Gold,6);
                s.Band(Y*.504f,V(.211f*d,.504f),.014f,Gold);
                s.Turn(V(.184f*d,.504f),V(.249f*d,.504f),.031f,.003f,Gold,6);
                s.Band(Y*(d*.424f),Y*(d*.455f),.024f,Gold);
            }
            Vector3 Panel(float u,float v)=>V(u*.163f,.49f-v*(.24f+.113f*(1-Abs(u))),.032f+.019f*Cos(u*9+v*1.44f));
            int n=s.low?6:16;
            for(int i=0;i<n;i++)
            {
                float a=2f*i/n-1,b=2f*(i+1)/n-1;
                int c1=i==0||i==n-1||rank==4&&i%7==0?Gold:cloth;
                s.Flat(Panel(a,0),Panel(a,1),Panel(b,1),Panel(b,0),c1,.74f);
                s.Flat(Panel(b,0),Panel(b,1),Panel(a,1),Panel(a,0),c1);
                s.Cord(.009f,Gold,Panel(a,1),Panel(b,1));
            }
            Crest(s,V(0,.355f,.056f),Q(),.173f,c.grove);
            if(rank>1)for(int d=-1;d<=1;d+=2)
            {
                var p=Panel(d,1);
                s.Band(p,p-Y*.053f,.005f,Gold);
                s.Turn(p-Y*.05f,p-Y*.108f,.01f,.023f,Gold,7);
            }
            s.Bead(Y*.512f,V(.041f,.055f,.026f),Gold);
            if(rank>=3)s.Bead(Y*.512f+Z*.023f,V(.025f,.036f,.012f),c.grove?Jade:0x2e86e1);
        }
        static void Lance(Sculpt s,int rank)
        {
            s.Turn(-Y*.39f,Y*.65f,.013f,.008f,rank>2?Gold:Navy);
            s.Band(Y*.43f,Y*.64f,.011f,Blue);
            s.Leaflet(Y*.61f,Y*.804f,Z,.033f,rank>=3?Gilt:Ice,.72f);
            s.Leaflet(Y*.624f,Y*.804f,X,.019f,rank>=3?Gold:Steel,.48f);
            s.Turn(Y*.019f,Y*.093f,.016f,.041f,Gold);
            s.Turn(Y*.093f,Y*.129f,.041f,.015f,Bronze);
            for(int i=0;i<9;i++)
            {
                Vector3 P(float t,float v)=>V(.029f*Sin(7*t),.546f-.075f*t-.057f*(1-t)*v,-.293f*t);
                float a=i/9f,b=(i+1)/9f;
                s.Flat(P(a,0),P(a,1),P(b,1),P(b,0),Blue);
                s.Flat(P(b,0),P(b,1),P(a,1),P(a,0),Blue);
                if(rank>=3)s.Cord(.003f,Gold,P(a,0),P(b,0));
            }
        }

        static void Barding(Sculpt s,Costume c)
        {
            // Fitted to the horse's forehead between the ears and bit.
            int n=c.rank==2?3:5;
            int tone=c.rank>2?Gold:Steel;
            for(int j=0;j<n;j++)
            {
                float t=j/(float)n;
                Vector3 center=V(0,.046f-.147f*t,.081f+t*.062f);
                float width=.066f-.023f*t;
                var q=Q(-24,0);
                for(int d=-1;d<=1;d+=2)
                {
                    int start=s.Count;
                    Vector3 v=V(d*width,0,-.029f);
                    float length=.179f/n;
                    s.Flat(O,-Y*length,v-Y*(length*.88f),v,j%2==1?Ice:tone);
                    if(d<0)s.Reverse(start);
                    s.Cord(.004f,Gold,-Y*length,v-Y*(length*.88f));
                    s.Transform(start,center,q);
                }
            }
            s.Bead(V(0,.007f,.108f),V(.021f,.032f,.012f),Gold);
            s.Oval(V(0,.007f,.123f),.014f,0x2a78c2);
            if(c.rank==4)for(int d=-1;d<=1;d+=2)for(int j=0;j<4;j++)
            {
                var p=V(d*.049f,.049f-j*.016f,.057f);
                s.Leaflet(p,p+V(d*.082f,.074f-j*.013f,-.067f),Y,.016f,j%2==1?Gilt:Gold);
            }
        }

        static void Book(Sculpt s,int r)
        {
            for(int d=-1;d<=1;d+=2)
            {
                int k=s.Count;
                s.Panel(V(.064f*d,.02f,0),V(.128f,.019f,.165f),Bark);
                s.Panel(V(.06f*d,.043f,0),V(.119f,.031f,.158f),Linen);
                s.Panel(V(.064f*d,.009f,0),V(.114f,.005f,.151f),r>1?Navy:Hide);
                for(int i=0;i<2;i++)
                {
                    var a=V(d*.119f,.007f,i==0?-.07f:.07f);
                    s.Cord(.004f,Gold,a,a+Y*.036f,a+Y*.036f-X*.019f*d);
                }
                if(!s.low)for(int j=-3;j<=3;j++)
                {
                    s.Cord(.0016f,j==3?Apple:Hide,V(.021f*d,.06f,.016f*j),V((j==-3?.069f:.103f)*d,.06f,.016f*j));
                }
                if(r>=2)
                {
                    var p=V(.069f*d,.003f,.009f);
                    s.Band(p-Y*.004f,p,.017f,Gold);
                    for(int j=0;j<8;j++)s.Leaflet(p,p+Q(0,45*j)*X*.048f,Y,.005f,Gilt);
                }
                s.Transform(k,O,Q(0,0,22*d));
            }
            s.Cord(.009f,Apple,V(.002f,.068f),V(.009f,.054f,-.087f),V(.027f,-.073f,-.126f));
        }
        static void Sun(Sculpt s,int r)
        {
            int sides=s.low?16:32;
            float radius=r==2?.128f:r==3?.156f:.19f;
            var rim=new Vector3[sides+1];
            for(int i=0;i<=sides;i++)
            {
                float a=i*2*PI/sides;
                rim[i]=V(Cos(a),Sin(a))*radius;
                if(i%4==0)
                {
                    var end=rim[i].normalized*(radius+(r==4?.086f:.052f));
                    s.Leaflet(rim[i]*.911f,end,Vector3.Cross(rim[i],Z),r==4?.015f:.009f,Gold,.69f);
                }
            }
            s.Cord(r==2?.005f:.011f,Gold,rim);
            if(r==4&&!s.low)
            {
                for(int i=0;i<=sides;i++)rim[i]*=.92f;
                s.Cord(.0035f,Gilt,rim);
            }
        }
        static void Staff(Sculpt s,Costume c)
        {
            bool grove=c.grove;
            var path=new[]{V(0,-.548f),V(.011f,-.403f),V(-.009f,-.164f),O,V(.021f,.147f),V(-.011f,.239f),V(0,.315f)};
            s.Sweep(path,new[]{.009f,.016f,.015f,.015f,.021f,.019f,.024f},c.rank>=3?Gold:Hide,9);
            for(int i=0;i<7;i+=2)s.Band(path[i]-Y*.016f,path[i]+Y*.018f,.022f,Gold,7);
            var p=Y*.403f;
            for(int d=-1;d<=1;d+=2)
            {
                var a=V(d*.076f,.364f,.011f);
                s.Sweep(new[]{path[6]-Y*.045f,V(d*.037f,.326f),a,V(.093f*d,.452f),V(d*.041f,.493f)},
                    new[]{.018f,.021f,.018f,.011f,.002f},c.rank>1?Gold:grove?Bark:Bronze,8);
                if(c.rank>=2||grove)for(int j=0;j<3;j++)
                {
                    var b=a+Y*(.025f*j);
                    s.Leaflet(b,b+V(.073f*d,.03f+.019f*j,0),Y,.022f,grove?Leaf:Gilt,.5f);
                }
                if(c.rank>=3&&grove)for(int j=0;j<4;j++)
                    Blossom(s,a+V(.046f*d,-.04f*j,.022f),.026f,0xe363cc);
            }
            if(grove)
            {
                s.Turn(p-Y*.091f,p,.002f,.048f,Jade,6);
                s.Turn(p,p+Y*.089f,.048f,.002f,Jade,6);
            }
            else
            {
                for(int i=0;i<5;i++)
                {
                    var side=V(.03f*Sin(i*2.4f),-.024f,.026f*Cos(i*2.4f));
                    s.Sweep(new[]{p+side-Y*.052f,p+side*1.19f,p+side+V(-.033f,.055f),p+V(.042f,.112f+i*.017f)},
                        new[]{.004f,.034f,.018f,.001f},i%2==0?0xff7a08:0xffcf18,7);
                }
                s.Bead(p+Z*.046f,V(.033f,.046f,.025f),0xfff482);
            }
        }
        static void Lotus(Sculpt s,int rank)
        {
            Vector3 center=Y*.124f;
            for(int i=0;i<3;i++)
            {
                var ring=new Vector3[17];
                for(int j=0;j<=16;j++)
                {
                    float t=j*PI/8;
                    ring[j]=center+V(Sin(t),.06f*Sin(3*t),Cos(t))*(.076f+.029f*i)-Y*(i*.009f);
                }
                s.Cord(.0045f,i==1?Jade:0x299bdc,ring);
            }
            for(int j=0;j<12;j++)
            {
                var dir=Q(0,30*j)*X;
                s.Leaflet(center,center+dir*(j%2==0?.066f:.029f)+Y*(j%2==0?.047f:.068f),
                    Vector3.Cross(dir,Y),.025f,j%2==0?0xffadd8:Linen,.42f);
                if(j%2==0)s.Oval(center+dir*.127f+Y*Sin(j*4)*.042f,.009f,Jade);
            }
            s.Oval(center+Y*.039f,.019f,Gold);
        }
    }

    public sealed partial class Performer
    {
        bool Mounted=>outfit.role is "Mounted Knight" or "Royal Paladin";
        Transform haloSun,faceplate;
        void MilitaryKit()
        {
            haloSun=faceplate=null;
            switch(outfit.role)
            {
                case "Swordsman":case "Royal Guard":case "Wood Elf Warrior":
                    rightTool=Add(Part.Sword);leftTool=Add(Part.Shield);break;
                case "Bark Guardian":leftTool=Add(Part.Shield);break;
                case "Longbowman":
                    leftTool=Add(Part.Bow);leftTool.localScale=Vector3.one*1.28f;
                    rightTool=Add(Part.Arrow);scroll=Add(Part.Quiver);break;
                case "Field General":case "Grove Warden":rightTool=Add(Part.Banner);break;
                case "Druid":case "Archmage":rightTool=Add(Part.Staff);break;
                case "Cleric":
                    leftTool=Add(Part.Tome);
                    if(outfit.rank>1)haloSun=Add(Part.Sun);
                    break;
                case "Nymph":rightTool=Add(Part.Water);break;
                case "Royal Paladin":case "Mounted Knight":
                    rightTool=Add(outfit.role=="Royal Paladin"?Part.Sword:Part.Lance);
                    rightTool.localScale=Vector3.one*(outfit.role=="Royal Paladin"?.71f:.78f);
                    if(outfit.rank>=2){ faceplate=Add(Part.Chamfron); faceplate.localScale=Vector3.one*.95f; }
                    if(outfit.role=="Royal Paladin"&&outfit.rank==4)haloSun=Add(Part.Sun);
                    break;
            }
        }
        void ArmPose(ref Vector3 a,ref Vector3 b,float wave,float t)
        {
            switch(outfit.role)
            {
                case "Swordsman":case "Royal Guard":case "Wood Elf Warrior":
                    a=V(.226f,.478f,.196f+.04f*wave);
                    b=V(-.202f,.542f,.193f-.029f*wave);
                    grip=Q((outfit.role=="Royal Guard"?125:52)+wave*13,29,2);
                    offGrip=Q(2,-21,2);
                    break;
                case "Longbowman":
                    a=V(.216f,.544f,.186f+.032f*wave); b=V(-.221f,.573f,.203f);
                    grip=Q(84,-31,-11); offGrip=Q(8,42,13+wave*4);
                    break;
                case "Archmage": case "Druid": case "Field General": case "Grove Warden":
                    a=V(.284f,.611f,.142f+.045f*wave);
                    grip=Q(2+8*wave,0,-5);
                    if(outfit.role is "Archmage" or "Druid")b=V(-.246f,.604f+.032f*Sin(t*2),.23f);
                    break;
                case "Cleric":
                    b=V(-.164f,.545f,.235f);offGrip=Q(-22,32,-14);
                    a=V(.24f,.708f+.039f*Sin(t*2),.239f);
                    break;
                case "Nymph":
                    a=V(.245f,.638f+.033f*Sin(t*2),.223f);
                    grip=Q(0,t*49);
                    break;
            }
        }
        void Practice(ref Vector3 a,ref Vector3 b,float time)
        {
            float phase=Repeat(time*.685f,1);
            float draw=SmoothStep(0,1,InverseLerp(.02f,.42f,phase))*
                (1-SmoothStep(0,1,InverseLerp(.58f,.87f,phase)));
            float beat=Sin(phase*PI*2);
            switch(outfit.role)
            {
                case "Swordsman": case "Wood Elf Warrior":
                    a=V(.207f-.109f*draw,.516f+.192f*draw,.203f+.207f*draw);
                    b+=V(-.042f*draw,.021f,-.037f*draw);
                    grip=Q(35+54*draw,29-31*draw,-11);
                    break;
                case "Longbowman":case "Dryad":
                    b=V(-.135f,.571f+.174f*draw,.219f+.173f*draw);
                    a=V(.131f,.576f+.149f*draw,.31f-.155f*draw);
                    grip=Q(88,-29,0);
                    offGrip=Q(4,25,22-18*draw);
                    break;
                case "Archmage":case "Druid":
                    a+=V(.021f*beat,.120f*draw,.043f);
                    b+=V(.067f*draw,.086f*draw,.052f*draw);
                    grip=Q(7+21*draw,11*beat,-7);
                    break;
            }
        }
        void Regalia()
        {
            if(haloSun)
            {
                var p=root.InverseTransformPoint(joints[4].position);
                haloSun.localPosition=p+(Mounted?V(0,.052f,-.075f):V(0,.084f,-.106f));
                if(Mounted)haloSun.localScale=Vector3.one*.61f;
            }
            if(faceplate)
            {
                var q=Quaternion.Inverse(root.rotation)*joints[32].rotation;
                var p=root.InverseTransformPoint(joints[32].position);
                faceplate.SetLocalPositionAndRotation(p+q*V(0,-.014f,outfit.role=="Royal Paladin"?.046f:.039f),q);
            }
        }
    }
}
