using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Ranking()
        {
            var s=Settlement.Start(Crownmere());
            s.rules.campCapacity=12; // Exercise all twelve ranking positions in this fixture.
            for(int i=6;i<=12;i++)
                if(!s.TryAdmit(8700+i,"Tester "+i,false,out _))throw new InvalidOperationException("Test admission "+i);
            Assign(s,2,Job.Lumber);
            Until(s,()=>s.Find(2).load>0);
            Assign(s,2,Job.Builder);
            int load=s.Find(2).load;
            Job[] jobs={Job.Builder,Job.Harvester,Job.Miner,Job.Lumber,Job.Scout,
                Job.Gatherer,Job.Farmer,Job.Hunter,Job.Fisher};
            foreach(var p in s.people)
            {
                int value=p.Id==12?100:50;
                SameAttributes(p.bio,value);
            }
            var expert=s.Find(12).bio;
            foreach(var j in jobs)expert.Contribute(j,1000,s.council,900000);
            string before=s.Snapshot();
            var order=new SkillRanking();
            string Normal()=>string.Join(",",order.rows.Select(row=>row.person.Id));
            foreach(Job job in jobs)
            {
                order.Toggle(job);
                order.Refresh(s);
                Check(order.trade==job && order.IndexOf(12)==0 && order.rows[0].person.Role==Job.Idle &&
                      order.rows[0].score==s.JobSkill(s.Find(12),job) &&
                      Normal()=="12,1,2,3,4,5,6,7,8,9,10,11",
                      "Hidden non-specialist leads "+Career.SkillLabel(job)+" with ID-stable ties");
                order.Toggle(job);
                order.Refresh(s);
                Check(!order.Active && Normal()=="1,2,3,4,5,6,7,8,9,10,11,12" && before==s.Snapshot(),
                      "Restore order after "+Career.SkillLabel(job)+" without touching the simulation");
            }
            order.Toggle(Job.Miner);
            order.Refresh(s);
            int index=order.IndexOf(8);
            s.Find(8).bio.Contribute(Job.Miner,200,s.council,240000);
            order.Refresh(s);
            Check(index>1 && order.IndexOf(8)==1 && order.IndexOf(12)==0 && s.Find(8).Role==Job.Idle,
                "Skill changes refresh the existing order");
            var copy=Settlement.Restore(s.Map,s.DiskSnapshot());
            order.Refresh(copy);
            Check(order.IndexOf(8)==1 && order.IndexOf(12)==0 && copy.Find(2).load==load &&
                copy.Find(2).Role==Job.Builder && copy.Find(2).cargoTrade==Job.Lumber,
                "Sorting through reload retains career, reassignment and cargo provenance");
            Until(copy,()=>copy.Find(2).load==0);
            Check(copy.Find(2).bio.training[(int)Job.Lumber]==load*2 && copy.Find(2).bio.training[(int)Job.Builder]==0,
                "Sorted delivery pays its original trade once");
        }

        static void CompareResidents()
        {
            var s=Settlement.Start(Crownmere());
            Opening(s);
            var q=new RosterQuery();
            var bram=s.Find(2).bio;
            bram.Contribute(Job.Lumber,400,s.council,Career.WorkFor(50));
            bram.leadership=35;
            var cora=s.Find(3).bio;
            cora.Contribute(Job.Gatherer,400,s.council,Career.WorkFor(50));
            cora.leadership=34;
            cora.deeds.AddRange(new[]{"Discovery/Berries","Discovery/Ruins","Discovery/Fish"});
            s.Find(5).bio.stars=1;
            var before=s.Snapshot();
            string IDs() { q.Refresh(s);return string.Join(",",q.rows.Select(r=>r.person.Id)); }
            Check(IDs()=="1,2,3,4,5","Roster comparison opens with every living founder");
            q.role=Job.Lumber;
            q.trade=Job.Lumber;
            q.sort=Column.Skill;
            q.descending=true;
            Check(IDs()=="2,1" && q.rows[0].skill==s.JobSkill(s.Find(2),Job.Lumber) && bram.Skill(Job.Lumber)==50,"Two Lumber careers sort by professional skill independently of command");
            q.minimum[(int)Column.Skill]=35;
            Check(IDs()=="2","Profession and minimum skill intersect");
            q.role=null;
            q.trade=Job.Harvester;
            Check(IDs()=="3","Trade filter reads the requested career");
            q.Clear();
            q.eligibility=Eligible.Command;
            Check(IDs()=="","No civilian can earn a star or combat XP through professional work");
            q.eligibility=Eligible.Hero;
            Check(IDs()=="3" && cora.checks.Count==0,"Title qualifications use the preferred path without making an offer");
            q.Clear();
            void Minimum(Column col,int n,string expected)
            {
                q.Clear();
                q.minimum[(int)col]=n;
                var actual=IDs();
                Check(actual==expected,"Roster minimum for "+col+" "+n+" returns ["+actual+"] expected ["+expected+"]");
            }
            Minimum(Column.Level,5,"2,3");
            Minimum(Column.Stars,1,"5");
            Minimum(Column.Potential,78,"1,5");
            Minimum(Column.Strength,65,"5");
            // Neither job changes natural Agility or ordinary walking speed.
            Check(Math.Abs(s.TravelRate(s.Find(3))-31.72f)<.001f &&
                Math.Abs(s.TravelRate(s.Find(2))-31.96f)<.001f,"Ordinary walking remains independent of civilian experience");
            Minimum(Column.Speed,32,"1");
            Minimum(Column.Speed,33,"");
            q.Clear();
            foreach (Column col in Enum.GetValues(typeof(Column)))
            foreach (bool reverse in new[]{false,true})
            {
                q.sort=col;
                q.descending=reverse;
                q.Refresh(s);
                for(int j=1;j<q.rows.Count;j++)
                    if(q.Compare(q.rows[j-1],q.rows[j])>=0)throw new InvalidOperationException("Unstable "+col);
            }
            Check(before==s.Snapshot(),"All 18 sort directions retain planner order, routes, hero checks and inventory");
            q.Clear();
            Assign(s,2,Job.Harvester);
            q.role=Job.Harvester;
            q.trade=Job.Lumber;
            q.minimum[(int)Column.Skill]=35;
            Check(IDs()=="2","Former Lumber experience is searchable after reassignment");
            q.minimum[(int)Column.Potential]=99;
            Check(IDs()=="" && q.count==5,"Empty results leave population intact");
            q.Clear();
            s.Find(5).bio.dead=true;
            Check(IDs()=="1,2,3,4" && s.Find(5).bio.stars==1,"A deceased resident stays in history without occupying a live roster row");
            q.Clear();
            s=Settlement.Start(Crownmere());
            Assign(s,5,Job.Scout);
            Until(s,()=>s.Find(5).work==Work.Exploring);
            Minimum(Column.Speed,52,"5");
        }
    }
}
