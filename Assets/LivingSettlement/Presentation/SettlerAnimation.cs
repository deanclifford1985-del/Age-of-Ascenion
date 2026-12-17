using UnityEngine;
using Ascension.Workshop;
using Ascension.Settlers;
using static UnityEngine.Mathf;

namespace Ascension
{
    public partial class Survey
    {
        static readonly string[] Wardrobe={ "Settler", "Lumberjack", "Gatherer", "Builder", "Ranger" };
        static readonly string[] Stage={ "", "I", "II", "III", "IV" };
        bool hidePanels,hideTags;

        // A display choice only. An appointment, title or reassignment cannot
        // consume training or promote a person by changing their presentation.
        internal static int VisualRank(Person p)
        {
            int skill=p.Skill;
            if(p.Role==Job.Idle)
            {
                for(int n=1;n<Wardrobe.Length;n++)skill=Max(skill,p.bio.Skill((Job)n));
            }
            return skill>=75?4:skill>=50?3:skill>=25?2:1;
        }

        sealed class PersonView
        {
            public Transform body;
            public Texture2D portrait;
            public string role;
            public Rect label;
            public Performer actor;
            public int previousTick=-1, shownRank;
            public Job dressed;
            public Vector3 before,last;
            public bool positioned;
            public float lastTime=-1,distance,poseDue,receiving=-1;
            public int paid;
            public float height;
            public bool visible=true;
        }

        Vector3 LogicalPosition(Person p)
        {
            var point=w.Pos(p.cell);
            return p.Next<0?point:Vector3.Lerp(point,w.Pos(p.Next),p.fraction);
        }

        void RememberPositions()
        {
            foreach(var p in Village.people)
                if(residents.TryGetValue(p.Id,out var view))
                {
                    view.previousTick=Village.ticks;
                    view.before=LogicalPosition(p);
                }
        }

        void FitRole(Person p,PersonView view)
        {
            var trade=p.work==Work.Drilling?p.course:p.Role;
            int tier=trade==p.Role?VisualRank(p):Clamp(1+p.bio.Skill(trade)/25,1,4);
            bool grove=p.bio.nation==Nation.Grove;
            string gear=trade switch
            {
                Job.Melee=>grove?"Wood Elf Warrior":"Swordsman",
                Job.Archer=>grove?"Dryad":"Longbowman",
                Job.Caster=>grove?"Druid":"Archmage",
                Job.Centaur=>"Centaur",
                Job.Idle when grove=>"Grove Tender",
                Job.Scout when grove=>"Sprite",
                _=>(uint)trade<Wardrobe.Length?Wardrobe[(int)trade]:Wardrobe[0]
            };
            var costume=new Costume(gear,tier,p.Id,grove);
            view.dressed=trade;
            view.role=p.work==Work.Drilling?"Training":p.Role.ToString();
            view.shownRank=tier;
            if(view.actor==null)
            {
                view.portrait=Resources.Load<Texture2D>("Founders/"+p.Id);
                view.height=p.Id switch { 1=>1.65f, 2=>1.77f, 3=>1.68f, 4=>1.83f, _=>1.73f };
                Transform figure=WorkshopLibrary.Child(view.body,"Appearance");
                figure.localScale=Vector3.one*view.height;
                Footing.Create(figure);
                view.actor=new Performer(figure,costume,true);
            }
            else view.actor.Dress(costume);
            view.poseDue=-1;
        }

        void PoseResident(PersonView u,Person p,float size)
        {
            bool drill=p.work==Work.Drilling;
            if((drill?p.course:p.Role)!=u.dressed || !drill && (VisualRank(p)!=u.shownRank||u.role=="Training"))FitRole(p,u);
            float now=living.PresentationClock;
            bool fresh=!u.positioned||now<u.lastTime;
            float dt=fresh?0:Min(.25f,now-u.lastTime);
            var point=LogicalPosition(p);
            if(u.previousTick+1==Village.ticks&&u.previousTick>=0)
                point=Vector3.Lerp(u.before,point,living.Interpolation);
            Vector3 delta=point-u.last;
            delta.y=0;
            if(fresh||delta.sqrMagnitude>4)delta=Vector3.zero;
            u.last=point;
            u.positioned=true;
            u.lastTime=now;
            u.distance+=delta.magnitude/u.height;
            bool moving=p.Next>=0&&p.blocked.Length==0;
            var face=moving?w.Pos(p.Next)-point:Vector3.zero;
            float reach=.615f;
            if(p.Busy&&p.ticket>=0)
            {
                var t=Village.jobs[p.ticket];
                Vector3 target=w.Pos(t.cell);
                if(t.type==SiteType.Tree&&forest.TryGetValue(t.cell,out var item))
                    target=item.original.GetColumn(3);
                face=target-point;
                face.y=0;
                float depth=t.type==SiteType.Shed?1.21f:t.type==SiteType.Berries?.28f:.072f;
                float wanted=t.type==SiteType.Shed?.52f:t.type==SiteType.Berries?.447f:.592f;
                float adjust=Clamp(face.magnitude-depth-wanted*u.height,-.084f,.233f);
                point+=face.normalized*adjust;
                reach=Clamp((face.magnitude-depth-adjust)/u.height,.456f,.693f);
            }
            if(p.lastPaid!=u.paid)
            {
                if(!fresh&&p.lastPaid>u.paid)u.receiving=now;
                u.paid=p.lastPaid;
            }
            if(drill)face=w.Pos(Village.Home)-point;
            else if(p.work==Work.Ready)face=point-w.Pos(Village.Home);
            if(p.work==Work.Unloading||now-u.receiving<.27f)
                foreach(var depot in Village.stores)
                    if(depot.active&&depot.door==p.cell){face=w.Pos(depot.cell)-point;break;}
            face.y=0;
            float heading=0;
            if(face.sqrMagnitude>.001f)
            {
                var goal=Quaternion.LookRotation(face);
                heading=DeltaAngle(u.body.eulerAngles.y,goal.eulerAngles.y);
                u.body.rotation=fresh?goal:Quaternion.RotateTowards(u.body.rotation,goal,dt*695);
            }
            u.body.position=point;
            u.body.localScale=Vector3.one*size;
            int lod=cam.orthographicSize<8?0:cam.orthographicSize<21?1:2;
            var window=cam.WorldToViewportPoint(point+Vector3.up);
            bool visible=fresh||p.Id==living.SelectedId||window.x>-.14f&&window.x<1.14f&&window.y>-.23f&&window.y<1.23f;
            if(u.visible!=visible)
            {
                u.visible=visible;
                u.actor.root.gameObject.SetActive(visible);
                u.poseDue=-1;
            }
            if(!visible||now<u.poseDue&&u.actor.Detail==lod&&p.load==0&&now-u.receiving>.34f)return;

            bool run=moving&&(p.work==Work.Exploring||p.work==Work.Returning);
            var load=p.load>0?p.cargo:Goods.None;
            var act=moving?(load!=Goods.None?ActionPose.Carry:run?ActionPose.Run:ActionPose.Walk):
                p.work==Work.Waiting||p.work==Work.Unloading?ActionPose.Wait:ActionPose.Idle;
            float progress=0;
            if(p.work==Work.Harvesting)
            {
                float done=p.workDone+living.SimulationRemainder;
                float left=p.workNeeded-done;
                if(left<.56f)
                {
                    act=ActionPose.Pickup;
                    progress=Clamp01(1-left/.56f);
                }
                else
                {
                    act=p.Role==Job.Lumber?ActionPose.Chop:ActionPose.Gather;
                    float duration=Max(.1f,p.workNeeded-.56f);
                    progress=Repeat(done/duration*Max(1,RoundToInt(duration*(act==ActionPose.Chop?1.02f:1.27f))),1);
                }
            }
            else if(p.work==Work.Building)
            {
                act=ActionPose.Build;
                progress=Repeat((Village.jobs[p.ticket].progress/((float)Settlement.BuildUnits))*16+
                    living.SimulationRemainder*1.42f,1);
            }
            else if(p.work==Work.Hauling&&p.Next==p.destination&&p.fraction>.18f&&p.blocked.Length==0)
            {
                act=ActionPose.Deposit;
                progress=.70f*InverseLerp(.18f,1,p.fraction);
            }
            else if(p.work==Work.Unloading&&p.due-now<.35f)
            {
                act=ActionPose.Deposit;
                progress=.7f*Clamp01(1-(p.due-now)/.35f);
            }
            else if(now-u.receiving<.27f)
            {
                act=ActionPose.Deposit;
                progress=.7f+.3f*Clamp01((now-u.receiving)/.27f);
            }
            else if(p.Role==Job.Scout&&load==Goods.None&&(p.work==Work.Discovering||
                (run&&Repeat(now+.51f*p.Id,5.2f)<1.6f)))
                act=ActionPose.Scout;
            else if(moving&&Abs(heading)>54&&load==Goods.None)act=ActionPose.Turn;
            float loop=run?1.34f:load!=Goods.None?.84f:1.07f;
            var motion=new Workshop.Motion(act,now,Repeat(u.distance/loop,1),progress,load)
            {
                reach=reach, turn=Clamp(heading/90,-1,1),walking=moving,drill=drill
            };
            u.actor.Play(motion,lod);
            u.poseDue=now+(lod==2?.094f:0);
        }
    }
}
