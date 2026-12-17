using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ascension.Workshop
{
    public static class FoundingPortraits
    {
        [MenuItem("Ascension/Art/Capture founder portraits")]
        public static void Capture()
        {
            WorkshopReview.OpenStudy();
            var stage=Object.FindAnyObjectByType<UnitShowcase>();
            try
            {
                stage.Angle=158;
                stage.columns=5;
                stage.roles=new[]{"Settler","Settler","Settler","Settler","Settler"};
                stage.allRanks=false;
                stage.forceLod=0;
                stage.preview=0;
                stage.Assemble();
                var cam=stage.Lens;
                cam.backgroundColor=new Color(.09f,.16f,.24f);
                cam.transform.rotation=Quaternion.Euler(5,0,0);
                cam.orthographicSize=.343f;
                for(int id=1;id<=5;id++)
                {
                    var actor=stage.actors[id-1];
                    var clothes=new Costume("Settler",1,id);
                    actor.Dress(clothes);
                    actor.Restart();
                }
                var folder=Path.GetFullPath("Builds/Production/Portraits");
                var images=new byte[5][];
                var stamps=new System.Collections.Generic.HashSet<Hash128>();
                for(int id=1;id<=5;id++)
                {
                    var actor=stage.actors[id-1];
                    Vector3 center=actor.root.TransformPoint(Vector3.up*(actor.outfit.female?.846f:.837f));
                    cam.transform.position=center-cam.transform.forward*8;
                    // Frame first. The showcase culls anything outside the current lens.
                    cam.aspect=1;
                    stage.Sample(.53f);
                    if(!actor.root.gameObject.activeSelf || actor.Detail!=0)
                        throw new InvalidDataException("Founder "+id+" is outside the portrait view");
                    var target=Path.Combine(folder,id+".png");
                    CameraCapture.Take(cam,target,192,192);
                    byte[] data=File.ReadAllBytes(target);
                    var proof=new Texture2D(2,2);
                    try
                    {
                        if(!proof.LoadImage(data)||proof.width!=192||proof.height!=192)
                            throw new InvalidDataException("Bad portrait "+id);
                        int warm=0;
                        foreach(var pixel in proof.GetPixels32())
                            if(pixel.r>pixel.b+24 && pixel.r>105)warm++;
                        if(warm<1200 || !stamps.Add(Hash128.Compute(data)))
                            throw new InvalidDataException("Empty or repeated portrait "+id);
                    }
                    finally { Object.DestroyImmediate(proof); }
                    images[id-1]=data;
                }
                // Never replace a working roster until all five captures pass.
                for(int id=1;id<=5;id++)
                {
                    var asset=Path.GetFullPath("Assets/LivingSettlement/Resources/Founders/"+id+".png");
                    File.WriteAllBytes(asset,images[id-1]);
                }
            }
            finally
            {
                EditorSceneManager.OpenScene(WorkshopReview.Study);
                WorkshopLibrary.Clear();
            }
            AssetDatabase.Refresh();
        }
    }
}
