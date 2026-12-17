using Ascension.Settlers;
using UnityEngine;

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

        void SupplyUI()
        {
            var r=SupplyPanel;
            var cargo=CargoTotals();
            float x=r.x+14,y=r.y+6;
            Frame(r,Rule);
            TextAt(x,y,165,"IN TRANSIT",14,Aqua,true);
            Label(new Rect(x+154,y,169,24),cargo.carriers==1 ? "1 carrier" : cargo.carriers+" carriers",
                13,Muted,false,TextAnchor.MiddleRight);
            Bar(new Rect(x,y+27,324,1),Rule);
            TextAt(x,y+31,160,$"Wood    {cargo.wood}",16,Gold,true);
            Bar(new Rect(x+153,y+34,1,19),Rule);
            TextAt(x+170,y+31,150,$"Food    {cargo.food}",16,Jade,true);
            string note=Village.heldWood==0 ? "Stock increases only at drop-off." :
                $"{Village.heldWood} wood set aside for construction.";
            TextAt(x,y+57,324,note,14,Muted);
        }

        void ProjectUI()
        {
            var r = ProjectsPanel;
            float x = r.x + 14, y = r.y + 9;
            Frame(r);
            if(Village.wagon)
            {
                TextAt(x,y,310,"SETTLEMENT WAGON",15,Gold,true);
                if(Village.deploymentTicks==0)
                {
                    if(Button(new Rect(x,y+35,324,35),"Found campsite"))
                    {
                        Village.DeployWagon();
                        FocusHome();
                    }
                }
                else
                {
                    TextAt(x,y+33,324,living.Rate==0 ? "Resume to finish making camp" : "Making camp",16,Cream,true);
                    Meter(x,y+62,324,1-Village.deploymentTicks/(float)Settlement.DeployDuration);
                }
                TextAt(x,y+85,324,"Five founders at " + Village.Tile(Village.Home),16,Cream,true);
                TextAt(x,y+112,324,"Unpack here to open camp storage.",14,Muted);
                TextAt(x,y+140,324,"Your people and supplies stay with you.",14,Jade);
                return;
            }
            TextAt(x,y,225,"CONSTRUCTION",15,Gold,true);
            int active = 0;
            foreach (int index in Village.projects) if (!Village.jobs[index].cancelled) active++;
            if (active > 1)
            {
                if (Button(new Rect(r.xMax-87,y,33,25),"<")) ActiveProject(-1);
                if (Button(new Rect(r.xMax-47,y,33,25),">")) ActiveProject(1);
            }
            string place = living.Placing ? "Cancel placement" : $"Place Lumber Shed    /    {Settlement.ShedCost} wood";
            if (Button(new Rect(x,y+34,324,35),place,living.Placing))
            {
                sheet = Sheet.Closed;
                follow = false;
                confirmProject = -1;
                living.TogglePlacement();
            }
            var t = ActiveProject(0);
            if (t == null || living.Placing)
            {
                TextAt(x,y+80,328,living.Placing ? "Choose clear land near a forest." : "No active construction",16,Cream,true);
                TextAt(x,y+108,328,"Needs a clear 3 x 3 plot and south entrance.",14,Muted);
                TextAt(x,y+132,328,"Builders claim projects automatically.",14,Muted);
                TextAt(x,y+156,328,living.Placing ? "Green marks the plot. Gold marks the door." : "Sheds accept wood closer to the trees.",14,Jade);
                return;
            }
            string status = t.complete ? "Open for wood deliveries" : t.paid == 0
                ? Village.wood < Settlement.ShedCost ? $"Needs {Settlement.ShedCost-Village.wood} more wood in storage" : "Wood available   /   Awaiting Builder"
                : t.owner == 0 ? $"{t.paid} wood reserved   /   Needs Builder" :
                    $"{Village.Find(t.owner).Name}   /   {t.paid} wood reserved";
            TextAt(x,y+76,324,"Lumber Shed   /   " + Village.Tile(t.cell),15,Cream,true);
            TextAt(x,y+101,324,status,14,t.complete ? Jade : Muted);
            Meter(x,y+130,324,(float)t.progress/Settlement.BuildUnits);
            if (Button(new Rect(x,y+146,112,31),"View site"))
            {
                focus = w.Pos(t.cell);
                follow = false;
            }
            var danger = confirmProject == t.id;
            string verb = t.complete ? "Remove shed" : "Cancel blueprint";
            if (Button(new Rect(x+121,y+146,203,31),danger ? "Confirm " + verb.ToLowerInvariant() : verb,danger))
            {
                if (danger)
                {
                    if (Village.CancelProject(t.id))
                        living.Review?.Note(Village,(t.complete ? "Removed shed " : "Cancelled blueprint ")+Village.Tile(t.cell));
                    living.Notice(t.complete ? "Shed removed. Deliveries rerouted." : "Blueprint cancelled. Reserved wood released.");
                    confirmProject = -1;
                }
                else { confirmProject = t.id; confirmUntil = Time.unscaledTime+4; }
            }
        }

        void NotesUI()
        {
            var r = NotesPanel;
            Frame(r);
            float mid = r.center.x;
            if (Village.choices.Count != 0)
            {
                var c = Village.choices[0];
                Label(new Rect(r.x+7,r.y+6,r.width-14,28),$"{Village.Find(c.person).bio.name} found {c.kind}   /   {Village.choices.Count} pending",17,Gold,true);
                Label(new Rect(r.x+7,r.y+33,r.width-14,22),c.Explanation,14,Cream);
                if (Button(new Rect(mid-235,r.y+61,126,31),"View site"))
                {
                    follow = false;
                    focus = w.Pos(w.Site(w.sites[c.site]));
                }
                if (Button(new Rect(mid-102,r.y+61,163,31),c.Left) && Village.Resolve(c.site,0))
                    living.Review?.Note(Village,c.kind+"   "+c.Left);
                if (c.Right != "" && Button(new Rect(mid+68,r.y+61,163,31),c.Right) && Village.Resolve(c.site,1))
                    living.Review?.Note(Village,c.kind+"   "+c.Right);
                Label(new Rect(r.x+5,r.y+94,r.width-10,22),living.Feedback != "" ? living.Feedback :
                    living.Rate==0 ? "Paused. Press P to resume." : "Work continues while you decide.",13,Muted);
                return;
            }
            string status = living.Feedback != "" ? living.Feedback
                : Village.wagon ? Village.deploymentTicks==0 ? "Found your campsite in the clearing to begin." : "The founders are setting up camp."
                : living.Placing ? "Click a legal site to queue a shed. Esc cancels placement."
                : living.Selected.bio.offer != Hero.None ? "A hero offer is waiting in Career."
                : living.Rate==0 ? "Paused. Choose roles or a building site, then press P to resume."
                : living.Selected.work==Work.Idle ? "Select a person or roster row, then assign a role."
                : cam.orthographicSize>18 && !hideTags ? "Point to a shield to identify a worker. Click to inspect."
                : Village.discoveryNote != "" ? Village.discoveryNote
                : "Workers choose their own routes. Select a person to see their next stop.";
            Label(new Rect(r.x+8,r.y+6,r.width-16,27),status,15,Gold,true);
            Label(new Rect(r.x+8,r.y+31,r.width-16,25),
                "WASD  Pan      Q / E  Rotate      Wheel  Zoom      Space  Follow      H  Labels      F2  HUD      F  Soil      P  Pause",13,Muted);
        }

        void MiddleUI()
        {
            var r = MiddlePanel;
            float x = r.x+18, y = r.y+13;
            Frame(r);
            if (Button(new Rect(r.xMax-92,y,73,28),"Close")) { sheet = Sheet.Closed; return; }
            if (sheet == Sheet.Roster) { RosterComparison(x,y);return; }
            if (sheet == Sheet.Training) { TrainingUI(x,y); return; }
            if (sheet == Sheet.OrdersLog)
            {
                TextAt(x,y,410,"SETTLEMENT ACTIVITY",17,Gold,true);
                TextAt(x,y+32,510,$"{Village.discovered:N0} tiles explored   /   {Village.discoveries.Count} sites recorded   /   {Village.refugees} refugees",14,Jade);
                double haul = Village.woodTrips == 0 ? 0 : (double)Village.haulSteps/Village.woodTrips;
                TextAt(x,y+58,530,$"{Village.woodDelivered} wood delivered   /   {Village.woodTrips} trips   /   {haul:F2} loaded tiles per trip",14,Cream);
                Bar(new Rect(x,y+94,550,1),Rule);
                for (int n = 0; n < Mathf.Min(10,Village.journal.Count); n++)
                {
                    float top = y+103+40*n;
                    TextAt(x,top,550,Village.journal[Village.journal.Count-1-n],13,n==0 ? Aqua : Muted,false,38);
                }
                if (Village.journal.Count == 0) TextAt(x,y+113,525,"Assignments and deliveries will appear here.",14,Muted);
                return;
            }
            var p = living.Selected;
            var b = p.bio;
            TextAt(x,y,430,$"{b.name}    /    Career record",18,Gold,true);
            TextAt(x,y+35,535,$"ID {p.Id:00}     Level {b.Level}     {b.xp} XP     Potential {b.potential}     Command stars {b.stars}",15,Cream,true);
            TextAt(x,y+64,542,$"Constitution {b.constitution}    Dexterity {b.dexterity}    Will {b.willpower}    Loyalty {b.loyalty}",14,Muted);
            Bar(new Rect(x,y+98,550,1),Rule);
            for (int i = 1; i <= 4; i++)
            {
                float top = y+78+31*i;
                TextAt(x,top,116,((Job)i).ToString(),14,Cream,true);
                TextAt(x+121,top,100,b.training[i]+" XP",14,Muted);
                Meter(x+229,top+10,212,b.Skill((Job)i)/100f);
                TextAt(x+455,top,95,b.Skill((Job)i)+" / 100",14,Aqua);
            }
            int start = Mathf.Max(0,b.history.Count-6);
            TextAt(x,y+238,547,"Recent roles    " + string.Join("  >  ",b.history.GetRange(start,b.history.Count-start)),14,Muted);
            TextAt(x,y+268,540,$"Lifetime    {p.trips} trips    {p.lifetimeWood} wood    {p.lifetimeFood} food    {b.Count(Deed.Discovery)} discovery types",14,Muted);
            Bar(new Rect(x,y+308,550,1),Rule);
            var c = Village.council;
            var h = b.preference;
            TextAt(x,y+320,525,b.title != Hero.None ? "TITLE     " + Council.Name(b.title) : "NOMINATION     " + Council.Name(h),15,Gold,true);
            if (b.title != Hero.None)
            {
                TextAt(x,y+354,525,"Formerly " + b.name + "    /    Career retained",15,Jade);
                return;
            }
            if (b.offer != Hero.None)
            {
                TextAt(x,y+354,525,"Offer earned    /    " + Council.Name(b.offer),16,Aqua,true);
                if (Button(new Rect(x,y+403,175,33),"Accept title")) c.Resolve(b,true);
                if (Button(new Rect(x+185,y+403,175,33),"Decline")) c.Resolve(b,false);
                return;
            }
            string reason = c.Requirement(b,h);
            int threshold = (b.Level / 5 + 1) * 5;
            string window = threshold <= 20 ? "Next check at level " + threshold : "All checks spent";
            TextAt(x,y+350,540,reason == "" ? "Eligible at the next threshold" : reason,14,Muted);
            string odds = reason == "" && threshold <= 20 ? $"{c.Chance(b,h)/100f:F2}%" : "Ineligible";
            TextAt(x,y+378,540,$"{window}    /    {odds}    /    Luck {c.luck}    Development {c.development}",14,Cream);
            if (Button(new Rect(x,y+418,175,34),b.nominated ? "Withdraw" : "Nominate",b.nominated))
                if (!c.Nominate(b,!b.nominated,Village.people)) living.Notice("Up to three nominees per settlement.");
            if (Button(new Rect(x+185,y+418,175,34),"Next career path"))
            {
                var paths = Council.Paths(Village.nation);
                b.preference = paths[(System.Array.IndexOf(paths,b.preference)+1)%paths.Length];
            }
            TextAt(x,y+465,542,"Titles preserve the person. Military abilities are deferred.",14,Muted);
        }
    }
}
