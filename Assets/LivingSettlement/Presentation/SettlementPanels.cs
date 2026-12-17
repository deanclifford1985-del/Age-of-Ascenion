using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        Ticket ActiveProject(int offset)
        {
            int count = Village.projects.Count;
            if (count == 0) return null;
            int step = offset < 0 ? -1 : 1;
            for (int n = 0; n < count; n++)
            {
                projectIndex = (projectIndex + (n == 0 ? offset : step) + count) % count;
                var t = Village.jobs[Village.projects[projectIndex]];
                if (!t.cancelled) return t;
            }
            return null;
        }

        // Read only the assignments the settlement already knows. Carried
        // stock follows its owner through role changes and blocked routes.
        (int wood,int food,int carriers) CargoTotals()
        {
            int logs=0,berries=0,carriers=0;
            foreach (var p in Village.people)
            {
                if (p.load <= 0) continue;
                carriers++;
                if (p.cargo == Goods.Wood) logs += p.load;
                if (p.cargo == Goods.Food) berries += p.load;
            }
            return (logs,berries,carriers);
        }

        string Compact(Person p)
        {
            if (IsBlocked(p)) return Village.WaitReason(p);
            if (p.work == Work.Hauling)
            {
                var receiver = Receiver(p);
                return receiver == null ? "Finding storage" : $"{p.load} {p.cargo} to " + (receiver.Camp ? "camp" : "shed");
            }
            if (p.work == Work.Exploring) return "Surveying " + Village.Direction(p.destination) + " edge";
            return Village.Action(p);
        }

        static bool IsBlocked(Person p) => !string.IsNullOrEmpty(p.blocked)
            && (p.Next >= 0 || p.work == Work.Waiting || p.work == Work.Unloading);

        // A predicted receiver can close before the worker finishes cutting.
        // A loaded worker may also still be finishing a step to a closed store.
        Store Receiver(Person p)
        {
            if (p.store < 0 || p.reconsider) return null;
            Goods goods = p.load > 0 ? p.cargo : p.Role == Job.Lumber ? Goods.Wood :
                p.Role == Job.Gatherer ? Goods.Food : Goods.None;
            if (goods != Goods.None)
                foreach (var store in Village.stores)
                    if (store.id == p.store && store.Accepts(goods)) return store;
            return null;
        }

        string WorkDetail(Person p)
        {
            if (p.load > 0)
            {
                var store = Receiver(p);
                if (store == null) return $"Batch {p.batch} held until storage is reachable";
                return $"{store.Name} {Village.Tile(store.cell)}   /   {p.carriedSteps} loaded " + (p.carriedSteps==1?"tile":"tiles");
            }
            if (p.Enrolled) return $"Course   {p.course}    /    {p.drillTicks*100/Settlement.CourseTicks}%";
            if (p.work == Work.Building) return $"Built {Village.jobs[p.ticket].progress*100/Settlement.BuildUnits}%";
            if (p.work == Work.Harvesting)
            {
                var store = Receiver(p);
                var forecast = store == null ? "Recheck storage" : "Plan for " + store.Name;
                return $"{p.workDone:F1} / {p.workNeeded:F1} s   /   {forecast}";
            }
            if (IsBlocked(p))
            {
                var reason=Village.WaitReason(p);
                if (p.Role == Job.Builder && reason == "Waiting for a blueprint")
                    return "Choose a site under Construction.";
                if (p.Role == Job.Builder && reason.StartsWith("Need "))
                    return "Only delivered wood can be reserved.";
                return "Will retry automatically.";
            }
            return !string.IsNullOrEmpty(p.reason) ? p.reason : $"Delivered   {p.lifetimeWood} wood    {p.lifetimeFood} food";
        }

        bool confirmRemoval;
        void ProjectUI()
        {
            float x=HudW-203,y=HudH-87;
            var job=ActiveProject(0);
            bool wagon=Village.wagon;
            string title=wagon?"Camp":living.Placing?"Cancel":"Build";
            int progress=job==null?0:Mathf.Clamp(job.progress*100/Settlement.BuildUnits,0,100);
            bool building=job!=null && !job.complete && !living.Placing;
            var r=R(x,y,189,73);
            hud.panels.Add(new Target("Build",r));
            bool over=hud.Hot("Build",r);
            hud.Skin(r,buildOpen?"Selected":over?"Hover":"Button");
            hud.Badge(R(x+11,y+8,57,57),wagon?"Camp":"Shed",buildOpen?Night:Amber);
            hud.Text(R(x+73,y+8,106,building?29:55),title,21,buildOpen?Night:Ivory,true,Center,true);
            if(building)
            {
                hud.Text(R(x+73,y+34,106,25),progress+"%",16,buildOpen?Night:Sea,true,Center);
                hud.Meter(R(x+81,y+59,90,5),progress*.01f,buildOpen?Ivory:Sea);
            }
            hud.Focus("Build",r);
            if(!buildOpen || living.Placing)return;

            int active=0,index=0;
            foreach(int id in Village.projects)
                if(!Village.jobs[id].cancelled){active++;if(job!=null && job.id==id)index=active;}
            float wide=382,height=wagon?234:job==null?282:472;
            x=HudW-Margin-wide;
            y=(HasPerson && x<(HudW+(hud.U<.80f?923:868))*.5f+9?HudH-182:HudH-97)-height;
            var panel=R(x,y,wide,height);
            hud.Panel("Projects",panel);
            x+=17;y+=12;
            hud.Text(R(x,y,283,37),wagon?"Settlement wagon":"Construction",24,Amber,true,Left,true);
            hud.Button("CloseBuild",R(x+308,y,40,36),"×",false,true,23);
            hud.Badge(R(x,y+49,79,79),wagon?"Camp":"Shed",Amber);
            if(wagon)
            {
                bool unpacking=Village.deploymentTicks!=0;
                hud.Text(R(x+91,y+50,255,33),unpacking?"Making camp":"Campsite",22,Ivory,true,Left,true);
                hud.Text(R(x+91,y+81,252,47),unpacking?"Storage opens when the wagon is unpacked.":"Found the camp here to start assigning professions.",17,Pale,false,Left,false,true);
                if(unpacking)
                {
                    hud.Meter(R(x,y+148,348,10),1-Village.deploymentTicks/(float)Settlement.DeployDuration,Amber);
                    hud.Text(R(x,y+165,348,34),living.Rate==0?"Resume to finish making camp":"Your people are unpacking",17,Sea,true,Center);
                }
                else hud.Button("Found",R(x,y+151,348,48),"Found campsite",true);
                return;
            }

            hud.Text(R(x+91,y+48,255,32),job==null?"Lumber Shed":"New Lumber Shed",22,Ivory,true,Left,true);
            hud.Badge(R(x+92,y+86,37,37),"Wood");
            bool funded=Village.wood>=Settlement.ShedCost;
            hud.Text(R(x+136,y+86,214,37),Settlement.ShedCost+" wood  ·  "+(funded?"In stock":"Plan now"),16,funded?Sea:Amber,true);
            hud.Text(R(x,y+131,349,28),"Clear 3 × 3 plot  ·  South entrance",17,Pale);
            bool builder=Village.people.Exists(p=>!p.bio.dead && p.Role==Job.Builder && !p.Enrolled);
            string need=!funded?$"Needs {Settlement.ShedCost-Village.wood} more delivered wood.":
                !builder?"Assign a Builder to start construction.":"Ready for a Builder to claim.";
            hud.Text(R(x,y+159,349,28),need,17,builder&&funded?Sea:Amber);
            hud.Button("Place",R(x,y+197,348,45),job==null?"Place Lumber Shed":"Place another shed",true);
            if(job==null)return;

            hud.Fill(R(x,y+259,348,1),Brass,.8f);
            hud.Text(R(x,y+269,245,35),$"Shed  {index} of {active}    ·    {progress}%",19,Ivory,true);
            if(active>1)
            {
                hud.Button("PreviousSite",R(x+258,y+269,42,34),"‹",false,true,24);
                hud.Button("NextSite",R(x+306,y+269,42,34),"›",false,true,24);
            }
            hud.Meter(R(x,y+314,348,10),progress*.01f,job.complete?Sea:Amber);
            string status=job.complete?"Open for wood deliveries":job.paid==0?
                Village.wood<Settlement.ShedCost?$"Needs {Settlement.ShedCost-Village.wood} more wood in storage":"Awaiting a Builder":
                job.owner==0?$"{job.paid} wood reserved  ·  Needs a Builder":
                $"{Village.Find(job.owner).Name}  ·  {job.paid} wood reserved";
            bool confirm=confirmProject==job.id && confirmRemoval==job.complete;
            hud.Text(R(x,y+333,348,46),confirm?job.complete?"Remove storage and reroute deliveries?":
                job.paid>0?$"Return {job.paid} reserved wood?":"Cancel this unfunded blueprint?":status,
                17,confirm?Warning:job.complete?Sea:Pale,false,Left,false,true);
            hud.Button("ViewSite",R(x,y+389,113,44),"View site");
            hud.Button("CancelProject",R(x+119,y+389,229,44),confirm?job.complete?"Confirm removal":"Confirm cancellation":
                job.complete?"Remove shed":"Cancel blueprint",confirm);
        }

        void PanelCommand(string key,int value)
        {
            if(sheet==Sheet.OrdersLog)
            {
                if(key=="Journal")journalPage=value;
                return;
            }
            if(sheet==Sheet.Discovery)
            {
                if(shownDecision==null || Village.choices.Count==0 || Village.choices[0]!=shownDecision)return;
                var c=shownDecision;
                if(key=="ViewChoice")
                {
                    follow=false;
                    focus=w.Pos(w.Site(w.sites[c.site]));
                    OpenSheet(Sheet.Closed);
                }
                else if(key=="Choose" && Village.Resolve(c.site,value))
                {
                    living.Review?.Note(Village,c.kind+"   "+(value==0?c.Left:c.Right));
                    OpenSheet(Sheet.Closed);
                    living.Notice(Village.discoveryNote);
                }
                return;
            }
            if(Modal)return;
            switch(key)
            {
                case "Build":
                    if(living.Placing)living.TogglePlacement();
                    else buildOpen=!buildOpen;
                    break;
                case "CloseBuild":buildOpen=false;break;
                case "Found":if(Village.DeployWagon())FocusHome();break;
                case "Place":
                    if(!Village.founded)break;
                    buildOpen=follow=false;
                    living.TogglePlacement();
                    break;
                case "PreviousSite":ActiveProject(-1);break;
                case "NextSite":ActiveProject(1);break;
                case "ViewSite":
                    var job=ActiveProject(0);
                    if(job!=null){focus=w.Pos(job.cell);follow=false;buildOpen=false;}
                    break;
                case "CancelProject":
                    var target=ActiveProject(0);
                    if(target==null)return;
                    if(confirmProject!=target.id || confirmRemoval!=target.complete || Time.unscaledTime>=confirmUntil)
                    {
                        confirmProject=target.id;
                        confirmRemoval=target.complete;
                        confirmUntil=Time.unscaledTime+6;
                        break;
                    }
                    int refunded=target.paid;
                    if(Village.CancelProject(target.id))
                    {
                        living.Review?.Note(Village,(target.complete?"Removed shed ":"Cancelled blueprint ")+Village.Tile(target.cell));
                        living.Notice(target.complete?"Shed removed. Deliveries rerouted.":
                            refunded>0?$"Blueprint cancelled. {refunded} wood returned.":"Unfunded blueprint cancelled.");
                    }
                    ClearConfirmation();
                    break;
            }
        }
    }
}
