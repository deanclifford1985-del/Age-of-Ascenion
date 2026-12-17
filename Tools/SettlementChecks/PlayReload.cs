// Run this Unity CLI script three times in the same fresh Play session.
// Allow the Editor to finish reloading and render a few frames between calls.
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using Ascension;
using Ascension.Settlers;
using Ascension.Workshop;

var living=Object.FindAnyObjectByType<LivingSettlement>();
if(!Application.isPlaying||!living||living.Game==null)return "Use a fresh settlement";
var view=living.GetComponent<Survey>();
var camera=view.GetComponentInChildren<Camera>();
var flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
var slot=typeof(LivingSettlement).GetField("testSlot",flags);
var game=living.Game;
var bram=game.Find(2);
const string key="Ascension.Settlement.ReloadTest";
string folder=SessionState.GetString(key,"");
void Check(bool pass,string message)
{
    if(!pass)throw new System.Exception(message);
    File.AppendAllText(Path.Combine(folder,"Results.txt"),"PASS "+message+"\n");
}
void Snapshot(string stage)
{
    File.WriteAllText(Path.Combine(folder,stage+".json"),game.Snapshot());
    File.AppendAllText(Path.Combine(folder,"Results.txt"),
        $"{stage} at tick {game.ticks}, {bram.load} wood in batch {bram.batch}, {bram.lastPaid} paid, {game.woodDelivered} delivered, {game.heldWood} held, {game.discovered} tiles\n");
}
void Until(System.Func<bool> done)
{
    for(int i=0;i<1500&&!done();i++)game.Tick();
    if(!done())throw new System.Exception("Timed out at "+game.ticks);
}
var domain=System.AppDomain.CurrentDomain;
if(string.IsNullOrEmpty(folder)||game.projects.Count==0)
{
    if(game.projects.Count!=0||game.people.Any(p=>p.Role!=Job.Idle||p.bio.xp!=0)||slot.GetValue(living)!=null)
        return "Use a fresh quick start";
    folder=Path.GetFullPath("Builds/Production/PlayReload/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff"));
    Directory.CreateDirectory(folder);
    SessionState.SetString(key,folder);
    domain.SetData(key+".waiting","pending");
    slot.SetValue(living,Path.Combine(folder,"Disposable.json"));
    living.SetRate(0);
    var roles=new[]{Job.Lumber,Job.Lumber,Job.Gatherer,Job.Builder,Job.Scout};
    foreach(var person in game.people)
    {
        living.Select(person.Id);
        if(!living.Assign(roles[person.Id-1]))throw new System.Exception("Role assignment");
    }
    living.Select(2);
    living.TogglePlacement();
    Check(living.PlaceShed(game.Map.ID(14,81)),"Placed a legal shed in the real settlement");
    Until(()=>game.heldWood==24&&bram.load==8&&bram.batch>bram.lastPaid);
    Check(game.stores.Count==1,"Bram has a sealed load during construction");
    camera.orthographicSize=6;
    Snapshot("Carrying");
    EditorApplication.delayCall+=()=>EditorUtility.RequestScriptReload();
    return "First reload requested "+folder;
}
bool second=File.Exists(Path.Combine(folder,"Reassigned.json"));
string stage=second?"Reassigned":"Carrying";
Check(domain.GetData(key+".waiting")==null,"New script domain for "+stage);
Check(game.Map!=null&&game.Map.elevation!=null&&game.Map.elevation.Length==161*161,"Terrain lookup restored");
Check(game.Snapshot()==File.ReadAllText(Path.Combine(folder,stage+".json")),"Exact progress, choices, reservations, cargo and routes at "+stage);
Check(living.Rate==0&&living.SelectedId==2&&camera.orthographicSize==6,"Selected worker, pause and zoom retained");
Check(living.SavePath==Path.Combine(folder,"Disposable.json")&&!File.Exists(living.SavePath),"Test save isolated and unwritten");
var reg=(System.Collections.IDictionary)typeof(Survey).GetField("residents",flags).GetValue(view);
var resident=reg[2];
var actor=(Performer)resident.GetType().GetField("actor",flags).GetValue(resident);
Check(reg.Count==5&&view.GetComponentsInChildren<Camera>(true).Length==1&&
      view.GetComponentsInChildren<Transform>(true).Count(t=>t.parent==view.transform&&t.name.StartsWith("Settler "))==5,
      "One camera and five runtime actors");
Check(actor.Skin&&actor.outfit.person==2&&actor.outfit.role==(second?"Gatherer":"Lumberjack"),"Bram has the correct rig");
if(!second)
{
    Check(living.Assign(Job.Gatherer)&&actor.outfit.role=="Gatherer"&&bram.load==8,"Reassigned with cargo through restored role event");
    Snapshot("Reassigned");
    domain.SetData(key+".waiting","pending");
    EditorApplication.delayCall+=()=>EditorUtility.RequestScriptReload();
    return "Second reload requested "+folder;
}
int previous=bram.lifetimeWood,batch=bram.batch;
var uninterrupted=Settlement.Restore(game.Map,File.ReadAllText(Path.Combine(folder,"Carrying.json")));
if(!uninterrupted.Issue(2,CivilianOrder.AssignRole,Job.Gatherer))throw new System.Exception("Control assignment");
for(int i=0;i<600;i++){game.Tick();uninterrupted.Tick();}
Check(bram.lifetimeWood==previous+8&&bram.lastPaid>=batch&&bram.Role==Job.Gatherer,"The original trade received the load once");
Check(game.completedProjects==1&&game.heldWood==0&&game.spentWood==24,"Construction finished at the original cost");
Check(game.Snapshot()==uninterrupted.Snapshot(),"All saved data match a 600-tick control");
Check(living.Assign(Job.Lumber)&&actor.outfit.role=="Lumberjack","Repeated role changes still fit the same worker");
slot.SetValue(living,null);
SessionState.EraseString(key);
File.AppendAllText(Path.Combine(folder,"Results.txt"),"COMPLETE\n");
return folder;
