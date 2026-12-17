using System.Collections.Generic;
using Ascension.Settlers;
using Ascension.Workshop;

namespace Ascension
{
    public partial class Survey
    {
        CrownYard homeYard;
        readonly Dictionary<int,CrownYard> yards=new();

        void ClearYards()
        {
            homeYard?.Release();
            homeYard=null;
            foreach(var yard in yards.Values)yard.Release();
            yards.Clear();
        }

        void RenderBuildings()
        {
            float zoom=cam.orthographicSize;
            homeYard??=new CrownYard(transform,w.Pos(Village.Home),true);
            homeYard.Update(1,1,zoom);
            foreach(int id in Village.projects)
            {
                var t=Village.jobs[id];
                if(t.cancelled)
                {
                    if(yards.Remove(id,out var retired))retired.Release();
                    continue;
                }
                if(!yards.TryGetValue(id,out var yard))
                    yards.Add(id,yard=new CrownYard(transform,w.Pos(t.cell),false));
                yard.Update(t.complete?Settlement.BuildUnits:t.progress,Settlement.BuildUnits,zoom);
            }
        }
    }
}
