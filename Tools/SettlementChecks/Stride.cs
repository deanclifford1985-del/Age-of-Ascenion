// Measure backswing on a flat straight path. Constant input makes an ankle
// in stance stationary in world space. Report excursion over a full plant.
using UnityEngine;
using Ascension.Workshop;
using System.Text;
using System.IO;

if(Application.isPlaying)return "Exit Play mode before checking foot contact";
var output=new StringBuilder("role,action,side,stance,travel,excursion,heelRise\n");
var studio=new GameObject("Temporary gait study");
studio.hideFlags=HideFlags.HideAndDontSave;
float worst=0;
try
{
    foreach(string role in new[]{"Settler","Lumberjack","Builder","Gatherer","Ranger"})
    {
        var root=new GameObject("Walker").transform;
        root.SetParent(studio.transform,false);
        var actor=new Performer(root,new Costume(role));
        foreach(ActionPose action in new[]{ActionPose.Walk,ActionPose.Carry,ActionPose.Run})
        foreach(int bone in new[]{11,19})
        {
            bool run=action==ActionPose.Run;
            bool carry=action==ActionPose.Carry;
            float stride=Ascension.Workshop.Motion.CycleLength(run,carry);
            float stance=Ascension.Workshop.Motion.Plant(run);
            float lo=1,hi=-1,y=0;
            actor.Restart();
            for(int k=0;k<=40;k++)
            {
                float u=k*stance/40;
                float t=u+(bone==11?0:.5f);
                root.localPosition=Vector3.forward*(stride*u);
                var m=new Ascension.Workshop.Motion(action,t,t,0f,carry?Ascension.Settlers.Goods.Wood:Ascension.Settlers.Goods.None);
                actor.Play(m);
                var ankle=actor.Bones[bone];
                lo=Mathf.Min(lo,ankle.position.z);
                hi=Mathf.Max(hi,ankle.position.z);
                y=Mathf.Max(y,ankle.position.y-actor.Rig.bind[bone].y);
            }
            worst=Mathf.Max(worst,hi-lo);
            output.AppendLine(System.FormattableString.Invariant($"{role},{action},{bone},{stance:F3},{stride*stance:F5},{hi-lo:F6},{y:F6}"));
        }
    }
    Directory.CreateDirectory("Builds/Production");
    File.WriteAllText("Builds/Production/Slide.csv",output.ToString());
    if(!(worst<.005f))throw new System.Exception("Foot slide exceeded 0.5% of height");
    return $"PASS Maximum slide {worst*100:F3}% of body height.";
}
finally { Object.DestroyImmediate(studio); }
