using System.Collections.Generic;
using Ascension.Settlers;
using Ascension.Workshop;

namespace Ascension
{
    public partial class Survey
    {
        CrownYard homeYard;
        int shownTier;
        SettlementWagon caravan;
        readonly Dictionary<int,CrownYard> yards=new();

        void ClearYards()
        {
            caravan?.Release();
            caravan=null;
            homeYard?.Release();
            homeYard=null;
            foreach(var yard in yards.Values)yard.Release();
            yards.Clear();
        }

        void RenderBuildings()
        {
            float zoom=cam.orthographicSize;
            if(Village.wagon)
            {
                caravan??=new SettlementWagon(transform,w.Pos(Village.Home));
                caravan.Update(Village.deploymentTicks,living.PresentationClock,zoom);
                return;
            }
            if(caravan!=null){caravan.Release(); caravan=null;}
            int tier=Village.HomeTier;
            if(homeYard==null || tier!=shownTier)
            {
                homeYard?.Release();
                homeYard=new CrownYard(transform,w.Pos(Village.Home),tier==1,Facility.Keep,Village.nation);
                shownTier=tier;
            }
            homeYard.Update(1,1,zoom);
            foreach(int id in Village.projects)
            {
                var t=Village.jobs[id];
                if(t.facility==Facility.Keep)continue;
                if(t.cancelled || t.clearing)
                {
                    if(yards.Remove(id,out var retired))retired.Release();
                    continue;
                }
                if(!yards.TryGetValue(id,out var yard))
                    yards.Add(id,yard=new CrownYard(transform,w.Pos(t.cell),false,t.facility,Village.nation));
                var field=Village.Field(t);
                int stage=field==null || field.ripeTick==0?0:field.ripeTick>Village.ticks?1:2;
                yard.Update(t.complete?Settlement.BuildUnits:t.progress,Settlement.BuildUnits,zoom,stage);
            }
        }
    }
}
