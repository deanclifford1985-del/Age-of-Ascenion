using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        public static Job Method(SiteType type)=>type switch
        {
            SiteType.Berries=>Job.Gatherer, SiteType.Crop=>Job.Farmer,
            SiteType.Fish=>Job.Fisher, SiteType.Deer=>Job.Hunter, _=>Job.Idle
        };

        public static string FoodAction(Ticket source,bool walking)=>source.type switch
        {
            SiteType.Crop=>walking?"Walking to field":source.ripeTick==0?"Planting crops":"Harvesting grain",
            SiteType.Deer=>walking?"Tracking deer":"Hunting deer",
            SiteType.Fish=>walking?"Walking to shore":"Fishing",
            _=>walking?"Walking to berries":"Gathering berries"
        };

        bool HasShore(int cell)
        {
            bool Shore(int i)=>(uint)i<fog.Length && Taxicab(i,cell)==1 && fog[i]!=0 && map.Water(i);
            return Shore(cell-1) || Shore(cell+1) || Shore(cell-map.n) || Shore(cell+map.n);
        }

        string Needs(Ticket t)
        {
            if(t.type==SiteType.Deer)
            {
                if(rules.noHuntingKit)return "Hunting needs a bow";
                if(t.availableTick>ticks)return "Herd scattered";
            }
            if(t.type==SiteType.Fish)
            {
                if(rules.noFishingTackle)return "Fishing needs tackle";
                if(!HasShore(t.cell))return "Scout the fishing shore";
            }
            return "";
        }

        public string MethodStatus(Job method)
        {
            bool known=false,available=false;
            string issue="";
            foreach(var t in jobs)
            {
                if(t.cancelled || Method(t.type)!=method)continue;
                known=true;
                if(t.complete)continue;
                available=true;
                if(t.owner!=0){issue="In use";continue;}
                if(t.ripeTick>ticks){issue=FieldReport(t);continue;}
                issue=Needs(t);
                if(issue!="")continue;
                if(t.lastAccess==AccessReport.Blocked){issue="No known approach";continue;}
                return t.type==SiteType.Crop?FieldReport(t):"Known";
            }
            return !known?method==Job.Farmer?"Build a Farm":"Scout for sites":
                !available?"Depleted":issue;
        }

        // Work routes and held batches are commitments. Re-evaluate at a safe
        // boundary. Prefer the previous method within an 8 percent margin.
        void PlanFood(Person p)
        {
            paths.Search(this,p.cell);
            bool known=false,active=false,free=false,growing=false,access=false,stored=false;
            string equipment="";
            Ticket best=null;
            Store destination=null;
            int bestCell=-1;
            float high=0,bestWork=0;
            p.evaluated=0;
            float accuracy=.22f+.78f*p.bio.intelligence/100;
            foreach(var t in jobs)
            {
                Job method=Method(t.type);
                if(method==Job.Idle || t.cancelled)continue;
                known=true;
                if(!t.Open)continue;
                active=true;
                if(t.owner!=0)continue;
                free=true;
                if(t.ripeTick>ticks){growing=true;continue;}
                string need=Needs(t);
                if(need!=""){equipment=need;continue;}
                bool field=t.type==SiteType.Crop;
                bool planting=field && t.ripeTick==0;
                int stand=field?t.access:Access(t.cell,paths);
                if(!paths.Found(stand))continue;
                bool contested=false;
                float crowd=0;
                foreach(var other in people)
                {
                    if(other==p)continue;
                    if(other.ticket>=0)
                    {
                        int spot=jobs[other.ticket].access;
                        if(spot==stand){contested=true;break;}
                        if(Taxicab(spot,stand)<3)crowd+=.85f;
                    }
                    if(other.Enrolled && other.destination==stand){contested=true;break;}
                }
                if(contested)continue;
                access=true;
                var store=Nearest(stand,Goods.Food,out int haul,p);
                if(store==null)continue;
                stored=true;
                int outward=paths.Cost(stand);
                foreach(var other in people)
                    if(other!=p && other.load>0 && other.store==store.id)crowd+=UnloadTicks*Step;
                int amount=planting?Min(rules.cropFood,CapacityFor(p,Goods.Food)):Batch(p,t);
                float work=FoodWork(p,t,amount,planting);
                // Account for return trips to reap a planting. Growth is
                // unattended, so it can overlap other useful work.
                float future=planting?(rules.growingSeconds+FoodWork(p,t,amount,false))*
                    amount/rules.cropFood:0;
                float risk=0;
                foreach(int index in guarded)
                    if(!discoveries.Contains(index) && Taxicab(stand,map.Site(map.sites[index]))<6)risk+=6;
                if(method==Job.Hunter && rules.escapeEvery>0)risk+=work/Max(1,rules.escapeEvery-1);
                float travel=outward/p.Speed+haul/(17+p.bio.agility*.12f);
                float rough=(Taxicab(p.cell,stand)+Taxicab(stand,store.door))*11/p.Speed;
                float time=work+future+crowd+risk+.3f;
                float score=amount/(time+rough*(1-accuracy)+travel*accuracy);
                if(method==p.lastFoodMethod)score*=1.08f;
                p.evaluated++;
                if(score<=high)continue;
                high=score;
                best=t;
                bestCell=stand;
                bestWork=work;
                destination=store;
                p.predictedOut=outward;
                p.predictedHaul=haul;
                p.expectedRate=amount/(time+travel);
            }
            if(best==null || !Reserve(p,best,bestCell))
            {
                if(ClearEntrance(p))return;
                Wait(p,!known?"No known food — scouting needed":!active?"Known food exhausted — scout for more":
                    !free?"Food sources in use":access && !stored?"No reachable food storage":
                    growing?FieldWait():equipment!=""?equipment:"No accessible food source");
                return;
            }
            p.store=destination.id;
            p.workNeeded=bestWork;
            p.reason=Career.SkillLabel(Method(best.type))+"  ·  "+destination.Name;
            Log(p,$"{p.reason} at {Tile(best.cell)}, {p.evaluated} options, {p.expectedRate:0.00}/s");
            Travel(p,Work.Approach,bestCell,paths);
        }

        int CapacityFor(Person p,Goods product)=>product==Goods.Food?6+p.bio.wisdom/25:p.Capacity;
        float FoodWork(Person p,Ticket t,int amount,bool planting)
        {
            if(planting)return rules.plantingSeconds/(1+p.Skill*.008f);
            if(t.type==SiteType.Deer)return rules.huntSeconds;
            if(t.type==SiteType.Fish)return rules.fishSeconds;
            return p.WorkSeconds(Goods.Food,amount);
        }

        public int nextHerdTick;
        bool HerdEscaped(Person p,Ticket t)
        {
            t.attempts++;
            if(rules.escapeEvery==0 || t.attempts%rules.escapeEvery!=0)return false;
            t.availableTick=ticks+80;
            if(nextHerdTick==0 || nextHerdTick>t.availableTick)nextHerdTick=t.availableTick;
            visualRevision++;
            Log(p,"Deer escaped. No catch");
            Wait(p,"Herd scattered",.5f);
            return true;
        }
    }
}
