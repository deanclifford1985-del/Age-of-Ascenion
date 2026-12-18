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
        const int TrialTicks=18000;
        static string Csv(params object[] cells)
        {
            string Field(object o)
            {
                string s=Convert.ToString(o,CultureInfo.InvariantCulture)??"";
                return s.IndexOfAny(new[]{',','"','\r','\n'})<0?s:"\""+s.Replace("\"","\"\"")+"\"";
            }
            return string.Join(",",cells.Select(Field));
        }

        sealed class OpeningTrial
        {
            readonly Policy plan;
            readonly bool east;
            readonly string side,preset;
            readonly List<Facility> orders;
            readonly SortedDictionary<string,int> delayed=new SortedDictionary<string,int>();
            readonly List<string> events=new List<string>();
            readonly List<string> enlistments=new List<string>();
            readonly int[] bushes;
            readonly int origin;
            Settlement s;
            int now=>s.ticks-origin;
            int firstFood=-1,firstTree=-1,firstBush=-1,emptyTrio=-1,emptyPantry=-1;
            int hire=-1,arrival=-1,training=-1,soldier=-1;
            int keepStart=-1,keepDone=-1,firstCottage=-1,firstFull=-1,firstShortage=-1;
            int treeCount,bushCount,projects,stationary,workerTicks,lockedWait;
            int lastRevision=-1,lowestFood,shortageTime,underMinute,paid,trained;
            int booked,housingStall,fullQueue,queueTime,emptyHousing,emptyPrice,emptyReserve,emptyOther;
            int mining,scoutTicks;
            int peakQueue,ordersIssued,chargedCamp,chargedKeep,delayedByLock;
            string firstBonus="NA";
            string Key=>plan.ToString();
            bool Rush=>plan==Policy.Aggressive;
            int Goal=>Rush?3:plan==Policy.Balanced?2:1;

            public OpeningTrial(bool east,Policy plan,string preset)
            {
                this.plan=plan;
                this.east=east;
                this.preset=preset;
                var settings=new PlaytestSettings();
                if(preset=="B")settings.growth.seconds[0]=45;
                else if(preset=="C")settings.growth.food[0]=35;
                else if(preset!="A")throw new ArgumentException("Unknown preset");
                side=Bank(east);
                s=Settlement.Start(Crownmere(),east:east,wagon:true,settings:settings);
                if(!s.DeployWagon())throw new Exception("Wagon");
                Run(s,Settlement.DeployDuration);
                origin=s.ticks;
                if(!s.founded || s.seed!=12 || s.people.Count!=5 || s.people.Any(p=>p.Role!=Job.Idle) ||
                    origin!=Settlement.DeployDuration || s.gold!=0 || s.stone!=0 || s.wood!=0 || s.practice)
                    throw new Exception("Unexpected opening");
                lowestFood=s.food;
                if(s.food!=40 || s.Capacity!=8 || s.HeldBeds!=0 || s.autoRecruit || s.Quote.priceGold!=0 ||
                    s.rules.foodPerMinute!=3 || s.rules.growth.autoReserveSeconds!=60)
                    throw new Exception("Unexpected Campfire terms");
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
                if(!s.Recruit())throw new Exception("No initial order");
                hire=now;
                s.SetAutoRecruit(true);
                LogOrder();
            }

            void LogOrder()
            {
                var ticket=s.RecruitAt(s.HeldBeds-1);
                if(ticket.key<=0 || ticket.gold!=0 || s.admissionSerial!=++ordersIssued)
                    throw new Exception("Order mismatch");
                peakQueue=Math.Max(peakQueue,s.HeldBeds);
                Note($"Ordered {ticket.name} for {ticket.food} Food, {ticket.duration/10}s, tier {ticket.tier}, {s.HeldBeds} held");
            }

            void Note(string message)
            {
                events.Add(Csv(preset,side,Key,Seconds(now),s.Population,s.Capacity,s.food,s.shortfall,s.wood,s.heldWood,
                    s.stone,s.gold,s.goldDelivered,s.discovered,s.foodDelivered,s.completedProjects,
                    s.HeldBeds,s.HeldFood,s.people.Count(p=>p.Enrolled),s.graduated,s.HomeTier,message));
            }

            Ticket Vein()=>s.jobs.Where(t=>t.type==SiteType.Gold && t.Open && s.fog[t.cell]!=0 &&
                t.lastAccess==AccessReport.Open).OrderBy(t=>s.Taxicab(s.Home,t.cell)).ThenBy(t=>t.cell).FirstOrDefault();

            void Build()
            {
                if(s.projects.Count!=s.completedProjects)return;
                if(plan==Policy.Balanced && s.FreeBeds<=0 && s.Built(Facility.Cottage)==1 &&
                    s.Built(Facility.TrainingGrounds)>0 && !orders.Contains(Facility.Cottage))
                    orders.Insert(0,Facility.Cottage);
                if(orders.Count==0)return;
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
                    if(!waits)continue;
                    stationary++;
                    if(s.DutyLeft(p)>0)lockedWait++;
                    string reason=Csv(preset,side,Key,p.Id,p.Name,p.Role,string.IsNullOrEmpty(p.blocked)?p.work.ToString():p.blocked);
                    delayed.TryGetValue(reason,out int total);
                    delayed[reason]=total+1;
                }
            }

            // Count complete 100 ms intervals. Housing pressure can coexist with
            // a busy queue. Idle reasons below are mutually exclusive.
            void ObserveQueue()
            {
                if(s.HeldBeds==Settlement.RecruitLimit)fullQueue++;
                var q=s.Quote;
                if(s.FreeBeds<=0)
                {
                    if(firstFull<0){firstFull=now;Note("All beds occupied or held");}
                    booked++;
                    if(s.HeldBeds<Settlement.RecruitLimit && q.Remainder>=q.reserve)housingStall++;
                }
                if(s.order.Active && s.Population<s.Capacity && s.KnownWalkable(s.HomeDoor) &&
                    s.order.progress<s.order.duration)queueTime++;
                else if(s.FreeBeds<=0)emptyHousing++;
                else if(s.food<q.priceFood)emptyPrice++;
                else if(s.food-q.priceFood<q.reserve)emptyReserve++;
                else emptyOther++;
            }

            // Same intake and staffing policy across A, B and C. No compulsory
            // mining assignment. A new worker can take a known vein only when
            // there is already a depot and the settlement has enough labor.
            void Staff(Person p)
            {
                Job role=p.Id%2==0?Job.Harvester:Job.Lumber;
                if(p.Id==11 && s.Built(Facility.Excavation)>0 && Vein()!=null)role=Job.Miner;
                if(!s.Issue(p.Id,CivilianOrder.AssignRole,role))throw new Exception("Worker assignment "+p.Id);
                Note($"Assigned {p.Name} to {role}");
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
                if(s.food<s.Demand)underMinute++;
                if(s.admissionSerial!=ordersIssued)LogOrder();
                if(s.completedProjects>projects)
                {
                    var t=s.jobs[s.projects[projects++]];
                    if(!t.complete)throw new Exception("Unexpected project order");
                    if(t.facility==Facility.Keep)keepDone=now;
                    if(t.facility==Facility.Cottage && firstCottage<0)firstCottage=now;
                    Note("Completed "+t.facility);
                }
                if(s.paidArrivals>paid)
                {
                    paid=s.paidArrivals;
                    if(arrival<0)arrival=now;
                    var resident=s.people.Last();
                    if(resident.recruitedAt==1)chargedCamp++;else chargedKeep++;
                    Note($"Arrived {resident.Name} at tier {resident.recruitedAt}");
                    Staff(resident);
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
                        enlistments.Add(Csv(preset,side,Key,veteran.Name,veteran.Id,Seconds(now),g.xp,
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
                if(s.CourseGate(Job.Melee)=="")
                {
                    var scout=s.Find(5);
                    if(Rush && firstFood>=0 && s.food>=s.Demand && !scout.Enrolled && !scout.Military)
                    {
                        if(s.DutyLeft(scout)==0)Train(scout);
                        else delayedByLock++;
                    }
                    // Keep the first two Harvesters at work. Enlist established
                    // woodcutters first, never an arrival under commitment.
                    int remaining=Goal-s.people.Count(p=>p.Id>5 && (p.Enrolled || p.Military));
                    foreach(var p in s.people)
                    {
                        if(remaining==0 || s.CourseGate(Job.Melee)!="")break;
                        if(p.Id<=5 || p.Enrolled || p.Military || p.Role!=Job.Lumber || s.DutyLeft(p)!=0)continue;
                        Train(p);
                        if(p.Enrolled)remaining--;
                    }
                }
                if(now%10==0)Build();
            }

            void Train(Person p)
            {
                var quote=Inheritance.Preview(p.bio);
                string loss=s.EstimatedLoss(p);
                if(!s.Enroll(p.Id,Job.Melee,quote))return;
                if(training<0)training=now;
                Note("Training "+p.Name+" from "+p.Role+" with +"+quote.Total+" and recent output "+loss);
            }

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
                    !s.autoRecruit || s.recruitmentGold!=0 || s.HeldGold!=0 || s.legacySerial!=0 ||
                    s.recruitmentFood!=chargedCamp*s.rules.growth.food[0]+chargedKeep*22 ||
                    s.Population!=5+s.paidArrivals || s.graduated!=trained || s.people.Count(p=>p.Role==Job.Builder)!=1 ||
                    s.goldDelivered!=s.people.Sum(p=>p.lifetimeGold) || s.stone!=s.stoneDelivered ||
                    s.jobs.Any(t=>t.type==SiteType.Project && t.cancelled) ||
                    (s.HomeTier==2)!=(keepDone>=0) || s.Built(Facility.Keep)>1 ||
                    queueTime+emptyHousing+emptyPrice+emptyReserve+emptyOther!=now ||
                    s.HeldBeds+paid!=s.admissionSerial || s.FreeBeds<0 || s.foodEaten+s.shortfall<now/40)
                    throw new Exception("Economy invariant "+preset+" "+side+" "+Key+" at "+Seconds(now));
            }

            public const string Header="preset,bank,policy,minutes,camp_food,camp_seconds,first_order_s,first_arrival_s,"+
                "first_course_s,first_soldier_s,first_bonus,first_food_s,first_tree_s,first_bush_s,starting_patch_out_s,"+
                "first_empty_s,first_missed_s,first_cottage_s,first_all_beds_s,keep_start_s,keep_done_s,"+
                "population,civilians,trainees,soldiers,goal_soldiers,beds,held_beds,available_beds,food,held_food,"+
                "food_delivered,eaten,missed,lowest_food,empty_s,under_minute_s,wood,held_wood,spent_wood,wood_delivered,stone,gold,"+
                "orders,arrivals,camp_arrivals,keep_arrivals,recruitment_food,recruitment_gold,peak_queue,full_queue_s,"+
                "beds_booked_s,housing_stall_s,working_queue_s,queue_idle_s,idle_housing_s,idle_price_s,idle_reserve_s,idle_other_s,"+
                "lumber,harvesters,builders,scouts,miners,idle_roles,waiting_worker_s,worker_s,downtime_pct,waiting_locked_s,"+
                "scout_s,miner_s,scout_course_locked_s,trees,bushes,tiles,structures,completed,next,recruitment_status";
            string Result()
            {
                int Workers(Job role)=>s.people.Count(p=>!p.Enrolled && !p.Military && p.Role==role);
                int trainees=s.people.Count(p=>p.Enrolled);
                int active=s.people.Count(p=>!p.Enrolled && !p.Military);
                if(active+trainees+trained!=s.Population || chargedCamp+chargedKeep!=paid)
                    throw new Exception("Workforce mismatch");
                string done=string.Join(" ",s.projects.Select(k=>s.jobs[k]).Where(t=>t.complete).Select(t=>t.facility));
                string next=s.projects.Count>projects?s.jobs[s.projects[projects]].facility+" in progress":
                    orders.Count>0?orders[0].ToString():"Plan finished";
                return Csv(preset,side,Key,now/600,s.rules.growth.food[0],s.rules.growth.seconds[0],Seconds(hire),Seconds(arrival),
                    Seconds(training),Seconds(soldier),firstBonus,Seconds(firstFood),Seconds(firstTree),Seconds(firstBush),Seconds(emptyTrio),
                    Seconds(emptyPantry),Seconds(firstShortage),Seconds(firstCottage),Seconds(firstFull),Seconds(keepStart),Seconds(keepDone),
                    s.Population,active,trainees,trained,Goal+(Rush?1:0),s.Capacity,s.HeldBeds,s.FreeBeds,s.food,s.HeldFood,
                    s.foodDelivered,s.foodEaten,s.shortfall,lowestFood,Seconds(shortageTime),Seconds(underMinute),
                    s.wood,s.heldWood,s.spentWood,s.woodDelivered,s.stone,s.gold,
                    ordersIssued,paid,chargedCamp,chargedKeep,s.recruitmentFood,s.recruitmentGold,peakQueue,Seconds(fullQueue),
                    Seconds(booked),Seconds(housingStall),Seconds(queueTime),Seconds(now-queueTime),Seconds(emptyHousing),
                    Seconds(emptyPrice),Seconds(emptyReserve),Seconds(emptyOther),
                    Workers(Job.Lumber),Workers(Job.Harvester),Workers(Job.Builder),Workers(Job.Scout),Workers(Job.Miner),Workers(Job.Idle),
                    Seconds(stationary),Seconds(workerTicks),(100d*stationary/workerTicks).ToString("F2",CultureInfo.InvariantCulture),
                    Seconds(lockedWait),Seconds(scoutTicks),Seconds(mining),Seconds(delayedByLock),
                    treeCount,bushCount,s.discovered,s.completedProjects,done,next,
                    s.order.Active?"In progress":s.Quote.automaticReason);
            }

            int reloads;
            void PlayTo(int until,bool replay)
            {
                while(now<until)
                {
                    Decide();
                    ObserveWorkers();
                    ObserveQueue();
                    s.Tick();
                    Observe();
                    if(now%100==0)Review();
                    if(replay && (now is 159 or 299 or 731 or 2567 or 2999 or 3000 or 3877 or 4749 or
                        5521 or 6000 or 7790 or 9401 or 11374 or 12000 or 13077 or 14713 or 16311 or 17919))
                    {
                        var loaded=Settlement.Restore(s.Map,s.DiskSnapshot());
                        if(loaded.Snapshot()!=s.Snapshot())throw new InvalidDataException("Reload at "+now);
                        s=loaded;
                        reloads++;
                    }
                }
                if(now!=until || hire!=0 || arrival!=s.rules.growth.seconds[0]*10)
                    throw new InvalidDataException("Opening timing mismatch");
            }

            public void WriteResult(List<string> output,List<string> trace,List<string> stalls,
                List<string> graduates,List<string> proof,string folder)
            {
                var repeat=new OpeningTrial(east,plan,preset);
                for(int tick=6000;tick<=TrialTicks;tick+=6000)
                {
                    PlayTo(tick,false);
                    repeat.PlayTo(tick,true);
                    string row=Result();
                    string full=s.Snapshot(),loaded=repeat.s.Snapshot();
                    if(row!=repeat.Result() || !events.SequenceEqual(repeat.events) || !delayed.SequenceEqual(repeat.delayed) ||
                        !enlistments.SequenceEqual(repeat.enlistments) || full!=loaded)
                        throw new InvalidDataException("Replay divergence at "+tick+" in "+preset+" "+side+" "+Key);
                    proof.Add(Csv(preset,side,Key,tick/600,repeat.reloads,events.Count,Fingerprint(full),Fingerprint(loaded),"identical"));
                    output.Add(row);
                    foreach(var pair in delayed)stalls.Add(pair.Key+","+tick/600+","+Seconds(pair.Value));
                    string path=Path.Combine(folder,"States",preset+"-"+side+"-"+Key+"-"+tick/600+".json");
                    s.Save(path);
                    if(Settlement.Load(s.Map,path).Snapshot()!=full)
                        throw new InvalidDataException("Disk state mismatch at "+tick);
                }
                trace.AddRange(events);
                graduates.AddRange(enlistments);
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
            var rows=new List<string>{OpeningTrial.Header};
            var events=new List<string>{"preset,bank,policy,seconds,population,beds,food,missed,wood,held_wood,stone,gold,gold_delivered,"+
                "tiles,food_delivered,buildings,held_beds,held_food,trainees,soldiers,camp_tier,event"};
            var delays=new List<string>{"preset,bank,policy,id,name,job,reason,minutes,seconds"};
            var graduates=new List<string>{"preset,bank,policy,name,id,seconds,civilian_xp,earned,award,total,final_attributes,tuition"};
            var proof=new List<string>{"preset,bank,policy,minutes,reloads,events,original_sha256,replay_sha256,comparison"};
            var comparison=new List<string>{EnlistmentHeader};
            foreach(string preset in new[]{"A","B","C"})
            foreach(bool east in new[]{false,true})
            foreach(Policy plan in Enum.GetValues(typeof(Policy)))
            {
                var trial=new OpeningTrial(east,plan,preset);
                trial.WriteResult(rows,events,delays,graduates,proof,destination);
            }
            void Export(string name,List<string> data)=>File.WriteAllLines(Path.Combine(destination,name+".csv"),data);
            Export("Openings",rows);
            Export("Trace",events);
            Export("Downtime",delays);
            Export("Graduates",graduates);
            Export("Replays",proof);
            foreach(bool east in new[]{false,true})CompareArrival(east,CourseControl(east),comparison);
            Export("Enlistment",comparison);
            return $"PASS 18 matched openings at three checkpoints, {proof.Count-1} exact replays, {graduates.Count-1} graduations, {comparison.Count-1} separate enlistment controls.";
        }
    }
}
