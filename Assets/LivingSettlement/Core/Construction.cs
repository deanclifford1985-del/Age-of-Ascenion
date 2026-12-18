using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class Labour
    {
        public int person, units;
    }

    public sealed partial class Settlement
    {
        public const int ShedCost = 24;
        public const int BuildUnits = 1200;
        public int heldWood, spentWood;
        public List<int> projects = new List<int>();
        int Door(int center) => center - 2 * map.n;

        public static bool Inside(Basin world,int center,int cell) =>
            Abs(center%world.n-cell%world.n)<=1 && Abs(center/world.n-cell/world.n)<=1;
        bool Needed(int center,int cell)=>cell==Door(center) || Inside(map,center,cell);
        public int Blockers(int center)
        {
            if((uint)center>=fog.Length)return 0;
            int n=0;
            for(int dz=-2;dz<=1;dz++)for(int dx=-1;dx<=1;dx++)
            {
                if(dz==-2 && dx!=0)continue;
                int cell=center+dz*map.n+dx;
                if(Node(cell) is {type:SiteType.Tree,complete:false})n++;
            }
            return n;
        }

        bool ClearPriority(Ticket t)
        {
            if(t.type!=SiteType.Tree)return false;
            foreach(int index in projects)
            {
                var site=jobs[index];
                if(site.Open && site.clearing && Needed(site.cell,t.cell))return true;
            }
            return false;
        }

        public string PlotError(int center,bool clearFirst=false,int ignore=-1,Facility type=Facility.LumberShed)
        {
            string locked=Locked(type);
            if(locked!="")return locked;
            if((uint)center>=fog.Length || X(center)<1 || X(center)>=map.n-1 ||
                Z(center)<2 || Z(center)>=map.n-1)return "Choose a site inside the map";
            int door=Door(center);
            string occupied="";
            int trees=0;
            for(int dz=-2;dz<=1;dz++)for(int dx=-1;dx<=1;dx++)
            {
                if(dz==-2 && dx!=0)continue;
                int cell=center+dx+dz*map.n;
                bool entry=cell==door;
                if(fog[cell]==0)return "Explore the whole site first";
                var node=Node(cell);
                bool tree=node is {type:SiteType.Tree,complete:false};
                if(tree)trees++;
                if(obstacles[cell] || map.Water(cell) || (!tree && !KnownWalkable(cell)) ||
                    node is {complete:false} && !tree || sitesByCell.ContainsKey(cell) && node?.complete!=true)
                    return entry?"Needs an open south entrance":"Needs 3 x 3 clear land";
                foreach(var store in stores)
                    if(store.active && store.door==cell)return "Keep the storage entrance clear";
                foreach(int id in projects)
                {
                    if(id==ignore || jobs[id].cancelled || jobs[id].facility==Facility.Keep && jobs[id].complete)continue;
                    if(jobs[id].access==cell)return "Keep the blueprint entrance clear";
                    if(jobs[id].clearing && Inside(map,jobs[id].cell,cell))return "Clearing already planned";
                }
                foreach(var p in people)
                {
                    if(p.bio.dead)continue;
                    if(p.Enrolled && p.destination==cell)return "Keep the training place clear";
                    if(!entry && (p.cell==cell || p.Next==cell || p.ticket>=0 && jobs[p.ticket].access==cell))
                        occupied="Occupied by a settler";
                }
            }
            if(type==Facility.Farm && map.soil[center]<rules.farmFertility)
                return "Needs soil "+rules.farmFertility+"+  ·  Here "+map.soil[center];
            if(trees>0)return clearFirst?"":$"Clear {trees} trees first";
            return occupied;
        }

        // Until lumber is physically harvested, no terrain or access costs change.
        // Check connectivity on the resulting map before committing the footprint.
        string CommitFootprint(int center)
        {
            int door=Door(center);
            var camp=stores[0].Routes(this);
            if(!camp.Found(door))return "No known route from camp";
            Footprint(center,true);
            paths.Search(this,HomeDoor);
            bool usable=paths.Found(door);
            foreach(var p in people)
                if(!p.bio.dead && camp.Found(p.cell) && !paths.Found(p.cell))usable=false;
            foreach(int id in projects)
                if(!jobs[id].cancelled && (jobs[id].facility!=Facility.Keep || !jobs[id].complete) &&
                    camp.Found(jobs[id].access) && !paths.Found(jobs[id].access))usable=false;
            if(!usable)
            {
                Footprint(center,false);
                return "This site cuts off access";
            }
            RecheckPlot(center);
            return "";
        }

        void RecheckPlot(int center)
        {
            for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++)
                QueueApproaches(center+dx+map.n*dz);
            RefreshApproaches();
            WakeWorkers();
        }

        public bool Place(int center,out string reason,bool clearFirst=false,Facility type=Facility.LumberShed)
        {
            reason=PlotError(center,clearFirst,type:type);
            if(reason.Length!=0)return false;
            bool waiting=clearFirst && Blockers(center)>0;
            if(!waiting)
            {
                reason=CommitFootprint(center);
                if(reason.Length!=0)return false;
            }
            var t=Enqueue(SiteType.Project,center,0);
            t.facility=type;
            t.access=Door(center);
            t.contributions=new List<Labour>();
            t.clearing=waiting;
            projects.Add(t.id);
            if(waiting)WakeWorkers();
            else Fund(t);
            WakeBuilders();
            visualRevision++;
            return true;
        }

        void AdvanceClearings()
        {
            foreach(int id in projects)
            {
                var t=jobs[id];
                if(!t.Open || !t.clearing || Blockers(t.cell)>0)continue;
                t.restriction=PlotError(t.cell,false,id,t.facility);
                if(t.restriction=="")t.restriction=CommitFootprint(t.cell);
                if(t.restriction!="")continue;
                t.clearing=false;
                Fund(t);
                WakeBuilders();
                visualRevision++;
            }
        }

        public string ClearingStatus(Ticket t)
        {
            int count=Blockers(t.cell);
            if(count==0)return string.IsNullOrEmpty(t.restriction)?"Rechecking access":t.restriction;
            bool working=people.Exists(p=>p.Role==Job.Lumber && !p.bio.dead && !p.Enrolled);
            return (working?"Clearing":"Needs Lumber")+"  ·  "+count+(count==1?" tree left":" trees left");
        }

        bool Fund(Ticket t)
        {
            int cost=ProjectCost(t);
            if (t.paid == cost) return true;
            if (wood < cost || !t.Open) return false;
            wood -= cost;
            heldWood += cost;
            t.paid = cost;
            return true;
        }

        void WakeBuilders()
        {
            foreach (var p in people)
                if (p.Role == Job.Builder && p.work == Work.Waiting && p.load == 0) p.due = clock;
        }

        void StorageChanged()
        {
            // Re-evaluate at a tile boundary. A partially traversed edge is retained.
            foreach (var p in people)
            {
                if (p.work == Work.Hauling && p.fraction > 0) p.reconsider = true;
                if (p.load > 0 && (p.work == Work.Waiting || p.work == Work.Unloading || p.work == Work.Hauling && p.fraction == 0))
                {
                    ReleaseWork(p);
                    p.due = clock;
                    p.work = Work.Planning;
                }
            }
            WakeWorkers();
            sightDirty = true;
            visualRevision++;
        }

        public bool CancelProject(int id)
        {
            if ((uint)id >= jobs.Count) return false;
            var t = jobs[id];
            if (t.type != SiteType.Project || t.cancelled || t.facility==Facility.Keep && t.complete) return false;
            if (t.complete) CloseFacility(t);
            else
            {
                wood += t.paid;
                heldWood -= t.paid;
                t.paid = 0;
                if (t.owner != 0)
                {
                    var builder = Find(t.owner);
                    ReleaseWork(builder);
                    builder.work = Work.Planning;
                    builder.due = clock;
                }
            }
            ClearPriorityFor(t);
            if(t.complete && Field(t) is Ticket field)ClearPriorityFor(field);
            t.cancelled = true;
            if(t.complete)WorkshopRemoved(t);
            if(t.facility==Facility.Keep)
            {
                WakeBuilders();
                visualRevision++;
                return true;
            }
            if(!t.clearing)Footprint(t.cell,false);
            RecheckPlot(t.cell);
            WakeBuilders();
            StorageChanged();
            if(t.facility==Facility.Watchtower && t.complete)UpdateSight();
            return true;
        }

        partial void PlanBuilder(Person p)
        {
            string reason = "Waiting for a blueprint";
            bool searched=false;
            Ticket choice=null;
            Bid best=default;
            p.evaluated=0;
            foreach(int id in projects)
            {
                var t=jobs[id];
                if(!t.Open || t.owner!=0 || HeldForAnother(t,p))continue;
                if(t.clearing){reason=ClearingStatus(t);continue;}
                if(!searched){paths.Search(this,p.cell);searched=true;}
                if(!paths.Found(t.access)){reason="Blueprint entrance blocked";continue;}
                if(t.paid==0 && wood<ProjectCost(t)){reason=$"Need {ProjectCost(t)-wood} more wood";continue;}
                if(!StandFree(p,t.access)){reason="Entrance in use";continue;}
                float work=Rates.Seconds(p.bio,Job.Builder,BaseBuildSeconds(t.facility)*(BuildUnits-t.progress)/(float)BuildUnits);
                float walk=paths.Cost(t.access)/p.Speed;
                float guess=Taxicab(p.cell,t.access)*11/p.Speed;
                float weight=.25f+p.bio.intelligence*.0075f;
                var bid=Evaluate(p,t,t.access,1,work+walk*weight+guess*(1-weight),work+walk,0);
                p.evaluated++;
                if(bid.score<=best.score)continue;
                best=bid;
                choice=t;
            }
            // Compare without spending. Only the winning project gets a claim.
            if(choice!=null && Fund(choice) && Reserve(p,choice,choice.access))
            {
                RecordChoice(p,choice,best);
                p.reason=DisplayName(choice.facility)+"  ·  "+choice.paid+" wood reserved";
                Log(p,"Started work on the "+p.reason);
                Travel(p,Work.Approach,choice.access,paths);
                return;
            }
            if(!ClearEntrance(p))Wait(p,reason);
        }

        public int BaseBuildSeconds(Facility type)=>type switch
        {
            Facility.LumberShed=>Rates.shed,Facility.Farm=>Rates.farm,Facility.Cottage=>Rates.cottage,
            Facility.Excavation=>Rates.excavation,Facility.Granary=>Rates.granary,
            Facility.TrainingGrounds=>Rates.grounds,Facility.ArcheryRange=>Rates.range,
            Facility.Watchtower=>rules.growth.towerSeconds,Facility.Keep=>rules.growth.keepSeconds,
            Facility.Blacksmith or Facility.Armorsmith or Facility.Fletcher=>rules.forge.workshopSeconds,
            Facility.Armory=>rules.forge.armorySeconds,
            _=>throw new ArgumentOutOfRangeException(nameof(type))
        };

        // The numerator has units of 1/1000 tick of base work. Save the
        // remainder on the site, so pausing or changing Builder never creates
        // or destroys fractional labor. Progress still uses the original 1200 units.
        int BuildStep(Person p,Ticket t)
        {
            if(Rates.comparisonRates)return 8+p.bio.agility/20+p.Skill/12;
            int denominator=BaseBuildSeconds(t.facility)*10000;
            int increment=t.laborRemainder+BuildUnits*Rates.Rate(p.bio,Job.Builder);
            t.laborRemainder=increment%denominator;
            return increment/denominator;
        }

        partial void BuildProject(Person p)
        {
            var t = jobs[p.ticket];
            if (!t.Open || t.owner != p.Id || t.paid != ProjectCost(t) || t.access != p.cell || !KnownWalkable(p.cell))
            { Wait(p, "Blueprint entrance blocked"); return; }
            int units=Min(BuildUnits-t.progress,BuildStep(p,t));
            if(units==0)return;
            t.progress += units;
            var entry = t.contributions.Find(e => e.person == p.Id);
            if (entry == null)
            {
                entry = new Labour { person = p.Id };
                t.contributions.Add(entry);
            }
            entry.units += units;
            if (t.progress < BuildUnits) return;
            t.laborRemainder=0;
            t.complete = true;
            heldWood -= t.paid;
            spentWood += t.paid;
            completedProjects++;
            OpenFacility(t);
            int remainder=0;
            long workRemainder=0;
            foreach(var part in t.contributions)
            {
                int credit=part.units*60+remainder;
                remainder=credit%BuildUnits;
                long work=(long)part.units*BaseBuildSeconds(t.facility)*1000+workRemainder;
                workRemainder=work%BuildUnits;
                Find(part.person).bio.Contribute(Job.Builder,credit/BuildUnits,council,(int)(work/BuildUnits));
            }
            Log(p, $"{DisplayName(t.facility)} opened at {Tile(t.cell)}");
            ReleaseWork(p);
            p.work = Work.Planning;
            p.due = (ticks+2)/(float)TicksPerSecond;
            if(t.facility==Facility.Keep){WakeBuilders();visualRevision++;}
            else StorageChanged();
        }
    }
}
