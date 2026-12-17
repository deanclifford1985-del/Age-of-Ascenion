using System;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void Rations()
        {
            Migration();
            CompareResidents();
            // Deliberately artificial conversion and capacities, never a game default.
            var game=Settlement.Start(Crownmere(),settings:new PlaytestSettings{openingFood=0,foodPerMinute=0});
            string before=game.Snapshot();
            var low=game.Forecast(16,10,8);
            var half=game.Forecast(7,10,8);
            var rest=game.Forecast(9,10,8,half.Remainder);
            Check(low.Demand==8 && low.Unmet==8 && !low.CanRecruit &&
                half.Demand+rest.Demand==low.Demand && rest.Remainder==low.Remainder,
                "Five mouths accrue integer demand independently of frame grouping");
            Check(game.Forecast(0,10,8,7).Remainder==7 && game.Snapshot()==before,
                "Pause and forecast leave stock, clock, people and the save unchanged");
            Assign(game,3,Job.Harvester);
            Until(game,()=>game.Find(3).load>0);
            Check(game.Forecast(10,10,10).Available==0,"A full basket cannot fund growth in transit");
            Until(game,()=>game.food>=8);
            int escrow=game.food-8;
            var yes=game.Forecast(10,10,6,0,escrow,0,2);
            Check(yes.CanRecruit && !game.Forecast(10,10,5,0,escrow).CanRecruit &&
                !game.Forecast(10,10,6,0,escrow+1,0,2).CanRecruit &&
                !game.Forecast(10,10,6,0,escrow,1).CanRecruit,
                "Coverage, arrival reservations, food escrow and capacity bound outside recruitment");
            game.refugees=3;
            var all=game.Forecast(10,10,9,0,escrow);
            Check(game.TryAdmit(9,"Mae",true,out int resident) && resident==6,
                "Household enrollment creates one idle person with the next reserved ID");
            var enrolled=game.Forecast(10,10,9,0,escrow);
            game.Find(6).bio.dead=true;
            Check(all.Residents==8 && all.Demand==enrolled.Demand && !all.CanRecruit &&
                game.Forecast(10,10,9,0,escrow).Demand==7,
                "Welcomed households count once through enrollment and the death of one resident");
            bool rejected=false;
            try { game.Forecast(10,10,6,10); } catch(ArgumentOutOfRangeException){rejected=true;}
            Check(rejected,"A malformed person-tick remainder cannot create demand");
        }
    }
}
