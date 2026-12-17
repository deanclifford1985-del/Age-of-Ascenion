using System;
using System.Text;
using System.IO;
using UnityEditor;
using UnityEngine;
using Ascension.Settlers;

namespace Ascension.Workshop
{
    public static class WorkshopChecks
    {
        static void Require(bool ok,string message)
        {
            if(!ok)throw new InvalidOperationException(message);
        }

        // Run in the isolated empty scene. Sampling is deterministic and runs in
        // one editor evaluation. A sample count is not a frame-time measurement.
        public static string Check(string[] keys=null)
        {
            WorkshopReview.OpenStudy();
            keys??=new[]{"Settler","Lumberjack","Gatherer","Builder","Ranger",
                "Grove/Grove Tender","Grove/Sprite","Grove/Dryad","Grove/Centaur",
                "Grove/Elder Centaur","Grove/Treewalker","Grove/Ancient Treewalker"};
            var report=new StringBuilder();
            report.AppendLine("role,rank,joints,closeTris,midTris,farTris,poses,samples,rootOrArmRange,footOrWinchRange");
            int models=0,tests=0;
            try
            {
                foreach(string key in keys)
                {
                    bool grove=key.StartsWith("Grove/");
                    string role=grove?key.Substring(6):key;
                    for(int rank=1;rank<=4;rank++)
                    {
                        var body=new GameObject(key).transform;
                        var artist=new Performer(body,new Costume(role,rank,0,grove));
                        var rig=artist.Rig;
                        Require(rig.detail.Length==3,key+" must have three mesh densities");
                        Require(artist.Mechanism?rig.bind.Length==6:rig.bind.Length>=21,key+" missing skeleton");
                        Require(rig.detail[0].vertexCount>rig.detail[1].vertexCount&&rig.detail[1].vertexCount>rig.detail[2].vertexCount,key+" LOD order");
                        var mat=artist.Skin.sharedMaterial;
                        Require(mat.GetTexture("_BaseMap")&&mat.GetTexture("_NormalMap")&&mat.GetTexture("_Surface"),key+" missing maps");
                        Require(!ShaderUtil.ShaderHasError(mat.shader),key+" character shader failed");
                        int actions=!grove&&(role is "Settler" or "Lumberjack" or "Gatherer" or "Builder" or "Ranger")?12:3;
                        int start=tests;
                        float hipLow=1,hipHigh=0,ankleLow=1,ankleHigh=0;
                        for(int i=0;i<actions;i++)
                        {
                            artist.Restart();
                            for(int frame=0;frame<25;frame++)
                            {
                                var m=UnitShowcase.Demo(artist.outfit,i,frame/24f,1);
                                artist.Play(m,frame/9);
                                Require(artist.Skin.sharedMesh==rig.detail[frame/9],key+" wrong resolution");
                                foreach(var bone in artist.Bones)
                                {
                                    Vector3 p=bone.position;
                                    Require(float.IsFinite(p.sqrMagnitude)&&p.sqrMagnitude<3&&p.y>-.35f,key+" invalid joint at "+i+"/"+frame);
                                }
                                // Engine chassis stays planted. Check hinge travel in degrees
                                // instead of measuring a pelvis and foot in units of height.
                                float a=artist.Mechanism?Quaternion.Angle(Quaternion.identity,artist.Bones[1].localRotation):artist.Bones[0].position.y;
                                float b=artist.Mechanism?Quaternion.Angle(Quaternion.identity,artist.Bones[4].localRotation):artist.Bones[11].position.y;
                                hipLow=Mathf.Min(hipLow,a);
                                hipHigh=Mathf.Max(hipHigh,a);
                                ankleLow=Mathf.Min(ankleLow,b);ankleHigh=Mathf.Max(ankleHigh,b);
                                tests++;
                            }
                        }
                        Require(hipHigh-hipLow>.01f&&ankleHigh-ankleLow>.01f,key+" no pose displacement");
                        uint Count(int n)=>rig.detail[n].GetIndexCount(0)/3;
                        report.AppendLine(FormattableString.Invariant($"{key},{rank},{rig.bind.Length},{Count(0)},{Count(1)},{Count(2)},{actions},{tests-start},{hipHigh-hipLow:F4},{ankleHigh-ankleLow:F4}"));
                        models++;
                        WorkshopLibrary.Drop(body.gameObject);
                    }
                }
                var person=new GameObject("Stable person").transform;
                var standard=new Performer(person,new Costume("Settler",1,3));
                var id=person;
                int swaps=0;
                for(int i=0;i<5;i++)
                {
                    standard.Dress(new Costume(keys[i],i%4+1,3));
                    standard.Play(new Motion(ActionPose.Carry,i,0,0,Goods.Wood));
                    Require(standard.root==id&&standard.outfit.person==3&&standard.Rig.name=="Gatherer-I","Person changed during assignment");
                    Require(person.Find("Equipment/Logs")!=null,"Reassignment hid retained cargo");
                    swaps++;
                }
                WorkshopLibrary.Drop(person.gameObject);
                Directory.CreateDirectory("Builds/Production");
                File.WriteAllText("Builds/Production/Poses.csv",report.ToString());
                return $"PASS {models} variations, {tests} pose samples, {swaps} role changes with cargo.";
            }
            finally
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WorkshopReview.Study);
                WorkshopLibrary.Clear();
            }
        }
    }
}
