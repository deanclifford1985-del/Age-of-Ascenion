using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // Policy inputs are role, placement, survey and conversation commands.
        // Never add starting resources, bypass a course or illuminate terrain.
        enum Policy { Balanced, Aggressive, Conservative }

        public static string TrialOpenings(string destination)
        {
            Directory.CreateDirectory(destination);
            var rows=new List<string>{
                "bank,policy,seconds,first_food_s,first_tree_s,first_bush_s,starter_patch_out_s,first_empty_pantry_s,first_resident_s,first_soldier_s,population,beds,food,food_delivered,eaten,shared,missed,wood,held,spent,wood_delivered,stone,gold,mined_gold,unproductive_worker_s,civilian_s,downtime_pct,trees,bushes,sites_found,melee,ranged,structures"};
            var detail=new List<string>{"bank,policy,second,population,beds,food,missed,wood,reserved,stone,gold,known_tiles,trees_felled,food_delivered,buildings,trainees,soldiers,idle,waiting,unloading,event"};
            var reasons=new List<string>{"bank,policy,person,job,reason,seconds"};
            foreach(bool east in new[]{false,true})
                foreach(Policy policy in Enum.GetValues(typeof(Policy)))
                {
                    var live=PlayOpening(east,policy,rows,detail,reasons,false);
                    var replay=PlayOpening(east,policy,null,null,null,true);
                    if(replay!=live)throw new InvalidOperationException("Save/replay divergence in "+policy+" "+Bank(east));
                }
            File.WriteAllLines(Path.Combine(destination,"Openings.csv"),rows);
            File.WriteAllLines(Path.Combine(destination,"Trace.csv"),detail);
            File.WriteAllLines(Path.Combine(destination,"Downtime.csv"),reasons);
            return "PASS  6 ten-minute match openings and 6 mid-game save/load replays, 72000 production ticks\n"+
                string.Join("\n",rows.Select(x=>"MEASURE "+x));
        }

        static string PlayOpening(bool east,Policy policy,List<string> results,List<string> trace,List<string> reasons,bool replay)
        {
            var s=Settlement.Start(Crownmere(),east:east);
            int sign=east?-1:1;
            string prefix=Bank(east)+","+policy;
            bool cautious=policy==Policy.Conservative,rush=policy==Policy.Aggressive;
            var plan=policy switch
            {
                Policy.Aggressive=>new[]{Facility.LumberShed,Facility.Cottage,Facility.TrainingGrounds,Facility.ArcheryRange,
                    Facility.Granary,Facility.Farm,Facility.Excavation},
                Policy.Conservative=>new[]{Facility.LumberShed,Facility.Granary,Facility.Farm,Facility.Cottage,Facility.Excavation,
                    Facility.ArcheryRange,Facility.TrainingGrounds},
                _=>new[]{Facility.LumberShed,Facility.Cottage,Facility.Granary,Facility.ArcheryRange,
                    Facility.Excavation,Facility.Farm,Facility.TrainingGrounds}
            };
            var starting=s.jobs.Where(t=>t.type==SiteType.Berries).Select(t=>t.id).ToArray();
            int first=-1,tree=-1,bush=-1,dry=-1,empty=-1,newcomer=-1,soldier=-1,placed=0,late=0,personTicks=0;
            int treeCount=0,fruitCount=0;
            int learned=-1;
            var waiting=new SortedDictionary<string,int>();
            int welcomed=0;
            void Note(string message)
            {
                if(trace==null)return;
                int Count(Work work)=>s.people.Count(p=>p.work==work);
                trace.Add(FormattableString.Invariant($"{prefix},{s.clock:F1},{s.Population},{s.Capacity},{s.food},{s.shortfall},{s.wood},{s.heldWood},{s.stone},{s.gold},{s.discovered},{treeCount},{s.foodDelivered},{s.completedProjects},{s.people.Count(p=>p.Enrolled)},{s.people.Count(p=>p.Military)},{Count(Work.Idle)},{Count(Work.Waiting)},{Count(Work.Unloading)},{message.Replace(',',' ')}"));
            }
            void Choose(int id,Job trade)
            {
                if(!s.Issue(id,CivilianOrder.AssignRole,trade))throw new Exception("Bad assignment "+trade);
                Note(s.Find(id).Name+" "+trade);
            }

            void Plan()
            {
                if(placed==plan.Length || placed!=s.completedProjects)return;
                var type=plan[placed];
                if(!string.IsNullOrEmpty(s.Locked(type)))return;
                int target=s.Home+(type==Facility.LumberShed?-8:type==Facility.Cottage?5:7)*sign;
                var resource=type==Facility.Granary?SiteType.Berries:SiteType.Stone;
                if(type==Facility.Granary || type==Facility.Excavation)
                {
                    var known=s.jobs.Where(t=>t.type==resource && t.Open && t.lastAccess==AccessReport.Open)
                        .OrderBy(t=>s.Taxicab(t.cell,s.Home)).FirstOrDefault();
                    if(known==null && type==Facility.Excavation)return;
                    if(known!=null)target=known.cell;
                }
                if(type==Facility.Farm)target=s.Home-sign*(3+8*s.Map.n);
                // Prefer dry, already visible plots linked to the camp. If a field
                // is unavailable, survey first and try again at the next review.
                var plots=Enumerable.Range(0,s.fog.Length).Where(i=>s.fog[i]!=0 && s.Taxicab(i,s.Home)<=17)
                    .OrderBy(i=>s.Taxicab(i-2*s.Map.n,target));
                foreach(int site in plots)
                {
                    if(!s.Place(site,out _,type:type))continue;
                    placed++;
                    Note("planned "+type+" "+s.Tile(site));
                    return;
                }
            }

            Choose(1,Job.Lumber);
            Choose(2,Job.Lumber);
            Choose(3,Job.Gatherer);
            Choose(4,rush?Job.Lumber:Job.Builder);
            Choose(5,Job.Scout);
            // Identical blind flank sweep. The waypoint is a fixed displacement
            // from home, independent of all hidden contents or path costs.
            s.Mark(SurveyGoal.Sweep,s.Home-sign*24*s.Map.n,5,24);
            Plan();
            int previous=s.completedProjects;
            while(s.ticks<6000)
            {
                s.Tick();
                if(s.foodDelivered>0 && first<0){first=s.ticks;Note("first deposit of food");}
                if(s.food==0 && empty<0){empty=s.ticks;Note("empty pantry");}
                if(s.completedProjects>previous){previous=s.completedProjects;Note("opened "+plan[previous-1]);}
                if(s.graduated>0 && soldier<0){soldier=s.ticks;Note("first soldier");}
                if(learned!=s.visualRevision)
                {
                    learned=s.visualRevision;
                    treeCount=fruitCount=0;
                    foreach(var node in s.jobs)
                        if(node.complete)
                        {
                            if(node.type==SiteType.Tree)treeCount++;
                            if(node.type==SiteType.Berries)fruitCount++;
                        }
                    if(treeCount>0 && tree<0){tree=s.ticks;Note("first tree felled");}
                    if(fruitCount>0 && bush<0){bush=s.ticks;Note("first depleted bush");}
                    if(dry<0 && starting.All(i=>s.jobs[i].complete)){dry=s.ticks;Note("opening trio exhausted");}
                }
                foreach(var p in s.people)
                {
                    if(p.Military || p.bio.dead)continue;
                    personTicks++;
                    if(p.work is Work.Idle or Work.Waiting or Work.Discovering or Work.Unloading || p.Next>=0 && p.blocked!="")
                    {
                        late++;
                        string reason=p.bio.name+","+p.Role+","+(string.IsNullOrEmpty(p.blocked)?p.work.ToString():p.blocked.Replace(',',' '));
                        waiting.TryGetValue(reason,out int total);
                        waiting[reason]=total+1;
                    }
                }
                if(s.ticks%10==0)
                {
                    foreach(var choice in s.choices.ToArray())
                    {
                        if(choice.kind=="Refugees" && (!s.WelcomeQuote.Allowed ||
                            cautious && s.food<s.WelcomeQuote.Required+s.WelcomeQuote.demand))
                        {
                            if(s.Later(choice.site))Note("deferred group");
                            continue;
                        }
                        int prior=s.people.Count;
                        int pick=choice.kind switch{"Ruins"=>1,"Chest"=>rush?0:1,"Crypt"=>rush?1:0,_=>0};
                        if(!s.Resolve(choice.site,pick))continue;
                        Note(choice.kind+" "+(pick==0?choice.Left:choice.Right));
                        if(prior==s.people.Count)continue;
                        if(newcomer<0)newcomer=s.ticks;
                        for(int id=prior+1;id<=s.people.Count;id++)
                            Choose(id,(welcomed++%3) switch{0=>Job.Miner,1=>Job.Gatherer,_=>Job.Lumber});
                    }
                    if(rush && s.Find(4).Role==Job.Lumber && s.woodDelivered>=24)Choose(4,Job.Builder);
                    if(s.Built(Facility.Farm)>0 && !s.people.Any(p=>p.Role==Job.Farmer))
                        Choose(s.people.Count>=7?7:3,Job.Farmer);
                    if(s.people.Count>=7 && s.Find(3).Role==Job.Farmer && s.Find(7).Role==Job.Gatherer)
                    {
                        Choose(3,Job.Gatherer);
                        Choose(7,Job.Farmer);
                    }
                    // Reserve one course per career as soon as possible. A
                    // conservative start also keeps two minutes of rations.
                    if(!cautious || s.food>=s.Demand*2)
                        foreach(var trade in new[]{Job.Melee,Job.Archer})
                        {
                            if(s.CourseGate(trade)!="" || s.people.Any(p=>p.Role==trade || p.course==trade))continue;
                            var trainee=s.people.LastOrDefault(p=>p.Id!=1 && p.Role==Job.Lumber && !p.Enrolled) ??
                                s.people.FirstOrDefault(p=>p.Role==Job.Miner && !p.Enrolled);
                            if(trainee!=null && s.BeginCourse(trainee.Id,trade))Note(trainee.Name+" enrolled "+trade);
                        }
                    if(s.ticks%50==0)Plan();
                    if(s.ticks%100==0){s.Validate();Note("sample");}
                }
                if(replay && s.ticks is 731 or 2567 or 3000 or 4749)
                {
                    s=Settlement.Restore(s.Map,s.DiskSnapshot());
                    learned=-1;
                }
            }
            int soldiers=s.people.Count(p=>p.Role==Job.Melee);
            int archers=s.people.Count(p=>p.Role==Job.Archer);
            if(s.ticks!=6000 || !s.FoodBalanced || s.wood+s.spentWood+s.heldWood!=s.woodDelivered ||
                s.foodEaten+s.shortfall<150 || s.Population!=s.people.Count)throw new Exception("Opening ledger failed");
            results?.Add(FormattableString.Invariant($"{prefix},600,{Seconds(first)},{Seconds(tree)},{Seconds(bush)},{Seconds(dry)},{Seconds(empty)},{Seconds(newcomer)},{Seconds(soldier)},{s.Population},{s.Capacity},{s.food},{s.foodDelivered},{s.foodEaten},{s.welcomeSpent},{s.shortfall},{s.wood},{s.heldWood},{s.spentWood},{s.woodDelivered},{s.stone},{s.gold},{s.goldDelivered},{Seconds(late)},{Seconds(personTicks)},{100.0*late/personTicks:F2},{treeCount},{fruitCount},{s.discoveries.Count},{soldiers},{archers},{s.completedProjects}"));
            foreach(var pair in waiting)reasons?.Add(prefix+","+pair.Key+","+Seconds(pair.Value));
            return s.Snapshot();
        }
    }
}
