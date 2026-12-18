using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class WorkshopOrder
    {
        public int id,placed,finished,owner,station,effort,serial,tier;
        public bool cancelled;
        public RecipeStep step;
        public Kit kind;
        public List<Labour> labor=new List<Labour>();
        public bool Open=>finished==0 && !cancelled;
        public string Name=>step==RecipeStep.Refine?"Refine metal":
            (step==RecipeStep.Research?"Study ":"")+Settlement.ItemName(kind,tier);
        public Recipe Plan(ForgeTuning f)=>f.RecipeFor(step,kind,tier);
        public int Percent(ForgeTuning f)=>(int)(100L*effort/Plan(f).Effort);
    }

    public sealed partial class Person
    {
        public int commission;
    }

    public sealed partial class Settlement
    {
        public const int MaxCommissions=32;
        public List<WorkshopOrder> commissions;
        public int[] blueprints;
        public int metal,heldMetal,heldStone,metalMade,metalSpent,stoneSpent;
        public int OpenOrders=>commissions.Count-closedOrders;
        public int closedOrders;
        public bool HasArmory=>Built(Facility.Armory)>0;

        void NewWorkshops()
        {
            commissions=new List<WorkshopOrder>();
            blueprints=new int[4];
        }

        public WorkshopOrder Commission(int id)=>(uint)(id-1)<commissions.Count?commissions[id-1]:null;
        public int Unlocked(Kit kind)=>(uint)kind<4?blueprints[(int)kind]:0;
        public string ProductionGate(RecipeStep step,Kit kind,int tier)
        {
            var r=Forge.RecipeFor(step,kind,tier);
            if(!founded || !r.Valid)return "No such recipe";
            if(OpenOrders>=MaxCommissions)return "Production queue full";
            if(Built(r.facility)==0)return "Build "+DisplayName(r.facility);
            if(step==RecipeStep.Research)
            {
                if(tier<=Unlocked(kind))return "Already researched";
                if(tier!=Unlocked(kind)+1)return "Study "+Quality(tier-1)+" first";
                if(commissions.Exists(o=>o.Open && o.step==step && o.kind==kind))return "Study in progress";
            }
            if(step==RecipeStep.Make)
            {
                if(tier>Unlocked(kind))return "Research required";
                if(!HasArmory)return "Build "+DisplayName(Facility.Armory);
            }
            if(wood<r.wood)return $"Need {r.wood-wood} more Wood";
            if(stone<r.stone)return $"Mine {r.stone-stone} more Stone";
            if(metal<r.metal)return $"Refine {r.metal-metal} more Metal";
            return "";
        }

        public int CommissionWork(RecipeStep step,Kit kind=Kit.Sword,int tier=0)
        {
            if(ProductionGate(step,kind,tier)!="")return 0;
            var q=new WorkshopOrder{id=commissions.Count+1,step=step,kind=kind,tier=tier,placed=ticks};
            var r=q.Plan(Forge);
            wood-=r.wood;heldWood+=r.wood;
            stone-=r.stone;heldStone+=r.stone;
            metal-=r.metal;heldMetal+=r.metal;
            commissions.Add(q);
            WakeArtisans();
            return q.id;
        }

        void WakeArtisans()
        {
            foreach(var p in people)
                if(p.Role==Job.Artisan && p.work==Work.Waiting && p.load==0 && !p.Enrolled)
                    {p.due=clock;p.reconsiderAt=ticks;}
        }

        void ReleaseBench(Person p)
        {
            var q=Commission(p.commission);
            if(q!=null && q.owner==p.Id)q.owner=q.station=0;
            p.commission=0;
        }

        void InterruptBench(WorkshopOrder q,string reason)
        {
            if(q.owner==0)return;
            var p=Find(q.owner);
            Wait(p,reason,.1f);
            if(p.Current is {kind:InstructionKind.Workshop})FinishInstruction(p,reason);
        }

        public bool CancelWork(int id)
        {
            var q=Commission(id);
            if(q==null || !q.Open)return false;
            InterruptBench(q,"Order cancelled");
            q.cancelled=true;
            closedOrders++;
            var r=q.Plan(Forge);
            heldWood-=r.wood;wood+=r.wood;
            heldStone-=r.stone;stone+=r.stone;
            heldMetal-=r.metal;metal+=r.metal;
            WakeBuilders();
            WakeArtisans();
            return true;
        }

        // Called after the canceled site is no longer counted by Built().
        // A surviving hall can inherit partially completed work. Removing
        // the last suitable one returns the job's reservation exactly once.
        void WorkshopRemoved(Ticket site)
        {
            if(!Workshop(site.facility) && site.facility!=Facility.Armory)return;
            bool last=Built(site.facility)==0;
            foreach(var q in commissions)
            {
                if(!q.Open)continue;
                if(last && q.Plan(Forge).facility==site.facility)
                    CancelWork(q.id);
                else if(q.station==site.id+1 || last && site.facility==Facility.Armory && q.step==RecipeStep.Make)
                    InterruptBench(q,"Workshop interrupted");
            }
            WakeArtisans();
        }

        // One tick can finish an order once. The retained labor shares
        // identify the actual contributors even after a reassignment.
        void Manufacture(Person p)
        {
            var q=Commission(p.commission);
            if(q==null || !q.Open || q.owner!=p.Id || q.station==0)
            {Wait(p,"Order ended");return;}
            var t=jobs[q.station-1];
            var plan=q.Plan(Forge);
            if(p.Role!=Job.Artisan || !t.complete || t.cancelled || t.access!=p.cell ||
                !KnownWalkable(t.access) || t.facility!=plan.facility || q.step==RecipeStep.Make && !HasArmory)
            {Wait(p,"Workshop unavailable");return;}
            var skill=Specialty(t.facility);
            int units=Min(plan.Effort-q.effort,CraftRate(p,skill));
            var part=q.labor.Find(a=>a.person==p.Id);
            if(part==null)q.labor.Add(part=new Labour{person=p.Id});
            part.units+=units;
            q.effort+=units;
            if(q.effort!=plan.Effort)return;

            q.finished=ticks;
            closedOrders++;
            heldWood-=plan.wood;spentWood+=plan.wood;
            heldStone-=plan.stone;stoneSpent+=plan.stone;
            heldMetal-=plan.metal;metalSpent+=plan.metal;
            if(q.step==RecipeStep.Refine){metalMade+=plan.output;metal+=plan.output;}
            else if(q.step==RecipeStep.Research)blueprints[(int)q.kind]=q.tier;
            else q.serial=AddPiece(q.kind,q.tier,q.id).id;
            int carry=0,left=0;
            foreach(var contribution in q.labor)
            {
                int work=contribution.units+carry;
                carry=work%10;
                int points=work/10+left;
                left=points%500;
                Find(contribution.person).bio.CompleteCraft(skill,points/500,work/10,council);
            }
            Log(p,q.Name+" completed at "+DisplayName(t.facility));
            if(p.Current is {kind:InstructionKind.Workshop})FinishInstruction(p,"Order complete");
            else {ReleaseWork(p);p.work=Work.Planning;p.due=clock;}
            if(q.serial!=0)IssueAvailable();
            WakeArtisans();
        }

        partial void IssueAvailable();
    }
}
