using System;

namespace Ascension.Settlers
{
    public readonly struct Thought
    {
        public readonly string action,reason,next;
        internal Thought(string action,string reason,string next)
        {
            this.action=action;
            this.reason=reason;
            this.next=next;
        }
    }

    public sealed partial class Settlement
    {
        string WorkPlace(Ticket t) => t.type switch
        {
            SiteType.Tree=>"timber stand", SiteType.Berries=>"berry patch", SiteType.Crop=>"farm",
            SiteType.Deer=>"herd",SiteType.Fish=>"fishing shore",SiteType.Stone=>"stone deposit",
            SiteType.Gold=>"gold deposit", _=>DisplayName(t.facility)
        };

        string ResumePlan(Person p)
        {
            if(p.instructions.Count>1)return "Continue the queue with "+p.instructions[1].kind+" at "+Tile(p.instructions[1].target)+".";
            if(p.load>0)return $"Find storage for {p.load} {p.cargo}.";
            if(p.Enrolled)return "Return to the training yard.";
            if(p.Military)return p.bio.commanding?"Resume command duty.":"Return to reserve duty.";
            if(p.firstTask!=0)return "Check the requested "+WorkPlace(jobs[p.firstTask-1])+".";
            return p.Role switch
            {
                Job.Artisan=>"Compare open orders, reachable workshops and demand.",
                Job.Builder=>"Compare accessible blueprints and available materials.",
                Job.Scout=>"Check known encounters and exploration frontiers.",
                Job.Lumber=>"Compare timber stands and the return trip to storage.",
                Job.Miner=>"Check accessible deposits and mineral needs.",
                Job.Harvester=>"Compare food sources and the next delivery.",
                _=>"Wait for an assignment."
            };
        }

        // Descriptions use the live instruction, sealed cargo and the actual
        // winning bid. Merely opening a sheet never triggers a second search.
        public Thought CurrentThought(Person p)
        {
            string doing=Action(p);
            var o=p.Current;
            if(wagon)return new Thought(doing,"The settlement has yet to be founded.","Unpack the wagon to start work.");
            if(p.work==Work.Discovering)return new Thought(doing,"A known encounter needs your decision.","Choose an outcome or defer the report to resume.");
            if(p.control==Autonomy.Hold)return new Thought(doing,"You ordered this position held."+
                (p.load>0?$" Carrying {p.load} {p.cargo}.":""),"Wait for a new order or release.");
            if(p.work==Work.Moving || p.work==Work.Pausing && o!=null && o.Travel)
                return new Thought(doing,string.IsNullOrEmpty(p.reason)?"Following your route.":p.reason+".",
                    o!=null && o.frontier?"Check the route when more terrain becomes visible.":ResumePlan(p));
            if(p.work==Work.Pausing && o==null)
                return new Thought(doing,"Brief pause after a direct order.",ResumePlan(p));
            if(p.load>0)
            {
                if(p.work==Work.Waiting)return new Thought(doing,"This load stays with the worker until delivery.","Retry when a store becomes accessible.");
                string why=p.work==Work.Unloading?"The entrance handles one load at a time.":
                    p.store>=0?"Chosen by return distance and expected unloading delay.":"A sealed load takes priority over new work.";
                return new Thought(doing,why,$"Deposit {p.load} {p.cargo} and credit {Career.SkillLabel(p.cargoTrade)} once.");
            }
            if(p.work==Work.Waiting)return new Thought(doing,"Work is paused until the reported condition changes.",ResumePlan(p));
            if(p.work is Work.Repairing or Work.ToRepair)return new Thought(doing,
                "You requested repairs at the "+WorkPlace(jobs[o.reference-1])+".","Restore the building and release the work position.");
            if(p.commission>0)
            {
                var q=Commission(p.commission);
                string why=o is {kind:InstructionKind.Workshop}?"You selected this workshop. ":
                    p.choicesSeen==1?"One available order. ":$"Best of {p.choicesSeen} workshop options. ";
                why+=$"Materials reserved. Estimated {(p.choiceTime+500)/1000}s including travel.";
                if(p.choiceBoost>0)why+=" Includes equipment shortage.";
                return new Thought(doing,why,q.step==RecipeStep.Refine?"Add metal to the settlement stock.":
                    q.step==RecipeStep.Research?"Unlock this recipe for production.":"Send the finished piece to the Armory.");
            }
            if(p.ticket>=0)
            {
                var t=jobs[p.ticket];
                bool build=t.type==SiteType.Project;
                bool planting=t.type==SiteType.Crop && t.ripeTick==0;
                string next=build?"Finish construction and release the reserved wood.":
                    planting?"Leave the crop to grow and check other food sources.":
                    "Deliver the load to "+(stores.Find(store=>store.id==p.store)?.Name??"available storage")+".";
                string reason;
                if(o is {kind:InstructionKind.Work} && o.reference==t.id+1 || p.reason.StartsWith("First priority",StringComparison.Ordinal))
                    reason="You selected this "+WorkPlace(t)+" as the first priority.";
                else if(p.lastChoice==t.id+1 && p.choicesSeen>0)
                {
                    reason=p.choicesSeen==1?"One option evaluated. ":$"Best score among {p.choicesSeen} options. ";
                    reason+=build?"Travel and remaining labor":"Work, travel and return";
                    reason+=$" about {(p.choiceTime+500)/1000}s.";
                    if(p.choiceLocal>0)reason+=" Near your last destination.";
                    else if(p.choiceRisk>0)reason+=" Guarded areas reduced its score.";
                    else if(p.choiceStick>0)reason+=" Favored the current site.";
                    else if(p.choiceCrowd>0)reason+=" Includes congestion.";
                    else if(p.choiceBoost>0 && build)reason+=" Includes project priority.";
                }
                else reason="Continuing a reserved job at the "+WorkPlace(t)+".";
                if(p.work==Work.Approach && p.blocked=="")doing="Walking to the "+Direction(t.cell)+" "+WorkPlace(t);
                return new Thought(doing,reason,next);
            }
            if(p.Enrolled)return new Thought(doing,"You enrolled this person for training.",
                p.confirmService?"Review the updated inheritance.":"Complete training to enter military service.");
            if(p.work==Work.Exploring)
            {
                string reason=p.marker!=0?"Following the assigned Scout objective.":
                    p.lookingFor!=0?"An observed site is close enough to investigate.":
                    p.choicesSeen>0?$"Compared {p.choicesSeen} frontiers for coverage, travel and overlap.":"Continuing the current Scout route.";
                return new Thought(doing,reason,"Record sightings. Report any decision before choosing a reward.");
            }
            if(p.work==Work.Returning)return new Thought(doing,"No reachable frontier was found.","Check again at camp.");
            if(p.work==Work.SteppingAside)return new Thought(doing,"Keep the unloading lane open.",ResumePlan(p));
            if(p.Military)return new Thought(doing,p.bio.commanding?"Assigned to command.":"Available for military orders.",ResumePlan(p));
            if(o!=null)return new Thought(doing,"Your instruction takes priority.",o.kind+" at "+Tile(o.target)+".");
            return new Thought(doing,p.Role==Job.Idle?"No working profession assigned.":"Checking the next available task.",ResumePlan(p));
        }
    }
}
