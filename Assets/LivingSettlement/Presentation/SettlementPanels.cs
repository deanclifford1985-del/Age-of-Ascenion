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
                return receiver == null ? "Finding storage" : $"{p.load} {p.cargo} to " + DepotName(receiver);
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
                p.Role==Job.Harvester ? Goods.Food : p.Role==Job.Miner && p.ticket>=0?
                Village.jobs[p.ticket].type==SiteType.Gold?Goods.Gold:Goods.Stone:Goods.None;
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
            if (p.Enrolled) return $"Course   {p.course}    /    {p.drillTicks*100/Village.TrainingTicks}%";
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

        string DepotName(Store store)=>store.Camp?(Village.HomeTier==1?"camp":Village.nation==Nation.Grove?"Grove":"Keep"):store.facility==Facility.Granary?"granary":
            store.facility==Facility.Excavation?"site":"shed";

        bool confirmRemoval,showSites,clearFirst;
        Facility blueprint;
        const float DrawWidth=548;
        static readonly Facility[] IndustryPlans={Facility.Blacksmith,Facility.Fletcher,Facility.Armorsmith,Facility.Armory,Facility.SiegeWorkshop};
        bool IndustryTab=>blueprint>=Facility.Blacksmith;
        static readonly Facility[] Plans={Facility.LumberShed,Facility.Granary,Facility.Farm,Facility.Excavation,
            Facility.Cottage,Facility.TrainingGrounds,Facility.ArcheryRange,Facility.Watchtower};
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
            if(!wagon && !buildOpen && !living.Placing)CampButton(x,y);
            if(!buildOpen || living.Placing)return;

            int active=0,index=0;
            foreach(int id in Village.projects)
                if(!Village.jobs[id].cancelled){active++;if(job!=null && job.id==id)index=active;}
            bool managing=job!=null && showSites;
            float wide=wagon?382:managing?484:DrawWidth,height=wagon?234:managing?351:478;
            x=HudW-Margin-wide;
            y=(HasPerson && x<(HudW+1000)*.5f+9?HudH-203:HudH-97)-height;
            var panel=R(x,y,wide,height);
            hud.Panel("Projects",panel);
            x+=17;y+=12;
            hud.Button("CloseBuild",R(x+wide-74,y,40,36),"×",false,true,23);
            if(wagon)
            {
                hud.Text(R(x,y,283,37),"Settlement wagon",24,Amber,true,Left,true);
                hud.Badge(R(x,y+49,79,79),"Camp",Amber);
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

            float tab=managing?126:148;
            hud.Button("Catalog",R(x,y,tab-6,40),"Settlement",!managing && !IndustryTab);
            hud.Button("Industries",R(x+tab,y,tab-6,40),"Workshops",!managing && IndustryTab);
            hud.Button("Sites",R(x+tab*2,y,wide-98-tab*2,40),"Sites  ·  "+active,managing,active>0);
            if(!managing)
            {
                var catalog=IndustryTab?IndustryPlans:Plans;
                for(int i=0;i<catalog.Length;i++)
                {
                    var type=catalog[i];
                    int cost=Village.Price(type);
                    var card=R(x+(i%2)*260,y+52+(i/2)*67,254,63);
                    string key="Blueprint/"+(int)type;
                    bool selected=blueprint==type;
                    string gate=Village.Locked(type);
                    bool hovered=hud.Hot(key,card);
                    hud.Skin(card,selected?"Selected":hovered?"Hover":gate!=""?"Disabled":"Button");
                    hud.ModelBadge(R(card.x+7,card.y+6,51,51),type,selected?Night:Brass,Village.nation);
                    hud.Text(R(card.x+64,card.y+4,184,28),Village.DisplayName(type),17,selected?Night:Ivory,true);
                    hud.Text(R(card.x+64,card.y+31,184,25),type==Facility.SiegeWorkshop?"Future plans":cost+" wood"+(gate!=""?" · Locked":""),
                        16,selected?Night:gate!=""?Warning:cost>Village.wood?Amber:Sea);
                    if(hovered)hud.tip=Village.Purpose(type)+(gate!=""?"  ·  "+gate:"");
                    hud.Focus(key,card);
                }
                if(IndustryTab)
                {
                    hud.Button("Armory",R(x+260,y+186,254,63),"Open Armory   ·   I");
                    hud.Text(R(x+6,y+258,504,51),"Assign an Artisan at a workshop. Order research, refine Stone into Metal and make equipment at the Armory.",16,Pale,false,Left,false,true);
                }
                string locked=Village.Locked(blueprint);
                int missing=Village.Price(blueprint)-Village.wood;
                bool builder=Village.HasBuilder;
                hud.Fill(R(x,y+327,514,1),Brass);
                hud.Text(R(x,y+334,514,28),Village.Purpose(blueprint),18,Ivory,true);
                string need=locked!=""?locked:missing>0?"Plan now  ·  Needs "+missing+" more wood":
                    !builder?"Assign a Builder to start construction":"3 × 3 plot  ·  Keep the south entrance open";
                hud.Text(R(x,y+362,514,29),need,17,locked!="" || missing>0?Amber:Sea);
                hud.Button("ClearFirst",R(x,y+402,254,46),"Clear trees  ·  "+(clearFirst?"On":"Off"),clearFirst);
                hud.Button("Place",R(x+260,y+402,254,46),locked==""?"Place blueprint":"Locked",true,locked=="");
                if(hud.focus=="ClearFirst" || R(x,y+402,254,46).Contains(hud.pointer))
                    hud.tip="Lumber workers clear the marked trees first. Builders wait for clear land and a route.";
                return;
            }
            hud.ModelBadge(R(x+3,y+62,98,98),job.facility,Amber,Village.nation);
            hud.Text(R(x+116,y+54,235,38),Village.DisplayName(job.facility),21,Amber,true,Left,true);
            hud.Text(R(x+116,y+92,328,29),"Site "+index+" of "+active+"   ·   "+Village.Tile(job.cell),17,Pale);
            hud.Text(R(x+116,y+123,327,33),job.complete?(job.damage>0?(100-job.damage)+"% condition  ·  Right-click to repair":"Complete"):job.clearing?"Clearing site":
                progress+"%   ·   "+job.paid+" wood reserved",17,job.complete?Sea:Amber,true);
            if(active>1)
            {
                hud.Button("PreviousSite",R(x+354,y+55,44,38),"‹",false,true,24);
                hud.Button("NextSite",R(x+405,y+55,44,38),"›",false,true,24);
            }
            hud.Meter(R(x,y+175,450,9),progress*.01f,job.complete?Sea:Amber);
            bool confirm=confirmProject==job.id && confirmRemoval==job.complete;
            string warning=job.complete?"Remove "+Village.DisplayName(job.facility)+" without a wood refund?":
                job.paid>0?$"Return {job.paid} reserved wood?":"Cancel this blueprint?";
            hud.Text(R(x,y+194,448,65),confirm?warning:job.damage>0?"Select a Builder and right-click the building to restore it.":Village.Progress(job),18,
                confirm?Warning:job.complete?Sea:Pale,false,Left,false,true);
            hud.Button("ViewSite",R(x,y+273,175,48),"View site");
            if(job.complete && job.facility==Facility.Keep)
            {
                hud.Button("Camp",R(x+183,y+273,267,48),"Open settlement");
                return;
            }
            hud.Button("CancelProject",R(x+183,y+273,267,48),confirm?job.complete?"Confirm removal":"Confirm cancellation":
                job.complete?"Remove building":"Cancel blueprint",confirm);
        }

        void PanelCommand(string key,int value)
        {
            if(sheet==Sheet.OrdersLog)
            {
                if(key=="Journal")journalPage=value;
                return;
            }
            if(ReportActive)
            {
                if(key=="Choose")ConfirmReport(value);
                return;
            }
            if(Modal)return;
            switch(key)
            {
                case "Build":
                    if(living.Placing)living.TogglePlacement();
                    else buildOpen=!buildOpen;
                    break;
                case "Catalog":showSites=false;if(IndustryTab)blueprint=Facility.LumberShed;break;
                case "Industries":showSites=false;if(!IndustryTab)blueprint=Facility.Blacksmith;break;
                case "Sites":showSites=true;break;
                case "Blueprint":blueprint=(Facility)value;break;
                case "ClearFirst":clearFirst=!clearFirst;break;
                case "CloseBuild":buildOpen=false;break;
                case "Found":if(Village.DeployWagon())FocusHome();break;
                case "Place":
                    if(Village.Locked(blueprint)!="")break;
                    buildOpen=follow=false;
                    living.TogglePlacement(blueprint,clearFirst);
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
                        living.Review?.Note(Village,(target.complete?"Removed "+Village.DisplayName(target.facility)+" ":"Cancelled blueprint ")+Village.Tile(target.cell));
                        living.Notice(target.complete?Village.DisplayName(target.facility)+" removed.":
                            refunded>0?$"Blueprint cancelled. {refunded} wood returned.":"Unfunded blueprint cancelled.");
                    }
                    ClearConfirmation();
                    break;
            }
        }
    }
}
