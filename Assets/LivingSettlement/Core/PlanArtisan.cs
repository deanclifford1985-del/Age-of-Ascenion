using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        public int MissingEquipment(Kit kind,int tier)
        {
            int demand=0;
            foreach(var p in people)
                if(Eligible(p,kind) && EquippedTier(p,kind)<tier)demand++;
            return demand;
        }

        // A directed workshop is a first choice. Deliver carried resources
        // first. If its queue is empty, release the instruction before the
        // next planning turn rather than pinning the worker to an empty site.
        void PlanArtisan(Person p)
        {
            int target=p.Current is {kind:InstructionKind.Workshop} o?o.reference:0;
            string reason="Waiting for orders";
            WorkshopOrder choice=null;
            Ticket station=null;
            Bid best=default;
            p.evaluated=0;
            bool searched=false;
            int left=OpenOrders;
            for(int i=commissions.Count-1;i>=0 && left>0;i--)
            {
                var q=commissions[i];
                if(!q.Open)continue;
                left--;
                if(q.owner!=0){reason="All orders claimed";continue;}
                if(q.step==RecipeStep.Make && !HasArmory){reason="Needs an Armory";continue;}
                var plan=q.Plan(Forge);
                int need=q.step==RecipeStep.Make?Min(65,MissingEquipment(q.kind,q.tier)*9):0;
                foreach(int id in projects)
                {
                    if(target!=0 && id+1!=target)continue;
                    var site=jobs[id];
                    if(site.facility!=plan.facility || !site.complete || site.cancelled)continue;
                    if(!StandFree(p,site.access))
                    {reason="Workshop occupied";continue;}
                    if(!searched){paths.Search(this,p.cell);searched=true;}
                    if(!paths.Found(site.access)){reason="No workshop route";continue;}
                    int traffic=0;
                    foreach(var other in people)
                        if(other!=p && !other.bio.dead && Taxicab(other.cell,site.access)<3)traffic++;
                    float journey=paths.Cost(site.access)/p.Speed;
                    float estimate=journey+(Taxicab(p.cell,site.access)*11/p.Speed-journey)*
                        (100-p.bio.intelligence)*.006f;
                    float labor=(plan.Effort-q.effort)*Step/CraftRate(p,Specialty(site.facility));
                    float wait=TeamCost(p,traffic*.21f);
                    int local=ticks<p.nearbyUntil?Max(0,30-4*Taxicab(p.cell,site.access)):0;
                    int risk=KnownRisk(p,site.access);
                    int stick=p.lastChoice==id+1?Thinking.improvement+p.bio.willpower/25:0;
                    int age=Min(160,(ticks-q.placed)/5);
                    int focus=q.step==RecipeStep.Refine && metal==0?30:0;
                    if(q.step==RecipeStep.Research)focus+=Influence(p,Disposition.Curious);
                    float value=(100+age+local+focus+stick+need)/(100f+risk)/
                        Max(.1f,estimate+labor+wait);
                    var bid=new Bid(value,journey+labor+wait,risk,traffic,need,local,stick);
                    p.evaluated++;
                    if(choice!=null && (best.score>bid.score || best.score==bid.score && choice.id<=q.id))continue;
                    best=bid;choice=q;station=site;
                }
            }
            if(choice==null)
            {
                if(target!=0)
                {
                    Log(p,"Workshop priority ended  ·  "+reason);
                    FinishInstruction(p,reason);
                    return;
                }
                if(OpenOrders==0 && !projects.Exists(id=>Workshop(jobs[id].facility) && jobs[id].complete && !jobs[id].cancelled))
                    reason="Needs a workshop";
                Wait(p,reason,OpenOrders==0?5:1);
                return;
            }
            RecordChoice(p,station,best);
            choice.owner=p.Id;
            choice.station=station.id+1;
            p.commission=choice.id;
            Travel(p,Work.ToWorkshop,station.access,paths);
        }
    }
}
