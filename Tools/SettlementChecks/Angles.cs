// Run from the Unity CLI in a saved inspection project. The poses here
// never alter a founder, role, or profession level in a live settlement.
using System.IO;
using UnityEngine;
using Ascension.Workshop;

if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode||
    UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)return "Requires idle saved scene";
string folder=Path.GetFullPath("Builds/Production/Angles/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
void View(string[] names,int columns,string shot,float angle,float pitch,int rank,bool founders)
{
    WorkshopReview.OpenStudy();
    var stage=Object.FindAnyObjectByType<UnitShowcase>();
    try
    {
        int rows=names.Length;
        stage.roles=new string[rows*columns];
        for(int i=0;i<stage.roles.Length;i++)stage.roles[i]=names[i/columns];
        stage.columns=columns;
        stage.Angle=angle;
        stage.allRanks=false;
        stage.forceLod=0;
        stage.preview=0;
        stage.Assemble();
        float height=founders?2.1f:2.70f;
        float width=founders?2.1f:3.42f;
        int pixels=founders?1750:1920;
        int vertical=Mathf.RoundToInt(pixels*(height*rows)/(width*columns));
        float aspect=(float)pixels/vertical;
        stage.Lens.aspect=aspect;
        stage.View(aspect,pitch);
        stage.Lens.orthographicSize=height*rows*.514f;
        if(!founders)stage.Lens.transform.position+=stage.Lens.transform.up*.145f;
        for(int i=0;i<stage.actors.Count;i++)
        {
            var actor=stage.actors[i];
            int col=i%columns;
            string key=names[i/columns];
            actor.Dress(new Costume(key.Replace("Grove/",""),rank,founders?col+1:0,key.StartsWith("Grove/")));
            actor.Restart();
            float scale=founders ? new[]{1.65f,1.77f,1.68f,1.83f,1.73f}[col] : 1.83f;
            actor.root.localScale=Vector3.one*scale;
            // Offset the Grove lances so their tips clear the left margin.
            float offset=key.StartsWith("Grove/")?.32f:0;
            actor.root.localPosition=new Vector3((col-(columns-1)*.5f)*width+offset,0,
                ((rows-1)*.5f-i/columns)*height/Mathf.Sin(pitch*Mathf.Deg2Rad));
        }
        stage.Sample(.6f);
        if(stage.Visible!=stage.roles.Length)throw new System.Exception("Out of frame "+shot);
        if(!founders)
            for(int i=0;i<stage.actors.Count;i++)
            {
                int col=i%columns;
                var actor=stage.actors[i];
                actor.Restart();
                float phase=(col+.31f)/columns;
                actor.Play(new Ascension.Workshop.Motion(shot=="Walk"?ActionPose.Walk:ActionPose.Run,phase,phase));
            }
        CameraCapture.Take(stage.Lens,Path.Combine(folder,shot+".png"),pixels,vertical);
    }
    finally
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WorkshopReview.Study);
        WorkshopLibrary.Clear();
    }
}
var roles=new[]{"Settler","Lumberjack","Gatherer","Builder","Ranger"};
var riders=new[]{"Mounted Knight","Royal Paladin","Grove/Centaur","Grove/Elder Centaur"};
View(roles,5,"Founders",163,10,1,true);
View(roles,5,"Reverse",8,10,1,true);
View(roles,5,"Regalia",326,16,4,true);
View(riders,4,"Walk",247,9,3,false);
View(riders,4,"Run",259,9,4,false);
return folder;
