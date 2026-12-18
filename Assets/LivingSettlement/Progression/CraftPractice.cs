using System;
using System.IO;
using static System.Math;

namespace Ascension.Settlers
{
    public enum Craft { Blacksmithing, Fletching, Armorsmithing }

    public sealed partial class Career
    {
        // A workshop credits the underlying profession exactly once. Technique
        // measures its subset of completed work, independent of character XP.
        public int[] craftMs=new int[3];
        public int CraftSkill(Craft kind)=>Evaluate(TimeMarks,SkillMarks,craftMs[(int)kind]);

        internal void CompleteCraft(Craft kind,int xpCredit,int ms,Council council)
        {
            if(InService || dead || ms<=0)return;
            int n=(int)kind;
            craftMs[n]=Min(Mastery,craftMs[n]+Min(Mastery,ms));
            Contribute(Job.Artisan,xpCredit,council,ms);
        }

        internal bool CraftRecord()
        {
            if(craftMs?.Length!=3)return false;
            int total=0;
            foreach(int ms in craftMs)
            {
                if((uint)ms>Mastery)return false;
                total+=ms;
            }
            return PracticeMs(Job.Artisan)==Min(Mastery,total);
        }

        internal void ExtendTrades()
        {
            // Only the old width can be extended. Do not repair a modern
            // truncation or re-run any previous career conversion.
            void Extend(ref int[] a)
            {
                if(a==null || a.Length<TradeCount-1 || a.Length>TradeCount)
                    throw new InvalidDataException("Unknown historical trade table");
                if(a.Length==TradeCount-1)Array.Resize(ref a,TradeCount);
            }
            Extend(ref training);
            Extend(ref practiceUnits);
            Extend(ref priorSkill);
            craftMs=new int[3];
        }
    }

    public sealed partial class Settlement
    {
        public int CraftRate(Person p,Craft skill)
        {
            int practice=p.bio.CraftSkill(skill);
            int baseScore=JobSkill(p,Job.Artisan);
            return 1000+Rates.laborPerThousand*baseScore+rules.forge.craftPerThousand*practice;
        }

        public static Craft Specialty(Facility f)=>f switch
        {
            Facility.Blacksmith=>Craft.Blacksmithing,
            Facility.Fletcher=>Craft.Fletching,
            Facility.Armorsmith=>Craft.Armorsmithing,
            _=>throw new ArgumentOutOfRangeException(nameof(f))
        };
    }
}
