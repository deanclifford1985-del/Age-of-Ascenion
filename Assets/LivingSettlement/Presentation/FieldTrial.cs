#if UNITY_EDITOR || CROWNMERE_ACCEPTANCE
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
#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ProfilePlay()
        {
            if(!ShowcasePlayer.Option("-profileSettlement"))return;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            var controller=UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            if(!controller){Debug.LogError("M1B FAIL  Missing campaign");Application.Quit(1);return;}
            var field=controller.GetComponent<Survey>();
            field.StartCoroutine(Guard(field.PlayProfile(),true));
        }
#endif

        bool manualScenery,pendingChange;
        void SubmitScenery()
        {
            PaintClearing(pendingChange);
            NearWoodland(pendingChange);
            pendingChange=false;
            LateUpdate();
        }

        static void AssertTrial(bool test,string reason)
        {
            if(!test)throw new InvalidOperationException("M1B FAIL  "+reason);
        }
        void AssignCrew()
        {
            var roles=new[]{Job.Lumber,Job.Lumber,Job.Harvester,Job.Builder,Job.Scout};
            AssertTrial(Village.people.Count==5&&Village.stores.Count==1&&Village.people.TrueForAll(p=>p.Role==Job.Idle),"opening");
            foreach(var p in Village.people)
            {
                living.Select(p.Id);
                AssertTrial(living.Assign(roles[p.Id-1]),"assignment");
            }
            living.Select(1);
            living.TogglePlacement();
            AssertTrial(living.PlaceShed(w.ID(14,81)),"shed placement");
        }
        int Answer()
        {
            int count=0;
            while(Village.choices.Count>0)
            {
                var c=Village.choices[0];
                AssertTrial(Village.Resolve(c.site,c.kind is "Ruins" or "Refugees" ? 1 : 0),"choice");
                count++;
            }
            if(count!=0 && ReportActive)SyncReports();
            return count;
        }
        internal IEnumerator PlayProfile()
        {
            yield return null;
            using var trial=new RenderTrial("Settlement");
            var controls=new StringBuilder("input,delayFrames,eventToStateMs\n");
            var stats=new StringBuilder("view,orthoSize,seconds,samples,drawP50ms,drawP95ms,wallP50ms,wallP95ms,wallP99ms,allocatedMiB,reservedMiB,residentMiB\n");
            var data=new StringBuilder("view,frame,simTime,intervalMs,drawMs\n");
            // The Windows trial runs in a hidden window. Unity's normal focus
            // policy disables virtual controls there. Change the transient test
            // settings only, before creating either test device.
            var previous=InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            var keyboard=InputSystem.AddDevice<Keyboard>("Settlement test keyboard");
            var mouse=InputSystem.AddDevice<Mouse>("Settlement test mouse");
            InputSystem.EnableDevice(keyboard);
            InputSystem.EnableDevice(mouse);
            keyboard.MakeCurrent();
            mouse.MakeCurrent();
            Debug.Log($"TRIAL DEVICE focus {Application.isFocused} keys {keyboard.enabled} mouse {mouse.enabled} policy {InputSystem.settings.backgroundBehavior}");
            manualScenery=true;
            cam.enabled=false;
            cam.aspect=16f/9;
            var skinReady=new WaitForEndOfFrame();
            int answers=0;
            bool loggedOpening=false;
            try
            {
                var s=Village;
                // The real UpdateSettlement reads the queued states. Do not inject
                // desktop events or export timing from the fast-forward smoke test.
                IEnumerator Send(Key key,Func<bool> expected,float wheel=0)
                {
                    double start=Clock;
                    int frame=Time.frameCount;
                    if(wheel!=0)InputSystem.QueueStateEvent(mouse,new MouseState{scroll=new Vector2(0,wheel)});
                    else InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
                    yield return null;
                    for(int i=0;!expected()&&i<4;i++)yield return null;
                    string name=wheel==0?key.ToString():wheel>0?"Zoom in":"Zoom out";
                    bool ok=expected();
                    if(!ok)Debug.LogError($"TRIAL INPUT {name} keys {keyboard.enabled} current {Keyboard.current==keyboard} mouse {mouse.enabled} key {keyboard.pKey.isPressed} rate {living.Rate}");
                    int delay=Time.frameCount-frame;
                    controls.AppendLine(Row($"{name},{delay},{(Clock-start)*1000:F3}"));
                    File.WriteAllText(Path.Combine(trial.folder,"Input.csv"),controls.ToString());
                    if(wheel!=0)InputSystem.QueueStateEvent(mouse,new MouseState());
                    else InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                    yield return null;
                    AssertTrial(ok,"input "+name);
                }
                var tests=new[]{
                    Send(Key.P,()=>living.Rate==0),
                    Send(Key.L,()=>hideTags),
                    Send(Key.Space,()=>follow),
                    Send(Key.Home,()=>!follow),
                    Send(Key.F,()=>soil),
                    Send(Key.F,()=>!soil),
                    Send(Key.F2,()=>hidePanels),
                    Send(Key.None,()=>cam.orthographicSize<8,120),
                    Send(Key.None,()=>Mathf.Abs(cam.orthographicSize-9)<.05f,-120),
                    Send(Key.E,()=>yaw>.001f),
                    Send(Key.Escape,()=>!living.Placing)
                };
                foreach(var test in tests)
                {
                    if(test==tests[tests.Length-1])living.TogglePlacement();
                    while(test.MoveNext())yield return test.Current;
                }
                yaw=0;
                cam.orthographicSize=9;
                AssignCrew();
                var play=Send(Key.P,()=>living.Rate==1);
                while(play.MoveNext())yield return play.Current;
                Debug.Log("TRIAL INPUT 12 controls received");
                float start=s.clock;
                int explored=s.discovered;
                foreach(var view in new[]{"Normal","Near","Maximum","Delivery"})
                {
                    float interval=view switch {"Normal"=>15,"Near"=>12,"Maximum"=>8,_=>20};
                    float size=view switch {"Near"=>1.8f,"Maximum"=>103f,_=>9f};
                    cam.orthographicSize=size;
                    if(view=="Near"){living.Select(2);FollowSelected();}
                    else FocusHome();
                    var draws=new List<double>(5000);
                    var walls=new List<double>(5000);
                    var clocks=new List<float>(5000);
                    double last=Clock;
                    float origin=s.clock;
                    bool seen=false;
                    int opening=-1;
                    while(s.clock-origin<interval)
                    {
                        yield return skinReady;
                        answers+=Answer();
                        double now=Clock;
                        double wall=1000*(now-last);
                        last=now;
                        AssertTrial(living.Rate==1&&s.clock-start<200,"rate or time");
                        SubmitScenery();
                        trial.Draw(cam);
                        double elapsed=1000*(Clock-now);
                        if(s.clock-origin<.75f)continue;
                        if(!seen)
                        {
                            seen=true;
                            trial.Capture(view);
                            last=Clock;
                            continue;
                        }
                        if(!loggedOpening && s.completedProjects>0 && opening<0)opening=draws.Count;
                        draws.Add(elapsed);walls.Add(wall);clocks.Add(s.clock);
                    }
                    AssertTrial(draws.Count>30,"insufficient frames");
                    double[] draw=draws.ToArray(),wallTime=walls.ToArray();
                    if(opening>=0)
                    {
                        string arrival=Row($"{view},{opening},{clocks[opening]:F1},{wallTime[opening]:F4},{draw[opening]:F4}");
                        File.WriteAllText(Path.Combine(trial.folder,"Opening.csv"),"view,frame,simTime,intervalMs,drawMs\n"+arrival+"\n");
                        Debug.Log("TRIAL OPENING "+arrival);
                        loggedOpening=true;
                    }
                    string result=Row($"{view},{size:F2},{s.clock-origin:F1},{draw.Length},{Pct(draw,.50):F3},{Pct(draw,.95):F3},{Pct(wallTime,.50):F3},{Pct(wallTime,.95):F3},{Pct(wallTime,.99):F3},{Allocated()},{Reserved()},{Resident()}");
                    Debug.Log("TRIAL FIELD "+result);
                    stats.AppendLine(result);
                    for(int j=0;j<draw.Length;j++)
                        data.AppendLine(Row($"{view},{j},{clocks[j]:F1},{wallTime[j]:F4},{draw[j]:F4}"));
                    File.WriteAllText(Path.Combine(trial.folder,"Summary.csv"),stats.ToString());
                    File.WriteAllText(Path.Combine(trial.folder,"Frames.csv"),data.ToString());
                }
                s.Validate();
                AssertTrial(loggedOpening&&s.completedProjects==1&&s.spentWood==24&&s.woodDelivered==s.wood+24&&s.food>0&&s.discovered>explored,"autonomous delivery");
                var outcome=Row($"PASS {s.clock-start:F1}s at 1x, {s.woodDelivered} wood delivered, {s.wood} available, {s.food} food, {s.completedProjects} shed, {answers} exploration responses, {s.discovered-explored} new tiles.");
                Debug.Log("TRIAL FIELD "+outcome);
                File.WriteAllText(Path.Combine(trial.folder,"Outcome.txt"),outcome+"\n");
            }
            finally
            {
                manualScenery=false;
                cam.enabled=true;
                InputSystem.RemoveDevice(keyboard);
                InputSystem.RemoveDevice(mouse);
                InputSystem.settings.backgroundBehavior=previous;
            }
        }
    }
}
#endif
