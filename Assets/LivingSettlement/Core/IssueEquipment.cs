using System;
using static System.Math;

namespace Ascension.Settlers
{
    public enum IssuePolicy { Balanced, Elite, Strongest, Frontline, Army }

    public struct EquipmentCount
    {
        public int eligible,equipped,stored,missing,lost,perMinute,orders,total;
        public int Seconds=>missing<=stored?0:perMinute==0?-1:
            ((missing-stored)*60+perMinute-1)/perMinute;
    }

    public sealed partial class Settlement
    {
        public IssuePolicy policy;
        public int preferredArmy;
        public bool manualIssue;
        public static string PolicyName(IssuePolicy value)=>value switch
        {
            IssuePolicy.Elite=>"Elite first", IssuePolicy.Strongest=>"Strongest first",
            IssuePolicy.Frontline=>"Frontline first", IssuePolicy.Army=>"Army priority", _=>"Balanced"
        };

        public EquipmentCount SupplyReport(Kit kind,int tier)
        {
            var a=new EquipmentCount();
            foreach(var p in people)
            {
                if(!Eligible(p,kind))continue;
                a.eligible++;
                if(EquippedTier(p,kind)<tier)a.missing++;
            }
            foreach(var q in pieces)
            {
                if(q.kind!=kind || q.tier!=tier)continue;
                a.total++;
                if(q.wearer!=0)a.equipped++;
                else if(q.Stored)a.stored++;
                else a.lost++;
                if(q.order>0 && ticks-q.madeAt<60*TicksPerSecond)a.perMinute++;
            }
            foreach(var q in commissions)
                if(q.Open && q.step==RecipeStep.Make && q.kind==kind && q.tier==tier)a.orders++;
            return a;
        }

        public bool SetPolicy(IssuePolicy mode,int army=0,bool manual=false)
        {
            if((uint)mode>(uint)IssuePolicy.Army || mode==IssuePolicy.Army && (army<1 || army>9))return false;
            policy=mode;
            preferredArmy=mode==IssuePolicy.Army?army:0;
            manualIssue=manual;
            IssueAvailable();
            return true;
        }

        public bool IssuePiece(int person,int serial)
        {
            if(!HasArmory || !manualIssue || Item(serial) is not Piece item || item.tier==0)return false;
            return Equip(Find(person),item);
        }

        public bool ReturnPiece(int person,GearSlot slot)
        {
            var p=Find(person);
            if(!HasArmory || !manualIssue || p==null || p.bio.dead || !p.Military || (uint)slot>2)return false;
            var old=Item(p.Worn(slot));
            if(old==null || old.tier==0 || old.wearer!=person)return false;
            old.wearer=0;
            p.Wear(slot,0);
            Outfit(p);
            return true;
        }

        bool MemberOf(Person p,int number)=>groups.Exists(g=>g.number==number && g.members.Contains(p.Id));

        // Use the lowest numbered control group for overlapping groups so
        // a soldier counts once. Ungrouped soldiers belong to the reserve.
        int Formation(Person p)
        {
            int id=10;
            foreach(var g in groups)
                if(g.number<id && g.members.Contains(p.Id))id=g.number;
            return id;
        }

        int Improvements(Person p)=>(Item(p.weapon)?.tier>0?1:0)+(Item(p.armor)?.tier>0?1:0)+(p.helmet>0?1:0);

        Person Recipient(Piece piece)
        {
            var kind=piece.kind;
            var eligible=new int[11];
            var issued=new int[11];
            if(policy==IssuePolicy.Balanced)
                foreach(var p in people)
                {
                    if(!piece.Fits(p))continue;
                    int squad=Formation(p);
                    eligible[squad]++;
                    if(EquippedTier(p,kind)>=piece.tier)issued[squad]++;
                }
            // An eligible frontliner is a melee class. Break ties by
            // progress toward the opposing bank, then the person's ID.
            int Priority(Person p)
            {
                switch(policy)
                {
                    case IssuePolicy.Elite:return p.bio.stars*1000000+Min(999999,p.bio.militaryXP);
                    case IssuePolicy.Strongest:return p.bio.strength;
                    case IssuePolicy.Frontline:
                        return (p.Role is Job.Melee or Job.Centaur?map.n:0)+(east?map.n-1-X(p.cell):X(p.cell));
                    case IssuePolicy.Army:return MemberOf(p,preferredArmy)?1:0;
                    default:
                        int squad=Formation(p);
                        return -10000*issued[squad]/eligible[squad]*10-Improvements(p);
                }
            }
            Person recipient=null;
            int priority=int.MinValue;
            foreach(var p in people)
            {
                if(!piece.Fits(p) || EquippedTier(p,kind)>=piece.tier)continue;
                int merit=Priority(p);
                if(merit>priority || merit==priority && p.Id<recipient.Id)
                {
                    recipient=p;
                    priority=merit;
                }
            }
            return recipient;
        }

        // Highest tier first. An upgrade frees its old item before the
        // lower tier is considered, including an item earlier in the ledger.
        partial void IssueAvailable()
        {
            if(manualIssue || !HasArmory)return;
            for(int tier=4;tier>=1;tier--)
            {
                var full=new bool[4];
                foreach(var piece in pieces)
                {
                    if(!piece.Stored || piece.tier!=tier || full[(int)piece.kind])continue;
                    var recipient=Recipient(piece);
                    if(recipient==null)full[(int)piece.kind]=true;
                    else if(!Equip(recipient,piece))throw new InvalidOperationException("Equipment issue failed");
                }
            }
        }
    }
}
