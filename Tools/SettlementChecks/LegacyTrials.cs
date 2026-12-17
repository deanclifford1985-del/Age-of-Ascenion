using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Ascension;
using Ascension.Settlers;

static class LegacyTrials
{
    // Read actual V2 files with their original binary map, checksum and roles.
    // Compare the ledger to the old envelope before ticking the new simulation.
    public static void Verify(string dir)
    {
        foreach(string side in new[]{"West","East"})
        {
            string raw=File.ReadAllText(Path.Combine(dir,side+".json"));
            using var doc=JsonDocument.Parse(raw);
            var root=doc.RootElement;
            var old=root.GetProperty("state");
            int Previous(string key)=>old.GetProperty(key).GetInt32();
            var options=new JsonSerializerOptions {IncludeFields=true};
            var map=JsonSerializer.Deserialize<Basin>(File.ReadAllText("Assets/AscensionWorld/Resources/AOAMap12.json"),options);
            map.Prepare();
            var s=Settlement.Restore(map,raw);
            int prior=Previous("refugees");
            int founders=old.GetProperty("people").GetArrayLength();
            if(root.GetProperty("version").GetInt32()!=2 || prior<3 || s.nation!=Nation.Crown ||
                s.Population!=founders+prior || s.people.Count!=s.Population || s.refugees!=0 || s.Welcomed!=prior ||
                !s.originalTerrain || s.welcomeSpent!=0 || s.wood!=Previous("wood") || s.food!=Previous("food") ||
                s.gold!=Previous("gold") || s.openingSupply!=0 || s.people.Skip(founders).Any(p=>p.bio.xp!=0 || p.Role!=Job.Idle))
                throw new Exception("Duplicate intake, gain or charge in "+side);
            var p=s.Find(1);
            int paid=p.lastPaid, wood=s.wood, amount=p.load, xp=p.bio.xp;
            var entry=old.GetProperty("people")[0];
            if(amount==0 || amount!=entry.GetProperty("load").GetInt32() ||
                xp!=entry.GetProperty("bio").GetProperty("xp").GetInt32())throw new Exception("Cargo mismatch");
            var bytes=Convert.FromBase64String(root.GetProperty("map").GetString());
            int trees=0;
            for(int offset=map.n*map.n;offset<bytes.Length;offset+=8)
            {
                int cell=BitConverter.ToUInt16(bytes,offset);
                var node=s.Node(cell);
                if(node==null || node.remaining!=bytes[offset+6] ||
                    ((bytes[offset+7]&1)==1)!=(node.type==SiteType.Berries))
                    throw new Exception("Changed resource at "+cell);
                if(node.type==SiteType.Tree && node.remaining==0)
                {
                    if(!s.Felled(cell))throw new Exception("Tree respawn");
                    trees++;
                }
            }
            var again=Settlement.Restore(map,s.DiskSnapshot());
            if(s.Snapshot()!=again.Snapshot())throw new Exception("Migration repeated");
            again.Issue(1,CivilianOrder.AssignRole,Job.Idle);
            p=again.Find(1);
            for(int i=0;i<1000 && p.load>0;i++)again.Tick();
            if(p.lastPaid!=paid+1 || p.bio.xp!=xp+amount*2 || again.wood!=wood+amount || again.Deposit(p))
                throw new Exception("Delivery failed after import");
            again.Validate();
            Console.WriteLine($"MEASURE V2 {side}, saved tick {Previous("ticks")}, workers {founders} to {s.people.Count}, population {s.Population} unchanged, food {s.food} unchanged, {trees} stumps retained, {amount} wood paid once, XP {xp} to {p.bio.xp}");
        }
        Console.WriteLine("PASS  Both original compact saves upgraded and reloaded");
    }
}
