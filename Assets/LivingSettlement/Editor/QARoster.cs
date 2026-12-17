using System;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void CompareResidents()
        {
            var s=Settlement.Start(Crownmere());
            Opening(s);
            var q=new RosterQuery();
            var bram=s.Find(2).bio;
            bram.Contribute(Job.Lumber,400,s.council);
            bram.leadership=35;
            var cora=s.Find(3).bio;
            cora.Contribute(Job.Gatherer,400,s.council);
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
            Check(IDs()=="2","Only the resident meeting Leadership and level requirements qualifies for command");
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
            // Gathering improves Wisdom and Intelligence. Cora keeps her
            // initial Agility and walks at 31.72 while Bram reaches 32.80.
            Check(Math.Abs(s.TravelRate(s.Find(3))-31.72f)<.001f &&
                Math.Abs(s.TravelRate(s.Find(2))-32.8f)<.001f,"Movement reflects the attributes each profession actually develops");
            Minimum(Column.Speed,32,"1,2");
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
