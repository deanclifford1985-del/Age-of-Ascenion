using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public sealed partial class Person
    {
        public int[] quotedBonus=Array.Empty<int>();
        public bool confirmService;
    }

    public sealed partial class Settlement
    {
        public int serviceSchema;
        public string serviceNotes="";

        // Old files retain their completed careers and all delivery receipts.
        // A military entry anywhere in the chronology proves past graduation.
        // Command stars or a title alone never establish a military class.
        void MigrateService()
        {
            if(serviceSchema==1)return;
            if(serviceSchema!=0)throw new InvalidDataException("Unknown service version");
            serviceNotes="";
            int courses=0;
            foreach(var p in people)
            {
                var b=p.bio;
                if(b.service!=ServiceOrigin.Civilian || b.graduation?.person>0 || p.confirmService ||
                    p.quotedBonus?.Length>0)throw new InvalidDataException("Repeated service conversion");
                p.recent=new System.Collections.Generic.List<Delivery>();
                b.graduation=new Inheritance();
                p.quotedBonus=Array.Empty<int>();
                var previous=b.history.FindLast(IsService);
                courses+=b.history.Count(IsService);
                if(IsService(b.job) || IsService(previous))
                {
                    b.service=ServiceOrigin.PriorService;
                    if(!IsService(b.job))
                    {
                        LeaveScout(p);
                        p.dutyUntil=p.firstTask=0;
                        p.suggestedMineral=false;
                        if(!p.Enrolled && p.load==0)
                        {
                            ReleaseWork(p);
                            p.work=b.commanding?Work.Command:Work.Ready;
                            p.blocked="";
                        }
                        b.job=previous;
                        b.history.Add(previous);
                        Log(p,"Prior graduate recalled to permanent service");
                    }
                }
                else if(b.stars!=0 || b.commanding || b.militaryXP!=0 || InCombatRecord(b))
                {
                    serviceNotes+=b.name+" has ambiguous military history. Preserved the recorded job. ";
                    Log(p,"Earlier command record retained. No confirmed military class.");
                }
                if(p.Enrolled)p.quotedBonus=Inheritance.Preview(b).bonus;
            }
            if(graduated>courses)
            {
                serviceNotes+="Some earlier courses have no identifiable recipient. ";
                if(people.Count!=0)Log(people[0],"Earlier tuition receipts have no identifiable graduate.");
            }
            serviceSchema=1;
        }

        static bool InCombatRecord(Career b)
        {
            foreach(Job job in new[]{Job.Melee,Job.Archer,Job.Caster,Job.Centaur})
                if(b.training[(int)job]>0)return true;
            return false;
        }

        internal bool ValidService(Person p)
        {
            var b=p.bio;
            if((uint)b.service>(uint)ServiceOrigin.Hired ||
                IsService(b.job)!=(b.service!=ServiceOrigin.Civilian) ||
                !p.Military && b.history.Exists(IsService))return false;
            if(b.InheritanceApplied)
            {
                if(b.graduation==null || !b.graduation.Valid(b,ticks))return false;
                for(int i=0;i<b.graduation.historyLength;i++)if(IsService(b.history[i]))return false;
                for(int i=b.graduation.historyLength;i<b.history.Count;i++)if(!IsService(b.history[i]))return false;
            }
            else if(b.graduation?.person!=0)return false;
            if(b.InheritanceApplied)
            {
                var attributes=b.Attributes();
                for(int i=0;i<Inheritance.Names.Length;i++)
                    if(attributes[i]!=b.graduation.After(i))return false;
            }
            if(p.Military && (p.firstTask!=0 || p.ticket>=0 || p.marker!=0 ||
                p.load>0 && b.service!=ServiceOrigin.PriorService))return false;
            if(!p.Enrolled)return !p.confirmService && p.quotedBonus?.Length==0;
            return p.quotedBonus?.Length==Inheritance.Names.Length &&
                p.quotedBonus.All(v=>v>=0 && v<=25) && p.quotedBonus.Sum()<=45 &&
                (!p.confirmService || p.load==0 && !p.Military);
        }

        public Person PendingApproval=>people.Find(p=>p.confirmService && p.Enrolled && !p.bio.dead);

        // Releases and deposits can complete in a different order from
        // enrollment. Never take payment on a changed inheritance quote.
        bool QuoteChanged(Person p,Inheritance quote)=>!p.quotedBonus.SequenceEqual(quote.bonus);

        void CheckDeliveryQuote(Person p)
        {
            if(p.Enrolled && !p.Military && QuoteChanged(p,Inheritance.Preview(p.bio)))
            {
                p.confirmService=true;
                p.blocked="Confirm the revised training offer";
            }
        }

        public bool ConfirmService(int id,Inheritance shown)
        {
            var p=Find(id);
            if(p==null || !p.Enrolled || !p.confirmService || p.bio.dead || p.load>0 ||
                !RightYard(p) || !CurrentQuote(p,shown))return false;
            p.quotedBonus=(int[])shown.bonus.Clone();
            p.confirmService=false;
            p.blocked="";
            p.due=clock;
            return true;
        }

        static bool CurrentQuote(Person p,Inheritance shown)
        {
            if(shown==null || shown.person!=p.Id || shown.xp!=p.bio.xp ||
                shown.historyLength!=p.bio.history.Count)return false;
            var actual=Inheritance.Preview(p.bio);
            return actual.before.SequenceEqual(shown.before) && actual.earned.SequenceEqual(shown.earned) &&
                actual.bonus.SequenceEqual(shown.bonus);
        }

        public bool Enroll(int id,Job trade,Inheritance shown)
        {
            var p=Find(id);
            return p!=null && CurrentQuote(p,shown) && BeginCourse(id,trade,trade==Job.Centaur);
        }
    }
}
