using System;
using System.Linq;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Welcome()
        {
            foreach(bool east in new[]{false,true})
            {
                var w=Crownmere();
                string side=Bank(east);
                foreach(int food in new[]{0,8})
                {
                    var start=Settlement.Start(w,east:east,settings:new PlaytestSettings{openingFood=food});
                    Assign(start,3,Job.Harvester);
                    Until(start,()=>start.foodDelivered>0);
                    log.Add($"MEASURE {side} pantry {food}, first food {start.clock:F1}s, consumed {start.foodEaten}, missed {start.shortfall}");
                    Check(start.FoodBalanced && start.foodDelivered==8 && (food==0?start.shortfall>0:start.shortfall==0),
                        side+" first delivery and consumption with "+food+" food at founding");
                }

                // Exact coverage boundary, including a partial meal carried across reload.
                var empty=Settlement.Start(w,east:east,settings:new PlaytestSettings{openingFood=60});
                var quote=empty.WelcomeQuote;
                Check(quote.Allowed && quote.after==8 && quote.demand==24 && quote.Required==60 &&
                    quote.Remaining==24 && quote.capacity==8,"Exactly three free beds and sixty food can admit a family");
                Run(empty,39);
                empty=Settlement.Restore(w,empty.DiskSnapshot());
                Run(empty,561);
                Check(empty.food==45 && empty.foodEaten==15 && empty.mealRemainder==0 &&
                    empty.FoodBalanced,"Exactly fifteen servings for five residents over a minute");

                var s=Settlement.Start(w,east:east,settings:new PlaytestSettings{openingFood=8});
                Assign(s,1,Job.Lumber);Assign(s,2,Job.Lumber);Assign(s,3,Job.Harvester);
                Assign(s,4,Job.Builder);Assign(s,5,Job.Scout);
                var cottage=SiteAt(s,Facility.Cottage,s.Home+4);
                int group=Array.FindIndex(w.sites,a=>a.k=="Refugees" && a.x>80==east);
                s.Mark(SurveyGoal.Visit,w.Site(w.sites[group]),5);
                Until(s,()=>s.DecisionAt(group)!=null);
                int foodOnSight=s.food,treasury=s.gold;
                int xp=s.Find(5).bio.xp;
                Check(s.Population==5 && s.Capacity==8 && s.welcomeSpent==0 && s.food<60 && !s.Resolve(group,0) &&
                    s.DecisionAt(group).deferred && s.food==foodOnSight && s.gold==treasury && s.Find(5).bio.xp==xp,
                    "A food shortfall preserves the choice, Scout XP and all inventory");
                int id=cottage.id;
                Assign(s,5,Job.Idle);
                s=Settlement.Restore(w,s.DiskSnapshot());
                Until(s,()=>s.jobs[id].complete && s.food>=60,4500);
                Check(s.Capacity==13 && s.Population==5 && s.WelcomeQuote.Allowed &&
                    s.DecisionAt(group).deferred && s.welcomeSpent==0,"Finished Cottage allows intake without auto-enrollment");
                s=Settlement.Restore(w,s.DiskSnapshot());
                var other=Settlement.Restore(w,s.DiskSnapshot());
                int held=s.food;
                Check(other.Resolve(group,1) && !other.Resolve(group,0) && other.food==held && other.Population==5 &&
                    other.gold==treasury && other.welcomeSpent==0,"Decline closes the case without charging food or gold");
                other=Settlement.Restore(w,s.DiskSnapshot());
                other.obstacles[other.HomeDoor]=true;
                Check(!other.Resolve(group,0) && other.nextPersonId==6 && other.food==held && other.Population==5 &&
                    other.DecisionAt(group)!=null,"Blocked arrival is atomic");
                xp=s.Find(5).bio.xp;
                Check(s.Resolve(group,0) && s.welcomeSpent==36 && s.food==held-36 && s.gold==treasury &&
                    s.Population==8 && s.people.Count==8 && s.refugees==0 && s.nextPersonId==9 &&
                    s.Welcomed==3 && s.Find(5).bio.xp==xp+24 && !s.Resolve(group,0),
                    "Three arrivals with one 36-food charge and one discovery credit");
                string record=s.Snapshot();
                s=Settlement.Restore(w,s.DiskSnapshot());
                var arrivals=s.people.Skip(5).ToArray();
                Check(s.Snapshot()==record && !s.Resolve(group,0) && s.Snapshot()==record &&
                    arrivals.All(p=>s.KnownWalkable(p.cell) && p.Role==Job.Idle && p.bio.xp==0 && p.fromHousehold) &&
                    arrivals.Select(p=>p.cell).Distinct().Count()==3 &&
                    s.people.Select(p=>p.bio.name).Distinct().Count()==8 &&
                    arrivals.Select(p=>p.bio.strength).Distinct().Count()==3 &&
                    s.people.Select(p=>p.Id).SequenceEqual(Enumerable.Range(1,8)),
                    "Three distinct idle people at accessible arrival points persist. Replay has no effects");
                int beforeTicks=s.ticks, beforeMeals=s.foodEaten;
                Run(s,600);
                Check(arrivals.All(p=>p.bio.xp==0) && s.foodEaten-beforeMeals==24 && s.ticks==beforeTicks+600,
                    "Eight mouths count once without background XP");
                int changes=0;
                s.RoleChanged+=(person,role)=>{if(person>5)changes++;};
                Assign(s,6,Job.Lumber);Assign(s,7,Job.Harvester);Assign(s,8,Job.Scout);
                Until(s,()=>s.Find(6).lifetimeWood>0 && s.Find(7).lifetimeFood>0 && s.Find(8).bio.xp>0,3000);
                Check(changes==3 && s.CancelProject(id) && !s.WelcomeQuote.Allowed && s.Population==8 &&
                    s.Capacity==8 && s.people.Count==8,"New people work immediately. Lost housing prevents intake without eviction");
                s=Settlement.Restore(w,s.DiskSnapshot());
                Check(s.welcomeSpent==36 && s.Welcomed==3 && s.Population==8 && s.FoodBalanced &&
                    s.Find(6).Role==Job.Lumber && s.Find(7).Role==Job.Harvester && s.Find(8).Role==Job.Scout,
                    "Expanded roster and career choices survive reload after housing loss");
                log.Add($"MEASURE {side} group {group}, stock {held} to {held-36}, 8 residents, 8 controllable, 24 meals over 60 s, 3 new careers");
            }
        }
    }
}
