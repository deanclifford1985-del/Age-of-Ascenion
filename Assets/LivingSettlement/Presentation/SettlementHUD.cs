using Ascension.Settlers;
using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        const int Jade = 0x96e9bd, Quiet = 0x183344, Rule = 0x395262, Alert = 0xffbc87;
        const float PanelWidth = 352;
        enum Sheet { Closed, Career, OrdersLog, Training }
        Sheet sheet;
        int projectIndex, confirmProject = -1;
        string confirmation = "";
        float confirmUntil;
        Rect RosterPanel => new Rect(14,82,270,388);
        Rect InspectorPanel => new Rect(Wide - PanelWidth - 14,82,PanelWidth,391);
        Rect ProjectsPanel => new Rect(InspectorPanel.x,High - 216,PanelWidth,202);
        Rect NotesPanel => new Rect(235,High - (Village.choices.Count > 0 ? 136 : 79),
            ProjectsPanel.x-249,Village.choices.Count > 0 ? 122 : 65);
        Rect MiddlePanel => new Rect((RosterPanel.xMax + InspectorPanel.x - 586)*.5f,100,586,533);
        Rect HomePanel => new Rect(14,High-264,207,45);

        void ResetPanels()
        {
            projectIndex = Village.projects.Count - 1;
            sheet = Sheet.Closed;
            confirmation = "";
            confirmProject = -1;
        }

        void CancelPanel()
        {
            if (living.Placing) living.TogglePlacement();
            sheet = Sheet.Closed;
            confirmation = "";
            confirmProject = -1;
        }

        void InspectPerson(int id)
        {
            living.Select(id);
            confirmation = "";
            confirmProject = -1;
            sheet = Sheet.Closed;
        }

        bool Confirm(string name)
        {
            bool ready = confirmation == name && Time.unscaledTime < confirmUntil;
            confirmation = ready ? "" : name;
            confirmUntil = Time.unscaledTime + 4;
            return ready;
        }

        void TextAt(float x, float y, float width, string text, int font = 14, int color = Cream, bool heavy = false, float height = 24)
            => Label(new Rect(x,y,width,height),text,font,color,heavy,TextAnchor.MiddleLeft);

        void Meter(float x, float y, float width, float value, int shade = Jade)
        {
            Bar(new Rect(x,y,width,5),Deep);
            Bar(new Rect(x,y,width*Mathf.Clamp01(value),5),shade);
        }

        void TopBar()
        {
            Frame(new Rect(14,13,Wide-28,57));
            Diamond(new Vector2(44,41),13,Gold);
            Diamond(new Vector2(44,41),11,Blue);
            Label(new Rect(29,26,30,30),"12",13,Cream,true);
            TextAt(71,20,165,"CROWNMERE",18,Cream,true);
            TextAt(72,39,156,"Living settlement",13,Gold);
            void Count(float x, string key, int n, int tint)
            {
                Bar(new Rect(x-12,24,1,35),Rule);
                TextAt(x,18,90,key,12,Muted,true);
                TextAt(x,36,90,n.ToString(),18,tint,true);
            }
            Count(235,"POPULATION",Village.Population,Cream);
            Count(346,"FOOD",Village.food,Jade);
            Count(424,"WOOD",Village.wood,Gold);
            Count(509,"RESERVED",Village.heldWood,Muted);
            Count(610,"GOLD",Village.gold,Gold);
            Count(690,"KEYS",Village.keys,Muted);
            int time = (int)Village.clock;
            float left = Wide - 628;
            TextAt(left,20,98,$"{time/60:00}:{time%60:00}",18,Cream,true);
            TextAt(left,40,100,living.Rate == 0 ? "PAUSED" : "DAYLIGHT",11,Gold,true);
            if (Button(new Rect(left+82,25,73,32),living.Rate == 0 ? "Resume" : "Pause",living.Rate == 0))
                living.SetRate(living.Rate == 0 ? 1 : 0);
            for (int i = 0; i < 3; i++)
            {
                int rate = 1<<i;
                if (Button(new Rect(left+161+46*i,25,41,32),rate+"x",living.Rate == rate)) living.SetRate(rate);
            }
            if (Time.unscaledTime >= confirmUntil) { confirmation = ""; confirmProject = -1; }
            if (Button(new Rect(left+320,25,82,32),"Save")) { confirmation = ""; living.SaveGame(); }
            bool load = confirmation == "Load", reset = confirmation == "Reset";
            if (Button(new Rect(left+409,25,93,32),load ? "Load now?" : "Load",load) && Confirm("Load")) living.LoadGame();
            if (Button(new Rect(left+509,25,92,32),reset ? "Reset now?" : "Reset",reset) && Confirm("Reset")) living.ResetSettlement();
        }

        string Compact(Person p)
        {
            if (p.work == Work.Hauling) return $"{p.load} {p.cargo} to " + (p.store == 0 ? "camp" : "shed");
            if (p.work == Work.Exploring) return "Surveying " + Village.Direction(p.destination) + " edge";
            return Village.Action(p);
        }

        void Portrait(int id,Rect bounds,int border)
        {
            if (Event.current.type!=EventType.Repaint || !residents.TryGetValue(id,out var view) || !view.portrait) return;
            Bar(bounds,border);
            var inside=new Rect(bounds.x+1,bounds.y+1,bounds.width-2,bounds.height-2);
            GUI.DrawTexture(inside,view.portrait,ScaleMode.ScaleAndCrop,false);
        }

        void RosterUI()
        {
            var r = RosterPanel;
            Frame(r);
            int idle = 0;
            foreach (var p in Village.people) if (p.Role == Job.Idle) idle++;
            TextAt(r.x+15,r.y+10,145,"SETTLERS",16,Gold,true);
            Label(new Rect(r.x+145,r.y+10,109,24),idle+" idle",14,Muted,false,TextAnchor.MiddleRight);
            for (int i = 0; i < Village.people.Count; i++)
            {
                Person p = Village.people[i];
                var row = new Rect(r.x+8,r.y+43+i*61,r.width-16,58);
                bool selected = p.Id == living.SelectedId;
                bool hover = row.Contains(Event.current.mousePosition);
                Bar(row,selected ? 0x214759 : hover ? Slate : Quiet);
                if (selected) Bar(new Rect(row.x,row.y,3,row.height),Aqua);
                Portrait(p.Id,new Rect(row.x+7,row.y+7,44,44),selected?Gold:Rule);
                TextAt(row.x+58,row.y+4,71,p.Name,p.Name.Length>7?13:16,selected ? Aqua : Cream,true);
                TextAt(row.x+129,row.y+5,79,residents[p.Id].role,13,Gold,true);
                Label(new Rect(row.xMax-56,row.y+4,48,24),"Lv "+p.bio.Level,13,Muted,false,TextAnchor.MiddleRight);
                TextAt(row.x+58,row.y+28,row.width-61,Compact(p),12,p.work == Work.Waiting ? Alert : Muted);
                if (GUI.Button(row,GUIContent.none,GUIStyle.none)) InspectPerson(p.Id);
            }
            if (Button(new Rect(r.x+9,r.yMax-38,120,29),"Follow",follow)) FollowSelected();
            if (Button(new Rect(r.x+136,r.yMax-38,125,29),"Activity log",sheet == Sheet.OrdersLog))
            {
                sheet = sheet == Sheet.OrdersLog ? Sheet.Closed : Sheet.OrdersLog;
                if (living.Placing) living.TogglePlacement();
            }
        }

        // Unit clicks and roster rows only select a person. Both arrive here.
        void RoleSelector(float x, float y)
        {
            for (int i = 0; i <= (int)Job.Scout; i++)
            {
                var job = (Job)i;
                float width = i switch { 0 => 46, 1 => 66, 2 => 80, 3 => 65, _ => 54 };
                var button = new Rect(x,y,width,32);
                if (Button(button,job.ToString(),living.Selected.Role == job)) living.Assign(job);
                x += width+4;
            }
        }

        void InspectorUI()
        {
            var r = InspectorPanel;
            Frame(r);
            var p = living.Selected;
            var b = p.bio;
            float x = r.x+14, y = r.y+10;
            Portrait(p.Id,new Rect(x,y+1,46,46),Gold);
            TextAt(x+56,y,177,p.Name,20,Cream,true);
            TextAt(x+56,y+24,114,$"#{p.Id:00}  /  {p.Role}",14,Gold,true);
            Label(new Rect(x+168,y+24,60,24),"Lv "+b.Level,13,Gold,true,TextAnchor.MiddleRight);
            if (Button(new Rect(r.xMax-101,y+5,87,31),"Career",sheet == Sheet.Career))
            {
                sheet = sheet == Sheet.Career ? Sheet.Closed : Sheet.Career;
                if (living.Placing) living.TogglePlacement();
            }
            Bar(new Rect(x,y+55,324,1),Rule);
            TextAt(x,y+60,210,p.Military ? "RETURN TO CIVILIAN WORK" : "ASSIGN ROLE",12,Muted,true);
            if(living.TrainingScenario && Village.founded && Button(new Rect(x+212,y+59,112,24),"Training",sheet==Sheet.Training))
            {
                sheet=sheet==Sheet.Training?Sheet.Closed:Sheet.Training;
                if(living.Placing)living.TogglePlacement();
            }
            if(Village.founded)RoleSelector(x-1,y+87);
            else TextAt(x,y+91,324,"Roles open when the camp is founded.",14,Muted);
            var action = Village.Action(p);
            TextAt(x,y+130,324,action,16,p.work == Work.Waiting ? Alert : Aqua,true);
            string cargo = p.load > 0 ? $"{p.load} {p.cargo}" : "Empty";
            TextAt(x,y+156,324,$"Destination   {Village.Tile(p.destination)}      Cargo   {cargo}",14,Muted);
            string detail = p.Enrolled ? $"Course   {p.course}    /    {p.drillTicks*100/Settlement.CourseTicks}%"
                : p.work == Work.Building ? $"Built {Village.jobs[p.ticket].progress*100/Settlement.BuildUnits}%"
                : p.work == Work.Harvesting ? $"Working   {p.workDone:F1} / {p.workNeeded:F1} s"
                : p.load > 0 ? $"Batch {p.batch}   /   {p.carriedSteps} loaded " + (p.carriedSteps == 1 ? "tile" : "tiles")
                : p.reason != "" ? p.reason : $"Delivered   {p.lifetimeWood} wood    {p.lifetimeFood} food";
            TextAt(x,y+179,324,detail,14,Cream);
            Bar(new Rect(x,y+211,324,1),Rule);
            TextAt(x,y+218,185,$"Experience    {b.xp} XP",14,Cream,true);
            TextAt(x+207,y+218,123,$"{b.xp%100} / 100",14,Muted);
            Meter(x,y+244,324,b.xp%100/100f,Gold);
            string role = (p.Role == Job.Idle ? "Proficiency" : p.Role + " skill") + "  /  Outfit " + Stage[VisualRank(p)];
            TextAt(x,y+256,204,role,14,Cream,true);
            TextAt(x+207,y+256,126,$"{p.Skill} / 100",14,Muted);
            Meter(x,y+282,324,p.Skill/100f,Aqua);
            TextAt(x,y+296,165,"Intelligence    "+b.intelligence,14,Aqua,true);
            TextAt(x+170,y+296,155,"Potential    "+b.potential,14,Gold,true);
            TextAt(x,y+322,165,"Strength        "+b.strength,14,Muted);
            TextAt(x+170,y+322,155,"Agility         "+b.agility,14,Muted);
            TextAt(x,y+346,165,"Wisdom         "+b.wisdom,14,Muted);
            TextAt(x+170,y+346,155,"Leadership  "+b.leadership,14,Muted);
        }

        void SettlementHUD()
        {
            if (hidePanels) return;
            var ev = Event.current;
            if ((ev.type == EventType.MouseDown || ev.type == EventType.MouseUp) && ev.button != 0)
            { ev.Use(); return; }
            WorldUI();
            TopBar();
            RosterUI();
            InspectorUI();
            ProjectUI();
            if (Button(HomePanel, Village.wagon ? "Center on wagon" : "Center on camp")) FocusHome();
            Minimap();
            NotesUI();
            if (sheet != Sheet.Closed) MiddleUI();
        }
    }
}
