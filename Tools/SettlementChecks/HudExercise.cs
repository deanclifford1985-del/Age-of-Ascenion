#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// Compile in a disposable Windows test copy alongside HudResolution.cs.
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
    // Some Windows capture frames can be longer than a full Input System
    // update. Consume the queued device events exactly once before Survey,
    // regardless of the frame rate. This component is absent from releases.
    [DefaultExecutionOrder(-10000)]
    public sealed class HudExercise : MonoBehaviour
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
        static void ExerciseHud()
        {
            if(!ShowcasePlayer.Option("-hudExercise"))return;
            var camp=UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            var view=camp.GetComponent<Survey>();
            view.preferencePrefix="UIReview.Crownmere.HUD.";
            view.scalePercent=0;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=60;
            view.StartCoroutine(Guard(FlattenUi(view.PlayHud()),true));
        }

        // A nested input assertion must reach the trial's exception handler.
        static IEnumerator FlattenUi(IEnumerator root)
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

        // Let only the Input System's test devices drive this disposable
        // player. Physical mouse movement must not take Mouse.current in
        // the middle of a synthesized click. Leave the platform devices on.
        static void TrialDevices()
        {
            foreach(var device in InputSystem.devices.ToArray())
                if(device.native && (device is Mouse || device is Keyboard))
                    InputSystem.DisableDevice(device,keepSendingEvents:true);
        }

        IEnumerator PlayHud()
        {
            yield return null;
            using var audit=new RenderTrial("Interactions");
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
                Destroy(pic);
                var labels=GetComponentsInChildren<Text>().Where(t=>t.text.EndsWith("…")).Select(t=>t.text).ToArray();
                File.AppendAllText(Path.Combine(audit.folder,"Views.txt"),name+"  "+hud.Minimum+" px  |  "+string.Join("  /  ",labels)+"\n");
                AssertTrial(hud.Minimum>=14,"font floor at "+name);
                AssertTrial(labels.All(label=>name.StartsWith("Long") && label.StartsWith("Ellow")),"unexpected abbreviation at "+name+": "+string.Join(", ",labels));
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
            IEnumerator Wheel(Vector2 point,int direction)
            {
                InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(point.x,Screen.height-point.y),scroll=new Vector2(0,direction*120)});
                yield return DrawFrame();
            }
            void AdvanceTo(Func<bool> done,int limit=2000,bool resolve=true)
            {
                living.SetRate(1);
                for(int j=0;j<limit && !done();j++)
                {
                    living.Advance(Settlement.Step);
                    if(resolve)Answer();
                }
                living.SetRate(0);
                AssertTrial(done(),"timeout at tick "+Village.ticks+" for "+living.Selected?.Name+" "+living.Selected?.work);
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
            bool small=ShowcasePlayer.Option("-hudSmall");
            if(ShowcasePlayer.Option("-hudWide"))yield return HudResolution.Apply(3440,1440);
            else if(!small)yield return HudResolution.Apply(1920,1080);
            if(ShowcasePlayer.Option("-hudResume"))
            {
                Check(scalePercent==110 && originalFaces,"Preferences retained across Windows launches");
                PlayerPrefs.DeleteKey(ScaleKey);
                PlayerPrefs.DeleteKey(FacesKey);
                PlayerPrefs.Save();
                yield break;
            }
            PlayerPrefs.DeleteKey(ScaleKey);
            PlayerPrefs.DeleteKey(FacesKey);
            scalePercent=0;
            yield return DrawFrame();
            Check(scalePercent==90 && !originalFaces,"Default 90 percent and illustrated founders");
            Check(Village.Population==5 && Village.people.All(p=>p.Role==Job.Idle && p.bio.xp==0),"Exactly five idle settlers before any assignment");
            if(living.WagonScenario)
            {
                Check(Village.wagon && buildOpen && hud.Find("Role/1").key==null,"Wagon starts with professions locked");
                NonOverlapping();
                Capture("Wagon");
                yield return Tap("Found");
                Check(Village.deploymentTicks>0 && !Village.founded,"Found camp starts unpacking");
                AdvanceTo(()=>Village.founded);
                yield return DrawFrame();
                Check(!Village.wagon && Village.stores[0].active && hud.Find("Role/1").key!=null,"Unpacking opens the store and role selector");
                if(buildOpen)yield return Tap("CloseBuild");
            }
            if(living.TrainingScenario)
            {
                yield return Tap("Training");
                yield return Tap("Course/8");
                yield return Tap("BeginTraining");
                Check(living.Selected.Enrolled && hud.Find("CancelCourse").key!=null,"Start a course");
                yield return Tap("CancelCourse");
                Check(!living.Selected.Enrolled,"Cancel a course");
                yield return Tap("Course/9");
                yield return Tap("BeginTraining");
                AdvanceTo(()=>living.Selected.Role==Job.Archer);
                yield return DrawFrame();
                Check(!living.Selected.Enrolled && living.Selected.Military,"Automatic training completion");
                NonOverlapping();
                Capture("Training");
                yield return Tap("Close");
                Check(hud.Find("Role/1").key==null && living.Selected.Military,"Reserve duty blocks civilian professions");
                yield break;
            }
            if(living.WagonScenario)yield break;
            Check(Village.founded && !Village.wagon && living.SelectedId==1,"Founded camp and first resident selected");
            yield return Tap("Speed/4");
            Check(living.Rate==4,"Speed 4x");
            yield return Tap("Pause");
            int stopped=Village.ticks;
            yield return DrawFrame(8);
            Check(living.Rate==0 && Village.ticks==stopped,"Pause stops the simulation");
            yield return KeyTap(Key.P);
            Check(living.Rate==4,"P resumes the previous rate");
            yield return Tap("Speed/2");
            Check(living.Rate==2,"Speed 2x");
            yield return Tap("Speed/1");
            Check(living.Rate==1,"Speed 1x");
            yield return Tap("Pause");
            yield return Tap("Fold");
            Check(rosterFolded && hud.Find("Person/2").key==null,"Roster hides individual controls");
            yield return Tap("Deselect");
            Check(!HasPerson && !follow && !halo.gameObject.activeSelf && hud.Find("Role/1").key==null && !hud.panels.Exists(p=>p.key=="Selected"),"Deselect removes command dock and ring");
            Capture("Unselected");
            yield return Tap("Fold");
            yield return Tap("Person/2");
            Check(living.SelectedId==2 && HasPerson,"Roster selection by persistent ID");
            yield return Tap("Follow");
            Check(follow,"Follow selected resident");
            yield return Tap("Home");
            Vector3 origin=focus;
            yield return TapAt(hudMap.center*hud.U);
            Check(!follow && (focus-origin).magnitude>20 && living.SelectedId==2,"Minimap pans the camera only");
            yield return Tap("Home");
            Check((focus-origin).sqrMagnitude<.01f,"Center on camp");
            float zoom=cam.orthographicSize;
            yield return Wheel(At("Person/2"),1);
            Check(cam.orthographicSize==zoom,"Roster scroll does not zoom");
            yield return TapAt(At("Role/4"),MouseButton.Left,At("Role/3"));
            Check(living.Selected.Role==Job.Idle,"Releasing over a different role cancels the press");
            yield return Tap("Menu");
            Check(sheet==Sheet.Menu,"Dedicated settlement menu");
            yield return Wheel(new Vector2(Screen.width-20,Screen.height-115),1);
            Check(cam.orthographicSize==zoom,"Modal scroll does not zoom");
            yield return TapAt(hudMap.center*hud.U);
            Check(!Modal && (focus-origin).sqrMagnitude<.01f && living.SelectedId==2,"Modal backdrop absorbs minimap click");
            yield return Tap("Menu");
            foreach(int v in small?new[]{90,100,110,85}:new[]{85,100,110,90})
            {
                yield return Tap("Scale/"+v);
                Check(hud.Percent==v && PlayerPrefs.GetInt(ScaleKey)==v && cam.orthographicSize==zoom && (focus-origin).sqrMagnitude<.01f,"UI scale "+v+" saved without camera changes");
                NonOverlapping();
            }
            yield return Tap("Portraits");
            Check(originalFaces && PlayerPrefs.GetInt(FacesKey)==1,"Original founder option");
            yield return KeyTap(Key.Escape);
            Capture("OriginalPortraits");
            yield return Tap("Menu");
            yield return Tap("Portraits");
            yield return Tap("Close");
            yield return KeyTap(Key.F3);
            Check(sheet==Sheet.Details,"Developer details on F3");
            yield return Tap("Trace");
            Check(sheet==Sheet.OrdersLog && diagnosticLog,"Detailed planning log only on request");
            yield return KeyTap(Key.Escape);
            yield return KeyTap(Key.F2);
            Check(!hud.Visible && hidePanels,"F2 hides interface");
            yield return KeyTap(Key.F2);
            Check(hud.Visible && !hidePanels,"F2 restores interface");
            yield return KeyTap(Key.Tab);
            Check(hud.focus=="Pause","Keyboard focuses first visible button");
            yield return KeyTap(Key.Enter);
            Check(living.Rate==1,"Keyboard activates focused button");
            yield return KeyTap(Key.P);
            yield return KeyTap(Key.Escape);
            Check(living.Rate==0 && hud.focus=="" && living.SelectedId==2,"Escape clears focus before deselection");
            yield return KeyTap(Key.Escape);
            Check(!HasPerson,"Escape deselects after all layers close");
            var nameplate=residents[1].label;
            Check(nameplate.width>0,"A visible nameplate");
            yield return TapAt(nameplate.center*Scale);
            Check(living.SelectedId==1,"Click a person by world label");
            yield return KeyTap(Key.L);
            var body=residents[3].body;
            yield return TapAt(ToUI(body.position+Vector3.up*body.localScale.x)*Scale);
            Check(hideTags && living.SelectedId==3,"World body selection without labels");
            yield return KeyTap(Key.L);
            for(int i=0;i<4;i++)yield return Wheel(new Vector2(Screen.width*.48f,Screen.height*.42f),-1);
            if(cam.orthographicSize<=18)yield return Wheel(new Vector2(Screen.width*.48f,Screen.height*.42f),-1);
            yield return DrawFrame();
            Check(cam.orthographicSize>18 && residents[4].label.width>0,"Strategic zoom has clickable shields");
            yield return TapAt(residents[4].label.center*Scale);
            Check(living.SelectedId==4,"Click a strategic shield");
            Capture("Strategic");
            yield return Tap("Menu");
            yield return Tap("Reset");
            Check(confirmation=="Reset" && Village.ticks>0,"First reset click only asks for confirmation");
            yield return KeyTap(Key.Escape);
            Check(sheet==Sheet.Menu && confirmation=="","Escape dismisses the confirmation first");
            yield return Tap("Reset");
            yield return Tap("Reset");
            living.SetRate(0);
            yield return DrawFrame();
            Check(!Modal && living.SelectedId==1 && Village.Population==5 && Village.people.All(p=>p.Role==Job.Idle),"Confirmed reset restores five founders");
            var roles=new[]{Job.Lumber,Job.Lumber,Job.Harvester,Job.Builder,Job.Scout};
            var portraits=Village.people.Select(p=>residents[p.Id].portrait).ToArray();
            int changed=0;
            living.Changed+=(id,job)=>changed++;
            for(int i=0;i<5;i++)
            {
                yield return Tap("Person/"+(i+1));
                yield return Tap("Role/"+(int)roles[i]);
                Check(living.Selected.Role==roles[i] && living.SelectedId==i+1 && residents[i+1].dressed==roles[i] &&
                    residents[i+1].portrait==portraits[i] && FaceKey(i+1)==living.Selected.Name,"Roster to dock and stable portrait for "+living.Selected.Name);
            }
            yield return Tap("Role/4");
            Check(changed==5,"Exactly one change event per new assignment");
            string initial=Village.Snapshot();
            yield return TapAt(hudMap.center*hud.U,MouseButton.Right);
            foreach(var person in Village.people)
            foreach(CivilianOrder command in Enum.GetValues(typeof(CivilianOrder)))
                if(command!=CivilianOrder.AssignRole)AssertTrial(!Village.Issue(person.Id,command),"targetless commands rejected");
            Check(!Modal && initial!=Village.Snapshot() && living.Selected.work==Work.Moving,
                "Minimap right click moves the selected Scout immediately");
            yield return Tap("Autonomous");
            if(living.Review!=null)
            {
                Check(living.Review.east==Village.east,"First Play bank agrees with map");
                yield return KeyTap(Key.F8);
                Check(living.Feedback.Contains("Local notes saved"),"First play report produced locally");
            }
            yield return Tap("Person/1");
            var ada=living.Selected;
            AdvanceTo(()=>ada.load>0);
            yield return DrawFrame();
            int load=ada.load,batch=ada.batch,prior=ada.bio.xp,woodBefore=ada.lifetimeWood;
            Check(ada.cargo==Goods.Wood && batch>ada.lastPaid && ada.bio.xp==0 && Village.wood==Village.woodDelivered,"Carried wood awards no production or XP");
            // Recreate pre-timer cargo to exercise the historic two-unfunded-site budget.
            // The independent -dutyProbe changes jobs with cargo after 300 real simulation seconds.
            Check(hud.Find("Role/0").key==null && Village.DutyLeft(ada)>0,"First delivery is still committed");
            ada.dutyUntil=0;
            yield return DrawFrame();
            yield return Tap("Menu");
            yield return Tap("Save");
            Check(File.Exists(living.testSlot) && Settlement.Load(w,living.testSlot).Snapshot()==Village.Snapshot(),"Save through menu to isolated slot");
            yield return Tap("Close");
            yield return Tap("Role/0");
            Check(ada.load==load && ada.batch==batch && ada.Role==Job.Idle && ada.bio.history.Last()==Job.Idle,"Reassignment preserves in-flight batch and career");
            AdvanceTo(()=>ada.load==0);
            yield return DrawFrame();
            Check(ada.lastPaid==batch && ada.lifetimeWood==woodBefore+load && ada.bio.xp==prior+load*2 &&
                ada.bio.training[(int)Job.Lumber]==load*2 && ada.bio.training[0]==0,"Deposit credits previous trade once after reassignment");
            int reward=ada.bio.xp;
            yield return Tap("Menu");
            yield return Tap("Load");
            Check(confirmation=="Load" && ada.load==0,"Load asks for confirmation without mutating play");
            yield return Tap("Load");
            living.SetRate(0);
            yield return DrawFrame();
            ada=Village.Find(1);
            Check(!Modal && ada.load==load && ada.batch==batch && ada.Role==Job.Lumber && ada.bio.xp==prior,"Load restores the original cargo and experience");
            yield return Tap("Role/0");
            AdvanceTo(()=>ada.load==0);
            int delivered=Village.ticks;
            AdvanceTo(()=>Village.ticks>=delivered+32);
            Check(ada.lastPaid==batch && ada.bio.xp==reward && ada.lifetimeWood==woodBefore+load && ada.trips==1,"Reloaded cargo cannot pay twice");
            yield return Tap("Role/1");
            Check(ada.bio.xp==reward && ada.bio.training[1]==reward && ada.bio.history.Last()==Job.Lumber,"Rejoining the trade retains earned XP");
            AdvanceTo(()=>Village.wood>=24 && Village.foodDelivered>0);
            yield return DrawFrame();
            Check(Village.woodDelivered==Village.wood && Village.FoodBalanced && Village.discovered>0,"Only delivered wood and food reach stores");
            yield return Tap("Career");
            Check(sheet==Sheet.Career && careerTab==0,"Open character overview and proficiency");
            yield return Tap("CareerTab/3");
            Check(careerTab==3 && hud.Find("Skill/13").key!=null && hud.Find("Skill/12").key!=null &&
                hud.Find("Skill/5").key!=null && hud.Find("Skill/2").key!=null && hud.Find("Skill/6").key!=null,
                "All four specialties and main Harvesting rank");
            Capture("JobSkills");
            yield return Tap("CareerTab/1");
            Check(careerTab==1 && ada.lifetimeWood>0,"View history and lifetime accomplishments");
            yield return Tap("CareerTab/2");
            Hero oldPath=ada.bio.preference;
            yield return Tap("NextPath");
            Check(ada.bio.preference!=oldPath && ada.bio.title==Hero.None && ada.bio.stars==0,"Cycle preferred path without granting a title or rank");
            yield return Tap("Nominate");
            Check(ada.bio.nominated && ada.bio.title==Hero.None,"Nominate separately from eligibility");
            yield return Tap("Nominate");
            Check(!ada.bio.nominated,"Withdraw nomination");
            yield return KeyTap(Key.Escape);
            yield return Tap("Compare");
            yield return Tap("Sort/7");
            yield return Tap("Filter/7");
            yield return Tap("Option/80");
            Check(roster.minimum[7]==80 && roster.rows.All(a=>a.person.bio.potential>=80),"Sort and filter on Potential");
            yield return Tap("ClearFilters");
            yield return Tap("Filter/1");
            yield return Tap("Option/1");
            Check(roster.rows.Count==2 && roster.rows.All(a=>a.person.Role==Job.Lumber),"Filter by role");
            yield return Tap("Filter/9");
            yield return Tap("Option/4");
            Check(roster.trade==Job.Scout && roster.rows.Count==2,"Compare prior profession");
            yield return Tap("Inspect/2");
            Check(living.SelectedId==2 && !Modal,"Inspect filtered row by persistent ID");
            yield return Tap("Log");
            Check(sheet==Sheet.OrdersLog && !diagnosticLog && !GetComponentsInChildren<Text>().Any(t=>t.text.Contains("INT ") || t.text.Contains(", cost ")),"Player log hides planning costs");
            if(hud.Find("Journal/1").key!=null)
            {
                yield return Tap("Journal/1");
                Check(journalPage==1,"Page the activity log");
            }
            yield return KeyTap(Key.Escape);
            yield return Tap("Person/4");
            yield return Tap("Build");
            yield return Tap("Place");
            Check(living.Placing && !buildOpen,"Place mode begins only through the drawer");
            int budget=Village.wood;
            yield return TapAt(new Vector2(500,40));
            Check(Village.wood==budget && living.Placing && Village.projects.Count==0,"Header click cannot place a structure");
            yield return KeyTap(Key.Escape);
            Check(!living.Placing && living.SelectedId==4,"Escape cancels placement first");
            Vector2 Ground(int cell)=>ToUI(w.Pos(cell))*Scale;
            int Plot(int z)=>Village.east?w.ID(146,160-z):w.ID(14,z);
            int site=Plot(80);
            if(Village.PlotError(site)!="")site=Plot(81);
            AssertTrial(Village.PlotError(site)=="","test site available "+Village.PlotError(site));
            yield return Tap("Build");
            yield return Tap("Place");
            yield return TapAt(Ground(Village.Home));
            Check(living.Placing && Village.projects.Count==0 && Village.wood==budget,"Invalid plot spends nothing");
            yield return TapAt(Ground(site));
            Check(!living.Placing && Village.projects.Count==1 && ActiveProject(0).cell==site &&
                Village.wood==budget-24 && Village.heldWood==24 && Village.spentWood==0,"Exactly 24 wood reserved once");
            yield return Tap("Build");
            living.Notice("");
            yield return DrawFrame();
            NonOverlapping();
            Capture("Reservation");
            yield return Tap("Catalog");
            yield return Tap("Place");
            int otherSite=-1;
            for(int z=75;z<=87 && otherSite<0;z++)
            for(int x=12;x<=28;x++)
            {
                int at=Village.east?w.ID(160-x,160-z):w.ID(x,z);
                Vector2 spot=Ground(at);
                if(spot.y<185 || spot.y>Screen.height-180 || spot.x<330 || spot.x>Screen.width-340 ||
                    hud.Blocks(spot) || Village.PlotError(at)!="" || Pick(new Vector2(spot.x,Screen.height-spot.y))!=at)continue;
                otherSite=at;
                break;
            }
            AssertTrial(otherSite>=0,"second valid site");
            yield return TapAt(Ground(otherSite));
            yield return Tap("Build");
            Check(ActiveProject(0).cell==otherSite && Village.wood==budget-24 && Village.heldWood==24,
                "Second unfunded blueprint never subtracts the first reserve");
            yield return Tap("PreviousSite");
            Check(ActiveProject(0).cell==site,"Previous site reaches funded blueprint");
            yield return Tap("NextSite");
            Check(ActiveProject(0).cell==otherSite,"Next site returns to unfunded blueprint");
            yield return Tap("CancelProject");
            yield return Tap("CancelProject");
            Check(ActiveProject(0).cell==site && Village.heldWood==24 && Village.wood==budget-24,"Unfunded cancellation releases no stock");
            yield return Tap("CancelProject");
            Check(confirmProject>=0 && Village.heldWood==24 && Village.wood==budget-24,"First cancellation preserves reserve");
            yield return Tap("CancelProject");
            Check(Village.heldWood==0 && Village.wood==budget && hud.Find("CancelProject").key==null,"Confirmation returns 24 wood once");
            yield return Tap("Place");
            yield return TapAt(Ground(site));
            var ticket=ActiveProject(0);
            Check(ticket!=null && ticket.paid==24 && Village.wood==budget-24 && Village.heldWood==24,"Second placement uses only the returned reserve");
            AdvanceTo(()=>ticket.progress>=Settlement.BuildUnits/3);
            yield return DrawFrame();
            yield return Tap("Build");
            living.Notice("");
            yield return DrawFrame();
            NonOverlapping();
            Check(ticket.owner==4 && !ticket.complete && ticket.progress>0,"Automatic Builder claims and progresses");
            Capture("Construction");
            yield return Tap("ViewSite");
            Check(!buildOpen && (focus-w.Pos(site)).sqrMagnitude<.01f,"View site moves only the camera");
            yield return Tap("Home");
            AdvanceTo(()=>ticket.complete);
            yield return DrawFrame();
            Check(Village.heldWood==0 && Village.spentWood==24 && Village.wood==Village.woodDelivered-24 &&
                Village.stores.Count==2 && Village.stores[1].active && Village.Find(4).bio.xp>0,"Completed shed opens storage and charges only once");
            AdvanceTo(()=>Village.people.Any(p=>p.load>0 && p.store==Village.stores[1].id));
            yield return DrawFrame();
            var carrier=Village.people.First(p=>p.load>0 && p.store==Village.stores[1].id);
            int reroute=carrier.batch;
            yield return Tap("Build");
            Capture("Storage");
            yield return Tap("CancelProject");
            yield return Tap("CancelProject");
            Check(!Village.stores[1].active && Village.heldWood==0 && Village.spentWood==24 && carrier.load>0,"Storage removal keeps cargo, with no refund of spent cost");
            yield return Tap("CloseBuild");
            AdvanceTo(()=>carrier.lastPaid==reroute);
            Check(carrier.load==0 && Village.wood==Village.woodDelivered-24,"Rerouted delivery reaches camp");
            AdvanceTo(()=>Village.Find(1).bio.Level>=2);
            yield return DrawFrame();
            yield return Tap("Person/1");
            yield return Tap("Career");
            Check(ada.bio.Level>1 && ada.bio.Skill(Job.Lumber)>0,"Productive work advances level and skill");
            Capture("Progression");
            yield return Tap("CareerTab/1");
            Capture("Lifetime");
            yield return Tap("CareerTab/2");
            if(ada.bio.preference!=Hero.Michael)yield return Tap("NextPath");
            Check(GetComponentsInChildren<Text>().Any(t=>t.text=="Legendary Hero") && ada.bio.preference==Hero.Michael,
                "Legendary eligibility uses the preferred path");
            Capture("Eligibility");
            yield return Tap("Close");
            yield return Tap("Menu");
            yield return Tap("Reset");
            yield return Tap("Reset");
            living.SetRate(0);
            yield return DrawFrame();
            yield return Tap("Person/4");
            yield return Tap("Role/3");
            yield return Tap("Build");
            yield return Tap("Place");
            yield return TapAt(Ground(Plot(80)));
            int start=Village.ticks;
            AdvanceTo(()=>Village.ticks>=start+25);
            yield return DrawFrame();
            Check(StatusOf(Village.Find(4))==WorkerState.Blocked && Village.heldWood==0 && ActiveProject(0).paid==0,"Unfunded blueprint reports a blocked Builder");
            living.Notice("");
            yield return DrawFrame();
            Capture("Blocked");
            foreach(int id in new[]{2,5})
            {
                yield return Tap("Person/"+id);
                yield return Tap("Role/4");
            }
            int known=Village.discovered;
            AdvanceTo(()=>Village.Find(2).work==Work.Exploring && Village.Find(5).work==Work.Exploring,500,false);
            Check(Village.Find(2).destination!=Village.Find(5).destination,"Two autonomous Scouts choose separate destinations");
            AdvanceTo(()=>Village.choices.Count>0,4000,false);
            var choice=Village.choices[0];
            Check(Village.discovered>known,"Fog opens through autonomous exploration");
            yield return DrawFrame();
            Check(ReportActive && shownDecision==choice && living.Rate==0,"New encounter opens an automatic paused report");
            yield return Tap("Later");
            Check(choice.deferred && !Modal && hud.Find("Discovery").key!=null,"Deferred report remains in the inbox");
            yield return Tap("Menu");
            yield return Tap("Scale/110");
            yield return Tap("Close");
            yield return Tap("Build");
            NonOverlapping();
            Capture("CompetingPanels");
            yield return Tap("CloseBuild");
            yield return Tap("Discovery");
            Check(sheet==Sheet.Discovery && shownDecision==choice,"Choice opens on demand");
            Capture("Discovery");
            yield return KeyTap(Key.Escape);
            Check(Village.choices.Contains(choice) && !Modal,"Escape preserves unresolved discovery");
            yield return Tap("Discovery");
            yield return Tap(choice.kind=="Refugees"?"Choose/1":"Choose/0");
            Check(!Modal && !Village.choices.Contains(choice) && Village.discoveries.Contains(choice.site),"Choice records the site and returns to settlement");
            AdvanceTo(()=>Village.Find(choice.person).work==Work.Exploring);
            Check(Village.Find(choice.person).Role==Job.Scout,"Scout resumes independently");
            yield return Tap("Menu");
            yield return Tap("Reset");
            yield return Tap("Reset");
            living.SetRate(0);
            yield return DrawFrame();
            Village.rules.campCapacity=12; // Twelve-person roster scroll fixture.
            int newcomers=0;
            foreach(string name in new[]{"Ellowen the Cartographer of the Western Marches","Fenna","Hollis","Eamon","Orla","Kieran","Mae"})
            {
                AssertTrial(Village.TryAdmit(++newcomers,name,false,out int id) && id==newcomers+5,"test admission "+newcomers);
            }
            yield return DrawFrame();
            var best=Village.Find(12).bio;
            foreach(var trade in Trades.Skip(1).Concat(Career.Methods))
                best.Contribute(trade,1000,Village.council,900000);
            string untouched=Village.Snapshot();
            int selectedBefore=living.SelectedId;
            yield return DrawFrame();
            foreach(var trade in Trades.Skip(1))
            {
                string rank="Rank/"+(int)trade;
                var point=At(rank);
                InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(point.x,Screen.height-point.y)});
                yield return DrawFrame();
                Check(hud.tip.Contains(TradeLabel(trade)) && hud.tip.Contains("Natural") &&
                    hud.tip.Contains("Practice") && hud.tip.Contains("XP"),"Rank hover explains "+trade);
                yield return KeyTap(Key.PageDown);
                yield return Tap(rank);
                Check(ranking.trade==trade && ranking.rows[0].person.Id==12 && hud.Find("Person/12").key!=null &&
                    listStart==0 && selectedBefore==living.SelectedId && Village.Snapshot()==untouched,
                    "Find a page-two expert without reassignment or selection change for "+trade);
                NonOverlapping();
                if(trade==Job.Harvester)
                {
                    foreach(var method in Career.Methods)
                    {
                        yield return Tap("Methods");
                        NonOverlapping();
                        yield return Tap("Rank/"+(int)method);
                        Check(ranking.trade==method && ranking.rows[0].person.Id==12 && Village.Snapshot()==untouched,
                            "Method rank for "+method);
                    }
                    yield return Tap(rank);
                }
                yield return Tap(rank);
                Check(!ranking.Active && ranking.rows[0].person.Id==1 && listStart==0,"Toggle "+trade+" back to normal order");
            }
            hud.focus="Fold";
            yield return KeyTap(Key.Tab);
            Check(hud.focus=="Rank/3" && hud.tip.Contains("Intelligence"),"Keyboard job formula and attribute labels");
            yield return KeyTap(Key.Enter);
            Check(ranking.trade==Job.Builder && Village.Snapshot()==untouched,"Keyboard ranking works");
            yield return KeyTap(Key.Enter);
            hud.focus="";
            yield return DrawFrame();
            Check(Village.Population==12 && listLimit>0 && hud.Find("Person/12").key==null,"Larger population creates a bounded roster");
            yield return Wheel(hudList.center*hud.U,-1);
            Check(listStart==1 && hud.Find("Person/6").key!=null && cam.orthographicSize==9,"Scroll a row, preserve camera zoom");
            yield return Tap("Person/6");
            Check(living.SelectedId==6,"Select a long name in the scrolled roster");
            NonOverlapping();
            Capture("LongName");
            yield return Tap("Career");
            Check(GetComponentsInChildren<Text>().Any(t=>t.text==Village.Find(6).Name),"Career shows full name for shortened roster rows");
            Capture("LongCareer");
            yield return Tap("Close");
            yield return KeyTap(Key.PageDown);
            yield return KeyTap(Key.PageDown);
            Check(listStart==listLimit && hud.Find("Person/12").key!=null,"Page to the last resident");
            yield return Tap("Person/12");
            yield return Tap("Role/12");
            Check(Village.Find(12).Role==Job.Harvester && Village.Find(2).Role==Job.Idle,"Offscreen row and repeated portrait remain distinct by ID");
            yield return Tap("Compare");
            yield return Tap("RosterPage/1");
            Check(rosterPage==1 && roster.rows.Count==12,"Expanded comparison pages");
            NonOverlapping();
            yield return Tap("Close");
            // Reproduce the progression suite's threshold fixture after the real
            // settlement playthrough. No authored titles or offers here.
            yield return Tap("Menu");
            yield return Tap("Reset");
            yield return Tap("Reset");
            living.SetRate(0);
            yield return DrawFrame();
            var identity=residents[1].portrait;
            var bio=Village.Find(1).bio;
            yield return Tap("Role/1");bio.Contribute(Job.Lumber,110,Village.council);
            foreach(var role in new[]{Job.Harvester,Job.Builder,Job.Scout})
            {
                // Historic eligibility fixture uses accrued records for three completed careers.
                Village.Find(1).dutyUntil=0;
                yield return DrawFrame();
                yield return Tap("Role/"+(int)role);
                if(role==Job.Scout)bio.Survey(648,Village.council);
                else bio.Contribute(role==Job.Harvester?Job.Gatherer:Job.Builder,54,Village.council);
            }
            yield return Tap("Career");
            yield return Tap("CareerTab/2");
            yield return Tap("Nominate");
            yield return Tap("Close");
            foreach(var type in new[]{"Berries","Chest","Fish"})Village.council.Record(bio,Deed.Discovery,type,Village.clock);
            bio.Contribute(Job.Scout,1800,Village.council,360000);
            yield return DrawFrame();
            Check(bio.offer==Hero.Mira && hud.Find("Offer").key!=null,"Threshold fixture produces a real council offer");
            yield return Tap("Offer");
            Check(careerTab==2 && sheet==Sheet.Career && hud.Find("Accept").key!=null,"Offer opens the matching career");
            Capture("HeroOffer");
            Village.Save(living.testSlot);
            string offerSnapshot=Village.Snapshot();
            int savedTick=Village.ticks,savedXp=bio.xp;
            bool exactRestore=false;
            // Load resumes the clock at 1x. Record the instant of replacement
            // independently of rendering delays between input frames.
            void ObserveRestore() => exactRestore=Village.Snapshot()==offerSnapshot;
            living.Replaced+=ObserveRestore;
            yield return Tap("Decline");
            Check(bio.title==Hero.None && bio.checks[0].declined,"Declining records the check");
            yield return Tap("Close");
            yield return Tap("Menu");
            yield return Tap("Load");
            if(ShowcasePlayer.Option("-delayedLoad"))Application.targetFrameRate=12;
            yield return Tap("Load");
            living.SetRate(0);
            living.Replaced-=ObserveRestore;
            Application.targetFrameRate=60;
            yield return DrawFrame();
            var restored=Village.Find(1);
            int pausedXp=restored.bio.xp;
            string delta=$"Restore tick {savedTick} and {savedXp} XP. Paused at tick {Village.ticks} and {pausedXp} XP.";
            Debug.Log("TRIAL "+delta);
            File.AppendAllText(report,"INFO   "+delta+"\n");
            Check(exactRestore,"Saved snapshot matches at load before the resumed clock advances");
            Check(restored.bio.offer==Hero.Mira,"Saved offer survives reload");
            var replay=Settlement.Restore(Village.Map,offerSnapshot);
            for(int t=savedTick;t<Village.ticks;t++)replay.Tick();
            Check(replay.Snapshot()==Village.Snapshot(),"Independent replay matches all state including XP over the resumed ticks");
            yield return Tap("Offer");
            yield return Tap("Accept");
            var hero=Village.Find(1);
            Check(hero.bio.title==Hero.Mira && hud.Find("Accept").key==null,"Accepting a title closes the offer exactly once");
            Check(hero.Id==1 && hero==restored && residents[1].portrait==identity,"The same person and portrait hold the title");
            Check(hero.bio.xp==pausedXp && hero.bio.stars==0,"Accepting a title preserves XP and command rank");
            yield return Tap("Close");
            yield return Tap("Menu");
            yield return Tap("Portraits");
            Check(originalFaces && PlayerPrefs.GetInt(ScaleKey)==110,"Alternative portraits and 110 percent saved for relaunch");
            Debug.Log("TRIAL HUD interaction checks "+checks);
        }
    }
}
#endif
