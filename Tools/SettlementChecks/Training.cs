using UnityEngine;
using Ascension;
using Ascension.Settlers;
using UnityEditor;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != SettlementScene.Path) return "Check settlement project";
var living=Object.FindAnyObjectByType<LivingSettlement>();
var view=Object.FindAnyObjectByType<Survey>();
var s=living.Game;
var game=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
var cam=view.GetComponentInChildren<Camera>();

if (living.Rate==0 || Screen.width!=1920 || Screen.height!=1080 ||
    s.people.Any(p=>p.Role!=Job.Idle || p.bio.history.Count!=1 || p.bio.xp!=0 || p.bio.nominated) || s.projects.Count!=0)
    return "Start a fresh M1B match in the 1920 x 1080 Game view.";
var folder=Path.GetFullPath("Builds/Production/Training/"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
var slot=typeof(LivingSettlement).GetField("testSlot",flags);
var save=Path.Combine(folder,"Practice.json");
slot.SetValue(living,save);
var log=new List<string>();
var actions=new Queue<System.Action>();
game.Focus();
bool background=Application.runInBackground;
Application.runInBackground=true;
int checkpoint=0;
void Report(string record)
{
    log.Add(record);
    File.WriteAllLines(Path.Combine(folder,"Results.txt"),log);
}
void Require(bool pass,string label)
{
    if(!pass) throw new System.Exception(label);
    Report("PASS  "+label);
}
void Capture(string name)
{
    ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));
    Report("VIEW  "+name+" at "+s.clock.ToString("F1")+" seconds  "+s.wood+" wood  "+s.food+" food");
}
void ClickUI(float x,float y,int button=0)
{
    var size=(Vector2)game.GetType().GetProperty("zoomAreaScale",flags).GetValue(game);
    var pos=new Vector2(game.position.width*.5f,game.position.height*.5f+34.5f)+new Vector2(x-720,y-405)*(Screen.height/810f)*size.x;
    foreach(var type in new[]{EventType.MouseDown,EventType.MouseUp})
        game.SendEvent(new Event{type=type,button=button,mousePosition=pos,clickCount=1});
}


var training=typeof(LivingSettlement).GetField("trainingYard",flags);
bool original=(bool)training.GetValue(living);
void Next(System.Action a)=>actions.Enqueue(a);
void View(string name,Vector3 focus,float zoom)
{
    Next(()=>{
        typeof(Survey).GetField("focus",flags).SetValue(view,focus);
        typeof(Survey).GetField("hidePanels",flags).SetValue(view,true);
        typeof(Survey).GetField("yaw",flags).SetValue(view,-36f);
        cam.orthographicSize=zoom;
    });
    Next(()=>Capture(name));
}

var center=s.Map.Pos(s.Home);
Next(()=>{
    training.SetValue(living,true);
    living.ResetSettlement(); living.SetRate(0);s=living.Game;
    s.Issue(2,CivilianOrder.AssignRole,Job.Lumber);
    for(int i=0;i<800 && s.Find(2).load==0;i++)s.Tick();
    Require(s.Find(2).load>0,"Bram carrying wood before training");
});
void Enroll(int id,int row)
{
    Next(()=>ClickUI(151,152+(id-1)*61));
    Next(()=>ClickUI(1332,162));
    Next(()=>ClickUI(863,254+row*56));
    Next(()=>Require(s.Find(id).Enrolled,"Training via inspector for "+s.Find(id).Name));
}
Enroll(2,0);
Next(()=>Capture("01-Returning"));
Enroll(3,1);
Enroll(4,2);
Next(()=>{
    for(int i=0;i<300 && s.Find(2).work!=Work.Drilling;i++)s.Tick();
    Require(s.Find(2).work==Work.Drilling && s.Find(2).trips==1 && s.wood==s.Find(2).lifetimeWood,
        "Training after sealed delivery");
    for(int i=0;i<13;i++)s.Tick();
    Require(living.SaveGame(),"Saved a drill in progress");
});
Next(()=>Capture("02-Drill"));
View("03-Training",center+new Vector3(0,.58f,-1),3.9f);
Next(()=>{
    Require(living.LoadGame(),"Restored the course");
    living.SetRate(0);s=living.Game;
    Require(s.Find(2).Enrolled && s.Find(2).drillTicks>0,"Restored practice stage");
    for(int i=0;i<160;i++)s.Tick();
    Require(s.Find(2).Role==Job.Melee && s.Find(3).Role==Job.Archer && s.Find(4).Role==Job.Caster &&
        s.people.Count(a=>a.work==Work.Ready)==3 && s.people.All(a=>!a.Enrolled && a.bio.stars==0) &&
        s.Find(2).bio.xp==s.wood*2 && s.Find(3).bio.xp==0 && s.Find(4).bio.xp==0,
        "Three careers in reserve with no practice XP or command");
});
Next(()=>ClickUI(151,213));
Next(()=>Capture("04-Reserve"));
View("05-Company",center+new Vector3(0,.58f,-1),3.4f);
Next(()=>{
    typeof(Survey).GetField("hidePanels",flags).SetValue(view,false);
    typeof(Survey).GetField("hideTags",flags).SetValue(view,false);
});
Next(()=>ClickUI(1170,195));
Next(()=>{
    Require(s.Find(2).Role==Job.Lumber && s.Find(2).bio.history.SequenceEqual(new[]{Job.Idle,Job.Lumber,Job.Melee,Job.Lumber}),
        "Shared role selector resumes original trade");
    for(int i=0;i<500 && s.Find(2).trips<2;i++)s.Tick();
    Require(s.Find(2).trips==2 && s.Find(2).bio.xp==s.wood*2,"Retained trade resumes productive work without duplicate XP");
});
int prior=-1,frame=-1;
var deadline=EditorApplication.timeSinceStartup+140;
EditorApplication.CallbackFunction pump=null;
void Finish(string result)
{
    EditorApplication.update-=pump;
    Application.runInBackground=background;
    if(living)
    {
        slot.SetValue(living,null);
        training.SetValue(living,original);
        living.ResetSettlement();
    }
    Report(result);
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
