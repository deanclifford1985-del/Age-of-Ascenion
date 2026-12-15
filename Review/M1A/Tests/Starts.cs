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
var rows=new List<string>();
foreach(int id in new[]{1,4,12})foreach(bool east in new[]{false,true})
{
 Set("map",id); Set("east",east); Call("LoadMap");w=(Basin)Get("w");
 int from=w.StartCell(east);
 var visible=Enumerable.Range(0,w.tiles.Length).Where(i=>((Color32[])Get("seen"))[i].r>0);
 var sites=w.sites.Where(a=>visible.Contains(w.Site(a))).Select(a=>a.k);
 var reach=w.Route(from,w.ID(80,80),null);
 rows.Add($"Map {id} {(east?"east":"west")}, start {from%161}/{from/161}, sight {visible.Count()}, open {visible.Count(i=>w.cost[i]!=0)}, rich walkable meadow {visible.Count(i=>w.tiles[i]==0&&w.soil[i]>=70)}, known sites {string.Join("+",sites)}, cost to center {reach.Sum(i=>w.cost[i])}");
}
var island=Enumerable.Range(0,w.tiles.Length).Where(i=>Mathf.Pow(i%161-80,2)+Mathf.Pow(i/161-80,2)<=169 && w.tiles[i]==0);
rows.Add($"Crownmere meadows within radius 13: {island.Count()} tiles, {island.Count(i=>w.soil[i]>=70)} rich, range {island.Min(i=>w.soil[i])} to {island.Max(i=>w.soil[i])}. Core 17x17: {island.Count(i=>w.soil[i]>=70&&Mathf.Abs(i%161-80)<=8&&Mathf.Abs(i/161-80)<=8)} rich tiles, exact center {w.soil[w.ID(80,80)]}.");
File.WriteAllLines("Review/M1A/Starts.txt",rows);
return string.Join("\n",rows);