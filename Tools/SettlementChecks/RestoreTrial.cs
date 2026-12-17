#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// Copy only into a disposable test project. Supply a previous player save
// named Fixture.json alongside the EXE. This never reads a campaign slot.
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using Ascension.Settlers;
using Ascension.Workshop;
using static Ascension.Workshop.RenderTrial;

namespace Ascension
{
    public partial class Survey
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RunRestoreTest()
        {
            if (!ShowcasePlayer.Option("-restoreTrial")) return;
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            var controller = UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            if (!controller) { Debug.LogError("Missing settlement"); Application.Quit(1); return; }
            var field = controller.GetComponent<Survey>();
            field.StartCoroutine(Guard(field.RestoreTest(), true));
        }

        IEnumerator RestoreTest()
        {
            yield return null;
            using var trial = new RenderTrial("Restore");
            string file = Path.Combine(trial.folder, "Clocks.csv");
            File.WriteAllText(file, "pass,bytes,validateMs,snapshotMs,diskSaveMs,resetMs,readMs,restoreMs,loadWithViewMs,equalityMs,frameMs,loadedTick,resources\n");
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "..", "Fixture.json"));
            living.testSlot = Path.Combine(trial.folder, "Trial.json");
            var end = new WaitForEndOfFrame();
            living.SetRate(0);
            File.WriteAllText(living.testSlot, source);
            double opening = Clock;
            AssertTrial(living.LoadGame(), "read original player save");
            living.SetRate(0);
            Debug.Log(Row($"TRIAL ORIGINAL {source.Length} chars {(Clock-opening)*1000:F2} ms including view restoration"));
            string expected = Village.Snapshot();
            AssertTrial(Village.ticks >= 6000 && Village.completedProjects == 1, "fixture");
            for (int i=0; i<15; i++) yield return end;
            for (int pass=1; pass<=30; pass++)
            {
                var s = Village;
                double a = Clock;
                s.Validate();
                double b = Clock;
                AssertTrial(s.Snapshot() == expected, "before");
                double c = Clock;
                AssertTrial(living.SaveGame(), "write disposable");
                double d = Clock;
                living.ResetSettlement();
                living.SetRate(0);
                double e = Clock;
                AssertTrial(Village.wood == 0 && Village.people.TrueForAll(p=>p.Role==Job.Idle), "reset");
                string json = File.ReadAllText(living.testSlot);
                double f = Clock;
                var parsed = Settlement.Restore(w, json);
                double g = Clock;
                AssertTrial(parsed.Snapshot() == expected,"restored simulation");
                for (int i=0; i<8; i++) yield return end;
                double h = Clock;
                AssertTrial(living.LoadGame(), "load into scene");
                living.SetRate(0);
                double j = Clock;
                yield return end;
                double k = Clock;
                AssertTrial(Village.Snapshot() == expected, "exact round trip");
                double m = Clock;
                var line = Row($"{pass},{new FileInfo(living.testSlot).Length},{(b-a)*1000:F3},{(c-b)*1000:F3},{(d-c)*1000:F3},{(e-d)*1000:F3},{(f-e)*1000:F3},{(g-f)*1000:F3},{(j-h)*1000:F3},{(m-k)*1000:F3},{(k-h)*1000:F3},{s.ticks},{s.jobs.Count}");
                File.AppendAllText(file, line+"\n");
                if (pass==1 || pass%10==0) Debug.Log("TRIAL RESTORE "+line);
                for (int i=0; i<8; i++) yield return end;
            }
            var backup = Settlement.Load(w,living.testSlot+".bak");
            AssertTrial(backup.Snapshot()==expected,"backup");
            var loaded = Village;
            var control = Settlement.Restore(w, source);
            for (int i=0; i<1200; i++)
            {
                // Resolve only already offered choices, identically on both paths.
                foreach (var sim in new[]{loaded, control})
                {
                    while (sim.choices.Count>0)
                    {
                        var offer = sim.choices[0];
                        AssertTrial(sim.Resolve(offer.site,offer.kind=="Ruins"?1:0),"choice");
                    }
                    sim.Tick();
                }
                if (i%60==59) yield return end;
            }
            loaded.Validate();
            AssertTrial(loaded.Snapshot()==control.Snapshot(), "1200-tick continuation");
            Debug.Log("TRIAL RESTORE 30 exact saves + loads, backup and continuation matched");
        }
    }
}
#endif
