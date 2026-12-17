using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    public sealed partial class Performer
    {
        public bool Mechanism=>outfit.role is "Catapult" or "Trebuchet";

        // A tension and recovery demonstration, without a projectile, target,
        // order or attack event. The first hinge is shared by the two engines.
        void Rehearse(Motion m)
        {
            bool sling=outfit.role=="Trebuchet";
            float t=m.time;
            bool loaded=m.action is ActionPose.Run or ActionPose.Build or ActionPose.Chop;
            float f=Repeat(t*.386f,1);
            float pulse=SmoothStep(0,1,InverseLerp(.19f,.34f,f))*(1-SmoothStep(0,1,InverseLerp(.42f,.95f,f)));
            float swing=loaded?pulse*(sling?-36:43):Sin(2.4f*t)*(m.walking?4:1.6f);
            joints[1].localRotation=Q(swing);
            if(sling)
            {
                // Counterweight swings freely. The sling lags the nose rotation.
                float arc=loaded?pulse*Sin(2*PI*(f-.14f))*16:Sin(t*3.31f)*4;
                joints[2].localRotation=Q(-swing+.32f*arc);
                joints[3].localRotation=Q(-swing+arc);
            }
            else
            {
                float roll=m.walking?360*m.cycle:0;
                joints[2].localRotation=joints[3].localRotation=Q(roll);
            }
            joints[4].localRotation=Q(5*swing);
            joints[5].localRotation=Q(sling?-swing:0,12*Sin(3.5f*t),3*Sin(7.6f*t));
            last=t;
        }
    }
}
