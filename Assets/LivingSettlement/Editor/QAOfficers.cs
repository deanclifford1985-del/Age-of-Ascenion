using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void CheckRank()
        {
            var field=Crownmere();
            foreach(var nation in new[]{Nation.Crown,Nation.Grove})
            {
                var b=Crossing.Begin(field,nation);
                var s=b.Own;
                Check(s.people.Count(p=>p.bio.commanding)==1 && s.Find(12).Person.bio.Capacity==36,
                    nation+" starts with one appointed Field General");
                Check(!b.Appoint(s,6) && !b.Appoint(s,12) && !b.Appoint(s,12,false,true),
                    "A recruit, a fifth star and an already serving recall are declined");
                int[] nominees={1,2,7,9},seats={8,16,24,36};
                for(int i=0;i<4;i++)
                {
                    int id=nominees[i];
                    var f=s.Find(id);
                    var p=f.Person;
                    var career=p.bio;
                    int xp=career.militaryXP;
                    var profile=career.Attributes();
                    int gear=p.weapon,deeds=career.deeds.Count;
                    career.militaryXP--;
                    Check(!b.Appoint(s,id),"Just below the "+Career.Rank(i+1)+" level");
                    career.militaryXP=xp;
                    int leadership=career.leadership;
                    career.leadership=career.CommandLeadership-1;
                    Check(!b.Appoint(s,id),"Just below the "+Career.Rank(i+1)+" leadership gate");
                    career.leadership=leadership;
                    if(i>0)
                    {
                        var last=career.deeds.Last();
                        career.deeds.RemoveAt(deeds-1);
                        Check(!b.Appoint(s,id),"One short of the objective threshold");
                        career.deeds.Add(last);
                    }
                    Check(b.Appoint(s,id) && p.work==Work.Command && career.stars==i+1 && career.Capacity==seats[i] &&
                        career.RankName==Career.Rank(i+1) && !b.Appoint(s,id) && p.bio==career &&
                        p.weapon==gear && p.bio.militaryXP==xp && f.FieldXP==0 &&
                        profile.SequenceEqual(career.Attributes()) && p.bio.deeds.Count==deeds && p.bio.title==Hero.None,
                        nation+" appointment to "+career.RankName+" spends no equipment, title, identity or XP");
                    Check(!s.Roster.Issue(p.Id,CivilianOrder.AssignRole,Job.Lumber) && b.Appoint(s,id,true) &&
                        !career.commanding && p.work==Work.Ready && career.Capacity==0 &&
                        !s.Roster.Issue(p.Id,CivilianOrder.AssignRole,Job.Builder) &&
                        b.Appoint(s,id,false,true) && p.work==Work.Command && career.stars==i+1,
                        "Stand down and recall preserve permanent service and exclude labor");
                }
                var copy=Crossing.Restore(field,b.Snapshot());
                Check(copy.Snapshot()==b.Snapshot() && copy.Own.people.Count(p=>p.bio.commanding)==5,
                    nation+" command rank, field status and limits survive a save");
            }
        }
    }
}
