// Run with a fresh Living Settlement in the Unity Editor. Advance real work
// ticks between photographs. This replay never sets XP, role training or cargo.
using UnityEngine;
using Ascension;
using Ascension.Settlers;
using Ascension.Workshop;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

if(!Application.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=SettlementScene.Path)
    return "Start a new Living Settlement";
var living=Object.FindAnyObjectByType<LivingSettlement>();
var view=Object.FindAnyObjectByType<Survey>();
var lens=view.GetComponentInChildren<Camera>();
if(living.Game.projects.Count!=0||living.Game.people.Any(p=>p.Role!=Job.Idle||p.bio.xp!=0||p.bio.history.Count!=1))
    return "Requires a fresh settlement";
var folder=Path.GetFullPath("Builds/Production/Progression/"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
var slot=typeof(LivingSettlement).GetField("testSlot",flags);
var previousSlot=slot.GetValue(living);
slot.SetValue(living,Path.Combine(folder,"Bram.json"));
bool background=Application.runInBackground;
Application.runInBackground=true;
living.ResetSettlement();living.SetRate(0);living.Select(2);
var actions=new Queue<System.Action>();
var registry=(System.Collections.IDictionary)typeof(Survey).GetField("residents",flags).GetValue(view);
var resident=registry[2];
var actor=(Performer)resident.GetType().GetField("actor",flags).GetValue(resident);
var rig=actor.root;
var portrait=resident.GetType().GetField("portrait",flags).GetValue(resident);
var bram=living.Game.Find(2);
int potential=bram.bio.potential,intelligence=bram.bio.intelligence;
string history="";
void Note(string info)=>File.AppendAllText(Path.Combine(folder,"Results.txt"),info+"\n");
void Check(bool ok,string why)
{
    if(!ok)throw new System.Exception(why);
    Note("PASS "+why);
}
void Set(string key,object value)=>typeof(Survey).GetField(key,flags).SetValue(view,value);
void Until(System.Func<bool> reached)
{
    var s=living.Game;
    for(int n=0;n<18000&&!reached();n++)s.Tick();
    if(!reached())throw new System.Exception("No productive route at "+s.clock+" "+s.Action(bram));
    Settlement.Restore(s.Map,s.Snapshot());
}
void Frame(string label,int tier,string role,bool panels)
{
    actions.Enqueue(()=>
    {
        var p=living.Game.Find(2);
        var bio=p.bio;
        Check(registry[2]==resident&&rig==actor.root&&actor.outfit.person==2&&bio.name=="Bram"&&
            bio.intelligence==intelligence&&bio.potential==potential&&portrait!=null&&
            portrait==resident.GetType().GetField("portrait",flags).GetValue(resident),label+" identity");
        Check(actor.outfit.role==role&&actor.outfit.rank==tier&&bio.stars==0&&bio.title==Hero.None&&
            !bio.commanding&&actor.Skin.sharedMesh==actor.Rig.detail[actor.Detail],label+" rank and skinned mesh");
        if(p.load>0)
            Check(rig.Find("Equipment/Logs")&&actor.Action!=ActionPose.Deposit,label+" shows sealed cargo before arrival");
        Set("hidePanels",!panels);Set("hideTags",true);Set("follow",false);
        Set("focus",rig.position);Set("yaw",rig.eulerAngles.y-155f);
        lens.orthographicSize=2.22f;
    });
    actions.Enqueue(()=>
    {
        var p=living.Game.Find(2);
        Note($"VIEW {label}  {living.Game.clock:F1}s  {p.bio.xp} XP  {p.bio.Skill(Job.Lumber)} Lumber  {p.trips} trips  {p.lifetimeWood} wood paid  {p.load} in transit  {p.batch} batch  {p.lastPaid} last paid");
        ScreenCapture.CaptureScreenshot(Path.Combine(folder,label+".png"));
    });
}
actions.Enqueue(()=>Check(living.Assign(Job.Lumber),"Bram starts work"));
int batch=0,amount=0,stock=0,xp=0;
for(int i=1;i<=4;i++)
{
    int rank=i;
    actions.Enqueue(()=>
    {
        Until(()=>bram.Skill>=(rank-1)*25&&bram.load>0&&bram.carriedSteps>1&&bram.Next!=bram.destination&&bram.work==Work.Hauling);
        Check(bram.Skill<rank*25&&bram.bio.xp==2*bram.lifetimeWood&&bram.lifetimeWood==living.Game.wood&&
            bram.bio.xp==bram.bio.training[(int)Job.Lumber],"Earned stage "+rank+" only from deposits");
    });
    Frame("0"+i+"-Lumber",i,"Lumberjack",true);
}
actions.Enqueue(()=>
{
    batch=bram.batch;amount=bram.load;stock=living.Game.wood;xp=bram.bio.xp;
    Check(living.Assign(Job.Gatherer)&&bram.batch==batch&&bram.load==amount&&bram.Role==Job.Gatherer&&
        bram.bio.Skill(Job.Gatherer)==0,"Gatherer assignment preserves sealed wood");
    history=string.Join("/",bram.bio.history);
});
Frame("05-Gatherer",1,"Gatherer",true);
actions.Enqueue(()=>
{
    Check(rig.Find("Equipment/Logs")&&living.SaveGame(),"Retained wood visible in new role, saved in test slot");
    Check(living.LoadGame(),"Restored game with new clothing and cargo");
    living.SetRate(0);living.Select(2);
    bram=living.Game.Find(2);
});
Frame("06-Restored",1,"Gatherer",false);
actions.Enqueue(()=>
{
    Check(bram.load==amount&&bram.batch==batch&&rig.Find("Equipment/Logs")&&
        bram.bio.xp==xp&&history==string.Join("/",bram.bio.history),"Restored history, XP and outfit with cargo");
    Until(()=>bram.load==0);
    Check(living.Game.wood==stock+amount&&bram.lastPaid==batch&&bram.bio.xp==xp+2*amount&&
        bram.bio.training[(int)Job.Lumber]==bram.bio.xp&&bram.bio.training[(int)Job.Gatherer]==0,
        "One credit goes to Lumber after changing roles");
    Check(living.Assign(Job.Lumber),"Return to Lumber");
    Until(()=>bram.work==Work.Harvesting&&bram.workDone>1);
});
Frame("07-Returned",4,"Lumberjack",true);
actions.Enqueue(()=>
{
    Check(living.Game.wood==stock+amount&&bram.bio.xp==xp+2*amount&&bram.lastPaid==batch&&
        string.Join("/",bram.bio.history)==history+"/Lumber"&&!rig.Find("Equipment/Logs"),
        "Same person resumes stage IV without cargo or a repeat credit");
    living.ResetSettlement();
});
int prior=-1,frame=-1;
var deadline=EditorApplication.timeSinceStartup+140;
EditorApplication.CallbackFunction pump=null;
void Finish(string result)
{
    EditorApplication.update-=pump;
    if(living)slot.SetValue(living,previousSlot);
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
