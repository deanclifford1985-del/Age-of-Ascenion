using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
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
            var migrated=Settlement.Restore(world,loaded.DiskSnapshot().Replace("\"version\":9,","\"version\":8,"));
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
