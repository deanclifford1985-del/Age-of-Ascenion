// Isolated wardrobe check. Columns are stable founder IDs 1 through 5.
// Each row is one profession. No settlement is created or promoted here.
using UnityEngine;
using Ascension.Workshop;
using System.IO;

if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode||
   UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)return "Requires idle saved scene";
WorkshopReview.OpenStudy();
var stage=Object.FindAnyObjectByType<UnitShowcase>();
try
{
    string[] jobs={"Settler","Lumberjack","Gatherer","Builder","Ranger"};
    float[] height={1.65f,1.77f,1.68f,1.83f,1.73f};
    stage.columns=5;
    stage.roles=new string[25];
    for(int i=0;i<25;i++)stage.roles[i]=jobs[i/5];
    stage.Angle=160;
    stage.allRanks=false;
    stage.forceLod=0;
    stage.preview=0;
    stage.Assemble();
    stage.View(1,10);
    stage.Lens.orthographicSize=5.36f;
    for(int i=0;i<25;i++)
    {
        var actor=stage.actors[i];
        actor.Dress(new Costume(jobs[i/5],1,i%5+1));
        actor.Restart();
        actor.root.localScale=Vector3.one*height[i%5];
        actor.root.localPosition=new Vector3((i%5-2)*2.04f,0,(2-i/5)*2.1f/Mathf.Sin(10*Mathf.Deg2Rad));
    }
    stage.Sample(.6f);
    if(stage.Visible!=25)throw new System.Exception("Missing founder");
    CameraCapture.Take(stage.Lens,Path.GetFullPath("Builds/Production/Founders.png"),1750,1750);
    return "25 founder outfits";
}
finally
{
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WorkshopReview.Study);
    WorkshopLibrary.Clear();
}
