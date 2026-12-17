using UnityEngine;
using static UnityEngine.Mathf;
using static Ascension.Workshop.Sculpt;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
        // Warped brim, woven rushes, coloured ribbon and plumes are built once per
        // style and shared by the whole formation. All offsets are in rig space.
        const int Rush=0xd8943c, Straw=0xffc75e, Silk=0xffe0a1, Amethyst=0xc340bb, Lamp=0xffdf68;

        static void Headdress(Sculpt s,Costume c)
        {
            bool miner=c.role=="Miner";
            bool scarf=c.role=="Fisher"&&!c.grove;
            int rank=c.rank;
            int crown=miner?(rank>=3||c.grove?Gold:Iron):scarf?Blue:Straw;
            int ribbon=scarf&&rank==1?Navy:miner?Gold:c.grove?Violet:rank>1?Blue:Rush;
            if(c.resource)
            {
                int n=s.low?12:36;
                float y=.113f;
                float edge=miner?.119f:.188f;
                if(!scarf)
                {
                    Vector3 Brim(int step,float v)
                    {
                        float a=2*PI*step/n;
                        float r=Lerp(.07f,edge,v);
                        float wave=miner?.001f:.006f*Cos(3*a)+.003f*Sin(6*a)+.002f*Cos(a*15);
                        return V(r*Sin(a),y+v*(wave-(miner?.006f:.027f)),r*Cos(a)*1.055f);
                    }
                    int rings=s.low||miner?1:7;
                    var seam=new Vector3[n+1];
                    for(int i=0;i<n;i++)
                    {
                        for(int j=0;j<rings;j++)
                        {
                            float u=j/(float)rings,v=(j+1f)/rings;
                            var a=Brim(i,u);var b=Brim(i,v);var d=Brim(i+1,u);var e=Brim(i+1,v);
                            s.Flat(a,b,e,d,miner?crown:(i+3*j)%5==1?Silk:j%2==0?Straw:0xf8b858,.79f);
                            s.Flat(d,e,b,a,miner?Bronze:Rush);
                        }
                        seam[i]=Brim(i,1);
                        if(!s.low&&!miner)
                            s.Cord(.0016f,i%2==0?Silk:Rush,Brim(i,.88f),Brim(i+1,1.012f));
                    }
                    seam[n]=seam[0];
                    s.Cord(miner?.005f:.0033f,miner||rank==4?Gold:Rush,seam);
                }
                s.Sweep(new[]{Y*(y-.014f),Y*y,Y*(y+.024f),Y*(y+.052f),Y*(y+.073f),Y*(y+.080f)},
                    new[]{.087f,.096f,.091f,.082f,.057f,.031f},crown,n,1.07f);
                s.Turn(Y*(y-.003f),Y*(y+.023f),.098f,.093f,ribbon,n,1.07f);
                if(!s.low)
                {
                    s.Turn(Y*(y+.020f),Y*(y+.025f),.094f,.093f,rank>=2||miner?Gold:Silk,n,1.07f);
                    if(!miner&&!scarf)
                        for(int i=0;i<3;i++)
                            s.Turn(Y*(.146f+i*.009f),Y*(.148f+i*.009f),.090f-i*.003f,.089f-i*.003f,Rush,n,1.064f);
                }
                if(scarf)
                {
                    s.Bead(V(-.046f,.108f,-.081f),V(.04f,.024f,.037f),Blue);
                    for(int i=0;i<2;i++)
                        s.Sweep(new[]{V(-.046f,.10f,-.084f),V(-.06f-i*.028f,.09f,-.126f),V(-.09f-i*.04f,.055f+i*.04f,-.176f),V(-.13f-i*.042f,.048f+i*.057f,-.204f)},
                            new[]{.016f,.024f,.029f,.007f},i==0?Navy:Blue,7,.21f,Y);
                }
                if(miner)
                {
                    Vector3 lamp=V(0,.132f,.088f);
                    s.Band(lamp,lamp+Z*.039f,.044f,Bronze,14);
                    s.Turn(lamp+Z*.021f,lamp+Z*.045f,.048f,.044f,Gold,16);
                    s.Bead(lamp+Z*.044f,V(.034f,.034f,.012f),Lamp,14,5);
                    s.Bead(lamp+V(-.009f,.007f,.055f),V(.015f,.014f,.004f),Linen);
                    if(!s.low)
                    {
                        s.Cord(.006f,Gold,lamp+Y*.04f,lamp+Y*.06f,lamp+Y*.06f-Z*.024f,lamp+Y*.034f-Z*.024f);
                        for(int sign=-1;sign<=1;sign+=2)
                            s.Cord(.005f,rank==4?Gilt:Gold,V(.057f*sign,.122f,.082f),V(.044f*sign,.174f,.056f),V(.026f*sign,.194f,0),V(.043f*sign,.163f,-.071f));
                    }
                }
                else if(rank>=3)
                {
                    var p=V(-.081f,.128f,.041f);
                    s.Oval(p,.026f,Gold);
                    s.Oval(p+Z*.012f,.018f,Jade);
                    if(!c.grove)
                    {
                        for(int j=0;j<2;j++)
                        {
                            var m=p+V(-.048f,.049f,-.018f);
                            s.Cord(.0035f,Gold,p,m,m+V(-.077f,.017f*j,-.062f));
                            for(int i=0;i<5;i++)
                            {
                                var q=m+V(-.014f*i,.004f*i*j,-.009f*i);
                                s.Leaflet(q,q+V(-.021f,.021f-j*.013f,-.026f),Y,.011f,(i+j)%2==0?Straw:Gold,.60f);
                            }
                        }
                    }
                }
            }
            if(c.grove)
            {
                Vector3 start=c.resource?V(-.082f,.142f,-.031f):V(-.063f,.112f,-.005f);
                int count=s.low?1:Min(4,1+rank);
                for(int i=0;i<count;i++)
                {
                    int n=s.low?3:6;
                    var stem=new Vector3[n+1];
                    for(int j=0;j<=n;j++)
                    {
                        float t=j/(float)n;
                        var p=start+V(-(.094f+.019f*i)*t,.041f*Sin(t*PI)-(.069f+.039f*i)*t*t,-t*(.123f+i*.019f));
                        stem[j]=p;
                        if(j==n)continue;
                        for(int sign=-1;sign<=1;sign+=2)
                        {
                            var q=p+V(-.041f+.016f*sign,-.052f*t+.023f*sign,-.047f);
                            s.Leaflet(p,q,V(.65f,1,-.14f),(.022f-.009f*t),j==0&&i==0?Leaf:(j+i)%2==0?Amethyst:Violet,.64f);
                        }
                    }
                    if(!s.low)s.Cord(.003f,Plum,stem);
                }
                if(!s.low)
                {
                    if(rank>=2)Blossom(s,start+V(-.026f,.004f,.022f),.026f,rank==4?Linen:0xfd8ac7);
                    if(rank==4)Blossom(s,start+V(-.062f,.001f,.012f),.022f,0xfdaee1);
                    if(c.resource)for(int d=-1;d<=1;d+=2)
                    {
                        var ear=V(d*.052f,.052f,.011f);
                        s.Leaflet(ear,ear+V(.079f*d,.03f,-.026f),Y,.019f,0xd78355,.49f);
                        s.Leaflet(ear+Z*.006f,ear+V(.066f*d,.026f,-.019f),Y,.01f,0xffcc92,.53f);
                    }
                }
            }
        }

        static void Pitchfork(Sculpt s,Costume c)
        {
            int metal=c.rank>=3?Gold:Steel;
            Haft(s,c.rank,-.564f,.202f);
            s.Turn(.156f*Y,.222f*Y,.021f,.012f,c.rank>1?Gold:Iron);
            s.Turn(.188f*Y,.414f*Y,.011f,.0007f,metal);
            for(int d=-1;d<=1;d+=2)
            {
                s.Sweep(new[]{Y*.197f,V(.009f*d,.224f),V(.042f*d,.238f),V(.070f*d,.261f),
                    V(.076f*d,.29f),V(.074f*d,.344f),V(.066f*d,.401f)},
                    new[]{.014f,.012f,.012f,.010f,.009f,.006f,.0008f},metal,9,.88f);
                if(c.rank==4)s.Leaflet(V(.007f*d,.185f),V(.053f*d,.29f),X,.008f,Gilt,.47f);
            }
            if(c.rank>=2)
            {
                s.Leaflet(Y*.171f,Y*.269f,X,.038f,Gold,.7f);
                s.Leaflet(Y*.196f+Z*.022f,Y*.248f+Z*.022f,X,.017f,c.grove?Jade:Blue,.6f);
            }
        }

        internal static Texture2D WorkIcon(bool grain)
        {
            var emblem=new Sculpt();
            var outfit=new Costume(grain?"Farmer":"Miner",3);
            if(grain)
            {
                Wheat(emblem,outfit);
                emblem.Stretch(0,O,V(1.42f,1,1));
            }
            else
            {
                Pick(emblem,outfit);
                emblem.Stretch(0,O,V(1.04f,1,1.45f));
            }
            emblem.Transform(0,O,Q(0,0,grain?22:36));
            return emblem.Icon(outfit.role,true);
        }

        static void Wheat(Sculpt s,Costume c)
        {
            int n=s.low?7:21;
            for(int i=0;i<n;i++)
            {
                float a=i*2.39996f;
                Vector3 v=V(Cos(a),0,Sin(a));
                float length=.193f+.035f*Sin(1.87f*i);
                Vector3 p=Y*length+v*(.045f+.029f*Sin(2.38f*i));
                s.Sweep(new[]{-Y*.092f+v*.035f,v*.014f,Y*.095f+v*.029f,p},
                        new[]{.0075f,.005f,.0045f,.004f},i%2==0?Rush:Gold,6);
                int begin=s.Count;
                int tone=i%3==0?Straw:Gold;
                s.Sweep(new[]{O,Y*.052f,Y*.105f},new[]{.011f,.018f,.001f},tone,6);
                if(!s.low)
                    for(int j=0;j<6;j++)
                    {
                        int sign=j%2==0?-1:1;
                        s.Leaflet(Y*(.012f*j),V(sign*(.025f-.002f*j),.039f+.012f*j,.005f),Z+X,.011f,
                            j%3==0?Silk:Straw,.81f);
                    }
                s.Transform(begin,p,Q(Cos(a)*13,i*13,-4+Sin(a)*18));
            }
            s.Turn(-Y*.038f,-Y*.006f,.03f,.025f,c.rank>1?c.grove?Violet:Blue:Hide);
            s.Band(-Y*.029f,-Y*.021f,.031f,Gold);
            if(!s.low && c.rank>2)s.Oval(V(0,-.022f,.031f),.014f,Jade);
        }

        static void Pick(Sculpt s,Costume c)
        {
            Haft(s,c.rank,-.225f,.273f);
            var p=Y*.259f;
            for(int sign=-1;sign<=1;sign+=2)
            {
                int n=s.low?4:10;
                var path=new Vector3[n+1];
                var widths=new float[n+1];
                var bevel=new Vector3[n+1];
                for(int j=0;j<=n;j++)
                {
                    float t=j/(float)n;
                    path[j]=p+V(.236f*sign*Sin(1.36f*t),-.128f*(1-Cos(1.36f*t)));
                    widths[j]=.029f*(1-Pow(t,1.87f))+.0006f;
                    bevel[j]=path[j]+V(sign*.42f*t,1,.02f)*widths[j];
                }
                s.Sweep(path,widths,c.rank==4?Gold:Steel,6,.66f,Y);
                if(!s.low)s.Cord(.003f,c.rank>=3?Gilt:Ice,bevel);
            }
            s.Turn(p-Y*.053f,p+Y*.023f,.024f,.035f,c.rank==1?Iron:Gold);
            s.Leaflet(p-Y*.063f,p+Y*.052f,X,.052f,c.rank>1?Gold:Steel,.63f);
            if(c.rank>=2)
                s.Leaflet(p-Y*.035f+Z*.032f,p+Y*.027f+Z*.032f,X,.024f,c.grove?Jade:Blue,.62f);
        }

        static void Ore(Sculpt s,Costume c)
        {
            var lip=V(0,-.11f);
            s.Sweep(new[]{lip-Y*.128f,lip-Y*.105f,lip-Y*.058f,lip},
                new[]{.044f,.089f,.106f,.096f},Hide,14,.88f);
            s.Turn(lip-Y*.024f,lip,.104f,.099f,c.rank>2?Gold:Honey,14,.88f);
            s.Band(lip-Y*.006f,lip+Y*.001f,.088f,Ink);
            for(int i=0;i<(s.low?5:11);i++)
            {
                float a=i*2.39996f;
                var v=V(Cos(a),0,Sin(a));
                var p=lip+v*(.02f+i*.0057f);
                int ore=c.grove?i%3==1?Jade:i%3==0?Violet:0xc67aff:c.rank==1?i%2==1?Iron:Steel:i%2==1?Blue:0x489eff;
                var dir=(Y+.74f*v).normalized;
                float h=c.rank==1&&!c.grove?.025f:.055f+.026f*Sin(i*3.8f);
                s.Sweep(new[]{p-dir*.023f,p+dir*h*.64f,p+dir*h},new[]{.025f,.022f,.001f},ore,5);
            }
            for(int d=-1;d<=1;d+=2)
            {
                s.Sweep(new[]{lip+X*.091f*d,V(.064f*d,-.025f),O},
                    new[]{.015f,.01f,.012f},Bark,7,.61f);
            }
            if(c.rank>1) s.Bead(lip+V(0,-.021f,.09f),V(.019f,.021f,.01f),Gold);
        }

        static void Lantern(Sculpt s,Costume c)
        {
            s.Cord(.006f,Bronze,O,V(.018f,-.041f),V(.059f,-.074f));
            var p=V(.058f,-.138f);
            s.Turn(p-Y*.045f,p+Y*.045f,.041f,.039f,Lamp,8);
            s.Turn(p+Y*.045f,p+Y*.075f,.055f,.014f,Gold);
            s.Turn(p-Y*.068f,p-Y*.045f,.034f,.052f,Bronze);
            for(int i=0;i<(s.low?4:8);i++)
            {
                var q=p+Q(0,i*(s.low?90:45))*X*.043f;
                s.Band(q-Y*.048f,q+Y*.047f,.004f,i%2==0?Gold:Bronze,6);
            }
        }

        static void Tackle(Sculpt s,Costume c)
        {
            // Slender split-cane rod with a cork grip. Extend over the right
            // shoulder and let the float fall under the last line guide.
            int n=s.low?6:18;
            var path=new Vector3[n+1];var radii=new float[n+1];
            Vector3 Rod(float t)=>V(.043f*t,.89f*t,-.109f*t*t);
            for(int i=0;i<=n;i++) {float t=i/(float)n;path[i]=Rod(t);radii[i]=Lerp(.016f,.004f,t);}
            s.Sweep(path,radii,Honey,9);
            s.Turn(Y*-.19f,Y*.079f,.024f,.017f,Hide);
            s.Band(Y*-.19f,Y*-.165f,.027f,c.rank>1?Gold:Rush);
            s.Band(Y*.077f,Y*.098f,.02f,Gold);
            Vector3 last=Rod(.087f);
            int guides=s.low?3:5;
            for(int i=1;i<=guides;i++)
            {
                float t=i/(float)guides;
                Vector3 p=Rod(t), v=p+V(0,0,-.017f);
                s.Turn(Rod(t-.019f),p,.022f-.01f*t,.022f-.01f*t,c.rank>1?Gold:Iron,7);
                var mid=(last+v)*.5f;
                s.Cord(.0018f,Ink,last,mid-Z*.026f,v);
                last=v;
            }
            // The line is in rod space, with gravity set by the carry angle.
            Vector3 fall=V(-.045f,-.511f,-.858f);
            var floatPos=last+fall*.195f;
            s.Cord(.0019f,Bark,last,last+fall*.272f);
            s.Bead(floatPos,V(.023f,.043f,.023f),Apple,9,5,Q(64));
            s.Band(floatPos-fall*.008f,floatPos+fall*.008f,.024f,Linen);
            var hook=last+fall*.271f;
            s.Sweep(new[]{hook,hook+fall*.035f,hook+fall*.048f+X*.012f,hook+fall*.037f+X*.038f,hook+fall*.011f+X*.031f},
                new[]{.004f,.005f,.005f,.0045f,.0003f},c.rank>2?Gold:Steel,7);
        }

        static void Trout(Sculpt s,Costume c)
        {
            for(int d=-1;d<=1;d+=2)
            {
                var p=V(.029f*d,-.064f+.016f*d,.008f);
                s.Cord(.0035f,Bark,O,p);
                var end=p-Y*.146f;
                s.Sweep(new[]{p,p-Y*.031f,p-Y*.067f,p-Y*.113f,end},
                    new[]{.006f,.03f,.039f,.021f,.008f},d==1?Ice:0x8caabd,9,.62f,X);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    s.Leaflet(end+Y*.013f,end+V(sign*.028f,-.039f),X,.012f,0x355679,.45f);
                    s.Leaflet(p-Y*.043f,p+V(sign*.045f,-.106f),X,.012f,0x517ca2);
                }
                if(!s.low)
                {
                    var gill=p+V(.008f*d,-.037f,.019f);
                    s.Cord(.003f,0xbf6746,gill-X*.019f,gill-Y*.009f,gill+X*.014f);
                    s.Oval(p+V(.005f,-.02f,.014f),.008f,Ink);
                    for(int i=0;i<5;i++)s.Oval(gill+V(d*.011f,-.015f-i*.013f,.001f),.003f,Steel);
                }
            }
        }

        static void Creel(Sculpt s,Costume c)
        {
            int n=s.low?7:13;
            int rows=s.low?3:7;
            Vector3 Knot(float index,float f)
            {
                float a=2*PI*index/n;
                float r=.066f+.052f*Sin(PI*f*.87f);
                return V(r*Sin(a),-.105f+f*.285f,.788f*r*Cos(a));
            }
            for(int i=0;i<n;i++)
            {
                for(int d=-1;d<=1;d+=2)
                {
                    var knots=new Vector3[rows+1];
                    for(int j=0;j<=rows;j++)
                        knots[j]=Knot(i+.5f*j*d,j/(float)rows);
                    s.Cord(.0039f,d>0?Straw:Honey,knots);
                }
            }
            s.Turn(Y*-.114f,Y*-.098f,.045f,.072f,Hide,12,.83f);
            s.Turn(Y*.166f,Y*.19f,.093f,.09f,c.rank>2?Gold:Honey,16,.81f);
            s.Bead(Y*.057f,V(.097f,.145f,.074f),0x584838,12,7);
            var start=s.Count;
            Trout(s,c);
            s.Transform(start,V(0,.247f,-.012f),Q(17,173,-27),1.14f);
            s.Cord(.012f,Hide,V(0,.184f,0),V(.045f,.256f,.054f),V(.096f,.237f,.153f),V(.144f,.097f,.17f));
        }

        static void WorkApron(Sculpt s)
        {
            Vector3 Cut(float u,float v)=>V((.086f+.053f*v)*u,.071f-.312f*v+.012f*u*u,.126f-.056f*u*u+.04f*v*v+.002f*Cos(12*u));
            int n=s.low?5:13;
            for(int i=0;i<n;i++)
            {
                float a=2f*i/n-1,b=2f*(i+1)/n-1;
                for(int j=0;j<4;j++)
                {
                    float v=j*.25f;
                    s.Flat(Cut(a,v),Cut(a,v+.25f),Cut(b,v+.25f),Cut(b,v),j==1?Bark:0xab5c2d,.79f);
                }
                s.Cord(.005f,Honey,Cut(a,0),Cut(b,0));
                s.Cord(.006f,Hide,Cut(a,1),Cut(b,1));
                s.Cord(.002f,Straw,Cut(a,.956f),Cut(b,.956f));
                s.Cord(.008f,Bark,Cut(a,.48f),Cut(b,.48f));
            }
            for(int d=-1;d<=1;d+=2)
            {
                s.Cord(.012f,Hide,Cut(d,0),V(.092f*d,.113f,.011f),V(.08f*d,.049f,-.09f));
                s.Oval(Cut(d,0),.014f,Gold);
            }
            var p=Cut(0,.435f);
            s.Bead(p,V(.039f,.027f,.01f),Gold);
            s.Bead(p+Z*.003f,V(.029f,.021f,.011f),Hide);
            s.Band(Cut(.57f,.37f),Cut(.57f,.686f),.012f,Steel);
            s.Band(Cut(.57f,.36f),Cut(.57f,.421f),.015f,Bark);
            if(!s.low)Crest(s,Cut(0,.748f)+Z*.016f,Q(-7),.051f,true);
        }
    }

    public sealed partial class Performer
    {
        Transform hat,net,lightCase,smock;
        void TradeKit()
        {
            hat=net=lightCase=smock=null;
            if(!outfit.resource&&!outfit.woodlandTrade)return;
            hat=Add(Part.Headdress);
            if(outfit.role=="Builder"&&outfit.rank==1)smock=Add(Part.WorkApron);
            if(cargo!=Ascension.Settlers.Goods.None)return;
            switch(outfit.role)
            {
                case "Farmer":
                    rightTool=Add(Part.Pitchfork);leftTool=Add(Part.Wheat);break;
                case "Fisher":
                    rightTool=Add(Part.Tackle);leftTool=Add(Part.Trout);net=Add(Part.Creel);break;
                case "Miner":
                    rightTool=Add(Part.Pick);leftTool=Add(Part.Ore);
                    if(outfit.rank>=3)lightCase=Add(Part.Lantern);
                    break;
            }
        }
        void HoldTools(ref Vector3 a,ref Vector3 b,float wave,float t)
        {
            float swing=Sin(t*2.1f);
            a=V(.213f,.602f+.018f*wave,.164f+.013f*wave);
            b=V(-.213f,.528f,.129f+.032f*wave);
            switch(outfit.role)
            {
                case "Farmer":
                    b=V(-.159f,.545f,.197f);
                    grip=Q(2+wave*9,6,-4);
                    offGrip=Q(16+wave*4,-9,31+swing*4);
                    break;
                case "Fisher":
                    grip=Q(-59+wave*3,21+swing*2,-5);
                    offGrip=Q(-wave*19,5,swing*5);
                    break;
                case "Miner":
                    a+=Y*.028f+X*.036f;
                    grip=Q(5+wave*6,-23,-18+swing*2);
                    offGrip=Q(-wave*14,-21,swing*5);
                    break;
            }
        }
        void FitTrade(Motion m)
        {
            if(!hat)return;
            void AttachAt(Transform item,int joint,Vector3 offset,Quaternion twist)
            {
                var q=Quaternion.Inverse(root.rotation)*joints[joint].rotation;
                var p=root.InverseTransformPoint(joints[joint].position);
                item.SetLocalPositionAndRotation(p+q*offset,q*twist);
            }
            AttachAt(hat,4,V(0,outfit.grove?.009f:.027f,outfit.grove?.026f:.017f),Q(outfit.grove?-11:-12,0,1));
            if(net) AttachAt(net,2,V(-.158f,-.094f,-.124f),Q(-4,0,6));
            if(lightCase) AttachAt(lightCase,0,V(.124f,.028f,.078f),Q(Sin(m.time*3)*6,0,-4));
            if(smock) AttachAt(smock,2,V(0,-.019f,-.007f),Q());
        }
    }
}
