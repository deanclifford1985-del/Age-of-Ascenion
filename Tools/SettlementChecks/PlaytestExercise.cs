#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// Compile in a disposable Windows test copy alongside HudResolution.cs and HudExercise.cs.
// The test instance uses isolated UIReview preferences and a temporary save.
// All navigation uses Input System devices and the visible button hit boxes.
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using Ascension.Settlers;
using Ascension.Workshop;
using static Ascension.Workshop.RenderTrial;

namespace Ascension
{
    public partial class Survey
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ExerciseSettlement()
        {
            if(!ShowcasePlayer.Option("-checkCorrections"))return;
            var camp=UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            var view=camp.GetComponent<Survey>();
            view.preferencePrefix="UIReview.Corrections.HUD.";
            view.scalePercent=0;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=60;
            view.StartCoroutine(Guard(FlattenUi(view.CheckCorrections()),true));
        }

        IEnumerator CheckCorrections()
        {
            yield return null;
            using var audit=new RenderTrial("Corrections");
            var end=new WaitForEndOfFrame();
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            var mouse=InputSystem.AddDevice<Mouse>("Test mouse");
            var keyboard=InputSystem.AddDevice<Keyboard>("Test keyboard");
            InputSystem.EnableDevice(mouse);
            InputSystem.EnableDevice(keyboard);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(1,1)});
            AssertTrial(ScaleKey.StartsWith("UIReview.") && FacesKey.StartsWith("UIReview."),"isolated settings only");
            living.testSlot=Path.Combine(audit.folder,"Session.json");
            living.Begin(w);
            living.SetRate(0);
            string report=Path.Combine(audit.folder,"Results.txt");
            int checks=0;
            void Check(bool ok,string message)
            {
                File.AppendAllText(report,(ok?"PASS   ":"FAIL   ")+message+"\n");
                AssertTrial(ok,message);
                checks++;
            }
            void Capture(string name)
            {
                var pic=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(audit.folder,name+".png"),pic.EncodeToPNG());
                var labels=GetComponentsInChildren<Text>().Where(t=>t.text.EndsWith("…")).Select(t=>t.text).ToArray();
                File.AppendAllText(Path.Combine(audit.folder,"Views.txt"),name+"  "+hud.Minimum+" px  |  "+string.Join("  /  ",labels)+"\n");
                AssertTrial(hud.Minimum>=14,"font floor at "+name);
                AssertTrial(pic.width==Screen.width && pic.height==Screen.height,"native size");
                if(name=="Newcomer")
                {
                    var box=hud.Find("Experience").rect;
                    var square=hud.Pixels(new Rect(box.center.x-58,box.y,116,116));
                    float r=Mathf.Min(square.width,square.height)*.5f-Mathf.Max(1.5f,2.5f*hud.U);
                    int xp=living.Selected.bio.LevelXp;
                    int mismatch=0;
                    for(int j=0;j<100;j++)
                    {
                        float angle=(j+.5f)*Mathf.PI/50;
                        var dot=square.center+new Vector2(Mathf.Sin(angle),-Mathf.Cos(angle))*r;
                        var px=pic.GetPixel((int)dot.x,pic.height-1-(int)dot.y);
                        bool yellow=px.r>.68f && px.g>.56f && px.b<.46f;
                        if(yellow!=(j*Career.XpPerLevel<xp*100))mismatch++;
                    }
                    Check(xp>=30 && mismatch<=3,"Clockwise ring sampled in screenshot at "+xp+" of "+Career.XpPerLevel+" XP, "+mismatch+" differing pixels of 100");
                }
                Destroy(pic);
            }
            IEnumerator DrawFrame(int n=2)
            {
                while(n-->0)yield return end;
            }
            IEnumerator KeyTap(Key key)
            {
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
                yield return end;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return DrawFrame();
            }
            Vector2 At(string id)
            {
                var hit=hud.Find(id);
                AssertTrial(hit.key==id,"No active control "+id+" on "+sheet+" with "+string.Join(",",hud.controls.Select(t=>t.key)));
                Vector2 point=hit.rect.center*hud.U;
                AssertTrial(hud.At(point)==id,"Hit test "+id);
                return point;
            }
            IEnumerator TapAt(Vector2 point,MouseButton button=MouseButton.Left,Vector2? release=null)
            {
                MouseState State(Vector2 at)=>new MouseState{position=new Vector2(at.x,Screen.height-at.y)};
                InputSystem.QueueStateEvent(mouse,State(point).WithButton(button,true));
                yield return end;
                InputSystem.QueueStateEvent(mouse,State(release??point));
                yield return DrawFrame();
                InputSystem.QueueStateEvent(mouse,State(new Vector2(3,3)));
                yield return end;
            }
            IEnumerator Tap(string id)=>TapAt(At(id));
            void AdvanceTo(Func<bool> done,int limit=2000,bool resolve=true)
            {
                living.SetRate(1);
                for(int j=0;j<limit && !done();j++)
                {
                    living.Advance(Settlement.Step);
                    if(resolve)Answer();
                }
                living.SetRate(0);
                if(!done())
                {
                    File.WriteAllText(Path.Combine(audit.folder,"Timeout.json"),Village.DiskSnapshot());
                    File.AppendAllLines(report,Village.people.Select(p=>p.Name+" "+p.Role+" "+Village.Action(p)+" at "+Village.Tile(p.cell)+" going to "+p.destination+" loaded "+p.load+" drilling "+p.drillTicks));
                    AssertTrial(false,"timeout at tick "+Village.ticks+" for "+living.Selected?.Name+" "+living.Selected?.work);
                }
            }
            void NonOverlapping()
            {
                for(int i=0;i<hud.controls.Count;i++)
                {
                    var a=hud.controls[i];
                    Rect rect=hud.Pixels(a.rect);
                    AssertTrial(rect.xMin>=0 && rect.xMax<=Screen.width && rect.yMin>=0 && rect.yMax<=Screen.height,"off screen "+a.key);
                    for(int j=0;j<i;j++)AssertTrial(!rect.Overlaps(hud.Pixels(hud.controls[j].rect)),"overlap "+a.key+" and "+hud.controls[j].key);
                }
                if(!Modal)for(int i=0;i<hud.panels.Count;i++)for(int j=0;j<i;j++)
                    AssertTrial(!hud.Pixels(hud.panels[i].rect).Overlaps(hud.Pixels(hud.panels[j].rect)),"overlapping panels "+hud.panels[i].key+" / "+hud.panels[j].key);
            }
            yield return HudResolution.Apply(1280,720);
            if(ShowcasePlayer.Option("-probeWide"))yield return HudResolution.Apply(3440,1440);
            else if(!ShowcasePlayer.Option("-probeSmall"))yield return HudResolution.Apply(1920,1080);
            scalePercent=90;
            originalFaces=false;
            yield return DrawFrame();
            int d=Village.east?-1:1;
            int Site(int x,int z)=>Village.east?w.ID(160-x,160-z):w.ID(x,z);
            Vector2 World(int cell)=>ToUI(w.Pos(cell))*Scale;
            Vector2 MapAt(int cell)=>(hudMap.position+new Vector2(Village.X(cell),160-Village.Z(cell))*(hudMap.width/160))*hud.U;
            void Clean()
            {
                living.Begin(w);
                living.SetRate(0);
                living.Notice("");
                scalePercent=90;
                originalFaces=false;
            }
            IEnumerator Role(int id,Job role)
            {
                if(hud.Find("Person/"+id).key==null)
                {
                    listStart=Mathf.Clamp(id-visibleRows,0,listLimit);
                    yield return DrawFrame();
                }
                yield return Tap("Person/"+id);
                yield return Tap("Role/"+(int)role);
                Check(living.SelectedId==id && living.Selected.Role==role && residents[id].dressed==role,
                    "Selected, assigned and dressed "+id+" "+role);
            }
            IEnumerator Build(Facility type,int site,bool clear=false)
            {
                follow=false;focus=w.Pos(site);
                cam.orthographicSize=8;
                yield return DrawFrame();
                yield return Tap("Build");
                if(showSites && ActiveProject(0)!=null)yield return Tap("Catalog");
                yield return Tap("Blueprint/"+(int)type);
                if(clear!=clearFirst)yield return Tap("ClearFirst");
                Check(blueprint==type && clearFirst==clear,"Set plan "+type);
                Capture("Plan-"+type);
                yield return Tap("Place");
                int prior=Village.projects.Count;
                Vector2 spot=World(site);
                AssertTrial(!hud.Blocks(spot) && Pick(new Vector2(spot.x,Screen.height-spot.y))==site,"visible plot "+type);
                InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(spot.x,Screen.height-spot.y)});
                yield return DrawFrame();
                Capture("Preview-"+type);
                yield return TapAt(spot);
                Check(Village.projects.Count==prior+1 && ActiveProject(0).facility==type && ActiveProject(0).cell==site,
                    "World placement "+type+" at "+Village.Tile(site)+" "+living.Feedback);
            }
            IEnumerator SaveAndLoad()
            {
                yield return Tap("Menu");
                yield return Tap("Save");
                string expected=Village.Snapshot();
                Check(Settlement.Load(w,living.testSlot).Snapshot()==expected,"Saved UI slot matches live state");
                bool exact=false;
                void Observed()=>exact=Village.Snapshot()==expected;
                living.Replaced+=Observed;
                yield return Tap("Load");
                yield return Tap("Load");
                living.Replaced-=Observed;
                living.SetRate(0);
                yield return DrawFrame();
                Check(exact,"Loaded snapshot identical at replacement");
            }

            if(ShowcasePlayer.Option("-settingsProbe"))
            {
                Check(Village.Capacity==6 && Village.food==18 && Village.rules.welcomePerPerson==11 &&
                    Village.Price(Facility.Farm)==73 && Village.Tuition==28 && Village.TrainingTicks==370 &&
                    Village.rules.bushFood==48,"Trial file applied before founding and missing fields inherit defaults");
                yield return SaveAndLoad();
                Check(Village.TrainingTicks==370 && Village.Tuition==28 && Village.rules.welcomePerPerson==11,"Trial settings survive load");
                Debug.Log("TRIAL SETTINGS PASS "+checks);
                yield break;
            }
            if(ShowcasePlayer.Option("-invalidProbe"))
            {
                Check(Village.Capacity==5 && Village.food==8 && Village.TrainingTicks==400 && Village.Tuition==40 &&
                    living.Feedback.Contains("Invalid Crownmere-trials"),"Invalid trial file rejected with explanation");
                Debug.Log("TRIAL FALLBACK PASS "+checks);
                yield break;
            }

            NonOverlapping();
            Capture("Start");
            yield return Tap("Role/7");
            yield return Tap("Mining/2");
            Check(living.Selected.priority==Mining.Gold && !Village.jobs.Exists(t=>t.type==SiteType.Gold),
                "Miner can request gold before any deposit is revealed");
            yield return DrawFrame();
            Capture("Miner");
            NonOverlapping();
            yield return Tap("Training");
            Check(hud.Find("Course/8").key==null && hud.Find("Course/9").key==null,"No bypass without facilities");
            Capture("Locked");
            yield return Tap("Close");
            yield return Tap("Deselect");
            Check(!HasPerson && hud.Find("Experience").key==null,"Entire connected pane hides");
            yield return TapAt(ToUI(residents[1].body.position+Vector3.up)*Scale);
            Check(living.SelectedId==1,"Select on map");
            yield return Tap("Role/5");
            Check(living.Selected.Role==Job.Farmer,"Inspector uses shared Farmer control");
            var focusWas=focus;
            yield return TapAt(MapAt(Site(46,49)));
            Check((focus-focusWas).sqrMagnitude>4 && Village.orders.Count==0,"Left minimap pans without orders");
            yield return TapAt(MapAt(Site(46,49)),MouseButton.Right);
            Check(sheet==Sheet.Survey && hud.Find("Investigate/0").key==null && !hud.controls.Any(t=>t.key.StartsWith("Investigate/")),
                "Faint terrain cannot expose an encounter");
            Capture("Context");
            yield return Tap("Visit");
            var order=Village.orders.Single();
            Check(Village.AssignedScouts(order)==0 && Village.MarkerStatus(order).Contains("Pending"),"Pending marker without a Scout");
            yield return Role(5,Job.Scout);
            AdvanceTo(()=>Village.AssignedScouts(order)==1,100,false);
            yield return DrawFrame();
            yield return TapAt(new Vector2(.5f*Screen.width,.45f*Screen.height),MouseButton.Right);
            Check(sheet==Sheet.Survey,"Terrain right click opens Scout menu");
            yield return Tap("Radius/24");
            yield return Tap("Sweep");
            Check(Village.Order(order.id)==null && Village.orders.Single().goal==SurveyGoal.Sweep,"Replace visit with a circular search");
            int sweep=Village.orders.Single().id;
            yield return Role(3,Job.Scout);
            AdvanceTo(()=>Village.AssignedScouts(Village.Order(sweep))==2 && Village.Order(sweep).Percent>=40,2000);
            living.Notice("");
            focus=w.Pos(Village.Order(sweep).cell);
            cam.orthographicSize=32;
            yield return DrawFrame();
            Check(Village.Find(3).marker==sweep && Village.Find(5).marker==sweep,"Two Scouts share sectors");
            Capture("Exploration");
            yield return SaveAndLoad();
            Check(Village.Order(sweep)?.Percent>=40 && Village.AssignedScouts(Village.Order(sweep))==2,
                "Circular search persists with both Scouts and coverage");
            yield return Tap("Surveys");
            Capture("ScoutLog");
            yield return Tap("DropOrder/"+sweep);
            Check(Village.orders.Count==0 && Village.Find(3).marker==0 && Village.Find(5).marker==0,"Cancel a running survey");
            yield return Tap("Close");
            yield return Role(3,Job.Idle);
            yield return Role(5,Job.Idle);

            Clean();
            yield return DrawFrame();
            int plot=Site(15,78);
            Check(Village.Blockers(plot)==1 && Village.PlotError(plot)!="","Tree initially blocks a legal site");
            int tree=Village.jobs.Single(t=>t.type==SiteType.Tree && Settlement.Inside(w,plot,t.cell)).cell;
            int treeId=Village.Node(tree).id;
            string trace=Path.Combine(audit.folder,"Felling.csv");
            File.WriteAllText(trace,"phase,tick,id,cell_x,cell_z,stock,felled,render_scale,zoom,detailed,far_slot,imprint,colliders,land_cost,walkable,tree_blockers,blueprint_occupied,wood_delivered,carried\n");
            IEnumerator Observe(string phase,int expected)
            {
                follow=false;
                focus=w.Pos(tree);
                foreach(float size in new[]{1.8f,4.5f,9f,13.99f,14f,20f,103f})
                {
                    cam.orthographicSize=size;
                    living.Notice("");
                    yield return DrawFrame(3);
                    var node=Village.Node(tree);
                    var item=forest[tree];
                    var matrix=groups[item.kind][item.slot/512].matrices[item.slot%512];
                    bool detailed=detailedTrees.Contains(tree);
                    bool distant=matrix.m13>-500;
                    int colliders=Physics.OverlapBox(w.Pos(tree)+Vector3.up*.72f,new Vector3(.41f,.95f,.41f)).Length;
                    int carried=Village.people.Sum(p=>p.cargo==Goods.Wood?p.load:0);
                    bool gone=Village.Felled(tree);
                    File.AppendAllText(trace,FormattableString.Invariant($"{phase},{Village.ticks},{node.id},{Village.X(tree)},{Village.Z(tree)},{node.remaining},{gone},{ResourceScale(tree):F3},{size:F2},{detailed},{distant},{surface[tree].a},{colliders},{Village.MoveCost(tree)},{Village.KnownWalkable(tree)},{Village.Blockers(plot)},{Village.obstacles[tree]},{Village.woodDelivered},{carried}\n"));
                    AssertTrial(node.id==treeId && node.remaining==expected && colliders==0 && gone==(expected==0),"Physical trace "+phase);
                    AssertTrial(gone? !detailed && !distant && surface[tree].a==0 && Village.MoveCost(tree)>0 &&
                        Village.Blockers(plot)==0 && (Village.KnownWalkable(tree) || Village.obstacles[tree]) :
                        detailed!=distant && detailed==(size<14) && !Village.KnownWalkable(tree),"All visual paths "+phase+" "+size);
                    if(size==4.5f || size==20f)Capture("Tree-"+phase+(size>10?"-Far":"-Near"));
                }
                if(expected==0)
                {
                    string readout=Village.Action(Village.Find(4));
                    Check(!readout.Contains("tree left") && !readout.Contains("trees left"),
                        phase+" Builder shows zero blockers at tick "+Village.ticks+"  "+readout);
                }
                Check(true,phase+" tree #"+treeId+" at seven zoom levels");
            }
            yield return Observe("Standing",24);
            yield return Build(Facility.Cottage,plot,true);
            Check(ActiveProject(0).clearing && Village.heldWood==0,"No free bulldozing");
            yield return Role(1,Job.Lumber);
            yield return Role(2,Job.Lumber);
            yield return Role(3,Job.Gatherer);
            yield return Role(4,Job.Builder);
            AdvanceTo(()=>Village.Node(tree).remaining<24);
            yield return Observe("PartCut",16);
            AdvanceTo(()=>Village.Node(tree).complete);
            yield return Observe("Felled",0);
            yield return SaveAndLoad();
            yield return Observe("Reload",0);
            AdvanceTo(()=>Village.Built(Facility.Cottage)>0);
            Check(Village.Capacity==8 && Village.jobs[Village.projects.Last()].cell==plot && Village.obstacles[tree],
                "Revalidated cleared land now occupied by the Cottage");
            focus=w.Pos(plot);
            cam.orthographicSize=5.4f;
            yield return DrawFrame();
            Capture("ClearedCottage");
            yield return Role(5,Job.Scout);
            int family=Array.FindIndex(w.sites,a=>a.k=="Refugees" && (a.x>80)==Village.east);
            yield return TapAt(MapAt(Village.Home-24*d*w.n),MouseButton.Right);
            yield return Tap("Radius/24");
            yield return Tap("Sweep");
            AdvanceTo(()=>Village.DecisionAt(family)!=null,2600,false);
            yield return DrawFrame();
            yield return Tap("Discovery");
            Check(shownDecision.site==family,"Family appears in live settlement");
            Capture("Family");
            int stockBefore=Village.food;
            yield return Tap("Later");
            Check(Village.DecisionAt(family).deferred && Village.food==stockBefore,"Later keeps all food and people");
            yield return Role(5,Job.Idle);
            AdvanceTo(()=>Village.food>=60,2500,false);
            yield return SaveAndLoad();
            yield return Tap("Surveys");
            yield return Tap("ReviewSite/"+family);
            Capture("Welcome");
            int pantry=Village.food;
            yield return Tap("Choose/0");
            Check(Village.food==pantry-36 && Village.welcomeSpent==36 && Village.Population==8 &&
                Village.people.Count==8 && residents.Count==8,"One payment, eight people and eight bodies");
            Check(Village.people.Skip(5).All(p=>residents[p.Id].actor!=null &&
                residents[p.Id].portrait && Village.KnownWalkable(p.cell)),"Distinct arrival actors, portraits and valid ground");
            yield return SaveAndLoad();
            Check(Village.people.Count==8 && Village.welcomeSpent==36 && Village.DecisionAt(family)==null,
                "Welcome persists through menu load without a second charge");
            yield return KeyTap(Key.PageDown);
            yield return DrawFrame();
            int invite=8;
            yield return Tap("Person/"+invite);
            yield return Tap("Follow");
            yield return DrawFrame(4);
            Check(follow && living.SelectedId==invite,"Follow an arrival");
            yield return Tap("Follow");
            focus=w.Pos(Village.Find(invite).cell);
            cam.orthographicSize=4.7f;
            yield return DrawFrame();
            yield return Tap("Deselect");
            yield return DrawFrame();
            yield return TapAt(ToUI(residents[invite].body.position+Vector3.up)*Scale);
            Check(living.SelectedId==invite,"Re-select an arrival on the world");
            yield return Role(6,Job.Miner);
            yield return Tap("Mining/1");
            yield return Role(7,Job.Farmer);
            yield return Role(8,Job.Lumber);
            yield return Role(5,Job.Scout);
            AdvanceTo(()=>Village.Find(8).lifetimeWood>0 && Village.Find(8).bio.LevelXp>=30 && Village.Find(6).lifetimeStone>0,3800);
            living.Notice("");
            focus=w.Pos(Village.Home);
            cam.orthographicSize=9;
            yield return DrawFrame();
            Capture("Arrivals");
            yield return Tap("Person/8");
            yield return DrawFrame();
            Capture("Newcomer");
            hud.focus="Experience";
            yield return KeyTap(Key.Tab);
            Check(hud.focus=="StatStrength" && hud.tip.Contains("Strength"),"Keyboard attribute description");
            hud.focus="";
            Vector2 pointer=At("StatWisdom");
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(pointer.x,Screen.height-pointer.y)});
            yield return DrawFrame();
            Check(hud.tip.Contains("Wisdom"),"Pointer attribute description");
            Capture("Attribute");
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(3,3)});
            yield return DrawFrame();
            NonOverlapping();
            Check(Village.Find(6).bio.xp>0 && Village.Find(8).bio.xp>0 && Village.Find(7).bio.xp==0,
                "Newcomers contribute through mining and timber. No Farmer income without a Farm");
            yield return Tap("Career");
            Capture("Career");
            yield return Tap("Close");

            IEnumerator Finish(Facility type,int near)
            {
                int plotId=-1;
                for(int tries=0;tries<5 && plotId<0;tries++)
                {
                    int[] options=Enumerable.Range(0,w.n*w.n).Where(i=>Village.fog[i]>0 &&
                        Village.Taxicab(Village.Home,i)<=18 && Village.PlotError(i,type:type)=="")
                        .OrderBy(i=>Village.Taxicab(i-2*w.n,near)).ToArray();
                    if(options.Length>0)plotId=options[0];
                    else
                    {
                        int at=Village.ticks;
                        AdvanceTo(()=>Village.ticks>at+45);
                    }
                }
                AssertTrial(plotId>=0,"visible site "+type+" "+Village.Locked(type));
                yield return Build(type,plotId);
                int project=ActiveProject(0).id;
                AdvanceTo(()=>Village.jobs[project].progress>0,6000);
                yield return DrawFrame();
                yield return Tap("Build");
                Check(showSites && ActiveProject(0).owner!=0 && ActiveProject(0).paid==Village.Price(type),
                    "Builder claims "+type+" with full reservation");
                Capture("Progress-"+type);
                yield return Tap("CloseBuild");
                AdvanceTo(()=>Village.jobs[project].complete);
                cam.orthographicSize=4;
                living.Notice("");
                yield return DrawFrame(4);
                Check(yards.ContainsKey(project) && Village.Built(type)==1,"Visible "+type+" completed");
                Capture("Built-"+type);
            }

            yield return Finish(Facility.LumberShed,Site(14,82));
            yield return Finish(Facility.Farm,Site(19,72));
            var f=Village.jobs.Single(t=>t.type==SiteType.Crop);
            AdvanceTo(()=>f.ripeTick>0 && f.ripeTick<=Village.ticks && f.remaining>0,4000);
            yield return DrawFrame();
            Check(!Village.Action(Village.Find(7)).StartsWith("Growing"),
                "Farmer reports ripeness on the harvest tick  "+Village.Action(Village.Find(7)));
            Capture("Ripe");
            AdvanceTo(()=>Village.Find(7).lifetimeFood>0);
            yield return Finish(Facility.Granary,f.access);
            yield return Finish(Facility.Excavation,Site(31,83));
            yield return Finish(Facility.TrainingGrounds,Site(27,78));
            yield return Finish(Facility.ArcheryRange,Site(27,85));
            AdvanceTo(()=>Village.wood>=80,4000);
            Check(Village.completedProjects==7 && Village.stores.Count==4 && Village.Find(7).lifetimeFood>0,
                "All seven buildings through normal controls and Farmer deliveries");
            foreach(int id in new[]{6,8})
            {
                listStart=listLimit;
                yield return DrawFrame();
                yield return Tap("Person/"+id);
                yield return Tap("Training");
                Capture("Training-"+id);
                yield return Tap(id==6?"Course/8":"Course/9");
                Check(!Modal && Village.Find(id).Enrolled && Village.Find(id).tuition==40,"Paid training "+id);
            }
            // A loaded carrier can graduate later than the other candidate. Track both
            // individually, and take the save in the first active course.
            var seen=new HashSet<int>();
            var complete=new HashSet<int>();
            string record=Path.Combine(audit.folder,"Training.csv");
            File.WriteAllText(record,"tick,person,role,work,cell,load,training_ticks,course,reason\n");
            var activity=new Dictionary<int,string>();
            bool Watch()
            {
                foreach(int id in new[]{6,8})
                {
                    var p=Village.Find(id);
                    if(p.work==Work.Drilling)seen.Add(id);
                    if(p.Military && !p.Enrolled)complete.Add(id);
                    var note=p.work+" "+p.load+" "+p.blocked;
                    if(activity.TryGetValue(id,out var last) && last==note)continue;
                    activity[id]=note;
                    File.AppendAllText(record,$"{Village.ticks},{p.Id},{p.Role},{p.work},{p.cell},{p.load},{p.drillTicks},{p.course},{p.blocked}\n");
                }
                return complete.Count==2;
            }
            AdvanceTo(()=>Watch() || seen.Count!=0,3000);
            var active=Village.people.SingleOrDefault(p=>p.Id==8 && p.work==Work.Drilling)??Village.Find(6);
            focus=w.Pos(Village.DrillCenter(active));
            cam.orthographicSize=5.4f;
            yield return DrawFrame(4);
            Capture("Drills");
            yield return SaveAndLoad();
            AdvanceTo(Watch,3000);
            Check(seen.Count==2 && Village.graduated==2,"Both trainees walked to drill positions and graduated once");
            yield return DrawFrame(4);
            Check(Village.Find(6).Role==Job.Melee && Village.Find(8).Role==Job.Archer && Village.heldWood==0,
                "Two qualified careers after reloading mid-course");
            yield return KeyTap(Key.PageDown);
            yield return Tap("Person/8");
            cam.orthographicSize=12.4f;
            yaw=11*d;
            focus=w.Pos(Village.Home)+new Vector3(0,0,Village.east?3.9f:-2.25f);
            living.Notice("");
            yield return DrawFrame(4);
            Capture("Settlement");
            hideTags=true;
            yield return DrawFrame();
            Capture("Village");
            hideTags=false;
            yield return Role(8,Job.Gatherer);
            Check(Village.Find(8).bio.history.Contains(Job.Archer),"Return from service with history");
            yield return Tap("Menu");
            yield return Tap("Reset");
            yield return Tap("Reset");
            living.SetRate(0);
            yield return DrawFrame();
            Check(Village.Population==5 && Village.people.All(p=>p.Role==Job.Idle) && Village.projects.Count==0 &&
                Village.orders.Count==0 && Village.welcomeSpent==0 && Village.food==8 && !Village.Felled(tree),
                "Reset restores the fresh camp, stock and map");
            // Start again with the actual sites of this map. A blind destination
            // never authorizes a reward. Only click a site once it is in sight.
            yield return Role(5,Job.Scout);
            foreach(string kind in new[]{"Chest","Crypt"})
            {
                int site=Array.FindIndex(w.sites,a=>a.k==kind && (a.x>80)==Village.east);
                int cell=w.Site(w.sites[site]);
                Check(Village.KnownEncounter(cell)<0,"Undiscovered "+kind+" cannot be investigated yet");
                yield return TapAt(MapAt(cell),MouseButton.Right);
                Check(hud.Find("Investigate/"+site).key==null,"No hidden menu hint for "+kind);
                yield return Tap("Visit");
                AdvanceTo(()=>Village.KnownEncounter(cell)==site,3000,false);
                Check(Village.DecisionAt(site)==null && Village.Taxicab(Village.Find(5).cell,cell)>2,
                    kind+" sighted en route, outside interaction range");
                follow=false;
                focus=w.Pos(cell);
                cam.orthographicSize=9;
                yield return DrawFrame(4);
                Capture("Sighted-"+kind);
                var upper=ToUI(w.Pos(cell)+Vector3.up*(kind=="Chest"?.62f:1.8f))*Scale;
                Check(SurveyPoint(World(cell)/hud.U)==cell && SurveyPoint(upper/hud.U)==cell,
                    kind+" is selectable at its base and on the model above ground");
                yield return TapAt(upper,MouseButton.Right);
                Check(hud.Find("Investigate/"+site).key!=null,"Context menu for observed "+kind);
                yield return Tap("Close");
                yield return TapAt(World(cell));
                Check(Village.orders.Any(m=>m.site==site && m.goal==SurveyGoal.Investigate),"World click marked visible "+kind);
                AdvanceTo(()=>Village.DecisionAt(site)!=null,3000,false);
                yield return DrawFrame(4);
                Check(Village.Taxicab(Village.Find(5).cell,cell)<=2 && Village.gold==0 &&
                    Village.keys==(kind=="Chest"?0:1) && !Village.farSight && !Village.swiftStep,
                    "Approach "+kind+" without an automatic choice or key spend");
                yield return Tap("Discovery");
                Check(shownDecision.site==site,kind+" is the active choice");
                Capture("Choice-"+kind);
                int xp=Village.Find(5).bio.xp;
                if(kind=="Crypt")
                {
                    yield return Tap("Later");
                    yield return SaveAndLoad();
                    Check(Village.keys==1 && Village.DecisionAt(site).deferred && Village.Find(5).bio.xp==xp,
                        "Deferring crypt through reload keeps key and XP");
                    yield return Tap("Surveys");
                    yield return Tap("ReviewSite/"+site);
                }
                yield return Tap(kind=="Chest"?"Choose/1":"Choose/0");
                yield return SaveAndLoad();
                Check(Village.KnownEncounter(cell)<0 && Village.DecisionAt(site)==null &&
                    Village.Find(5).bio.xp==xp+24 && (kind=="Chest"?Village.keys==1:Village.keys==0 && Village.farSight),
                    "Explicit single reward and XP after reload for "+kind);
            }
            Debug.Log("TRIAL PLAYTEST CORRECTIONS PASS "+checks+" checks, "+Screen.width+" x "+Screen.height);
        }
    }
}
#endif
