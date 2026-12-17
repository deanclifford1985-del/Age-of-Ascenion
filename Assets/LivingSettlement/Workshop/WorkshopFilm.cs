#if UNITY_EDITOR || CROWNMERE_ACCEPTANCE
using System.Collections;
using UnityEngine;
using Ascension.Settlers;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;
namespace Ascension.Workshop
{
    // Action studies on the isolated gallery camera. No orders or combat events.
    internal static class WorkshopFilm
    {
        internal static IEnumerator Record(UnitShowcase stage)
        {
            stage.Manual=true;stage.labels=false;
            using var film=new Film("WorkshopFilm");
            void Set(string[] roles,int[] ranks=null,float pitch=9,float scale=1)
            {
                stage.roles=roles;stage.ranks=ranks;
                stage.columns=roles.Length;stage.allRanks=false;
                stage.forceLod=0;
                stage.Assemble();
                stage.Lens.enabled=false;
                stage.Lens.aspect=16f/9;
                stage.View(16f/9,pitch,scale);
            }
            var skinReady=new WaitForEndOfFrame();
            int used=0;
            IEnumerator Shot(int frames,string chapter,string subtitle,float initial,float final,System.Func<int,float,Motion> demo)
            {
                film.Mark(chapter,subtitle);
                for(int j=0;j<frames;j++)
                {
                    float t=j*Film.Step;
                    for(int i=0;i<stage.actors.Count;i++)
                    {
                        var actor=stage.actors[i];
                        var m=demo(i,t);
                        used|=1<<(int)m.action;
                        float angle=Lerp(initial,final,j/(float)frames);
                        if(m.action==ActionPose.Turn)angle+=112*Sin(m.fraction*PI);
                        actor.root.localRotation=Q(0,angle);
                        actor.Play(m,0);
                    }
                    yield return skinReady;
                    film.Shoot(stage.Lens);
                    yield return null;
                }
            }
            IEnumerator Ride(bool run,string chapter,string subtitle)
            {
                film.Mark(chapter,subtitle);
                const int frames=144;
                float cadence=run?1.55f:1.12f;
                float distance=Motion.HoofStroke(run)/Motion.HoofPlant(run);
                var camera=stage.Lens.transform;
                stage.Lens.orthographicSize=1.89f;
                camera.rotation=Q(9,run?13:20);
                Footing.Course(true,stage.transform.position.z);
                try
                {
                    foreach(var actor in stage.actors)actor.Restart();
                    for(int j=0;j<frames;j++)
                    {
                        float t=j*Film.Step;
                        float cycle=t*cadence;
                        float x=-cycle*distance*stage.actors[0].root.localScale.x;
                        float pan=Lerp(-.16f,.16f,j/(float)(frames-1));
                        camera.position=stage.transform.position+V(x+pan-(run?.71f:0),.96f,0)-camera.forward*92;
                        for(int i=0;i<stage.actors.Count;i++)
                        {
                            var actor=stage.actors[i];
                            actor.root.localRotation=Q(0,270);
                            actor.root.localPosition=V(x+(i-.5f)*(run?3.07f:2.72f),0,0);
                            actor.Play(new Motion(run?ActionPose.Run:ActionPose.Walk,t,cycle+i*.31f),0);
                        }
                        yield return skinReady;
                        film.Shoot(stage.Lens);
                        yield return null;
                    }
                }
                finally { Footing.Course(false); }
            }
            static Motion Pose(ActionPose action,float t,float rate=1,float progress=-1,Goods goods=Goods.None)
            {
                float f=Repeat(t*rate,1);
                return new Motion(action,t,f,progress<0?f:progress,goods)
                {
                    walking=action is ActionPose.Run or ActionPose.Walk or ActionPose.Carry,
                    turn=action==ActionPose.Turn?Cos(progress*PI):0
                };
            }
            Set(new[]{"Settler","Lumberjack","Gatherer","Builder","Ranger"},null,9,1.06f);
            var work=new[]{ActionPose.Wait,ActionPose.Chop,ActionPose.Gather,ActionPose.Build,ActionPose.Scout};
            var motion=Shot(90,"THE CROWN","Settler     /     Lumberjack     /     Gatherer     /     Builder     /     Ranger",144,199,
                (i,t)=>Pose(ActionPose.Idle,t+i*.33f));
            while(motion.MoveNext())yield return motion.Current;
            motion=Shot(174,"AT WORK","Waiting, chopping, gathering, building and surveying",199,153,
                (i,t)=>Pose(work[i],3+t,i==3?1.42f:i==2?1.27f:i==1?.95f:1));
            while(motion.MoveNext())yield return motion.Current;
            Set(new[]{"Lumberjack","Gatherer","Ranger"},new[]{1,1,2},8,1.12f);
            motion=Shot(204,"ON THE MOVE","Pick up    /    Carry    /    Deposit    /    Turn",124,203,(i,t)=>
            {
                if(i==2)return t<2.6f?Pose(ActionPose.Walk,t,1.05f):t<5.1f?Pose(ActionPose.Run,t,1.71f):Pose(ActionPose.Turn,t,1,(t-5.1f)/1.7f);
                if(t<1)return Pose(ActionPose.Pickup,t,1,t);
                Goods cargo=i==0?Goods.Wood:Goods.Food;
                if(t<4.5f)return Pose(ActionPose.Carry,t,.83f,-1,cargo);
                if(t<5.5f)return Pose(ActionPose.Deposit,t,1,t-4.5f,cargo);
                return Pose(ActionPose.Idle,t);
            });
            while(motion.MoveNext())yield return motion.Current;
            Set(new[]{"Lumberjack","Lumberjack","Lumberjack","Lumberjack"},new[]{1,2,3,4},10,1.05f);
            motion=Shot(132,"LUMBERJACK    I – IV","Equipment changes separately from command rank",209,137,
                (i,t)=>Pose(ActionPose.Chop,t,.93f));
            while(motion.MoveNext())yield return motion.Current;
            Set(new[]{"Grove/Grove Tender","Grove/Sprite","Grove/Dryad"},new[]{1,3,4},9,1.13f);
            motion=Shot(129,"THE GROVE","Grove Tender     /     Sprite     /     Dryad",147,221,
                (i,t)=>Pose(ActionPose.Idle,t));
            while(motion.MoveNext())yield return motion.Current;
            Set(new[]{"Mounted Knight","Royal Paladin"},new[]{3,4});
            motion=Ride(false,"CROWN CAVALRY","Mounted Knight III    /    Royal Paladin IV     ·     Walk");
            while(motion.MoveNext())yield return motion.Current;
            Set(new[]{"Grove/Centaur","Grove/Elder Centaur"},new[]{3,4});
            motion=Ride(true,"GROVE CAVALRY","Centaur III    /    Elder Centaur IV     ·     Run");
            while(motion.MoveNext())yield return motion.Current;
            Set(new[]{"Grove/Treewalker","Grove/Ancient Treewalker"},new[]{3,4},6,1.16f);
            motion=Shot(144,"FLOWERING CANOPY","Treewalker III     /     Ancient Treewalker IV",137,212,
                (i,t)=>Pose(t<3.2f?ActionPose.Walk:ActionPose.Idle,t,.79f));
            while(motion.MoveNext())yield return motion.Current;
            Set(new[]{"Catapult","Trebuchet"},new[]{3,4},17,1.26f);
            motion=Shot(162,"SIEGE WORKSHOP","Catapult III and Trebuchet IV    /    Mechanical study",123,163,
                (i,t)=>Pose(ActionPose.Build,t));
            while(motion.MoveNext())yield return motion.Current;
            if(used!=4095)throw new System.InvalidOperationException("Missing action in the reel");
            Debug.Log("TRIAL FILM All 12 poses sampled");
        }
    }
}
#endif
