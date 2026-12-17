// Run in Edit mode to measure the distance from the actual knuckle socket
// to each cargo handle. Include role changes with a sealed load.
using UnityEngine;
using Ascension.Workshop;
using Ascension.Settlers;
using System.IO;
using System.Reflection;
using System.Text;

if(Application.isPlaying||UnityEditor.EditorApplication.isCompiling)return "Requires an idle Editor";
var trial=new GameObject("Cargo checks");
trial.hideFlags=HideFlags.HideAndDontSave;
var palm=typeof(Performer).GetMethod("Palm",BindingFlags.NonPublic|BindingFlags.Instance);
var heights=new[]{0f,1.65f,1.77f,1.68f,1.83f,1.73f};
var rows=new StringBuilder("id,role,rank,lod,cargo,samples,carryMM,depositMM,transitionMM\n");
int samples=0;
float carryMax=0,depositMax=0,transitionMax=0;
try
{
    for(int id=1;id<=5;id++)
    foreach(string role in new[]{"Settler","Lumberjack","Gatherer","Builder","Ranger"})
    for(int rank=1;rank<=4;rank++)
    {
        var root=new GameObject("Worker").transform;
        root.SetParent(trial.transform,false);
        root.localPosition=new Vector3(24,0,79);
        root.localScale=Vector3.one*heights[id];
        root.localRotation=Quaternion.Euler(0,47*id,0);
        var actor=new Performer(root,new Costume(role,rank,id));
        foreach(bool wood in new[]{true,false})
        for(int lod=0;lod<3;lod++)
        {
            float carry=0,deposit=0,transition=0;
            int start=samples;
            var goods=wood?Goods.Wood:Goods.Food;
            actor.Restart();
            actor.Play(new Ascension.Workshop.Motion(ActionPose.Pickup,0,0,.98f),lod);
            for(int i=0;i<42;i++)
            {
                bool place=i>=21;
                float f=place?(i-21)*.035f:i*.05f;
                var action=place?ActionPose.Deposit:ActionPose.Carry;
                var motion=new Ascension.Workshop.Motion(action,(i+1)/30f,i*.05f,f,goods);
                actor.Play(motion,lod);
                var prop=root.Find(wood?"Equipment/Logs":"Equipment/Trug");
                for(int j=0;j<2;j++)
                {
                    var grip=(Vector3)palm.Invoke(actor,new object[]{j==0?7:15});
                    var handle=wood?new Vector3(.242f,.002f,-.015f):new Vector3(.159f,.147f,-.010f);
                    if(j==1)handle.x*=-1;
                    float error=1000*Vector3.Distance(root.TransformPoint(grip),prop.TransformPoint(handle));
                    if(!float.IsFinite(error))throw new System.Exception("Invalid grip");
                    if(i%21<5)transition=Mathf.Max(transition,error);
                    else if(place)deposit=Mathf.Max(deposit,error);
                    else carry=Mathf.Max(carry,error);
                    samples++;
                }
            }
            carryMax=Mathf.Max(carryMax,carry);
            depositMax=Mathf.Max(depositMax,deposit);
            transitionMax=Mathf.Max(transitionMax,transition);
            rows.AppendLine(System.FormattableString.Invariant($"{id},{role},{rank},{lod},{goods},{samples-start},{carry:F3},{deposit:F3},{transition:F3}"));
        }
        Object.DestroyImmediate(root.gameObject);
    }
    Directory.CreateDirectory("Builds/Production");
    File.WriteAllText("Builds/Production/Grips.csv",rows.ToString());
    string report=$"{samples} sockets, 5 founders x 5 roles x 4 ranks x 2 goods x 3 LODs. Maximum offsets in mm. Carry {carryMax:F3}, deposit {depositMax:F3}, transition {transitionMax:F3}.";
    if(samples!=50400||!(carryMax<5&&depositMax<5&&transitionMax<12))return "FAIL "+report;
    return "PASS "+report;
}
finally
{
    Object.DestroyImmediate(trial);
}
