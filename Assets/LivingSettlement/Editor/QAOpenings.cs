using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        enum Policy { Balanced, Aggressive, Conservative }
        const int TrialTicks=6000;
        static string Csv(params object[] cells)
        {
            string Field(object o)
            {
                string s=Convert.ToString(o,CultureInfo.InvariantCulture)??"";
                return s.IndexOfAny(new[]{',','"','\r','\n'})<0?s:"\""+s.Replace("\"","\"\"")+"\"";
            }
            return string.Join(",",cells.Select(Field));
        }

        sealed partial class OpeningTrial
        {
            readonly Policy plan;
            readonly bool east,keepChopping;
            readonly string side;
            readonly List<Facility> orders;
            readonly SortedDictionary<string,int> delayed=new SortedDictionary<string,int>();
            readonly List<string> events=new List<string>();
            readonly List<string> enlistments=new List<string>();
            readonly int delay;
            readonly int[] bushes;
            readonly int origin;
            Settlement s;
            int now=>s.ticks-origin;
            int firstFood=-1,firstTree=-1,firstBush=-1,emptyTrio=-1,emptyPantry=-1;
            int mineKnown=-1,switched=-1,gold=-1,hire=-1,arrival=-1,training=-1,soldier=-1;
            int firstEligible=-1,keepStart=-1,keepDone=-1,lossEstimateTick=-1;
            int treeCount,bushCount,projects,stationary,workerTicks,lockedWait,blockedSwitch,blockedIdle;
            int lastRevision=-1,firstShortage=-1,mining,scoutTicks,lowestFood,shortageTime;
            int priorGold,paid,trained,productionBefore,enrollmentLock,enrollmentIdle;
            string foregone="Unavailable",buyStatus="",firstBonus="NA";
            string Key=>keepChopping?"KeepLumber":delay>0?"DelayScout":plan.ToString();
            bool Rush=>plan==Policy.Aggressive;
            int Goal=>Rush?3:plan==Policy.Balanced?2:1;
            public OpeningTrial(bool east,Policy plan,int delay=0,bool keepChopping=false)
            {
                this.plan=plan;
                this.east=east;
                this.delay=delay;
                this.keepChopping=keepChopping;
                side=Bank(east);
                s=Settlement.Start(Crownmere(),east:east,wagon:true);
                if(!s.DeployWagon())throw new Exception("Wagon");
                Run(s,Settlement.DeployDuration);
                origin=s.ticks;
                if(!s.founded || s.seed!=12 || s.people.Count!=5 || s.people.Any(p=>p.Role!=Job.Idle) ||
                    origin!=Settlement.DeployDuration || s.gold!=0 || s.stone!=0 || s.wood!=0 || s.practice)
                    throw new Exception("Unexpected opening");
                lowestFood=s.food;
                bushes=s.jobs.Where(t=>t.type==SiteType.Berries).Select(t=>t.id).ToArray();
                Note("Founded on tick "+origin+" with "+bushes.Length+" known bushes");
                Job[] trades={Job.Lumber,Job.Lumber,Job.Harvester,Job.Builder,Job.Scout};
                for(int i=0;i<5;i++)
                    if(!s.Issue(i+1,CivilianOrder.AssignRole,trades[i]))throw new Exception("Initial profession");
                // Fixed edge marker. No hidden deposit, encounter or terrain reads.
                if(s.Mark(SurveyGoal.Visit,s.Map.ID(east?159:1,east?82:78),5)==0)throw new Exception("Edge marker");
                var layout=plan switch
                {
                    Policy.Aggressive=>new[]{Facility.Cottage,Facility.TrainingGrounds,Facility.Excavation,
                        Facility.Farm,Facility.Watchtower,Facility.Keep},
                    Policy.Conservative=>new[]{Facility.Watchtower,Facility.Farm,Facility.Cottage,
                        Facility.Excavation,Facility.Keep,Facility.TrainingGrounds},
                    _=>new[]{Facility.Cottage,Facility.Farm,Facility.Excavation,
                        Facility.TrainingGrounds,Facility.Watchtower,Facility.Keep}
                };
                orders=new List<Facility>(layout);
                var shed=RequestShed(s,east?146:14,east?79:81);
                if(s.Price(shed.facility)!=24)throw new Exception("Shed price changed");
                Note("Assigned 2 Lumber / 1 Harvester / 1 Builder / 1 Scout. Edge visit. B06 "+s.Tile(shed.cell));
            }

            void Note(string message)
            {
                events.Add(Csv(side,Key,Seconds(now),s.Population,s.Capacity,s.food,s.shortfall,s.wood,s.heldWood,
                    s.stone,s.gold,s.goldDelivered,s.discovered,s.foodDelivered,s.completedProjects,
                    s.people.Count(p=>p.Enrolled),s.graduated,s.DutyLeft(s.Find(2))/10.0,s.HomeTier,message));
            }

            Ticket Vein()=>s.jobs.Where(t=>t.type==SiteType.Gold && t.Open && s.fog[t.cell]!=0 &&
                t.lastAccess==AccessReport.Open).OrderBy(t=>s.Taxicab(s.Home,t.cell)).ThenBy(t=>t.cell).FirstOrDefault();

            void Build()
            {
                if(s.projects.Count!=s.completedProjects || orders.Count==0)return;
                if(plan==Policy.Balanced && orders[0]==Facility.Watchtower && s.Capacity<5+Goal)
                    orders.Insert(0,Facility.Cottage);
                if(Rush && orders[0]!=Facility.Farm && orders.Contains(Facility.Farm) && s.food<s.Demand)
                {
                    orders.Remove(Facility.Farm);
                    orders.Insert(0,Facility.Farm);
                    Note("Food below one minute of demand. Moved Farm forward");
                }
                Facility type=orders[0];
                if(type==Facility.Keep)
                {
                    if(!s.StartUpgrade())return;
                    keepStart=now;
                    Note("Started Keep at camp");
                    orders.RemoveAt(0);
                    return;
                }
                if(s.Locked(type)!="")return;
                int sign=east?-1:1;
                int target=type switch
                {
                    Facility.Excavation=>Vein()?.cell??s.Home-sign*8,
                    Facility.Farm=>s.Home-sign*(3+8*s.Map.n),
                    Facility.Cottage=>s.Home+sign*5,
                    Facility.Watchtower=>s.Home+sign*(9-6*s.Map.n),
                    _=>s.Home+sign*7
                };
                var plots=Enumerable.Range(0,s.fog.Length)
                    .Where(i=>s.fog[i]!=0 && s.Taxicab(i,s.Home)<=(type==Facility.Excavation?28:17))
                    .OrderBy(i=>s.Taxicab(i-2*s.Map.n,target)).ThenBy(i=>east?-i:i);
                foreach(int site in plots)
                    if(s.Place(site,out _,type:type))
                    {
                        orders.RemoveAt(0);
                        Note("Placed "+type+" at "+s.Tile(site));
                        return;
                    }
            }

            static bool Waiting(Person p)=>p.work is Work.Waiting or Work.Idle or Work.Discovering or Work.Unloading ||
                p.Next>=0 && !string.IsNullOrEmpty(p.blocked);

            void ObserveWorkers()
            {
                foreach(var p in s.people)
                {
                    if(p.Military || p.bio.dead || p.Enrolled)continue;
                    workerTicks++;
                    if(p.Role==Job.Miner)mining++;
                    if(p.Role==Job.Scout)scoutTicks++;
                    bool waits=Waiting(p);
                    if(p.Id==2 && !keepChopping && mineKnown>=0 && switched<0 && s.DutyLeft(p)>0)
                    {
                        blockedSwitch++;
                        if(waits)blockedIdle++;
                    }
                    if(!waits)continue;
                    stationary++;
                    if(s.DutyLeft(p)>0)lockedWait++;
                    string reason=Csv(side,Key,p.Id,p.Name,p.Role,string.IsNullOrEmpty(p.blocked)?p.work.ToString():p.blocked);
                    delayed.TryGetValue(reason,out int total);
                    delayed[reason]=total+1;
                }
            }

            void Observe()
            {
                while(s.NextReport!=null)
                {
                    var r=s.NextReport;
                    if(!s.Later(r.site))throw new Exception("Cannot defer "+r.kind);
                    Note("Deferred "+r.kind);
                }
                if(s.PendingApproval!=null)
                {
                    var p=s.PendingApproval;
                    if(!s.ConfirmService(p.Id,Inheritance.Preview(p.bio)))throw new Exception("Revised quote");
                    Note("Confirmed revised delivery bonus for "+p.Name);
                }
                if(firstFood<0 && s.foodDelivered>0){firstFood=now;Note("First food");}
                if(emptyPantry<0 && s.food==0){emptyPantry=now;Note("First empty pantry");}
                if(firstShortage<0 && s.shortfall>0){firstShortage=now;Note("First unmet ration");}
                if(s.food==0)shortageTime++;
                lowestFood=Math.Min(lowestFood,s.food);
                if(s.goldDelivered!=priorGold)
                {
                    if(gold<0)gold=now;
                    priorGold=s.goldDelivered;
                    Note("Gold deposited");
                }
                if(s.completedProjects>projects)
                {
                    var t=s.jobs[s.projects[projects++]];
                    if(!t.complete)throw new Exception("Unexpected project order");
                    if(t.facility==Facility.Keep)keepDone=now;
                    Note("Completed "+t.facility);
                }
                if(s.paidArrivals>paid)
                {
                    paid=s.paidArrivals;
                    if(arrival<0)
                    {
                        arrival=now;
                        if(plan==Policy.Aggressive && delay==0)ArrivalState=s.DiskSnapshot();
                    }
                    Note("Arrived "+s.people.Last().Name);
                }
                if(s.graduated>trained)
                {
                    foreach(var veteran in s.people.Where(p=>p.Military && p.bio.graduation.tick==s.ticks))
                    {
                        var g=veteran.bio.graduation;
                        if(!veteran.bio.InheritanceApplied || g.tuition!=s.Tuition || veteran.bio.militaryXP!=0)
                            throw new Exception("Unverified conversion");
                        string award=string.Join("/",g.bonus);
                        if(soldier<0){soldier=now;firstBonus=award;}
                        enlistments.Add(Csv(side,Key,veteran.Name,veteran.Id,Seconds(now),g.xp,
                            string.Join("/",g.earned),award,g.Total,string.Join("/",veteran.bio.Attributes()),g.tuition));
                        Note("Graduated "+veteran.Name+" +"+g.Total+" ("+award+")");
                        trained++;
                    }
                    if(trained!=s.graduated)throw new Exception("Receipt mismatch");
                }
                if(lastRevision!=s.visualRevision)
                {
                    lastRevision=s.visualRevision;
                    treeCount=bushCount=0;
                    foreach(var node in s.jobs)
                    {
                        if(!node.complete)continue;
                        if(node.type==SiteType.Tree)treeCount++;
                        if(node.type==SiteType.Berries)bushCount++;
                    }
                    if(treeCount>0 && firstTree<0){firstTree=now;Note("First tree felled");}
                    if(bushCount>0 && firstBush<0){firstBush=now;Note("First bush depleted");}
                    if(emptyTrio<0 && bushes.Length>0 && bushes.All(i=>s.jobs[i].complete))
                    {emptyTrio=now;Note("Starting berry patch depleted");}
                }
            }

            void Decide()
            {
                var bram=s.Find(2);
                if(mineKnown<0 && Vein()!=null)
                {
                    mineKnown=now;
                    Note("First known accessible gold");
                    if(!keepChopping && s.DutyLeft(bram)>0 && (s.AssignFirst(2,Vein().cell) || bram.Role!=Job.Lumber))
                        throw new Exception("Miner bypassed commitment");
                }
                if(!keepChopping && switched<0 && mineKnown>=0 && now>=Settlement.DutyTicks-1)
                {
                    var next=Vein();
                    if(next!=null)
                    {
                        var idea=s.PreviewAssignment(2,next.cell);
                        if(idea.role!=Job.Miner)throw new Exception("Lost deposit");
                        if(idea.Allowed && s.AssignFirst(2,next.cell))
                        {
                            if(now<Settlement.DutyTicks)throw new Exception("Premature switch");
                            switched=now;
                            Note("Bram to Miner at "+s.Tile(next.cell)+" after "+bram.lifetimeWood+" wood. Recent output "+foregone);
                        }
                        else if(now==Settlement.DutyTicks-1)Note("Miner change still locked");
                    }
                }
                if(now==Settlement.DutyTicks-1)
                {
                    lossEstimateTick=now;
                    productionBefore=bram.lifetimeWood;
                    foregone=s.EstimatedLoss(bram);
                }
                if(paid<Goal && s.Quote.Allowed)
                {
                    if(!s.Recruit())throw new Exception("Admission declined");
                    if(hire<0)hire=now;
                    Note("Ordered "+s.order.name+" for "+s.order.gold+" gold and "+s.order.food+" food");
                }
                if(s.CourseGate(Job.Melee)=="")
                {
                    var scout=s.Find(5);
                    if(Rush && firstFood>=0 && mineKnown>=0 && s.food>=s.Demand && !scout.Enrolled && !scout.Military)
                    {
                        if(s.DutyLeft(scout)>0)
                        {
                            if(enrollmentLock++==0)
                            {
                                Note("Funded Scout course blocked by commitment");
                                if(s.Enroll(5,Job.Melee,Inheritance.Preview(scout.bio)))
                                    throw new Exception("Early Scout training");
                            }
                            if(Waiting(scout))enrollmentIdle++;
                        }
                        else
                        {
                            if(firstEligible<0){firstEligible=now;Note("Scout eligible for service");}
                            if(now>=firstEligible+delay)Train(scout);
                        }
                    }
                    foreach(var p in s.people)
                        if(p.Id>5 && !p.Enrolled && !p.Military && p.Role==Job.Idle &&
                            s.CourseGate(Job.Melee)=="")Train(p);
                }
                if(now%10==0 || projects==s.completedProjects && s.projects.Count==projects &&
                    orders.Count>0 && orders[0]==Facility.Keep && s.wood>=s.Price(Facility.Keep))Build();
            }

            void Train(Person p)
            {
                var quote=Inheritance.Preview(p.bio);
                string loss=s.EstimatedLoss(p);
                if(!s.Enroll(p.Id,Job.Melee,quote))return;
                if(training<0)training=now;
                Note("Training "+p.Name+" from "+p.Role+" with +"+quote.Total+" and recent output "+loss);
            }

            public string ArrivalState { get; private set; }

            static string Fingerprint(string json)
            {
                using var h=SHA256.Create();
                return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(json))).Replace("-","").ToLowerInvariant();
            }

            void Review()
            {
                s.Validate();
                Reconcile(s);
                if(!s.GoldBalanced || s.otherGold!=0 || s.Welcomed!=0 || s.welcomeSpent!=0 ||
                    s.Population!=5+s.paidArrivals || s.graduated!=trained || s.people.Count(p=>p.Role==Job.Builder)!=1 ||
                    s.goldDelivered!=s.people.Sum(p=>p.lifetimeGold) || s.stone!=s.stoneDelivered ||
                    s.jobs.Any(t=>t.type==SiteType.Project && t.cancelled))
                    throw new Exception("Economy invariant "+side+" "+Key+" at "+Seconds(now));
            }

            public string Play(bool replay)
            {
                while(now<TrialTicks)
                {
                    Decide();
                    ObserveWorkers();
                    s.Tick();
                    Observe();
                    if(now%100==0){Review();Note("Sample");}
                    // Same decisions and observation cadence on both paths.
                    if(replay && (now is 731 or 2567 or 2999 or 3000 or 3877 or 4749 or 5521))
                    {
                        string json=s.DiskSnapshot();
                        var loaded=Settlement.Restore(s.Map,json);
                        if(loaded.Snapshot()!=s.Snapshot())throw new InvalidDataException("Reload at "+now);
                        s=loaded;
                    }
                }
                Review();
                if(now!=TrialTicks || lossEstimateTick!=2999 || s.foodEaten+s.shortfall<150)
                    throw new InvalidDataException("Trial duration");
                var pending=s.projects.Select(i=>s.jobs[i]).FirstOrDefault(t=>t.Open);
                var next=pending==null?orders.FirstOrDefault():pending.facility;
                buyStatus=paid>=Goal?"Intake target met":s.order.Active?"Recruit queued":s.Quote.reason;
                string why=pending!=null?(pending.paid>0?"Under construction":"Waiting for wood"):
                    orders.Count==0?"Done":next==Facility.Keep?s.UpgradeLock:s.Locked(next);
                Note("Finish. "+buyStatus+". "+(why=="Done"?"Built all":next+" "+why));
                return Csv(side,Key,Seconds(now),Seconds(firstFood),Seconds(firstTree),Seconds(firstBush),Seconds(emptyTrio),
                    Seconds(emptyPantry),Seconds(firstShortage),Seconds(mineKnown),Seconds(switched),Seconds(gold),Seconds(hire),Seconds(arrival),
                    Seconds(firstEligible),Seconds(training),Seconds(soldier),firstBonus,Seconds(keepStart),Seconds(keepDone),
                    s.Population,s.Capacity,s.food,s.foodDelivered,s.foodEaten,s.shortfall,lowestFood,Seconds(shortageTime),
                    s.wood,s.heldWood,s.spentWood,s.woodDelivered,s.stone,s.gold,s.goldDelivered,s.recruitmentGold,s.recruitmentFood,
                    s.order.gold,s.order.food,Seconds(mining),mining==0?"NA":(s.goldDelivered*600.0/mining).ToString("F2",CultureInfo.InvariantCulture),
                    productionBefore,foregone,s.Find(2).lifetimeWood,Seconds(scoutTicks),Seconds(lockedWait),Seconds(blockedSwitch),
                    Seconds(blockedIdle),Seconds(enrollmentLock),Seconds(enrollmentIdle),Seconds(stationary),Seconds(workerTicks),(stationary*100.0/workerTicks).ToString("F2",CultureInfo.InvariantCulture),
                    treeCount,bushCount,s.discovered,s.discoveries.Count,paid,s.graduated,s.people.Count(p=>p.Enrolled),Goal+(Rush?1:0),
                    s.completedProjects,string.Join("/",s.projects.Where(i=>s.jobs[i].complete).Select(i=>s.jobs[i].facility)),
                    orders.Count==0 && pending==null?"Done":next.ToString(),why,buyStatus);
            }

            public void WriteResult(List<string> output,List<string> trace,List<string> stalls,List<string> graduates,List<string> proof,
                List<string> followup=null,string folder=null)
            {
                string result=Play(false);
                var repeat=new OpeningTrial(east,plan,delay,keepChopping);
                string rerun=repeat.Play(true);
                if(result!=rerun || !events.SequenceEqual(repeat.events) || !delayed.SequenceEqual(repeat.delayed) ||
                    !enlistments.SequenceEqual(repeat.enlistments) || s.Snapshot()!=repeat.s.Snapshot() || ArrivalState!=repeat.ArrivalState)
                    throw new InvalidDataException("Replay divergence in "+side+" "+Key);
                proof.Add(Csv(side,Key,7,events.Count,Fingerprint(s.Snapshot()),Fingerprint(repeat.s.Snapshot()),"identical"));
                output.Add(result);
                trace.AddRange(events);
                foreach(var pair in delayed)stalls.Add(pair.Key+","+Seconds(pair.Value));
                graduates.AddRange(enlistments);
                if(followup==null)return;
                void SaveReview(int minutes)
                {
                    string path=Path.Combine(folder,"States",side+"-"+Key+"-"+minutes+".json");
                    s.Save(path);
                    if(Settlement.Load(s.Map,path).Snapshot()!=s.Snapshot())
                        throw new InvalidDataException("Review slot failed at "+minutes+" minutes");
                }
                SaveReview(10);
                // The 600 second CSVs above are already finalized. A separate
                // continuation measures when the upgrade can actually finish.
                string extension=ContinuePlan(false);
                if(extension!=repeat.ContinuePlan(true) || s.Snapshot()!=repeat.s.Snapshot() ||
                    !events.SequenceEqual(repeat.events))throw new InvalidDataException("Extended replay "+side+" "+Key);
                followup.Add(extension);
                SaveReview(20);
            }
        }

#if UNITY_EDITOR
        // Run from the Editor batch entry point to capture the exact JsonUtility
        // format for Windows playback without touching a campaign slot.
        public static void MeasureOpenings()
        {
            var path=Path.Combine("Builds","Openings-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff"));
            UnityEngine.Debug.Log(TrialOpenings(path));
            UnityEngine.Debug.Log("Opening records "+path);
        }
#endif

        public static string TrialOpenings(string destination)
        {
            Directory.CreateDirectory(destination);
            var rows=new List<string>{"bank,policy,seconds,first_food_s,first_tree_s,first_bush_s,starting_patch_out_s,"+
                "first_empty_pantry_s,first_unmet_s,visible_gold_s,first_switch_s,first_gold_s,first_order_s,first_paid_arrival_s,"+
                "scout_eligible_s,first_course_s,first_soldier_s,first_award_str_agi_con_int_dex_wis,keep_start_s,keep_done_s,"+
                "population,beds,food,food_delivered,eaten,missed,lowest_food,pantry_empty_s,"+
                "wood,held,spent,wood_delivered,stone,gold,gold_mined,paid_gold,paid_food,escrow_gold,escrow_food,"+
                "miner_s,gold_per_miner_min,bram_wood_299_9,bram_rate_before,bram_end_wood,scout_s,all_waiting_under_lock_s,"+
                "miner_switch_blocked_s,switch_blocked_idle_s,scout_course_locked_s,scout_locked_idle_s,waiting_worker_s,civilian_s,downtime_pct,trees,bushes,tiles,sites_found,"+
                "new_residents,soldiers,trainees,goal_soldiers,structures,completed,next,construction_reason,recruitment_status"};
            var controls=new List<string>{rows[0]};
            var events=new List<string>{"bank,policy,seconds,population,beds,food,missed,wood,held_wood,stone,gold,gold_delivered,"+
                "tiles,food_delivered,buildings,trainees,soldiers,bram_lock_s,camp_tier,event"};
            var delays=new List<string>{"bank,policy,id,name,job,reason,seconds"};
            var graduates=new List<string>{"bank,policy,name,id,seconds,civilian_xp,earned,award,total,final_attributes,tuition"};
            var proof=new List<string>{"bank,policy,reloads,events,original_sha256,replay_sha256,comparison"};
            var comparison=new List<string>{EnlistmentHeader};
            var followup=new List<string>{"bank,policy,limit_s,keep_started_s,keep_finished_s,first_soldier_s,arrivals,soldiers,food,unmet,wood,held,gold,structures,replay"};
            foreach(bool east in new[]{false,true})
            {
                foreach(Policy plan in Enum.GetValues(typeof(Policy)))
                {
                    var trial=new OpeningTrial(east,plan);
                    trial.WriteResult(rows,events,delays,graduates,proof,followup,destination);
                    if(plan==Policy.Aggressive)CompareArrival(east,trial.FirstPaid(),comparison);
                }
                new OpeningTrial(east,Policy.Aggressive,delay:1200).WriteResult(controls,events,delays,graduates,proof);
                new OpeningTrial(east,Policy.Balanced,keepChopping:true).WriteResult(controls,events,delays,graduates,proof);
            }
            void Export(string name,List<string> data)=>File.WriteAllLines(Path.Combine(destination,name+".csv"),data);
            Export("Openings",rows);
            Export("Controls",controls);
            Export("Trace",events);
            Export("Downtime",delays);
            Export("Graduates",graduates);
            Export("Replays",proof);
            Export("Enlistment",comparison);
            Export("BeyondTenMinutes",followup);
            return "PASS  6 openings and 4 controls with 10 matching save/load replays, 120000 ticks after founding. "+
                (comparison.Count-1)+" admission comparisons and "+(followup.Count-1)+" separate continuations through 20 minutes.\n"+string.Join("\n",rows.Skip(1).Select(x=>"MEASURE "+x));
        }
    }
}
