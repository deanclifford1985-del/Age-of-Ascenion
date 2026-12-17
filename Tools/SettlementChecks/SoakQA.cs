#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Ascension.Settlers;
using Ascension.Workshop;
using static Ascension.Workshop.RenderTrial;

namespace Ascension
{
    // Instrumentation for an isolated build of the packaged project.
    // Does not attach to an existing player or use its save slot.
    public partial class Survey
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RunDurationTest()
        {
            if (!ShowcasePlayer.Option("-durationTrial")) return;
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            var controller = UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            if (!controller) { Debug.LogError("No living settlement"); Application.Quit(1); return; }
            var field = controller.GetComponent<Survey>();
            field.StartCoroutine(Guard(field.DurationTest(), true));
        }

        IEnumerator DurationTest()
        {
            yield return null;
            using var trial = new RenderTrial("Sustained");
            var end = new WaitForEndOfFrame();
            string file = Path.Combine(trial.folder,"Observations.csv");
            File.WriteAllText(file,"phase,window,view,wallSeconds,tick,frames,p50Ms,p95Ms,p99Ms,maxMs,framesOver33,unityMiB,reservedMiB,residentMiB,meshes,materials,textures,skinned,delivered,wood,food,sheds,explored,responses\n");
            living.testSlot = Path.Combine(trial.folder,"Disposable.json");
            manualScenery = true;
            cam.enabled = false;
            cam.aspect = 16f/9;
            int explored = Village.discovered;
            int answers = 0;
            int frames = 0;
            double started = Clock;
            var samples = new List<double>(4200);
            void Sample(string phase, int pass, string view)
            {
                var s = Village;
                s.Validate();
                var times = samples.ToArray();
                int late = samples.FindAll(t => t > 1000.0/30).Count;
                var stats = Row($"{phase},{pass},{view},{Clock-started:F3},{s.ticks},{times.Length},{Pct(times,.5):F3},{Pct(times,.95):F3},{Pct(times,.99):F3},{Pct(times,1):F3},{late},{Allocated()},{Reserved()},{Resident()},{Resources.FindObjectsOfTypeAll<Mesh>().Length},{Resources.FindObjectsOfTypeAll<Material>().Length},{Resources.FindObjectsOfTypeAll<Texture2D>().Length},{Resources.FindObjectsOfTypeAll<SkinnedMeshRenderer>().Length},{s.woodDelivered},{s.wood},{s.food},{s.completedProjects},{s.discovered-explored},{answers}");
                File.AppendAllText(file,stats+"\n");
                Debug.Log("TRIAL SUSTAINED "+stats);
                frames += samples.Count;
                samples.Clear();
            }
            try
            {
                AssignCrew();
                living.SetRate(1);
                var game = Village;
                int origin = game.ticks;
                Debug.Log("TRIAL BASE "+origin);
                for (int window=0;window<10;window++)
                {
                    int view = window%5;
                    string label = view switch { 1=>"Lumber", 2=>"Map", 3=>"Scout", _=>"Camp" };
                    cam.orthographicSize = view switch { 1=>1.8f, 2=>103f, 3=>3, _=>9 };
                    if (view==1 || view==3) { living.Select(view==1?2:5); FollowSelected(); }
                    else FocusHome();
                    double last = Clock;
                    while (game.ticks-origin < (window+1)*600)
                    {
                        yield return end;
                        answers += Answer();
                        AssertTrial(living.Rate==1 && Clock-started<850, "timing");
                        SubmitScenery();
                        trial.Draw(cam);
                        samples.Add((Clock-last)*1000);
                        last = Clock;
                    }
                    Sample("live",window+1,label);
                    if (window==0 || window==4 || window==9) trial.Capture("Camp"+(window+1));
                }
                living.SetRate(0);
                AssertTrial(game.woodDelivered==game.wood+24 && game.spentWood==24 && game.completedProjects==1 &&
                    game.food>0 && answers>0 && game.discovered>explored, "final inventory");
                AssertTrial(living.SaveGame(), "disposable save");
                string snapshot = game.Snapshot();
                for (int pass=1;pass<=30;pass++)
                {
                    double last=Clock;
                    living.ResetSettlement();
                    living.SetRate(0);
                    AssertTrial(Village.people.Count==5 && Village.people.TrueForAll(p=>p.Role==Job.Idle) &&
                        Village.stores.Count==1 && Village.wood==0 && Village.food==0, "reset");
                    for(int f=0;f<60;f++)
                    {
                        if (f==20)
                        {
                            AssertTrial(living.LoadGame(), "reload");
                            living.SetRate(0);
                            AssertTrial(Village.Snapshot()==snapshot,"restored snapshot");
                        }
                        yield return end;
                        SubmitScenery();
                        trial.Draw(cam);
                        samples.Add((Clock-last)*1000);
                        last=Clock;
                    }
                    if (pass==1 || pass%5==0) Sample("restore",pass,"Camp");
                }
                AssertTrial(Village.Snapshot()==snapshot,"post-render snapshot");
                trial.Capture("Restored");
                var result=Row($"PASS {game.ticks-origin} live ticks at 1x, {frames} submitted frames including 30 reset and reload cycles, {answers} responses, {game.woodDelivered} wood delivered, {game.wood} free, {game.food} food, {game.discovered-explored} new cells, each restore matched saved snapshot.");
                File.WriteAllText(Path.Combine(trial.folder,"Outcome.txt"),result+"\n");
                Debug.Log("TRIAL SUSTAINED "+result);
            }
            finally
            {
                manualScenery=false;
                cam.enabled=true;
            }
        }
    }
}
#endif
