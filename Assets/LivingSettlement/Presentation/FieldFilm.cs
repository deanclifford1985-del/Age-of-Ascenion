#if UNITY_EDITOR || CROWNMERE_ACCEPTANCE
using System.Collections;
using UnityEngine;
using Ascension.Workshop;
using Ascension.Settlers;

namespace Ascension
{
    public partial class Survey
    {
        bool recording;
#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartFilm()
        {
            if(!ShowcasePlayer.Option("-recordSettlement"))return;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            var field=UnityEngine.Object.FindAnyObjectByType<Survey>();
            field.StartCoroutine(RenderTrial.Guard(field.RecordSettlement(),true));
        }
#endif
        IEnumerator RecordSettlement()
        {
            yield return null;
            using var film=new Film("CrownmereFilm");
            // Role and LOD swaps can change vertex layouts in Update. Wait until
            // Unity has skinned the new meshes before asking URP for this frame.
            var skinReady=new WaitForEndOfFrame();
            manualScenery=recording=true;
            living.ResetSettlement();
            living.SetRate(1);
            var s=Village;
            var home=w.Pos(s.Home);
            var plot=w.Pos(w.ID(14,81));
            follow=false;
            hidePanels=hideTags=true;
            cam.enabled=false;
            cam.aspect=16f/9;
            Vector3 Foot(int id)=>LogicalPosition(s.Find(id));
            int chops=0,nails=0;
            float axeError=0,benchError=0;
            void WatchTools()
            {
                // Inspect the rendered transform after both the animation blend
                // and the hand sockets. Only sample settled, normal-size strokes.
                if(cam.orthographicSize>10)return;
                foreach(var unit in residents.Values)
                {
                    if(!unit.visible||unit.stroke<.529f||unit.stroke>.589f)continue;
                    bool timber=unit.cutting>=0;
                    var tool=unit.body.Find(timber?"Appearance/Equipment/Axe":"Appearance/Equipment/Mallet");
                    var tip=tool.TransformPoint(Performer.Edge(timber));
                    float error=1000*Vector3.Distance(tip,unit.contact);
                    if(timber){axeError=Mathf.Max(axeError,error);chops++;}
                    else {benchError=Mathf.Max(benchError,error);nails++;}
                }
            }
            int chapter=-1;
            void View(int n,string subject,string detail,Vector3 point,float size,float angle,bool track=false)
            {
                bool cut=n!=chapter;
                if(cut)
                {
                    film.Mark(subject,detail);
                    chapter=n;
                }
                focus=track&&!cut?Vector3.Lerp(focus,point,.18f):point;
                yaw=angle;
                cam.orthographicSize=size;
            }
            void Step()
            {
                living.Advance(Film.Step);
                Answer();
            }
            try
            {
                for(int j=0;j<Film.Fps*4;j++)
                {
                    float u=j/(Film.Fps*4f);
                    Step();
                    View(0,"CROWNMERE","Five idle founders   /   One campsite",home+new Vector3(-.9f,.38f,-1.69f),3.44f-.18f*u,-29+12*u);
                    RenderSettlement();
                    yield return skinReady;
                    SubmitScenery();
                    film.Shoot(cam);
                    yield return null;
                }
                AssignCrew();
                int start=s.ticks;
                // Cut between live camera angles. Only the same simulation, role
                // assignments and blueprint used by the player drive the actors.
                for(int j=0;j<Film.Fps*55;j++)
                {
                    float t=j*Film.Step;
                    Step();
                    if(t<2.7f)
                        View(1,"ASSIGNMENTS","Two Lumberjacks   /   Gatherer   /   Builder   /   Scout",
                            Vector3.Lerp(home,plot,.28f)+new Vector3(0,.38f,-2.1f),4.56f+t*.16f,-18);
                    else if(t<5.5f)
                        View(2,"TIMBER","Bram and Ada choose their own trees",
                            Foot(2)-Vector3.forward*.29f,2.08f,258+4*(t-2.7f),true);
                    else if(t<8.05f)
                        View(3,"BERRIES","Cora harvests berries for the camp",
                            Foot(3)-Vector3.forward*.24f,1.88f,299+4*(t-5.5f),true);
                    else if(t<10.9f)
                        View(4,"HAULING","Freshly cut wood is still in transit",Foot(2),2.28f,140,true);
                    else if(t<14.7f)
                        View(5,"CAMP STORAGE","Stock increases when a load reaches storage",home+new Vector3(-.41f,.34f,-1.61f),2.93f,-46+3*(t-10.9f));
                    else if(t<20.6f)
                        View(6,"FRONTIER","Linn explores the edge of known land",Foot(5),3.5f,143,true);
                    else if(t<24.3f)
                        View(7,"SCOUTING","Discovery opens new ground",Foot(5),Mathf.SmoothStep(4.2f,11f,(t-20.6f)/3.7f),127,true);
                    else if(t<30.2f)
                        View(8,"LUMBER SHED","Edric waits for 24 delivered wood",Vector3.Lerp(plot,home,.45f)+new Vector3(0,.4f,-1.78f),4.48f,-12);
                    else if(t<37.4f)
                        View(9,"CONSTRUCTION","The Builder claims the site and raises the frame",plot+new Vector3(0,.36f,-1.03f),2.46f,-60+3.2f*(t-30.2f));
                    else if(t<44.6f)
                        View(10,"JOINERY","The roof goes on and the shed opens",plot+new Vector3(0,.37f,-.99f),2.61f,-37+1.4f*(t-37.4f));
                    else if(t<51.7f)
                        View(11,"LOCAL DELIVERY","A shorter return from the trees",plot+new Vector3(.36f,.36f,-1.51f),2.98f,-29.4f);
                    else
                        View(12,"THE SETTLEMENT","One workforce   /   Two places to deliver wood",Vector3.Lerp(plot,home,.5f)+new Vector3(0,.47f,-1.9f),
                            Mathf.SmoothStep(4.65f,5.32f,(t-51.7f)/3.3f),-13);
                    RenderSettlement();
                    WatchTools();
                    yield return skinReady;
                    SubmitScenery();
                    film.Shoot(cam);
                    yield return null;
                }
                s.Validate();
                Debug.Log($"TRIAL FILM CONTACT {chops} axe samples {axeError:F3} mm max, {nails} mallet samples {benchError:F3} mm max");
                AssertTrial(chops>12&&nails>5&&axeError<15&&benchError<15,"work contact in the rendered scene");
                AssertTrial(s.ticks-start>=549&&s.completedProjects==1&&s.woodDelivered==s.wood+24,"film does not match productive work");
                Debug.Log($"TRIAL FILM SIM {s.ticks-start} ticks, {s.woodDelivered} wood, {s.food} food");
            }
            finally
            {
                cam.enabled=true;
                manualScenery=recording=false;
            }
        }
    }
}
#endif
