using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Ascension.Settlers
{
    public sealed partial class Crossing
    {
        const string Header="Crownmere Crossing 1 ";
        static string Receipt(string data)
        {
            using var hash=SHA256.Create();
            return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(data)));
        }
        public string Snapshot()
        {
            CheckBattle();
            string data=Settlement.WriteJson(this);
            return Header+Receipt(data)+"\n"+data;
        }
        public void Save(string path)=>Settlement.StoreFile(path,Snapshot());

        public static Crossing Restore(Basin world,string snapshot)
        {
            int split=snapshot?.IndexOf('\n')??-1;
            if(split!=Header.Length+44)throw new InvalidDataException("Choose a Crownmere Crossing battle");
            string data=snapshot.Substring(split+1);
            if(snapshot.Substring(0,split)!=Header+Receipt(data))throw new InvalidDataException("Incomplete field record");
            var b=Settlement.ReadJson<Crossing>(data);
            if(b?.crown?.units?.Count!=Size || b.grove?.units?.Count!=Size || b.tuning==null)
                throw new InvalidDataException("Incomplete muster");
            b.tuning=b.tuning.CheckedCopy();
            b.BindField(world,false);
            b.CheckBattle();
            return b;
        }

        static void Require(bool ok,string item)
        {
            if(!ok)throw new InvalidDataException("Inconsistent battle "+item);
        }
        partial void CheckLeadership();

        internal void CheckBattle()
        {
            Require(ticks>=0 && (uint)player<=1 && (uint)victor<=3 && crown.nation==Nation.Crown &&
                grove.nation==Nation.Grove && (long)crown.control+grove.control<=ticks,"clock");
            Populate();
            var casualties=new HashSet<int>();
            int caused=0,received=0,kills=0;
            CheckCompany(crown);
            CheckCompany(grove);
            Require(caused==received && kills==casualties.Count,"damage and casualties");
            foreach(int id in casualties)Require(!AtKey(id).Alive,"fall");
            int result=crown.Survivors==0 && grove.Survivors==0?3:
                crown.control==WinTicks || grove.Survivors==0?1:
                grove.control==WinTicks || crown.Survivors==0?2:0;
            Require(result==victor,"result");
            var active=new HashSet<(int,int)>();
            foreach(var s in flying)
            {
                var archer=AtKey(s.source);
                Require(archer!=null && AtKey(s.victim)?.Army==Rival(archer.Army) &&
                    s.number>=1 && s.number<=archer.strikes && active.Add((s.source,s.number)) &&
                    !archer.Person.bio.deeds.Contains("Strike/ford-"+s.number) &&
                    CanStand(s.from) && CanStand(s.to) && archer.stats.missile>0 &&
                    s.fire<=ticks && s.fire>0 && s.land>ticks && s.land-s.fire<=140 &&
                    s.roll==Roll(s.source,s.number,map.seed),"projectile");
            }
            CheckLeadership();

            void CheckCompany(FieldCompany side)
            {
                Require(side.units.Count==Size && side.people.Count==Size && (uint)side.control<=WinTicks &&
                    side.groups.Count<=9 && side.groups.Select(g=>g.number).Distinct().Count()==side.groups.Count,"company");
                side.Roster.CheckFieldKit();
                foreach(var g in side.groups)Require(g.number>=1 && g.number<=9 &&
                    g.members.Count>0 && g.members.Distinct().Count()==g.members.Count &&
                    g.members.All(id=>side.Find(id)?.Alive==true),"group");
                for(int i=0;i<Size;i++)
                {
                    var f=side.units[i];
                    var p=side.people[i];
                    var b=p.bio;
                    Require(f.id==i+1 && f.id==p.Id && b.nation==side.nation && p.Military &&
                        p.standardBearer==(i==11) && p.treewalker==(side==grove && i==10) &&
                        side.Roster.ValidService(p) && b.ValidEffort() && b.ValidPractice() &&
                        b.history.Last()==b.job && b.deeds.Distinct().Count()==b.deeds.Count &&
                        b.dead!=f.Alive && b.stars>=0 && b.stars<=4 &&
                        (!b.commanding || b.stars>0 && f.Alive) && f.hp>=0 && f.received>=0 &&
                        f.hp+f.received==f.stats.health && (uint)f.nerve<=f.stats.morale,"service");
                    Require(f.damage>=0 && f.strikes>=f.hits && f.hits==b.Count(Deed.Strike) &&
                        f.kills==b.Count(Deed.Kill) && f.hits>=f.kills &&
                        f.FieldXP==f.damage+35*f.kills+20*b.Count(Deed.Interrupt)+
                            (b.deeds.Contains("Hold/crossing")?100:0)+(b.deeds.Contains("Objective/crossing")?80:0),
                        "experience");
                    foreach(string d in b.deeds)
                    {
                        const string prefix="Kill/foe-";
                        if(d.StartsWith(prefix,StringComparison.Ordinal))
                            Require(int.TryParse(d.Substring(prefix.Length),out int key) &&
                                AtKey(key)?.Army==Rival(side) && casualties.Add(key),"duplicate kill");
                    }
                    caused+=f.damage;
                    received+=f.received;
                    kills+=f.kills;
                    Require(CanStand(f.Cell) && (f.Alive?f.fellAt==-1:f.fellAt>0 && f.fellAt<=ticks) &&
                        (f.next==-1?f.travel==0:CanStand(f.next) && Distance2(f.Cell,f.next)==1 &&
                            f.travel>=0 && f.travel<side.Roster.MoveCost(f.next)*100) &&
                        (f.enemy==0 || AtKey(f.enemy)?.Army==Rival(side)) &&
                        (f.release==0 || f.release>ticks && f.enemy>0) && f.orders.Count<=Settlement.QueueLimit,"position");
                    int last=f.next>=0?f.next:f.Cell;
                    foreach(int cell in f.path)
                    {
                        Require(CanStand(cell) && Distance2(cell,last)==1,"route");
                        last=cell;
                    }
                    foreach(var o in f.orders)
                        Require(CanStand(o.cell) && (uint)o.action<=(uint)FieldAction.FallBack &&
                            (o.action==FieldAction.Attack?AtKey(o.target)?.Army==Rival(side):o.target==0),"order");
                }
            }
        }
    }
}
