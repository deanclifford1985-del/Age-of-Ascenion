using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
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
                    Crest(s,Plate(.67f,.83f)+V(.004f*d,.011f,.008f),Q(-31,36*d),.052f,true);
                    Blossom(s,Plate(.23f,.69f)+V(0,.007f,.01f),.021f,0xf869d0);
                    Blossom(s,Plate(.25f,.85f)+V(0,.007f,.01f),.017f,0xab2592);
                }
                if(rank==4)
                {
                    s.Sweep(new[]{Plate(.16f,.78f),Plate(.30f,.74f)+Y*.042f,Plate(.48f,.61f)+Y*.069f},
                        new[]{.014f,.009f,.0006f},Gold,7);
                }
            }
            Crest(s,Banner(0,elder?.699f:.561f)+Z*.009f,Q(elder?20:3),.096f,true);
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
