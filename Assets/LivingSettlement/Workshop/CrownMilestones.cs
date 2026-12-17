using UnityEngine;
using static UnityEngine.Mathf;
using static Ascension.Workshop.Sculpt;

namespace Ascension.Workshop
{
    internal static partial class CrownPlots
    {
        const int Stone=0xd7bd94, Limestone=0xffe6bf, Shade=0xb28d72,
            Pine=0x216955, Moss=0x47a865, Bud=0xde87e5;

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
            s.Band(Y*2.938f,Y*3.006f,1.027f,Gold,24);
            s.Band(Y*3.449f,Y*3.571f,1.092f,Navy,24);
            s.Panel(V(0,.67f,-.779f),V(.616f,1.079f,.094f),Bark);
            s.Band(V(0,1.172f,-.826f),V(0,1.172f,-.753f),.305f,Bark,14);
            for(int j=0;j<3;j++)s.Panel(V(0,.118f+.084f*j,-1.245f+.152f*j),V(1-.071f*j,.152f,.33f),Stone);
            s.Oval(V(.187f,.718f,-.842f),.06f,Gold);
            Cone(s,Y*3.594f,1.175f,1.04f);
        }

        static void Sentinel(Sculpt s,bool sanctuary)
        {
            float w=sanctuary?1.12f:.72f;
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
                var tip=axis*(sanctuary?1.095f:.84f)+Y*(3.11f+.17f*Sin(j*1.67f));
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
            s.Band(Y*2.83f,Y*2.94f,1.172f,Gold,20);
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
