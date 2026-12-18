using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void TestOrders()
        {
            var m=Crownmere();
            var b=Exercise(m);
            var a=b.crown;
            var chief=a.Find(12);
            int post=b.Nearby(m.ID(57,80));
            var troops=b.Recommend(a,12,Mission.Capture,b.Center);
            Check(troops.Count==11 && troops.Distinct().Count()==11 && troops.Last()==10 &&
                !b.NeedConsent(a,12,troops.Take(10)) && b.NeedConsent(a,12,troops),
                "A mixed company recommends the reluctant archer last and requires consent");
            var plan=b.Propose(a,12,Mission.Capture,b.Center,troops);
            Check(plan.depart>0 && plan.depart<=30 && plan.route.Last()==plan.marker &&
                b.ArrivalSeconds(a,chief,plan)>0 && !b.Deploy(a,plan) && a.orders.Count==0,
                "Preview a route and a rally deadline with no actions before confirmation");
            Check(b.Deploy(a,plan,true) && a.dispatches==1 && a.units.All(f=>f.hold) &&
                b.Propose(a,12,Mission.Patrol,post,new[]{12})==null &&
                b.Propose(a,12,Mission.Defend,post,new[]{2,2})==null &&
                b.Propose(a,4,Mission.Capture,post,new[]{3})==null &&
                b.Propose(a,12,Mission.Escort,post,new[]{1,2},escort:1)==null,
                "No self command, duplicate soldier, unappointed leader or merged escort");
            AdvanceField(b,plan.depart-1);
            Check(a.units.All(f=>f.next<0 && f.Goal==null),"Wait for the chosen rally");
            b.Tick();
            Check(chief.next==plan.route[0] && chief.path.SequenceEqual(plan.route.Skip(1)) &&
                a.units.Select(f=>f.Goal.cell).Distinct().Count()==12,
                "Use the proposed route and twelve separate destinations at departure");
            var restored=Crossing.Restore(m,b.Snapshot());
            AdvanceField(b,200);
            AdvanceField(restored,200);
            Check(b.Snapshot()==restored.Snapshot() && a.Leading(12).force.Count==11,
                "Exactly resume a traveling company including reservations and reviews");
            Check(b.Direct(a,new[]{1},FieldAction.Move,a.Home)==1 && a.Serving(1)==null &&
                a.Leading(12).force.Count==10 && a.Leading(12).count==11,
                "Direct intervention releases only the soldier being moved");
            b.Stop(a,new[]{12},true);
            Check(a.orders.Count==0 && a.Find(1).Goal!=null && a.units.Skip(1).All(f=>f.hold),
                "A direct order to the commander immediately recalls the remaining company");
            b.CheckBattle();

            b=Exercise(m);
            a=b.crown;
            chief=a.Find(12);
            Check(b.Appoint(a,1) && b.Propose(a,1,Mission.Patrol,post,Enumerable.Range(2,9))==null,
                "A Sergeant may not lead nine subordinates");
            Check(b.Deploy(a,b.Propose(a,1,Mission.Patrol,post,new[]{2,3,4})) &&
                b.Propose(a,12,Mission.Defend,post,new[]{3})==null &&
                b.RallyTime(chief,Mission.Capture,10,8)<b.RallyTime(a.Find(1),Mission.Capture,10,8),
                "No simultaneous service for two commanders. Better leadership shortens the muster");
            AdvanceField(b,600,()=>a.Leading(1).phase>=2);
            Check(a.Leading(1).phase>=2 && a.Leading(1).aim==post,
                "Patrol reaches both ends and starts another pass");
            Check(b.Appoint(a,1,true) && a.orders.Count==0 && a.Find(2).hold,
                "Standing down an officer returns the group to direct control");

            b=Exercise(m);
            a=b.crown;
            chief=a.Find(12);
            FieldOrder Dispatch(Mission task,int cell,int ward=0,int threshold=0,params int[] ids)
            {
                var order=b.Propose(a,12,task,cell,ids,0,threshold,ward);
                if(!b.Deploy(a,order,true))throw new InvalidOperationException("Cannot issue "+task);
                return a.Leading(12);
            }
            var follow=Dispatch(Mission.Escort,post,1,0,2,6);
            b.Direct(a,new[]{1},FieldAction.Move,post);
            AdvanceField(b,220);
            Check(follow.aim!=follow.marker && b.Distance2(follow.aim,a.Find(1).Cell)<=4 &&
                b.Distance2(chief.Cell,a.Find(1).Cell)<=25 && a.Serving(1)==null,
                "Escort follows the moving ward, leaving its movement to the player");
            var guard=Dispatch(Mission.Defend,post,0,0,2,6);
            AdvanceField(b,200);
            Check(chief.hold && b.Distance2(chief.Cell,post)<=4 && guard.decision.Contains("Guarding"),
                "Defend holds beside an occupied goal. "+Positions(b,a));
            var regroup=Dispatch(Mission.Regroup,a.Home,0,0,2,6);
            Check(chief.Goal.action==FieldAction.Move && regroup.depart==b.ticks,
                "Regroup starts an immediate non-pursuing march");
            AdvanceField(b,180);
            Check(chief.hold && b.Distance2(chief.Cell,a.Home)<=4 && b.RecallOrder(a,12) &&
                !b.RecallOrder(a,12),"Regroup at the bank and recall once. "+Positions(b,a));
            var raid=Dispatch(Mission.Raid,post,0,0,2,6);
            AdvanceField(b,450);
            Check(raid.returned && raid.aim==raid.anchor && chief.hold &&
                b.Distance2(chief.Cell,raid.anchor)<=4,"A raid returns after finite contact time. "+Positions(b,a));
            var retreat=Dispatch(Mission.Retreat,post,0,0,2,6);
            Check(chief.Goal.action==FieldAction.FallBack && retreat.depart==b.ticks &&
                a.Find(2).Goal.action==FieldAction.FallBack,"Retreat breaks contact without waiting for the rally");

            b=Exercise(m);
            a=b.crown;
            chief=a.Find(12);
            var enemy=b.grove.Find(1);
            Stage(b,chief,73,76);
            Stage(b,enemy,77,76);
            int planning=chief.Person.bio.intelligence;
            chief.Person.bio.intelligence=42;
            var simple=b.Propose(a,12,Mission.Regroup,m.ID(82,76),Array.Empty<int>());
            chief.Person.bio.intelligence=planning;
            var prudent=Dispatch(Mission.Regroup,m.ID(82,76));
            Check(simple.route.Contains(enemy.Cell) && !prudent.route.Contains(enemy.Cell) &&
                prudent.route.Count>simple.route.Count && chief.path.SequenceEqual(prudent.route),
                "An experienced planner takes a short detour around known opposition");
            b=Exercise(m);
            a=b.crown;
            chief=a.Find(12);
            enemy=b.grove.Find(1);
            var orderA=b.Propose(a,12,Mission.Assault,b.Center,new[]{1,2});
            Stage(b,enemy,85,80);
            var orderB=b.Propose(a,12,Mission.Assault,b.Center,new[]{1,2});
            Check(!a.Sees(enemy.Cell) && orderA.route.SequenceEqual(orderB.route) && orderA.depart==orderB.depart,
                "An unseen force cannot change the planned route or timing");
            Stage(b,chief,73,76);
            Stage(b,enemy,79,76);
            var assault=Dispatch(Mission.Assault,b.Center);
            Check(assault.focus==enemy.Key && assault.aim==enemy.Cell,"Assault presses a visible threat");
            Stage(b,enemy,105,80);
            AdvanceField(b,10);
            Check(!a.Sees(enemy.Cell) && assault.focus==0 && assault.aim==assault.marker &&
                assault.lastSeen==m.ID(79,76),"A vanished enemy cannot steer the assault");
            b.CheckBattle();

            b=Exercise(m);
            a=b.crown;
            chief=a.Find(12);
            Stage(b,chief,76,76);
            Stage(b,b.grove.Find(6),83,76);
            Stage(b,b.grove.Find(7),83,77);
            var cautious=Dispatch(Mission.Defend,chief.Cell,0,90);
            AdvanceField(b,110,()=>cautious.retiring);
            Check(cautious.retiring && chief.Goal.action==FieldAction.FallBack && cautious.aim==a.Home,
                "Effective damage triggers the agreed withdrawal threshold");
            b=Exercise(m);
            a=b.crown;
            chief=a.Find(12);
            Stage(b,a.Find(1),76,76);
            Stage(b,b.grove.Find(6),83,76);
            Stage(b,b.grove.Find(7),83,77);
            var protection=Dispatch(Mission.Escort,b.Center,1,0,2,3);
            AdvanceField(b,220,()=>protection.retiring);
            Check(!a.Find(1).Alive && protection.ward==0 && protection.retiring && protection.aim==a.Home,
                "A lost escort triggers an orderly withdrawal");
            b.CheckBattle();
            b=Exercise(m);
            a=b.crown;
            chief=a.Find(12);
            Stage(b,chief,76,76);
            Stage(b,b.grove.Find(6),83,76);
            Stage(b,b.grove.Find(7),83,77);
            Dispatch(Mission.Defend,chief.Cell,0,0,1,2,3);
            AdvanceField(b,250,()=>!chief.Alive);
            Check(!chief.Alive && a.orders.Count==0 && a.regrouped==3 && a.alertUntil>b.ticks &&
                a.units.Take(3).All(f=>f.Goal?.action==FieldAction.FallBack),
                "Officer death issues one fallback, announces the loss and releases survivors");
            restored=Crossing.Restore(m,b.Snapshot());
            AdvanceField(restored,100);
            Check(restored.crown.regrouped==3 && restored.crown.orders.Count==0 &&
                !restored.crown.Find(12).Alive,"Reloading the rally cannot grant command or revive the leader");
        }
    }
}
