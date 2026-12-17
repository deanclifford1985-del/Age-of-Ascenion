#if UNITY_EDITOR
// Copy into the Editor folder of an isolated project, then run
// -executeMethod Ascension.Workshop.HoofReview.Measure -quit.
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    public static class HoofReview
    {
        public static void Measure()
        {
            const int intervals=32;
            var table=new StringBuilder("role,lod,action,joint,samples,stance,travel,slideMM,lowMM,highMM\n");
            var root=new GameObject("Gait test");
            var mesh=new Mesh();
            var vertices=new List<Vector3>(18000);
            int total=0;
            float worst=0,below=0,above=0;
            try
            {
                foreach(string role in new[]{"Centaur","Elder Centaur","Mounted Knight","Royal Paladin"})
                {
                    var person=new GameObject(role).transform;
                    person.SetParent(root.transform,false);
                    var actor=new Performer(person,new Costume(role,4,0,role.Contains("Centaur")));
                    for(int lod=0;lod<3;lod++)
                    foreach(bool run in new[]{false,true})
                    for(int hoof=0;hoof<4;hoof++)
                    {
                        int joint=new[]{12,20,24,28}[hoof];
                        float shift=run?new[]{0,.17f,.55f,.71f}[hoof]:new[]{0,.5f,.68f,.18f}[hoof];
                        float plant=run?.42f:.59f;
                        float travel=run?.346f:.236f;
                        float lo=float.MaxValue,hi=float.MinValue,minY=float.MaxValue,maxY=float.MinValue;
                        actor.Restart();
                        for(int k=0;k<=intervals;k++)
                        {
                            float f=k/(float)intervals;
                            float phase=f*plant+1-shift;
                            person.localPosition=Vector3.forward*(f*travel);
                            actor.Play(new Motion(run?ActionPose.Run:ActionPose.Walk,phase,phase),lod);
                            var tip=actor.Bones[joint].position;
                            lo=Min(lo,tip.z); hi=Max(hi,tip.z);
                            var center=person.InverseTransformPoint(tip);
                            actor.Skin.BakeMesh(mesh,false);
                            mesh.GetVertices(vertices);
                            float sole=float.MaxValue;
                            for(int i=0;i<vertices.Count;i++)
                            {
                                var v=vertices[i];
                                if(Abs(v.x-center.x)>.060f || Abs(v.z-center.z)>.063f)continue;
                                sole=Min(sole,v.y);
                            }
                            if(sole>.15f || float.IsNaN(tip.z))throw new Exception("Missing hoof "+role+" "+joint);
                            minY=Min(minY,sole);maxY=Max(maxY,sole);
                            total++;
                        }
                        worst=Max(worst,hi-lo);above=Max(above,maxY);below=Min(below,minY);
                        table.AppendLine(FormattableString.Invariant($"{role},{lod},{(run?"Run":"Walk")},{joint},{intervals+1},{plant:F3},{travel:F4},{(hi-lo)*1000:F4},{minY*1000:F4},{maxY*1000:F4}"));
                    }
                }
                const string folder="Builds/Production";
                Directory.CreateDirectory(folder);
                string path=Path.Combine(folder,"Hooves-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".csv");
                File.WriteAllText(path,table.ToString());
                Debug.Log(FormattableString.Invariant($"Review pass {total} planted samples, slide {worst*1000:F3} mm/m, contact {below*1000:F3} to {above*1000:F3} mm/m. {path}"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(mesh);
                UnityEngine.Object.DestroyImmediate(root);
                WorkshopLibrary.Clear();
            }
        }
    }
}
#endif
