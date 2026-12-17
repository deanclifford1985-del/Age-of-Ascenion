using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Ascension;
using Ascension.Settlers;

static class LegacyTrials
{
    static void VerifyExpanded(Settlement s,JsonElement old,string side)
    {
        if(s.Population!=6 || s.people.Count!=6 || s.food!=old.GetProperty("food").GetInt32() ||
            s.wood!=old.GetProperty("wood").GetInt32() || s.gold!=old.GetProperty("gold").GetInt32() ||
            s.Built(Facility.Cottage)!=1 || s.Built(Facility.Farm)!=1)
            throw new Exception("V3 inventory or residents changed");
        int practice=0;
        foreach(var p in s.people)
        {
            var entry=old.GetProperty("people")[p.Id-1];
            int Prev(string key)=>entry.GetProperty(key).GetInt32();
            var record=entry.GetProperty("bio");
            var history=record.GetProperty("history").EnumerateArray().Select(a=>(Job)a.GetInt32()).ToList();
            if(Career.FoodMethod(history.Last()))history.Add(Job.Harvester);
            var credits=record.GetProperty("training").EnumerateArray().Select(a=>a.GetInt32()).ToArray();
            if(!p.bio.history.SequenceEqual(history) || p.bio.id!=record.GetProperty("id").GetInt32() ||
                p.ticket!=Prev("ticket") || p.load!=Prev("load") || p.lastPaid!=Prev("lastPaid") ||
                p.cursor!=Prev("cursor") || p.batch!=Prev("batch") || p.cell!=Prev("cell") ||
                p.fraction!=entry.GetProperty("fraction").GetSingle() ||
                !p.route.SequenceEqual(entry.GetProperty("route").EnumerateArray().Select(a=>a.GetInt32())) ||
                credits.Sum()!=p.bio.training.Sum() || p.bio.xp!=record.GetProperty("xp").GetInt32())
                throw new Exception("V3 identity, credit or route mismatch for "+p.Name);
            foreach(string key in new[]{"intelligence","dexterity","wisdom","agility","constitution","strength","leadership","potential"})
                if((int)typeof(Career).GetField(key).GetValue(p.bio)!=record.GetProperty(key).GetInt32())
                    throw new Exception("V3 modified "+key);
            for(int i=0;i<credits.Length;i++)
            {
                int kept=Career.FoodMethod((Job)i)?p.bio.MethodCredit((Job)i):p.bio.training[i];
                if(kept!=credits[i])throw new Exception("V3 ledger mismatch in "+(Job)i);
            }
            practice+=p.bio.FoodCredit;
        }
        var clone=Settlement.Restore(s.Map,s.DiskSnapshot());
        if(s.Snapshot()!=clone.Snapshot())throw new Exception("V3 repeated migration");
        var carrier=clone.Find(6);
        var forager=clone.Find(3);
        if(carrier.Role!=Job.Harvester || carrier.load<=0 || carrier.cargoTrade!=Job.Farmer ||
            forager.Role!=Job.Harvester || forager.ticket<0 || clone.jobs[forager.ticket].owner!=3)
            throw new Exception("V3 active farm and berry claims changed");
        int amount=carrier.load, trips=carrier.trips, xp=carrier.bio.xp;
        clone.Issue(6,CivilianOrder.AssignRole,Job.Idle);
        for(int i=0;i<1000 && carrier.load!=0;i++)clone.Tick();
        if(carrier.trips!=trips+1 || carrier.bio.xp!=xp+amount*2 || carrier.load!=0 || clone.Deposit(carrier))
            throw new Exception("V3 sealed payment changed");
        clone.Validate();
        Console.WriteLine($"MEASURE V3 {side}, tick {s.ticks}, {s.Population} residents, {practice} food XP retained, berry claim {forager.Id}, delivered grain {amount} once, carrier XP {xp} to {carrier.bio.xp}");
    }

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
            if(root.GetProperty("version").GetInt32()==3){VerifyExpanded(s,old,side);continue;}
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
