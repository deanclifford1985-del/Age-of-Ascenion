using System.IO;
using System.Linq;
using UnityEngine;
using Ascension.Workshop;

if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)return "Use a clean review scene";
WorkshopReview.OpenHall();
var stage=Object.FindAnyObjectByType<UnitShowcase>();
var seen=new System.Collections.Generic.HashSet<string>();
var folder=Path.GetFullPath("Builds/Production/Gallery");
Directory.CreateDirectory(folder);
void Assert(bool ok,string name)
{
    if(!ok)throw new System.Exception("Gallery "+name);
}
try
{
    Assert(stage.allRanks&&stage.roles.SequenceEqual(UnitShowcase.Roster()),"roster mismatch");
    stage.Assemble();
    stage.Lens.aspect=16f/9;
    stage.FrameGroup(-1);
    stage.Sample(.513f);
    Assert(stage.Visible==144,"opening overview");
    CameraCapture.Take(stage.Lens,Path.Combine(folder,"Overview.png"),1920,1080);
    foreach(var actor in stage.actors)
    {
        var c=actor.outfit;
        Assert(seen.Add((c.grove?"Grove/":"Crown/")+c.role+"/"+c.rank),"repeat");
    }
    int poses=0;
    for(int g=0;g<stage.roles.Length;g++)
    {
        stage.FrameGroup(g);
        stage.Angle=stage.roles[g].Contains("Fisher")?225:201;
        for(int n=0;n<3;n++)
        {
            stage.preview=n;
            stage.forceLod=n;
            stage.Sample(.59f);
            Assert(stage.Visible==4,"focus mismatch "+stage.roles[g]);
            for(int i=0;i<4;i++)
            {
                var actor=stage.actors[g*4+i];
                var p=stage.Lens.WorldToViewportPoint(actor.root.position+Vector3.up);
                Assert(actor.root.gameObject.activeSelf&&actor.Detail==n&&p.z>0&&p.x>0&&p.y>0&&p.x<1&&p.y<1,"off frame");
                poses++;
            }
        }
    }
    stage.FrameGroup(-1);
    stage.forceLod=-1;
    stage.preview=-1;
    stage.Animate(1,true);
    stage.Animate(1.007f,true);
    Assert(stage.Visible==144&&stage.Animated<144&&stage.Animated>0,"pose throttling");
    int sample=stage.Animated;
    stage.Lens.transform.position+=Vector3.right*100;
    stage.Animate(1.012f,true);
    Assert(stage.Visible==0&&stage.Animated==0,"off-camera updates");
    stage.FrameGroup(-1);
    stage.Animate(1.016f,true);
    Assert(stage.Visible==144&&stage.Animated==144,"visible poses after return");
    var result=$"PASS  {seen.Count} distinct models, 36 rank groups, {poses} in-frame LOD checks. At +7 ms {sample} actors sampled. Offscreen 0. On return 144.";
    File.WriteAllText(Path.Combine(folder,"Gallery.txt"),result+"\n");
    return result;
}
finally
{
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WorkshopReview.Study);
    WorkshopLibrary.Clear();
}
