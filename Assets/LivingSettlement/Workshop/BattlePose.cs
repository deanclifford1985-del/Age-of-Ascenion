using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    public sealed partial class Performer
    {
        // Drive the same rig and hand-space equipment as the field actors.
        // Contact occurs at .68, keyed to the real release tick.
        static float DrawWeight(float phase)=>SmoothStep(0,1,InverseLerp(0,.42f,phase))*
            (1-SmoothStep(0,1,InverseLerp(.5f,.76f,phase)));
        static float ImpactWeight(float phase)=>SmoothStep(0,1,InverseLerp(.43f,.68f,phase))*
            (1-SmoothStep(0,1,InverseLerp(.72f,1,phase)));

        void FieldArms(ref Vector3 hand,ref Vector3 off,float phase)
        {
            float draw=DrawWeight(phase),drive=ImpactWeight(phase);
            switch(outfit.role)
            {
                case "Longbowman":case "Dryad":
                    float tension=SmoothStep(0,1,InverseLerp(.06f,.53f,phase))*
                        (1-SmoothStep(0,1,InverseLerp(.76f,1,phase)));
                    off=Vector3.Lerp(off,V(-.082f,.732f,.397f),tension);
                    hand=Vector3.Lerp(hand,V(.084f,.752f,.182f-.096f*drive),tension);
                    grip=Quaternion.Slerp(grip,Q(89,-29,0),tension);
                    offGrip=Quaternion.Slerp(offGrip,Q(0,24,6),tension);
                    break;
                case "Archmage":case "Grove Warden":case "Field General":
                    hand+=V(-.07f*drive,.14f*draw,.111f*drive);
                    off+=V(.085f*drive,.12f*draw+.18f*drive,.269f*drive);
                    grip=Q(3-18*draw+53*drive,12-18*drive,-7);
                    break;
                default:
                    hand=Vector3.Lerp(hand,V(.229f,.822f,.132f),draw);
                    hand=Vector3.Lerp(hand,V(.034f,.617f,.401f),drive);
                    off+=V(-.043f*drive,.058f*draw,-.062f*drive);
                    grip=Q(39-57*draw+58*drive,32+21*draw-54*drive,-11*draw-9*drive);
                    offGrip=Q(3,-19-24*drive,5);
                    break;
            }
        }
    }
}
