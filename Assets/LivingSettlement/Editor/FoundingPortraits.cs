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
                stage.Sample(.53f);
                for(int id=1;id<=5;id++)
                {
                    var actor=stage.actors[id-1];
                    Vector3 center=actor.root.TransformPoint(Vector3.up*(actor.outfit.female?.846f:.837f));
                    cam.transform.position=center-cam.transform.forward*8;
                    var target=Path.GetFullPath("Assets/LivingSettlement/Resources/Founders/"+id+".png");
                    CameraCapture.Take(cam,target,192,192);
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
