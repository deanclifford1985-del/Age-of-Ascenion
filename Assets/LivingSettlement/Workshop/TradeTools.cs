using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    // All tools are centered on the grip. The long axis is up, the cutting
    // edge faces forward. The same profiles are used in the game and the gallery.
    internal static partial class Equipment
    {
        internal static void Haft(Sculpt s,int rank,float bottom,float top)
        {
            s.Sweep(new[]{Y*bottom,Y*(bottom+.012f),Y*(bottom+.096f),Y*(top-.12f),Y*top},
                new[]{.016f,.019f,.0135f,.0145f,.018f},Honey);
            int ferrule=rank>1?Gold:Bronze;
            s.Band(Y*bottom,Y*(bottom+.016f),.0205f,ferrule);
            s.Band(Y*(top-.038f),Y*(top-.024f),.0188f,ferrule);
            s.Band(Y*-.045f,Y*.055f,.0165f,Hide);
            if (s.low) return;
            s.Band(Y*-.053f,Y*-.045f,.018f,ferrule);
            s.Band(Y*.055f,Y*.061f,.018f,ferrule);
            for(int i=0;i<7;i++)
                s.Band(Y*(-.042f+i*.014f),Y*(-.04f+i*.014f),.017f,Bark);
            if(rank>2)s.Oval(Y*(bottom-.002f),.013f,Jade);
        }
        static void Axe(Sculpt s,int rank,bool grove)
        {
            Haft(s,rank,-.137f,.358f);
            int begin=s.Count;
            int core=grove&&rank>=2?Violet:rank>2?Blue:Steel;
            int edge=rank==4?Gold:Ice;
            Vector3 Blade(float r,float a,float side)
            {
                float sweep=Lerp(.66f,.89f,r)*a;
                float radius=Lerp(.064f,.163f,r);
                float bevel=1.0f-.87f*SmoothStep(0,1,InverseLerp(.78f,1,r));
                return V(side*(.019f-.008f*r)*bevel,radius*Sin(sweep),radius*Cos(sweep)-.097f+.052f*r);
            }
            int n=s.low?5:16;
            for(int side=-1;side<=1;side+=2)
            {
                int start=s.Count;
                for(int i=0;i<n;i++)
                {
                    float a=-1+2f*i/n,b=-1+2f*(i+1)/n;
                    void R(float lo,float hi,int tone) =>
                        s.Flat(Blade(lo,a,side),Blade(lo,b,side),Blade(hi,b,side),Blade(hi,a,side),tone,.85f);
                    R(0,.78f,core);R(.78f,.822f,rank>1?Gold:Iron);R(.822f,1,edge);
                }
                if(side<0)s.Reverse(start);
                for(int j=0;j<5;j++)
                {
                    float a=j*.2f,b=(j+1)*.2f;
                    int k=s.Count;
                    s.Flat(Blade(a,side,-1),Blade(a,side,1),Blade(b,side,1),Blade(b,side,-1),Steel,.76f);
                    if(side>0)s.Reverse(k);
                }
                if(rank>=3&&!s.low)
                {
                    Crest(s,X*.018f*side+Z*.047f,Q(0,90*side),.069f,grove);
                }
                else if(rank==2&&!s.low)
                {
                    s.Band(X*.012f*side+Z*.033f,X*.017f*side+Z*.033f,.025f,Gold);
                    s.Bead(X*.018f*side+Z*.033f,V(.004f,.015f,.015f),rank==2?Blue:Jade);
                }
            }
            for(int i=0;i<n;i++)
            {
                float a=-1+2f*i/n,b=-1+2f*(i+1)/n;
                s.Flat(Blade(0,a,-1),Blade(0,b,-1),Blade(0,b,1),Blade(0,a,1),Iron);
                s.Flat(Blade(1,a,1),Blade(1,b,1),Blade(1,b,-1),Blade(1,a,-1),edge);
            }
            s.Turn(-Y*.044f,Y*.043f,.0245f,.026f,rank>1?Gold:Iron);
            s.Transform(begin,Y*.331f,Q());
        }
        static void Mallet(Sculpt s,int rank,bool grove)
        {
            Haft(s,rank,-.105f,.335f);
            Vector3 at=Y*.298f;
            int join=rank>1?Gold:Bronze;
            s.Sweep(new[]{at-.094f*Z,at-.085f*Z,at,at+.085f*Z,at+.094f*Z},
                new[]{.061f,.070f,.065f,.070f,.061f},rank>1?(grove?Violet:Blue):Honey,16);
            for (int sign=-1;sign<=1;sign+=2)
            {
                Vector3 t=Z*sign;
                s.Band(at+.066f*t,at+.082f*t,.071f,join,16);
                s.Band(at+.092f*t,at+.096f*t,.057f,rank>2?Steel:Hide,14);
                if(s.low)continue;
                s.Band(at+.096f*t,at+.097f*t,.046f,rank>2?Ice:Honey,16);
                s.Band(at+.097f*t,at+.098f*t,.037f,rank>2?Steel:0xa7602c,16);
                s.Band(at+.098f*t,at+.099f*t,.032f,rank>2?Iron:Honey,16);
                if(rank>1)
                {
                    int stamp=s.Count;
                    Crest(s,O,Quaternion.identity,1,grove);
                    s.Emboss(stamp,p=>
                    {
                        float u=p.x*(rank>2?.084f:.068f),angle=p.y*(rank>2?1.18f:1.01f);
                        float r=.067f+Abs(u)*.062f+.058f*p.z;
                        return at+V(sign*r*Cos(angle),r*Sin(angle),-u*sign);
                    });
                }
            }
            if(!s.low&&rank==1)
                for(int i=0;i<10;i++)
                {
                    Vector3 p=at+.0663f*V(Cos(i*.628f),Sin(i*.628f));
                    s.Cord(.001f,0x8b4e28,p-Z*.066f,p+Z*.066f);
                }
        }
        static void Roll(Sculpt s,Vector3 a,Vector3 dir,float radius,int rank)
        {
            s.Band(a,a+dir,radius,Linen,12);
            for(int j=0;j<2;j++)
            {
                Vector3 end=j==0?a:a+dir;
                var n=dir.normalized*(j==0?-1:1);
                s.Band(end,end+n*.0015f,radius*.85f,0xb5854c);
                s.Band(end+n*.0016f,end+n*.0023f,radius*.63f,Linen);
                s.Band(end+n*.0024f,end+n*.003f,radius*.37f,Bark);
            }
            s.Band(a+dir*.35f,a+dir*.46f,radius*1.06f,rank>1?Gold:Hide);
        }
        static void Plans(Sculpt s,int rank,bool grove)
        {
            Roll(s,Y*-.103f,Y*.212f,.021f,rank);
            Roll(s,V(.029f,-.091f,.015f),V(.006f,.235f,.01f),.015f,rank);
            s.Band(V(.014f,-.026f,.007f),V(.014f,-.009f,.007f),.039f,grove?Violet:Navy);
            s.Oval(V(.012f,-.016f,.048f),.011f,rank>1?Gold:Apple);
        }
        static void Bow(Sculpt s,int rank,bool grove)
        {
            int wood=grove?0x895532:Bark;
            for(int sign=-1;sign<=1;sign+=2)
            {
                Vector3 K(float y,float z)=>V(0,y*sign,z);
                var path=new[]{O,K(.055f,0),K(.113f,-.011f),K(.17f,-.045f),K(.224f,-.083f),
                    K(.28f,-.105f),K(.324f,-.101f),K(.35f,-.089f)};
                s.Sweep(path,new[]{.015f,.014f,.014f,.013f,.011f,.0085f,.007f,.004f},wood,8,.85f,X);
                s.Cord(.0018f,Linen,K(.344f,-.095f),K(0,-.095f));
                s.Turn(K(.306f,-.104f),K(.354f,-.086f),.0095f,.0035f,rank>1?Gold:Honey);
                s.Band(K(.042f,0),K(.061f,0),.0155f,rank>1?Gold:Honey);
                if(rank>=3||grove)
                {
                    s.Leaflet(K(.072f,0),K(.22f,-.046f),Z,.022f,Gold);
                    s.Leaflet(K(.11f,.008f),K(.18f,.014f),Z,.011f,grove?Jade:Ice);
                }
            }
            s.Band(-Y*.047f,Y*.047f,.016f,Hide);
        }
        static void Quiver(Sculpt s,int rank,bool grove)
        {
            int leather=rank>=3?(grove?Violet:Navy):Hide;
            s.Turn(O,Y*.284f,.038f,.055f,leather);
            s.Band(Y*.263f,Y*.284f,.057f,rank>1?Gold:Honey);
            s.Band(Y*.018f,Y*.04f,.043f,rank>1?Gold:Bark);
            s.Band(Y*.274f,Y*.286f,.047f,Ink);
            // Buckled sling wraps from the case toward the shoulder and belt.
            s.Cord(.012f,Hide,V(.018f,.035f,.028f),V(.052f,.043f,.083f),V(.108f,.092f,.143f));
            s.Cord(.013f,Hide,V(.022f,.213f,.04f),V(.056f,.246f,.078f),V(.093f,.255f,.149f));
            s.Band(V(.032f,.211f,.045f),V(.052f,.228f,.065f),.015f,Gold,6);
            for(int i=0;i<(s.low?3:7);i++)
            {
                Vector3 u=V(Cos(i*2.4f),0,Sin(i*2.4f));
                Vector3 a=Y*.277f+u*(.014f+.004f*i), b=Y*(.424f+.014f*Sin(i))+u*(.027f+i*.007f);
                s.Band(a,b,.004f,Honey,6);
                for(int k=-1;k<=1;k+=2)
                {
                    int col=grove?Jade:rank>2?Gold:Linen;
                    s.Leaflet(b-Y*.086f,b-Y*.004f+u*(k*.009f),u,.010f,col);
                }
            }
        }
        static void Glass(Sculpt s,int rank)
        {
            s.Band(O,Z*.164f,.021f,Hide);
            s.Band(Z*.057f,Z*.15f,.028f,Bronze);
            s.Band(Z*.15f,Z*.196f,.032f,rank>2?Blue:Ink);
            s.Band(Z*.182f,Z*.201f,.036f,Gold);
            s.Band(Z*.201f,Z*.203f,.029f,Iron);
            s.Bead(Z*.204f,V(.025f,.025f,.006f),Jade);
            s.Band(-Z*.01f,Z*.009f,.025f,Gold);
        }
    }
}
