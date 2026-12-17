using UnityEngine;
using static UnityEngine.Mathf;
using static Ascension.Workshop.Sculpt;

namespace Ascension.Workshop
{
    internal static partial class CrownPlots
    {
        const int Stone=0xd7bd94, Limestone=0xffe6bf, Shade=0xb28d72,
            Pine=0x216955, Moss=0x47a865, Bud=0xde87e5;

        static void Terrace(Sculpt s,bool grove,bool keep)
        {
            // A low circular plinth seats the same 3 x 3 footprint on a slope.
            s.Turn(-.344f*Y,.1f*Y,1.405f,1.241f,grove?Pine:Slate,24);
            for(int j=0;j<22;++j)
            {
                if(j==10 || j==11 || j==12)continue;
                var q=Q(0,360*j/22f);
                var a=q*Z;
                float h=.089f+Cos(j*6.73f)*.037f;
                if(grove || j%5==0)
                {
                    s.Bead(a*1.19f+h*Y,V(.241f,.16f,.228f),j%2==0?Moss:Pine,7,4,q);
                    if(!s.low)s.Oval(a*1.22f+(h+.151f)*Y,.063f,grove?Bud:Gilt);
                }
                else s.Panel(a*1.222f+h*Y,V(.342f,keep?.227f:.133f,.226f),j%3==0?Steel:Shade,q);
            }
        }

        static void Fort(Sculpt s)
        {
            // The main tower and twin gatehouses sit behind the original door.
            void Block(float x,float y,float z,float w,float h,float d,int tint)=>
                s.Panel(V(x,y,z),V(w,h,d),tint);
            var center=Z*.396f;
            s.Band(center+Y*.099f,center+Y*2.476f,.964f,Limestone,24);
            for(int j=0;j<4;j++)
            {
                float y=.354f+j*.634f;
                s.Band(center+Y*y,center+Y*(y+.085f),.989f,j==3?Gold:Shade,24);
            }
            for(int j=0;j<10;j++)
            {
                var q=Q(0,36*j);
                var a=q*Z;
                s.Panel(center+a*.933f+Y*1.885f,V(.234f,.583f,.101f),Navy,q);
                s.Panel(center+a*.994f+Y*1.885f,V(.112f,.446f,.062f),Gilt,q);
                s.Panel(center+a*1.011f+Y*2.351f,V(.277f,.164f,.153f),Limestone,q);
            }
            Cone(s,center+Y*2.542f,1.09f,1.221f);
            Block(0,.813f,-.735f,1.956f,1.438f,.494f,Stone);
            Block(0,1.513f,-.745f,1.802f,.132f,.655f,Slate);
            Block(0,.653f,-1,.748f,1.231f,.146f,Oak);
            s.Band(V(0,1.079f,-1.069f),V(0,1.079f,-.936f),.366f,Oak,16);
            for(int j=-3;j<=3;j++)
                Block(j*.1f,.744f,-1.082f,.078f,1.076f-j*j*.017f,.06f,j%2==0?Bark:Ash);
            foreach(float h in new[]{.493f,.958f})Block(0,h,-1.134f,.732f,.07f,.04f,Iron);
            Block(0,.144f,-1.26f,1.089f,.187f,.413f,Stone);
            for(int j=0;j<2;j++)
            {
                float x=j==0?-.884f:.884f;
                var b=V(x,.02f,-.767f);
                s.Turn(b,b+Y*1.872f,.478f,.384f,Limestone,20);
                foreach(float y in new[]{.216f,.471f,1.494f,1.833f})
                    s.Band(b+Y*y,b+Y*(y+.11f),y>1?.445f:.497f,y>1?Gold:Shade,20);
                Cone(s,b+Y*1.971f,.542f,.897f);
                Block(x,1.148f,-1.174f,.347f,.681f,.062f,Blue);
                s.Panel(V(x,1.118f,-1.219f),V(.19f,.19f,.055f),Gold,Q(0,0,45));
                for(int k=-1;k<=1;k+=2)
                {
                    var p=V(x+k*.401f,1.097f,-.813f);
                    s.Panel(p,V(.055f,.336f,.138f),Iron);
                }
            }
            for(int j=-2;j<=2;j++) Block(j*.163f,1.689f,-.926f,.118f,.219f,.198f,Limestone);
            s.Panel(V(0,1.537f,-1.117f),V(.302f,.302f,.062f),Gold,Q(0,0,45));
            s.Panel(V(0,1.537f,-1.153f),V(.208f,.208f,.055f),Blue,Q(0,0,45));
        }

        static void Cone(Sculpt s,Vector3 a,float r,float h)
        {
            int rings=s.low?3:6;
            s.Band(a-.086f*Y,a,r,Gold,24);
            for(int i=0;i<rings;i++)
            {
                float u=i/(float)rings,v=(i+1)/(float)rings;
                s.Turn(a+Y*h*u,a+Y*h*v,r*(1.02f-u*.95f),r*(1-v*.95f),i%2==0?Blue:Lapis,24);
            }
            if(!s.low)for(int j=0;j<8;j++)
            {
                var arm=Q(0,j*45)*Z;
                s.Band(a+arm*r,a+Y*h+arm*.05f*r,.017f*r,Gilt,6);
            }
            s.Oval(a+Y*h,r*.094f,Gold);
        }

        static void Watch(Sculpt s)
        {
            // Round stone shaft, timber corbels, open observation gallery and
            // a pennant visible above the blue slate roof at strategic zoom.
            s.Turn(.081f*Y,.35f*Y,1.08f,.87f,Slate,24);
            for(int j=0;j<8;j++)
            {
                float h=.275f+j*.287f,r=.808f-j*.028f;
                s.Turn(h*Y,(h+.294f)*Y,r,r-.038f,j%2==0?Stone:Limestone,24);
            }
            for(int j=0;j<8;j++)
            {
                var q=Q(0,22.5f+j*45);
                var v=q*Z;
                s.Turn(v*.545f+Y*1.854f,v*.923f+Y*2.44f,.107f,.127f,Oak,8);
                s.Band(v*.79f+Y*2.48f,v*.79f+Y*3.575f,.065f,Honey,8);
                s.Band(v*.79f+Y*2.95f,v*.79f+Y*3.026f,.082f,Gold,8);
                s.Panel(v*.873f+Y*2.78f,V(.727f,.412f,.157f),j%2==0?Ash:Oak,q);
                if(j%2==0)s.Panel(v*.782f+Y*1.429f,V(.093f,.54f,.283f),Navy,q);
                if(s.low)continue;
                s.Panel(v*.972f+Y*2.71f,V(.365f,.52f,.054f),Blue,q);
                s.Panel(v*1.008f+Y*2.74f,V(.195f,.195f,.049f),Gold,q*Q(0,0,45));
            }
            s.Band(Y*2.422f,Y*2.584f,1.095f,Oak,24);
            s.Band(Y*2.564f,Y*2.627f,1.099f,Gold,24);
            // A narrow balustrade preserves the gap below the roof.
            for(int j=0;j<8;j++)
            {
                var a=Q(0,j*45)*Z;
                s.Band(a*.969f+Y*2.97f,Q(0,45)*a*.969f+Y*2.97f,.043f,Gold,6);
            }
            s.Band(Y*2.612f,Y*2.645f,.95f,Oak,24);
            s.Oval(Y*3.213f,.145f,Gilt);
            s.Band(Y*3.449f,Y*3.571f,1.092f,Navy,24);
            s.Panel(V(0,.67f,-.779f),V(.616f,1.079f,.094f),Bark);
            s.Band(V(0,1.172f,-.826f),V(0,1.172f,-.753f),.305f,Bark,14);
            for(int j=0;j<3;j++)s.Panel(V(0,.118f+.084f*j,-1.245f+.152f*j),V(1-.071f*j,.152f,.33f),Stone);
            s.Oval(V(.187f,.718f,-.842f),.06f,Gold);
            Cone(s,Y*3.594f,1.175f,1.04f);
        }

        static void Sanctuary(Sculpt s)
        {
            // Two flowering boughs arch around the central turquoise heart.
            // Framing the entrance distinguishes B03 from the observation tree.
            s.Turn(Y*.076f,Y*1.742f,1.099f,.771f,Ash,24);
            s.Turn(Y*1.59f,Y*2.32f,.806f,1.017f,Bark,24);
            s.Band(Y*2.264f,Y*2.349f,1.042f,Gold,22);
            for(int j=0;j<10;j++)
            {
                if(j==5)continue;
                var radial=Q(0,36*j)*Z;
                var foot=radial*1.12f;
                s.Sweep(new[]{foot*1.14f+Y*.113f,foot*.861f+Y*1.21f,foot*.948f+Y*2.328f},
                    new[]{.275f,.188f,.243f},j%2==0?Honey:Oak,8);
                s.Bead(foot+Y*1.02f,V(.235f,.76f,.235f),Gold);
                s.Bead(foot+radial*.094f+Y*1.03f,V(.174f,.642f,.174f),Jade);
                s.Leaflet(foot+Y*1.6f,foot+Y*2.56f-radial*.177f,Q(0,90)*radial,.245f,Linen);
            }
            for(int k=-1;k<=1;k+=2)
            {
                var fork=V(k*.694f,2.767f,.224f);
                var tip=V(k*1.037f,3.294f,.11f);
                s.Sweep(new[]{V(.24f*k,2),fork,tip,tip+V(-k*.321f,.62f)},new[]{.394f,.26f,.209f,.12f},Honey,10);
                s.Cord(.046f,Gold,fork-Z*.24f,tip-Z*.19f,tip+V(-k*.199f,.49f));
                for(int n=0;n<6;n++)
                {
                    var b=tip+V(k*.21f*Cos(n*2.73f),.259f+.53f*Sin(n*2.73f),.481f*Cos(n*4.23f));
                    s.Bead(b,V(.499f,.383f,.44f),n%2==0?Pine:Moss);
                    s.Bead(b+Y*.22f-Z*.123f,V(.436f,.34f,.403f),n%3==1?Bud:Violet);
                    if(!s.low)for(int i=-1;i<=1;i+=2)
                        s.Oval(b+V(i*.249f,.344f,-.398f),.11f,i>0?Bud:Linen);
                }
                var p=V(k*.221f,2.074f,-1.136f);
                s.Cord(.054f,Linen,p,V(k*.562f,2.386f,-1.152f),V(k*.747f,2.921f,-1.091f));
                s.Cord(.043f,Linen,p,V(k*.243f,2.578f,-1.164f));
                s.Cord(.032f,Linen,V(k*.621f,2.557f,-1.148f),V(k*.914f,2.701f,-1.11f));
            }
            s.Turn(Y*2.316f,Y*3.514f,1.031f,.384f,Pine,18);
            s.Bead(Y*3.749f,V(.446f,1.064f,.478f),Jade,8,4);
            for(int j=0;j<6;j++)
            {
                var a=Q(0,j*60)*Z;
                s.Cord(.054f,Gold,Y*3.144f+a*.59f,Y*4.063f+a*.464f,Y*4.921f);
            }
            s.Oval(Y*4.951f,.167f,Gilt);
            s.Bead(V(0,1.024f,-.929f),V(.583f,1.183f,.268f),Gold);
            s.Bead(V(0,.987f,-1.036f),V(.457f,1.096f,.274f),Pine);
            s.Oval(V(0,1.729f,-1.246f),.135f,Jade);
            s.Panel(V(0,.119f,-1.305f),V(1.085f,.202f,.325f),Stone);
        }

        static void Sentinel(Sculpt s)
        {
            const float w=.72f;
            s.Turn(.075f*Y,Y*1.83f,w,w*.531f,Oak,20);
            s.Turn(Y*1.71f,Y*3.032f,w*.555f,w*.347f,Ash,18);
            for(int j=0;j<9;j++)
            {
                float a=40*j;
                var axis=Q(0,a)*Z;
                var side=Q(0,a)*X;
                if(j!=4 && j!=5)s.Sweep(new[]{axis*1.27f+Y*.089f,axis*w*.92f+Y*.437f,axis*w*.47f+Y*1.39f},
                    new[]{.115f,.259f,.153f},j%2==0?Ash:Bark,8);
                var joint=axis*.605f+Y*(1.979f+.09f*Cos(a));
                var tip=axis*.84f+Y*(3.11f+.17f*Sin(j*1.67f));
                s.Sweep(new[]{axis*.17f+Y*1.241f,joint,tip},new[]{.25f,.113f,.058f},j%3==0?Honey:Ash,8);
                s.Cord(.036f,Gold,joint+axis*.093f,tip+axis*.047f,tip-axis*.33f+Y*.44f);
                s.Bead(tip+Y*.623f,V(.537f,.54f,.459f),j%2==0?Pine:Moss,10,6,Q(0,a,17));
                s.Bead(tip+Y*1.019f,V(.434f,.352f,.412f),j%2==0?Violet:Bud);
                if(!s.low)for(int k=0;k<4;k++)
                {
                    var p=tip+Y*(.932f+.19f*Sin(j*1.31f+k*2.1f))+side*(k-1.5f)*.16f+axis*.357f;
                    s.Bead(p,V(.131f,.154f,.123f),k==1?Linen:Bud);
                }
                s.Leaflet(tip-Y*.461f,tip-axis*.3f+Y*.311f,side,.197f,Gold);
                s.Oval(tip+axis*.04f,.081f,Jade);
            }
            s.Turn(Y*2.545f,Y*2.85f,.54f,1.17f,Pine,20);
            s.Band(Y*2.83f,Y*2.925f,1.172f,Gold,20);
            s.Band(Y*2.922f,Y*2.934f,1.057f,Bark,20);
            s.Bead(Y*4.399f,V(.716f,.661f,.711f),Pine);
            s.Bead(Y*4.773f,V(.52f,.385f,.52f),Bud);
            s.Bead(Y*.73f-Z*w*.804f,V(.43f,.821f,.188f),Gold);
            s.Bead(Y*.702f-Z*w*.843f,V(.334f,.746f,.24f),Pine);
            s.Oval(Y*1.221f-Z*(w+.05f),.139f,Jade);
            for(int k=-1;k<=1;k+=2)
            {
                var p=V(k*.26f,1.67f,-.45f);
                s.Cord(.044f,Linen,p,V(k*.55f,1.86f,-.596f),V(k*.592f,2.263f,-.609f));
                s.Cord(.035f,Linen,p,V(k*.324f,2.063f,-.528f));
            }
            s.Panel(V(0,.124f,-1.089f),V(.964f,.183f,.531f),Stone);
        }
    }
}
