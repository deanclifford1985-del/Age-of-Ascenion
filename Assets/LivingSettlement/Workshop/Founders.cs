using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    public sealed partial class Performer
    {
        Transform token;
        Vector3 ClaspOffset => outfit.female ? V(.059f,.074f,.061f) :
            outfit.role=="Ranger"?V(.068f,.079f,.072f):V(.054f,.125f,.048f);
        static Quaternion ClaspTurn => Q(0,36,-14);

        // Extend the same clasp around the back of the cap. Build both faces
        // into one attachment so the founder still costs a single draw here.
        void RearClasp(Sculpt s,int id,int enamel)
        {
            int first=s.Count;
            int metal=id==3||id==5 ? Ice : Gold;
            bool hood=outfit.asset=="Ranger-I"||outfit.female;
            float depth=hood?.091f:.082f;
            int trim=id switch {1=>0x42bac2,2=>0xb64130,3=>Linen,4=>0x2d8468,_=>0x607fc5};
            for(int d=-1;d<=1;d+=2)
            {
                var p=V(.052f*d,.007f,-.017f);
                s.Cord(.008f,trim,O,p,V(.071f*d,.018f,-.043f));
                s.Cord(.002f,metal,Y*.007f,p+Y*.007f,V(.071f*d,.025f,-.043f));
                var corner=V(.013f*d,-.012f,-.002f);
                var tip=V((id==3?.048f:.032f)*d,id==3?-.058f:-.045f,.009f);
                if(id==1||id==3)
                {
                    s.Leaflet(corner,tip,X,.012f,trim);
                    s.Leaflet(corner+Z*.003f,tip+Z*.003f,X,.003f,metal);
                }
            }
            if(id==1||id==3)
            {
                int petals=id==1?6:5;
                for(int i=0;i<petals;i++)
                {
                    int k=s.Count;
                    s.Bead(V(0,.019f,0),V(.010f,.016f,.006f),metal);
                    s.Transform(k,O,Q(0,0,360f*i/petals));
                }
            }
            else if(id==4)
            {
                int k=s.Count;
                s.Panel(O,V(.045f,.045f,.011f),Gold);
                s.Panel(Z*.006f,V(.035f,.035f,.008f),trim);
                s.Transform(k,O,Q(0,0,45));
            }
            else if(id==5)
            {
                for(int i=0;i<4;i++)
                    s.Leaflet(V(-.008f+i*.006f,.007f+i*.005f,0),V(.021f+i*.008f,.061f-.005f*i,-.014f),X,.009f,i%2==0?Ice:Steel);
            }
            else
            {
                s.Cord(.008f,trim,V(-.027f,.031f,-.002f),O,V(.027f,-.031f,.006f));
                s.Cord(.008f,trim,V(.027f,.031f,-.002f),O,V(-.027f,-.031f,.006f));
            }
            s.Bead(O,V(.022f,.022f,.010f),metal);
            s.Bead(Z*.009f,V(.014f,.014f,.007f),enamel);
            var undo=Quaternion.Inverse(ClaspTurn);
            s.Transform(first,undo*(V(0,.061f,-depth)-ClaspOffset),undo*Q(0,180));
        }
        // Personal keepsakes are keyed to the person, never to a role or a rank.
        void PersonalPin()
        {
            token=null;
            int id=outfit.person;
            if(id<1||id>5||Detail==2||outfit.grove||outfit.trim==0||outfit.role=="Swordsman"&&!outfit.female)return;
            string key="Keepsake."+id+"."+outfit.asset;
            var mesh=WorkshopLibrary.Object(key,()=>
            {
                var s=new Sculpt();
                int gem=id switch {1=>0x138fac,2=>0xb32722,3=>0x3664c3,4=>0x167a56,_=>0x3853a6};
                if(id==1 || id==3)
                {
                    for(int i=0;i<6;i++)
                    {
                        int start=s.Count;
                        s.Bead(V(0,.013f,.001f),V(.008f,.015f,.005f),id==1?Gilt:Ice);
                        s.Transform(start,O,Q(0,0,60*i),id==3?.77f:1);
                    }
                    s.Cord(.0027f,Gold,O,V(.004f,-.024f),V(.001f,-.04f));
                    s.Bead(V(.001f,-.04f),V(.005f,.009f,.005f),gem);
                }
                else if(id==5)
                {
                    for(int i=0;i<4;i++)
                    {
                        var a=V(0,i*.006f);
                        s.Leaflet(a,a+V(.024f-i*.004f,.018f,.004f),Y,.006f,i%2==0?Steel:Ice);
                    }
                }
                s.Bead(O,V(.017f,.017f,.011f),id==4||id==5?Steel:Gold);
                s.Bead(Z*.008f,V(.010f,.010f,.008f),gem);
                RearClasp(s,id,gem);
                return s.Finish(key);
            });
            token=Attach(accessories,"Keepsake",live,mesh).transform;
        }
        void FitPin()
        {
            if(!token)return;
            var q=Quaternion.Inverse(root.rotation)*joints[4].rotation;
            var p=root.InverseTransformPoint(joints[4].position);
            token.SetLocalPositionAndRotation(p+q*ClaspOffset,q*ClaspTurn);
        }
    }
}
