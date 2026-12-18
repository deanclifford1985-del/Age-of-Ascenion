using System;
using System.Collections.Generic;
using System.IO;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        // The first two tiers were the only playable ones in V4–V6. Archive
        // their actual prices and seconds (including custom trials) separately
        // from the live table. Only old admission keys may use them.
        public int legacySerial, previousCottageWood;
        public int[] priorTerms=Array.Empty<int>();

        void MigrateRecruitment()
        {
            if(growthSchema==2)return;
            if(growthSchema!=0 && growthSchema!=1)throw new InvalidDataException("Unsupported settlement growth");
            if(growthSchema==0)otherGold=gold-goldDelivered;
            var prior=rules.growth;
            legacySerial=admissionSerial;
            priorTerms=legacySerial==0?Array.Empty<int>():new[]{
                prior.gold[0],prior.food[0],prior.seconds[0],prior.gold[1],prior.food[1],prior.seconds[1]};
            waiting=new List<RecruitOrder>();
            returnedApplicants=new List<int>();
            int n=0;
            foreach(var p in people)if(p.recruitedAt!=0)p.applicant=++n;
            if(order.Active)
            {
                if(order.key!=RecruitmentKey+legacySerial)throw new InvalidDataException("Unknown pending admission");
                order.applicant=n+1;
            }
            autoRecruit=false;
            suppliesPending=false; // old packed wagons already own their opening stock
            arrivalIssue="";
            arrivalNote="";
            var defaults=new PlaytestSettings();
            rules.campCapacity=defaults.campCapacity;
            rules.cottageCapacity=defaults.cottageCapacity;
            foreach(int id in projects)
            {
                if((uint)id>=jobs.Count)throw new InvalidDataException("Invalid construction receipt");
                var t=jobs[id];
                if(t.facility!=Facility.Cottage || t.paid==0)continue;
                previousCottageWood=rules.cottageWood;
                t.legacyCottage=true;
            }
            rules.cottageWood=defaults.cottageWood;
            prior.food=defaults.growth.food;
            prior.seconds=defaults.growth.seconds;
            prior.gold=defaults.growth.gold;
            prior.autoReserveSeconds=defaults.growth.autoReserveSeconds;
            growthSchema=2;
        }

        int ProjectCost(Ticket t)=>t.legacyCottage?previousCottageWood:Price(t.facility);
    }
}
