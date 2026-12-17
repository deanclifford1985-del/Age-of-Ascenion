using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static System.FormattableString;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // A test-only flat approach on a copy of seed 12. Each product has
        // exactly five unloaded and five loaded steps. Only starting practice
        // differs across grades. Normal growth remains on for the full ten minutes.
        static void WorkTrial(bool east,bool previous,SiteType type,int grade,List<string> rows,int others=50)
        {
            var map=Crownmere();
            int sign=east?-1:1,door=map.StartCell(east)-2*map.n;
            for(int z=-14;z<=14;z++)for(int x=-14;x<=14;x++)
            {
                int cell=door+x+z*map.n;
                map.tiles[cell]=0;
                map.cost[cell]=10;
            }
            int source=door+6*sign;
            bool berry=type==SiteType.Berries,tree=type==SiteType.Tree;
            int center=source+(berry?sign:0);
            map.sites=tree?Array.Empty<Landmark>():new[]{new Landmark{k=type.ToString(),x=center%map.n,z=center/map.n}};
            if(tree){map.tiles[source]=1;map.cost[source]=0;}
            var settings=new PlaytestSettings{treeWood=2000,bushFood=2000,stoneYield=2000,goldYield=2000};
            settings.work.comparisonRates=previous;
            var s=Settlement.Start(map,east:east,settings:settings);
            Job role=berry?Job.Harvester:tree?Job.Lumber:Job.Miner;
            Job trade=berry?Job.Gatherer:role;
            var p=s.Find(1);
            p.cell=door;
            // Match original character XP, then normalize effort for equal starting proficiency.
            int original=berry?(grade==100?3200:grade==50?640:0):grade*8;
            p.bio.Contribute(trade,original,s.council,Career.WorkFor(grade));
            SameAttributes(p.bio,50);
            // Hold Strength, Agility, route and load constant. Only the
            // attributes that do not affect hauling vary in the aptitude pair.
            p.bio.wisdom=p.bio.dexterity=p.bio.intelligence=p.bio.constitution=others;
            p.bio.civilianBase=p.bio.Attributes();
            int initial=s.Rates.TaskScore(p.bio,trade);
            if(others==50 && initial!=20+grade*6/10)throw new Exception("Unequal starting effective skill");
            Assign(s,p.Id,role);
            int harvest=0,haul=0,work=0,pickup=0,drop=0,size=0,firstWork=0;
            float estimated=0;
            for(int i=1;i<=6000;i++)
            {
                if(p.work==Work.Harvesting){harvest++;if(pickup==0)firstWork++;}
                if(p.ticket>=0 && estimated==0)estimated=p.workNeeded;
                int last=p.cell,prior=p.trips;
                bool full=p.load>0;
                s.Tick();
                if(p.load>0 && pickup==0){pickup=i;size=p.load;}
                if(last!=p.cell){if(full)haul++;else work++;}
                if(prior!=p.trips)
                {
                    if(drop==0)drop=i;
                    if(haul!=5*p.trips || work!=haul)throw new Exception("Changed work route "+type);
                }
            }
            int total=p.lifetimeWood+p.lifetimeFood+p.lifetimeGold+p.lifetimeStone;
            if(!p.bio.Attributes().SequenceEqual(p.bio.civilianBase) || p.bio.xp!=original+total*2 || s.Node(source).remaining+p.load+total!=2000 ||
                size!=8 || firstWork!=Math.Ceiling((estimated-.0001f)*10))throw new Exception("Labor or inventory "+type);
            s.Validate();
            string mode=previous?"prior":"current";
            rows.Add(Invariant($"{Bank(east)},{mode},{type},{grade},{initial},{s.Rates.TaskScore(p.bio,trade)},5,{size},{estimated:F3},{firstWork/10.0:F1},{pickup/10.0:F1},{drop/10.0:F1},{harvest/10.0:F1},{p.trips},{total},{total/10.0:F1},{p.bio.xp-original},{p.load},{s.Node(source).remaining},{others},{p.bio.PracticeMs(trade)},{p.bio.Skill(trade)}"));
        }

        // Fog stays enabled. All grades visit the same known starting sector
        // then explore freely. Defer every choice, so no bonus or hire is taken.
        static void SightTrial(bool east,bool previous,int grade,List<string> rows)
        {
            var settings=new PlaytestSettings();
            settings.work.comparisonRates=previous;
            var s=Settlement.Start(Crownmere(),east:east,settings:settings);
            var p=s.Find(5);
            p.bio.training[(int)Job.Scout]=p.bio.xp=grade*8;SeedWork(p.bio,Job.Scout,grade);
            Assign(s,p.Id,Job.Scout);
            int start=s.discovered,steps=0,landmarks=0,prior=p.cell;
            int initial=s.JobSkill(p,Job.Scout);
            int area=s.Mark(SurveyGoal.Sweep,s.Home+(east?-1:1)*16,p.Id,26);
            int done=-1,lastGain=0;
            string mode=previous?"prior":"current";
            for(int i=1;i<=6000;i++)
            {
                int fog=s.discovered;
                s.Tick();
                while(s.NextReport!=null)
                {
                    if(!s.Later(s.NextReport.site))throw new Exception("Report");
                    landmarks++;
                }
                if(s.discovered!=fog)lastGain=i;
                if(done<0 && s.Order(area)==null)done=i;
                if(p.cell!=prior)steps++;
                prior=p.cell;
                if(i!=600 && i!=1200 && i!=6000)continue;
                int seen=s.fog.Count(f=>f==255);
                if(s.fog.Count(f=>f>0)!=s.discovered || p.bio.xp-grade*8!=(s.discovered-start)/12+s.discoveries.Count*24)
                    throw new Exception("Scout double credit");
                rows.Add(Invariant($"{Bank(east)},{mode},{grade},{i/10},{initial},{s.JobSkill(p,Job.Scout)},{s.ScoutRange(p):F3},{steps},{seen},{s.discovered-start},{s.discovered},{s.fog.Length-s.discovered},{landmarks},{Seconds(done)},{Seconds(lastGain)},{p.bio.xp-grade*8}"));
            }
            if(done<0 || s.gold!=0 || s.keys!=0 || s.Population!=5)throw new Exception($"Uncontrolled Scout outcome {rows.Last()} gold {s.gold} keys {s.keys} sweep {s.Order(area)?.mapped}/{s.Order(area)?.total} at {s.Tile(p.cell)} {s.Action(p)} dest {s.Tile(p.destination)}.");
            s.Validate();
        }

        public static string SkillTrials(string root)
        {
            var work=new List<string>{"bank,rates,product,initialPractice,initialSkill,finalSkill,stepsEachWay,firstQuantity,firstWorkEstimate,firstWorkSec,firstPickupSec,firstDepositSec,activeLaborSec,trips,delivered,perMin,earnedXP,inTransit,remaining,otherAttributes,practiceMs,finalPractice"};
            var sight=new List<string>{"bank,rates,initialPractice,elapsedSec,initialSkill,skill,radius,steps,liveVisible,discovered,known,unknown,deferredReports,sweepSec,lastNewTileSec,earnedXP"};
            foreach(bool east in new[]{false,true})
            foreach(bool previous in new[]{true,false})
            foreach(int grade in new[]{0,50,100})
            {
                foreach(var type in new[]{SiteType.Tree,SiteType.Berries,SiteType.Stone,SiteType.Gold})
                    WorkTrial(east,previous,type,grade,work);
                SightTrial(east,previous,grade,sight);
            }
            foreach(bool east in new[]{false,true})
            foreach(var type in new[]{SiteType.Tree,SiteType.Berries,SiteType.Stone,SiteType.Gold})
            foreach(int aptitude in new[]{10,90})
                WorkTrial(east,false,type,0,work,aptitude);
            Directory.CreateDirectory(root);
            File.WriteAllLines(Path.Combine(root,"Labor.csv"),work);
            File.WriteAllLines(Path.Combine(root,"Visibility.csv"),sight);
            return $"PASS  {work.Count-1} ten-minute matched delivery runs, {(sight.Count-1)/3} ten-minute fog runs";
        }
    }
}
