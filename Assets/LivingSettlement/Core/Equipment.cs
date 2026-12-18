using System;
using System.Collections.Generic;
using System.IO;

namespace Ascension.Settlers
{
    public enum Kit { Sword, Bow, Armor, Helmet, Staff }
    public enum GearSlot { Weapon, Body, Head }

    // Item IDs are stable one-based ledger positions. An empty slot is zero.
    // Keep lost pieces for reconciliation and eventual battlefield recovery.
    [Serializable]
    public sealed class Piece
    {
        public int id,tier,wearer,lostWith,madeAt,order;
        public Kit kind;
        public GearSlot Slot=>Settlement.SlotFor(kind);
        public bool Stored=>wearer==0 && lostWith==0;
        public bool Fits(Person p)=>p!=null && p.Military && !p.bio.dead &&
            (Slot!=GearSlot.Weapon || kind==Settlement.WeaponFor(p.Role));
    }

    public sealed partial class Person
    {
        public int weapon,armor,helmet;
        public int Worn(GearSlot slot)=>slot==GearSlot.Weapon?weapon:slot==GearSlot.Body?armor:helmet;
        internal void Wear(GearSlot slot,int id)
        {
            if(slot==GearSlot.Weapon)weapon=id;
            else if(slot==GearSlot.Body)armor=id;
            else helmet=id;
        }
    }

    public sealed partial class Settlement
    {
        public int equipmentSchema;
        public List<Piece> pieces=new List<Piece>();
        public Piece Item(int id)=>(uint)(id-1)<pieces.Count?pieces[id-1]:null;
        public static Kit WeaponFor(Job role)=>role==Job.Archer?Kit.Bow:role==Job.Caster?Kit.Staff:Kit.Sword;

        Piece AddPiece(Kit kind,int tier,int order)
        {
            var item=new Piece{id=pieces.Count+1,kind=kind,tier=tier,madeAt=ticks,order=order};
            pieces.Add(item);
            return item;
        }

        // This is the only ownership transfer. It cannot take a piece from
        // another person or replace a better compatible item accidentally.
        bool Equip(Person p,Piece next)
        {
            if(next==null || !next.Stored || !next.Fits(p))return false;
            var prior=Item(p.Worn(next.Slot));
            if(prior!=null)
            {
                if(prior.wearer!=p.Id || prior.kind==next.kind && prior.tier>=next.tier)return false;
                prior.wearer=0;
            }
            p.Wear(next.Slot,next.id);
            next.wearer=p.Id;
            return true;
        }

        internal void Outfit(Person p)
        {
            if(!p.Military || p.bio.dead)return;
            void Basic(Kit kind,int current)
            {
                if(Item(current)?.kind==kind)return;
                var spare=pieces.Find(q=>q.kind==kind && q.tier==0 && q.Stored);
                if(!Equip(p,spare??AddPiece(kind,0,0)))
                    throw new InvalidOperationException("Invalid service equipment");
            }
            Basic(WeaponFor(p.Role),p.weapon);
            Basic(Kit.Armor,p.armor);
            IssueAvailable();
        }

        internal void LoseKit(Person p)
        {
            if(!p.bio.dead)return;
            void Lost(GearSlot slot)
            {
                var item=Item(p.Worn(slot));
                if(item==null)return;
                item.lostWith=p.Id;
                item.wearer=0;
                p.Wear(slot,0);
            }
            Lost(GearSlot.Weapon);
            Lost(GearSlot.Body);
            Lost(GearSlot.Head);
        }

        void RestoreEquipment()
        {
            if(equipmentSchema==1)return;
            if(equipmentSchema!=0 || pieces?.Count>0 ||
                people.Exists(p=>p.weapon!=0 || p.armor!=0 || p.helmet!=0))
                throw new InvalidDataException("Repeated equipment migration");
            pieces=new List<Piece>();
            NewWorkshops();
            foreach(var p in people)Outfit(p);
            equipmentSchema=1;
        }

        void CheckEquipment()
        {
            Require(equipmentSchema==1 && pieces!=null,"equipment ledger");
            Require((uint)policy<=(uint)IssuePolicy.Army && (policy==IssuePolicy.Army?
                preferredArmy>=1 && preferredArmy<=9:preferredArmy==0),"distribution policy");
            int serial=0;
            var receipts=new HashSet<int>();
            var losses=new HashSet<(int,GearSlot)>();
            foreach(var item in pieces)
            {
                Require(item!=null && item.id==++serial && (uint)item.kind<=(uint)Kit.Staff &&
                    (uint)item.tier<=4 && item.madeAt>=0 && item.madeAt<=ticks &&
                    (item.tier==0?item.order==0 && item.kind!=Kit.Helmet:
                    item.order>0 && item.kind!=Kit.Staff && receipts.Add(item.order)),"item receipt");
                if(item.lostWith!=0)
                    Require(item.wearer==0 && Find(item.lostWith) is {Military:true} fallen &&
                        fallen.bio.dead && losses.Add((fallen.Id,item.Slot)),"lost equipment");
                if(item.wearer==0)continue;
                var owner=Find(item.wearer);
                Require(item.Fits(owner) && owner.Worn(item.Slot)==item.id,"equipment owner");
            }
            foreach(var p in people)
            {
                if(!p.Military || p.bio.dead)
                {
                    Require(p.weapon==0 && p.armor==0 && p.helmet==0,"inactive equipment");
                    continue;
                }
                bool Valid(int id,GearSlot slot)=>Item(id) is Piece q && q.wearer==p.Id && q.Slot==slot;
                Require(Valid(p.weapon,GearSlot.Weapon) && Valid(p.armor,GearSlot.Body) &&
                    (p.helmet==0 || Valid(p.helmet,GearSlot.Head)),"service kit");
            }
        }
    }
}
