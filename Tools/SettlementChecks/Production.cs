// Execute via Unity CLI in Play mode in a fresh M1B Living Settlement.
// The commands here are exactly the role and site choices offered by the UI.
// Skip between selected simulation instants. A live save slot is never read or written.
using UnityEngine;
using Ascension;
using Ascension.Workshop;
using Ascension.Settlers;
using UnityEditor;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Reflection;

if(!Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=SettlementScene.Path)
    return "Select the M1B Living Settlement in Play mode";
var living=Object.FindAnyObjectByType<LivingSettlement>();
var view=Object.FindAnyObjectByType<Survey>();
var camera=view.GetComponentInChildren<Camera>();
var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
if(living.Game.projects.Count>0||living.Game.people.Any(p=>p.Role!=Job.Idle||p.bio.xp!=0||p.bio.history.Count!=1))
    return "Requires a fresh settlement";
var folder=Path.GetFullPath("Builds/Production/Gameplay/"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
bool background=Application.runInBackground;
Application.runInBackground=true;
living.ResetSettlement();
living.SetRate(0);
var s=living.Game;
var actions=new Queue<System.Action>();
void Note(string info)=>File.AppendAllText(Path.Combine(folder,"Results.txt"),info+"\n");
void Set(string key,object value)=>typeof(Survey).GetField(key,flags).SetValue(view,value);
void Move(Vector3 pos,float size,float heading)
{
    Set("follow",false); Set("hidePanels",true); Set("hideTags",true); Set("focus",pos); Set("yaw",heading);
    camera.orthographicSize=size;
}
void Photo(string name,System.Func<Vector3> point,float size,float heading)
{
    actions.Enqueue(()=>Move(point(),size,heading));
    actions.Enqueue(()=>
    {
        ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));
        Note($"VIEW {name}  {s.clock:F1}s  {s.wood} wood  {s.heldWood} held  {s.food} food  "+
            string.Join(", ",s.people.Select(p=>p.Name+" "+s.Action(p))));
    });
}
void Check(bool good,string what)
{
    if(!good)throw new System.Exception(what);
    Note("PASS "+what);
}
void Until(System.Func<bool> done)
{
    for(int n=0;n<3200&&!done();++n)
    {
        s.Tick();
        if(s.choices.Count>0)
        {
            var q=s.choices[0];
            if(!s.Resolve(q.site,q.kind=="Ruins"?1:0))throw new System.Exception("Choice failed");
        }
    }
    if(!done())throw new System.Exception("Unreached target at "+s.clock);
}
void Role(int id,Job role) {living.Select(id);Check(living.Assign(role),s.Find(id).Name+" to "+role);}
var home=s.Map.Pos(s.Home);
int plot=s.Map.ID(14,81);
var site=s.Map.Pos(plot);
Ticket ticket=null;
Vector3 Foot(int id)=>view.transform.Find("Settler "+id).position;
Mesh Structure()=>view.transform.Find("Lumber Shed/Carpentry").GetComponent<MeshFilter>().sharedMesh;
var crew=s.people.Select(p=>p.Id).ToArray();
Photo("01-Camp",()=>home+new Vector3(-1,.36f,-1.7f),3.2f,-29);
actions.Enqueue(()=>
{
    living.TogglePlacement();
    var materials=Resources.FindObjectsOfTypeAll<Material>();
    string[] expected={"Settler-I","Lumberjack-I","Builder-I","Gatherer-I","Ranger-I","Crown-Shed","Crown-Camp"};
    Check(expected.All(name=>materials.Any(m=>m.name==name && m.GetTexture("_BaseMap") &&
        m.GetTexture("_NormalMap") && m.GetTexture("_Surface"))),"Worker and building maps prepared before placement");
    Check(living.PlaceShed(plot),"Site chosen");
    ticket=s.jobs[s.projects[0]];
    Role(1,Job.Lumber); Role(2,Job.Lumber); Role(3,Job.Gatherer); Role(4,Job.Builder); Role(5,Job.Scout);
    Until(()=>s.Find(2).work==Work.Harvesting&&s.Find(3).work==Work.Harvesting);
});
Photo("02-Survey",()=>site,2.5f,-24);
Photo("03-Felling",()=>Foot(2)+Vector3.forward*-.32f,1.94f,264);
Photo("04-Picking",()=>Foot(3)+Vector3.forward*-.28f,1.83f,302);
Photo("05-Scout",()=>Foot(5),2.2f,138);
actions.Enqueue(()=>
{
    var p=s.Find(2);
    Until(()=>
    {
        if(p.work!=Work.Harvesting||p.workNeeded-p.workDone<.56f)return false;
        float length=p.workNeeded-.56f;
        float angle=Mathf.Repeat(p.workDone/length*Mathf.Max(1,Mathf.RoundToInt(length*1.02f)),1);
        return angle>=.55f&&angle<.727f;
    });
});
Photo("05-Cutting",()=>Foot(2)+new Vector3(-.23f,.06f,-.17f),1.94f,250);
actions.Enqueue(()=>
{
    Check(Structure().name=="Lumber Shed 0","Initial stakes and plan");
    Until(()=>s.Find(2).work==Work.Hauling&&s.Find(2).load>0&&s.Find(2).carriedSteps>1);
});
Photo("06-Hauling",()=>Foot(2),2.3f,137);
actions.Enqueue(()=>Until(()=>ticket.progress>0&&Mathf.Repeat(ticket.progress*16f/Settlement.BuildUnits,1)>.56f));
Photo("07-Joinery",()=>site+new Vector3(0,.186f,-1.37f),1.89f,-62);
for(int i=1;i<=5;i++)
{
    int stage=i;
    actions.Enqueue(()=>Until(()=>ticket.progress>=(stage-1)*Settlement.BuildUnits/5+80));
    Photo("07-Frame-"+i,()=>site+new Vector3(0,.32f,-.83f),2.26f,-57);
    actions.Enqueue(()=>Check(Structure().name=="Lumber Shed "+stage&&s.heldWood==24,"Frame stage "+stage+" with escrow"));
}
actions.Enqueue(()=>Until(()=>ticket.complete&&s.people.Any(p=>p.work==Work.Hauling&&p.store>0&&p.carriedSteps>0)));
Photo("08-Shed",()=>site+new Vector3(.4f,.328f,-.98f),2.81f,-32);
Photo("09-Trade",()=>Vector3.Lerp(site,home,.5f)+new Vector3(0,.56f,-2.2f),4.75f,-17);
Photo("10-Play",()=>Vector3.Lerp(site,home,.5f)+new Vector3(0,.56f,-2.2f),9,0);
Photo("11-Overview",()=>new Vector3(80,0,80),103,0);
actions.Enqueue(()=>
{
    Check(ticket.complete&&s.spentWood==24&&s.stores[1].active,"Real finished shed");
    Check(s.CancelProject(ticket.id)&&!s.stores[1].active,"Cancel delivered store");
});
actions.Enqueue(()=>
{
    Check(!view.transform.Find("Lumber Shed"),"Cancelled renderer removed");
    living.TogglePlacement();
    Until(()=>s.PlotError(plot).Length==0&&s.wood>=24);
    Check(living.PlaceShed(plot),"Reused vacant site");
    var p=s.jobs[s.projects.Last()];
    Until(()=>p.progress>0);
    var restored=Settlement.Restore(s.Map,s.Snapshot());
    Check(restored.jobs[p.id].progress==p.progress&&restored.heldWood==24,"Snapshot preserves frame progress");
    int wood=s.wood;
    Check(s.CancelProject(p.id)&&s.wood==wood+24&&s.heldWood==0,"Cancelled partial frame refunds only reserved wood");
});
actions.Enqueue(()=>
{
    Check(!view.transform.Find("Lumber Shed")&&crew.SequenceEqual(s.people.Select(p=>p.Id)),"No ghost site or person");
    Until(()=>s.jobs.Any(t=>t.type==SiteType.Tree&&t.complete));
    var cut=s.jobs.First(t=>t.type==SiteType.Tree&&t.complete);
    Check(s.Felled(cut.cell)&&s.KnownWalkable(cut.cell),"Felled node is passable");
    Check(Settlement.Restore(s.Map,s.Snapshot()).Felled(cut.cell),"Loaded map keeps felled stump");
});
Photo("12-Clearing",()=>s.Map.Pos(s.jobs.First(t=>t.type==SiteType.Tree&&t.complete).cell),2.07f,254);
actions.Enqueue(()=>
{
    living.ResetSettlement();
});
int prior=-1,frame=-1;
var deadline=EditorApplication.timeSinceStartup+140;
EditorApplication.CallbackFunction pump=null;
void Finish(string result)
{
    EditorApplication.update-=pump;
    Application.runInBackground=background;
    Note(result);
}
pump=()=>
{
    if(!EditorApplication.isPlaying||!living||EditorApplication.timeSinceStartup>deadline)
    {Finish("FAIL Capture ended or timed out");return;}
    // Do not swap an LOD from onBeforeRender after skinning has already run.
    EditorApplication.QueuePlayerLoopUpdate();
    if(prior==Time.frameCount)return;
    prior=Time.frameCount;
    if(++frame%5!=0)return;
    try
    {
        if(actions.Count>0)actions.Dequeue()();
        else Finish("COMPLETE");
    }
    catch(System.Exception e) { Finish("FAIL "+e); }
};
EditorApplication.update+=pump;
return folder;
