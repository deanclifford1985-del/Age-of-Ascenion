using UnityEditor;
using UnityEngine;
using Ascension;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
var s=Object.FindAnyObjectByType<Survey>();
var flags=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance;
object Get(string key)=>typeof(Survey).GetField(key,flags).GetValue(s);
void Set(string key,object val)=>typeof(Survey).GetField(key,flags).SetValue(s,val);
object Call(string key,params object[] a)=>typeof(Survey).GetMethod(key,flags).Invoke(s,a);
var cam=(Camera)Get("cam");
var w=(Basin)Get("w");

if(!s || Screen.width!=1920 || Screen.height!=1080)return $"Check Game view {Screen.width}x{Screen.height}";
if((int)Get("map")!=12 || (bool)Get("east") || (bool)Get("all") ||
   (int)Get("cell")!=w.StartCell(false) || (int)Get("cell")!=w.ID(22,81) ||
   Mathf.Abs(cam.orthographicSize-10)>.01f)
    return "Run Crownmere.cs first. Captures require the west start on map 12 under fog at size 10.";
Application.runInBackground=true;
var game=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
game.Focus();
double end=EditorApplication.timeSinceStartup+50;
EditorApplication.CallbackFunction tick=null;
tick=()=>{
 if(!EditorApplication.isPlaying || EditorApplication.timeSinceStartup>end){EditorApplication.update-=tick;return;}
 EditorApplication.QueuePlayerLoopUpdate();
 game.Repaint();
};
EditorApplication.update+=tick;
var folder="docs/images/"+(File.ReadAllText("Assets/AscensionWorld/Resources/Survey.shader").Contains("_Crownmere")?"royal":"before");
Directory.CreateDirectory(folder);
File.Copy("Review/M1A/Crownmere.txt",folder+"/routes.txt",true);
var names=new[]{"west","bridge","island","overview","herald","keep"};
var report=new List<string>{SystemInfo.graphicsDeviceName+" / "+SystemInfo.processorType+" / "+Screen.width+"x"+Screen.height};
int frame=-1,stage=0,last=-1;
var samples=new List<float>();
UnityEngine.Events.UnityAction step=null;
step=()=>{
 if(!s){Application.onBeforeRender-=step;return;}
 if(last==Time.frameCount)return;
 last=Time.frameCount;
 frame++;
 if(frame==0){
   Set("follow",false);
   if(stage==1){
     Call("ToggleReveal");
     int target=w.ID(64,80);
     for(int i=0;i<10 && (int)Get("cell")!=target;i++){
        Call("MoveTo",target);
        for(int j=0;j<1500 && ((List<int>)Get("route")).Count>0;j++)Call("Advance",.05f);
     }
     Set("follow",false);
     Set("focus",new Vector3(69,0,80));
   }
   if(stage==2)Set("focus",new Vector3(80,0,80));
   if(stage==3)cam.orthographicSize=103;
   if(stage==4){cam.orthographicSize=5; Set("focus",new Vector3(64,1,80)); Set("yaw",-53f);}
   if(stage==5){Set("focus",new Vector3(80,2,80)); Set("yaw",22f);}
   Call("CameraPose");
 }
 if(frame>45 && frame<=165)samples.Add(Time.unscaledDeltaTime*1000);
 if(frame==166){
   samples.Sort();
   report.Add($"{names[stage]} focus {Get("focus")} camera {cam.transform.position} size {cam.orthographicSize} scout {Get("scout")} mean {samples.Average():F2} median {samples[60]:F2} p95 {samples[113]:F2} ms");
   samples.Clear();
   ScreenCapture.CaptureScreenshot(folder+"/"+names[stage]+".png");
 }
 if(frame==181){
   frame=-1;
   if(++stage==names.Length){
     Application.onBeforeRender-=step;
     File.WriteAllLines(folder+"/frames.txt",report);
   }
 }
};
Application.onBeforeRender+=step;
return folder;

