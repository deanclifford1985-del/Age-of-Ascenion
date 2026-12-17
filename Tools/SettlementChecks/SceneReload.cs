// Run twice on a fresh, disposable Play session in either M1A Exploration
// or Unit Showcase. Leave Play running and allow the domain reload to finish.
using UnityEngine;
using UnityEditor;
using Ascension;
using Ascension.Workshop;
using System.IO;
using System.Linq;
using System.Reflection;

var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
bool stage=scene.path=="Assets/Scenes/Unit Showcase.unity";
if(!Application.isPlaying||(!stage&&scene.path!="Assets/Scenes/M1A Exploration.unity"))
    return "Use a fresh exploration or showcase scene";
var key="Ascension.SceneReload."+scene.name;
var flags=BindingFlags.Instance|BindingFlags.NonPublic;
var folder=SessionState.GetString(key,"");
var s=Object.FindAnyObjectByType<Survey>();
var show=Object.FindAnyObjectByType<UnitShowcase>();
object Get(string field)=>typeof(Survey).GetField(field,flags).GetValue(s);
void Set(string field,object x)=>typeof(Survey).GetField(field,flags).SetValue(s,x);
object Call(string name,params object[] args)=>typeof(Survey).GetMethod(name,flags).Invoke(s,args);
void Check(bool pass,string message)
{
    if(!pass)throw new System.Exception(message);
    File.AppendAllText(Path.Combine(folder,"Results.txt"),"PASS "+message+"\n");
}
var domain=System.AppDomain.CurrentDomain;
if(string.IsNullOrEmpty(folder))
{
    folder=Path.GetFullPath("Builds/Production/PlayReload/"+(stage?"Gallery-":"Survey-")+
        System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff"));
    Directory.CreateDirectory(folder);
    if(stage)
    {
        Check(show&&show.actors.Count==144,"Showcase opened with all 144 variants");
        int index=System.Array.IndexOf(show.roles,"Grove/Ancient Treewalker");
        show.FrameGroup(index);
        show.preview=(int)ActionPose.Walk;
        show.forceLod=1;
        show.labels=false;
        show.Angle=141;
        show.Sample(2);
        Check(index>=0&&show.Visible==4,"Focused on the four Ancient Treewalkers");
    }
    else
    {
        if((int)Get("map")!=1)return "Use a fresh survey scene";
        Set("map",12);Set("east",true);Call("LoadMap");
        var map=(Basin)Get("w");
        // Seed two QA encounters. Verify the offer still aliases the map entry.
        var chest=map.sites.First(x=>x.k=="Chest");
        var refugees=map.sites.First(x=>x.k=="Refugees");
        Set("pending",chest);Call("Choose",0);
        Set("pending",refugees);
        Check(chest.used&&(int)Get("gold")==50,"Recorded a chest and left an offer pending");
        File.WriteAllBytes(Path.Combine(folder,"fog.bin"),((Color32[])Get("seen")).Select(x=>x.r).ToArray());
    }
    domain.SetData(key,"pending");
    SessionState.SetString(key,folder);
    EditorApplication.delayCall+=()=>EditorUtility.RequestScriptReload();
    return "Reload requested "+folder;
}
Check(domain.GetData(key)==null,"Completed a script reload");
if(stage)
{
    Check(show.actors.Count==144&&show.Visible==4&&show.roles[show.Group]=="Grove/Ancient Treewalker",
        "Recovered all variants and kept the focused role");
    Check(show.GetComponentsInChildren<Camera>(true).Length==1&&show.Angle==141&&
          show.preview==(int)ActionPose.Walk&&!show.labels,"Single camera, angle, action and label settings");
    var four=show.actors.Skip(show.Group*4).Take(4).ToList();
    Check(four.All(x=>x.Detail==1&&x.Skin.sharedMesh&&x.Skin.sharedMaterial)&&
          four.Select(x=>x.outfit.rank).SequenceEqual(new[]{1,2,3,4}),"Retained all four skinned ranks at middle detail");
    show.FrameGroup(-1);show.forceLod=-1;show.Sample(5);
    Check(show.Visible==144,"All ranks visible on return");
}
else
{
    var map=(Basin)Get("w");
    var chest=map.sites.First(x=>x.k=="Chest");
    var refugees=map.sites.First(x=>x.k=="Refugees");
    Check(map.seed==12&&(bool)Get("east")&&(int)Get("cell")==map.StartCell(true),"Same Crownmere bank and position");
    Check(map.elevation!=null&&map.elevation.Length==map.n*map.n&&s.GetComponentsInChildren<Camera>(true).Length==1,
          "Restored elevation and retained a single camera");
    Check(((Color32[])Get("seen")).Select(x=>x.r).SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"fog.bin"))),
          "Exact exploration mask retained");
    Check(chest.used&&(int)Get("gold")==50&&object.ReferenceEquals(Get("pending"),refugees),
          "Used site and pending offer still attached to their map entries");
    Call("Choose",0);Call("Choose",0);
    Check(refugees.used&&(int)Get("people")==3&&(int)Get("gold")==50,"One settlement response and no duplicate reward");
    Call("LoadMap");
    Check((int)Get("people")==0&&(int)Get("gold")==0,"Original map restart still works");
}
SessionState.EraseString(key);
File.AppendAllText(Path.Combine(folder,"Results.txt"),"COMPLETE\n");
return folder;
