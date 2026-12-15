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
var audit=File.ReadAllLines("Review/M1A/Tests/Audit12.csv");
var report=new List<string>{"Map,Seed,ConnectedPct,CenterCost,WestToEastCost,Sites,CrossingTiles,SHA256,Failures"};
var names=new[]{"Berries","Gold","Refugees","Chest","Ruins","Fish","Crypt"};
for(int id=1;id<=12;id++)
{
  var issues=new List<string>();
  void Check(bool ok,string reason){if(!ok)issues.Add(reason);}
  string[] row=audit[id].Split(',');
  int A(int col)=>int.Parse(row[col]);
  Set("map",id);Set("east",false);Call("LoadMap");
  var b=(Basin)Get("w");
  int n=b.n,len=n*n,mid=b.ID(80,80),left=b.StartCell(false),right=b.StartCell(true);
  int[] Dist(int from)
  {
    var d=Enumerable.Repeat(int.MaxValue,len).ToArray();
    var q=new SortedSet<(int,int)>();
    q.Add((0,from)); d[from]=0;
    var offsets=new[]{-1,1,n,-n};
    while(q.Count>0)
    {
      var t=q.Min; q.Remove(t);
      int i=t.Item2;
      foreach(int step in offsets)
      {
        int j=i+step;
        if(j<0||j>=len||b.cost[j]==0||System.Math.Abs(i%n-j%n)>1)continue;
        int v=d[i]+b.cost[j];if(v>=d[j])continue;
        q.Remove((d[j],j)); d[j]=v; q.Add((v,j));
      }
    }
    return d;
  }
  var d=Dist(left);var east=Dist(right);
  var range=Enumerable.Range(0,len);
  double pct=100.0*d.Count(v=>v<int.MaxValue)/b.cost.Count(v=>v>0);
  Check(b.seed==A(0) && b.lake==(id==12),"catalog");
  Check(pct>93,"connectivity");
  Check(b.tiles.SequenceEqual(b.tiles.Reverse()) && b.height.SequenceEqual(b.height.Reverse()) &&
    b.cost.SequenceEqual(b.cost.Reverse()) && b.soil.SequenceEqual(b.soil.Reverse()) && d.SequenceEqual(east.Reverse()),"rotation");
  Check(b.sites.All(a=>b.sites.Any(o=>o.k==a.k&&o.x==160-a.x&&o.z==160-a.z)),"paired sites");
  Check(b.sites.All(a=>d[b.Site(a)]<int.MaxValue && east[b.Site(a)]<int.MaxValue),"site access");
  Check(b.tiles.Count(t=>t==1)==A(3)&&b.tiles.Count(t=>t==2)==A(4)&&b.tiles.Count(t=>t==3)==A(5),"terrain counts");
  Check(range.Where(i=>b.tiles[i]==5).All(i=>b.elevation[i]>0),"deck coverage");
  Check(d[mid]==A(6),"center cost");
  for(int j=0;j<names.Length;j++)
    Check(b.sites.Where(a=>a.k==names[j]).Min(a=>d[b.Site(a)])==A(j+7),names[j]+" cost");
  Check(b.sites.Any(a=>a.k=="Stone" && d[b.Site(a)]<=240) && A(7)<=175 && A(8)<=300,"starter resources");
  Check(range.Any(i=>d[i]<450&&b.soil[i]>=70),"soil");
  Check(range.Any(i=>d[i]<200&&new[]{1,-1,n,-n}.Any(o=>i+o>=0&&i+o<len&&System.Math.Abs(i%n-(i+o)%n)<=1&&b.tiles[i+o]==1)),"forest");
  foreach(int z in new[]{80,80-A(2),80+A(2)})
    Check(Enumerable.Range(0,n).All(x=>b.cost[b.ID(x,z)]>0 && b.cost[b.ID(x,z-1)]>0 && b.cost[b.ID(x,z+1)]>0),"passage "+z);
  foreach(int start in new[]{left,right})
  foreach(int goal in b.sites.Select(a=>b.Site(a)).Concat(new[]{mid,len-1-start}))
  {
    var path=b.Route(start,goal,null);
    Check(path!=null && path.Sum(i=>b.cost[i])==(start==left?d:east)[goal],"A* vs Dijkstra");
  }
  if(id==12)
  {
    var center=range.Where(i=>Mathf.Abs(i%n-80)<=8&&Mathf.Abs(i/n-80)<=8);
    Check(center.All(i=>b.tiles[i]==0&&b.cost[i]>0),"dry 17x17");
  }
  string hash=System.BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(File.ReadAllBytes("Assets/AscensionWorld/Resources/AOAMap"+id+".json"))).Replace("-","");
  report.Add($"{id},{b.seed},{pct:F3},{d[mid]},{d[right]},{b.sites.Length},{b.tiles.Count(t=>t==5)},{hash},{(issues.Count==0?"PASS":string.Join(" | ",issues))}");
}
File.WriteAllLines("Review/M1A/Catalog.csv",report);
return string.Join("\n",report);
