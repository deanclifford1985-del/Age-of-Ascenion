using UnityEngine;
using Ascension.Workshop;
using Ascension.Settlers;
using static UnityEngine.Mathf;

namespace Ascension
{
    public partial class Survey
    {
        static readonly string[] Wardrobe={ "Settler", "Lumberjack", "Gatherer", "Builder", "Ranger", "Farmer", "Fisher", "Miner" };
        static readonly string[] Stage={ "", "I", "II", "III", "IV" };
        bool hidePanels,hideTags;

        // A display choice only. An appointment, title or reassignment cannot
        // consume training or promote a person by changing their presentation.
        internal static int VisualRank(Person p)
        {
            int skill=p.Skill;
            if(p.Role==Job.Idle)
            {
                foreach(var trade in Trades)skill=Max(skill,p.bio.Skill(trade));
            }
            return skill>=75?4:skill>=50?3:skill>=25?2:1;
        }

        sealed class PersonView
        {
            public Transform body,standard;
            public int standardRank;
            public Texture2D portrait;
            public string role;
            public Rect label;
            public Performer actor;
            public int previousTick=-1, shownRank;
            public Job dressed,equipment;
            public Vector3 before,last,stance;
            public bool positioned;
            public float lastTime=-1,phase,poseDue,receiving=-1;
            public int paid;
            public float height,stroke;
            public int cutting=-1;
            public Vector3 contact;
            public bool visible=true;
            public float lastPose;
            public Goods shownLoad;
            public Work shownWork;
        }

        Vector3 LogicalPosition(Person p)
        {
            var point=w.Pos(p.cell);
            return p.Next<0?point:Vector3.Lerp(point,w.Pos(p.Next),p.fraction);
        }

        void RememberPositions()
        {
            if(Field!=null)return;
            foreach(var p in Village.people)
                if(residents.TryGetValue(p.Id,out var view))
                {
                    view.previousTick=Village.ticks;
                    view.before=LogicalPosition(p);
                }
        }

        Job Equipment(Person p)
        {
            if(p.work==Work.Drilling)return p.course;
            if(p.Role!=Job.Harvester)return p.Role;
            Job method=p.load>0?p.cargoTrade:p.ticket>=0?Settlement.Method(Village.jobs[p.ticket].type):p.lastFoodMethod;
            return method switch
            {
                Job.Fisher or Job.Farmer=>method,Job.Hunter=>Job.Scout,_=>Job.Gatherer
            };
        }

        void FitRole(Person p,PersonView view)
        {
            var trade=p.work==Work.Drilling?p.course:p.Role;
            int tier=trade==p.Role?VisualRank(p):Clamp(1+p.bio.Skill(trade)/25,1,4);
            bool grove=p.bio.nation==Nation.Grove;
            view.equipment=Equipment(p);
            string gear=view.equipment switch
            {
                Job.Melee=>grove?"Wood Elf Warrior":"Swordsman",
                Job.Archer=>grove?"Dryad":"Longbowman",
                Job.Caster=>grove?"Druid":"Archmage",
                Job.Centaur=>"Centaur",
                Job.Artisan=>"Builder",
                Job.Idle when grove=>"Grove Tender",
                Job.Scout when grove=>"Sprite",
                _=>(uint)view.equipment<Wardrobe.Length?Wardrobe[(int)view.equipment]:Wardrobe[0]
            };
            // Extra residents reuse an existing look until recruitment art is
            // approved. Identity, selection and all subscriptions use p.Id.
            int look=1+(p.Id-1)%5;
            var costume=new Costume(gear,tier,look,grove);
            view.dressed=trade;
            view.role=p.work==Work.Drilling?"Training":Career.Profession(p.Role);
            view.shownRank=tier;
            if(view.actor==null)
            {
                view.portrait=Resources.Load<Texture2D>("Founders/"+look);
                view.height=look switch { 1=>1.65f, 2=>1.77f, 3=>1.68f, 4=>1.83f, _=>1.73f };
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
            if((drill?p.course:p.Role)!=u.dressed || Equipment(p)!=u.equipment || !drill && (VisualRank(p)!=u.shownRank||u.role=="Training"))FitRole(p,u);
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
            bool moving=p.Next>=0&&p.blocked.Length==0;
            bool run=moving&&(p.work==Work.Exploring||p.work==Work.Returning);
            float stride=Workshop.Motion.CycleLength(run,p.load>0);
            if(moving)u.phase=Repeat(u.phase+delta.magnitude/(u.height*size*stride),1);
            var face=moving?w.Pos(p.Next)-point:Vector3.zero;
            float reach=.615f,hitY=Workshop.Motion.CutHeight;
            u.stroke=-1;
            u.cutting=-1;
            var stance=Vector3.zero;
            int task=p.work==Work.Crafting?Village.Commission(p.commission).station-1:
                p.work==Work.Repairing?p.Current.reference-1:p.ticket;
            if(p.Busy && task>=0)
            {
                var t=Village.jobs[task];
                Vector3 target=w.Pos(t.cell);
                float depth=t.type==SiteType.Berries?.28f:t.type==SiteType.Crop?1.06f:.072f;
                if(t.type==SiteType.Project)
                {
                    depth=CrownYard.BenchDepth(.1f*u.height);
                    hitY=CrownYard.BenchTop/u.height;
                }
                if(t.type==SiteType.Tree&&forest.TryGetValue(t.cell,out var item))
                {
                    u.cutting=t.cell;
                    var matrix=item.original;
                    Vector3 basePoint=matrix.GetColumn(3);
                    float scale=Woodland.Size(matrix);
                    float y=(point.y+hitY*u.height-basePoint.y)/scale;
                    target=basePoint+matrix.rotation*Woodland.Bend(y)*scale;
                    depth=.082f*scale;
                }
                face=target-point;
                face.y=0;
                float wanted=t.type==SiteType.Project?.51f:t.type==SiteType.Berries?.447f:.592f;
                float adjust=Clamp(face.magnitude-depth-wanted*u.height,-.246f,.286f);
                stance=face.normalized*adjust;
                reach=Clamp((face.magnitude-depth-adjust)/u.height,.438f,.673f);
                u.contact=point+stance+face.normalized*(u.height*reach)+Vector3.up*(u.height*hitY);
                if(t.type==SiteType.Project)u.contact+=Vector3.right*(u.height*.1f);
            }
            if(p.lastPaid!=u.paid)
            {
                // A replay can skip past multiple deliveries. Do not play an
                // earlier deposit over a different load already in transit.
                if(!fresh&&p.load==0&&p.lastPaid>u.paid)u.receiving=now;
                u.paid=p.lastPaid;
            }
            if(drill)face=w.Pos(Village.DrillCenter(p))-point;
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
            u.stance=fresh?stance:Vector3.MoveTowards(u.stance,stance,dt*1.63f);
            u.body.position=point+u.stance;
            u.body.localScale=Vector3.one*size;
            int lod=cam.orthographicSize<8?0:cam.orthographicSize<21?1:2;
            var window=cam.WorldToViewportPoint(point+Vector3.up);
            bool visible=fresh||p.Id==living.SelectedId||window.x>-.14f&&window.x<1.14f&&window.y>-.23f&&window.y<1.23f;
            // Off-camera Scouts still need a posed body in the discovery frame.
            if(!visible && p.work==Work.Discovering)
                foreach(var c in Village.choices)
                    if(c.person==p.Id && c.needsView){visible=true;lod=0;break;}
            if(u.visible!=visible)
            {
                u.visible=visible;
                u.actor.root.gameObject.SetActive(visible);
                u.poseDue=-1;
            }
            // In a wide view, stagger distant poses while updating positions,
            // cargo and transitions immediately. A low frame rate never adds
            // another delay to an already late pose.
            if(visible && lod==2 && Village.people.Count>64 && !fresh && p.Id!=living.SelectedId &&
               u.actor.Detail==lod && u.shownLoad==p.cargo && u.shownWork==p.work &&
               Time.unscaledTime-u.lastPose<.084f && (Time.frameCount+p.Id)%3!=0)return;
            if(!visible||now<u.poseDue&&u.actor.Detail==lod&&p.load==0&&now-u.receiving>.34f)return;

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
            else if(p.work is Work.Repairing or Work.Crafting)
            {
                act=ActionPose.Build;
                progress=Repeat((Village.clock+living.SimulationRemainder)*1.5f,1);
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
            var motion=new Workshop.Motion(act,now,u.phase,progress,load)
            {
                grain=p.cargoTrade==Job.Farmer, reach=reach, contactY=hitY, turn=Clamp(heading/90,-1,1),walking=moving,running=run,drill=drill
            };
            if((act==ActionPose.Chop||act==ActionPose.Build)&&Abs(heading)<16)u.stroke=progress;
            u.actor.Play(motion,lod);
            u.lastPose=Time.unscaledTime;
            u.shownLoad=p.cargo;
            u.shownWork=p.work;
            u.poseDue=now+(lod==2?.094f:0);
        }
    }
}
