using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ascension.Settlers
{
    public sealed partial class LivingSettlement
    {
        public Crossing Battle {get;private set;}
        internal bool FieldPause {get;set;}
        internal string FieldSlot=>testSlot==null?
            Path.Combine(Application.persistentDataPath,"Crownmere-Crossing","Battle.sav"):
            Path.Combine(Path.GetDirectoryName(testSlot),"Battle.sav");

        Settlement town;
        double townFraction;
        int townRate;
        int[] townSelection;
        internal string UnderlyingSnapshot()=>(town??Game).Snapshot();

        internal void EnterField(Nation faction)
        {
            var exercise=Crossing.Begin(Game.Map,faction,Game.rules.combat);
            ShowField(exercise);
        }

        void ShowField(Crossing field)
        {
            if(Battle==null)
            {
                town=Game;
                townFraction=pendingTicks;
                townRate=requestedRate;
                townSelection=selection.ToArray();
            }
            Battle=field;
            FieldPause=false;
            Adopt(field.Own.Roster);
            SelectSet(field.Own.units.ConvertAll(f=>f.id));
            SetRate(0);
            Notice(field.Finished?field.ending:"O gives orders. A + click advances in formation. P starts the battle.");
        }

        internal void BackToTown()
        {
            if(town==null)return;
            Battle=null;
            FieldPause=false;
            Adopt(town);
            pendingTicks=townFraction;
            requestedRate=townRate;
            SelectSet(townSelection??Array.Empty<int>());
            town=null;
            Notice("Settlement resumed. Your last battle save is separate.");
        }

#if UNITY_EDITOR
        internal void ResumeField(Basin map,string state)
        {
            town=Game;
            town.RoleChanged-=Forward;
            Battle=Crossing.Restore(map,state);
            Game=Battle.Own.Roster;
            Game.RoleChanged+=Forward;
        }
#endif
        internal bool LoadField()
        {
            if(!File.Exists(FieldSlot)){Notice("No saved battle yet.");return false;}
            try
            {
                var field=Crossing.Restore(Game.Map,File.ReadAllText(FieldSlot));
                ShowField(field);
                Notice("Battle restored. P to resume.");
                return true;
            }
            catch(Exception ex){Notice("Battle load failed. "+ex.Message);return false;}
        }
    }
}
