using System;
using System.IO;
using System.Linq;
using static System.Math;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void SameAttributes(Career b,int value)
        {
            b.strength=b.intelligence=b.agility=b.dexterity=b.constitution=b.wisdom=value;
        }

        static void SeedWork(Career b,Job j,int score)
        {
            int amount=Career.WorkFor(score);
            b.practiceUnits[(int)j]=amount*(Career.FoodMethod(j)?1:4);
            if(Career.FoodMethod(j))b.practiceUnits[(int)Job.Harvester]=
                3*Min(900000,Career.Methods.Sum(method=>b.practiceUnits[(int)method]));
        }

        static void Skills()
        {
            for(int origin=0;origin<=160;origin+=5)
            for(int delta=-14;delta<=14;delta++)
            {
                if(origin+delta<0 || origin+delta>160)continue;
                int steps=2*Max(1,Abs(delta));
                for(int k=1;k<steps;k++)
                {
                    int tile=Settlement.RayTile(origin,delta,k,steps);
                    if(tile!=Settlement.RayTile(origin+delta,-delta,steps-k,steps) ||
                        tile!=160-Settlement.RayTile(160-origin,-delta,k,steps) ||
                        tile!=Round((origin*steps+k*delta)/(double)steps))throw new Exception("Asymmetric ray");
                }
            }
            Check(true,"Half-tile sight tests agree in both directions and across the map");
            float progress=0;
            for(int i=0;i<1000;i++)
            {
                int travel=Settlement.AdvanceTravel(progress,14,32.2f);
                if(travel!=((i*32200)%140000)+32200)throw new Exception("Fractional drift");
                progress=Settlement.FractionOfTile(travel%140000,14);
            }
            Check(progress==0 && Settlement.AdvanceTravel(.875f,16,20)==160000,
                "Exact tile arrivals over 1,000 ticks and a partially travelled save");
            Check(Settlement.DueAt(1034.6001f,10346) && Settlement.DueAt(1034.6f,10346) &&
                !Settlement.DueAt(1034.61f,10346) && !Settlement.DueAt(1034.6f,10345) &&
                Settlement.DueAt(18000.0001f,180000),"Long sessions preserve exact scheduling without early retries");
            var s=Settlement.Start(Crownmere());
            var p=s.Find(1);
            var b=p.bio;
            var r=s.Rates;
            int Apt(Job j)=>r.Natural(b,j).Hundredths;
            b.strength=30;b.intelligence=45;b.agility=50;b.dexterity=60;b.constitution=70;b.wisdom=80;
            Check(Apt(Job.Builder)==4650 && Apt(Job.Lumber)==4200 && Apt(Job.Miner)==4850 &&
                Apt(Job.Scout)==5550 && Apt(Job.Harvester)==5575 && Apt(Job.Gatherer)==6050 &&
                Apt(Job.Farmer)==6775 && Apt(Job.Hunter)==5225 && Apt(Job.Fisher)==6400,
                "Nine exact weighted aptitudes use current permanent attributes");
            foreach(int strength in new[]{9,10,59,60,100})
            {
                b.strength=strength;
                Check(new[]{Goods.Wood,Goods.Food,Goods.Stone,Goods.Gold}.All(g=>s.CapacityFor(p,g)==3+strength/10),
                    "All cargo types add "+strength/10+" capacity at "+strength+" Strength");
            }
            SameAttributes(b,80);
            b.training[(int)Job.Lumber]=b.xp=240;SeedWork(b,Job.Lumber,30);
            Check(s.JobSkill(p,Job.Lumber)==50 && b.Skill(Job.Lumber)==30 &&
                Abs(s.LaborSeconds(p,SiteType.Tree,8)-4.8f)<.00001 && r.Rate(b,Job.Lumber)==1250,
                "Aptitude 80 plus earned 30 yields 50 and 25 percent faster work");
            SameAttributes(b,0);
            b.strength=5;b.constitution=5;
            b.training[(int)Job.Lumber]=0;SeedWork(b,Job.Lumber,0);
            // 0.4*(.55*5 + .15*5) = 1.4, not 2 after rounding first.
            Check(s.JobSkill(p,Job.Lumber)==1,"No intermediate rounding");
            b.constitution=10;
            b.strength=20;b.agility=2;
            b.dexterity=5;b.intelligence=0;
            Check(Apt(Job.Builder)==675,"Natural score retains hundredths");
            b.strength=5;b.dexterity=0;
            Check(Apt(Job.Builder)==125 && s.JobSkill(p,Job.Builder)==1,
                "Exactly a half point rounds up");
            SameAttributes(b,100);
            Assign(s,1,Job.Miner);
            Check(b.EligibilitySkill==0 && s.JobSkill(p,Job.Miner)==40,"Natural benefits never qualify a novice for hero status");
            b.training[(int)Job.Miner]=800;
            b.training[(int)Job.Scout]=800;
            b.xp=1600;SeedWork(b,Job.Miner,100);SeedWork(b,Job.Scout,100);
            Check(s.JobSkill(p,Job.Miner)==100 && s.LaborSeconds(p,SiteType.Gold,8)==16 &&
                s.LaborSeconds(p,SiteType.Stone,8)==12 && s.LaborSeconds(p,SiteType.Gold,2)==4,
                "Maximum miner takes 12 seconds for eight stone, 16 for eight gold, four for two gold");
            Check(s.BaseBuildSeconds(Facility.Cottage)==30 && s.BaseBuildSeconds(Facility.Farm)==45 &&
                s.BaseBuildSeconds(Facility.TrainingGrounds)==50 && s.BaseBuildSeconds(Facility.ArcheryRange)==50,
                "Building time budgets in seconds");
            Assign(s,1,Job.Scout);
            p.work=Work.Exploring;
            Check(Abs(s.TravelRate(p)-67.6f)<.001f && Abs(s.ScoutRange(p)-13.2f)<.001f,
                "Expert Scout walks 30 percent faster and sees 20 percent farther");
            Assign(s,1,Job.Lumber);
            Check(s.TravelRate(p)==p.Speed,"Walking bonus ends with Scout assignment");
            b.Contribute(Job.Gatherer,120,s.council,Career.WorkFor(10));
            b.Contribute(Job.Farmer,200,s.council,Career.WorkFor(30)-Career.WorkFor(10));
            int xp=b.xp;
            Assign(s,1,Job.Harvester);
            Check(b.Skill(Job.Harvester)==30 && b.Skill(Job.Gatherer)==10 &&
                r.Score(b,Job.Harvester)==58 && r.Score(b,Job.Gatherer)==46 &&
                r.TaskScore(b,Job.Gatherer)==55 && r.TaskScore(b,Job.Fisher)==54 &&
                b.xp==xp && b.FoodCredit==320,"Method blend uses the correct quarter and never grants new XP");
            var before=s.Snapshot();
            foreach(var j in Career.Methods)
            {
                b.Contribute(Job.Harvester,8,s.council);
                if(s.Issue(1,CivilianOrder.AssignRole,j))throw new Exception("Manual specialist assignment");
                r.TaskScore(b,j);
            }
            Check(before==s.Snapshot(),"Scoring, invalid role attempts and unsourced food credit are side-effect free");
            var clone=Settlement.Restore(s.Map,s.DiskSnapshot());
            Check(clone.JobSkill(clone.Find(1),Job.Harvester)==58 && s.Snapshot()==clone.Snapshot(),
                "Derived skills recalculate from exact saved inputs");
            var custom=new PlaytestSettings();
            custom.work.stoneBase=7;
            var test=Settlement.Start(Crownmere(),settings:custom);
            custom.work.mining[0]=0;
            Check(test.Rates.mining[0]==50 && test.CapacityFor(test.Find(1),Goods.Stone)==12,
                "A match owns an immutable copy of its initial settings");
            bool rejected=false;
            try{custom.CheckedCopy();}catch(InvalidDataException){rejected=true;}
            Check(rejected,"Bad natural weights rejected");
            foreach(bool east in new[]{false,true})ScoutTerrain(east);
        }

        static void ScoutTerrain(bool east)
        {
            var map=Crownmere();
            var s=Settlement.Start(map,east:east);
            int side=east?-1:1;
            var p=s.Find(5);
            int eye=p.cell,far=eye+13*side,hidden=eye+14*side;
            for(int i=0;i<map.elevation.Length;i++)map.elevation[i]=0;
            SameAttributes(p.bio,100);
            p.bio.training[(int)Job.Scout]=p.bio.xp=800;SeedWork(p.bio,Job.Scout,100);
            Assign(s,5,Job.Scout);
            int ridge=eye+7*side;
            map.elevation[ridge]=5;
            s.UpdateSight();
            Check(s.fog[far]==0 && s.fog[ridge]==255 && s.fog[hidden]==0,
                Bank(east)+" intervening ridge blocks sight beyond its crest");
            int first=s.discovered;
            map.elevation[ridge]=0;
            s.UpdateSight();
            int after=s.discovered, xp=p.bio.xp;
            s.UpdateSight();
            Check(after>first && s.fog[far]==255 && s.fog[hidden]==0 &&
                s.discovered==after && xp==p.bio.xp,Bank(east)+" radius 13.2 reveals the thirteenth tile exactly once");
            Assign(s,5,Job.Idle);
            s.UpdateSight();
            Check(s.fog[far]==139 && s.fog[hidden]==0,Bank(east)+" sight closes to explored memory on reassignment");
            log.Add($"MEASURE {Bank(east)} ridge occluded {after-first} tiles inside Scout radius 13.2");
        }
    }
}
