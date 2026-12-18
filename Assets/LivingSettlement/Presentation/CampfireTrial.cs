#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// Opt-in acceptance run on the actual Windows player. Input is local to this
// process. The normal launch never creates a trial, save or preference.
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
    [DefaultExecutionOrder(-10000)]
    public sealed class CampfireTrial : MonoBehaviour
    {
        Mouse pointer;
        Keyboard keys;
        internal void Configure(Mouse mouse,Keyboard keyboard)
        {
            pointer=mouse;
            keys=keyboard;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
        }
        void Update()
        {
            InputSystem.Update();
            pointer.MakeCurrent();
            keys.MakeCurrent();
        }
    }

    public partial class Survey
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RunCampfireTrial()
        {
            if(!LivingSettlement.Option("-verifyCampfire"))return;
            var view=UnityEngine.Object.FindAnyObjectByType<LivingSettlement>().GetComponent<Survey>();
            view.preferencePrefix="UIReview.Phase15.HUD.";
            view.scalePercent=90;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=60;
            view.StartCoroutine(Guard(CampSteps(view.PlayCampfire()),true));
        }

        // A nested input assertion must reach the trial's exception handler.
        static IEnumerator CampSteps(IEnumerator root)
        {
            var stack=new Stack<IEnumerator>();
            stack.Push(root);
            try
            {
                while(stack.Count>0)
                {
                    var current=stack.Peek();
                    if(!current.MoveNext()){stack.Pop();(current as IDisposable)?.Dispose();continue;}
                    if(current.Current is IEnumerator next)stack.Push(next);
                    else yield return current.Current;
                }
            }
            finally{while(stack.Count>0)(stack.Pop() as IDisposable)?.Dispose();}
        }

        IEnumerator PlayCampfire()
        {
            yield return null;
            using var audit=new RenderTrial("Campfire",Screen.width,Screen.height);
            var end=new WaitForEndOfFrame();
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            foreach(var device in InputSystem.devices.ToArray())
                if(device.native && (device is Mouse || device is Keyboard))
                    InputSystem.DisableDevice(device,keepSendingEvents:true);
            var mouse=InputSystem.AddDevice<Mouse>("Test mouse");
            var keyboard=InputSystem.AddDevice<Keyboard>("Test keyboard");
            InputSystem.EnableDevice(mouse);
            InputSystem.EnableDevice(keyboard);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            gameObject.AddComponent<CampfireTrial>().Configure(mouse,keyboard);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(1,1)});
            AssertTrial(ScaleKey.StartsWith("UIReview.") && FacesKey.StartsWith("UIReview."),"isolated settings only");
            living.testSlot=Path.Combine(audit.folder,"Phase15.json");
            living.Replaced+=Freeze;
            void Freeze()=>living.SetRate(0);
            living.Begin(w);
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
                // A hidden player may have no swap chain. Route the live
                // canvas through the same scene camera for one URP request.
                // The target has the exact client resolution.
                var canvas=GetComponentInChildren<Canvas>();
                var mode=canvas.renderMode;
                var original=canvas.worldCamera;
                float plane=canvas.planeDistance;
                try
                {
                    canvas.renderMode=RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera=cam;
                    canvas.planeDistance=cam.nearClipPlane+.2f;
                    Canvas.ForceUpdateCanvases();
                    LateUpdate();
                    audit.Draw(cam);
                    audit.Capture(name);
                }
                finally
                {
                    canvas.planeDistance=plane;
                    canvas.worldCamera=original;
                    canvas.renderMode=mode;
                    Canvas.ForceUpdateCanvases();
                }
            }
            IEnumerator DrawFrame(int n=2)
            {
                while(n-->0)yield return end;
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
                int pressedFrame=Time.frameCount;
                yield return end;
                var control=button==MouseButton.Left?mouse.leftButton:mouse.rightButton;
                AssertTrial(Time.frameCount==pressedFrame+1 && Mouse.current==mouse && control.isPressed &&
                    Vector2.Distance(TopLeft(mouse),point)<1,"Input press frame "+pressedFrame+" at "+point+
                    " current "+Time.frameCount+" pointer "+TopLeft(mouse)+" down "+control.isPressed);
                InputSystem.QueueStateEvent(mouse,State(release??point));
                yield return DrawFrame();
                InputSystem.QueueStateEvent(mouse,State(new Vector2(3,3)));
                yield return end;
            }
            IEnumerator Tap(string id)=>TapAt(At(id));
            // Advance the same fixed-step controller, without waiting for real
            // time or opening developer commands. Defer every optional reward.
            void AdvanceTo(Func<bool> done,int limit=14000,int rate=1)
            {
                living.SetRate(rate);
                for(int n=0;n<limit && !done();n++)
                {
                    living.Advance(Settlement.Step/rate);
                    while(Village.NextReport is Decision reportNow)Village.Later(reportNow.site);
                }
                living.SetRate(0);
                if(done())return;
                File.WriteAllText(Path.Combine(audit.folder,"Timeout.json"),Village.DiskSnapshot());
                throw new InvalidOperationException($"Timeout {Village.ticks} ticks, {Village.wood} Wood, {Village.food} Food.");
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
            IEnumerator CampViews(string name)
            {
                foreach(int percent in new[]{85,100,110,90})
                {
                    scalePercent=percent;
                    yield return DrawFrame(3);
                    NonOverlapping();
                    var cuts=GetComponentsInChildren<Text>().Where(t=>t.text.EndsWith("…")).Select(t=>t.text);
                    string label=$"{name} {percent}%  {Screen.width}x{Screen.height}  min {hud.Minimum}px  clipped {hud.Clipped}  "+string.Join(" / ",cuts).TrimEnd();
                    label=label.TrimEnd();
                    File.AppendAllText(Path.Combine(audit.folder,"Views.txt"),label+"\n");
                    if(percent==90 || hud.Clipped!=0)Capture(name+(percent==90?"":"-"+percent));
                    Check(hud.Clipped==0 && hud.Minimum>=14 && sheet==Sheet.Camp && dialogBounds.xMin>=0 && dialogBounds.yMin>=0,
                        "Panel and controls in bounds at "+percent+"% for "+name);
                }
            }
            int d=Village.east?-1:1;
            Vector2 World(int cell)=>ToUI(w.Pos(cell))*Scale;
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
                yield return DrawFrame();
                yield return Tap("Build");
                if(type>=Facility.Blacksmith)
                {
                    if(!IndustryTab || showSites && ActiveProject(0)!=null)yield return Tap("Industries");
                }
                else if(IndustryTab || showSites && ActiveProject(0)!=null)yield return Tap("Catalog");
                yield return Tap("Blueprint/"+(int)type);
                if(clear!=clearFirst)yield return Tap("ClearFirst");
                Check(blueprint==type && clearFirst==clear,"Set plan "+type);
                yield return Tap("Place");
                Check(living.Placing && !buildOpen && living.Planned==type,"Placement mode activated for "+type);
                int prior=Village.projects.Count;
                Vector2 spot=World(site);
                AssertTrial(!hud.Blocks(spot) && Pick(new Vector2(spot.x,Screen.height-spot.y))==site,"visible plot "+type);
                InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(spot.x,Screen.height-spot.y)});
                yield return DrawFrame();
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
            int PlotNear(Facility facility,int around)=>Enumerable.Range(0,w.n*w.n)
                .Where(i=>Village.fog[i]>0 && Village.Taxicab(Village.Home,i)<18 && Village.PlotError(i,type:facility)=="")
                .OrderBy(i=>Village.Taxicab(i-w.n*2,around)).ThenBy(i=>Village.east?-i:i).First();

            yield return DrawFrame(6);
            if(LivingSettlement.Option("-profileKingdoms"))
            {
                yield return ProfileKingdoms(audit.folder,Capture);
                yield break;
            }
            if(LivingSettlement.Option("-trialA") || LivingSettlement.Option("-trialB") || LivingSettlement.Option("-trialC"))
            {
                var probe=new KingdomProbe
                {
                    mouse=mouse,keys=keyboard,folder=audit.folder,draw=n=>DrawFrame(n),
                    tap=Tap,point=(pos,button,to)=>TapAt(pos,button,to),check=Check,
                    layout=NonOverlapping,shot=Capture,save=SaveAndLoad,role=Role,build=Build,
                    advance=(done,limit)=>AdvanceTo(done,limit),plot=PlotNear
                };
                if(LivingSettlement.Option("-trialC"))
                {
                    yield return CrossingTrial(probe);
                    Debug.Log($"M1C C PASS  {checks} checks  {Screen.width}x{Screen.height}  east {Village.east}");
                    yield break;
                }
                if(LivingSettlement.Option("-trialB"))
                {
                    yield return IndustrialTrial(probe);
                    Debug.Log($"M1C B PASS  {checks} checks  {Screen.width}x{Screen.height}  east {Village.east}");
                    yield break;
                }
                yield return SettlerTrial(probe);
                Debug.Log($"M1C A PASS  {checks} checks  {Screen.width}x{Screen.height}  east {Village.east}");
                yield break;
            }
            if(LivingSettlement.Option("-priorCheckpoint"))
            {
                string bank=Village.east?"East":"West";
                string input=Path.Combine(Path.GetDirectoryName(Application.dataPath),"States");
                foreach(string code in LivingSettlement.Option("-withIndustry")?new[]{"A","B"}:new[]{"A"})
                {
                    string name=code+"-"+bank;
                    string file=Path.Combine(input,name+".json");
                    string original=File.ReadAllText(file);
                    var source=Settlement.Load(w,file);
                    Check(source.east==Village.east && source.founded && !source.wagon &&
                        (code=="A" || source.pieces.Count>=9 && source.manualIssue),name+" original checkpoint");
                    File.Copy(file,living.testSlot,true);
                    yield return Tap("Menu");
                    yield return Tap("Load");
                    yield return Tap("Load");
                    Check(living.Rate==0 && Village.Snapshot()==source.Snapshot() &&
                        Village.people.Where(p=>!p.bio.dead).All(p=>residents.ContainsKey(p.Id)),name+" older file opened from Menu");
                    yield return SaveAndLoad();
                    int goal=source.ticks+150;
                    AdvanceTo(()=>Village.ticks==goal,150);
                    while(source.ticks<goal)
                    {
                        source.Tick();
                        while(source.NextReport is Decision decision)
                            AssertTrial(source.Later(decision.site),"Defer report");
                    }
                    Check(source.Snapshot()==Village.Snapshot() && File.ReadAllText(file)==original,name+" exact continuation, prior file intact");
                    Village.Validate();
                }
                Debug.Log($"M1C MIGRATION PASS  {checks} checks  {bank}");
                yield break;
            }
            if(LivingSettlement.Option("-replayOpenings"))
            {
                // Use only the data beside this test player. The checked-in build
                // has no states and never writes to an owner's campaign slot.
                string bank=Village.east?"East":"West";
                string input=Path.Combine(Path.GetDirectoryName(Application.dataPath),"States");
                foreach(string preset in new[]{"A","B","C"})
                foreach(int minute in new[]{10,20,30})
                foreach(string plan in new[]{"Balanced","Aggressive","Conservative"})
                {
                    string name=$"{preset}-{bank}-{plan}-{minute}";
                    var source=Settlement.Load(w,Path.Combine(input,name+".json"));
                    Check(source.east==Village.east && source.founded && !source.wagon &&
                        source.ticks==Settlement.DeployDuration+600*minute &&
                        source.Population==5+source.paidArrivals && source.Welcomed==0 &&
                        source.recruitmentGold==0 && source.GoldBalanced && source.FoodBalanced,name+" campaign");
                    source.Save(living.testSlot);
                    yield return Tap("Menu");
                    yield return Tap("Load");
                    yield return Tap("Load");
                    Check(living.Rate==0 && Village.Snapshot()==source.Snapshot() &&
                        Village.people.All(p=>residents.ContainsKey(p.Id)),name+" exact UI load and resident views");
                    living.Notice("");
                    follow=false;
                    yield return DrawFrame(4);
                    NonOverlapping();
                    if(preset=="A" && minute!=20)Capture(name);
                    int goal=source.ticks+150;
                    AdvanceTo(()=>Village.ticks==goal,150);
                    while(source.ticks<goal)
                    {
                        source.Tick();
                        while(source.NextReport is Decision decision)
                            AssertTrial(source.Later(decision.site),"Defer report");
                    }
                    Check(source.Snapshot()==Village.Snapshot(),name+" 150-tick continuation");
                    Village.Validate();
                }
                Debug.Log($"PHASE 15 REPLAY PASS  {checks} checks  {bank}");
                yield break;
            }

            int home=Village.Home,door=Village.HomeDoor;
            Check(Village.founded && Village.ticks==0 && Village.food==40 && Village.gold==0 &&
                Village.Population==5 && Village.Capacity==8 && !Village.autoRecruit && Village.HeldBeds==0 &&
                Village.people.All(p=>p.Role==Job.Idle),"Five idle founders and 40 Food, eight beds, no free order");
            Capture("Settlement");
            yield return TapAt(homeTag.center*Scale);
            yield return CampViews("Campfire");
            yield return Tap("RecruitFive");
            Check(Village.HeldBeds==1 && Village.food==15 && Village.arrivalNote.Contains("1 of 5") &&
                Village.arrivalNote.Contains("10 more Food"),"Partial batch explains both accepted quantity and shortfall");
            yield return CampViews("Partial");
            int cancelled=Village.order.key;
            yield return Tap("CancelRecruit/"+cancelled);
            Check(Village.food==40 && Village.FreeBeds==3 && !Village.order.Active,"One full refund");
            yield return Tap("Recruit");
            int first=Village.order.key;
            Check(first!=cancelled && Village.food==15 && Village.HeldFood==25 && Village.order.duration==300 &&
                Village.ticks==0 && Village.order.progress==0,"Paid on the founding tick with no Gold or mine");
            yield return Tap("Close");
            yield return Role(1,Job.Lumber);
            yield return Role(2,Job.Lumber);
            yield return Role(3,Job.Harvester);
            yield return Role(4,Job.Builder);
            yield return Role(5,Job.Scout);
            Check(Village.ticks==0 && Village.order.progress==0,"Pause holds production across real input frames");
            AdvanceTo(()=>Village.ticks>=150,155);
            yield return SaveAndLoad();
            yield return Tap("Camp");
            Check(Village.ticks==150 && Village.order.progress==150 && Village.order.key==first &&
                Village.HeldFood==25 && Village.HeldBeds==1 && Village.DutyLeft(Village.Find(1))==2850,
                "Loaded midpoint, same ticket and 285 seconds of commitment left");
            yield return DrawFrame(3);
            Capture("Restored");
            AdvanceTo(()=>Village.ticks>=299,150,4);
            Check(Village.Population==5 && Village.order.progress==299,"No spawn at tick 299");
            AdvanceTo(()=>Village.ticks==300,1,4);
            yield return DrawFrame(4);
            Check(Village.Population==6 && Village.Find(6).Role==Job.Idle && Village.Find(6).admissionKey==first &&
                residents.ContainsKey(6) && Village.KnownWalkable(Village.Find(6).cell) && Village.gold==0 &&
                Village.FoodBalanced && Village.HeldBeds==0 && Village.recruitmentFood==25,
                "Exactly one arrival on tick 300, named "+Village.Find(6).Name+" at "+Village.Tile(Village.Find(6).cell));
            yield return Tap("Close");
            yield return Role(6,Job.Harvester);
            yield return DrawFrame(5);
            Capture("NewResident");
            yield return Build(Facility.LumberShed,PlotNear(Facility.LumberShed,home-6*d));
            AdvanceTo(()=>Village.Built(Facility.LumberShed)==1);
            yield return Build(Facility.Cottage,PlotNear(Facility.Cottage,home+6*d));
            Check(Village.Capacity==8,"Cottage plan adds no beds");
            AdvanceTo(()=>Village.Built(Facility.Cottage)==1);
            Check(Village.Capacity==13 && Village.spentWood==84 && Village.Find(6).lifetimeFood>0,
                "Cottage opens five beds for 60 wood, newcomer delivers Food");
            yield return Tap("Home");
            yield return DrawFrame(8);
            Capture("Cottage");
            yield return Build(Facility.Watchtower,PlotNear(Facility.Watchtower,home+6*w.n));
            AdvanceTo(()=>Village.SettlementLevel==3 && Village.wood>=360 && Village.food>=200);
            yield return Tap("Camp");
            yield return Tap("RecruitFive");
            Check(Village.HeldBeds==5 && Village.HeldFood==125 && !Village.Quote.Allowed &&
                hud.Find("Recruit").key==null,"Five queued, 125 Food protected, full queue prevents overbooking");
            AdvanceTo(()=>Village.order.progress==88);
            yield return CampViews("FullQueue");
            int middle=Village.RecruitAt(2).key;
            yield return Tap("CancelRecruit/"+middle);
            Check(Village.order.progress==88 && Village.HeldBeds==4 && Village.HeldFood==100 &&
                Enumerable.Range(0,4).All(i=>Village.RecruitAt(i).key!=middle),"Cancel the third row without resetting the head");
            yield return Tap("Reserve/30");
            yield return Tap("AutoRecruit");
            Check(Village.autoRecruit && Village.rules.growth.autoReserveSeconds==90,"Auto on with player-selected reserve");
            yield return Tap("Close");
            yield return SaveAndLoad();
            yield return Tap("Camp");
            Check(Village.autoRecruit && Village.rules.growth.autoReserveSeconds==90 &&
                Village.HeldBeds==4 && Village.order.progress==88,"Auto, custom reserve and edited queue persist");
            AdvanceTo(()=>Village.HeldBeds==5,1);
            Check(Village.order.progress==89 && Village.HeldFood==125 && Village.food>=50 &&
                Village.autoRecruit && Village.FoodBalanced,"Auto refills one place above the 90-second reserve");
            yield return CampViews("Automatic");
            yield return Tap("AutoRecruit");
            yield return Tap("Reserve/-30");
            while(Village.order.Active)yield return Tap("CancelRecruit/"+Village.order.key);
            Check(!Village.autoRecruit && Village.HeldFood==0 && Village.FreeBeds==7 && Village.FoodBalanced,
                "All five refunds once, no automatic replacement");
            yield return Tap("Upgrade");
            yield return Tap("Upgrade");
            Check(Village.heldWood==360 && Village.UpgradeSite!=null,"Keep upgrade through normal controls");
            AdvanceTo(()=>Village.UpgradeSite.progress>=Settlement.BuildUnits*95/100);
            yield return Tap("Recruit");
            int oldKey=Village.order.key;
            AdvanceTo(()=>Village.HomeTier==2);
            Check(Village.Home==home && Village.HomeDoor==door && Village.Capacity==13 && Village.order.key==oldKey &&
                Village.order.food==25 && Village.order.duration==300 && Village.Quote.priceFood==22 &&
                Village.Quote.duration==270,"Upgrade preserves entrance, beds and pending Campfire quote");
            yield return Tap("Recruit");
            Check(Village.HeldFood==47 && Village.RecruitAt(1).duration==270 &&
                Village.RecruitAt(1).food==22,"New Keep quote reserves 22 Food for 27 seconds");
            yield return CampViews("Keep");
            AdvanceTo(()=>Village.Population==7);
            int start=Village.ticks;
            AdvanceTo(()=>Village.Population==8);
            Check(Village.ticks-start==270 && Village.Find(8).paidFood==22 && Village.Find(8).Role==Job.Idle &&
                Village.recruitmentFood==72 && Village.recruitmentGold==0 && Village.HeldBeds==0 &&
                Village.FoodBalanced && Village.GoldBalanced,"Second queued arrival exactly 27 seconds later, three charges total 72 Food");
            yield return Tap("Close");
            yield return Tap("Home");
            yield return DrawFrame(15);
            Capture("KeepSettlement");
            yield return Role(8,Job.Lumber);
            yield return SaveAndLoad();
            Check(Village.Population==8 && Village.HomeTier==2 && Village.Find(8).Role==Job.Lumber &&
                Village.recruitmentFood==72 && Village.HeldFood==0,"Post-upgrade worker, receipts and 13 beds saved");
            Village.Validate();
            yield return Tap("Menu");
            yield return Tap("Reset");
            yield return Tap("Reset");
            Check(Village.HeldBeds==0 && Village.Capacity==8 && Village.food==40 && Village.Population==5 &&
                Village.HomeTier==1 && !Village.autoRecruit && Settlement.Load(w,living.testSlot).Population==8,
                "Reset keeps the saved Keep and starts a clean Campfire");
            Debug.Log($"PHASE 15 PASS  {checks} checks  {Screen.width}x{Screen.height}  east {Village.east}");
        }
    }
}
#endif
