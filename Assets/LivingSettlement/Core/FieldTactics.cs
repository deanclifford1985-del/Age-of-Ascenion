using System;
using System.Collections.Generic;
using System.Linq;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Crossing
    {
        public bool computer=true;

        partial void Commanders()
        {
            if(computer && ticks>=Opponent.nextCall)Opposition();
            Think(crown);
            Think(grove);
            void Think(FieldCompany side)
            {
                foreach(var order in side.orders)
                    if(ticks>=order.nextReview)ReviewOrder(side,order);
            }
        }

        void Opposition()
        {
            var side=Opponent;
            side.nextCall=ticks+24;
            // Reassess a completed withdrawal or an unresolved standoff.
            // Only friendly damage, public control and shared sight are inputs.
            if(side.present && !Contested || side.units.Any(f=>f.injured>=0 && ticks-f.injured<60))
                side.quiet=ticks;
            if(side.orders.Count>0)
            {
                var previous=side.orders[0];
                if(previous.retiring)
                {
                    if(ticks-previous.deadline<120)return;
                    var final=Propose(side,previous.leader,Mission.Capture,Center,previous.force,0,0);
                    if(Deploy(side,final,true)){side.reacted++;side.quiet=ticks;}
                    return;
                }
                if(ticks-Max(previous.depart,side.quiet)<250)return;
                // The keep blocks line of fire across the island. Take one
                // flank to make a new approach instead of guarding forever.
                int flank=map.ID(80,side.reacted%2==0?76:84);
                var revision=Propose(side,previous.leader,Mission.Capture,flank,previous.force,0,0);
                if(Deploy(side,revision,true)){side.reacted++;side.quiet=ticks;}
                return;
            }
            var chosen=side.Officers.OrderByDescending(u=>u.Person.bio.Capacity).FirstOrDefault();
            if(chosen==null)
            {
                var officer=side.units.Where(f=>f.Alive && f.Person.bio.stars>0)
                    .OrderByDescending(f=>f.Person.bio.stars).FirstOrDefault();
                if(officer!=null && Appoint(side,officer.id,recall:true))chosen=officer;
            }
            if(chosen!=null)
            {
                var ids=Recommend(side,chosen.id,Mission.Capture,Center);
                var plan=Propose(side,chosen.id,Mission.Capture,Center,ids,4,15);
                Deploy(side,plan,true);
            }
            // No more officers. The known objective is public. Survivors
            // act on the same local attack-move rules as a human formation.
            var spare=side.units.Where(f=>f.Alive && side.Serving(f.id)==null && f.Goal==null &&
                (!Inside(f) || Contested && ticks-side.quiet>=250) && ticks>=side.alertUntil).Select(f=>f.id).ToList();
            if(spare.Count>0)
            {
                bool flank=Contested && ticks-side.quiet>=250;
                Direct(side,spare,FieldAction.AttackMove,flank?map.ID(80,side.reacted%2==0?76:84):Center);
                if(flank){side.reacted++;side.quiet=ticks;}
            }
        }

        Fighter Threat(FieldCompany a,FieldOrder o,int origin)
        {
            var officer=a.Find(o.leader);
            var b=officer.Person.bio;
            int best=int.MaxValue;
            Fighter target=null;
            foreach(var e in Rival(a).units)
            {
                if(!e.Alive || !a.Sees(e.Cell))continue;
                int distance=Distance2(origin,e.Cell);
                int sight=7+b.wisdom/14;
                if(distance>sight*sight && o.task!=Mission.Assault)continue;
                int weight=distance*5;
                if(b.intelligence>=50)weight+=e.HealthPercent*2;
                if(e.stats.missile>0)weight-=o.task==Mission.Raid?350:b.wisdom;
                if(e==AtKey(o.focus))weight-=85;
                if(e.Person.bio.commanding)weight-=b.intelligence;
                if(weight<best){best=weight;target=e;}
            }
            return target;
        }

        // Each order has its own cadence. The deadline prevents distant orders
        // or moving escorts from forcing a new search on every step.
        void ReviewOrder(FieldCompany side,FieldOrder o)
        {
            var officer=side.Find(o.leader);
            var b=officer.Person.bio;
            o.nextReview=ticks+Max(4,17-b.intelligence/11-b.leadership/16);
            int vitality=officer.hp;
            foreach(int id in o.force)vitality+=side.Find(id).hp;
            bool breakLine=o.retreat>0 && 100L*vitality<=(long)o.originalHealth*o.retreat;
            if(!o.retiring && (breakLine || o.task==Mission.Escort && o.ward==0))
            {
                o.retiring=true;
                o.decision=breakLine?"Below the agreed strength. Retreating.":"Escort lost. Returning to the bank.";
            }
            int aim=o.marker;
            int pivot=o.task==Mission.Escort && o.ward>0?side.Find(o.ward).Cell:officer.Cell;
            var enemy=Threat(side,o,pivot);
            o.focus=enemy?.Key??0;
            if(enemy!=null)o.lastSeen=enemy.Cell;
            bool hold=false;
            var kind=FieldAction.AttackMove;
            if(o.retiring)
            {
                aim=side.Home;
                hold=true;
                kind=FieldAction.FallBack;
            }
            else switch(o.task)
            {
                case Mission.Defend:
                    hold=true;
                    o.decision=enemy==null?"Guarding the marked ground":"Defending against visible contact";
                    break;
                case Mission.Patrol:
                    if(o.phase%2==1)aim=o.anchor;
                    if(Distance2(officer.Cell,aim)<=5 && (o.arrival<0 || ticks-o.arrival>20))
                    {
                        o.phase++;
                        o.arrival=ticks;
                        aim=o.phase%2==0?o.marker:o.anchor;
                    }
                    o.decision=o.phase%2==0?"Patrol toward the marker":"Patrol back to the rally";
                    break;
                case Mission.Capture:
                    hold=true;
                    o.decision=Inside(officer)?Contested?"Contesting the keep":"Holding the keep":"Taking the objective";
                    break;
                case Mission.Raid:
                    if(o.arrival<0 && (Distance2(officer.Cell,o.marker)<26 || enemy!=null))
                        o.arrival=ticks;
                    if(o.arrival>=0 && ticks-o.arrival>=Max(65,165-b.wisdom))
                    {
                        o.returned=true;
                        o.decision="Raid complete. Breaking contact.";
                        hold=true;
                        kind=FieldAction.FallBack;
                        aim=o.anchor;
                    }
                    else
                    {
                        if(enemy!=null && Distance2(enemy.Cell,o.marker)<=169)aim=enemy.Cell;
                        o.decision=enemy==null?"Raiding the marked ground":"Striking a visible target";
                    }
                    break;
                case Mission.Assault:
                    if(enemy!=null)aim=enemy.Cell;
                    o.decision=enemy==null?"Advancing on the marked ground":"Pressing a visible enemy";
                    break;
                case Mission.Escort:
                    aim=pivot;
                    hold=true;
                    o.decision=enemy==null?"Keeping pace with "+side.Find(o.ward).Person.Name:"Covering the escort";
                    break;
                case Mission.Retreat:
                    hold=true;
                    kind=FieldAction.FallBack;
                    o.decision="Breaking contact at once";
                    break;
                case Mission.Regroup:
                    hold=true;
                    kind=FieldAction.Move;
                    o.decision="Reforming at the marker";
                    break;
            }

            bool withdraw=kind==FieldAction.FallBack;
            bool depart=o.aim<0;
            bool redirect=depart || Distance2(o.aim,aim)>4 || o.phase!=o.revisions ||
                withdraw && o.deadline==0;
            if(redirect)
            {
                o.aim=aim;
                o.revisions=o.phase;
                if(withdraw)o.deadline=Max(1,ticks);
                var rank=Force(side,o.force);
                // The command standard stays near the second rank. Assign
                // front-to-back first so bows aren't ordered into melee.
                rank.Insert(Min(5,rank.Count),officer);
                var used=new HashSet<int>();
                // Reserve the command post before assigning other slots.
                // An escort forms around a moving ally, not on top of it.
                bool escort=o.task==Mission.Escort && !o.retiring;
                used.Add(aim);
                for(int i=0;i<rank.Count;i++)
                {
                    var f=rank[i];
                    int slot=f==officer && !escort?aim:Slot(side,aim,i,rank.Count,used,escort?1:2);
                    if(!withdraw && (f.release>0 || f.enemy!=0 && SeenBy(side,f.enemy) is Fighter t && InReach(f,t)))
                    {
                        // Retarget after the current confirmed windup,
                        // never reset attack timing to gain an extra hit.
                        f.orders.Clear();
                        f.orders.Add(new FieldGoal{action=kind,cell=slot});
                        f.hold=false;
                        f.ClearPath();
                    }
                    else f.NewOrder(kind,slot);
                    // Follow the previewed route until contact, a traffic
                    // detour or a more recent instruction changes the plan.
                    if(depart && f==officer && f.Cell==o.anchor && f.next<0 && slot==o.marker)
                    {
                        f.destination=slot;
                        f.path.AddRange(o.route);
                    }
                }
            }

            foreach(var f in side.units)
            {
                if(!f.Alive || !o.Contains(f.id))continue;
                if(f.Goal==null && hold && Distance2(f.Cell,aim)<=64)f.hold=true;
                if(f.Goal==null && f.next<0 && Distance2(f.Cell,aim)>64 && f.enemy==0 &&
                   f.retreatUntil<=ticks)f.NewOrder(kind,Nearby(aim));
                if(hold && !withdraw && f.Goal!=null && f.Goal.action==FieldAction.AttackMove &&
                   f.enemy!=0 && Distance2(f.Cell,aim)>81 && Distance2(f.Cell,f.Goal.cell)>49 &&
                   Distance2(officer.Cell,aim)<=25 && f.release==0)
                {
                    // A defender leashing a target away from the post stops
                    // pursuit. It may engage again when back in the formation.
                    f.Goal.action=FieldAction.Move;
                }
                if(!withdraw && f.nerve<f.stats.morale && ticks-f.injured>=15 &&
                    Distance2(f.Cell,officer.Cell)<=25)
                    f.nerve=Min(f.stats.morale,f.nerve+1+b.leadership/40);
            }
        }

        partial void CheckLeadership()
        {
            foreach(var side in new[]{crown,grove})
            {
                var used=new HashSet<int>();
                foreach(var o in side.orders)
                {
                    var actor=side.Find(o.leader);
                    Require((uint)o.task<=7 && actor!=null && actor.Alive && actor.Person.bio.commanding &&
                        used.Add(o.leader) && o.force.Count<=actor.Person.bio.Capacity &&
                        CanStand(o.anchor) && CanStand(o.marker) && (o.aim<0 || CanStand(o.aim)) &&
                        (o.ward==0 || side.Find(o.ward) is {Alive:true} && o.ward!=o.leader) &&
                        o.originalHealth>0 && (uint)o.retreat<=90 && (uint)o.rally<=30 &&
                        o.count>=1+o.force.Count && o.count<=Size && o.depart>=0 && o.nextReview>=0,
                        "field commission");
                    foreach(int id in o.force)
                        Require(side.Find(id) is {Alive:true} troop && !troop.Person.bio.commanding &&
                            id!=o.ward && used.Add(id),"command attachment");
                    int last=o.anchor;
                    foreach(int cell in o.route)
                    {
                        Require(CanStand(cell) && Distance2(last,cell)==1,"commission route");
                        last=cell;
                    }
                    Require(last==o.marker,"commission marker");
                }
            }
        }
    }
}
