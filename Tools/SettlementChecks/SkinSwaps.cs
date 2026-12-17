// Exercise the late role event which can occur after skinning was queued.
// Run in an isolated Play session with a freshly reset standard camp.
using System.Linq;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Ascension;
using Ascension.Workshop;
using Ascension.Settlers;

var living=Object.FindAnyObjectByType<LivingSettlement>();
if(!Application.isPlaying || !living || living.Game==null || !living.Game.founded ||
    living.Game.people.Count!=5 || living.Game.people.Any(p=>p.Role!=Job.Idle))return "Start a fresh camp";
var view=living.GetComponent<Survey>();
var flags=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
var map=(System.Collections.IDictionary)typeof(Survey).GetField("residents",flags).GetValue(view);
var cam=view.GetComponentInChildren<Camera>();
var window=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
string folder=Path.GetFullPath("Builds/SettlementChecks/SkinSwaps/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
Directory.CreateDirectory(folder);
window.Focus();
bool prior=Application.runInBackground;
Application.runInBackground=true;
var zoom=new[]{5f,9f,39f};
var looks=new[]{"Settler","Lumberjack","Gatherer","Builder","Ranger"};
int last=-1,frame=-1,changes=0,bodies=0,shadows=0,errors=0;
string firstError="";
var history=new System.Text.StringBuilder("phase,roleOffset,lod,activeSkins,activeShadows,instances\n");
double deadline=EditorApplication.timeSinceStartup+90;
UnityEngine.Events.UnityAction tick=null;
EditorApplication.CallbackFunction pump=null;
Application.LogCallback observe=(message,stack,kind)=>{
    if(kind!=LogType.Error && kind!=LogType.Assert && kind!=LogType.Exception)return;
    System.Threading.Interlocked.Increment(ref errors);
    if(firstError=="")firstError=message;
};
living.SetRate(0);
void Finish(string result)
{
    Application.onBeforeRender-=tick;
    EditorApplication.update-=pump;
    Application.logMessageReceivedThreaded-=observe;
    Application.runInBackground=prior;
    if(living)living.ResetSettlement();
    File.WriteAllText(Path.Combine(folder,"Swaps.csv"),history.ToString());
    File.WriteAllText(Path.Combine(folder,"Results.txt"),
        $"{result}    {changes} role changes    {bodies} clothes    {shadows} visible shadows    {errors} errors\n"+firstError);
}
void Require(bool ok,string why)
{
    if(!ok)throw new System.Exception(why);
}
pump=()=>{
    if(!living||!Application.isPlaying||EditorApplication.timeSinceStartup>=deadline){Finish("FAIL timeout");return;}
    window.Repaint();EditorApplication.QueuePlayerLoopUpdate();
};
tick=()=>{
    if(last==Time.frameCount)return;
    last=Time.frameCount;
    frame++;
    try
    {
        if(frame==246)
        {
            Require(living.Game.wood==0 && living.Game.food==0 && living.Game.people.All(p=>p.bio.xp==0),"unexpected credit");
            Finish(errors==0?"PASS":"FAIL render log");
            return;
        }
        int phase=frame/4;
        if(phase>=60)return;
        int lod=phase%3;
        int offset=phase/3;
        if(frame%4==0)
        {
            cam.orthographicSize=zoom[lod];
            foreach(var p in living.Game.people)
            {
                var role=(Job)((p.Id+offset)%5);
                if(p.Role==role)continue;
                living.Select(p.Id);
                Require(living.Assign(role),"assignment");
                changes++;
            }
        }
        if(frame%4!=3)return;
        int visible=0,projection=0,instances=0;
        foreach(var p in living.Game.people)
        {
            var unit=map[p.Id];
            var actor=(Performer)unit.GetType().GetField("actor",flags).GetValue(unit);
            Require(actor.outfit.person==p.Id && actor.outfit.role==looks[(int)p.Role],"wrong costume");
            Require(actor.Detail==lod && actor.Skin.sharedMesh==actor.Rig.detail[lod] &&
                actor.Skin.enabled && actor.Skin.gameObject.activeInHierarchy,"missing live skin "+p.Id);
            var meshes=actor.root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Require(meshes.Length<=4 && meshes.Count(m=>m.name=="Work clothes" && m.gameObject.activeInHierarchy && m.enabled)==1,
                "retained meshes or duplicate clothes");
            var cast=meshes.Single(m=>m.name=="Cast shadow");
            Require(cast.sharedMesh==actor.Rig.detail[2] && cast.enabled==(lod<2),"wrong shadow");
            instances+=meshes.Length;
            visible++;
            if(cast.enabled)projection++;
        }
        bodies+=visible;shadows+=projection;
        history.AppendLine($"{phase},{offset},{lod},{visible},{projection},{instances}");
    }
    catch(System.Exception e){Finish("FAIL "+e.Message);}
};
Application.logMessageReceivedThreaded+=observe;
EditorApplication.update+=pump;
Application.onBeforeRender+=tick;
return folder;
