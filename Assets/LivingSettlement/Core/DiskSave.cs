using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace Ascension.Settlers
{
    // Leave a Phase 11 player's slot and its backup intact even after
    // several saves in this build. Only writes in the current branch use
    // the compact format. A corrupt current slot must surface an error.
    internal readonly struct CampaignSlot
    {
        internal readonly string current, previous, compact, expanded, unified, commitments, service, campfire, settlers, industry;
        internal string ReadPath => File.Exists(current)?current:File.Exists(industry)?industry:File.Exists(settlers)?settlers:File.Exists(campfire)?campfire:File.Exists(service)?service:File.Exists(commitments)?commitments:File.Exists(unified)?unified:File.Exists(expanded)?expanded:File.Exists(compact)?compact:File.Exists(previous)?previous:current;
        internal CampaignSlot(string root,bool wagon,bool training,bool? reviewEast=null)
        {
            string name=reviewEast.HasValue ? (reviewEast.Value?"Crownmere-Review-East.json":"Crownmere-Review-West.json") :
                training ? wagon ? "Crownmere-Wagon-Training.json" : "Crownmere-Training.json" :
                wagon ? "Crownmere-Wagon.json" : "Crownmere-M1B.json";
            previous=Path.Combine(root,name);
            compact=Path.Combine(root,"Crownmere-v2",name);
            expanded=Path.Combine(root,"Crownmere-v3",name);
            unified=Path.Combine(root,"Crownmere-v4",name);
            commitments=Path.Combine(root,"Crownmere-v5",name);
            service=Path.Combine(root,"Crownmere-v6",name);
            campfire=Path.Combine(root,"Crownmere-v7",name);
            settlers=Path.Combine(root,"Crownmere-v8",name);
            industry=Path.Combine(root,"Crownmere-v9",name);
            current=Path.Combine(root,"Crownmere-v10",name);
        }
    }

    public sealed partial class Settlement
    {
        // Keep every earlier slot intact, including the Phase 15 Campfire.
        // Preserve version 1 simulation IDs and the original order of discovery.
        internal const int DiskVersion = 10;
        const int RecordBytes = 8;

        [Serializable]
        sealed class DiskSave
        {
            public int version;
            public Settlement state;
            public string map, checksum;
        }

        // Keep blueprints and exceptional resource records in full. The ordinary
        // tree/berry record needs just three unsigned shorts and two bytes.
        static bool PlainNode(Ticket t) =>
            (t.type == SiteType.Tree || t.type == SiteType.Berries) &&
            (uint)t.cell <= ushort.MaxValue && (uint)(t.access+1) <= ushort.MaxValue &&
            (uint)t.owner <= ushort.MaxValue && (uint)t.remaining <= byte.MaxValue &&
            t.complete == (t.remaining == 0) && t.paid == 0 && t.progress == 0 &&
            !t.cancelled && (t.contributions == null || t.contributions.Count == 0);

        static string Checksum(byte[] bytes, int length)
        {
            using var hash = SHA256.Create();
            return Convert.ToBase64String(hash.ComputeHash(bytes,0,length));
        }

        // Copy only the two fields that change for serialization. No component
        // of the running settlement is cleared or temporarily swapped out.
        internal string DiskSnapshot()
        {
            var state = (Settlement)MemberwiseClone();
            state.jobs = new List<Ticket>(projects.Count);
            state.fog = Array.Empty<byte>();
            using var block = new MemoryStream(fog.Length + jobs.Count*RecordBytes);
            using var writer = new BinaryWriter(block);
            writer.Write(fog);
            foreach (var t in jobs)
            {
                if (!PlainNode(t)) { state.jobs.Add(t); continue; }
                writer.Write((ushort)t.cell);
                writer.Write((ushort)(t.access+1));
                writer.Write((ushort)t.owner);
                writer.Write((byte)t.remaining);
                int flags = t.type == SiteType.Berries ? 1 : 0;
                if (t.contributions != null) flags |= 2;
                writer.Write((byte)(flags|((int)t.lastAccess<<2)));
            }
            writer.Flush();
            int length = (int)block.Length;
            byte[] bytes = block.GetBuffer();
            return WriteJson(new DiskSave
            {
                version = DiskVersion, state = state, map = Convert.ToBase64String(bytes,0,length),
                checksum = Checksum(bytes,length)
            });
        }

        static Settlement Expand(Basin world, DiskSave file)
        {
            var s = file.state;
            int cells = world.cost.Length;
            InvalidDataException Corrupt() => new InvalidDataException("Damaged settlement map or job list");
            if (file.version<2 || file.version>DiskVersion || s == null || s.version != Version || s.seed != world.seed ||
                s.jobs == null || s.fog == null || s.fog.Length != 0 || string.IsNullOrEmpty(file.map) ||
                file.map.Length > 4*((cells*(1+RecordBytes)+2)/3)) throw Corrupt();

            if(file.version>=6 && (s.serviceSchema!=1 || s.careerSchema!=1))throw Corrupt();
            if(file.version>=10 && s.rules?.combat==null)throw Corrupt();
            if(file.version<10 && s.rules!=null)s.rules.combat=new CombatTuning();
            if(file.version>=9 && s.equipmentSchema!=1)throw Corrupt();
            if(file.version>=8 && s.commandSchema!=1)throw Corrupt();
            if(file.version>=7 && s.growthSchema!=2 || file.version==6 && s.growthSchema!=1)throw Corrupt();
            byte[] bytes;
            try { bytes = Convert.FromBase64String(file.map); }
            catch (FormatException) { throw Corrupt(); }
            if (bytes.Length < cells || (bytes.Length-cells)%RecordBytes != 0 ||
                file.checksum != Checksum(bytes,bytes.Length)) throw Corrupt();

            using var reader = new BinaryReader(new MemoryStream(bytes,false));
            s.fog = reader.ReadBytes(cells);
            var detailed = s.jobs;
            int records = (bytes.Length-cells)/RecordBytes;
            int count = detailed.Count + records;
            s.jobs = new List<Ticket>(count);
            int next = 0;
            for (int i=0; i<count; i++)
            {
                if (next < detailed.Count && detailed[next]?.id == i)
                {
                    s.jobs.Add(detailed[next++]);
                    continue;
                }
                if (records-- <= 0) throw Corrupt();
                int cell = reader.ReadUInt16();
                int access = reader.ReadUInt16()-1;
                int owner = reader.ReadUInt16();
                int remaining = reader.ReadByte();
                int flags = reader.ReadByte();
                if (cell >= cells || access >= cells || flags > (file.version==2?3:15)) throw Corrupt();
                s.jobs.Add(new Ticket
                {
                    id=i, cell=cell, access=access, owner=owner, remaining=remaining,
                    lastAccess=(AccessReport)(flags>>2), type=(flags&1)==0 ? SiteType.Tree : SiteType.Berries, complete=remaining==0,
                    contributions=(flags&2)==0 ? null : new List<Labour>()
                });
            }
            if (next != detailed.Count || records != 0) throw Corrupt();
            return s;
        }
    }
}
