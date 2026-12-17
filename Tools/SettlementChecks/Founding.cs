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
var folder=Path.GetFullPath("Builds/Production/Founding/"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
var slot=typeof(LivingSettlement).GetField("testSlot",flags);
var save=Path.Combine(folder,"Wagon.json");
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


var wagon=typeof(LivingSettlement).GetField("startWithWagon",flags);
bool original=(bool)wagon.GetValue(living);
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
var center=s.Map.Pos(s.Home)+Vector3.up*.61f;
Next(()=>{
    wagon.SetValue(living,true);
    living.ResetSettlement();
    living.SetRate(0);
    s=living.Game;
});
Next(()=>{
    Require(s.wagon && s.Population==5 && !s.founded && !living.Assign(Job.Lumber),"Packed wagon holds the founding party");
    Require(view.transform.Find("B01 • Settlement wagon") && !view.transform.Find("Crown campsite & supplies"),"Only B01 is visible");
    Capture("01-Arrival");
});
Next(()=>ClickUI(1242,656));
Next(()=>{
    Require(s.deploymentTicks==Settlement.DeployDuration,"Found campsite button starts deployment");
    ClickUI(1242,656);
    for(int i=0;i<8;i++)s.Tick();
    Require(living.SaveGame(),"Saved the travelling party to a disposable slot");
});
View("02-Wagon",center,2.2f);
Next(()=>{
    for(int i=0;i<36;i++)s.Tick();
    Require(s.founded && !s.wagon && !s.DeployWagon(),"Repeated input does not duplicate campsite");
    Require(living.LoadGame(),"Loaded the travelling party");
    s=living.Game;
    living.SetRate(0);
});
Next(()=>{
    Require(s.wagon && s.deploymentTicks==16 && s.stores.Count==1,"Resumed one deployment at the saved frame");
    for(int i=0;i<11;i++)s.Tick();
});
View("03-Unpacking",center,2.2f);
Next(()=>{for(int i=0;i<5;i++)s.Tick();});
View("04-Encampment",center,2.2f);
Next(()=>{
    Require(s.founded && !s.wagon && s.people.Count==5 && s.stores.Count==1 && s.stores[0].active &&
        view.transform.Find("Crown campsite & supplies") && !view.transform.Find("B01 • Settlement wagon"),
        "B02 replaces the wagon and opens storage");
    living.Select(1);
    Require(living.Assign(Job.Lumber),"Campsite unlocks roles");
    for(int i=0;i<500 && s.wood==0;i++)s.Tick();
    Require(s.wood>0 && s.woodDelivered==s.wood,"Delivered wood once at the same entrance");
    living.ResetSettlement();s=living.Game;
});
Next(()=>Require(s.wagon && s.people.Count==5 && s.stores.Count==1 && s.wood==0,"Reset reopens the wagon scenario"));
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
        wagon.SetValue(living,original);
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
