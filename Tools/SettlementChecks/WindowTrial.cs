#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// For disposable builds only. -firstPlay [-east] -reviewTrial checks the bank
// without a display. -firstPlay [-east] -screenTrial uses the normal camera,
// IMGUI and swap chain. No OS input is generated and focus is never forced.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Ascension.Settlers;
using Ascension.Workshop;
using static Ascension.Workshop.RenderTrial;

namespace Ascension
{
    public partial class Survey
    {
        static double beforeScene,afterScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void WindowStart() => beforeScene = Clock;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RunWindowTest()
        {
            afterScene = Clock;
            bool display = ShowcasePlayer.Option("-screenTrial");
            if (!display && !ShowcasePlayer.Option("-reviewTrial")) return;
            Application.runInBackground=true;
            var controller = UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            if (!controller) { Debug.LogError("Missing settlement"); Application.Quit(1); return; }
            var field=controller.GetComponent<Survey>();
            field.StartCoroutine(Guard(field.CheckWindow(display),true));
        }

        IEnumerator CheckWindow(bool display)
        {
            yield return null;
            double ready=Clock;
            var test=living.Review;
            string bank=ShowcasePlayer.Option("-east") ? "East" : "West";
            AssertTrial(test!=null && test.Bank==bank && Village.east==test.east &&
                Path.GetFileName(living.SavePath)=="Crownmere-Review-"+bank+".json","isolated slot");
            string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"..",
                (display?"Window-":"Practice-")+bank+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")));
            Directory.CreateDirectory(folder);
            living.testSlot=Path.Combine(folder,"Practice.json");
            Debug.Log("TRIAL FOLDER "+folder);
            var startInfo=Row($"TRIAL DISPLAY {SystemInfo.graphicsDeviceType} {Screen.width}x{Screen.height} focused {Application.isFocused} vsync {QualitySettings.vSyncCount} target {Application.targetFrameRate} scene {(afterScene-beforeScene)*1000:F2}ms first update {(ready-afterScene)*1000:F2}ms since player start {ready:F3}s");
            File.WriteAllText(Path.Combine(folder,"Display.txt"),startInfo+"\n");
            Debug.Log(startInfo);
            var end=new WaitForEndOfFrame();
            var s=Village;
            AssertTrial(s.people.Count==5 && s.founded && s.stores.Count==1 && s.people.TrueForAll(p=>p.Role==Job.Idle) &&
                s.Home==w.StartCell(test.east),"opening");
            var roles=new[]{Job.Lumber,Job.Lumber,Job.Gatherer,Job.Builder,Job.Scout};
            void PlaceCrew()
            {
                foreach (var p in s.people)
                {
                    InspectPerson(p.Id,p.Id%2==0?"roster":"world");
                    AssertTrial(living.Assign(roles[p.Id-1]),"role");
                }
                living.Select(1);
                living.TogglePlacement();
                AssertTrial(living.PlaceShed(test.east?w.ID(146,79):w.ID(14,81)),"mirrored plan");
            }

            int responses=0;
            void Choices()
            {
                while(s.choices.Count>0)
                {
                    var c=s.choices[0];
                    int side=c.kind=="Ruins"?1:0;
                    AssertTrial(s.Resolve(c.site,side),"choice");
                    test.Note(s,c.kind+"   "+(side==0?c.Left:c.Right));
                    responses++;
                }
            }
            void Capture(string label)
            {
                if (!Application.isFocused) { Debug.Log("TRIAL NOT FOCUSED "+label); return; }
                var image=ScreenCapture.CaptureScreenshotAsTexture();
                try
                {
                    var colors=new HashSet<Color32>();
                    for(int y=0;y<image.height;y+=18)
                    for(int x=0;x<image.width;x+=18) colors.Add(image.GetPixel(x,y));
                    AssertTrial(colors.Count>100,"blank screen "+label);
                    File.WriteAllBytes(Path.Combine(folder,label+".png"),image.EncodeToPNG());
                    Debug.Log("TRIAL SCREEN "+label+" "+colors.Count+" sampled colors");
                }
                finally { Destroy(image); }
            }
            if(display)
            {
                double first=Clock;
                yield return end;
                Debug.Log(Row($"TRIAL FIRST frame after update {(Clock-first)*1000:F3} ms"));
                for(int frame=0;frame<32;frame++) yield return end;
                Capture("01-Opening");
                var keyboard=InputSystem.AddDevice<Keyboard>("Review keyboard");
                var mouse=InputSystem.AddDevice<Mouse>("Review wheel");
                keyboard.MakeCurrent();
                mouse.MakeCurrent();
                var controls=new StringBuilder("control,startedFocused,finishedFocused,frames,eventToStateMs,result\n");
                try
                {
                    IEnumerator Send(Key key, Func<bool> condition, float wheel=0)
                    {
                        bool focusNow=Application.isFocused;
                        double start=Clock;
                        int frame=Time.frameCount;
                        if(wheel!=0) InputSystem.QueueStateEvent(mouse,new MouseState{scroll=new Vector2(0,wheel)});
                        else InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
                        yield return null;
                        for(int i=0;!condition() && i<4;i++) yield return null;
                        bool ok=condition();
                        string label=wheel==0?key.ToString():wheel>0?"In":"Out";
                        controls.AppendLine(Row($"{label},{focusNow},{Application.isFocused},{Time.frameCount-frame},{(Clock-start)*1000:F3},{ok}"));
                        File.WriteAllText(Path.Combine(folder,"Controls.csv"),controls.ToString());
                        if(wheel!=0) InputSystem.QueueStateEvent(mouse,new MouseState());
                        else InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                        yield return null;
                        AssertTrial(ok,"Window input "+label);
                    }
                    if (Application.isFocused)
                    {
                        living.TogglePlacement();
                        var checks=new[]{
                            Send(Key.P,()=>living.Rate==0),Send(Key.Escape,()=>!living.Placing),
                            Send(Key.H,()=>hideTags),Send(Key.H,()=>!hideTags),
                            Send(Key.Space,()=>follow),Send(Key.Home,()=>!follow),
                            Send(Key.F,()=>soil),Send(Key.F,()=>!soil),
                            Send(Key.F2,()=>hidePanels),Send(Key.F2,()=>!hidePanels),
                            Send(Key.None,()=>cam.orthographicSize<8,120),
                            Send(Key.None,()=>Mathf.Abs(cam.orthographicSize-9)<.05f,-120),
                            Send(Key.E,()=>yaw>.001f),Send(Key.P,()=>living.Rate==1),
                            Send(Key.F8,()=>living.Feedback.Contains("Local notes saved"))
                        };
                        foreach(var check in checks) while(check.MoveNext()) yield return check.Current;
                        var reports=Directory.GetFiles(Path.Combine(Application.dataPath,"..","Review Reports"),
                            "QA-Crownmere-"+bank+"-*.txt");
                        AssertTrial(reports.Length>0 && Array.TrueForAll(reports,
                            p=>File.ReadAllText(p).Contains("Scripted QA only")),"F8 separates automated evidence");
                        Debug.Log("TRIAL INPUT "+checks.Length+" checks");
                    }
                    else Debug.Log("TRIAL INPUT skipped. No foreground focus.");
                }
                finally
                {
                    InputSystem.RemoveDevice(keyboard);
                    InputSystem.RemoveDevice(mouse);
                }
                yaw=0;
                PlaceCrew();
                int begun=s.ticks;
                var frames=new StringBuilder("view,frame,ms,focused,tick\n");
                var stats=new StringBuilder("view,frames,focused,p50Ms,p95Ms,p99Ms,maxMs,over33\n");
                foreach(var view in new[]{"Camp","Maximum","Near","Work"})
                {
                    if(view=="Near"){living.Select(1);FollowSelected();}else FocusHome();
                    cam.orthographicSize=view=="Near"?1.8f:view=="Maximum"?103:9;
                    double started=Clock;
                    int baseTick=s.ticks, duration=view=="Work"?240:120;
                    var walls=new List<double>(4096);
                    int total=0,late=0;
                    yield return end;
                    double last=Clock;
                    bool focused=Application.isFocused;
                    while(s.ticks-baseTick<duration)
                    {
                        yield return end;
                        double stamp=Clock,ms=1000*(stamp-last);
                        last=stamp;
                        bool active=focused && Application.isFocused;
                        focused=Application.isFocused;
                        frames.AppendLine(Row($"{view},{Time.frameCount},{ms:F3},{active},{s.ticks}"));
                        total++;
                        if(active){walls.Add(ms);if(ms>1000d/30)late++;}
                        AssertTrial(living.Rate==1 && Clock-started<50,"1x");
                        Choices();
                    }
                    var sample=walls.ToArray();
                    string row=sample.Length==0 ? $"{view},{total},0,,,,," :
                        Row($"{view},{total},{sample.Length},{Pct(sample,.5):F3},{Pct(sample,.95):F3},{Pct(sample,.99):F3},{Pct(sample,1):F3},{late}");
                    stats.AppendLine(row);
                    File.WriteAllText(Path.Combine(folder,"Summary.csv"),stats.ToString());
                    File.WriteAllText(Path.Combine(folder,"Frames.csv"),frames.ToString());
                    Debug.Log("TRIAL WINDOW "+row);
                    Capture(view);
                }
                AssertTrial(s.ticks-begun>=600,"full duration");
            }
            else PlaceCrew();

            // Continue the real planners up to the next loaded step, with
            // choices resolved the same way on both banks.
            living.SetRate(1);
            for(int i=0;i<3000;i++)
            {
                if(s.completedProjects==1 && responses>0 && s.people.Exists(p=>p.load>0 && p.fraction>0))break;
                living.Advance(.1f);
                Choices();
            }
            living.SetRate(0);
            var carrier=s.people.Find(p=>p.load>0 && p.fraction>0);
            AssertTrial(s.completedProjects==1 && s.food>0 && s.woodDelivered==s.wood+24 &&
                responses>0 && carrier!=null && s.people.TrueForAll(p=>p.bio.xp>0),"working economy");
            var cargo=CargoTotals();
            AssertTrial(cargo.carriers>0 && cargo.food+cargo.wood>=carrier.load,"in-transit totals");
            var expected=s.Snapshot();
            AssertTrial(living.SaveGame(),"mid-trip save");
            living.ResetSettlement();
            AssertTrial(Village.east==test.east && Village.ticks==0 && Village.people.TrueForAll(p=>p.Role==Job.Idle),"bank reset");
            AssertTrial(living.LoadGame() && Village.Snapshot()==expected,"mid-trip restoration");
            living.SetRate(0);
            Settlement.Start(w,east:!test.east).Save(living.testSlot);
            AssertTrial(!living.LoadGame() && Village.Snapshot()==expected,"wrong-bank guard");
            s=Village;
            living.Select(carrier.Id);
            int trips=carrier.trips;
            AssertTrial(living.Assign(Job.Idle),"reassignment");
            living.SetRate(1);
            for(int i=0;i<500 && s.Find(carrier.Id).work!=Work.Idle;i++)living.Advance(.1f);
            living.SetRate(0);
            AssertTrial(s.Find(carrier.Id).trips==trips+1 && s.Find(carrier.Id).load==0,"one deposit");
            s.Validate();
            string report=test.Export(s,true);
            string contents=File.ReadAllText(report);
            AssertTrial(contents.Contains("Scripted QA only") && contents.Contains("via roster") && contents.Contains("via world") &&
                contents.Contains("Lumber Shed planned") && contents.Contains("Loaded a saved") &&
                !contents.Contains(Application.persistentDataPath) && !contents.Contains(Application.dataPath),"local report");
            Debug.Log("TRIAL PRACTICE "+bank+" "+s.woodDelivered+" wood "+s.food+" food "+
                responses+" responses. Save, reset, load, bank isolation, cargo, report verified.");
        }
    }
}
#endif
