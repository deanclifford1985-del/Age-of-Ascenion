using System;
using System.IO;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        public int recruitedAt, paidGold, paidFood;
    }

    [Serializable]
    public struct RecruitOrder
    {
        public int key,tier,progress,duration,gold,food,potential;
        public string name;
        public bool Active=>key!=0;
    }

    public readonly struct RecruitQuote
    {
        public readonly string name,reason;
        public readonly int tier,priceGold,priceFood,availableGold,availableFood,beds,demand,reserve,required,potential,duration;
        public bool Allowed=>reason=="";

        internal RecruitQuote(Settlement s)
        {
            var costs=s.rules.growth;
            tier=s.HomeTier;
            priceGold=costs.gold[tier-1];
            priceFood=costs.food[tier-1];
            duration=costs.seconds[tier-1]*10;
            potential=s.ApplicantPotential;
            name=s.ApplicantName;
            availableGold=s.gold;
            availableFood=s.food;
            beds=s.Capacity-s.Population-s.HeldBeds;
            demand=(s.Population+1)*s.rules.foodPerMinute;
            reserve=s.Coverage(demand);
            required=checked(priceFood+reserve);
            reason=!s.founded || s.wagon || !s.stores[0].active?"Found the campsite first":
                s.order.Active?"One recruit already on the way":
                beds<1?"Build a Cottage":
                s.gold<priceGold && s.food<required?$"Need {priceGold-s.gold} more gold and {required-s.food} more food":
                s.gold<priceGold?$"Need {priceGold-s.gold} more gold":
                s.food<required?$"Need {required-s.food} more food for cost and coverage":"";
        }
    }

    public sealed partial class Settlement
    {
        public int HomeTier=>1;
        public string HomeName=>nation==Nation.Grove?"Sacred Clearing":"Encampment";
        public string UpgradeName=>nation==Nation.Grove?"Heartwood Sanctuary":"Keep";
        const int RecruitmentKey=3000000;
        public int growthSchema, admissionSerial, paidArrivals, recruitmentFood, recruitmentGold, otherGold;
        public RecruitOrder order;
        public string arrivalIssue="",arrivalNote="";
        static readonly string[] Applicants={"Greta","Perrin","Iris","Alaric","Anwen","Keir","Rhea","Niall","Celia","Ronan"};
        // The next candidate advances only on admission. Cancelling, saving,
        // recruiting a family or changing banks cannot roll a new candidate.
        internal int ApplicantPotential=>Potential[paidArrivals%Potential.Length];
        internal string ApplicantName=>Applicants[paidArrivals%Applicants.Length]+
            (paidArrivals<Applicants.Length?"":" "+(1+paidArrivals/Applicants.Length));
        public int HeldBeds=>order.Active?1:0;
        public int FreeBeds=>Capacity-Population-HeldBeds;
        public int Coverage(int demand)=>checked((int)(((long)demand*rules.coverageSeconds+59)/60));
        public int ArrivalDemand=>checked((Population+1)*rules.foodPerMinute);
        public RecruitQuote Quote=>new RecruitQuote(this);

        public bool Recruit()
        {
            var q=Quote;
            if(!q.Allowed || admissionSerial>=int.MaxValue-RecruitmentKey || nextPersonId==int.MaxValue)return false;
            int key=RecruitmentKey+admissionSerial+1;
            if(people.Exists(p=>p.admissionKey==key))return false;
            order=new RecruitOrder
            {
                key=key,tier=q.tier,name=q.name,potential=q.potential,
                gold=q.priceGold,food=q.priceFood,duration=q.duration
            };
            admissionSerial++;
            gold-=order.gold;
            food-=order.food;
            arrivalIssue=arrivalNote="";
            return true;
        }

        // Require the admission key on cancellation so a stale button
        // cannot refund a replacement order after load or arrival.
        public bool CancelRecruit(int key)
        {
            if(!order.Active || order.key!=key)return false;
            gold+=order.gold;
            food+=order.food;
            order=default;
            arrivalIssue="";
            arrivalNote="Recruitment cancelled  ·  Gold, food and bed returned";
            return true;
        }

        void AdvanceRecruit()
        {
            if(!order.Active)return;
            if(order.progress<order.duration)order.progress++;
            if(order.progress<order.duration)return;
            int reserve=Coverage(ArrivalDemand);
            if(!stores[0].active || !KnownWalkable(HomeDoor)){arrivalIssue="Camp entrance blocked";return;}
            if(FreeBeds<0){arrivalIssue="Build a Cottage";return;}
            if(food<reserve || food==0 && ArrivalDemand>0)
            {
                arrivalIssue=$"Need {Max(1,reserve)-food} more food for coverage";
                return;
            }
            int arrival=ArrivalCell(radius:6);
            if(arrival<0){arrivalIssue="Clear an arrival space near camp";return;}
            var p=NewResident(nextPersonId,order.name);
            p.bio.potential=order.potential;
            p.cell=arrival;
            p.admissionKey=order.key;
            p.recruitedAt=order.tier;
            p.paidGold=order.gold;
            p.paidFood=order.food;
            people.Add(p);
            nextPersonId++;
            paidArrivals++;
            recruitmentFood+=order.food;
            recruitmentGold+=order.gold;
            order=default;
            arrivalIssue="";
            arrivalNote=p.Name+" joined  ·  Ready for a role";
            Log(p,"Joined the settlement");
            sightDirty=true;
            visualRevision++;
        }

        public bool GoldBalanced=>otherGold>=0 && gold>=0 && recruitmentGold>=0 &&
            (long)gold+recruitmentGold+order.gold==(long)goldDelivered+otherGold;

        void AuditRecruits()
        {
            void Require(bool condition)
            {
                if(!condition)throw new InvalidDataException("Inconsistent recruitment ledger");
            }
            Require(growthSchema==1 && admissionSerial>=paidArrivals && paidArrivals>=0 &&
                admissionSerial<=int.MaxValue-RecruitmentKey && recruitmentFood>=0 && GoldBalanced);
            var costs=rules.growth;
            int count=0,latestKey=RecruitmentKey;
            long paidG=0,paidF=0;
            foreach(var member in people)
            {
                if(member.recruitedAt==0)
                {
                    Require(member.paidGold==0 && member.paidFood==0 && member.admissionKey<=RecruitmentKey);
                    continue;
                }
                int i=member.recruitedAt-1;
                Require(i>=0 && i<HomeTier && !member.fromHousehold && member.admissionKey>latestKey &&
                    member.admissionKey<=RecruitmentKey+admissionSerial && member.paidGold==costs.gold[i] &&
                    member.paidFood==costs.food[i]);
                latestKey=member.admissionKey;
                count++;
                paidG+=member.paidGold;
                paidF+=member.paidFood;
            }
            Require(count==paidArrivals && paidF==recruitmentFood && paidG==recruitmentGold);
            if(order.Active)
            {
                int i=order.tier-1;
                Require(founded && order.key==RecruitmentKey+admissionSerial && order.key>latestKey &&
                    i>=0 && i<HomeTier && order.gold==costs.gold[i] && order.food==costs.food[i] &&
                    order.duration==costs.seconds[i]*10 && order.progress>=0 && order.progress<=order.duration &&
                    order.name==ApplicantName && order.potential==ApplicantPotential);
            }
            else Require(order.tier==0 && order.gold==0 && order.food==0 && order.duration==0 &&
                order.progress==0 && order.potential==0 && string.IsNullOrEmpty(order.name));
        }
    }
}
