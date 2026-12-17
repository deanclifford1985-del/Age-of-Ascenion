// Run on the default camp in an isolated Unity Game view. All decisions and
// save files are disposable. The added residents are specific to this test.
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Ascension;
using Ascension.Settlers;

var living=Object.FindAnyObjectByType<LivingSettlement>();
if(!Application.isPlaying || !living || living.Game==null || living.Game.wagon ||
    living.Game.people.Count!=5 || living.Game.people.Any(p=>p.Role!=Job.Idle) ||
    Screen.width*9!=Screen.height*16) return "Use a fresh settlement in a 16 by 9 Game view";
var view=living.GetComponent<Survey>();
var window=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
var slot=typeof(LivingSettlement).GetField("testSlot",flags);
if(slot.GetValue(living)!=null)return "A test slot is already active";
string folder=Path.GetFullPath("Builds/SettlementChecks/Roster/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
slot.SetValue(living,Path.Combine(folder,"Roster.json"));
var pending=new Queue<System.Action>();
var reports=new List<string>();
object Field(string key)=>typeof(Survey).GetField(key,flags).GetValue(view);
int CountBodies()=>view.GetComponentsInChildren<Transform>().Count(t=>t.name.StartsWith("Settler "));
void Check(bool ok,string step)
{
    reports.Add((ok?"PASS  ":"FAIL  ")+step);
    if(!ok)throw new System.Exception(step);
}
void Next(System.Action step)=>pending.Enqueue(step);
void Click(float x,float y)=>Next(()=>{
    float scale=((Vector2)window.GetType().GetProperty("zoomAreaScale",flags).GetValue(window)).x;
    var pos=new Vector2(window.position.width*.5f,window.position.height*.5f+34.5f)+
        new Vector2(x-720,y-405)*(Screen.height/810f)*scale;
    foreach(var type in new[]{EventType.MouseDown,EventType.MouseUp})
        window.SendEvent(new Event{type=type,button=0,mousePosition=pos,clickCount=1});
});
string Rows()
{
    object q=Field("roster");
    var list=(System.Collections.IList)q.GetType().GetField("rows",flags).GetValue(q);
    var ids=new List<int>();
    foreach(object row in list)ids.Add(((Person)row.GetType().GetField("person",flags).GetValue(row)).Id);
    return string.Join(",",ids);
}
void Capture(string title)=>ScreenCapture.CaptureScreenshot(Path.Combine(folder,title+".png"));
bool Add(int key,string name,bool household)
{
    object[] args={key,name,household,0};
    return (bool)typeof(Settlement).GetMethod("TryAdmit",flags).Invoke(living.Game,args);
}
string original="",larger="";
var game=living.Game;
var previousBackground=Application.runInBackground;
Application.runInBackground=true;
window.Focus();
living.SetRate(0);
Next(()=>{
    Check(CountBodies()==5,"Five founders in the standard opening");
    living.Select(1); living.Assign(Job.Lumber);
    living.Select(2); living.Assign(Job.Lumber);
    living.Select(3); living.Assign(Job.Gatherer);
    living.Select(4); living.Assign(Job.Builder);
    living.Select(5); living.Assign(Job.Scout);
    for(int t=0;t<280;t++)
    {
        game.Tick();
        while(game.choices.Count>0)game.Resolve(game.choices[0].site,0);
    }
    original=game.Snapshot();
});
Click(224,102);
Next(()=>Check(Field("sheet").ToString()=="Roster" && Rows()=="1,2,3,4,5","Compare shows five named residents"));
Click(904,199);
Next(()=>{
    Check(Rows()=="5,1,3,2,4" && game.Snapshot()==original,"Potential order preserves the planner and save");
    Capture("01-Roster");
});
Click(904,230);
Click(943,441);
Next(()=>Check(Rows()=="5","Potential at least 80 finds Linn"));
Click(439,157);
Click(765,272);
Next(()=>{
    Check(Rows()=="" && game.Snapshot()==original,"Lumber and high potential produce a safe empty table");
    Capture("02-Empty");
});
Click(881,112);
Click(439,157);
Click(765,272);
Next(()=>Check(Rows()=="1,2","Clear and select Lumber finds Ada and Bram"));
Click(427,321);
Next(()=>Check(living.SelectedId==2 && Field("sheet").ToString()=="Closed","A comparison row opens Bram in the existing inspector"));
Click(1247,195);
Next(()=>{
    Check(game.Find(2).Role==Job.Gatherer && game.Find(2).bio.Skill(Job.Lumber)>0,"The shared selector keeps Bram's Lumber skill");
    game.refugees=3;
    Check(Add(8801,"Mae",true) && Add(8802,"Nell",false) && !Add(8801,"Mae",true),
        "One household enrollment and one outside arrival, with a duplicate refused");
    Check(game.Population==9 && game.refugees==2,"The household member was already counted");
});
Next(()=>Check(CountBodies()==7 && game.people.Count==7,"All seven named records have one active body"));
Click(224,102);
Click(881,112);
Click(439,157);
Click(943,272);
Click(652,157);
Click(587,272);
Click(828,229);
Click(589,272);
Next(()=>{
    Check(Rows()=="2","Search former Lumber skill while filtering for current Gatherers");
    Capture("03-Skills");
});
Click(881,112);
Click(1008,625);
Next(()=>{
    Check((int)Field("rosterPage")==1,"Paged comparison reaches residents six and seven");
    Capture("04-Residents");
});
Click(424,274);
Next(()=>Check(living.SelectedId==6 && (int)Field("sidePage")==1,"Mae opens by persistent ID on sidebar page two"));
Click(1169,195);
Next(()=>{
    Check(game.Find(6).Role==Job.Lumber && game.Find(1).Role==Job.Lumber,
        "The new resident and the founder remain independently assignable");
    larger=game.Snapshot();
    Check(living.SaveGame(),"Save the expanded roster");
    living.ResetSettlement();living.SetRate(0);
});
Next(()=>{
    Check(CountBodies()==5 && (int)Field("sidePage")==0,"Reset removes extra bodies and resets paging");
    Check(living.LoadGame() && living.Game.Snapshot()==larger,"Load restores all careers and household totals");
    living.SetRate(0);
});
Next(()=>Check(CountBodies()==7 && !Add(8802,"Nell",false),"Seven bodies return and the transaction stays claimed"));
Click(156,102);
Click(128,213);
Next(()=>{
    Check(living.SelectedId==7,"Sidebar page two inspects Nell");
    Capture("05-Reloaded");
});
Next(()=>{
    living.ResetSettlement();living.SetRate(0);
});
Next(()=>Check(living.Game.people.All(p=>p.Role==Job.Idle) && CountBodies()==5 &&
    living.Game.Population==5 && living.Game.nextPersonId==6,"Clean reset restores the normal five-person start"));
int frame=-1,last=-1;
double deadline=EditorApplication.timeSinceStartup+100;
EditorApplication.CallbackFunction pump=null;
UnityEngine.Events.UnityAction step=null;
void Finish(string outcome)
{
    EditorApplication.update-=pump;
    Application.onBeforeRender-=step;
    Application.runInBackground=previousBackground;
    if(living){slot.SetValue(living,null);living.SetRate(1);}
    reports.Add(outcome);
    File.WriteAllLines(Path.Combine(folder,"Results.txt"),reports);
}
pump=()=>{
    if(!living||!Application.isPlaying||EditorApplication.timeSinceStartup>deadline)
    {Finish("FAIL  Timed out");return;}
    window.Repaint(); EditorApplication.QueuePlayerLoopUpdate();
};
step=()=>{
    if(last==Time.frameCount)return;
    last=Time.frameCount;
    if(++frame%10!=0)return;
    try
    {
        if(pending.Count>0)pending.Dequeue()();
        else Finish("COMPLETE  "+reports.Count+" passed, 0 failed");
    }
    catch(System.Exception e)
    {
        Finish("FAIL  "+e.Message+"  Page "+Field("sheet")+"  Rows "+Rows()+"  Selected "+living.SelectedId);
    }
};
EditorApplication.update+=pump;
Application.onBeforeRender+=step;
return folder;
