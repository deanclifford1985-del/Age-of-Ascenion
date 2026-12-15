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

foreach(bool blind in new[]{true,false})
foreach(int z in new[]{80,116,44})
foreach(bool east in new[]{false,true})
{
    Load(12,east,!blind);
    int start=Cell(),goal=w.StartCell(!east),sign=east?-1:1;
    int price=0,orders=0,halts=0,wet=0,dry=0;
    bool safe=true,track=true;
    var captures=new HashSet<int>();
    bool Leg(int target)
    {
        int attempts=0;
        while(Cell()!=target && ++attempts<=50)
        {
            int dx=target%w.n-Cell()%w.n,dz=target/w.n-Cell()/w.n;
            int step=blind?8:160;
            int end=Cell()+(dx!=0?Mathf.Clamp(dx,-step,step):w.n*Mathf.Clamp(dz,-step,step));
            if(!Order(end))return false;
            if(blind && Steps().Any(i=>Seen()[i].r==0))safe=false;
            orders++;
            for(int n=0;n<2500&&Steps().Count>0;n++)
            {
                int prev=Cell();Tick(.05f);
                if(Cell()==prev)continue;
                int i=Cell(), x=i%w.n, y=i/w.n;
                if(w.cost[i]==0 || Mathf.Abs(x-prev%w.n)+Mathf.Abs(y-prev/w.n)!=1)safe=false;
                if(w.tiles[i]==5){ wet++; captures.Add(y); if(y!=z)track=false; }
                if(Mathf.Abs(x-80)<=8 && Mathf.Abs(y-80)<=8)dry++;
                price+=w.cost[i];
            }
            if(Offer()!=null)halts++;
        }
        return Cell()==target;
    }
    bool reached=Leg(w.ID(start%w.n,z)) && Leg(w.ID(goal%w.n,z)) && Leg(goal);
    Require(reached && safe && track && wet>0 && (z==80?dry==17:dry==0),
        $"{(blind?"Fog":"QA ")} / {(east?"E to W":"W to E")} / z={z}: goal {reached}, wet deck steps {wet}, center steps {dry}, cost {price}, ideal {price/52f:F2}s, orders {orders}, site stops {halts}");
}
Load(12,false,false);
result.Insert(0,$"{result.Count-errors} passed, {errors} failed. Prescribed legs from start via outer lanes or center, then opposite start. Fog routes target up to eight known cells ahead.");
File.WriteAllLines("Review/M1A/Crownmere.txt",result);
return string.Join("\n",result);