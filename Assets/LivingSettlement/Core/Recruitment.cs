using System;
using System.Collections.Generic;
using System.IO;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        public int recruitedAt, paidGold, paidFood, applicant;
    }

    [Serializable]
    public struct RecruitOrder
    {
        public int key,tier,progress,duration,gold,food,potential,applicant;
        public string name;
        public bool Active=>key!=0;
        public int SecondsLeft=>(duration-progress+Settlement.TicksPerSecond-1)/Settlement.TicksPerSecond;
    }

    public readonly struct RecruitQuote
    {
        public readonly string name,reason,automaticReason;
        public readonly int tier,priceGold,priceFood,availableGold,availableFood,beds,demand,reserve,required,potential,duration,applicant;
        public bool Allowed=>reason=="";
        public bool Automatic=>automaticReason=="";
        public int Remainder=>availableFood-priceFood;
        public bool LowFood=>demand>0 && Remainder<demand;

        internal RecruitQuote(Settlement s)
        {
            var costs=s.rules.growth;
            tier=s.HomeTier;
            priceGold=0;
            priceFood=costs.food[tier-1];
            duration=costs.seconds[tier-1]*Settlement.TicksPerSecond;
            applicant=s.NextApplicant;
            potential=Settlement.ApplicantPotential(applicant);
            name=Settlement.ApplicantName(applicant);
            availableGold=s.gold;
            availableFood=s.food;
            beds=s.FreeBeds;
            demand=checked((s.Population+s.HeldBeds+1)*s.rules.foodPerMinute);
            reserve=Settlement.RationsFor(demand,costs.autoReserveSeconds);
            required=priceFood;
            reason=!s.founded || s.wagon || !s.stores[0].active?"Found the Campfire first":
                s.HeldBeds>=Settlement.RecruitLimit?"Queue full":
                beds<1?"Build a Cottage":
                !s.CanIssueTicket?"No more resident IDs":
                s.food<priceFood?$"Need {priceFood-s.food} more Food":"";
            automaticReason=reason!=""?reason:
                s.food-priceFood<reserve?$"Keep {reserve} Food in reserve":"";
        }
    }

    public sealed partial class Settlement
    {
        const int RecruitmentKey=3000000;
        public const int RecruitLimit=5;
        public int growthSchema, admissionSerial, paidArrivals, recruitmentFood, recruitmentGold, otherGold;
        // Preserve the V6 head. Only that order can progress. All waiting
        // applicants have a locked cost, duration, identity and bed.
        public RecruitOrder order;
        public List<RecruitOrder> waiting=new List<RecruitOrder>();
        public List<int> returnedApplicants=new List<int>();
        public bool autoRecruit;
        public string arrivalIssue="",arrivalNote="";
        static readonly string[] Applicants={"Greta","Perrin","Iris","Alaric","Anwen","Keir","Rhea","Niall","Celia","Ronan"};
        internal int NextApplicant=>returnedApplicants.Count==0?paidArrivals+HeldBeds+1:returnedApplicants[0];
        internal static int ApplicantPotential(int n)=>Potential[(n-1)%Potential.Length];
        internal static string ApplicantName(int n)=>Applicants[(n-1)%Applicants.Length]+
            (n<=Applicants.Length?"":" "+(1+(n-1)/Applicants.Length));
        internal bool CanIssueTicket=>admissionSerial<int.MaxValue-RecruitmentKey && nextPersonId<int.MaxValue-HeldBeds;
        public int HeldBeds=>order.Active?1+waiting.Count:0;
        public int FreeBeds=>Capacity-Population-HeldBeds;
        public int HeldFood
        {
            get { int n=order.food; foreach(var item in waiting)n+=item.food; return n; }
        }
        // Only a pre-Phase 15 head can hold Gold.
        public int HeldGold=>order.gold;
        public RecruitOrder RecruitAt(int index)=>index==0?order:waiting[index-1];
        public static int RationsFor(int demand,int seconds)=>checked((int)(((long)demand*seconds+59)/60));
        public int Coverage(int demand)=>RationsFor(demand,rules.coverageSeconds);
        public RecruitQuote Quote=>new RecruitQuote(this);

        public bool Recruit()=>Reserve(Quote);
        bool Reserve(RecruitQuote q)
        {
            if(!q.Allowed)return false;
            var ticket=new RecruitOrder
            {
                key=RecruitmentKey+admissionSerial+1,tier=q.tier,name=q.name,potential=q.potential,
                applicant=q.applicant,food=q.priceFood,duration=q.duration
            };
            if(returnedApplicants.Count!=0)returnedApplicants.RemoveAt(0);
            admissionSerial++;
            food-=ticket.food;
            if(order.Active)waiting.Add(ticket);
            else {order=ticket;arrivalIssue="";}
            return true;
        }

        // Requote each unit so both price and capacity limit even a partial batch.
        public int RecruitBatch(int requested)
        {
            if(requested<1 || requested>RecruitLimit)throw new ArgumentOutOfRangeException(nameof(requested));
            int accepted=0;
            while(accepted<requested && Recruit())accepted++;
            arrivalNote=$"{accepted} of {requested} queued"+(accepted<requested?"  ·  "+Quote.reason:"");
            return accepted;
        }

        void RemoveHead()
        {
            arrivalIssue="";
            if(waiting.Count==0){order=default;return;}
            order=waiting[0];
            waiting.RemoveAt(0);
        }

        public bool CancelRecruit(int key)
        {
            if(key<=RecruitmentKey || !order.Active)return false;
            RecruitOrder ticket;
            if(order.key==key){ticket=order;RemoveHead();}
            else
            {
                int i=waiting.FindIndex(r=>r.key==key);
                if(i<0)return false;
                ticket=waiting[i];
                waiting.RemoveAt(i);
            }
            returnedApplicants.Add(ticket.applicant);
            returnedApplicants.Sort();
            gold+=ticket.gold;
            food+=ticket.food;
            // Never spend an explicit refund again on the next simulation tick.
            arrivalNote=$"{ticket.name} cancelled  ·  +{ticket.food} Food"+
                (ticket.gold>0?$"  +{ticket.gold} Gold":"")+(autoRecruit?"  ·  Auto off":"");
            autoRecruit=false;
            return true;
        }

        public void SetAutoRecruit(bool enabled)
        {
            autoRecruit=enabled && founded && !wagon;
            arrivalNote=autoRecruit?"Auto on  ·  Cancelling turns it off":"Auto off  ·  Orders kept";
        }

        public void SetRecruitReserve(int seconds)
        {
            rules.growth.autoReserveSeconds=Max(0,Min(10000,seconds));
        }

        void AdvanceRecruit()
        {
            if(order.Active)AdvanceHead();
            // A new automatic order starts on the *next* tick. Enqueue one
            // at a time to keep the simulation cost bounded at high speed.
            if(!autoRecruit || HeldBeds>=RecruitLimit || FreeBeds<=0)return;
            var q=Quote;
            if(q.Automatic)Reserve(q);
        }

        void AdvanceHead()
        {
            // First in line has first claim on any surviving bed. A deficit
            // caused by later orders must not block an earlier viable one.
            if(Population>=Capacity){arrivalIssue="Build a Cottage";return;}
            if(!stores[0].active || !KnownWalkable(HomeDoor)){arrivalIssue="Camp entrance blocked";return;}
            arrivalIssue="";
            if(order.progress<order.duration)order.progress++;
            if(order.progress<order.duration)return;
            int arrival=ArrivalCell(radius:6);
            if(arrival<0){arrivalIssue="Clear an arrival space near camp";return;}
            var p=NewResident(nextPersonId,order.name);
            p.bio.potential=order.potential;
            p.cell=arrival;
            p.admissionKey=order.key;
            p.applicant=order.applicant;
            p.recruitedAt=order.tier;
            p.paidGold=order.gold;
            p.paidFood=order.food;
            people.Add(p);
            nextPersonId++;
            paidArrivals++;
            recruitmentFood+=order.food;
            recruitmentGold+=order.gold;
            RemoveHead();
            arrivalNote=p.Name+" joined  ·  Ready for a role";
            Log(p,"Joined the settlement");
            sightDirty=true;
            visualRevision++;
        }

        public bool GoldBalanced=>otherGold>=0 && gold>=0 && recruitmentGold>=0 &&
            (long)gold+recruitmentGold+HeldGold==(long)goldDelivered+otherGold;

        void AuditRecruits()
        {
            void Require(bool condition)
            {
                if(!condition)throw new InvalidDataException("Inconsistent recruitment ledger");
            }
            Require(growthSchema==2 && admissionSerial>=paidArrivals && paidArrivals>=0 &&
                admissionSerial<=int.MaxValue-RecruitmentKey && recruitmentFood>=0 && GoldBalanced &&
                waiting!=null && waiting.Count<RecruitLimit && (order.Active || waiting.Count==0) &&
                returnedApplicants!=null && returnedApplicants.Count<=RecruitLimit &&
                (founded || !autoRecruit && admissionSerial==0));
            Require(legacySerial>=0 && legacySerial<=admissionSerial && priorTerms!=null &&
                priorTerms.Length==(legacySerial==0?0:6) && previousCottageWood>=0 && previousCottageWood<=10000);
            foreach(int value in priorTerms)Require(value>0 && value<=10000);
            int count=0,latestKey=RecruitmentKey;
            long paidG=0,paidF=0;
            var applicants=new HashSet<int>();
            int total=paidArrivals+HeldBeds+returnedApplicants.Count;
            Require(total<=admissionSerial);
            int duration(int key,int tier,int goldAmount,int foodAmount,int index)
            {
                Require(tier>=1 && tier<=HomeTier && key>latestKey && key<=RecruitmentKey+admissionSerial &&
                    index>0 && index<=total && applicants.Add(index));
                latestKey=key;
                int i=tier-1;
                if(key<=RecruitmentKey+legacySerial)
                {
                    Require(goldAmount==priorTerms[3*i] && foodAmount==priorTerms[3*i+1]);
                    return priorTerms[3*i+2]*TicksPerSecond;
                }
                Require(goldAmount==0 && foodAmount==rules.growth.food[i]);
                return rules.growth.seconds[i]*TicksPerSecond;
            }
            foreach(var member in people)
            {
                if(member.recruitedAt==0)
                {
                    Require(member.paidGold==0 && member.paidFood==0 && member.applicant==0 &&
                        member.admissionKey<=RecruitmentKey);
                    continue;
                }
                duration(member.admissionKey,member.recruitedAt,member.paidGold,member.paidFood,member.applicant);
                // A later title changes the display name. Legacy admissions predate
                // the new name sequence and retain the identity already in the save.
                Require(!member.fromHousehold && (member.admissionKey<=RecruitmentKey+legacySerial ||
                    member.bio.names[0]==ApplicantName(member.applicant)));
                count++;
                paidG+=member.paidGold;
                paidF+=member.paidFood;
            }
            Require(count==paidArrivals && paidF==recruitmentFood && paidG==recruitmentGold);
            for(int n=0;n<HeldBeds;n++)
            {
                var r=RecruitAt(n);
                Require(founded && r.duration==duration(r.key,r.tier,r.gold,r.food,r.applicant) &&
                    r.progress>=0 && r.progress<=r.duration && (n==0 || r.progress==0) &&
                    r.name==ApplicantName(r.applicant) && r.potential==ApplicantPotential(r.applicant));
            }
            if(!order.Active)Require(order.tier==0 && order.gold==0 && order.food==0 && order.duration==0 &&
                order.progress==0 && order.applicant==0 && order.potential==0 && string.IsNullOrEmpty(order.name));
            int last=0;
            foreach(int n in returnedApplicants)
            {
                Require(n>last && n<=total && applicants.Add(n));
                last=n;
            }
        }
    }
}
