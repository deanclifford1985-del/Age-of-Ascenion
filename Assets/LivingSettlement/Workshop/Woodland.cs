using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    // Detailed understory for visible M1B cells only. Each resource has a fixed
    // root. Separate boughs let the close camera look beneath intervening foliage.
    internal static class Woodland
    {
        static readonly Material[] transparent = new Material[6];
        internal static Material Screen(int step)
        {
            if(step==0)return WorkshopLibrary.Accessories(false);
            if(transparent[step])return transparent[step];
            var paint=new Material(Resources.Load<Shader>("WorkshopFoliage"))
            {
                name="Intervening branches "+step,enableInstancing=true,hideFlags=HideFlags.DontSave
            };
            paint.SetFloat("_Opacity",step switch { 1=>.64f,2=>.33f,3=>.1f,4=>.022f,_=>0 });
            transparent[step]=paint;
            return paint;
        }
        internal static void Clear()
        {
            foreach(var item in transparent)WorkshopLibrary.Drop(item);
        }

        internal const int Trunk=0,Pine=1,Oak=2,Maple=3,Berry=4,Roots=5,Stubble=6,Chip=7,Types=8;
        internal static float Size(Matrix4x4 tree)=>Clamp(tree.GetColumn(0).magnitude,.87f,1.17f);
        internal static Vector3 Bend(float h)=>V(.04f*Sin(h*4),0,.02f*Sin(h*7));

        // A cleared cell is passable. Keep the remaining bark and growth rings
        // very low and remove them completely if construction covers the cell.
        static void Stump(Sculpt s)
        {
            int n=s.low?8:17;
            float h=.153f;
            for(int i=0;i<n;++i)
            {
                Vector3 d=Dir(i*2*PI/n),e=Dir((i+1)*2*PI/n);
                float r=.166f+.013f*Sin(6*i);
                float q=.166f+.013f*Sin(6*(i+1));
                var tip=Y*h;
                s.Flat(d*r*1.4f-Y*.042f,d*r+tip,e*q+tip,e*q*1.4f-Y*.042f,
                    i%3==0?Umber:i%2==1?Sienna:Ochre,.43f);
                s.Flat(d*r+tip,d*.137f+tip,e*.137f+tip,e*q+tip,Umber);
                if(i%3==0)s.Turn(d*.1f+Y*.096f,d*.322f+Y*.031f,.067f,.017f,Sienna,7,.68f);
            }
            float[] widths={.137f,.102f,.093f,.056f,.047f};
            for(int i=0;i<(s.low?1:widths.Length);i++)
            {
                var p=Y*(h+i*.001f);
                s.Band(p-Y*.018f,p,widths[i],i%2==0?0xf7c477:0xb06732,16);
            }
            if(!s.low)
                for(int i=0;i<3;i++)
                {
                    Vector3 d=Dir(i*2.17f+.5f);
                    s.Cord(.004f,Umber,d*.145f+Y*(h+.003f),d*(i==0?.043f:.084f)+Y*(h+.006f));
                }
        }

        static void Splinter(Sculpt s)
        {
            s.Sweep(new[]{-X*.035f,Y*.006f,X*.046f+Y*.017f},
                new[]{.006f,.018f,.002f},0xffd688,5,.48f,Z);
            s.Cord(.0035f,0xbe7339,-X*.028f,Y*.004f,X*.019f+Y*.007f);
        }

        internal static Mesh Mesh(int kind,bool far=false)
        {
            string key=kind switch
            {
                Trunk=>"Heartwood",Pine=>"Fir",Oak=>"Oak",Maple=>"Maple",Berry=>"Berry briar",
                Stubble=>"Felled stump",Chip=>"Pine shaving",_=>"Understory"
            };
            if(far)key+=" · middle";
            return WorkshopLibrary.Object(key,()=>
            {
                var s=new Sculpt(far);
                if(kind==Trunk)Bole(s);
                if(kind==Pine)Cedar(s);
                if(kind is Oak or Maple)Leaves(s,kind==Maple);
                if(kind==Berry)Briar(s);
                if(kind==Roots)Thicket(s);
                if(kind==Stubble)Stump(s);
                if(kind==Chip)Splinter(s);
                return s.Finish(key);
            });
        }
        static Vector3 Dir(float a)=>V(Cos(a),0,Sin(a));
        const int Umber=0x613925, Sienna=0x844926,Ochre=0xb27336;
        static void Bole(Sculpt s)
        {
            var y=new[]{-.105f,.14f,.32f,.76f,1.17f,1.48f,1.86f};
            var rad=new[]{.207f,.147f,.12f,.106f,.09f,.068f,.033f};
            int sides=s.low?7:13;
            Vector3 Surface(int i,int k)
            {
                float v=i*2*PI/sides;
                return Dir(v+.09f*Sin(y[k]*2))*(rad[k]*(1+.092f*Sin(i*29+y[k]*5)))+
                    Y*y[k]+Bend(y[k]);
            }
            for(int i=0;i<sides;++i)
            {
                int tone=i%5==0?0x57301e:i%2==0?0x85502e:0x9d5f34;
                for(int j=0;j<y.Length-1;j++)
                    s.Flat(Surface(i,j),Surface(i,j+1),Surface(i+1,j+1),Surface(i+1,j),tone,j==0?.6f:.91f);
                if(!s.low)
                {
                    s.Cord(.005f,i%2==0?Umber:Ochre,Surface(i,1),Surface(i,2),Surface(i,3),Surface(i,4));
                    var branch=Surface(i,4);
                    if(i%3==0)
                    {
                        var dir=Dir(i*2*PI/sides);
                        var end=branch+dir*.185f+Y*.115f;
                        s.Turn(branch-dir*.044f,end,.057f,.035f,Umber);
                        s.Band(end,end+dir*.008f,.029f,Ochre,7);
                    }
                }
            }
            for(int j=0;j<6;j++)
            {
                var dir=Dir(j*1.047f);
                s.Sweep(new[]{V(.04f,.35f),dir*.15f+Y*.129f,dir*.31f+Y*.076f,dir*(.42f+.11f*Sin(j*2))+Y*.005f},
                    new[]{.061f,.088f,.058f,.015f},j%2==0?Umber:Sienna,7);
            }
        }
        static void Thicket(Sculpt s)
        {
            for(int i=0;i<(s.low?6:19);++i)
            {
                var side=Dir(i*2.4f);
                var origin=side*(.21f+.16f*Cos(4*i))+Y*.016f;
                var t=Vector3.Cross(Y,side);
                if(i%5==1)s.Bead(origin,V(.093f,.062f,.096f),i%2==0?0x827566:0x594e43,5,3);
                else for(int j=-1;j<=1;j++)
                    s.Leaflet(origin,origin+side*.163f+Y*(.12f+.048f*Sin(i))+j*t*.11f,t,.055f,
                        j==0?0x607b34:i%3==0?0x93aa38:0x405718);
            }
        }
        static void Cedar(Sculpt s)
        {
            s.Turn(Y*1.51f,Y*3.39f,.093f,.031f,Umber);
            for(int row=0;row<7;row++)
            {
                int n=s.low?6:10;
                float radius=.863f-.088f*row;
                int tone=row<2?0x19492f:row<5?0x2f6233:0x58823c;
                for(int j=0;j<n;j++)
                {
                    float a=2*PI*j/n+row*2.414f;
                    var d=Dir(a);var side=Dir(a+PI*.5f);
                    var p=Y*(1.68f+.246f*row+.063f*Sin(11*j+row));
                    var start=p+Y*.109f;
                    var outer=p+d*radius*(.935f+.092f*Sin(17*j+row*4))-Y*(.26f+.062f*Cos(j*5+row));
                    float width=.31f-row*.025f;
                    if(!s.low)s.Turn(p-Y*.034f,Vector3.Lerp(p,outer,.72f),.051f,.019f,Umber,6);
                    s.Leaflet(start+Y*.267f,outer,side,width,tone,.68f);
                    if(s.low)continue;
                    for(int k=-2;k<=2;k++)
                    {
                        var root=Vector3.Lerp(start,outer,.237f+.16f*Abs(k));
                        var end=outer+side*(k*width*.38f)+Y*(.075f*Abs(k)-.108f)-d*.04f;
                        s.Leaflet(root+Y*.1f,end,side,width*.412f,k%2==0?(row<4?0x457139:0x749434):tone,.72f);
                    }
                }
            }
            for(int j=0;j<7;++j)s.Leaflet(Y*3.03f,Y*3.65f+Dir(.898f*j)*.131f,Dir(.898f*j+PI*.5f),.119f,0x699431,.59f);
        }
        static void Leaves(Sculpt s,bool gold)
        {
            int dark=gold?0x935320:0x375d28,baseColor=gold?0xcb721f:0x527c23;
            int mid=gold?0xeaa529:0x71972b,lit=gold?0xffcf4a:0xb3bb42;
            for(int i=0;i<13;i++)
            {
                var d=Dir(i*2.4f);
                float t=i/12f;
                var at=d*(.54f-.472f*t*t)+Y*(1.766f+t*1.014f+.148f*Sin(4*i));
                float r=.462f-.106f*t;
                if(!s.low)s.Sweep(new[]{Y*1.3f,at*.52f+Y*.623f,at},new[]{.083f,.061f,.023f},Umber,6);
                s.Bead(at,V(r,r*.89f,r),t<.3f?dark:t>.8f?mid:baseColor,8,4,Q(-11*i,16*i));
                if(s.low)continue;
                for(int j=0;j<28;j++)
                {
                    float y=.056f+j/28f*1.03f;
                    Vector3 v=Dir(2.3999f*j)*Sqrt(Clamp01(1-y*y))+Y*y;
                    Vector3 p=at+v*r*.89f;
                    var right=Dir(2.3999f*j+PI*.5f);
                    s.Leaflet(p-Y*.066f,p+v*.146f+right*.041f,right,.109f,
                        (j+i)%5==1||y>.77f?lit:j%3==0?baseColor:mid,.68f);
                }
            }
        }
        static void Briar(Sculpt s)
        {
            for(int i=0;i<13;i++)
            {
                float u=i*2.39f;
                var d=Dir(u);
                var side=Dir(u+PI*.5f);
                var top=d*(.216f+i*.022f)+Y*(.789f-.018f*i+.116f*Sin(i*4));
                s.Sweep(new[]{Y*-.037f,top*.39f-Y*.083f,top},new[]{.047f,.023f,.009f},Umber,6);
                s.Bead(top-Y*.133f,V(.23f,.248f,.215f),0x385927,7,4);
                for(int j=0;j<(s.low?5:15);++j)
                {
                    var f=Dir(j*2.4f);
                    var p=top+f*.077f;
                    var end=p+f*(.237f-.073f*Cos(i)) +Y*(.16f*Sin(j*21)-.068f);
                    int hue=j%3==1?0x98ac32:j%2==1?0x597d1d:0x719934;
                    s.Leaflet(p-Y*.037f,end,Vector3.Cross(f,Y),.112f,hue,.56f);
                }
                int count=s.low?2:7;
                for(int j=0;j<count;j++)
                {
                    var pos=top+d*.126f+side*(.085f*Sin(j*3.67f))+Y*(.108f-.031f*j)+d*.034f*Cos(3*j);
                    float r=s.low?.076f:.045f+.01f*Cos(23*i+j);
                    s.Bead(pos,V(r,r*1.10f,r),j%2==0?0xc31b32:0xf03239,8,5);
                    if(!s.low)
                    {
                        s.Oval(pos+(d+Y)*r*.56f,.012f,0xfd9790);
                        s.Turn(pos+Y*.045f,pos+Y*.067f,.016f,.006f,Leaf,5);
                    }
                }
            }
        }
    }
}
