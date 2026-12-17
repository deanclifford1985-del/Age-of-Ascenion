// Unity CLI script, run outside Play mode. Measure model-space contact after
// the actual wrist solve and tool placement. All five founder rigs, every stage,
// all LODs, short and long approaches and different breathing phases.
using UnityEngine;
using Ascension.Workshop;
using System.IO;
using System.Reflection;
using System.Text;

if(Application.isPlaying||UnityEditor.EditorApplication.isCompiling)return "Requires an idle Editor";
var trial=new GameObject("Temporary tool contact checks");
trial.hideFlags=HideFlags.HideAndDontSave;
var getHand=typeof(Performer).GetMethod("Palm",BindingFlags.NonPublic|BindingFlags.Instance);
var heights=new[]{0f,1.65f,1.77f,1.68f,1.83f,1.73f};
var rows=new StringBuilder("id,role,rank,lod,impactSamples,maxEdgeErrorMM,maxGripErrorMM\n");
int samples=0;
float axeMax=0,malletMax=0,handMax=0;
try
{
    for(int id=1;id<=5;id++)
    foreach(bool axe in new[]{true,false})
    for(int rank=1;rank<=4;rank++)
    {
        var suit=new Costume(axe?"Lumberjack":"Builder",rank,id);
        var root=new GameObject("Worker").transform;
        root.SetParent(trial.transform,false);
        root.localPosition=new Vector3(16,0,75);
        root.localScale=Vector3.one*heights[id];
        root.localRotation=Quaternion.Euler(0,57*id,0);
        var actor=new Performer(root,suit);
        float y=axe?Ascension.Workshop.Motion.CutHeight:.7225f/heights[id];
        float[] reaches=axe?new[]{.438f,.503f,.56f,.592f,.63f,.65f}:new[]{.48f,.51f,.53f};
        for(int lod=0;lod<3;lod++)
        {
            float error=0,grip=0;
            int start=samples;
            foreach(float reach in reaches)
            for(int i=0;i<7;i++)
            {
                float f=.53f+i*.009f;
                var m=new Ascension.Workshop.Motion(axe?ActionPose.Chop:ActionPose.Build,i*1.13f+f,0,f)
                    {reach=reach,contactY=y};
                actor.Play(m,lod);
                var tool=root.Find(axe?"Equipment/Axe":"Equipment/Mallet");
                var face=tool.TransformPoint(new Vector3(0,axe?.331f:.298f,axe?.118f:.099f));
                var goal=root.TransformPoint(new Vector3(axe?0:.1f,y,reach));
                error=Mathf.Max(error,Vector3.Distance(face,goal)*1000);
                for(int j=0;j<(axe?2:1);j++)
                {
                    var palm=(Vector3)getHand.Invoke(actor,new object[]{j==0?7:15});
                    var gripPoint=tool.TransformPoint(Vector3.down*(j*.102f));
                    grip=Mathf.Max(grip,Vector3.Distance(gripPoint,root.TransformPoint(palm))*1000);
                }
                samples++;
            }
            if(axe)axeMax=Mathf.Max(axeMax,error);
            else malletMax=Mathf.Max(malletMax,error);
            handMax=Mathf.Max(handMax,grip);
            rows.AppendLine(System.FormattableString.Invariant($"{id},{suit.role},{rank},{lod},{samples-start},{error:F3},{grip:F3}"));
        }
    }
    Directory.CreateDirectory("Builds/Production");
    File.WriteAllText("Builds/Production/Impacts.csv",rows.ToString());
    string result=$"{samples} impacts across 5 founders, 4 ranks and 3 LODs. Maximum error in mm. Axe {axeMax:F3}, mallet {malletMax:F3}, grip {handMax:F3}.";
    if(samples!=3780||!(axeMax<10&&malletMax<10&&handMax<5))throw new System.Exception(result);
    return "PASS "+result;
}
finally
{
    Object.DestroyImmediate(trial);
}
