using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void ArtisanChecks()
        {
            var g=Settlement.Start(Crownmere(),practice:true);
            var p=g.Find(1);
            var b=p.bio;
            int[] original=b.Attributes();
            int before=g.CraftRate(p,Craft.Blacksmithing);
            Check(g.Issue(1,CivilianOrder.AssignRole,Job.Artisan) &&
                g.DutyLeft(p)==3000 && !g.Issue(1,CivilianOrder.AssignRole,Job.Idle) &&
                !g.BeginCourse(1,Job.Melee),"Artisan has the same five-minute commitment");
            Check(g.Rates.Natural(b,Job.Artisan).Hundredths==b.intelligence*40+b.dexterity*40+b.strength*20,
                "Artisan aptitude uses Intelligence, Dexterity and Strength");
            b.CompleteCraft(Craft.Blacksmithing,17,60000,g.council);
            Check(b.xp==17 && b.training[(int)Job.Artisan]==17 && b.SkillNow==15 &&
                b.CraftSkill(Craft.Blacksmithing)==15 && b.CraftSkill(Craft.Fletching)==0 &&
                g.CraftRate(p,Craft.Blacksmithing)>g.CraftRate(p,Craft.Fletching) &&
                g.CraftRate(p,Craft.Fletching)>before,"Practice improves general and specialty rates with one XP payment");
            Check(b.Attributes().SequenceEqual(original) && Inheritance.Preview(b).Total==0,
                "Artisan practice does not change natural attributes or grant unapproved inheritance");
            var ranking=new SkillRanking();
            ranking.Toggle(Job.Artisan);
            ranking.Refresh(g);
            Check(ranking.rows[0].person==p && ranking.rows[0].score==g.JobSkill(p,Job.Artisan),
                "Artisan skill sorts the live roster");
            g=Settlement.Restore(g.Map,g.DiskSnapshot());
            Check(g.Find(1).bio.CraftSkill(Craft.Blacksmithing)==15 &&
                g.DutyLeft(g.Find(1))==3000,"Workshop practice and commitment persist");
            Until(g,()=>g.DutyLeft(g.Find(1))==0,3010);
            Check(g.BeginCourse(1,Job.Melee),"Artisan can retrain when commitment expires");
            Until(g,()=>g.Find(1).Military);
            b=g.Find(1).bio;
            Check(b.InheritanceApplied && b.graduation.Total==0 && b.CraftSkill(Craft.Blacksmithing)==15 &&
                b.Attributes().SequenceEqual(original) && b.history.Contains(Job.Artisan),
                "Permanent service preserves Artisan records without an extra bonus");
            g.Validate();
        }

        static void WorkshopChecks()
        {
            var halls=new[]{Facility.Blacksmith,Facility.Fletcher,Facility.Armorsmith,Facility.Armory};
#if UNITY_EDITOR
            foreach(var f in halls.Append(Facility.SiegeWorkshop))
            foreach(var nation in new[]{Nation.Crown,Nation.Grove})
            foreach(bool far in new[]{false,true})
            {
                var model=Ascension.Workshop.CrownPlots.Carve(f,0,far,nation);
                var mesh=model.Finish("Workshop validation");
                var bounds=mesh.bounds;
                UnityEngine.Object.DestroyImmediate(mesh);
                Check(model.Count>120 && bounds.size.y>1.5f && bounds.size.y<4 &&
                    bounds.size.x<3.4f && bounds.size.z<3.4f,"Three tile yard "+f+" "+nation+" distant="+far);
            }
#endif
            Check(halls.Append(Facility.SiegeWorkshop).Select(Settlement.CatalogId).Distinct().Count()==5
                && Settlement.CatalogId(Facility.Blacksmith)=="B15" && Settlement.CatalogId(Facility.SiegeWorkshop)=="B23"
                && Settlement.CatalogId(Facility.Armory)=="B24","Five separate architectural pairs");
            foreach(bool east in new[]{false,true})
            {
                var game=Crew(east);
                Check(!game.Place(game.Home,out string why,type:Facility.SiegeWorkshop) && why.Contains("planned"),
                    "No payment for future siege production");
                foreach(var f in halls)
                {
                    int count=game.stores.Count;
                    var site=Construct(game,f);
                    Check(game.Built(f)==1 && game.stores.Count==count && game.KnownWalkable(site.access)
                        && game.DisplayName(f)!=Settlement.TradeHall(f,Nation.Grove),
                        Bank(east)+" "+f+" has its own paired name and a reachable door");
                    game=Settlement.Restore(game.Map,game.DiskSnapshot());
                    Check(game.Built(f)==1 && game.jobs[site.id].cell==site.cell,"Workshop survives reload");
                }
                foreach(var id in game.projects.ToArray())
                {
                    var f=game.jobs[id].facility;
                    Check(game.CancelProject(id) && !game.CancelProject(id) && game.Built(f)==0,
                        "Remove "+f+" exactly once");
                }
                game.Validate();
            }
        }

        static void EquipmentChecks()
        {
            var world=Crownmere();
            var g=Settlement.Start(world,practice:true);
            Check(g.pieces.Count==0 && g.BeginCourse(1,Job.Melee) && g.BeginCourse(2,Job.Archer)
                && g.BeginCourse(3,Job.Caster) && g.BeginCourse(4,Job.Melee),"Start four equipment trials");
            Until(g,()=>g.Find(4).work==Work.Drilling);
            Check(g.CancelCourse(4) && g.pieces.Count==0,"No free gear before graduation or after cancellation");
            Until(g,()=>g.people.Count(p=>p.Military)==3);
            Check(g.pieces.Count==6 && g.pieces.All(q=>q.tier==0 && !q.Stored) &&
                g.Item(g.Find(1).weapon).kind==Kit.Sword && g.Item(g.Find(2).weapon).kind==Kit.Bow &&
                g.Item(g.Find(3).weapon).kind==Kit.Staff && g.people.TrueForAll(p=>p.helmet==0),
                "Each graduate has one suitable weapon and one suit of armor");
            string disk=g.DiskSnapshot();
            var loaded=Settlement.Restore(world,disk);
            Check(loaded.Snapshot()==g.Snapshot(),"Exact serials and wearers on reload");
            foreach(var p in loaded.people)loaded.Outfit(p);
            Check(loaded.Snapshot()==g.Snapshot(),"Kit issue is idempotent");
            Check(g.BeginCourse(1,Job.Archer),"Test conversion to ranged service");
            Until(g,()=>g.Find(1).Role==Job.Archer);
            int blade=g.pieces.Single(q=>q.kind==Kit.Sword).id;
            Check(g.Item(blade).Stored && g.pieces.Count==7 && g.BeginCourse(1,Job.Melee),
                "The old sword returns to stores when its wearer changes class");
            Until(g,()=>g.Find(1).Role==Job.Melee);
            Check(g.Find(1).weapon==blade && g.pieces.Count==7,"Re-use returned equipment on later graduation");
            g.Validate();
            loaded.equipmentSchema=0;
            loaded.pieces.Clear();
            foreach(var p in loaded.people)p.weapon=p.armor=0;
            var migrated=Settlement.Restore(world,loaded.DiskSnapshot().Replace("\"version\":10,","\"version\":8,"));
            Check(migrated.pieces.Count==6 && migrated.people.All(p=>!p.Military ||
                migrated.Item(p.weapon).wearer==p.Id && migrated.Item(p.armor).wearer==p.Id) &&
                Write(migrated.Find(1).bio)==Write(loaded.Find(1).bio),
                "Older graduates migrate once without changing inheritance or history");
            void Reject(Action<Settlement> breakLink)
            {
                var s=Settlement.Restore(world,disk);
                breakLink(s);
                bool rejected=false;
                try{Settlement.Restore(world,s.DiskSnapshot());}catch(InvalidDataException){rejected=true;}
                Check(rejected,"Reject invalid equipment ownership or missing records");
            }
            Reject(s=>s.Find(1).weapon=s.Find(2).weapon);
            Reject(s=>s.Item(1).wearer=5);
            Reject(s=>s.Item(1).tier=1);
            Reject(s=>s.equipmentSchema=0);
        }
    }
}
