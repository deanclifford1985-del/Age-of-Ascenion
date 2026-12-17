// Hide unit names, randomize each range separately and export the key apart
// from the contact sheets. Evaluate the stills before opening the key.
using Ascension.Workshop;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode||
   UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)return "Requires idle saved scene";
WorkshopReview.OpenStudy();
var stage=Object.FindAnyObjectByType<UnitShowcase>();
int seed=System.Guid.NewGuid().GetHashCode();
var dice=new System.Random(seed);
var report=new StringBuilder("sheet,slot,faction,role,rank,detail\n");
var folder=Path.GetFullPath("Builds/Production/Readability/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
try
{
    string[] roster=UnitShowcase.Roster();
    for(int level=0;level<=2;level++)
    {
        for(int i=roster.Length-1;i>0;i--)
        {
            int j=dice.Next(i+1);
            string old=roster[i];roster[i]=roster[j];roster[j]=old;
        }
        for(int group=0;group<3;group++)
        {
            var id=new[]{"Near","Normal","Maximum"}[level]+"-"+(group+1);
            stage.roles=new string[12];
            stage.ranks=new int[12];
            for(int i=0;i<12;i++)
            {
                stage.roles[i]=roster[group*12+i];
                stage.ranks[i]=dice.Next(1,5);
            }
            stage.Angle=198;
            stage.preview=0;stage.allRanks=false;stage.columns=6;stage.forceLod=-1;stage.labels=false;
            stage.Assemble();
            float pitch=level==0?26:45;
            stage.Lens.aspect=16f/9;
            stage.View(16f/9,pitch);
            float size=level==0?4.75f:level==1?9:103;
            stage.Lens.orthographicSize=size;
            for(int i=0;i<stage.actors.Count;i++)
            {
                var actor=stage.actors[i];
                float dx=(i%6-2.5f)*size*.504f;
                float dz=(i<6?1:-1)*size*.39f/Mathf.Sin(pitch*Mathf.Deg2Rad);
                actor.root.localPosition=new Vector3(dx,0,dz);
                if(level==2)actor.root.localScale*=2.1f;
            }
            stage.Sample(.66f);
            if(stage.Visible!=12)throw new System.Exception("Missing model");
            for(int i=0;i<12;i++)
            {
                var actor=stage.actors[i];
                if(actor.Detail!=level)throw new System.Exception("Incorrect detail");
                var suit=actor.outfit;
                report.AppendLine($"{id},{i+1},{(suit.grove?"Grove":"Crown")},{suit.role},{suit.rank},{level}");
            }
            CameraCapture.Take(stage.Lens,Path.Combine(folder,id+".png"),1920,1080);
        }
    }
    File.WriteAllText(Path.Combine(folder,"Key.csv"),report.ToString());
    File.WriteAllText(Path.Combine(folder,"Seed.txt"),seed.ToString()+"\n");
    return folder;
}
finally
{
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WorkshopReview.Study);
    WorkshopLibrary.Clear();
}
