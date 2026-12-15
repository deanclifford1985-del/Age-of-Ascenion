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
var result=new List<string>();
int errors=0;
void Require(bool good,string label)
{
    if(!good)errors++;
    result.Add((good?"PASS  ":"FAIL  ")+label);
}
int Cell()=>(int)Get("cell");
int Value(string n)=>(int)Get(n);
Landmark Offer()=>Get("pending") as Landmark;
List<int> Steps()=>(List<int>)Get("route");
Color32[] Seen()=>(Color32[])Get("seen");
void Load(int id,bool east=false,bool qa=true)
{
    Set("map",id);Set("east",east); Call("LoadMap");w=(Basin)Get("w");
    if(qa)Call("ToggleReveal");
}
bool Order(int target)=>(bool)Call("MoveTo",target);
void Tick(float seconds)=>Call("Advance",seconds);
void Claim(int option=0)=>Call("Choose",option);
Landmark Find(string kind,bool far=false)=>w.sites.First(a=>a.k==kind && (a.x>80)==far);
bool Go(int target,Landmark stop=null)
{
    for(int attempt=0;attempt<30;attempt++)
    {
        if(!Order(target)) return false;
        for(int n=0;n<4000&&Steps().Count!=0;n++) Tick(.05f);
        if(stop!=null&&Offer()==stop) return Steps().Count==0;
        if(Cell()==target)return stop==null;
    }
    return false;
}
bool Visit(Landmark a)=>Go(w.Site(a),a);

foreach(int id in new[]{1,4,12})
foreach(bool side in new[]{false,true})
{
    Load(id,side,false);
    int from=w.StartCell(side);
    var hidden=Find("Crypt",side);
    var before=Seen().Select(c=>c.r).ToArray();
    var chart=((Color32[])Get("pixels")).ToArray();
    Call("PanChart",new Vector2(.47f,.6f));
    Call("CameraPose");
    Set("soil",true); Call("CameraPose");
    Require(Cell()==from && !(bool)Get("follow") && (Vector3.Distance((Vector3)Get("focus"),new Vector3(75.2f,0,64))<.01f) &&
        before.SequenceEqual(Seen().Select(v=>v.r)) && chart.SequenceEqual((Color32[])Get("pixels")) &&
        chart[w.Site(hidden)].Equals(new Color32(18,32,46,255)) && !Order(w.Site(hidden)) && Steps().Count==0 &&
        ((Material)Get("mat")).GetFloat("_SoilToggle")==1,
        $"Map {id} {(side?"east":"west")}: minimap pan, fertility, hidden target denial and no new knowledge");
    int blocked=Enumerable.Range(0,w.cost.Length).FirstOrDefault(i=>Seen()[i].r>0&&w.cost[i]==0);
    Require(!Order(blocked),"Blocked terrain refused");
    int sign=side?-1:1;
    int end=from+sign*8*w.n;
    bool walked=Order(end) && Steps().All(i=>Seen()[i].r>0);
    Tick(4);
    Require(walked && Cell()==end && Seen().Any(i=>i.r==139),"Visible movement and dimmed memory");
    Call("ToggleReveal");
    int far=w.StartCell(!side);
    Require(Order(far) && Steps().Any(i=>Seen()[i].r==0),"QA allows distant paths");
    Call("ToggleReveal");
    Require(Steps().Count==0 && !Order(far) && Seen()[far].r==0,"Restore fog drops hidden route");
    Call("ToggleReveal");
    Order(far); Tick(.10f);
    Load(id,!side,false);
    Require(Cell()==w.StartCell(!side) && Steps().Count==0 && (float)Get("travel")==0 &&
        !(bool)Get("all")&&!(bool)Get("soil")&&Offer()==null && Value("gold")+Value("token")+Value("people")+Value("relic")==0,
        "Swap and reset while moving");
}
Load(1);
Order(w.StartCell(true)); Tick(.11f);
Load(12,false,false);
Require(w.lake && Cell()==w.StartCell(false)&& Steps().Count==0 && (float)Get("travel")==0 && Get("pending")==null,"Changed 1 to 12 mid-step");
Load(4);
var family=Find("Refugees"); var home=w.StartCell(false);
Require(Visit(family)&&Steps().Count==0,"Refugees halt travel");
Require(Go(home) && !family.used && Visit(family),"Leave without accepting and return");
Claim();Claim();
Require(Value("people")==3 && family.used && Go(home) && Go(w.Site(family)) && Offer()==null && Value("people")==3,"Welcome three once, leave, revisit");
var ruins=Find("Ruins");
Require(Visit(ruins),"Ruins reached");
int unseen=Seen().Count(c=>c.r==0);
Claim();Claim(1);
Require(Seen().Count(c=>c.r==0)<unseen && Value("gold")==0 && ruins.used,"Beacon extends known terrain once and precludes salvage");
var fish=Find("Fish");
Require(Visit(fish) && ((string)Get("message")).Contains("1.5"),"Inspect silver shoal with 1.5x potential");
Claim();
Require(fish.used,"Record shoal");
var crypt=Find("Crypt");
Require(Visit(crypt),"Locked crypt reached");Claim();
Require(!crypt.used && Value("relic")==0 && Offer()==crypt,"Crypt denies claim without a key");
var chest=Find("Chest");
Require(Visit(chest),"Leave locked crypt, reach chest");Claim(1);Claim(0);
Require(chest.used && Value("token")==1 && Value("gold")==0 && Visit(crypt),"Take key, refuse second reward, return to crypt");
Claim(0);Claim(1);
Require(Value("token")==0 && Value("relic")==1 && crypt.used && Seen().Count(c=>c.r==255)>900,"Far sight expands visibility and consumes a key");
Require(Visit(Find("Chest",true)),"Second chest reached");Claim(1);
Require(Visit(Find("Crypt",true)),"Second crypt reached");Claim(1);
Require(Value("token")==1 && Value("relic")==1 && !Find("Crypt",true).used,"One relic cap");
Load(12);
Require(Value("relic")==0 && Value("token")==0 && Value("people")==0,"Relics and party reset");
chest=Find("Chest");ruins=Find("Ruins");
Require(Visit(chest),"Chest for gold");Claim(0);
Require(Go(w.StartCell(false)) && Go(w.Site(chest)) && Offer()==null,"Leave and revisit gold chest");Claim(1);
Require(Value("gold")==50 && Value("token")==0 && chest.used,"Gold permanently excludes key for that chest");
Require(Visit(ruins),"Ruins for salvage");Claim(1);Claim();
Require(Value("gold")==85 && ruins.used,"Salvage grants exactly 35");
Load(12);
Require(Visit(Find("Chest")),"Fresh run for second relic type");Claim(1);
Require(Visit(Find("Crypt")),"Return with key");Claim(1);
Require(Value("relic")==2 && Value("token")==0 && (int)typeof(Survey).GetProperty("Speed",flags).GetValue(s)==74,"Swift step speed 74 vs 52");
var isolated=new Color32[w.cost.Length];isolated[w.ID(80,80)].r=255;isolated[w.ID(82,80)].r=255;
Require(w.Route(w.ID(80,80),w.ID(82,80),isolated)==null,"No path between visible endpoints through hidden tiles");
Load(12,false,false);
result.Insert(0,$"{result.Count-errors} passed, {errors} failed. Play mode controller calls at 0.05s steps for site walks.");
File.WriteAllLines("Review/M1A/Exploration.txt",result);
return string.Join("\n",result);