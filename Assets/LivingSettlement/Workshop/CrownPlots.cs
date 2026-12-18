using UnityEngine;
using Ascension.Settlers;
using static UnityEngine.Mathf;
using static Ascension.Workshop.Sculpt;

namespace Ascension.Workshop
{
    // Built from the same painted timber, hardware and cloth as the wagon and
    // construction rig. Reuse one mesh per stage and detail across the village.
    internal static partial class CrownPlots
    {
        const int Ash=0x9a5230,Oak=0x663722,Clay=0x954e30,Chalk=0xffdda6,Slate=0x455876,
            Straw=0xffca4e,Reed=0xb9bf43,Loam=0x623b2c,Corn=0xf8b925,Lapis=0x327bc1;

        internal static Mesh Model(Facility use,int crop,bool low,Nation nation=Nation.Crown)=>
            WorkshopLibrary.Object($"{nation}.{use}.{crop}.{low}",
                ()=>Carve(use,crop,low,nation).Finish(Settlement.BuildingName(use)));

        internal static Sculpt Carve(Facility use,int crop,bool low,Nation nation=Nation.Crown)
        {
            var s=new Sculpt(low);
            bool farm=use==Facility.Farm,range=use==Facility.ArcheryRange;
            void Box(Vector3 a,Vector3 b,int dye)=>s.Panel(a,b,dye);
            void Rail(Vector3 a,Vector3 b,float d,int dye)
            {
                var up=Abs((b-a).normalized.y)>.96f?Z:Y;
                s.Panel((a+b)*.5f,V(d,d,(b-a).magnitude+.02f),dye,Quaternion.LookRotation(b-a,up));
            }
            void Pole(Vector3 a,float h,float width)
            {
                s.Turn(a-Y*.12f,a+Y*h,width,width*.88f,Oak,8);
                s.Band(a+Y*(h-.12f),a+Y*(h-.06f),width*1.06f,Gold,8);
                s.Turn(a+Y*h,a+Y*(h+.098f),width*1.02f,.008f,Honey,8);
            }
            void Flag(Vector3 a,float h)
            {
                Pole(a,h,.055f);
                for(int i=0;i<4;++i)
                {
                    var pt=a+V(.09f+.161f*i,h-.33f+i*.03f,.057f*Sin(i*2));
                    s.Panel(pt,V(.173f,.42f-i*.041f,.031f),i==3?Gold:i%2==0?Blue:Lapis,Q(0,7*Cos(i),4));
                    if(i==1)s.Panel(pt-Z*.022f,V(.14f,.14f,.032f),Gold,Q(0,0,45));
                }
                s.Oval(a+Y*(h+.085f),.065f,Gilt);
            }
            void Bin(Vector3 a,bool ore)
            {
                s.Turn(a,a+Y*.43f,.202f,.253f,Amber,10);
                foreach(float h in new[]{.07f,.34f})s.Band(a+Y*h,a+Y*(h+.052f),.228f+h*.094f,Iron,10);
                s.Bead(a+Y*.423f,V(.247f,.104f,.247f),ore?Slate:Straw);
                if(low)return;
                for(int j=0;j<13;j++)
                {
                    var pt=a+V(Cos(2.4f*j),0,Sin(2.4f*j))*(.061f*Sqrt(j));
                    s.Bead(pt+Y*(.525f-.005f*j),V(.061f,.053f,.054f),
                        ore?(j%3==0?Gold:Steel):j%2==0?Gilt:Corn,5,3,Q(0,j*43));
                }
            }
            void Wall(float half,float baseY,float height,float z,float depth)
            {
                Box(V(0,baseY+height*.5f,z),V(half*2,height,depth),Chalk);
                for(int k=-1;k<=1;k+=2)
                {
                    float x=k*half;
                    Box(V(x,baseY+height*.5f,z),V(.105f,height+.06f,depth+.042f),Oak);
                    Box(V(x,baseY+height*.48f,z),V(.149f,height*.69f,depth*.34f),Navy);
                    for(int j=-1;j<=1;j+=2)
                    {
                        float face=z+depth*.5f*j;
                        Box(V(x,baseY+height*.5f,face),V(.151f,height+.052f,.14f),Ash);
                        Rail(V(x,baseY+height*.58f,face),V(x*.53f,baseY+height,face),.091f,Oak);
                    }
                }
                foreach(float y in new[]{baseY,baseY+height})Box(V(0,y,z),V(half*2+.17f,.132f,depth+.15f),Oak);
            }
            void Gable(float half,float eaves,float rise,float z,float depth,int tint)
            {
                for(int k=-1;k<=1;k+=2)
                {
                    float a=k*half;
                    float slope=Atan2(rise,half)*Rad2Deg;
                    int n=low?3:6;
                    float len=Sqrt(half*half+rise*rise);
                    for(int j=0;j<n;j++)
                    {
                        float f=(j+.5f)/n;
                        s.Panel(V(a*f,eaves+rise*(1-f)-j*.011f,z),V(len/n+.078f,.104f,depth+.04f*Sin(j)),
                            j%2==0?tint:tint==Blue?Lapis:Honey,Q(0,0,-k*slope));
                        if(!low && tint==Blue)for(int i=-2;i<3;i++)
                            s.Panel(V(a*f+k*.036f,eaves+rise*(1-f)-j*.011f+.052f,z+(i+.41f*(j%2))*depth/5.8f),
                                V(len/n+.024f,.029f,.036f),Navy,Q(0,0,-k*slope));
                    }
                    Box(V(a,eaves-.047f,z),V(.122f,.135f,depth+.092f),Honey);
                    for(int side=-1;side<=1;side+=2)
                    {
                        float face=z+side*depth*.5f;
                        Rail(V(a,eaves-.058f,face),V(0,eaves+rise+.069f,face),.122f,Oak);
                        Rail(V(a,eaves+.02f,face+.041f*side),V(0,eaves+rise+.117f,face+.041f*side),.046f,Gold);
                    }
                }
                Box(V(0,eaves+rise+.058f,z),V(.163f,.163f,depth+.18f),Blue);
                s.Band(V(0,eaves+rise+.14f,z-depth*.5f-.118f),V(0,eaves+rise+.14f,z+depth*.5f+.118f),.041f,Gold,7);
            }
            void Fence(float y)
            {
                for(int k=-1;k<=1;k+=2)
                {
                    for(int j=-1;j<=1;j++)
                        Pole(V(k*1.33f,y,1.29f*j),.52f,.079f);
                    for(int j=0;j<2;j++)
                    {
                        float h=y+.19f+j*.198f;
                        Box(V(k*1.33f,h,0),V(.063f,.086f,2.61f),j==0?Amber:Honey);
                        if(k==1)Box(V(0,h,1.31f),V(2.6f,.091f,.066f),j==0?Amber:Honey);
                    }
                }
            }

            // Sink a shallow foundation into the slopes. No colliders or NavMesh
            // components are created here. The simulation owns all occupancy.
            if(use==Facility.Watchtower || use==Facility.Keep)
                Terrace(s,nation==Nation.Grove,use==Facility.Keep);
            else Box(V(0,-.137f,0),V(2.73f,.466f,2.64f),farm?Loam:use==Facility.Excavation?Slate:0x906241);
            switch(use)
            {
                case Facility.Blacksmith:
                case Facility.Armorsmith:
                case Facility.Fletcher:
                case Facility.Armory:
                case Facility.SiegeWorkshop:
                    if(nation==Nation.Crown)
                    {
                        bool vault=use==Facility.Armory;
                        float eaves=vault?1.594f:1.194f;
                        Wall(.927f,.134f,eaves-.134f,.476f,1.382f);
                        Gable(1.115f,eaves,.598f,.447f,1.67f,Blue);
                        Flag(V(0,eaves+.684f,.851f),.617f);
                    }
                    TradeFront(s,use,nation==Nation.Grove);
                    break;
                case Facility.Keep:
                    if(nation==Nation.Grove)Sanctuary(s);
                    else
                    {
                        Fort(s);
                        Flag(V(0,3.532f,.39f),1.012f);
                    }
                    break;
                case Facility.Watchtower:
                    if(nation==Nation.Grove)Sentinel(s);
                    else
                    {
                        Watch(s);
                        Flag(V(0,4.43f,0),.829f);
                    }
                    break;
                case Facility.Cottage:
                    for(int i=0;i<6;i++)Box(V(-.90f+i*.36f,.186f,-.686f),V(.352f,.223f,.395f),i%2==0?Steel:Slate);
                    Wall(1.02f,.228f,1.18f,.24f,1.61f);
                    for(int j=0;j<6;j++)
                        Box(V(0,1.47f+j*.123f,.24f),V(1.96f-.29f*j,.14f,1.615f),j%2==0?Ash:Honey);
                    Gable(1.28f,1.387f,.92f,.24f,2.18f,Blue);
                    Box(V(.684f,1.87f,.63f),V(.339f,1.305f,.323f),Slate);
                    Box(V(.684f,2.54f,.63f),V(.442f,.159f,.416f),Steel);
                    Box(V(.684f,2.638f,.63f),V(.3f,.041f,.287f),Ink);
                    for(int j=0;j<6;j++)Box(V(-.208f+j*.083f,.741f,-.59f),V(.08f,1.04f,.087f),j%2==0?Oak:Ash);
                    for(int k=-1;k<=1;k+=2)
                    {
                        float x=k*.651f;
                        Box(V(x,.85f,-.59f),V(.438f,.523f,.077f),Oak);
                        Box(V(x,.85f,-.64f),V(.364f,.453f,.047f),Gilt);
                        Box(V(x,.85f,-.68f),V(.052f,.45f,.044f),Oak);
                        Box(V(x,.85f,-.68f),V(.364f,.057f,.044f),Oak);
                        Box(V(x,.534f,-.70f),V(.563f,.154f,.25f),Honey);
                        for(int n=-1;n<=1;n++)s.Oval(V(x+n*.151f,.669f,-.787f),.089f,n==0?Apple:Leaf);
                        Box(V(0,.184f,-1+.16f*k),V(.73f,.218f+.104f*k,.305f),Honey);
                    }
                    s.Oval(V(.143f,.767f,-.663f),.053f,Gold);
                    s.Panel(V(0,1.715f,-.655f),V(.333f,.333f,.084f),Gold,Q(0,0,45));
                    s.Oval(V(0,1.715f,-.727f),.131f,Navy);
                    break;
                case Facility.Granary:
                    for(int k=-1;k<=1;k+=2)for(int i=-1;i<=1;i+=2)
                        Pole(V(k*.88f,.078f,.36f+i*.611f),.83f,.132f);
                    Box(V(0,.49f,.349f),V(2.39f,.164f,1.752f),Oak);
                    Wall(.976f,.554f,.906f,.35f,1.32f);
                    for(int j=0;j<8;j++)Box(V(-.798f+j*.228f,1.06f,-.346f),V(.201f,.841f,.072f),j%2==0?Honey:Amber);
                    for(int j=0;j<5;j++)Box(V(0,1.52f+j*.091f,.35f),V(1.81f-.35f*j,.12f,1.32f),Ash);
                    Gable(1.31f,1.428f,.635f,.35f,1.925f,Straw);
                    for(int j=0;j<4;j++)Box(V(0,.163f+j*.093f,-1.237f+j*.191f),V(.81f,.114f,.221f),Honey);
                    Bin(V(-.87f,.12f,-.977f),false);Bin(V(.87f,.12f,-.977f),false);
                    Box(V(0,1.26f,-.451f),V(.665f,1.035f,.055f),Blue);
                    s.Band(V(0,.871f,-.498f),V(0,1.62f,-.498f),.027f,Gold);
                    for(int j=0;j<3;j++)for(int k=-1;k<=1;k+=2)
                        s.Leaflet(V(0,1+j*.153f,-.494f),V(k*.212f,1.24f+j*.153f,-.518f),X,.069f,Gilt);
                    break;
                case Facility.Excavation:
                    Box(V(.19f,.129f,.179f),V(1.64f,.072f,1.625f),Ink);
                    for(int k=-1;k<=1;k+=2)
                    {
                        float x=.19f+k*.823f;
                        Pole(V(x,.07f,.296f),1.827f,.127f);
                        Rail(V(x,.113f,-.674f),V(x,1.384f,.296f),.137f,Honey);
                        Rail(V(x,.113f,1.174f),V(x,1.384f,.296f),.137f,Ash);
                        for(int j=0;j<5;j++)
                            Box(V(x,.237f,-.586f+j*.362f),V(.245f,.237f,.345f),j%2==0?Slate:Steel);
                    }
                    Box(V(.189f,1.867f,.296f),V(2.117f,.196f,.246f),Amber);
                    s.Band(V(-.896f,1.417f,.254f),V(1.266f,1.417f,.254f),.109f,Iron,10);
                    for(int i=0;i<7;i++)
                    {
                        float x=-.066f+i*.071f;
                        s.Band(V(x,1.417f,.254f),V(x+.067f,1.417f,.254f),.151f,Honey);
                    }
                    s.Cord(.032f,Straw,V(.17f,1.417f,.104f),V(.17f,.82f,.097f));
                    Bin(V(-.013f,.32f,.115f),true);
                    Bin(V(.95f,.129f,-1.012f),true);
                    for(int j=0;j<8;j++)
                        s.Bead(V(-1+.185f*Sin(j),.24f+.152f*Cos(j*2),-1+j*.262f),V(.29f,.34f,.343f),
                            j%3==0?Steel:Slate,6,4,Q(j*20,j*43));
                    Flag(V(-1.06f,.1f,1.074f),2.227f);
                    break;
                case Facility.Farm:
                    Fence(.094f);
                    for(int i=0;i<5;i++)
                    {
                        float x=-.981f+i*.489f;
                        Box(V(x,.154f,0),V(.375f,.145f,2.373f),i%2==0?Clay:Ash);
                        if(crop==0)continue;
                        for(int j=0;j<(low?6:11);j++)
                        {
                            float z=-1+j*(low?.403f:.202f);
                            float h=(crop==1?.282f:.631f)+.082f*Sin(i*56+j*17);
                            var a=V(x,.185f,z);
                            var head=a+V(.05f*Sin(j*5),h,.047f);
                            s.Turn(a,head,low?.116f:.054f,.024f,crop==1?Leaf:Reed,5);
                            if(!low)for(int k=-1;k<=1;k+=2)
                                s.Leaflet(a,head+V(k*.147f,-.1f,-.067f),Z,.064f,crop==1?0x81c145:Straw);
                            if(crop==2)s.Bead(head,V(low?.143f:.094f,.174f,low?.146f:.096f),j%2==0?Corn:Straw,6,4,Q(8,0,-12));
                        }
                    }
                    Flag(V(-1.34f,.09f,1.26f),1.453f);
                    break;
                case Facility.TrainingGrounds:
                case Facility.ArcheryRange:
                    Box(V(0,.102f,.025f),V(2.546f,.057f,2.54f),0xc49153);
                    Fence(.09f);
                    Flag(V(-1.27f,.08f,1.257f),2.173f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        float x=.612f*k;
                        Pole(V(x,.108f,.74f),1.253f,.087f);
                        if(range)
                        {
                            Rail(V(x-.33f,.14f,.439f),V(x,.989f,.757f),.09f,Oak);
                            Rail(V(x+.33f,.14f,.439f),V(x,.989f,.757f),.09f,Oak);
                            for(int j=0;j<5;j++)
                            {
                                var c=V(x,1.107f,.531f-j*.051f);
                                s.Band(c,c+Z*(j==0?.227f:.058f),.515f-j*.105f,
                                    j==0?Straw:j==1?Linen:j==2?Apple:j==3?Linen:Apple,18);
                            }
                            for(int j=0;j<2;j++)
                            {
                                var a=V(x+.119f*Sin(j*4+k),1.085f+j*.213f,.349f);
                                var b=a+V(.096f*k,.14f,-.692f);
                                s.Band(a,b,.017f,Oak,5);
                                s.Band(b,b+V(.013f,.032f,-.111f),.041f,Blue,6);
                            }
                            Box(V(x,.154f,-.846f),V(.866f,.038f,.112f),Linen);
                        }
                        else
                        {
                            s.Turn(V(x,.58f,.74f),V(x,1.235f,.74f),.183f,.271f,Blue,9);
                            s.Oval(V(x,1.455f,.74f),.216f,Honey);
                            s.Band(V(x-.461f,1.123f,.74f),V(x+.461f,1.123f,.74f),.088f,Bark,8);
                            s.Band(V(x,.953f,.395f),V(x,.953f,.494f),.376f,Gold,10);
                            s.Band(V(x,.953f,.366f),V(x,.953f,.401f),.32f,Navy,10);
                            s.Panel(V(x,.953f,.339f),V(.261f,.261f,.064f),Gold,Q(0,0,45));
                            var hilt=V(x,.331f,-.555f);
                            s.Band(hilt-Y*.232f,hilt,.046f,Bark);
                            s.Band(hilt-X*.225f,hilt+X*.225f,.045f,Gold);
                            s.Leaflet(hilt,hilt+Y*.86f,X,.105f,Ice);
                        }
                    }
                    break;
            }
            return s;
        }
    }
}
