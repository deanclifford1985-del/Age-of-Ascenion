using UnityEngine;
using Ascension.Settlers;
using static Ascension.Workshop.WorkshopLibrary;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal enum Part
    {
        Axe,Mallet,Plans,Bow,Glass,Quiver,Logs,Basket,Fruit,Sprig,Cloak,Mantle,Circlet,Tabard,Cuff,Greave,Spear,Arrow,Flanks,Branch,Hamper,Wing,
        Sword,Shield,Banner,Tome,Sun,Staff,Water,Lance,Chamfron,Plume
    }
    internal static partial class Equipment
    {
        public static Mesh Make(Part part, Costume c, bool low)
        {
            string key=part+"."+c.rank+(c.grove?".Grove":".Crown")+(low?".far":"")+
                (part is Part.Cloak or Part.Mantle or Part.Circlet or Part.Shield?"."+c.role:"")+(c.female?".f":"");
            return WorkshopLibrary.Object(key,()=>
            {
                var s=new Sculpt(low);
                int rank=c.rank;
                switch(part)
                {
                    case Part.Axe:Axe(s,rank,c.grove);break;
                    case Part.Mallet:Mallet(s,rank,c.grove);break;
                    case Part.Plans:Plans(s,rank);break;
                    case Part.Bow:Bow(s,rank,c.grove);break;
                    case Part.Glass:Glass(s,rank);break;
                    case Part.Quiver:Quiver(s,rank,c.grove);break;
                    case Part.Logs:Logs(s,rank);break;
                    case Part.Basket:Basket(s,rank,c.grove);break;
                    case Part.Fruit:Berries(s,rank);break;
                    case Part.Sprig:Sprig(s);break;
                    case Part.Cloak:Cloak(s,c);break;
                    case Part.Mantle:Mantle(s,c);break;
                    case Part.Circlet:CrownPiece(s,c);break;
                    case Part.Tabard:Tabard(s,c);break;
                    case Part.Cuff:Cuff(s,c,false);break;
                    case Part.Greave:Cuff(s,c,true);break;
                    default:Heraldry(s,part,c);break;
                }
                return s.Finish(key);
            });
        }
        static void Cloak(Sculpt s,Costume c)
        {
            bool scout=c.role=="Ranger";
            int cloth=c.grove?Violet:c.rank==1?0x2f524b:Blue;
            float length=scout?(c.rank==1?.424f:.505f):c.rank==4?.651f:.32f;
            Vector3 Hem(float u,float v)=>V(u*(.111f+v*(.078f+c.rank*.013f)),
                -v*length+v*u*u*.033f, -.031f-v*(.149f+v*.035f)+.048f*u*u+.016f*Cos(13*u)*(.55f+.45f*v));
            int n=s.low?8:22;
            for(int i=0;i<n;i++)
            {
                float a=-1+2f*i/n,b=-1+2f*(i+1)/n;
                for(int j=0;j<5;j++)
                {
                    float lo=j*.2f,hi=(j+1)*.2f;
                    Vector3 p=Hem(a,lo),q=Hem(b,lo),r=Hem(b,hi),t=Hem(a,hi);
                    s.Flat(p,q,r,t,cloth,.87f);
                    s.Flat(q,p,t,r,c.rank==4&&!c.grove?Linen:c.grove?Plum:scout?0x234545:Navy,.77f);
                }
                int seam=c.rank>1?Gold:0x648279;
                s.Cord(.005f,seam,Hem(a,1),Hem(b,1));
                if(c.rank>=3&&!s.low)s.Cord(.0028f,Gold,Hem(a,.95f),Hem(b,.95f));
            }
            for(int d=-1;d<=1;d+=2)
            {
                if(c.rank>1)s.Cord(c.rank==4?.016f:.006f,c.rank==4?Linen:Gold,Hem(d,0),Hem(d,.35f),Hem(d,.67f),Hem(d,1));
                if(c.rank==4&&!s.low)
                {
                    for(int j=0;j<8;j++)s.Oval(Hem(d,.13f*j)-Z*.013f,.0055f,Ink);
                }
            }
            if(c.rank>=2&&!s.low)Crest(s,Hem(0,.615f)-Z*.034f,Q(18,180),.13f,c.grove);
        }
    }

    public sealed partial class Performer
    {
        Transform scroll;
        Transform Add(Part part)
        {
            Mesh mesh=Equipment.Make(part,outfit,Detail==2);
            return Attach(accessories,part.ToString(),live,mesh).transform;
        }
        void Equip()
        {
            if(accessories)
            {
                accessories.gameObject.SetActive(false);
                Drop(accessories.gameObject);
            }
            accessories=Child(root,"Equipment");
            rightTool=leftTool=pack=fruit=bundle=glass=twig=cape=scroll=null;
            bool empty=cargo==Goods.None;
            if(outfit.role=="Lumberjack") rightTool=Add(Part.Axe);
            if(outfit.role=="Builder")
            {
                rightTool=Add(Part.Mallet);
                if(empty&&Detail!=2)leftTool=Add(Part.Plans);
            }
            if(outfit.role=="Ranger")
            {
                leftTool=Add(Part.Bow); scroll=Add(Part.Quiver);
                if(outfit.rank>1&&Detail!=2)glass=Add(Part.Glass);
            }
            if(outfit.role=="Gatherer"&&empty&&Detail!=2) twig=Add(Part.Sprig);
            if(cargo==Goods.Wood) bundle=Add(Part.Logs);
            if((outfit.role=="Gatherer"&&empty)||cargo==Goods.Food)
            {
                pack=Add(Part.Basket);
                if(!empty)
                {
                    fruit=Add(Part.Fruit);
                    fruit.SetParent(pack,false);
                    fruit.localPosition=.229f*Y;
                }
            }
            PersonalPin();
            GroveKit();
            MilitaryKit();
            if(outfit.role is "Ranger" or "Field General" or "Grove Warden" ||
                outfit.rank>=3&&!Tree&&!Sprite&&!Centaur&&!Mounted || outfit.role=="Mounted Knight"&&outfit.rank>=3)
            {
                cape=Add(Part.Cloak);
                if(Mounted)cape.localScale=Vector3.one*.61f;
            }
            Honors();
        }

        Vector3 Palm(int i)=>root.InverseTransformPoint(Vector3.Lerp(joints[i].position,joints[i+1].position,.58f));
        void ShowEquipment(Motion m,float bob,float put,float take,float explore)
        {
            static void Place(Transform part,Vector3 pos,Quaternion q)
            {
                part.SetLocalPositionAndRotation(pos,q);
            }
            Vector3 palm=Palm(7),left=Palm(15);
            Quaternion chest=Quaternion.Inverse(root.rotation)*joints[2].rotation;
            Vector3 spine=root.InverseTransformPoint(joints[2].position);
            bool empty=cargo==Goods.None,scan=Action==ActionPose.Scout;
            if(rightTool)
            {
                if(empty)
                {
                    var aim=grip;
                    if(Action==ActionPose.Chop && (palm-left).sqrMagnitude>.001f)
                        aim=Quaternion.FromToRotation(grip*Y,palm-left)*grip;
                    Place(rightTool,palm,aim);
                }
                else Place(rightTool,spine+chest*V(.169f,-.144f,-.083f),chest*Q(-54,0,-13));
            }
            if(leftTool)
            {
                if(empty)Place(leftTool,outfit.role=="Bark Guardian"?left+Y*.022f:left,offGrip);
                else Place(leftTool,spine+chest*V(-.17f,-.091f,-.08f),chest*Q(-8,0,-9));
            }
            if(glass)
            {
                glass.gameObject.SetActive(scan&&empty);
                if(scan&&empty)
                {
                    var q=Quaternion.Inverse(root.rotation)*joints[4].rotation;
                    Place(glass,root.InverseTransformPoint(joints[4].position)+q*V(.036f,.074f,.114f),q);
                }
            }
            if(scroll)
            {
                float depth=outfit.role=="Ranger"||cape?.144f:outfit.female?.104f:.123f;
                Place(scroll,spine+chest*V(.072f,-.193f,-depth),chest*Q(-4,0,35));
            }
            if(twig)
            {
                bool show=Action!=ActionPose.Gather||m.fraction>.48f;
                if(twig.gameObject.activeSelf!=show)twig.gameObject.SetActive(show);
                Place(twig,palm,Q(2,39,-16));
            }
            float letGo=Action==ActionPose.Deposit?SmoothStep(0,1,Clamp01((m.fraction-.08f)/.85f)):0;
            if(pack)
            {
                packHome=spine+chest*V(0,-.172f,outfit.female?-.164f:-.19f);
                packTilt=chest*Q(-8,0,0);
                Vector3 p=Vector3.Lerp(packHome,V(-.036f,.24f,.438f),letGo)+Y*Sin(letGo*PI)*.208f+X*Sin(letGo*PI)*.286f;
                Place(pack,p,Quaternion.Slerp(packTilt,Q(43,0,-18),letGo));
            }
            if(bundle)
            {
                Vector3 p=spine+chest*V(0,-.045f,outfit.female?-.164f:-.184f);
                p=Vector3.Lerp(p,V(.053f,.399f,.426f),letGo)+Y*Sin(letGo*PI)*.288f-X*Sin(letGo*PI)*.286f;
                Place(bundle,p,Quaternion.Slerp(chest*Q(0,4,36),Q(24,1,0),letGo));
            }
            FitPin();
            FitHonors();
            GroveFit(m.time);
            Regalia();
            if(cape)
            {
                float drift=-2-Sin(m.time*4.1f)*2-bob*3-(m.walking?9:0);
                Place(cape,spine+chest*V(0,.082f,-.066f),Quaternion.Slerp(Quaternion.identity,chest,.32f)*Q(-drift,Sin(m.time*2)*3,0));
            }
        }
    }
}
