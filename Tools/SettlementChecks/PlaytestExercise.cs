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
            TrialDevices();
            var mouse=InputSystem.AddDevice<Mouse>("Test mouse");
            var keyboard=InputSystem.AddDevice<Keyboard>("Test keyboard");
            InputSystem.EnableDevice(mouse);
            InputSystem.EnableDevice(keyboard);
            mouse.MakeCurrent();
            keyboard.MakeCurrent();
            gameObject.AddComponent<HudExercise>().Configure(mouse,keyboard);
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
            void AdvanceTo(Func<bool> done,int limit=2000,bool resolve=true)
            {
                living.SetRate(1);
                for(int j=0;j<limit && !done();j++)
                {
                    living.Advance(Settlement.Step);
                    if(resolve)
                    {
                        if(ShowcasePlayer.Option("-campProbe") || Village.choices.Exists(c=>c.deferred))
                        {
                            while(Village.NextReport is Decision pending)Village.Later(pending.site);
                        }
                        else Answer();
                    }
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
                Check(living.Placing && !buildOpen && living.Planned==type,"Placement mode activated for "+type);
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

            if(ShowcasePlayer.Option("-openingProbe"))
            {
                string bank=Village.east?"East":"West";
                string input=Path.Combine(Path.GetDirectoryName(Application.dataPath),"States");
                foreach(int minute in new[]{10,20})
                foreach(string plan in new[]{"Balanced","Aggressive","Conservative"})
                {
                    string key=bank+"-"+plan+"-"+minute;
                    string file=Path.Combine(input,key+".json");
                    var source=Settlement.Load(w,file);
                    Check(source.east==Village.east && source.founded && !source.wagon && source.ticks==Settlement.DeployDuration+600*minute &&
                        source.paidArrivals>0 && source.Population==5+source.paidArrivals && source.Welcomed==0 &&
                        source.otherGold==0 && source.shortfall==0 && source.GoldBalanced && source.FoodBalanced,key+" measured scenario");
                    living.testSlot=Path.Combine(audit.folder,key+".json");
                    File.Copy(file,living.testSlot);
                    bool exact=false;
                    void Freeze()
                    {
                        living.SetRate(0);
                        exact=Village.Snapshot()==source.Snapshot();
                    }
                    living.Replaced+=Freeze;
                    yield return Tap("Menu");
                    yield return Tap("Load");
                    yield return Tap("Load");
                    living.Replaced-=Freeze;
                    Check(exact && living.Rate==0 && source.ticks==Village.ticks,key+" UI load at exact measured tick");
                    living.Notice("");
                    follow=false;
                    hideTags=false;
                    yield return DrawFrame(4);
                    yield return Tap("Person/"+(plan=="Aggressive"?5:4));
                    Check(Village.people.All(p=>residents.ContainsKey(p.Id)) && Village.Find(2).Role==Job.Miner &&
                        Village.Find(5).Military==(plan=="Aggressive"),key+" worker identity and Scout service");
                    NonOverlapping();
                    Capture(key);
                    hideTags=true;
                    cam.orthographicSize=12.4f;
                    yaw=11*d;
                    focus=w.Pos(Village.Home)+new Vector3(0,0,Village.east?3.9f:-2.25f);
                    yield return DrawFrame(4);
                    Capture(key+"-Overview");
                    hideTags=false;
                    if(plan=="Aggressive" && minute==10)
                    {
                        yield return Tap("Career");
                        yield return Tap("CareerTab/1");
                        yield return Tap("Graduation");
                        var award=source.Find(5).bio.graduation;
                        Check(reviewRecord && sheet==Sheet.Promotion && forecast.bonus.SequenceEqual(award.bonus) &&
                            hud.Find("BeginTraining").key==null,key+" veteran cannot collect twice");
                        Capture(key+"-Linn");
                        yield return Tap("CancelPromotion");
                        yield return Tap("Close");
                    }
                    // Resume real production, including any cargo or drill that
                    // crossed the cutoff. Check a separate copy at the same tick.
                    int goal=Village.ticks+150;
                    AdvanceTo(()=>Village.ticks>=goal,200);
                    while(source.ticks<goal)
                    {
                        source.Tick();
                        while(source.NextReport!=null)
                            if(!source.Later(source.NextReport.site))throw new InvalidOperationException("Defer");
                    }
                    Check(source.Snapshot()==Village.Snapshot(),key+" identical 150-tick continuation");
                    yield return SaveAndLoad();
                }
                Debug.Log("TRIAL OPENING REPLAY PASS "+checks+" checks on "+bank);
                yield break;
            }
            if(ShowcasePlayer.Option("-promotionProbe"))
            {
                IEnumerator Yard(Facility facility)
                {
                    int around=Village.HomeDoor;
                    int place=Enumerable.Range(0,w.n*w.n).Where(i=>Village.fog[i]>0 &&
                        Village.Taxicab(i,around)<20 && Village.PlotError(i,type:facility)=="")
                        .OrderBy(i=>Village.Taxicab(i-w.n*2,around)).First();
                    yield return Build(facility,place);
                    AdvanceTo(()=>Village.Built(facility)==1,6200);
                    yield return DrawFrame();
                }
                IEnumerator Enter(string action)
                {
                    for(int i=0;hud.focus!=action && i<4;i++)yield return KeyTap(Key.Tab);
                    Check(hud.focus==action,"Keyboard selects "+action);
                    yield return KeyTap(Key.Enter);
                }
                void OfferCheck(string label)
                {
                    Check(sheet==Sheet.Promotion && hud.Find("BeginTraining").key!=null &&
                        hud.Find("CancelPromotion").key!=null && hud.Find("Person/1").key==null &&
                        living.Rate==0,"Modal captures controls and pauses the simulation");
                    var body=GetComponentsInChildren<Text>().Select(t=>t.text).ToList();
                    Check(body.Any(t=>t.Contains("Permanent military service")) && body.Contains("Fishing") &&
                        body.Contains("Constitution") && body.Any(t=>t.Contains("Est. output lost")) &&
                        !body.Any(t=>t.EndsWith("…")),"Read all six attributes, eight trades, cost and warning");
                    NonOverlapping();
                    Capture(label);
                }
                yield return Role(1,Job.Lumber);
                yield return Role(2,Job.Lumber);
                yield return Role(3,Job.Harvester);
                yield return Role(4,Job.Builder);
                yield return Yard(Facility.Cottage);
                yield return Yard(Facility.TrainingGrounds);
                AdvanceTo(()=>Village.wood>=120 && Village.ticks>=3000,4500);
                yield return Tap("Person/5");
                yield return Tap("Training");
                string untouched=Village.Snapshot();
                yield return Tap("Course/8");
                OfferCheck("IdlePreview");
                Check(forecast.Total==0 && Village.EstimatedLoss(living.Selected)=="Unavailable",
                    "No invented production estimate or award for an idle resident");
                yield return KeyTap(Key.Escape);
                Check(sheet==Sheet.Training && untouched==Village.Snapshot(),"Escape closes preview with no mutation");
                yield return Tap("Close");

                // Inspect only a clone to select a reproducible delivery whose
                // earned practice will change the proposed attribute award.
                var founder=Village.Find(1);
                bool changes=false;
                for(int i=0;i<12 && !changes;i++)
                {
                    AdvanceTo(()=>founder.load>0,3000);
                    var copy=Settlement.Restore(w,Village.DiskSnapshot());
                    var priorAward=Inheritance.Preview(copy.Find(1).bio);
                    for(int k=0;k<2000 && copy.Find(1).load>0;k++)copy.Tick();
                    changes=!priorAward.bonus.SequenceEqual(Inheritance.Preview(copy.Find(1).bio).bonus);
                    if(!changes)AdvanceTo(()=>founder.load==0,2000);
                }
                Check(changes && Village.WorkersLeft(founder)==1 && Village.EstimatedLoss(founder).Contains("wood/min"),
                    "One other Lumberjack and a measured wood estimate");
                yield return DrawFrame();
                yield return Tap("Person/1");
                yield return Tap("Training");
                yield return Tap("Course/8");
                int wallet=Village.wood;
                int held=Village.heldWood;
                var initialQuote=forecast;
                OfferCheck("PaidPreview");
                yield return Tap("CancelPromotion");
                Check(!founder.Enrolled && Village.wood==wallet && Village.heldWood==held,"Pointer cancellation preserves tuition and job");
                yield return Tap("Course/8");
                yield return Enter("BeginTraining");
                Check(!Modal && founder.Enrolled && founder.load>0 && Village.wood==wallet-40 &&
                    Village.heldWood==held+40 && !founder.Military,"Enter enrolls exactly once, keeping cargo");
                AdvanceTo(()=>Village.PendingApproval==founder);
                yield return DrawFrame();
                OfferCheck("RevisedPreview");
                Check(amended && !initialQuote.bonus.SequenceEqual(forecast.bonus) &&
                    founder.load==0 && founder.drillTicks==0,"Last delivery changes award and requests confirmation");
                int[] finalAward=forecast.bonus;
                yield return Enter("BeginTraining");
                Check(!Modal && !founder.confirmService && Village.heldWood==held+40,"Revised confirmation does not debit again");
                AdvanceTo(()=>founder.drillTicks>=190);
                yield return SaveAndLoad();
                founder=Village.Find(1);
                AdvanceTo(()=>founder.Role==Job.Melee);
                yield return DrawFrame();
                Check(founder.bio.graduation.bonus.SequenceEqual(finalAward) && founder.bio.militaryXP==0 &&
                    Village.graduated==1 && hud.Find("Role/1").key==null,"Exact displayed award at graduation after mid-course reload");
                Capture("PermanentService");
                yield return Tap("Career");
                yield return Tap("CareerTab/1");
                yield return Tap("Graduation");
                Check(reviewRecord && sheet==Sheet.Promotion && hud.Find("BeginTraining").key==null &&
                    forecast.bonus.SequenceEqual(finalAward),"Read-only receipt accessible from Career history");
                NonOverlapping();
                Capture("Graduation");
                yield return Tap("CancelPromotion");
                yield return Tap("Close");
                yield return Yard(Facility.LumberShed);
                yield return Yard(Facility.ArcheryRange);
                AdvanceTo(()=>Village.wood>=40,3000);
                yield return Tap("Person/1");
                yield return Tap("Training");
                yield return Tap("Course/9");
                Check(forecast.Total==0 && founder.bio.graduation.bonus.SequenceEqual(finalAward),"Reclassification offers no new inheritance");
                Capture("Veteran");
                yield return Tap("BeginTraining");
                AdvanceTo(()=>founder.Role==Job.Archer);
                Check(Village.graduated==2 && founder.bio.graduation.course==Job.Melee &&
                    founder.bio.graduation.bonus.SequenceEqual(finalAward) && founder.bio.militaryXP==0,
                    "Second course retains the original award and service ledger");
                yield return SaveAndLoad();
                Check(Village.Find(1).Role==Job.Archer && !Village.Issue(1,CivilianOrder.AssignRole,Job.Builder),
                    "Reloaded veteran remains in permanent service");
                Debug.Log("TRIAL PROMOTION PASS "+checks+" checks, "+Screen.width+" x "+Screen.height);
                yield break;
            }

            if(ShowcasePlayer.Option("-dutyProbe"))
            {
                int Target(SiteType type,int omit=-1)=>Village.jobs.First(t=>t.type==type && t.cell!=omit &&
                    Village.PreviewAssignment(living.SelectedId,t.cell).Offered &&
                    (type==SiteType.Berries || Village.PreviewAssignment(living.SelectedId,t.cell).Allowed)).cell;
                IEnumerator Hover(int cell,Job expected,bool allowed)
                {
                    follow=false;
                    focus=w.Pos(cell);
                    cam.orthographicSize=8;
                    living.Notice("");
                    yield return DrawFrame(4);
                    Vector2 center=World(cell);
                    if(!hideTags && residents.Values.Any(r=>r.label.Contains(center/Scale)))
                    {
                        yield return KeyTap(Key.H);
                        Check(hideTags,"Hide the label covering the target with H");
                    }
                    int ground=SurveyPoint(center/hud.U);
                    int target=WorkTarget(center/hud.U,ground);
                    if(target!=cell)Capture("TargetDiagnostic");
                    Check(!hud.Blocks(center) && target==cell,
                        "Visible target under pointer at "+Village.Tile(cell)+" ground "+ground+" target "+target);
                    InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(center.x,Screen.height-center.y)});
                    yield return DrawFrame(4);
                    Check(previewWorker==living.Selected && previewCell==cell && proposed.role==expected &&
                        proposed.Allowed==allowed && GetComponentsInChildren<Text>().Any(t=>t.text.Contains("Right-click   ")),
                        "Preview "+expected+" allowed="+allowed+" before committing");
                    NonOverlapping();
                }
                int oak=Target(SiteType.Tree);
                yield return Hover(oak,Job.Lumber,true);
                Capture("ProposedJob");
                var person=living.Selected;
                Check(person.Role==Job.Idle && person.dutyUntil==0,"Hover costs no time or work");
                yield return TapAt(World(oak),MouseButton.Right);
                Check(person.Role==Job.Lumber && person.firstTask==Village.Node(oak).id+1 &&
                    Village.DutyLeft(person)==3000 && hud.Find("Commitment").key!=null &&
                    hud.Find("Role/0").key==null && hud.Find("Role/3").key==null,"One right click starts a five-minute profession");
                living.Advance(.25f);
                Check(Village.DutyLeft(person)==3000,"Pause freezes the countdown");
                living.SetRate(4);
                living.Advance(.25f);
                living.SetRate(0);
                Check(Village.DutyLeft(person)==2990,"One quarter second at 4x advances one simulation second");
                int fruit=Target(SiteType.Berries);
                yield return Hover(fruit,Job.Harvester,false);
                Capture("Committed");
                string baseline=Village.Snapshot();
                yield return TapAt(World(fruit),MouseButton.Right);
                yield return TapAt(At("Person/3"),MouseButton.Right);
                Check(Village.Snapshot()==baseline && living.SelectedId==1 && !Modal,"Rejected target and roster right click preserve the prior task");
                yield return Tap("Training");
                Check(hud.Find("Course/8").key==null && hud.Find("Course/9").key==null &&
                    GetComponentsInChildren<Text>().Any(t=>t.text.Contains("04:59")),"Training panel shows the lock and no active courses");
                Capture("TrainingLock");
                yield return Tap("Close");
                int next=Target(SiteType.Tree,oak);
                yield return Hover(next,Job.Lumber,true);
                Capture("FreeRetarget");
                yield return TapAt(World(next),MouseButton.Right);
                Check(person.dutyUntil==3000 && person.bio.history.Count==2 && person.firstTask==Village.Node(next).id+1,
                    "Same profession replaces first priority without restarting the timer");
                AdvanceTo(()=>Village.ticks==1500);
                yield return SaveAndLoad();
                person=living.Selected;
                Check(person.dutyUntil==3000 && person.Role==Job.Lumber && Village.DutyLeft(person)>1400,
                    "Middle of commitment survives menu save and load");
                AdvanceTo(()=>Village.ticks==2999);
                yield return DrawFrame();
                Check(hud.Find("Role/0").key==null && Village.DutyClock(person)=="00:01","Idle stays locked at 299.9s");
                AdvanceTo(()=>Village.ticks==3000);
                yield return DrawFrame();
                Check(hud.Find("Role/0").key!=null && hud.Find("Role/12").key!=null,"Role buttons return at 300.0s");
                AdvanceTo(()=>person.load>0);
                int sealedLoad=person.load,beforeWood=person.lifetimeWood,sealedBatch=person.batch;
                int beforeXP=person.bio.xp;
                yield return Hover(fruit,Job.Harvester,true);
                Capture("DeliveryFirst");
                yield return TapAt(World(fruit),MouseButton.Right);
                Check(person.Role==Job.Harvester && person.load==sealedLoad && person.cargoTrade==Job.Lumber &&
                    Village.DutyLeft(person)==3000,"Switch jobs with an in-flight load");
                AdvanceTo(()=>person.ticket>=0);
                Check(person.lastPaid==sealedBatch && person.lifetimeWood==beforeWood+sealedLoad &&
                    person.bio.xp==beforeXP+sealedLoad*2 && !Village.Deposit(person) &&
                    Village.jobs[person.ticket].cell==fruit,"Original trade credited once before the requested berries");
                yield return Tap("Person/5");
                int unknown=Site(48,60);
                yield return Hover(unknown,Job.Scout,true);
                Capture("SurveyCircle");
                yield return TapAt(World(unknown),MouseButton.Right);
                Check(living.Selected.Role==Job.Scout && Village.orders.Single().goal==SurveyGoal.Sweep &&
                    Village.orders[0].radius==24 && Village.fog[unknown]==0,"Unknown ground starts a fog-safe circular survey");
                yield return TapAt(MapAt(Village.Home),MouseButton.Right);
                Check(sheet==Sheet.Survey,"Minimap still opens the survey desk");
                yield return Tap("Close");
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.LeftShift));
                yield return DrawFrame();
                yield return TapAt(World(unknown),MouseButton.Right);
                Check(sheet==Sheet.Survey,"Shift and right click preserves full survey controls");
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return Tap("Close");
                Clean();
                yield return DrawFrame();
                for(int i=1;i<=4;i++)yield return Role(i,Job.Miner);
                yield return Tap("Person/5");
                var minerAt=At("Role/7");
                InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(minerAt.x,Screen.height-minerAt.y)});
                yield return DrawFrame(4);
                Check(hud.tip.Contains("same profession") && living.Selected.Role==Job.Idle,"Warn before the last worker joins one trade");
                yield return new WaitForSecondsRealtime(.6f);
                yield return DrawFrame();
                Capture("LastWorker");
                yield return Tap("Role/7");
                Check(Village.people.All(q=>q.Role==Job.Miner && Village.DutyLeft(q)==3000),
                    "Five same-job commitments are possible without special exceptions");
                Debug.Log("TRIAL COMMITMENTS PASS "+checks+" checks, "+Screen.width+" x "+Screen.height);
                yield break;
            }

            if(ShowcasePlayer.Option("-towerProbe"))
            {
                if(ShowcasePlayer.Option("-groveFixture"))
                {
                    Settlement.Start(w,Nation.Grove,Village.east).Save(living.testSlot);
                    Check(living.LoadGame() && Village.nation==Nation.Grove,"Load Grove opening in isolated QA slot");
                    living.SetRate(0);
                }
                yield return DrawFrame(4);
                const Facility tower=Facility.Watchtower;
                yield return Tap("Build");
                yield return Tap("Blueprint/"+(int)tower);
                Check(Village.Locked(tower).Contains("Builder") && hud.Find("Place").key==null,
                    "Tower locked until a Builder is assigned");
                Capture("Tower-NeedsBuilder");
                yield return Tap("CloseBuild");
                yield return Role(1,Job.Lumber);
                yield return Role(2,Job.Lumber);
                yield return Role(3,Job.Harvester);
                yield return Role(4,Job.Builder);
                yield return Tap("Deselect");
                int towerPlot=Enumerable.Range(0,w.n*w.n)
                    .Where(i=>Village.fog[i]>0 && Village.PlotError(i,type:tower)=="")
                    .OrderBy(i=>Village.Taxicab(i,Village.Home+7*d)).First();
                yield return Build(tower,towerPlot);
                int jobId=Village.projects.Last();
                AdvanceTo(()=>Village.jobs[jobId].progress>=470,4500);
                Check(Village.heldWood==95 && !Village.Earned(tower),"No tower bonus while under construction");
                yield return DrawFrame(6);
                Capture("Tower-Frame");
                yield return SaveAndLoad();
                AdvanceTo(()=>Village.Built(tower)==1,1200);
                int visible=Village.fog.Count(b=>b==255);
                Check(Village.Earned(tower) && Village.spentWood==95 && Village.heldWood==0 &&
                    Village.choices.Count==0 && Village.discoveries.Count==0,"Tower paid once with passive observation only");
                focus=w.Pos(towerPlot);
                cam.orthographicSize=6;
                yield return DrawFrame(12);
                Capture("Tower-Finished");
                yield return Tap("Build");
                if(hud.Find("CancelProject").key==null)yield return Tap("Sites");
                NonOverlapping();
                Capture("Tower-Site");
                yield return Tap("CancelProject");
                yield return Tap("CancelProject");
                yield return DrawFrame(4);
                int lost=visible-Village.fog.Count(b=>b==255);
                Check(lost>0 && Village.Built(tower)==0 && Village.Earned(tower) && Village.spentWood==95,
                    "Tower removal retains earned history, restores fog on "+lost+" tiles");
                Village.Validate();
                Debug.Log("TRIAL TOWER PASS "+checks+" checks, "+Screen.width+" x "+Screen.height);
                yield break;
            }
            if(ShowcasePlayer.Option("-campProbe"))
            {
                if(ShowcasePlayer.Option("-groveFixture"))
                {
                    Settlement.Start(w,Nation.Grove,Village.east).Save(living.testSlot);
                    Check(living.LoadGame() && Village.nation==Nation.Grove,"Grove settlement loaded");
                    living.SetRate(0);
                }
                yield return DrawFrame(4);
                Check(homeTag.width>0,"Readable camp on the starting map");
                yield return TapAt(homeTag.center*Scale);
                Check(sheet==Sheet.Camp && !HasPerson && hud.Find("Recruit").key==null &&
                    Village.Quote.reason.Contains("Cottage"),"Select the camp in the world and explain the five-bed limit");
                NonOverlapping();
                Capture("Camp-Opening");
                yield return Tap("Close");
                yield return Role(1,Job.Lumber);
                yield return Role(2,Job.Lumber);
                yield return Role(3,Job.Harvester);
                yield return Role(4,Job.Builder);
                yield return Role(5,Job.Scout);
                int PlotNear(Facility facility,int around)=>Enumerable.Range(0,w.n*w.n)
                    .Where(i=>Village.fog[i]>0 && Village.Taxicab(Village.Home,i)<18 && Village.PlotError(i,type:facility)=="")
                    .OrderBy(i=>Village.Taxicab(i-w.n*2,around)).First();
                yield return Build(Facility.Cottage,PlotNear(Facility.Cottage,Village.Home+6*d));
                yield return TapAt(MapAt(Site(1,78)),MouseButton.Right);
                yield return Tap("Visit");
                int deposit=Site(0,78);
                AdvanceTo(()=>Village.Node(deposit)!=null && Village.ticks>=3000,4000);
                yield return Role(5,Job.Idle);
                yield return Role(2,Job.Miner);
                yield return Tap("Mining/2");
                AdvanceTo(()=>Village.Quote.Allowed && Village.food>=75,6500,false);
                Check(Village.Population==5 && Village.gold==Village.goldDelivered && Village.gold>=40 &&
                    Village.Built(Facility.Cottage)==1,"Five founders raised the full price at the original camp");
                yield return Tap("Camp");
                Check(sheet==Sheet.Camp && hud.Find("Recruit").key!=null,"Camp shortcut with enough stock and housing");
                Capture("Camp-Funded");
                int funds=Village.gold,supply=Village.food;
                yield return Tap("Recruit");
                Check(!Village.order.Active && Village.gold==funds && Village.food==supply,"Price shown before confirmation");
                Capture("Camp-Confirm");
                yield return Tap("Recruit");
                int candidate=Village.order.potential;
                int paidKey=Village.order.key;
                Check(Village.order.Active && Village.gold==funds-40 && Village.food==supply-40 &&
                    Village.FreeBeds==2 && hud.Find("Recruit").key==null,"One confirmed queue and one reserved bed");
                yield return Tap("CancelRecruit");
                yield return Tap("CancelRecruit");
                Check(!Village.order.Active && Village.gold==funds && Village.food==supply &&
                    Village.Quote.potential==candidate,"Refund in full without reroll");
                yield return Tap("Recruit");
                yield return Tap("Recruit");
                Check(Village.order.key!=paidKey && Village.order.Active,"New receipt, same candidate");
                AdvanceTo(()=>Village.order.progress>=300);
                yield return DrawFrame();
                Capture("Camp-Queued");
                yield return Tap("Close");
                yield return SaveAndLoad();
                yield return Tap("Camp");
                Check(Village.order.progress>=300 && Village.order.Active && Village.order.potential==candidate,"Load the same quoted recruit");
                AdvanceTo(()=>Village.paidArrivals==1,1700);
                yield return DrawFrame(4);
                Check(Village.Population==6 && Village.Find(6).bio.potential==candidate &&
                    Village.Find(6).Role==Job.Idle && Village.FreeBeds==2 && residents.ContainsKey(6),
                    "Arrival joins world and roster in the same update");
                yield return Tap("Close");
                yield return Role(6,Job.Lumber);
                AdvanceTo(()=>Village.Find(6).trips>0);
                yield return Tap("Home");
                yield return DrawFrame(5);
                Capture("Camp-NewWorker");
                Check(Village.recruitmentGold==40 && Village.recruitmentFood==40 && Village.GoldBalanced &&
                    Village.FoodBalanced && Village.Find(6).bio.xp>0,"One intake charge and productive work");
                if(ShowcasePlayer.Option("-upgradeProbe"))
                {
                    int anchor=Village.Home;
                    int depot=Village.HomeDoor;
                    Check(Village.SettlementLevel==2 && Village.UpgradeSite==null,
                        "Cottage advanced settlement, no free Keep");
                    yield return Tap("Deselect");
                    yield return Build(Facility.LumberShed,PlotNear(Facility.LumberShed,anchor-6*d));
                    AdvanceTo(()=>Village.Built(Facility.LumberShed)==1,3300);
                    yield return Build(Facility.Watchtower,PlotNear(Facility.Watchtower,anchor+6*w.n));
                    AdvanceTo(()=>Village.SettlementLevel==3 && Village.wood>=360,15000);
                    yield return Tap("Camp");
                    Check(hud.Find("Upgrade").key!=null && Village.UpgradeLock=="" && Village.HomeTier==1,
                        "Two distinct completed types, level 3 upgrade enabled");
                    NonOverlapping();
                    Capture("Keep-Ready");
                    int available=Village.wood;
                    yield return Tap("Upgrade");
                    Check(Village.wood==available && Village.UpgradeSite==null,"Confirm before commitment");
                    yield return Tap("Upgrade");
                    Check(Village.UpgradeSite!=null && Village.heldWood==360 && Village.wood==available-360 &&
                        hud.Find("Upgrade").key==null,"One upgrade and one wood reservation");
                    yield return Tap("CancelUpgrade");
                    yield return Tap("CancelUpgrade");
                    Check(Village.UpgradeSite==null && Village.heldWood==0 && Village.wood==available,"Refund from the camp");
                    yield return Tap("Upgrade");
                    yield return Tap("Upgrade");
                    AdvanceTo(()=>Village.UpgradeSite.progress>=180);
                    yield return Tap("Close");
                    yield return Role(4,Job.Idle);
                    int labor=Village.UpgradeSite.progress;
                    int trade=Village.woodDelivered;
                    AdvanceTo(()=>Village.woodDelivered>trade,2400);
                    Check(labor==Village.UpgradeSite.progress && Village.HomeDoor==depot,"Paused work, open deliveries");
                    yield return SaveAndLoad();
                    yield return Tap("Camp");
                    Check(Village.UpgradeSite.progress==labor && Village.UpgradeSite.owner==0,"Work retained on reload");
                    Capture("Keep-Waiting");
                    yield return Tap("Close");
                    yield return Role(5,Job.Builder);
                    AdvanceTo(()=>Village.UpgradeSite.progress>=650);
                    yield return Tap("Camp");
                    yield return DrawFrame();
                    Capture("Keep-Working");
                    AdvanceTo(()=>Village.HomeTier==2);
                    yield return DrawFrame(6);
                    Check(Village.Home==anchor && Village.HomeDoor==depot && Village.heldWood==0 &&
                        Village.Quote.priceFood==32 && Village.Quote.priceGold==32 &&
                        hud.Find("Upgrade").key==null && hud.Find("CancelUpgrade").key==null && yards.Count==3,
                        "One hub changes tier and price at completion");
                    Capture("Keep-Discount");
                    yield return Tap("Close");
                    yield return Tap("Home");
                    focus=w.Pos(anchor);
                    cam.orthographicSize=7;
                    yield return DrawFrame(12);
                    Capture("Keep-Finished");
                    yield return TapAt(homeTag.center*Scale);
                    Check(sheet==Sheet.Camp && Village.UpgradeSite.complete && Village.GoldBalanced && Village.FoodBalanced,
                        "Upgraded settlement tag opens original entrance");
                    Village.Validate();
                }
                Debug.Log("TRIAL CAMP PASS "+checks+" checks, "+Screen.width+" x "+Screen.height);
                yield break;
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

            // Only the disposable replay starts actors one step before a site.
            // Use the real Crownmere geometry, movement, discovery, HUD and disk.
            int Arrival(int id,string kind)
            {
                int index=Array.FindIndex(w.sites,a=>a.k==kind && (a.x>80)==Village.east);
                var p=Village.Find(id);
                AssertTrial(Village.Issue(id,CivilianOrder.AssignRole,Job.Scout),"fixture profession");
                p.dutyUntil=0; // synthetic veteran Scout positioned one step from this report
                int siteCell=w.Site(w.sites[index]);
                foreach(int direction in new[]{-w.n,1,-1,w.n})
                {
                    int cell=siteCell+2*direction, from=cell+direction;
                    if(Village.MoveCost(cell)<=0 || Village.MoveCost(from)<=0 ||
                        (w.Pos(siteCell)-w.Pos(cell)).sqrMagnitude>=4.4f)continue;
                    p.cell=from;
                    p.work=Work.Exploring;
                    p.route.Clear();
                    p.route.Add(cell);
                    p.cursor=0;
                    p.destination=cell;
                    p.fraction=.98f;
                    Village.UpdateSight();
                    return index;
                }
                throw new InvalidOperationException("No approach to "+kind);
            }

            IEnumerator Reports()
            {
                Clean();
                Village.food=Village.openingSupply=12;
                int camp=Arrival(1,"Refugees"), ruins=Arrival(5,"Ruins");
                living.Select(3);
                yield return DrawFrame();
                Check(!Modal && Village.NextReport==null,"Routine sightings never interrupt the game");
                var eye=cam.transform.position;
                var angle=cam.transform.rotation;
                float zoom=cam.orthographicSize;
                bool CameraFixed()=>eye==cam.transform.position && angle==cam.transform.rotation &&
                    zoom==cam.orthographicSize && living.SelectedId==3;
                living.SetRate(4);
                living.Advance(.25f);
                int firstTick=Village.ticks;
                Check(firstTick==1 && Village.choices.Count==2 && Village.NextReport.site==camp,
                    "4x catch-up stops on the discovery tick with two different Scouts");
                // The keystroke already in flight must not answer the report.
                yield return KeyTap(Key.Enter);
                var a=Village.DecisionAt(camp);
                var b=Village.DecisionAt(ruins);
                Check(ReportActive && shownDecision==a && reportNumber==1 && reportTotal==2 &&
                    a.person==1 && b.person==5 && !a.deferred && !b.deferred && living.Rate==0 &&
                    hud.focus=="Later" && CameraFixed(),"One of two opens automatically, keeps focus and ignores the triggering input");
                var photo=reportViews[b.Id].image;
                Check(reportViews[a.Id].photo && reportViews[b.Id].photo && photo!=reportViews[a.Id].image,
                    "Both distinct field views captured on first contact");
                var quote=Village.WelcomeQuote;
                Check(hud.Find("Choose/0").key==null && quote.stock==12 && quote.Required==60 &&
                    quote.cost==36 && quote.reserve==24 && quote.Reason=="Needs 3 more beds and 48 more food",
                    "Ada, five beds, twelve food and three arrivals, Welcome disabled with exact shortages");
                Capture("Report-Ada");
                yield return TapAt(MapAt(Village.Home));
                yield return TapAt(MapAt(Village.Home),MouseButton.Right);
                foreach(var key in new[]{Key.P,Key.H,Key.F2,Key.F3,Key.Home,Key.Q})yield return KeyTap(key);
                living.Advance(.25f);
                Check(hud.Find("Menu").key==null && shownDecision==a && !a.deferred && Village.ticks==firstTick &&
                    !hidePanels && !hideTags && CameraFixed() && Village.gold==0 && Village.food==12,
                    "Backdrop, minimap, camera and gameplay shortcuts cannot click through the report");
                yield return Tap("Later");
                Check(shownDecision==b && reportNumber==2 && reportTotal==2 && a.deferred &&
                    Village.Find(1).work!=Work.Discovering && Village.Find(5).work==Work.Discovering &&
                    living.Rate==0 && reportViews[b.Id].image==photo,"Two of two retains its original view and the clock stays paused");
                Capture("Report-Ruins");
                string snapshot=Village.Snapshot();
                Check(living.SaveGame() && Settlement.Load(w,living.testSlot).Snapshot()==snapshot,
                    "Save preserves a deferred and a pending report in the same frame");
                yield return KeyTap(Key.Escape);
                yield return DrawFrame(5);
                Check(!Modal && a.deferred && b.deferred && living.Rate==4 && CameraFixed() &&
                    Village.food==12 && Village.gold==0 && Village.ticks>firstTick &&
                    hud.Find("Discovery").key!=null,"Escape releases the Scout and restores 4x without an award");
                living.SetRate(0);
                yield return DrawFrame();
                Check(!Modal && Village.choices.Count==2 && reportViews.Count==2,
                    "Deferred reports do not reopen on subsequent frames");
                yield return Tap("Discovery");
                Check(shownDecision==a && reportViews[a.Id].photo && reportTotal==2,"Inbox reopens the first saved report");
                yield return Tap("ChangeChoice/1");
                Check(shownDecision==b && reportViews[b.Id].image==photo,"Inbox can page to the other saved report");
                yield return Tap("Later");
                Check(!Modal && living.Rate==0 && Village.choices.Count==2,"A previously paused game remains paused");
                Check(living.LoadGame(),"Mixed report queue loads from the isolated slot");
                living.SetRate(0);
                yield return DrawFrame();
                Check(Village.Snapshot()==snapshot && shownDecision?.site==ruins &&
                    Village.DecisionAt(camp).deferred && !reportViews[b.Id].photo && reportViews[b.Id].image,
                    "Loaded pending case opens once with a known-map fallback and no live camera");
                Capture("Report-Reload");
                yield return Tap("Choose/1");
                Check(!Modal && Village.gold==35 && !Village.Resolve(ruins,1) && living.Rate==0 &&
                    Village.choices.Single().site==camp,"Ruins pay once while the other Scout's saved choice persists");
                Check(living.SaveGame(),"Stored the deferred camp alone for both possible outcomes");
                yield return Tap("Discovery");
                yield return Tap("Choose/1");
                Check(Village.gold==35 && Village.food==12 && Village.Population==5 && reportViews.Count==0,
                    "Only a deliberate decline closes the saved camp without payment");

                Check(living.LoadGame(),"Reopen the undecided branch with five residents and twelve food");
                living.SetRate(0);
                yield return DrawFrame();
                yield return Role(1,Job.Idle);
                yield return Role(5,Job.Idle);
                yield return Role(2,Job.Lumber);
                yield return Role(3,Job.Harvester);
                yield return Role(4,Job.Builder);
                int cottage=Enumerable.Range(0,w.n*w.n).Where(i=>Village.fog[i]>0 &&
                    Village.Taxicab(Village.Home,i)<12 && Village.PlotError(i,type:Facility.Cottage)=="")
                    .OrderBy(i=>Village.Taxicab(Village.HomeDoor,i)).First();
                living.TogglePlacement(Facility.Cottage);
                Check(living.PlaceBuilding(cottage),"Cottage proposed during deferral without stock grants");
                AdvanceTo(()=>Village.Capacity==8 && Village.food>=Village.WelcomeQuote.Required,6000,false);
                yield return DrawFrame();
                Check(!Modal && Village.NextReport==null && Village.DecisionAt(camp).deferred &&
                    Village.foodDelivered>0 && Village.Built(Facility.Cottage)==1 &&
                    Village.welcomeSpent==0,"Real Builders, Lumber and food deliveries meet both requirements without committing a decision");
                yield return Tap("Discovery");
                Check(hud.Find("Choose/0").key!=null && shownDecision.site==camp && Village.WelcomeQuote.Allowed,
                    "The same deferred group now has an enabled Welcome button");
                Capture("Report-Ready");
                int before=Village.food;
                yield return Tap("Choose/0");
                Check(Village.food==before-36 && Village.Population==8 && Village.welcomeSpent==36 &&
                    !Village.Resolve(camp,0) && Village.FoodBalanced && residents.Count==8,
                    "Revalidated live cost shared with exactly three arrivals and no second charge");

                // Two explicit fixture actors live only in this throwaway
                // scene. One is outside the current visibility mask.
                Clean();
                Check(!ReportActive && reportViews.Count==0 && Village.choices.Count==0,"A new settlement clears every report view and ID");
                Village.keys=1;
                int tomb=Arrival(1,"Crypt");
                int crypt=w.Site(w.sites[tomb]);
                Transform Defender(int cell,SiteDefender.Arm arm)
                {
                    var guard=WorkshopLibrary.Child(transform,"Trial defender");
                    guard.position=w.Pos(cell);
                    guard.rotation=Quaternion.Euler(0,193,0);
                    guard.gameObject.AddComponent<SiteDefender>().arm=arm;
                    var figure=WorkshopLibrary.Child(guard,"Trial figure");
                    figure.localScale=Vector3.one*1.77f;
                    var model=new Performer(figure,new Costume(arm==SiteDefender.Arm.Archer?"Longbowman":"Swordsman",2,2),true);
                    model.Play(new Workshop.Motion(ActionPose.Idle,.3f));
                    return guard;
                }
                int flank=Village.Find(1).destination==crypt+2?-1:1;
                var sentry=Defender(crypt+2*flank-w.n,SiteDefender.Arm.Swordsman);
                var archer=Defender(crypt-2*flank+w.n,SiteDefender.Arm.Archer);
                for(int z=1;z<=5;z++)for(int x=1;x<=5;x++)
                    Village.fog[crypt+z*w.n-x*flank]=139;
                Village.Tick();
                yield return DrawFrame(4);
                var danger=Village.DecisionAt(tomb);
                Check(shownDecision==danger && Settlement.Limited(danger) && reportViews[danger.Id].photo &&
                    danger.seenSwords==1 && danger.seenBows==0 && reportViews[danger.Id].defenders.Contains("1 swordsman") &&
                    !reportViews[danger.Id].defenders.Contains("archer"),"Partial crypt reports the visible swordsman only");
                Capture("Report-Crypt");
                var original=reportViews[danger.Id].image;
                yield return KeyTap(Key.Escape);
                Check(!ReportActive && Village.keys==1 && !Village.swiftStep && !Village.farSight &&
                    danger.deferred && living.Rate==0,"Escape cannot enter a crypt or consume the key");
                sentry.gameObject.SetActive(false);
                archer.position=w.Pos(crypt+flank-w.n);
                yield return Tap("Person/1");
                yield return Tap("Role/0");
                living.SetRate(1);
                for(int j=0;j<150;j++)living.Advance(Settlement.Step);
                living.SetRate(0);
                yield return Tap("Discovery");
                Check(shownDecision==danger && reportViews[danger.Id].image==original &&
                    danger.seenBows==0 && danger.seenSwords==1 && Village.ticks>danger.observedTick+100,
                    "Moving an unseen defender never changes the earlier observation");
                Capture("Report-Stale");
                Village.keys=0;
                yield return DrawFrame();
                Check(hud.Find("Choose/0").key==null && hud.Find("Choose/1").key==null,
                    "No risk option without a key at confirmation");
                Village.keys=1;
                yield return DrawFrame();
                yield return Tap("Choose/1");
                Check(Village.swiftStep && !Village.farSight && Village.keys==0 && !Village.Resolve(tomb,0) &&
                    reportViews.Count==0 && living.Rate==0,"Deliberate risk spends one key, records one relic and retains pause");
                sentry.gameObject.SetActive(false);
                archer.gameObject.SetActive(false);
                Destroy(sentry.gameObject);
                Destroy(archer.gameObject);

                Clean();
                Arrival(1,"Chest");
                living.SharedClock=true;
                living.SetRate(2);
                living.Advance(.1f);
                yield return DrawFrame(8);
                Check(ReportActive && living.Rate==2 && Village.ticks>2 && Village.gold==0 &&
                    Village.keys==0,"A shared clock continues while a local decision is open");
                yield return Tap("Later");
                living.SharedClock=false;
                Clean();
                yield return DrawFrame();
            }

            yield return Reports();
            if(ShowcasePlayer.Option("-reportsOnly"))
            {
                Debug.Log("TRIAL SCOUT REPORTS PASS "+checks+" checks, "+Screen.width+" x "+Screen.height);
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
            Check(hud.Find("Role/12").key==null,"Reselecting does not bypass the timer");
            yield return Role(2,Job.Harvester);
            Check(living.Selected.Role==Job.Harvester,"Inspector uses shared Harvester control");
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
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.LeftShift));
            yield return DrawFrame();
            yield return TapAt(new Vector2(.5f*Screen.width,.45f*Screen.height),MouseButton.Right);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return DrawFrame();
            Check(sheet==Sheet.Survey,"Shift and right click opens Scout menu");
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
            Check(Village.DutyLeft(Village.Find(3))>0 && Village.DutyLeft(Village.Find(5))>0,
                "Removing the marker preserves both commitments");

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
            yield return Role(3,Job.Harvester);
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
            Check(ReportActive && shownDecision.site==family && reportViews[family+1].photo,
                "Family appears automatically with a real site preview");
            Capture("Family");
            int stockBefore=Village.food;
            yield return Tap("Later");
            Check(Village.DecisionAt(family).deferred && Village.food==stockBefore,"Later keeps all food and people");
            AdvanceTo(()=>Village.food>=60,2500);
            Check(Village.Find(5).Role==Job.Scout,"Scout continues working during a deferral");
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
            yield return Role(7,Job.Harvester);
            yield return Role(8,Job.Lumber);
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
            Check(Village.Find(6).bio.xp>0 && Village.Find(8).bio.xp>0 && Village.Find(7).bio.MethodCredit(Job.Farmer)==0 && Village.Find(7).lifetimeFood>0,
                "Newcomers mine, cut and harvest wild food. No farming XP without a Farm");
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
                "Harvester reports ripeness on the harvest tick  "+Village.Action(Village.Find(7)));
            Capture("Ripe");
            AdvanceTo(()=>Village.people.Any(p=>p.bio.MethodCredit(Job.Farmer)>0),4000);
            yield return Finish(Facility.Granary,f.access);
            yield return Finish(Facility.Excavation,Site(31,83));
            yield return Finish(Facility.TrainingGrounds,Site(27,78));
            yield return Finish(Facility.ArcheryRange,Site(27,85));
            AdvanceTo(()=>Village.wood>=80 && Village.DutyLeft(Village.Find(6))==0 && Village.DutyLeft(Village.Find(8))==0,5000);
            Check(Village.completedProjects==7 && Village.stores.Count==4 && Village.Find(7).lifetimeFood>0,
                "All seven buildings through normal controls and Harvester deliveries");
            foreach(int id in new[]{6,8})
            {
                listStart=listLimit;
                yield return DrawFrame();
                yield return Tap("Person/"+id);
                yield return Tap("Training");
                Capture("Training-"+id);
                yield return Tap(id==6?"Course/8":"Course/9");
                Check(sheet==Sheet.Promotion && !Village.Find(id).Enrolled && living.Rate==0,"Review inheritance before payment "+id);
                Capture("Inheritance-"+id);
                yield return Tap("BeginTraining");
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
            Check(hud.Find("Role/12").key==null && Village.Find(8).bio.history.Contains(Job.Archer) &&
                !Village.Issue(8,CivilianOrder.AssignRole,Job.Harvester),"Graduate stays on reserve with history");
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
                Check(ReportActive && shownDecision.site==site && reportViews[site+1].photo,
                    kind+" opens automatically with a real site preview");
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
