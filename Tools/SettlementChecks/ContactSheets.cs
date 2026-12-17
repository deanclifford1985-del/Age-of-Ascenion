// Unity CLI script. Use an idle, saved scene. Recreate the rows and ranks in
// the permanent art sheets with high-resolution cameras on the actual models.
using System.IO;
using UnityEngine;
using Ascension.Workshop;

if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)return "Use Edit mode";
var seen=new System.Collections.Generic.HashSet<string>();
var folder=Path.GetFullPath("Builds/Production/Comparisons/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
void Render(string sheet,float spacing,float angle,float pitch,params string[] roles)
{
    WorkshopReview.OpenStudy();
    var stage=Object.FindAnyObjectByType<UnitShowcase>();
    try
    {
        foreach(var role in roles)
            if(!seen.Add(role))throw new System.Exception("Duplicate "+role);
        stage.roles=roles;
        stage.Angle=angle;
        stage.columns=4;
        stage.allRanks=true;
        stage.preview=0;
        stage.forceLod=0;
        stage.Assemble();
        const int width=3328;
        const float row=2.37f;
        float height=roles.Length*row;
        int pixels=Mathf.RoundToInt(width*height/(4*spacing));
        float aspect=(float)width/pixels;
        stage.Lens.aspect=aspect;
        stage.View(aspect,pitch);
        stage.Lens.orthographicSize=height*.51f;
        for(int i=0;i<stage.actors.Count;i++)
        {
            var actor=stage.actors[i];
            float y=((roles.Length-1)*.5f-i/4)*row;
            actor.root.localPosition=new Vector3((i%4-1.5f)*spacing,0,y/Mathf.Sin(pitch*Mathf.Deg2Rad));
        }
        stage.Sample(.56f);
        if(stage.Visible!=4*roles.Length)throw new System.Exception("Culled actor in "+sheet);
        foreach(var actor in stage.actors)
        {
            if(actor.Detail!=0)throw new System.Exception("Expected closest mesh");
            if(actor.outfit.role=="Fisher")actor.root.localRotation=Quaternion.Euler(0,225,0);
        }
        CameraCapture.Take(stage.Lens,Path.Combine(folder,sheet+".png"),width,pixels);
    }
    finally
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WorkshopReview.Study);
        WorkshopLibrary.Clear();
    }
}
Render("Crown-Foundations",2.33f,202,8,"Settler","Ranger","Swordsman","Royal Guard");
Render("Crown-Trades",2.33f,197,8,"Lumberjack","Gatherer","Builder");
Render("Crown-Resources",2.41f,207,8,"Farmer","Fisher","Miner");
Render("Crown-Cavalry",2.76f,202,8,"Longbowman","Mounted Knight","Royal Paladin");
Render("Crown-Command",2.33f,159,8,"Archmage","Cleric","Field General");
Render("Crown-Siege",2.76f,202,18,"Catapult","Trebuchet");
Render("Grove-Foundations",2.33f,202,8,"Grove/Grove Tender","Grove/Sprite","Grove/Wood Elf Warrior","Grove/Bark Guardian");
Render("Grove-Cavalry",2.76f,202,8,"Grove/Dryad","Grove/Centaur","Grove/Elder Centaur");
Render("Grove-Siege",2.76f,163,9,"Grove/Treewalker","Grove/Ancient Treewalker");
Render("Grove-Command",2.33f,202,8,"Grove/Druid","Grove/Nymph","Grove/Grove Warden");
Render("Grove-Trades",2.33f,197,8,"Grove/Lumberjack","Grove/Gatherer","Grove/Builder");
Render("Grove-Resources",2.41f,207,8,"Grove/Farmer","Grove/Fisher","Grove/Miner");
if(!seen.SetEquals(UnitShowcase.Roster()))throw new System.Exception("Check role coverage");
return folder;
