using System;
using System.Linq;
using System.IO;
using System.Text.Json;
using Ascension;
using Ascension.Settlers;

var map=JsonSerializer.Deserialize<Basin>(File.ReadAllText("Assets/AscensionWorld/Resources/AOAMap12.json"),
    new JsonSerializerOptions{IncludeFields=true});
map.Prepare();
Console.WriteLine("bank,mode,grouped_ticks,kind,x,z,first_seen_tick,first_offer_tick,guarded_at_end,resolved");
foreach(bool east in new[]{false,true})
foreach(bool sweep in new[]{false,true})
foreach(int batch in new[]{1,4})
{
    var s=Settlement.Start(map,east:east);
    s.Issue(5,CivilianOrder.AssignRole,Job.Scout);
    var seen=Enumerable.Repeat(-1,map.sites.Length).ToArray();
    var offered=Enumerable.Repeat(-1,map.sites.Length).ToArray();
    // Same fixed regions, with no changes to resources, fog, people or site positions.
    int[] areas={map.ID(149,62),map.ID(34,131),map.ID(7,105),map.ID(127,25)};
    int at=0;
    while(s.ticks<6000)
    {
        if(sweep && at<areas.Length && s.orders.Count==0)
            s.Mark(SurveyGoal.Sweep,areas[at++],5,16);
        for(int j=0;j<batch;j++)
        {
            s.Tick();
            foreach(int i in s.KnownSites)if(seen[i]<0)seen[i]=s.ticks;
            foreach(var c in s.choices)
            {
                if(offered[c.site]>=0)continue;
                offered[c.site]=s.ticks;
                int tile=map.Site(map.sites[c.site]);
                if(s.Taxicab(s.Find(5).cell,tile)>2)throw new Exception("Remote decision");
            }
        }
        foreach(var c in s.choices.ToArray())
        {
            int choice=c.kind=="Crypt"?0:1;
            if(!s.Resolve(c.site,choice)||s.Resolve(c.site,choice))throw new Exception("Decision credit");
        }
        if(s.ticks==1400 || s.ticks==3200)s=Settlement.Restore(map,s.DiskSnapshot());
    }
    s.Validate();
    for(int i=0;i<map.sites.Length;i++)
    {
        var p=map.sites[i];
        if(!Settlement.IsEncounter(p.k))continue;
        Console.WriteLine($"{(east?"East":"West")},{(sweep?"Sweep":"Free")},{batch},{p.k},{p.x},{p.z},{seen[i]},{offered[i]},{s.Guarded(i) && !s.discoveries.Contains(i)},{s.discoveries.Contains(i)}");
    }
}
