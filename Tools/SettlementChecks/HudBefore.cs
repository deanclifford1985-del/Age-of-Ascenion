#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// Test component for a disposable copy of the previous player at 25664e8.
// Attach through Assets before building. No campaign files are read or written.
using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ascension.Settlers;
using Ascension.Workshop;
using static Ascension.Workshop.RenderTrial;
namespace Ascension
{
    public partial class Survey
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BeforeHud()
        {
            if (!ShowcasePlayer.Option("-beforeHud")) return;
            var game = UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            var view = game.GetComponent<Survey>();
            Application.runInBackground = true;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            view.StartCoroutine(Guard(view.MeasureOldHud(),true));
        }

        IEnumerator MeasureOldHud()
        {
            yield return null;
            using var audit = new RenderTrial("OldHud");
            living.Begin(w);
            living.SetRate(0);
            foreach (var p in Village.people)
            {
                living.Select(p.Id);
                AssertTrial(living.Assign(new[] { Job.Lumber, Job.Lumber, Job.Gatherer, Job.Builder, Job.Scout }[p.Id-1]),"role");
            }
            living.Select(1);
            for (int i=0; i<86; ++i) { Village.Tick(); Answer(); }
            living.testSlot=Path.Combine(audit.folder,"Comparison.json");
            Village.Save(living.testSlot);
            var end = new WaitForEndOfFrame();
            var csv = new StringBuilder("width,height,panel,x,y,w,h\n");
            var camera = new StringBuilder("width,height,tick,id,zoom,aspect,x,y,z,rx,ry,rz,wood,food\n");
            foreach(var (width,height) in new[] { (1280,720), (1920,1080), (2560,1440), (3440,1440) })
            {
                var size=HudResolution.Apply(width,height);
                while(size.MoveNext())yield return size.Current;
                Debug.Log($"TRIAL SIZE {width}x{height} got {Screen.width}x{Screen.height}");
                string key=width+"x"+height;
                var pic = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(audit.folder,key+".png"),pic.EncodeToPNG());
                Destroy(pic);
                var pos=cam.transform.position;
                var a=cam.transform.eulerAngles;
                camera.AppendLine(Row($"{width},{height},{Village.ticks},{living.SelectedId},{cam.orthographicSize:R},{cam.aspect:R},{pos.x:R},{pos.y:R},{pos.z:R},{a.x:R},{a.y:R},{a.z:R},{Village.wood},{Village.food}"));
                void Add(string title,Rect r)
                {
                    int x=Mathf.RoundToInt(r.x*Scale),y=Mathf.RoundToInt(r.y*Scale);
                    int wpx=Mathf.RoundToInt(r.xMax*Scale)-x,hpx=Mathf.RoundToInt(r.yMax*Scale)-y;
                    csv.AppendLine($"{width},{height},{title},{x},{y},{wpx},{hpx}");
                }
                Add("Bar",new Rect(14,13,Wide-28,57));Add("Roster",RosterPanel);
                Add("Inspector",InspectorPanel);Add("Build",ProjectsPanel);
                Add("Cargo",SupplyPanel);Add("Notes",NotesPanel);
                Add("Map",ChartFrame);Add("Home",HomePanel);
                File.WriteAllText(Path.Combine(audit.folder,"Panels.csv"),csv.ToString());
                File.WriteAllText(Path.Combine(audit.folder,"Camera.csv"),camera.ToString());
            }
        }
    }
}
#endif
