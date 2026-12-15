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
var output=new List<string>();
var keyboard=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
var mouse=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Mouse>();
void KeyPress(params UnityEngine.InputSystem.Key[] keys) => UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(keys));
void Pointer(Vector2 pos,bool right,float scroll=0)=>UnityEngine.InputSystem.InputSystem.QueueStateEvent(mouse,new UnityEngine.InputSystem.LowLevel.MouseState{position=pos,scroll=new Vector2(0,scroll),buttons=(ushort)(right?2:0)});
int frame=-1,t=0;
Set("map",12);Set("east",false);Call("LoadMap");w=(Basin)Get("w");
Vector3 start=(Vector3)Get("focus"),last=start;
float angle=0;
Vector2 point=Vector2.zero;
void Verify(bool ok,string name)=>output.Add((ok?"PASS  ":"FAIL  ")+name);
UnityEngine.Events.UnityAction update=null;
update=()=>{
  if(frame==Time.frameCount)return;
  frame=Time.frameCount;
  t++;
  var focus=(Vector3)Get("focus");
  var yaw=(float)Get("yaw");
  switch(t)
  {
    case 4:KeyPress(UnityEngine.InputSystem.Key.W,UnityEngine.InputSystem.Key.F);break;
    case 16:Verify(focus.z>start.z && (bool)Get("soil"),"W pan and F fertility");last=focus;KeyPress(UnityEngine.InputSystem.Key.S);break;
    case 28:Verify(focus.z<last.z,"S pan");last=focus;KeyPress(UnityEngine.InputSystem.Key.D);break;
    case 40:Verify(focus.x>last.x,"D pan");last=focus;KeyPress(UnityEngine.InputSystem.Key.A);break;
    case 54:Verify(focus.x<last.x,"A pan");KeyPress(UnityEngine.InputSystem.Key.Q);break;
    case 66:Verify(yaw<0,"Q rotation");angle=yaw;KeyPress(UnityEngine.InputSystem.Key.E);break;
    case 78:Verify(yaw>angle,"E rotation"); KeyPress(UnityEngine.InputSystem.Key.Space,UnityEngine.InputSystem.Key.F);Pointer(new Vector2(960,540),false,120);break;
    case 84:Verify(Vector3.Distance(focus,start)<.01f && (bool)Get("follow") && !(bool)Get("soil"),"Space recenter and F off");
        Verify(cam.orthographicSize<10,"Wheel in");
        KeyPress();Pointer(new Vector2(960,540),false,-120);break;
    case 90:Verify(cam.orthographicSize>9.99f,"Wheel out");
        point=cam.WorldToScreenPoint(w.Pos(w.ID(29,81)));
        Pointer(point,true);break;
    case 96:Verify(((List<int>)Get("route")).Count>0,"Right-click issued visible route");
        Pointer(point,false);break;
  }
  if(t>100&&(((List<int>)Get("route")).Count==0)||t>1400)
  {
    Application.onBeforeRender-=update;
    UnityEngine.InputSystem.InputSystem.RemoveDevice(keyboard);
    UnityEngine.InputSystem.InputSystem.RemoveDevice(mouse);
    Verify((int)Get("cell")==w.ID(29,81),"Right-click arrival at (29, 81)");
    File.WriteAllLines("Review/M1A/Controls.txt",output);
  }
};
Application.onBeforeRender+=update;return "Queued";