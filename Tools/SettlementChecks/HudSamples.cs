#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
// Disposable Windows player. Pair with HudResolution.cs and the older
// Comparison.json, then supply -hudSamples to measure native UI surfaces.
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Ascension.Settlers;
using Ascension.Workshop;
using static Ascension.Workshop.RenderTrial;

namespace Ascension
{
    public partial class Survey
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void SampleHud()
        {
            if(!ShowcasePlayer.Option("-hudSamples"))return;
            var living=UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            var view=living.GetComponent<Survey>();
            Application.runInBackground=true;
            Application.targetFrameRate=60;
            QualitySettings.vSyncCount=0;
            view.StartCoroutine(Guard(view.NewHudSamples(),true));
        }

        IEnumerator NewHudSamples()
        {
            yield return null;
            using var audit=new RenderTrial("NewHud");
            var end=new WaitForEndOfFrame();
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            var mouse=InputSystem.AddDevice<Mouse>("HUD inspection");
            InputSystem.EnableDevice(mouse);
            mouse.MakeCurrent();
            InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(1,1)});
            var metrics=new StringBuilder("width,height,scale,view,buttons,smallestTextPx,shortened,overflow,intersections,labelsMeasured,notes\n");
            var csv=new StringBuilder("width,height,panel,x,y,w,h\n");
            var camera=new StringBuilder("width,height,tick,id,zoom,aspect,x,y,z,rx,ry,rz,wood,food\n");
            var control=Settlement.Load(w,Path.Combine(Application.dataPath,"..","Comparison.json"));
            living.Begin(w);
            living.SetRate(0);
            originalFaces=false;
            scalePercent=90;
            var initialSize=HudResolution.Apply(1280,720);
            while(initialSize.MoveNext())yield return initialSize.Current;
            void Shot(string name)
            {
                var picture=ScreenCapture.CaptureScreenshotAsTexture();
                AssertTrial(picture.width==Screen.width && picture.height==Screen.height,"native capture dimensions");
                File.WriteAllBytes(Path.Combine(audit.folder,name+".png"),picture.EncodeToPNG());
                Destroy(picture);
            }
            Shot("Opening");
            living.testSlot=Path.Combine(audit.folder,"RoundTrip.json");
            control.Save(living.testSlot);
            AssertTrial(living.LoadGame(),"load the same pre-UI fixture");
            living.SetRate(0);
            living.Notice("");
            living.Select(1);
            AssertTrial(Village.Snapshot()==control.Snapshot(),"unchanged simulation");
            string state=Village.Snapshot();
            int index=0;
            foreach(var (width,height) in new[]{(1280,720),(1920,1080),(2560,1440),(3440,1440)})
            {
                var size=HudResolution.Apply(width,height);
                while(size.MoveNext())yield return size.Current;
                Debug.Log($"TRIAL SIZE {width}x{height} actual {Screen.width}x{Screen.height}");
                string key=width+"x"+height;
                foreach(int percent in Sizes)
                {
                    scalePercent=percent;
                    void Inspect(string name)
                    {
                        int overflow=0,intersections=0;
                        var notes=new StringBuilder();
                        var glyphs=new System.Collections.Generic.List<(Rect box,string text)>();
                        var labels=GetComponentsInChildren<Text>();
                        // A dialog intentionally occludes the dimmed play layer.
                        // The title immediately precedes the common Close button.
                        int first=Modal?Array.FindIndex(labels,t=>t.text=="Close")-1:0;
                        AssertTrial(first>=0,"dialog boundary "+name);
                        foreach(var txt in labels.Skip(first))
                        {
                            var rt=txt.rectTransform;
                            var ext=rt.rect;
                            Vector2 lo=new Vector2(float.MaxValue,float.MaxValue),hi=-lo;
                            foreach(var vert in txt.cachedTextGenerator.verts)
                            {
                                if(vert.color.a==0)continue;
                                Vector2 pixel=rt.TransformPoint(vert.position/txt.pixelsPerUnit);
                                lo=Vector2.Min(lo,pixel);
                                hi=Vector2.Max(hi,pixel);
                            }
                            if(lo.x<hi.x && lo.y<hi.y)
                            {
                                var box=Rect.MinMaxRect(lo.x+.5f,lo.y+.5f,hi.x-.5f,hi.y-.5f);
                                if(box.xMin<0 || box.yMin<0 || box.xMax>width || box.yMax>height)
                                {overflow++;notes.Append(" glyph outside ").Append(txt.text);}
                                foreach(var prior in glyphs)
                                    if(prior.box.Overlaps(box))
                                    {intersections++;notes.Append(" glyphs ").Append(prior.text).Append("+").Append(txt.text);}
                                glyphs.Add((box,txt.text));
                            }
                            if(txt.text.EndsWith("…"))notes.Append(" / ").Append(txt.text);
                            if(txt.preferredHeight>ext.height+2 || (txt.horizontalOverflow==HorizontalWrapMode.Overflow &&
                                txt.preferredWidth>ext.width+1))
                            {
                                overflow++;
                                notes.Append(" ^ ").Append(txt.text);
                            }
                        }
                        AssertTrial(glyphs.Count>3,"Native glyph bounds are present for "+name);
                        for(int i=0;i<hud.controls.Count;i++)
                        {
                            var target=hud.controls[i];
                            var rect=hud.Pixels(target.rect);
                            if(rect.x<0 || rect.y<0 || rect.xMax>width || rect.yMax>height)
                            {overflow++;notes.Append(" outside ").Append(target.key);}
                            for(int j=0;j<i;j++)
                            {
                                var other=hud.controls[j];
                                if(target.key==other.key || rect.Overlaps(hud.Pixels(other.rect)))
                                {intersections++;notes.Append(' ').Append(target.key).Append('+').Append(other.key);}
                            }
                        }
                        if(!Modal)
                        {
                            for(int i=0;i<hud.panels.Count;i++)
                            for(int j=0;j<i;j++)
                                if(hud.Pixels(hud.panels[i].rect).Overlaps(hud.Pixels(hud.panels[j].rect)))
                                {intersections++;notes.Append(' ').Append(hud.panels[i].key).Append('+').Append(hud.panels[j].key);}
                        }
                        metrics.AppendLine($"{width},{height},{percent},{name},{hud.controls.Count},{hud.Minimum},{hud.Clipped},{overflow},{intersections},{glyphs.Count},{notes.ToString().Replace(',',' ').Replace('\n',' ')}");
                        File.WriteAllText(Path.Combine(audit.folder,"Readability.csv"),metrics.ToString());
                    }

                    OpenSheet(Sheet.Closed);
                    for(int i=0;i<4;++i)yield return end;
                    AssertTrial(hud.Visible && hud.art.Count==30 && hud.Percent==percent,"visible HUD, all illustrations at "+percent);
                    string frame=key+"-"+percent;
                    Inspect("Selected");
                    Shot(frame);
                    if(percent==90)
                    {
                        var pos=cam.transform.position;
                        var a=cam.transform.eulerAngles;
                        camera.AppendLine(Row($"{width},{height},{Village.ticks},{living.SelectedId},{cam.orthographicSize:R},{cam.aspect:R},{pos.x:R},{pos.y:R},{pos.z:R},{a.x:R},{a.y:R},{a.z:R},{Village.wood},{Village.food}"));
                        foreach(var target in hud.panels)
                        {
                            Rect r=hud.Pixels(target.rect);
                            csv.AppendLine($"{width},{height},{target.key},{(int)r.x},{(int)r.y},{(int)r.width},{(int)r.height}");
                        }
                    }
                    SortResidents(Job.Harvester);
                    methodPicker=true;
                    for(int i=0;i<3;++i)yield return end;
                    Inspect("Ranked");
                    if(percent==90 || width==1280 && percent==110)Shot(frame+"-Ranked");
                    SortResidents(Job.Harvester);
                    buildOpen=true;
                    for(int i=0;i<3;++i)yield return end;
                    Inspect("Build");
                    if(percent==90 || width==1280 && percent==110)Shot(frame+"-Build");
                    foreach(var layer in new[]{Sheet.Career,Sheet.Menu,Sheet.Roster,Sheet.OrdersLog,Sheet.Details,Sheet.Training,Sheet.Camp})
                    {
                        OpenSheet(layer);
                        for(int i=0;i<3;++i)yield return end;
                        Inspect(layer.ToString());
                        if(percent==90 && (width==1920 || layer==Sheet.Career) || width==1280 && percent==110)Shot(frame+"-"+layer);
                        if(layer==Sheet.Career)
                        {
                            for(int page=1;page<=3;page++)
                            {
                                careerTab=page;
                                for(int i=0;i<3;i++)yield return end;
                                Inspect("Tab"+page);
                                if((width==1920 && percent==90) || (width==1280 && percent==85))Shot(frame+"-Tab"+page);
                            }
                        }
                    }
                    OpenSheet(Sheet.Closed);
                    AssertTrial(Village.Snapshot()==state,"unchanged during sample");
                    ++index;
                }
                File.WriteAllText(Path.Combine(audit.folder,"Panels.csv"),csv.ToString());
                File.WriteAllText(Path.Combine(audit.folder,"Camera.csv"),camera.ToString());
            }
            AssertTrial(index==16,"complete matrix");
            Debug.Log("TRIAL HUD 16 selected views. Fonts "+hud.BodyName+" and "+hud.HeadingName+". No simulation changes.");
        }
    }
}
#endif
