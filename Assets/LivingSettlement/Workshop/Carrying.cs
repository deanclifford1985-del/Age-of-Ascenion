using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
        // Grips are in the accessory's own coordinates. The wrist targets
        // and the leatherwork share the same centres at every level of detail.
        internal static Vector3 CargoGrip(bool logs,int side)=>
            logs?V(side*.242f,.002f,-.015f):V(side*.159f,.147f,-.01f);
        static void Handle(Sculpt s,bool logs,int side)
        {
            var c=CargoGrip(logs,side);
            var top=c+Y*.05f;
            var bottom=c-Y*.05f;
            s.Cord(.011f,Hide,logs?V(.13f*side,.111f,.014f):V(.11f*side,.194f,0),
                top-X*.005f*side,top,bottom,logs?V(.13f*side,-.103f,-.04f):V(.085f*side,.092f,0));
            s.Band(bottom,top,.014f,Bark);
            if(s.low)return;
            for(int j=-1;j<=1;j+=2)
                s.Band(c+Y*(j*.039f),c+Y*(j*.048f),.016f,Amber);
        }

        static void Logs(Sculpt s,int rank)
        {
            for(int i=0;i<3;i++)
            {
                float len=.36f+.021f*i;
                Vector3 center=V(.015f*Sin(i*2),i==2?.057f:-.040f,i==2?0:.056f*(i==0?1:-1));
                Vector3 a=center-X*len*.5f,b=center+X*len*.5f;
                s.Turn(a,b,.059f,.053f,i==1?Hide:Bark,10);
                for(int j=0;j<(s.low?0:9);j++)
                {
                    Vector3 d=V(0,Sin(j*.698f),Cos(j*.698f));
                    s.Cord(.0031f,j%2==0?0x643721:0x9c5830,a+.058f*d,center+.055f*d,b+.052f*d);
                }
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var end=sign<0?a:b;
                    var t=X*sign;
                    s.Band(end,end+t*.004f,.047f,0xe7a85b,10);
                    if(s.low)continue;
                    s.Band(end+t*.004f,end+t*.005f,.033f,0xbe7a37);
                    s.Band(end+t*.005f,end+t*.006f,.029f,0xe7a85b);
                    s.Band(end+t*.006f,end+t*.007f,.012f,0xb67839,8);
                }
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                var center=X*.129f*sign;
                Handle(s,true,sign);
                var knots=new Vector3[13];
                for(int i=0;i<=12;i++)
                {
                    float t=i*PI/6;
                    knots[i]=center+V(0,.12f*Cos(t),(.103f-.035f*Cos(t))*Sin(t));
                }
                s.Cord(.0105f,0xdaa15f,knots);
                if(!s.low)
                {
                    for(int i=0;i<knots.Length;i++)knots[i]+=X*.017f;
                    s.Cord(.008f,0xf2c277,knots);
                }
            }
        }

        static void Basket(Sculpt s,int rank,bool grove,bool loaded=false)
        {
            int ribs=s.low?9:20;
            s.Turn(O,Y*.214f,.069f,.116f,0x80411a,ribs);
            s.Band(Y*.202f,Y*.219f,.110f,0x492519,ribs);
            for(int j=0;j<ribs;j++)
            {
                float angle=2*PI*j/ribs;
                var dir=V(Cos(angle),0,Sin(angle));
                if(!s.low||j%2==0)s.Cord(.005f,0xd89b4f,dir*.07f,dir*.116f+Y*.22f);
            }
            int rows=s.low?4:13;
            for(int i=0;i<=rows;i++)
            {
                float y=i*.223f/rows,r=.07f+.218f*y;
                bool edge=i==0||i==rows||i==rows-1;
                var ring=new Vector3[ribs+1];
                for(int j=0;j<=ribs;j++)
                {
                    float t=j*2*PI/ribs;
                    ring[j]=V(Cos(t),0,Sin(t))*(r+(((j+i)%2==0)?.005f:.001f))+Y*y;
                }
                s.Cord(edge?.011f:.0067f,edge?0xf1b65c:i%2==0?0xbf7937:0xaa6323,ring);
            }
            for(int i=-1;i<=1;i+=2)
            {
                if(loaded){Handle(s,false,i);continue;}
                float x=.068f*i;
                s.Cord(.009f,Hide,V(x,.043f,.018f),V(x,.141f,.132f),V(x,.237f,.119f),V(x,.193f,.085f));
                s.Cord(.012f,Bark,V(x,.107f,.071f),V(x,.13f,.135f),V(x,.188f,.168f),V(x,.24f,.141f),V(x,.214f,.053f));
            }
            if(rank>1)Crest(s,V(0,.115f,-.102f),Q(0,180,-2),.061f,grove);
        }

        static void Produce(Sculpt s,bool grain,bool gold)
        {
            for(int i=0;i<(s.low?7:17);i++)
            {
                float angle=i*2.39996f;
                var pos=V(Cos(angle),0,Sin(angle))*Sqrt(i/(s.low?7f:17f))*.096f;
                if(grain)
                {
                    s.Turn(pos-Y*.044f,pos*1.45f+Y*(.092f+.024f*Sin(i)),.023f,.012f,i%3==0?Gilt:Gold,5);
                    if(!s.low)s.Band(pos,pos*1.5f+Y*(.136f+.024f*Sin(i)),.004f,Honey,4);
                }
                else s.Bead(pos+Y*(.05f-pos.sqrMagnitude*5),V(.043f,.032f,.045f),
                    gold?i%3==0?Gilt:Gold:i%3==0?Ice:Steel,5,3,Q(i*31,i*47));
            }
        }

        static void Berries(Sculpt s,int rank)
        {
            int count=s.low?10:37;
            for(int i=0;i<count;i++)
            {
                float r=Sqrt((i+.5f)/count)*.106f,a=i*2.39996f;
                Vector3 at=V(Cos(a)*r,.05f-r*r*3.9f+.005f*Cos(i*3),Sin(a)*r);
                s.Bead(at,Vector3.one*(s.low?.029f:.018f+.002f*(i%3)),(i%4) switch
                    {0=>0xf52e36,1=>0x8b1735,2=>0xc4143d,_=>0xed373d},6,4);
                if(i%4==1)
                {
                    var dir=V(Cos(a),0,Sin(a));
                    s.Leaflet(at,at+dir*.064f+Y*.046f,Vector3.Cross(Y,dir),.019f,i%3==0?Leaf:0xa6bf37);
                }
            }
            if(rank>=3&&!s.low)
            {
                for(int i=0;i<7;i++)
                {
                    var p=V(.08f-.0035f*i,.026f-i*.021f,-.099f);
                    s.Oval(p,.014f,Apple);
                    s.Leaflet(p,p-X*.032f+Y*.021f,Y,.009f,Leaf);
                }
            }
        }

        static void Sprig(Sculpt s)
        {
            s.Cord(.0035f,Leaf,O,V(0,.055f,.008f),V(.019f,.083f,.011f));
            for(int i=0;i<6;i++)
            {
                Vector3 p=V(Cos(i*2.4f)*.016f,.054f-.006f*i,Sin(i*2.4f)*.016f);
                s.Bead(p,V(.013f,.015f,.014f),i%2==1?Apple:0xfb303b,7,4);
            }
            s.Leaflet(Y*.055f,V(.066f,.087f,.02f),Z,.022f,0x95c636);
            s.Leaflet(Y*.055f,V(-.06f,.078f,-.02f),Z,.021f,Leaf);
        }

        // Heraldic relief. The stag and lion are sculpted on shields, buckles
        // and panels. No texture is tied to the position of the carrier.
        internal static void Crest(Sculpt s,Vector3 p,Quaternion rotation,float size,bool grove)
        {
            int start=s.Count;
            int color=grove?Linen:Gold;
            if(grove)
            {
                s.Leaflet(-Y*.6f,Y*.19f,X,.205f,color);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    s.Leaflet(O,V(.43f*sign,.18f),Y,.091f,color);
                    s.Cord(.047f,color,V(sign*.11f,.06f),V(sign*.36f,.29f),V(sign*.39f,.50f),V(sign*.54f,.8f));
                    s.Cord(.039f,color,V(sign*.36f,.30f),V(sign*.23f,.45f),V(sign*.24f,.66f));
                    s.Cord(.03f,color,V(sign*.4f,.4f),V(sign*.6f,.5f),V(sign*.65f,.67f));
                }
                s.Oval(Z*.053f-Y*.019f,.068f,Jade);
            }
            else
            {
                s.Bead(V(-.03f,-.068f),V(.158f,.36f,.055f),Gold,8,5,Q(0,0,25));
                s.Bead(V(-.097f,.24f),V(.20f,.20f,.065f),Gold);
                s.Bead(V(-.24f,.245f),V(.134f,.07f,.06f),Gilt);
                s.Cord(.06f,Gold,V(.01f,-.23f),V(.263f,-.18f),V(.43f,.15f),V(.374f,.32f),V(.316f,.34f));
                s.Leaflet(V(.402f,.23f),V(.23f,.36f),Y,.074f,Gold);
                s.Cord(.069f,Gold,V(-.12f,.128f),V(-.389f,.155f),V(-.44f,.342f));
                s.Cord(.059f,Gold,V(-.066f,.03f),V(-.272f,-.052f),V(-.48f,.03f));
                s.Cord(.08f,Gold,V(.053f,-.23f),V(.18f,-.49f),V(.04f,-.49f));
                s.Cord(.078f,Gold,V(.014f,-.217f),V(-.23f,-.29f),V(-.274f,-.50f),V(-.389f,-.508f));
                s.Oval(V(-.17f,.291f,.062f),.028f,Iron);
                for(int i=-1;i<=1;i++)
                    s.Leaflet(V(-.09f+i*.076f,.35f),V(-.09f+i*.125f,.52f-.04f*Abs(i)),X,.052f,Gilt);
            }
            s.Transform(start,p,rotation,size);
        }
    }
}
