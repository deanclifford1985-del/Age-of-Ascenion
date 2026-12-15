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
Set("map",12);Set("east",false);Call("LoadMap");Call("ToggleReveal");Set("follow",false);Set("soil",false);Set("yaw",0f);cam.orthographicSize=27f;Set("focus",new Vector3(80f,.3f,80f));
string label="final";
var root="Review/M1A/";
int last=-1,i=-40;
var dt=new List<double>();
var frames=new List<double>();
var loads=new List<double>();
var info=new List<string>();
var watch=new System.Diagnostics.Stopwatch();
string Mem()=> $"Unity allocated {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576.0:F2} MiB, reserved {UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong()/1048576.0:F2} MiB, managed live {System.GC.GetTotalMemory(true)/1048576.0:F2} MiB";
string Stats(List<double> v){var a=v.OrderBy(x=>x).ToArray();return $"{a.Length} samples, mean {a.Average():F2}, median {a[a.Length/2]:F2}, p95 {a[(int)System.Math.Ceiling(a.Length*.95)-1]:F2}, max {a.Last():F2} ms";}
UnityEngine.Events.UnityAction tick=null;
tick=()=>{
 if(!s){Application.onBeforeRender-=tick;return;}
 if(Time.frameCount==last)return;last=Time.frameCount;
 i++;
 if(i==0)info.Add("1920x1080 Play mode, before: "+Mem());
 if(i>=20 && i<620)cam.orthographicSize=7+58*Mathf.PingPong((i-20)/150f,1);
 if(i>20 && i<=620)dt.Add(Time.unscaledDeltaTime*1000);
 if(i>=640&&i<840&&(i-640)%20==0){
   Set("map",1+(i-640)/20);
   watch.Restart();Call("LoadMap");watch.Stop();loads.Add(watch.Elapsed.TotalMilliseconds);
 }
 if(i>=641&&i<841&&(i-641)%20==0)frames.Add(Time.unscaledDeltaTime*1000);
 if(i==875){
  Application.onBeforeRender-=tick;
  info.Add("After maps 1..10: "+Mem());info.Add("Zoom sweep: "+Stats(dt));info.Add("LoadMap: "+Stats(loads));info.Add("Reset frames: "+Stats(frames));
  info.Add("Load ms: "+string.Join(", ",loads.Select(x=>x.ToString("F2"))));info.Add("Frame ms: "+string.Join(", ",frames.Select(x=>x.ToString("F2"))));
  File.WriteAllLines(root+label+".txt",info);
 }
};
Application.onBeforeRender+=tick;return "measuring";