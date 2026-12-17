// Sample the actual skinned vertices, including LOD decimation effects.
// Distance is mm per metre of body height. A running flight can lift both feet.
using System.Text;
using System.Collections.Generic;
using UnityEngine;
using Ascension.Workshop;
using System.IO;
if(Application.isPlaying)return "Requires an idle editor";
var text=new StringBuilder("role,lod,action,low,high,average,samples\n");
var root=new GameObject("Soles");
root.hideFlags=HideFlags.HideAndDontSave;
var mesh=new Mesh();
var v=new List<Vector3>();
float planted=0,flight=0,low=0;
int samples=0;
try
{
    foreach(string role in new[]{"Settler","Lumberjack","Builder","Gatherer","Ranger"})
    {
        var item=new Performer(root.transform,new Costume(role));
        for(int level=0;level<=2;level++)
        for(int k=0;k<12;k++)
        {
            item.Restart();
            float min=float.PositiveInfinity,max=float.NegativeInfinity,avg=0;
            int steps=21;
            for(int i=0;i<steps;i++)
            {
                float time=i/(float)steps;
                var m=UnitShowcase.Demo(item.outfit,k,time,0);
                item.Play(m,level);
                item.Skin.BakeMesh(mesh,false);
                mesh.GetVertices(v);
                if(v.Count<100)throw new System.Exception("No baked skin");
                float y=100;
                for(int j=0;j<v.Count;j++)y=Mathf.Min(y,v[j].y);
                y*=1000;
                min=Mathf.Min(min,y);max=Mathf.Max(max,y);
                if(m.action==ActionPose.Run)flight=Mathf.Max(flight,y);
                else planted=Mathf.Max(planted,y);
                low=Mathf.Min(low,y);
                samples++;
                avg+=y;
            }
            text.AppendLine(System.FormattableString.Invariant($"{role},{level},{(ActionPose)k},{min:F4},{max:F4},{avg/steps:F4},{steps}"));
        }
    }
    Directory.CreateDirectory("Builds/Production");
    File.WriteAllText("Builds/Production/Soles.csv",text.ToString());
    string result=$"{samples} baked samples, mm per metre of height. Low {low:F3}, non-running high {planted:F3}, run flight {flight:F3}.";
    if(samples!=3780||!(low>-2&&planted<2&&flight>12&&flight<65))throw new System.Exception(result);
    return "PASS "+result;
}
finally { Object.DestroyImmediate(root); Object.DestroyImmediate(mesh); }
