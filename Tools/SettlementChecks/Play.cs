using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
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
var folder=Path.GetFullPath("Builds/SettlementChecks/Play/"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
var slot=typeof(LivingSettlement).GetField("testSlot",flags);
var save=Path.Combine(folder,"Playtest.json");
slot.SetValue(living,save);
var log=new List<string>();
var actions=new Queue<System.Action>();
game.Focus();
bool background=Application.runInBackground;
Mouse pointerTest=null;
Application.runInBackground=true;
int checkpoint=0;
void Report(string record)
{
    log.Add(record);
    File.WriteAllLines(Path.Combine(folder,"Playtest.txt"),log);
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
Vector2 GamePoint(float x,float y)
{
    var size=(Vector2)game.GetType().GetProperty("zoomAreaScale",flags).GetValue(game);
    return new Vector2(game.position.width*.5f,game.position.height*.5f+34.5f)+new Vector2(x-720,y-405)*(Screen.height/810f)*size.x;
}
void ClickUI(float x,float y,int button=0)
{
    var pos=GamePoint(x,y);
    foreach(var type in new[]{EventType.MouseDown,EventType.MouseUp})
        game.SendEvent(new Event{type=type,button=button,mousePosition=pos,clickCount=1});
}

void World(Vector3 at,int button=0)
{
    var screen=cam.WorldToScreenPoint(at);
    ClickUI(screen.x*1440/Screen.width,810-screen.y*810/Screen.height,button);
}
void Row(int id)=>ClickUI(151,152+(id-1)*61);
void Inspect(int id)=>World(s.Map.Pos(s.Find(id).cell)+Vector3.up);
void Role(Job role)=>ClickUI(new float[]{1110,1170,1247,1323,1385}[(int)role],195);
void Next(System.Action a)=>actions.Enqueue(a);
void Auto()
{
    while(s.choices.Count>0)
    {
        var c=s.choices[0];
        if(!s.Resolve(c.site,c.kind=="Ruins"?1:0)) throw new System.Exception("Choice did not resolve");
    }
}
void AdvanceTo(System.Func<bool> done,int limit=2400,bool answer=true)
{
    int jumps=0;
    while(!done() && jumps++<limit)
    {
        s.Tick();
        if(answer) Auto();
    }
    if(!done())throw new System.Exception("Timeout at "+s.clock+"  "+string.Join(", ",s.people.Select(p=>p.Name+" "+s.Action(p))));
}
void Advance(int ticks)
{
    for(int j=0;j<ticks;j++) { s.Tick();Auto(); }
}
Report("Unity "+Application.unityVersion+"    "+SystemInfo.graphicsDeviceName+"    "+Screen.width+" x "+Screen.height);
Next(()=>{
    typeof(LivingSettlement).GetMethod("Begin",flags).Invoke(living,new object[] {s.Map});
    s=living.Game;
});
Next(()=>{
    Require(s.people.Count==5 && s.Population==5 && s.people.All(p=>p.Role==Job.Idle) && s.stores.Count==1 &&
        view.GetComponentsInChildren<Transform>(true).Count(t=>t.name.StartsWith("Settler "))==5,
        "Five idle people, five unit bodies and one campsite");
    Capture("01-Founders");
});
Next(()=>{ ClickUI(928,39); });
Next(()=>{
    Require(living.Rate==0,"Game view pause button");
    Row(2);
});
Next(()=>{ Require(living.SelectedId==2,"Roster selects Bram");Role(Job.Lumber); });
Next(()=>{ Require(s.Find(2).Role==Job.Lumber,"Roster assignment to Lumber");Inspect(1); });
Next(()=>{ Require(living.SelectedId==1,"Clicking Ada in the world opens her inspector");Role(Job.Lumber); });
Next(()=>{ Require(s.Find(1).Role==Job.Lumber,"Inspector uses the same selector for Lumber");Row(3); });
Next(()=>Role(Job.Gatherer));
Next(()=>Inspect(4));
Next(()=>{Require(living.SelectedId==4,"Direct inspection of Edric");Role(Job.Builder);});
Next(()=>Row(5));
Next(()=>Role(Job.Scout));
string locked="";
Next(()=>{
    Require(s.people.Select(p=>p.Role).SequenceEqual(new[]{Job.Lumber,Job.Lumber,Job.Gatherer,Job.Builder,Job.Scout}),
        "Two Lumber, one Gatherer, one Builder and one Scout assigned by clicks");
    Advance(8);
    locked=s.Snapshot();
    cam.orthographicSize=103;
});
var crew=(System.Collections.IDictionary)typeof(Survey).GetField("residents",flags).GetValue(view);
Rect Badge(int id)
{
    var body=crew[id];
    return (Rect)body.GetType().GetField("label",flags).GetValue(body);
}
Rect Region(string property)=>(Rect)typeof(Survey).GetProperty(property,flags).GetValue(view);
void LabelBounds()
{
    var panels=new[]{"RosterPanel","InspectorPanel","ProjectsPanel","SupplyPanel","HomePanel","ChartFrame","NotesPanel"}.Select(Region).ToArray();
    var labels=Enumerable.Range(1,5).Select(Badge).Where(r=>r.width>0).ToArray();
    Require(labels.All(r=>r.x>0 && r.y>74 && r.xMax<1440 && r.yMax<=810 &&
        panels.All(panel=>!panel.Overlaps(r)) && labels.Count(t=>t.Overlaps(r))==1),
        "Visible unit labels stay clear of each other, stock, chart and controls");
}
void CheckCargo()
{
    var totals=(System.ValueTuple<int,int,int>)typeof(Survey).GetMethod("CargoTotals",flags).Invoke(view,null);
    Require(totals.Item1==s.people.Where(p=>p.cargo==Goods.Wood).Sum(p=>p.load) &&
        totals.Item2==s.people.Where(p=>p.cargo==Goods.Food).Sum(p=>p.load) &&
        totals.Item3==s.people.Count(p=>p.load>0) && s.wood+s.spentWood+s.heldWood==s.woodDelivered && s.food==s.foodDelivered,
        "Carried wood and food stay out of free and reserved stock");
}
Next(()=>{
    var pins=Enumerable.Range(1,5).Select(Badge).ToArray();
    Require(pins.All(r=>r.width==24&&r.height==24)&&pins.All(r=>pins.Count(t=>t.Overlaps(r))==1),
        "Five independent inspection targets at maximum strategic zoom");
    LabelBounds();
    Capture("01b-Map");
});
Next(()=>{
    var focus=Badge(3).center;
    pointerTest=InputSystem.AddDevice<Mouse>("Shield hover");
    pointerTest.MakeCurrent();
    InputSystem.QueueStateEvent(pointerTest,new MouseState{
        position=new Vector2(focus.x,810-focus.y)*(Screen.height/810f)});
});
Next(()=>{
    int hover=(int)typeof(Survey).GetField("hoveredWorker",flags).GetValue(view);
    Require(hover==3 && living.SelectedId==5 && s.Snapshot()==locked,
        "Hover identifies the Gatherer without changing the Scout selection or game state");
    Capture("01c-Pin");
});
Next(()=>{
    InputSystem.RemoveDevice(pointerTest);
    pointerTest=null;
    var focus=Badge(3).center;
    ClickUI(focus.x,focus.y);
});
Next(()=>{
    Require(living.SelectedId==3&&s.Snapshot()==locked,"The berry pin inspects Cora with no order");
    typeof(Survey).GetField("hideTags",flags).SetValue(view,true);
});
Next(()=>{
    Require(Enumerable.Range(1,5).All(id=>Badge(id)==Rect.zero),"No invisible tag hits with labels hidden");
    typeof(Survey).GetField("hideTags",flags).SetValue(view,false);
    cam.orthographicSize=9;
    Row(5);
});
Next(()=>{
    Require(living.SelectedId==5&&s.Snapshot()==locked,"Zoom and inspection leave every assignment and path intact");
    World(s.Map.Pos(s.Map.ID(21,84)),1);
});
Next(()=>{Require(s.Snapshot()==locked,"Right-click on terrain issues no orders to the Scout");World(s.Map.Pos(s.Map.ID(14,77)),1);});
Next(()=>{Require(s.Snapshot()==locked,"Right-click on a tree issues no harvest or movement order");ClickUI(117,693,1);});
Next(()=>{
    Require(s.Snapshot()==locked,"Right-click on the minimap issues no orders");
    var allowed=(bool)typeof(Survey).GetMethod("MoveTo",flags).Invoke(view,new object[]{s.HomeDoor});
    Require(!allowed && s.Snapshot()==locked,"Legacy survey order entry point is closed");
    ClickUI(1250,653);
});
int siteId=-1;
Next(()=>{
    Require(living.Placing,"Settlement placement mode activated");
    World(s.Map.Pos(s.Map.ID(14,81)));
});
Next(()=>{
    Require(s.projects.Count==1 && s.jobs[s.projects[0]].cell==s.Map.ID(14,81) && !living.Placing,"Blueprint placed by left-click at (14, 81)");
    siteId=s.projects[0];
    ClickUI(926,41);
});
Next(()=>{
    Require(living.Rate==1,"Resume button starts real-time simulation");
    checkpoint=s.ticks;
    ClickUI(1086,41);
});
Next(()=>{Require(living.Rate==4,"Speed control switches to 4x");});
Next(()=>{});
Next(()=>{});
Next(()=>{
    Require(s.ticks>checkpoint,"Live Play mode advanced autonomously between frames");
    living.SetRate(0);
    AdvanceTo(()=>s.jobs[siteId].progress>=420 && s.people.Any(p=>p.load>0));
    Row(4);
});
Next(()=>{
    Require(s.jobs[siteId].owner==4 && !s.jobs[siteId].complete && s.heldWood==24,"Builder claimed a funded blueprint while others worked");
    LabelBounds();
    CheckCargo();
    Capture("02-Construction");
});

int savedTick=0,carrier=0,assigned=0,prior=0;
Next(()=>{
    savedTick=s.ticks;
    carrier=s.people.First(p=>p.load>0).Id;
    assigned=s.Find(carrier).load;
    prior=s.Find(carrier).trips;
    ClickUI(1173,42);
});
Next(()=>{
    Require(File.Exists(save) && s.ticks==savedTick,"Save button recorded a mid-haul, mid-construction match in the test slot");
    Row(carrier);
});
Next(()=>Role(Job.Idle));
Next(()=>{
    var p=s.Find(carrier);
    Require(p.Role==Job.Idle && p.load==assigned,"Reassignment preserves in-flight cargo");
    CheckCargo();
    AdvanceTo(()=>p.work==Work.Idle);
    Require(p.trips==prior+1 && p.load==0 && p.lastPaid==p.batch,"Reassigned worker delivered the stack once");
    ClickUI(1269,40);
});
Next(()=>ClickUI(1269,40));
Next(()=>{
    living.SetRate(0);
    s=living.Game;
    Require(s.ticks>=savedTick && s.ticks<=savedTick+10 && s.heldWood==24 && s.Find(carrier).Role!=Job.Idle,
        "Load button restores escrow and previous occupations");
    AdvanceTo(()=>s.jobs[siteId].complete && s.Find(1).work==Work.Hauling && s.Find(1).store>0 && s.Find(1).carriedSteps>0);
    Row(1);
});
Next(()=>{
    Require(s.completedProjects==1 && s.people.All(p=>p.bio.xp>0) && s.food>0 && s.woodDelivered==s.wood+24 &&
        s.Find(1).destination==s.stores[1].door,"Five autonomous jobs, real stock, finished shed and loaded delivery to its door");
    LabelBounds();
    CheckCargo();
    Capture("03-Delivery");
});
Next(()=>ClickUI(1367,113));
Next(()=>{
    var middle=Region("MiddlePanel");
    Require(Enumerable.Range(1,5).Select(Badge).All(r=>r.width==0||!r.Overlaps(middle)),
        "Career panel has no overlapping inspection targets");
    Capture("04-Career");
});
Next(()=>ClickUI(1367,113));
Next(()=>{
    AdvanceTo(()=>s.choices.Count>0,6000,false);
    Row(5);
});
Next(()=>ClickUI(82,445));
int offerSite=-1;
Next(()=>{
    Require(s.Find(5).work==Work.Discovering,"Real Scout reached a decision without a movement order");
    offerSite=s.choices[0].site;
    Capture("05-Discovery");
});
Next(()=>ClickUI(622,751));
Next(()=>{
    Require(s.discoveries.Contains(offerSite) && !s.Resolve(offerSite,0),"Discovery UI pays once");
    AdvanceTo(()=>s.Find(5).work==Work.Exploring);
    Require(s.Find(5).Next>=0,"Scout resumes automatically");
    cam.orthographicSize=38;
    ClickUI(129,693);
});
Next(()=>{
    Require(!(bool)typeof(Survey).GetField("follow",flags).GetValue(view),"Minimap pans the camera without directing the scout");
    ClickUI(120,580);
    cam.orthographicSize=9;
    Row(4);
});
Next(()=>Role(Job.Scout));
Next(()=>{
    AdvanceTo(()=>s.Find(4).work==Work.Exploring && s.Find(5).work==Work.Exploring);
    Require(s.Find(4).destination!=s.Find(5).destination,"Second Scout reserves a different region");
    Advance(240);
    Require(s.people.Count==5 && s.Find(4).bio.training[(int)Job.Builder]>0,"Builder skill survives the switch to Scout");
    cam.orthographicSize=47;
    var a=s.Map.Pos(s.Find(4).cell);
    var b=s.Map.Pos(s.Find(5).cell);
    typeof(Survey).GetField("focus",flags).SetValue(view,(a+b)*.5f);
});
Next(()=>Capture("06-Exploration"));
Next(()=>ClickUI(1360,41));
Next(()=>ClickUI(1360,41));
Next(()=>{
    s=living.Game;
    Require(s.wood==0 && s.food==0 && s.stores.Count==1 && s.Population==5 && s.projects.Count==0 &&
        s.people.All(p=>p.Role==Job.Idle && p.load==0 && p.bio.xp==0 && p.Next<0) &&
        view.GetComponentsInChildren<Transform>(true).Count(t=>t.name.StartsWith("Settler "))==5,
        "Reset button returns to five fresh people, no stale units, assignments or stock");
});
int frame=-1,last=-1;
var deadline=EditorApplication.timeSinceStartup+120;
UnityEngine.Events.UnityAction step=null;
EditorApplication.CallbackFunction pump=null;
void Finish(string message)
{
    Application.onBeforeRender-=step;
    EditorApplication.update-=pump;
    if(living) slot.SetValue(living,null);
    if(pointerTest!=null && pointerTest.added)InputSystem.RemoveDevice(pointerTest);
    Application.runInBackground=background;
    Report(message);
}
pump=()=>{
    if(!EditorApplication.isPlaying || !living || EditorApplication.timeSinceStartup>deadline)
    { Finish("FAIL  Game view stopped or timed out");return; }
    game.Repaint();
    EditorApplication.QueuePlayerLoopUpdate();
};
step=()=>{
    if(last==Time.frameCount)return;
    last=Time.frameCount;
    if(++frame%10!=0)return;
    try
    {
        if(actions.Count>0)actions.Dequeue()();
        else Finish("COMPLETE  "+log.Count(x=>x.StartsWith("PASS"))+" passed, 0 failed");
    }
    catch(System.Exception error)
    {
        Finish("FAIL  "+error+"  Selected "+living.SelectedId+"  Rate "+living.Rate+"  Roles "+string.Join(", ",s.people.Select(p=>p.Role.ToString())));
    }
};
EditorApplication.update+=pump;
Application.onBeforeRender+=step;
return folder;
