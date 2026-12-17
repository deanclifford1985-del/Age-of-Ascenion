#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// Disposable Windows player. Run -hudTiming with HudResolution.cs. Uses the
// regular swap chain and interface. Never write a slot or player setting.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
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
        static void TimingHud()
        {
            if(!ShowcasePlayer.Option("-hudTiming"))return;
            Application.runInBackground=true;
            var controller=UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            var view=controller.GetComponent<Survey>();
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=60;
            view.StartCoroutine(Guard(view.MeasureHudPlay(),true));
        }

        IEnumerator MeasureHudPlay()
        {
            yield return null;
            using var audit=new RenderTrial("LiveHud");
            var end=new WaitForEndOfFrame();
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            var mouse=InputSystem.AddDevice<Mouse>("Camera review");
            InputSystem.EnableDevice(mouse);
            mouse.MakeCurrent();
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(1,1)});
            living.Begin(w);
            living.SetRate(0);
            originalFaces=false;
            scalePercent=90;
            bool small=ShowcasePlayer.Option("-hudSmall");
            var size=HudResolution.Apply(1280,720);
            while(size.MoveNext())yield return size.Current;
            if(!small)
            {
                size=HudResolution.Apply(2560,1440);
                while(size.MoveNext())yield return size.Current;
            }
            void Shot(string name)
            {
                var pic=ScreenCapture.CaptureScreenshotAsTexture();
                AssertTrial(pic && pic.width==Screen.width && pic.height==Screen.height,"native timing screenshot");
                File.WriteAllBytes(Path.Combine(audit.folder,name+".png"),pic.EncodeToPNG());
                Destroy(pic);
            }
            void Press(string id)
            {
                AssertTrial(hud.Find(id).key==id,"Missing button "+id);
                HudCommand(id);
            }
            Shot("Morning");
            int index=0;
            foreach(int job in new[]{1,1,2,3,4})
            {
                Press("Person/"+(++index));
                yield return end;
                Press("Role/"+job);
                yield return end;
            }
            Press("Person/1");
            yield return end;
            Press("Build");
            yield return end;
            Press("Place");
            yield return end;
            Vector2 plot=ToUI(w.Pos(Village.east?w.ID(146,79):w.ID(14,81)))*Scale;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(plot.x,Screen.height-plot.y)});
            for(int i=0;i<3;i++)yield return end;
            Shot("Blueprint");
            WorldPress(plot);
            AssertTrial(Village.projects.Count==1 && !living.Placing,"live placement");
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(1,1)});
            yield return end;
            Press("Pause");
            AssertTrial(living.Rate==1,"resume normal speed");
            var seconds=new List<double>();
            var abbreviations=new HashSet<string>();
            var times=new StringBuilder("frame,tick,elapsedMs,focus\n");
            int choices=0,focused=0,over33=0;
            double started=Clock,previous=started;
            while(Village.ticks<600)
            {
                yield return end;
                double now=Clock,ms=(now-previous)*1000;
                previous=now;
                if(Application.isFocused)focused++;
                if(ms>1000d/30)over33++;
                seconds.Add(ms);
                times.AppendLine(Row($"{Time.frameCount},{Village.ticks},{ms:F3},{Application.isFocused}"));
                AssertTrial(hud.Visible && hud.Percent==90 && hud.Minimum>=14 && !Modal,"standard visible interface");
                if(hud.Clipped>0)
                    foreach(var label in GetComponentsInChildren<Text>())
                        if(label.text.EndsWith("…"))abbreviations.Add(label.text);
                AssertTrial(living.Rate==1 && Clock-started<120,"normal speed");
                choices+=Answer();
            }
            double elapsed=Clock-started;
            File.WriteAllText(Path.Combine(audit.folder,"Frames.csv"),times.ToString());
            File.WriteAllLines(Path.Combine(audit.folder,"Abbreviations.txt"),abbreviations);
            double[] wall=seconds.ToArray();
            string data=Row($"{Screen.width},{Screen.height},{elapsed:F3},{seconds.Count},{focused},{Pct(wall,.5):F3},{Pct(wall,.95):F3},{Pct(wall,.99):F3},{over33},{abbreviations.Count}");
            File.WriteAllText(Path.Combine(audit.folder,"Summary.csv"),"width,height,wallSeconds,frames,focused,medianMs,p95Ms,p99Ms,over33,shortLabels\n"+data+"\n");
            Debug.Log("TRIAL NORMAL "+data);
            AssertTrial(Village.wood==Village.woodDelivered-24 && Village.heldWood==0 && Village.food>0 &&
                Village.completedProjects==1 && choices>0,"stock and discovery after 60s");
            Shot("Settlement");
            hideTags=true;
            for(int i=0;i<6;i++){Answer();yield return end;}
            Shot("SettlementQuiet");
            Press("Deselect");
            yield return end;
            Press("Fold");
            yield return end;
            Shot("Field");
            Press("Fold");
            yield return end;
            Press("Person/1");
            yield return end;
            Press("Speed/4");
            while(Village.ticks<1260)
            {
                Answer();
                AssertTrial(Clock-started<200,"accelerated play");
                yield return end;
            }
            Press("Speed/1");
            yield return end;
            AssertTrial(hud.Clipped==0,"No abbreviated text with progressed Scouts");
            Shot("Later");
            hideTags=false;
            yield return end;
            Press("Follow");
            cam.orthographicSize=3.7f;
            for(int i=0;i<46;i++){Answer();yield return end;}
            AssertTrial(hud.Clipped==0,"No abbreviated text while following");
            Shot("Follow");
            cam.orthographicSize=23;
            Press("Home");
            for(int i=0;i<14;i++){Answer();yield return end;}
            Shot("Shields");
            Village.Validate();
            Debug.Log($"TRIAL CLOCK {Village.ticks} ticks, {Village.wood} wood, {Village.food} food, {Village.discovered} known cells");
        }
    }
}
#endif
