using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    public sealed partial class Performer
    {
        Transform token;
        // Personal keepsakes are keyed to the person, never to a role or a rank.
        void PersonalPin()
        {
            token=null;
            int id=outfit.person;
            if(id<1||id>5||Detail==2||outfit.grove||outfit.trim==0||outfit.role=="Swordsman"&&!outfit.female)return;
            string key="Keepsake."+id;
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
                return s.Finish(key);
            });
            token=Attach(accessories,"Keepsake",live,mesh).transform;
        }
        void FitPin()
        {
            if(!token)return;
            var q=Quaternion.Inverse(root.rotation)*joints[4].rotation;
            var p=root.InverseTransformPoint(joints[4].position);
            var offset=outfit.female?V(.059f,.074f,.061f):
                outfit.role=="Ranger"?V(.068f,.079f,.072f):V(.054f,.125f,.048f);
            token.SetLocalPositionAndRotation(p+q*offset,q*Q(0,36,-14));
        }
    }
}
