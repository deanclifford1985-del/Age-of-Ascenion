using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
        // A separate socket on the brow preserves the turquoise eyes. The
        // living crown and the tassels on the canopy have different bend axes.
        static void Brow(Sculpt s,Costume c)
        {
            bool old=c.role=="Ancient Treewalker";
            bool stone=old||c.rank==4;
            float baseY=old?.061f:.049f,baseZ=old?.084f:.068f;
            var gem=V(0,baseY,baseZ);
            if(stone)
            {
                s.Bead(gem,V(.030f,.052f,.014f),Bronze,4,4);
                s.Bead(gem+Z*.005f,V(.028f,.049f,.018f),Gold,4,4);
                s.Bead(gem+Z*.017f,V(.017f,.034f,.013f),Jade,4,4);
                if(!s.low)s.Leaflet(gem+V(-.011f,.004f,.025f),gem+V(0,.028f,.024f),X,.005f,Ice);
            }
            for(int d=-1;d<=1;d+=2)
            {
                Vector3 W(float x,float y,float z)=>gem+V(x*d,y,z);
                var baseBranch=W(.008f,-.022f,-.009f);
                var fork=W(.067f,.006f,-.009f);
                var knot=W(.114f,.024f,-.019f);
                var tip=W(.159f,.087f,-.041f);
                int k=s.Count;
                s.Sweep(new[]{baseBranch,W(.032f,-.009f,-.005f),fork,knot,W(.154f,.053f,-.032f),tip},
                    new[]{.012f,.019f,.016f,.012f,.009f,.0001f},stone?Gold:Honey,8,.82f,Z);
                s.Sweep(new[]{fork,W(.082f,.036f,-.006f),W(.081f,.063f,-.011f),W(.091f,.083f,-.018f)},
                    new[]{.011f,.009f,.006f,.0005f},stone?Gold:Amber,6);
                if(stone)
                {
                    s.Sweep(new[]{knot,W(.146f,.019f,-.026f),W(.181f,.043f,-.044f)},
                        new[]{.010f,.007f,.0006f},Gold,6);
                    if(!s.low)
                    {
                        s.Cord(.003f,Gilt,baseBranch+Z*.008f,W(.033f,.004f,.006f),fork+Z*.014f,knot+Z*.009f);
                        Blossom(s,W(.135f,.04f,-.003f),.022f,0xc45cd2);
                        Blossom(s,W(.149f,.058f,-.014f),.013f,0xff95da);
                    }
                }
                else s.Transform(k,gem*.23f,Quaternion.identity,.77f);
            }
        }

        static void Wisteria(Sculpt s,Costume c)
        {
            // Hanging racemes increase in length toward the outer branch tip.
            // Retain their tapered profile when individual petals disappear.
            bool flagship=c.rank==4;
            for(int d=-1;d<=1;d+=2)
            {
                int amount=flagship?5:c.rank==3?4:3;
                for(int i=0;i<amount;i++)
                {
                    float u=i/(amount-1f);
                    var basePoint=flagship?
                        V((.256f+.104f*u)*d,.114f-.067f*u,.146f-.104f*u):
                        V((.243f+.073f*u)*d,.077f-.028f*u,.071f-.062f*u);
                    float length=(flagship?.166f:.111f+.012f*c.rank)*(.72f+.54f*u+.27f*Sin(i*5));
                    var end=basePoint+V(.029f*d,-length,.009f);
                    s.Sweep(new[]{basePoint+V(-.072f*d,.014f,-.022f),basePoint,
                        Vector3.Lerp(basePoint,end,.39f)+X*.013f*d,end},
                        new[]{.012f,.019f,.013f,.001f},i%2==0?0x8b2599:0xcc50b7,8);
                    if(s.low)continue;
                    for(int j=0;j<11;j++)
                    {
                        float t=(j+.31f)/11;
                        Vector3 offset=V(Cos(j*2.39f),0,Sin(j*2.39f));
                        var p=Vector3.Lerp(basePoint,end,t)+X*(.013f*Sin(PI*t)*d)+offset*(.009f*(1-t));
                        int shade=j%3==0?0xf9afe3:j%3==1?0x9625a6:0xcf50c6;
                        s.Bead(p,V(.012f,.019f,.011f)*(1-t*.6f),shade,6,3,Q(27,j*137,9));
                    }
                }
            }
        }

        // The rooted infantry carry a single pointed stag banner on the chest.
        // Their open shoulder arches leave room for the long branches to swing.
        static void StagGuard(Sculpt s,Costume c)
        {
            bool elder=c.role=="Ancient Treewalker";
            var length=elder?.349f:.243f;
            int rank=c.rank;
            float width=elder?.109f:.099f, chest=elder?.113f:.094f;
            Vector3 Banner(float u,float v)
            {
                float depth=elder?.042f*Sin(PI*v):-.011f*v;
                return V(u*width*(1-v*(elder?.33f:.47f)),
                    .043f-v*length+v*.067f*Abs(u)-.026f*(1-v)*(1-u*u),
                    chest+depth-.023f*u*u+.005f*Cos(7*u)*v);
            }
            int n=s.low?6:16;
            for(int i=0;i<n;i++)
            {
                float u=2f*i/n-1;
                float v=2f*(i+1)/n-1;
                for(int j=0;j<5;j++)
                {
                    var a=Banner(u,j*.2f);var b=Banner(u,(j+1)*.2f);
                    var x=Banner(v,(j+1)*.2f);var y=Banner(v,j*.2f);
                    s.Flat(a,b,x,y,Abs(u)>.8f?Plum:0x862c8c,.93f);
                    s.Flat(y,x,b,a,Plum);
                }
                s.Cord(.006f,Gold,Banner(u,1),Banner(v,1));
                s.Cord(.005f,Amber,Banner(u,0),Banner(v,0));
            }
            for(int d=-1;d<=1;d+=2)
            {
                s.Cord(.006f,Gold,Banner(d,0),Banner(d,.24f),Banner(d,.6f),Banner(d,.84f),Banner(d,1));
                s.Cord(.018f,Plum,Banner(d,.06f),V(.106f*d,.071f,.016f),V(.111f*d,.009f,-.076f));
                Vector3 center=V((elder?.158f:.128f)*d,.064f,-.009f);
                float r=(elder?.101f:.091f)+(rank-2)*.008f;
                Vector3 Plate(float a,float b)
                {
                    float t=Lerp(-.96f,1.29f,a),g=Lerp(-1.12f,1.12f,b);
                    return center+V(r*Sin(t)*d,r*(Cos(t)*Cos(g)*.73f-Sin(t)*.70f),r*Sin(g));
                }
                int begin=s.Count;
                for(int i=0;i<n;i++)
                {
                    float l=i/(float)n,h=(i+1f)/n;
                    for(int j=0;j<6;j++)
                    {
                        float a=j/6f,b=(j+1f)/6;
                        s.Flat(Plate(l,a),Plate(l,b),Plate(h,b),Plate(h,a),j<=1?Plum:0x9a338e,.94f);
                    }
                }
                if(d<0)s.Reverse(begin);
                for(int side=0;side<2;side++)
                {
                    var hem=new Vector3[n+1];
                    for(int i=0;i<=n;i++)hem[i]=Plate(i/(float)n,side);
                    s.Cord(.007f,Gold,hem);
                    for(int i=0;i<=n;i++)hem[i]=Plate(side,i/(float)n);
                    s.Cord(.007f,Gold,hem);
                }
                if(rank>=3&&!s.low)
                {
                    int stag=s.Count;
                    Crest(s,O,Quaternion.identity,1,true);
                    s.Emboss(stag,p=>
                    {
                        float u=.684f-.23f*p.y,v=.68f-d*.264f*p.x;
                        Vector3 span=Plate(u+.008f,v)-Plate(u-.008f,v);
                        Vector3 arch=Plate(u,v+.008f)-Plate(u,v-.008f);
                        Vector3 normal=Vector3.Cross(arch,span).normalized*d;
                        return Plate(u,v)+normal*(.0024f+p.z*.046f);
                    });
                    Blossom(s,Plate(.23f,.69f)+V(0,.007f,.01f),.021f,0xf869d0);
                    Blossom(s,Plate(.25f,.85f)+V(0,.007f,.01f),.017f,0xab2592);
                }
                if(rank==4)
                {
                    s.Sweep(new[]{Plate(.16f,.78f),Plate(.30f,.74f)+Y*.042f,Plate(.48f,.61f)+Y*.069f},
                        new[]{.014f,.009f,.0006f},Gold,7);
                }
            }
            int emblem=s.Count;
            Crest(s,O,Quaternion.identity,1,true);
            s.Emboss(emblem,p=>
            {
                float v=(elder?.664f:.52f)-p.y*(elder?.26f:.364f);
                float half=width*(1-v*(elder?.33f:.47f));
                float u=p.x*(elder?.107f:.095f)/half;
                return Banner(u,v)+Z*(.0046f+.056f*p.z);
            });
        }
        static void Thorn(Sculpt s,Costume c)
        {
            float span=c.rank>=3?.121f:.098f;
            int n=s.low?7:14;
            Vector3 Vambrace(float u,float v)
            {
                float r=.054f+.019f*v+.023f*(v-.62f)*(v-.62f);
                return V(Sin(u)*r,v*span+Cos(u*2)*(.009f+.017f*v),r*Cos(u));
            }
            for(int i=0;i<n;i++)
            {
                float l=i*2*PI/n,h=(i+1)*2*PI/n;
                for(int j=0;j<3;j++)
                {
                    float a=j/3f,b=(j+1)/3f;
                    s.Flat(Vambrace(l,a),Vambrace(h,a),Vambrace(h,b),Vambrace(l,b),0x85298c,.87f);
                }
                for(int edge=0;edge<=1;edge++)
                    s.Cord(.007f,Gold,Vambrace(l,edge),Vambrace(h,edge));
            }
            if(s.low)return;
            for(int side=0;side<4;side++)
            {
                float t=side*PI*.5f;
                Vector3 a=Vambrace(t,.18f),b=Vambrace(t,.87f);
                var tangent=V(Cos(t),0,-Sin(t));
                var outward=V(Sin(t),0,Cos(t));
                s.Leaflet(a,b,tangent,.026f,Gold,.53f);
                if(c.rank>=3)s.Leaflet(a+outward*.011f+Y*.013f,b+outward*.011f-Y*.011f,tangent,.016f,Jade,.62f);
            }
        }
    }
}
