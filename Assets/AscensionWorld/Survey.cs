using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
namespace Ascension {
[Serializable] public class Landmark {public string k;public int x,z;[NonSerialized] public bool used;}
[Serializable] public class Basin {
 public int seed,n,home; public bool lake; public int[] tiles,height,cost,soil; public Landmark[] sites;
 public int ID(int x,int z)=>z*n+x;
 public int At(Vector3 p)=>ID(Mathf.Clamp(Mathf.RoundToInt(p.x),0,n-1),Mathf.Clamp(Mathf.RoundToInt(p.z),0,n-1));
 public Vector3 Pos(int i)=>new Vector3(i%n,height[i]*.14f,i/n);
 public List<int> Route(int start,int goal,Color32[] knowledge){
  if(cost[goal]==0)return null;
  var queue=new SortedSet<(int,int)>();int[] best=new int[cost.Length],from=new int[cost.Length];
  Array.Fill(best,int.MaxValue);best[start]=0;queue.Add((0,start));
  int[] steps={1,-1,n,-n};
  while(queue.Count>0){
   var pair=queue.Min;queue.Remove(pair);int i=pair.Item2;
   if(i==goal){var path=new List<int>();while(i!=start){path.Add(i);i=from[i];}path.Reverse();return path;}
   foreach(int s in steps){
    int j=i+s;if(j<0||j>=cost.Length||Math.Abs(j%n-i%n)>1||cost[j]==0||(knowledge!=null&&knowledge[j].r==0))continue;
    int b=best[i]+cost[j];if(b>=best[j])continue;
    queue.Remove((best[j],j));best[j]=b;from[j]=i;queue.Add((b,j));
   }
  }return null;
 }
}
public class Survey:MonoBehaviour {
 Basin w; Camera cam; Material mat; Mesh mesh; Texture2D fog,mini; Color32[] seen,pixels;
 Vector3 focus,scout; int cell,map=1,gold,people,token; bool east,soil,all; float yaw,travel;
 string message; List<int> route=new List<int>(); Landmark pending; int relic;
 readonly List<Vector3> verts=new List<Vector3>();readonly List<Color> colors=new List<Color>();readonly List<int> indices=new List<int>();
 Color Hue(int n){var c=new Color((n>>16)/255f,((n>>8)&255)/255f,(n&255)/255f);return QualitySettings.activeColorSpace==ColorSpace.Linear?c.linear:c;}
 void Tri(Vector3 a,Vector3 b,Vector3 d,Color c){
  int i=verts.Count;verts.Add(a);verts.Add(b);verts.Add(d);colors.Add(c);colors.Add(c);colors.Add(c);indices.Add(i);indices.Add(i+1);indices.Add(i+2);
 }
 void Crown(Vector3 p,float radius,float tall,int rgb,int sides=6,float taper=.05f){
  Color c=Hue(rgb);Vector3 top=p+Vector3.up*tall;
  for(int j=0;j<sides;j++){
   float a=6.283185f*j/sides,b=6.283185f*(j+1)/sides;
   Vector3 s=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*radius,q=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b))*radius;
   Color light=c*(.76f+.21f*Mathf.Cos(a+2));light.a=0;c.a=0;
   Tri(p+s,p+q,top+s*taper,light);Tri(p+q,top+q*taper,top+s*taper,light);Tri(top,top+s*taper,top+q*taper,c);
  }
 }
 void Build(){
  verts.Clear();colors.Clear();indices.Clear();var rng=new System.Random(w.seed);
  for(int i=0;i<w.tiles.Length;i++){
   int t=w.tiles[i];var p=w.Pos(i);var col=Hue(t==4?0x418a93:t==5?0xcfad7d:w.soil[i]>72?0x8da858:w.soil[i]<35?0xc0ae6b:0xaab967);
   col*=.95f+w.height[i]*.012f;col.a=t<2?1:0;
   var a=p+new Vector3(-.5f,0,-.5f);var b=a+Vector3.right;var d=b+Vector3.forward;var e=a+Vector3.forward;
   Tri(a,b,d,col);Tri(a,d,e,col);
   Color cliff=Hue(0x817456);cliff.a=0;
   void Edge(Vector3 l,Vector3 r,int k){float h=k<0?-.5f:w.height[k]*.14f;if(h>=p.y)return;Vector3 v=Vector3.up*(p.y-h);Tri(l,r,l-v,cliff);Tri(r,r-v,l-v,cliff);}
   Edge(a,b,i<w.n?-1:i-w.n);Edge(b,d,i%w.n==160?-1:i+1);Edge(d,e,i+w.n>=w.tiles.Length?-1:i+w.n);Edge(e,a,i%w.n==0?-1:i-1);
   if(t==1){float h=.75f+(float)rng.NextDouble()*.55f;int leaf=rng.Next(10)==0?0xc59342:rng.Next(2)==0?0x426638:0x35583c;
    Crown(p,.12f,.5f,0x624a2c,4,.8f);Crown(p+Vector3.up*.25f,.64f,h,leaf);Crown(p+Vector3.up*(.25f+h*.47f),.47f,h*.91f,leaf);}
   if(t==2||t==3)Crown(p,.83f,t==2?1.1f:2.8f,t==2?0x908677:0x787b78,6,t==2?.69f:.21f);
  }
  foreach(var site in w.sites){
   Vector3 center=w.Pos(w.ID(site.x,site.z));
   void Piece(float x,float y,float z,float radius,float h,int color,int sides=6,float taper=.8f){
    Crown(center+new Vector3(x,y,z),radius,h,color,sides,taper);
   }
   switch(site.k){
    case "Ruins":case "Crypt":
     for(int j=-1;j<=1;j+=2)Piece(j*.75f,0,0,.55f,1.5f,0x827673,4,1);
     Piece(0,1.28f,0,1.22f,.39f,0xbeb199,4,1);
     if(site.k=="Crypt")Piece(0,1.65f,0,.4f,.95f,0x9247da,5,0);break;
    case "Refugees":for(int j=-1;j<=1;j+=2)Piece(j*.64f,0,0,.76f,1.44f,0xd3984f,4,0);break;
    case "Chest":Piece(0,0,0,.66f,.5f,0x814215,4,1);Piece(0,.5f,0,.69f,.23f,0xffc54a,4,.95f);break;
    case "Stone":case "Gold":for(int j=-1;j<=1;j++){Piece(j*.56f,0,0,.65f,j==0?1.6f:1,0x908b83,6,.45f);if(site.k=="Gold")Piece(j*.56f,.28f,-.39f,.34f,.77f,0xffc32e,5,.28f);}break;
    case "Berries":Piece(0,0,0,.77f,.6f,0x387338);for(int j=-1;j<=1;j++)Piece(j*.32f,.45f,0,.19f,.29f,0xd42a48);break;
    case "Deer":for(int j=-1;j<=1;j++){Piece(j*.86f,0,0,.27f,.66f,0x88491f);Piece(j*.86f+.17f,.55f,0,.18f,.42f,0xc87c33);}break;
    case "Fish":Piece(0,0,0,.68f,.3f,0x328ba8);Piece(0,.3f,0,.38f,.25f,0xa7ffff);break;
   }
  }
  mesh.Clear();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;mesh.SetVertices(verts);mesh.SetColors(colors);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();
 }
 void Start(){
  cam=new GameObject("Survey camera").AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=15;cam.farClipPlane=350;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Hue(0x172732);
  mesh=new Mesh();gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;mat=new Material(Resources.Load<Shader>("Survey"));gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
  fog=new Texture2D(161,161,TextureFormat.RGBA32,false,true);fog.wrapMode=TextureWrapMode.Clamp;mini=new Texture2D(161,161,TextureFormat.RGBA32,false);
  mat.SetTexture("_FogMap",fog);LoadMap();
 }
 void LoadMap(){
  w=JsonUtility.FromJson<Basin>(Resources.Load<TextAsset>("AOAMap"+map).text);
  cell=east?w.ID(138,160-w.home):w.ID(22,w.home);focus=scout=w.Pos(cell);yaw=travel=0;route.Clear();gold=people=token=relic=0;pending=null;all=false;
  seen=new Color32[w.tiles.Length];pixels=new Color32[seen.Length];message="Explore the valley. Approach a landmark to inspect it.";
  Build();Reveal();
 }
 void Reveal(){
  for(int i=0;i<seen.Length;i++){
   bool now=Vector3.Distance(w.Pos(i),scout)<(relic==1?18:11);
   byte value=(byte)(now?255:seen[i].r>0?139:0);
   seen[i]=new Color32(value,(byte)(2.55f*w.soil[i]),0,255);
   int t=w.tiles[i];pixels[i]=all||value>0?(t==4?new Color32(58,143,171,255):t==1?new Color32(41,79,47,255):t==0?new Color32(176,184,104,255):new Color32(129,113,99,255)):new Color32(22,33,44,255);
  }
  pixels[cell]=Color.white;mini.SetPixels32(pixels);mini.Apply();
  if(all){var data=(Color32[])seen.Clone();for(int i=0;i<data.Length;i++)data[i].r=255;fog.SetPixels32(data);}else fog.SetPixels32(seen);fog.Apply();
  pending=null;
  foreach(var s in w.sites)if(!s.used&&Vector3.Distance(scout,w.Pos(w.ID(s.x,s.z)))<2.1f){pending=s;route.Clear();message=Explain(s);break;}
 }
 string Explain(Landmark s){
  switch(s.k){
   case "Refugees":return "A family wants to join. Welcome three settlers to the future colony.";
   case "Chest":return "A brass-bound chest. Recover 50 gold or take a crypt key.";
   case "Crypt":return "A sealed guardian blocks entry. The key grants passage. Choose a relic.";
   case "Ruins":return "Abandoned hamlet. Restore its watch beacon or reclaim 35 gold.";
   case "Island":return "Crownmere. Survey the proposed castle site between two approaches.";
   case "Fish":return "Silver shoal. Potential catch 1.5× normal. Mark a fishery.";
   default:return "Survey "+s.k+" and record its location.";
  }
 }
 void Finish(string msg){route.Clear();pending.used=true;pending=null;message=msg;}
 void Update(){
  if(w==null)return;
  var k=Keyboard.current;var m=Mouse.current;float dt=Time.deltaTime;
  if(k!=null){
   if(k.fKey.wasPressedThisFrame)soil=!soil;
   if(k.spaceKey.wasPressedThisFrame)focus=scout;
   yaw+=(k.eKey.isPressed?1:k.qKey.isPressed?-1:0)*dt*75;
   focus+=Quaternion.Euler(0,yaw,0)*new Vector3((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0))*dt*cam.orthographicSize*1.8f;
  }
  focus.x=Mathf.Clamp(focus.x,0,160);focus.z=Mathf.Clamp(focus.z,0,160);
  if(m!=null)cam.orthographicSize=Mathf.Clamp(cam.orthographicSize-Mathf.Clamp(m.scroll.ReadValue().y,-1,1)*1.6f,7,65);
  mat.SetFloat("_SoilToggle",soil?1:0);
  cam.transform.rotation=Quaternion.Euler(Mathf.Lerp(54,76,cam.orthographicSize/65),yaw,0);
  cam.transform.position=focus-cam.transform.forward*154;
  if(m!=null&&m.rightButton.wasPressedThisFrame){
   Vector2 pt=m.position.ReadValue();Ray ray=cam.ScreenPointToRay(pt);
   Vector3 hit=ray.GetPoint(-ray.origin.y/ray.direction.y);
   for(int a=0;a<3;a++)hit=ray.GetPoint((w.Pos(w.At(hit)).y-ray.origin.y)/ray.direction.y);
   int target=w.At(hit);
   if(hit.x<0||hit.x>160||hit.z<0||hit.z>160||(!all&&seen[target].r==0)){message="Choose the visible frontier. Space centers the scout.";return;}
   var path=w.Route(cell,target,all?null:seen);
   if(path==null){message="No known route. Explore a nearer clearing or crossing.";return;}
   route=path;travel=0;pending=null;
   message="Route "+route.Count+" steps  /  soil "+w.soil[target]+"  /  "+(w.tiles[target]==5?"crossing":"meadow");
   if(route.Count==0)Reveal();
  }
  if(route.Count>0){
   int next=route[0];travel+=dt*(relic==2?74:52)/w.cost[next];scout=Vector3.Lerp(w.Pos(cell),w.Pos(next),travel);
   if(travel>=1){travel=0;cell=next;route.RemoveAt(0);scout=w.Pos(cell);Reveal();}
   if(Vector3.Distance(scout,focus)<cam.orthographicSize*1.3f)focus=Vector3.Lerp(focus,scout,dt*4);
  }
 }
 void OnGUI(){
  if(w==null)return;
  float scale=Mathf.Min(Screen.width/1100f,Screen.height/680f);
  GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));float width=Screen.width/scale,h=Screen.height/scale;
  var badge=new GUIStyle(GUI.skin.box){alignment=TextAnchor.MiddleCenter,fontSize=14,fontStyle=FontStyle.Bold};
  void Mark(Vector3 world,string text,Color color,float size){
   var a=cam.WorldToScreenPoint(world);if(a.z<=0)return;
   var r=new Rect(a.x/scale-size/2,h-a.y/scale-12,size,24);
   GUI.color=new Color(.05f,.09f,.14f,.89f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;badge.normal.textColor=color;GUI.Box(r,text,badge);
  }
  foreach(var s in w.sites){
   int i=w.ID(s.x,s.z);if(!all&&seen[i].r==0)continue;
   Mark(w.Pos(i)+Vector3.up*1.8f,s.k+(s.used?" +":""),s.used?Color.gray:new Color(1,.83f,.39f),91);
  }
  Mark(scout+Vector3.up*.45f,"Scout",Color.cyan,60);
  GUI.Box(new Rect(0,0,width,48),"");
  GUI.Label(new Rect(12,12,320,26),"AUTUMN FORD   /   "+map+"   •   "+(w.lake?"Crownmere":"Riverlands")+"   •   "+w.seed);
  GUI.Label(new Rect(315,12,330,26),(east?"East":"West")+"    Gold "+gold+"    Settlers +"+people+"    Keys "+token+"    "+new[]{"","Far sight","Swift step"}[relic]);
  if(GUI.Button(new Rect(width-440,8,100,31),"Next map")){map=map%12+1;LoadMap();}
  if(GUI.Button(new Rect(width-335,8,100,31),"Island #12")){map=12;LoadMap();}
  if(GUI.Button(new Rect(width-230,8,105,31),"Swap & reset")){east=!east;LoadMap();}
  if(GUI.Button(new Rect(width-120,8,110,31),all?"Restore fog":"QA reveal")){all=!all;Reveal();}
  Rect mm=new Rect(10,h-182,170,170);GUI.DrawTexture(mm,mini);
  if(Event.current.type==EventType.MouseDown&&Event.current.button==0&&mm.Contains(Event.current.mousePosition)){
   var q=Event.current.mousePosition-mm.position;focus=new Vector3(160*q.x/170,0,160*(1-q.y/170));Event.current.Use();
  }
  GUI.color=Color.cyan;GUI.DrawTexture(new Rect(mm.x+scout.x/160*170-3,mm.yMax-scout.z/160*170-3,6,6),Texture2D.whiteTexture);GUI.color=Color.white;
  GUI.Box(new Rect(190,h-110,width-200,100),"");
  GUI.Label(new Rect(205,h-103,width-220,26),message);
  GUI.Label(new Rect(205,h-39,width-220,25),"RMB move   /   WASD pan   /   Q E turn   /   Wheel zoom   /   Space center   /   F fertility "+(soil?"(green = rich)":"")+"   /   Click minimap to pan");
  if(pending==null)return;
  bool Btn(int j,string t)=>GUI.Button(new Rect(205+j*195,h-76,185,30),t);
  switch(pending.k){
   case "Chest":if(Btn(0,"Take 50 gold")){gold+=50;Finish("Treasury increased.");}else if(Btn(1,"Take key")){token++;Finish("Seek a guarded crypt.");}break;
   case "Refugees":if(Btn(0,"Welcome three")){people+=3;Finish("Three settlers pledged to join your future colony.");}break;
   case "Ruins":if(Btn(0,"Restore watch beacon")){
    Vector3 beacon=w.Pos(w.ID(pending.x,pending.z));for(int j=0;j<seen.Length;j++)if(Vector3.Distance(w.Pos(j),beacon)<19)seen[j].r=139;
    Finish("Beacon revealed the surrounding valley.");Reveal();
   }else if(Btn(1,"Recover 35 gold")){gold+=35;Finish("Salvage recovered.");}break;
   case "Crypt":
    if(token>0&&relic==0){
     if(Btn(0,"Far sight (18 tiles)")){relic=1;token--;Finish("Far sight granted.");Reveal();}
     else if(Btn(1,"Swift step (+42%)")){relic=2;token--;Finish("Swift step granted.");}
    }else GUI.Label(new Rect(205,h-74,550,30),relic!=0?"One relic per expedition.":"Find a chest and select the key. Return here to unlock.");
    break;
   default:if(Btn(0,"Record site"))Finish("Site marked in the survey.");break;
  }
 }
 void OnDestroy(){if(mesh)Destroy(mesh);if(mat)Destroy(mat);if(fog)Destroy(fog);if(mini)Destroy(mini);}
}}
