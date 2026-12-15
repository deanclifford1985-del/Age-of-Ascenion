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
var game=UnityEditor.EditorWindow.GetWindow(typeof(UnityEditor.EditorWindow).Assembly.GetType("UnityEditor.GameView"));
void ClickUI(float x,float y)
{
    var size=(Vector2)game.GetType().GetProperty("zoomAreaScale",flags).GetValue(game);
    var pos=new Vector2(game.position.width*.5f,game.position.height*.5f+34.5f)+new Vector2(x-720,y-405)*(Screen.height/810f)*size.x;
    foreach(var type in new[]{EventType.MouseDown,EventType.MouseUp})
        game.SendEvent(new Event{type=type,button=0,mousePosition=pos,clickCount=1});
}

var report=new List<string>();
void Check(bool ok,string name)=>report.Add((ok?"PASS  ":"FAIL  ")+name);
Set("east",false);Set("map",12);Call("LoadMap");
var known=((Color32[])Get("seen")).ToArray();
int i=0,lastFrame=-1;
UnityEngine.Events.UnityAction step=null;
step=()=>{
    if(lastFrame==Time.frameCount)return;
    lastFrame=Time.frameCount;
    i++;
    switch(i)
    {
        case 10:ClickUI(117.5f,692.5f);break;
        case 30:Check(!(bool)Get("follow") && Vector3.Distance((Vector3)Get("focus"),new Vector3(80,0,80))<3 && known.SequenceEqual((Color32[])Get("seen")),"Minimap center pans without revealing");ClickUI(1359,38);break;
        case 50:Check((bool)Get("all"),"QA reveal");Call("MoveTo",w.ID(80,80));break;
        case 65:Check(((List<int>)Get("route")).Count>0,"Route in motion");ClickUI(908,38);break;
        case 85:Check((int)Get("map")==1 && !(bool)Get("all") && ((List<int>)Get("route")).Count==0,"Next map cancels movement and reveal");ClickUI(1018,38);break;
        case 105:Check((int)Get("map")==12 && ((Basin)Get("w")).lake,"Island #12");ClickUI(1234,38);break;
        case 125:Check((bool)Get("east") && (int)Get("cell")==w.StartCell(true),"Swap & reset");ClickUI(1350,38);break;
        case 145:ClickUI(1115,38);break;
        case 165:Check(!(bool)Get("all") && (bool)Get("east") && (int)Get("map")==12,"Restart preserves side and clears QA");
            Application.onBeforeRender-=step;
            File.WriteAllLines("Review/M1A/HUD.txt",report);
            break;
    }
};
Application.onBeforeRender+=step;return "Running";
