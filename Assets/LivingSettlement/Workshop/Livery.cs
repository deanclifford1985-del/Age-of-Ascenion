using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
        // Interlocking curved plates with bound edges. Chest-relative geometry
        // leaves the elbow chain free to move. All emblems are actual reliefs.
        static void Mantle(Sculpt s,Costume c)
        {
            int rank=c.rank,cloth=c.grove?Violet:Blue;
            bool scout=c.role=="Ranger", final=rank==4;
            bool gala=c.role is "Settler" or "Gatherer" or "Grove Tender";
            int count=s.low?6:16;
            float width=c.female?.092f:.113f;
            float depth=c.female?.112f:c.woodlandTrade?.146f:.121f;
            // Open-front embroidered vest and the high collar.
            if(!scout && c.role is not ("Ancient Treewalker" or "Archmage" or "Druid"))
            {
                int tone=rank==3&&c.role=="Settler"?Linen:cloth;
                Vector3 Front(float t,float v)=>V(t*width*(1-.24f*v),
                    .093f-v*.183f-.049f*(1-Abs(t))*(1-v),depth*(1-.37f*t*t)+.012f*Sin(PI*v)-.019f*v*v);
                for(int i=0;i<count;i++)
                {
                    float a=2f*i/count-1,b=2f*(i+1)/count-1;
                    for(int j=0;j<4;++j)
                    {
                        float v=j*.25f;
                        s.Flat(Front(a,v),Front(a,v+.25f),Front(b,v+.25f),Front(b,v),tone,.83f);
                    }
                    s.Cord(.005f,Gold,Front(a,0),Front(b,0));
                    if(!s.low)s.Cord(.004f,Bronze,Front(a,1),Front(b,1));
                }
                for(int side=-1;side<=1;side+=2)
                {
                    var a=Front(side,0);
                    s.Cord(.007f,Gold,a,Front(side,.5f),Front(side,1));
                    s.Cord(.012f,cloth,a,a+V(0,.022f,-.09f),a-Z*.16f);
                    s.Bead(a+Z*.003f,V(.016f,.016f,.007f),Gold);
                    if(final)s.Oval(a+Z*.012f,.009f,Jade);
                }
                if(!s.low)Crest(s,V(0,-.006f,depth+.012f),Q(),.063f,c.grove);
            }

            for(int d=-1;d<=1;d+=2)
            {
                float radius=(rank==2?.080f:final?.118f:.103f)*(c.female?.88f:1);
                Vector3 center=V(width*d,.062f,.004f);
                Vector3 Cap(float u,float v)
                {
                    float t=(.017f+.983f*v)*1.52f;
                    return center+V(d*radius*(Sin(t)*Cos(u)+.13f),radius*(Cos(t)*.83f-.15f*Sin(t)*Cos(u)),radius*Sin(t)*Sin(u));
                }
                int tone=rank==3&&!gala&&!scout&&!c.grove && (!c.resource||c.role=="Miner") ? Steel:cloth;
                if(rank>2||scout||c.female||c.grove)
                {
                    int k=s.Count;
                    for(int j=0;j<(s.low?2:5);j++)
                    {
                        float loft=s.low?.5f:.2f;
                        for(int i=0;i<count;i++)
                        {
                            float a=2*PI*i/count,b=2*PI*(i+1)/count;
                            float v=j*loft;
                            s.Flat(Cap(a,v),Cap(b,v),Cap(b,v+loft),Cap(a,v+loft),v>.76f?Bronze:tone,.95f);
                        }
                    }
                    if(d<0)s.Reverse(k);
                    var edge=new Vector3[count+1];
                    for(int i=0;i<=count;i++)edge[i]=Cap(2*PI*i/count,.985f);
                    s.Cord(.008f,Gold,edge);
                    if(rank>=3&&!s.low)
                    {
                        for(int i=0;i<=count;i++)edge[i]=Cap(2*PI*i/count,.78f);
                        s.Cord(.004f,Gilt,edge);
                        // Fold the raised vanes along the curved cap. A flat
                        // blade would cut through the shell at both ends.
                        for(int i=-3;i<=3;i++)
                        {
                            float a=i*.46f;
                            bool feather=scout||c.grove;
                            int col=scout?Linen:c.grove?(i%2==0?0xd880cd:0x952592):i%2==0?Gold:Amber;
                            Vector3 Vane(float t,float side)
                            {
                                float u=a+(.72f-t)*(feather?.48f:.17f);
                                u+=side*(.005f+.19f*Sin(t*PI));
                                float v=Lerp(.245f,feather?1.04f:.91f,t);
                                var p=Cap(u,v);
                                var n=(p-center).normalized;
                                float edge=feather?Max(0,t-.63f):0;
                                return p+n*(.003f+(1-Abs(side))*.006f*Sin(PI*t))
                                    +edge*V(.097f*d*Cos(u),-.065f,.106f*Sin(u));
                            }
                            int vane=s.Count;
                            for(int j=0;j<5;j++)
                            {
                                float lo=j*.2f,hi=(j+1)*.2f;
                                s.Flat(Vane(lo,-1),Vane(lo,0),Vane(hi,0),Vane(hi,-1),col);
                                s.Flat(Vane(lo,0),Vane(lo,1),Vane(hi,1),Vane(hi,0),scout?Ice:c.grove?Violet:Gilt);
                            }
                            if(d<0)s.Reverse(vane);
                        }
                    }
                    if(final&&(c.grove||c.role=="Gatherer")&&!s.low)
                    {
                        Vector3 blossom=Cap(1.06f,.46f)+V(.005f*d,.005f,.011f);
                        Blossom(s,blossom,.029f,Linen);
                        Blossom(s,blossom+V(.026f*d,-.009f,-.011f),.024f,c.grove?0xf88ac5:0xffefce);
                    }
                }
                if(final&&!c.grove)
                {
                    int m=s.low?4:9;
                    for(int j=0;j<m;j++)
                    {
                        float t=j*1f/(m-1);
                        var p=V((width+.023f)*d*(1-t*.92f),.102f-.035f*t,.097f*Sin(t*1.57f));
                        s.Bead(p,V(.034f,.026f,.043f),Linen,7,5,Q(0,d*t*13,15*d));
                        if(j%2==1&&!s.low)s.Oval(p+V(0,.016f,.032f),.005f,Ink);
                    }
                }
            }
            Vector3 clasp=V(0,.047f,depth+.005f);
            s.Bead(clasp,V(.022f,.022f,.011f),Gold);
            s.Bead(clasp+Z*.009f,V(.013f,.015f,.006f),rank>=3?Jade:Amber);
        }

        static void Tabard(Sculpt s,Costume c)
        {
            float len=c.female?.233f:c.rank==4?.23f:.165f;
            int rank=c.rank, baseInk=c.grove?Violet:Blue;
            Vector3 P(float u,float v)
            {
                float width=.067f+.019f*v;
                return V(u*width,-len*v-.044f*v*(1-Abs(u)),.119f+.054f*v-.007f*u*u+.004f*Cos(u*7));
            }
            // Cinch the skirt to a real belt. A gap at the waist is especially
            // visible on slimmer Grove roles when looking down from the RTS view.
            float belt=c.female?.115f:.133f;
            s.Turn(-Y*.017f,Y*.028f,belt*1.05f,belt,c.grove?Plum:Bark,16,c.female?1.07f:.946f);
            if(!s.low)
            {
                s.Turn(Y*.02f,Y*.026f,belt*1.03f,belt*1.02f,Gold,18,c.female?1.07f:.946f);
                for(int d=-1;d<=1;d+=2)
                {
                    s.Bead(V(.081f*d,.001f,.103f),V(.011f,.019f,.006f),Gold,6,4,Q(0,36*d));
                    s.Bead(V(.113f*d,-.059f,.062f),V(.038f,.045f,.037f),Hide,8,5,Q(3,0,-13*d));
                    s.Bead(V(.115f*d,-.046f,.075f),V(.038f,.026f,.035f),Honey);
                    s.Oval(V(.123f*d,-.055f,.109f),.008f,Gold);
                }
            }
            int columns=s.low?4:12;
            for(int i=0;i<columns;i++)
            {
                float a=2f*i/columns-1,b=2f*(i+1)/columns-1;
                for(int j=0;j<3;j++)
                {
                    float v=j/3f,t=(j+1)/3f;
                    s.Flat(P(a,v),P(a,t),P(b,t),P(b,v),rank==4&&!c.grove&&Abs(a)<.43f?Linen:baseInk,.8f);
                }
                s.Cord(.006f,Gold,P(a,1),P(b,1));
            }
            for(int d=-1;d<=1;d+=2)
            {
                s.Cord(.005f,Gold,P(d,0),P(d,.53f),P(d,1));
                if(rank>2&&!s.low)
                    for(int j=0;j<4;++j)
                    {
                        float v=.23f+.172f*j;
                        s.Leaflet(P(d*.78f,v)+Z*.006f,P(d*.48f,v+.139f)+Z*.006f,Y,.011f,Gold);
                    }
            }
            if(!s.low)
            {
                if(rank==4&&!c.grove)
                {
                    var basePoint=P(0,.89f)+Z*.009f;
                    s.Cord(.004f,Gold,basePoint,basePoint+V(0,.095f,-.015f));
                    for(int j=0;j<4;j++)
                    for(int d=-1;d<=1;d+=2)
                    {
                        var a=basePoint+V(0,.018f*j,-.003f*j);
                        s.Leaflet(a,a+V(d*(.032f-.004f*j),.031f,-.004f),X,.009f,Gold,.55f);
                    }
                }
                else Crest(s,P(0,.56f)+Z*.008f,Q(-15),.073f,c.grove);
            }
            var gem=V(0,.007f,.133f);
            s.Bead(gem,V(.038f,.034f,.014f),Gold,8,4,Q(0,0,45));
            s.Bead(gem+Z*.014f,V(.021f,.021f,.008f),rank>=3?Jade:Amber,6,4);
        }
        static void Cuff(Sculpt s,Costume c,bool leg)
        {
            float radius=(leg?.071f:.0475f)*(c.female?.79f:1);
            float height=leg?.135f:.097f;
            int metal=c.rank==4?Gold:Ice;
            s.Turn(O,Y*height,radius*.84f,radius,c.grove?Violet:c.rank==2?Hide:Steel,12);
            s.Band(O,Y*.014f,radius*.90f,Gold,12);
            s.Band(Y*(height-.014f),Y*height,radius*1.035f,Gold,12);
            if(s.low)return;
            for(int j=0;j<8;j++)
            {
                float angle=j*PI*.25f;
                Vector3 z=V(Cos(angle),0,Sin(angle));
                s.Leaflet(z*radius*.91f+Y*.009f,z*radius*1.15f+Y*(height+.028f),Vector3.Cross(Y,z),radius*.35f,j%2==0?metal:Iron);
            }
        }

        static void CrownPiece(Sculpt s,Costume c)
        {
            bool scout=c.role=="Ranger";
            if(!c.grove&&(scout||c.role=="Gatherer"))
            {
                // A side clasp follows the hood instead of crossing the eyes.
                // Its height is relative to the individual head landmark.
                var pin=scout?V(-.058f,c.female?.063f:.085f,c.female?.038f:.055f):
                    V(-.061f,c.female?.076f:.104f,c.female?.035f:.045f);
                var aim=Q(0,-39,0);
                s.Bead(pin,V(.024f,.028f,.013f),Gold,8,5,aim);
                s.Bead(pin+aim*Z*.01f,V(.014f,.018f,.008f),Jade,7,5,aim);
                if(!scout)
                {
                    for(int i=0;i<5;i++)
                    {
                        float f=i/4f;
                        var p=pin+V(.023f*f,-.012f+.046f*f,.007f+.012f*f);
                        Blossom(s,p,.019f+.006f*Cos(i*3),i%2==0?Linen:0xffba45);
                        s.Leaflet(p,p+V(-.036f,.009f-f*.028f,-.007f),Y,.013f,Leaf);
                    }
                }
                else
                {
                    for(int j=0;j<7;j++)
                    {
                        float delta=(j-3)*.0085f;
                        var top=pin+V(-.024f+delta,.112f,-.059f-delta);
                        var tip=pin+V(-.049f+delta*1.47f,.091f-delta*2,-.214f-delta);
                        s.Sweep(new[]{pin,pin+V(-.023f+delta*.4f,.065f,-.028f),top,
                            pin+V(-.047f+delta,.127f-delta,-.135f),tip},
                            new[]{.006f,.017f,.021f,.018f,.0002f},j%2==0?Blue:Navy,7,.46f,X);
                    }
                    s.Cord(.005f,Gold,pin,pin+V(-.012f,.029f,-.014f),pin+V(-.012f,.054f,-.033f));
                }
                return;
            }
            float radius=c.role=="Settler"?(c.female?.053f:.061f):c.female?.089f:.076f;
            var ring=new Vector3[21];
            for(int i=0;i<ring.Length;i++)
            {
                float t=i*PI*.1f;
                ring[i]=V(Sin(t)*radius,.115f+.008f*Cos(t*4),Cos(t)*(radius+.013f));
            }
            s.Cord(.0075f,Gold,ring);
            s.Bead(ring[0],V(.016f,.024f,.010f),Gold);
            s.Oval(ring[0]+Z*.01f,.009f,Jade);
            if((c.woodlandTrade && c.role!="Gatherer" || c.role is "Grove Warden" or "Druid" or "Centaur" or "Elder Centaur") && c.rank==4)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    Vector3 Fork(float x,float y,float z)=>V(x*side,y,z);
                    s.Sweep(new[]{Fork(.044f,.115f,.056f),Fork(.079f,.14f,.015f),Fork(.115f,.161f,-.034f),Fork(.136f,.20f,-.093f),Fork(.123f,.229f,-.141f)},new[]{.011f,.012f,.009f,.006f,.0003f},Gold,8);
                    for(int i=0;i<3;i++)
                    {
                        var p=Fork(.077f+.024f*i,.143f+.019f*i,-.041f*i);
                        s.Sweep(new[]{p,p+Fork(.012f,.026f,.022f),p+Fork(.007f,.065f,.019f)},new[]{.007f,.006f,.0004f},Gilt,7);
                    }
                }
            }
            else if(c.role=="Gatherer"||c.role=="Grove Tender")
            {
                for(int j=0;j<5;j++)
                    Blossom(s,ring[(15+j)%20]+Y*.008f,.020f+.009f*Sin(j*1.4f),c.grove?0xe55dcf:Linen);
            }
            else if(scout||c.role is "Royal Guard" or "Swordsman")
            {
                for(int j=0;j<6;j++)
                {
                    var a=V(-.055f,.135f,.01f);
                    s.Sweep(new[]{a,V(-.074f,.208f,-.05f),V(-.096f,.249f,-.129f),V(-.085f,.229f,-.197f),V(-.081f,.173f,-.264f)},
                        new[]{.009f,.025f,.026f,.022f,.0007f},j%2==0?Blue:Navy,6,.43f,X);
                    s.Transform(s.Count-(s.low?15:30),a-Q(j*4,4*j,0)*a,Q(j*4,4*j,0));
                }
            }
            else
            {
                for(int d=-1;d<=1;d+=2)
                for(int i=0;i<4;i++)
                {
                    var p=ring[(20+d*(i+1))%20];
                    s.Leaflet(p,p+V(d*.012f,.038f,-.022f),X+Z*d,.012f,Gold);
                }
            }
        }
        internal static void Blossom(Sculpt s,Vector3 point,float size,int color)
        {
            int k=s.Count;
            for(int i=0;i<5;i++)
            {
                var q=Q(0,0,i*72);
                s.Bead(q*Y*.55f,V(.36f,.55f,.21f),color,6,4,q);
            }
            s.Oval(Z*.15f,.27f,Gold);
            s.Transform(k,point,Q(0,-10,2),size);
        }
    }

    public sealed partial class Performer
    {
        Transform tunic,apron,circlet,bracerR,bracerL,bootR,bootL,boughs;
        void Honors()
        {
            tunic=apron=circlet=bracerR=bracerL=bootR=bootL=boughs=null;
            if(outfit.role=="Ancient Treewalker")boughs=Add(Part.Wisteria);
            if(outfit.rank<2||AncientIV)return;
            if(Sprite){if(outfit.rank==4)circlet=Add(Part.Circlet);return;}
            if(outfit.role is "Treewalker" or "Ancient Treewalker")
            {
                if(outfit.rank>=3)circlet=Add(Part.Brow);
                tunic=Add(Part.StagGuard);
                bracerR=Add(Part.Thorn);bracerL=Add(Part.Thorn);
                return;
            }
            tunic=Add(Part.Mantle);
            if(Mounted)
            {
                tunic.localScale=Vector3.one*.73f;
                if(outfit.role=="Mounted Knight")circlet=Add(Part.Plume);
                else if(outfit.rank==4)circlet=Add(Part.Circlet);
                if(circlet)circlet.localScale=Vector3.one*.63f;
                return;
            }
            if(!Centaur)apron=Add(Part.Tabard);
            if(Tree){tunic.localScale=Vector3.one*1.16f;apron.localScale=Vector3.one*1.13f;}
            if(Centaur)
            {
                tunic.localScale=Vector3.one*.93f;
                if(outfit.rank==4)circlet=Add(Part.Circlet);
            }
            bool clothCap=!outfit.grove&&outfit.role is "Lumberjack" or "Builder";
            if((outfit.rank==4||outfit.role=="Royal Guard"||outfit.role=="Field General")&&
                !Tree&&!Centaur&&!outfit.resource&&!clothCap&&outfit.role!="Cleric")
                circlet=Add(Part.Circlet);
            if(Detail==2)return;
            if(outfit.rank>=3||Tree)
            {
                bracerR=Add(Part.Cuff);bracerL=Add(Part.Cuff);
                if(Tree){bracerR.localScale=bracerL.localScale=Vector3.one*1.39f;}
                if(outfit.rank==4&&!outfit.female&&!Tree&&!Centaur){bootR=Add(Part.Greave);bootL=Add(Part.Greave);}
            }
        }
        void FitHonors()
        {
            void OnJoint(Transform part,int index,Vector3 offset,float fraction=1)
            {
                var q=Quaternion.Inverse(root.rotation)*joints[index].rotation;
                var p=root.InverseTransformPoint(joints[index].position);
                part.SetLocalPositionAndRotation(p+q*offset,Quaternion.Slerp(Quaternion.identity,q,fraction));
            }
            void Along(Transform part,int start,int end,float slide)
            {
                Vector3 a=root.InverseTransformPoint(joints[start].position),b=root.InverseTransformPoint(joints[end].position);
                part.SetLocalPositionAndRotation(Vector3.Lerp(a,b,slide),Quaternion.FromToRotation(Y,b-a));
            }
            if(boughs)OnJoint(boughs,21,O);
            if(tunic)OnJoint(tunic,2,Mounted?V(0,.024f,0):outfit.role=="Bark Guardian"?V(0,.016f,-.014f):O);
            if(apron)OnJoint(apron,0,Y*.028f,.73f);
            if(circlet)
            {
                float lift=Mounted?.018f:outfit.female?.004f:outfit.role=="Ranger"?.022f:
                    !outfit.grove&&outfit.role is "Settler" or "Gatherer"?.027f:0;
                OnJoint(circlet,4,Y*lift);
            }
            if(bracerR){ Along(bracerR,7,6,.09f); Along(bracerL,15,14,.09f); }
            if(bootR){ Along(bootR,11,10,.07f); Along(bootL,19,18,.07f); }
        }
    }
}
