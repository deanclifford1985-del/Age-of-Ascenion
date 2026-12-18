using System;
using System.Collections.Generic;
using System.Linq;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        // Rebuild every manufacturing debit from its recipe and state. Keep
        // separate checks for the shared Wood and Stone delivery ledgers.
        void CheckWorkshops(ref int held,ref int paid)
        {
            Require(commissions!=null && blueprints?.Length==4 && metal>=0 && stone>=0 &&
                heldStone>=0 && heldMetal>=0 && stoneSpent>=0 && metalMade>=0 && metalSpent>=0,
                "workshop ledger");
            int n=0,closed=0;
            long dueMetal=0,dueStone=0,ore=0,used=0,output=0;
            var pending=new HashSet<Kit>();
            var benches=new HashSet<int>();
            var tiers=new int[4];
            foreach(var q in commissions)
            {
                Require(q!=null && q.id==++n && q.placed>=0 && q.placed<=ticks &&
                    q.finished>=0 && q.finished<=ticks && (q.finished==0 || q.finished>q.placed && !q.cancelled),
                    "manufacturing chronology");
                var plan=q.Plan(Forge);
                Require(plan.Valid && q.labor!=null && q.effort>=0 && q.effort<=plan.Effort &&
                    (q.finished!=0)==(q.effort==plan.Effort),"recipe");
                var workers=new HashSet<int>();
                long worked=0;
                foreach(var a in q.labor)
                {
                    Require(a!=null && a.units>0 && workers.Add(a.person) &&
                        Find(a.person)?.bio.history.Contains(Job.Artisan)==true,"manufacturing labor");
                    worked+=a.units;
                }
                Require(worked==q.effort,"production progress");
                if(q.owner!=0)
                {
                    var artisan=Find(q.owner);
                    Require(q.Open && artisan!=null && !artisan.bio.dead && artisan.commission==n &&
                        (uint)(q.station-1)<jobs.Count && benches.Add(q.station),"station reservation");
                    var t=jobs[q.station-1];
                    Require(t.complete && !t.cancelled && t.type==SiteType.Project && t.facility==plan.facility &&
                        t.access==artisan.destination && (q.step!=RecipeStep.Make || HasArmory),"production site");
                }
                else Require(q.station==0,"vacant bench");
                if(q.step!=RecipeStep.Make || q.finished==0)Require(q.serial==0,"early item");
                else Require(Item(q.serial) is Piece piece && piece.order==n && piece.kind==q.kind &&
                    piece.tier==q.tier && piece.madeAt==q.finished,"finished item");
                if(q.Open)
                {
                    Require(Built(plan.facility)>0,"missing workshop");
                    if(q.step==RecipeStep.Research)Require(pending.Add(q.kind) && q.tier==tiers[(int)q.kind]+1,
                        "duplicate study");
                    held=checked(held+plan.wood);dueMetal+=plan.metal;dueStone+=plan.stone;
                }
                else
                {
                    closed++;
                    if(q.cancelled)continue;
                    if(q.step==RecipeStep.Research)
                        Require(q.tier==++tiers[(int)q.kind],"equipment research order");
                    paid=checked(paid+plan.wood);ore+=plan.stone;used+=plan.metal;output+=plan.output;
                }
                if(q.step==RecipeStep.Make)Require(q.tier<=tiers[(int)q.kind],"locked equipment");
            }
            foreach(var item in pieces)
                if(item.tier!=0)Require(Commission(item.order)?.serial==item.id,"unreceipted piece");
            Require(closedOrders==closed && OpenOrders<=MaxCommissions && tiers.SequenceEqual(blueprints),
                "research and queue totals");
            Require(dueMetal==heldMetal && dueStone==heldStone && ore==stoneSpent &&
                output==metalMade && used==metalSpent && output==used+dueMetal+metal,"metal stock");
            foreach(var p in people)
            {
                bool onShift=p.work is Work.Crafting or Work.ToWorkshop;
                Require((p.commission!=0)==onShift,"active commission");
                if(onShift)Require(p.Role==Job.Artisan && !p.bio.dead && !p.Enrolled && p.load==0 && p.ticket==-1 &&
                    Commission(p.commission)?.owner==p.Id && (p.work==Work.Crafting?p.cell==p.destination && p.Next<0:
                        p.Next>=0 && p.destination==p.route[p.route.Count-1]),"Artisan station");
            }
        }
    }
}
