using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        const float Margin=14, TopY=12, BarSize=74;
        static string FaceKey(int id)=>Faces[(id-1)%Faces.Length];

        void Founder(Person p,Rect rect,int border)
        {
            residents.TryGetValue(p.Id,out var view);
            // Each later cohort uses the second portrait set first. Changing the
            // preference switches both cohorts without depending on profession.
            bool alternate=Field!=null || (originalFaces^(((p.Id-1)/Faces.Length)%2!=0));
            hud.Badge(rect,FaceKey(p.Id),border,view?.portrait,alternate);
            if(!p.treewalker && p.Military && !p.bio.dead && Village.Item(p.weapon) is Piece gear)
            {
                float size=Mathf.Clamp(rect.width*.38f,21,34);
                hud.GearBadge(R(rect.xMax-size,rect.yMax-size,size,size),gear.kind,gear.tier,gear.tier==0?Ice:Sea);
                if(Village.ArmorBonus(p)>0)
                {
                    var plate=Village.Item(p.helmet!=0?p.helmet:p.armor);
                    hud.GearBadge(R(rect.x,rect.yMax-size,size,size),plate.kind,plate.tier,Sea);
                }
            }
        }
        void HeaderUI()
        {
            float width=Mathf.Min(1910,HudW-2*Margin);
            float x=(HudW-width)/2,y=TopY;
            hud.Panel("Resources",R(x,y,width,BarSize));
            hud.Badge(R(x+13,y+9,56,56),"Crown",Amber);
            hud.Text(R(x+79,y+6,152,35),"Crownmere",24,Amber,true,Left,true);
            string pop=Village.Population+"/"+Village.Capacity;
            hud.Text(R(x+80,y+39,151,26),living.Review==null?(hud.U<.8f || pop.Length>5?"Pop.  ":"Population  ")+pop:
                living.Review.Bank+(hud.U<.8f?" · ":"  ·  Pop. ")+pop,17,Village.Population>Village.Capacity?Warning:Ivory);
            if(hud.allowInput && R(x,y,229,BarSize).Contains(hud.pointer))
                hud.tip="Residents / beds. A finished Cottage adds "+Village.rules.cottageCapacity+" beds."+
                    (Village.order.Active?$" {Village.HeldBeds} reserved for recruitment.":"");
            float right=x+width-427;
            float start=x+234;
            float unit=(right-start)/6;
            float cursor=start;
            void Stock(int i,string label,string icon,int number,int color)
            {
                float left=cursor;
                // Keep both complete wood labels at 720p, even at 110%.
                float spread=unit*(i switch{0=>.97f,1=>1.42f,2=>1.12f,3=>.78f,4=>.90f,_=>.81f});
                cursor+=spread;
                hud.Fill(R(left,y+15,1,44),Ice,.78f);
                float inset=spread>210?16:8;
                float tx=left+inset;
                if(icon!=null)
                {
                    float side=unit>149?44:37;
                    var badge=R(tx,y+37-side*.5f,side,side);
                    if(icon=="Stone")hud.RockBadge(badge);
                    else hud.Badge(badge,icon);
                    tx+=side+7;
                }
                float span=left+spread-tx-4;
                hud.Text(R(tx,y+9,span,25),label,16,Pale);
                hud.Text(R(tx,y+32,span,34),number.ToString("N0"),22,color,true);
                if(hud.allowInput && R(left,y,spread,BarSize).Contains(hud.pointer))
                    hud.tip= i switch{
                        0=>$"Demand {Village.Demand} per minute. Eaten {Village.foodEaten}  ·  Missed {Village.shortfall}  ·  Shared {Village.welcomeSpent}.\nRecruitment  ·  {Village.HeldFood} reserved  ·  {Village.recruitmentFood} spent.",
                        1=>"Available to spend. Reserved wood is already set aside.",
                        2=>"Wood held for construction and training. Cancellation releases it.",
                        3=>Village.HeldGold>0?$"Earlier order   ·   {Village.HeldGold} Gold reserved.":"Gold available. New recruits cost Food only.",
                        4=>"Stone delivered to camp or an Excavation Site.",
                        _=>"A key opens a guarded crypt."
                    };
            }
            bool low=Village.Demand>0 && Village.food*4<Village.Demand;
            Stock(0,low?"Low food":"Food","Food",Village.food,low?Warning:Sea);
            Stock(1,"Available wood","Wood",Village.wood,Amber);
            Stock(2,"Reserved wood",null,Village.heldWood,Village.heldWood>0?Amber:Ivory);
            Stock(3,"Gold","Gold",Village.gold,Amber);
            Stock(4,"Stone","Stone",Village.stone,Ivory);
            Stock(5,"Keys","Key",Village.keys,Ivory);
            TimeButtons(right,y);
        }

        void TimeButtons(float a,float y)
        {
            hud.Fill(R(a,y+15,1,44),Ice);
            int time=(int)Village.clock;
            hud.Text(R(a+5,y+6,90,34),$"{time/60:00}:{time%60:00}",21,Ivory,true,Center);
            hud.Text(R(a+5,y+37,90,27),living.Rate==0?"Paused":"Running",16,living.Rate==0?Amber:Sea,false,Center);
            hud.Button("Pause",R(a+98,y+16,94,42),living.Rate==0?"Resume":"Pause",living.Rate==0);
            for (int i=0;i<3;i++)
            {
                int speed=1<<i;
                hud.Button("Speed/"+speed,R(a+197+i*44,y+16,42,42),speed+"×",living.Rate==speed);
            }
            hud.Button("Menu",R(a+339,y+16,76,42),"Menu",sheet==Sheet.Menu);
        }

        enum WorkerState { Idle,Working,Waiting,Blocked }
        WorkerState StatusOf(Person p)
        {
            if(Village.wagon || p.work==Work.Discovering || p.work==Work.Ready || p.work is Work.Holding or Work.Pausing or Work.Unloading)return WorkerState.Waiting;
            if(p.work==Work.Idle && p.load==0)return WorkerState.Idle;
            if(IsBlocked(p))
            {
                string reason=Village.WaitReason(p);
                return reason=="Waiting for a blueprint" || reason=="Checking the building site" ||
                    reason=="Rechecking access" || reason=="Checking fields" || reason=="Harvest ready" ||
                    reason.StartsWith("Waiting for a ") || reason.StartsWith("Clearing  ·") || reason.StartsWith("Growing") || reason.StartsWith("All ") ? WorkerState.Waiting : WorkerState.Blocked;
            }
            return p.work==Work.Waiting?WorkerState.Waiting:WorkerState.Working;
        }
        static int ShadeOf(WorkerState state) => state switch{
            WorkerState.Idle=>0xc3d1f1,WorkerState.Waiting=>Amber,WorkerState.Blocked=>0xffaa91,_=>Sea
        };
        string ShortActivity(Person p)
        {
            if(p.blocked.StartsWith("Waiting for ") && p.blocked.EndsWith(" to clear"))return "Path occupied";
            if(p.work==Work.Building)return $"Building  ·  {Village.jobs[p.ticket].progress*100/Settlement.BuildUnits}%";
            if(p.work==Work.Hauling && Receiver(p)==null)return "Finding storage";
            if(p.work==Work.Discovering)return "Waiting for choice";
            if(p.work==Work.Unloading)return "Waiting to unload";
            if(p.work==Work.Idle && p.load==0 && !Village.wagon)return "Awaiting a role";
            if(p.work==Work.Exploring)return "Scouting "+Village.Direction(p.destination).Replace("ern","");
            if(p.work==Work.Planning)return p.load>0?"Finding storage":p.Enrolled?"Joining training":"Planning work";
            if(p.work==Work.SteppingAside)return "Clearing entrance";
            if(p.work==Work.Approach && p.Role==Job.Builder)return "Going to build";
            if(p.work==Work.Hauling && p.load>0 && Receiver(p) is { } depot)return p.load+" "+p.cargo+" to "+DepotName(depot);
            if(p.Role==Job.Builder)
            {
                string wait=Village.WaitReason(p);
                if(wait=="Waiting for a blueprint")return "Waiting for plans";
                if(wait=="Checking the building site")return "Checking site";
                if(wait.StartsWith("Clearing  ·") || wait.StartsWith("Needs Lumber  ·"))return wait.Replace(" left","");
            }
            if(StatusOf(p)==WorkerState.Blocked)
            {
                string reason=Village.WaitReason(p);
                if(reason=="Needs a completed Farm")return "Needs a Farm";
                if(reason=="Field or store inaccessible")return "Field route blocked";
                if(reason.StartsWith("Known ") && reason.Contains(" exhausted"))return "Scout for "+reason.Split(' ')[1];
                if(reason.StartsWith("No known "))return "Scout for "+reason.Split(' ')[2];
                if(reason.StartsWith("No ") || reason.StartsWith("Waiting for "))return reason;
                if(reason.StartsWith("Need ") && reason.EndsWith(" more wood"))
                    return "Blocked  ·  "+reason.Substring(5).Replace(" more "," ");
                return p.load>0?"Blocked  ·  Hauling":"Blocked  ·  "+reason;
            }
            return Compact(p);
        }

        void RosterUI()
        {
            int idle=0,live=0;
            foreach(var p in Village.people)
            {
                if(p.bio.dead)continue;
                live++;
                if(p.work==Work.Idle && !p.Enrolled && !p.bio.commanding && p.load==0)idle++;
            }
            float x=Margin,y=TopY+BarSize+11;
            float ideal=Mathf.Clamp(Mathf.Floor((HudH-y-400)/5),64,78);
            float step=Mathf.Max(ideal,Mathf.Ceil(50/hud.U)+6);
            float header=ranking.Active?methodPicker?212:137:98;
            visibleRows=Mathf.Clamp(Mathf.FloorToInt((HudH-y-251-header-51)/step),1,Mathf.Max(1,live));
            listLimit=Mathf.Max(0,live-visibleRows);
            listStart=Mathf.Clamp(listStart,0,listLimit);
            float width=listLimit>0?308:294;
            float height=rosterFolded?56:header+51+visibleRows*step;
            hudList=R(x,y,rosterFolded?258:width,height);
            hud.Panel("Roster",hudList);
            hud.Text(R(x+15,y+8,107,38),"Settlers",23,Amber,true,Left,true);
            hud.Text(R(x+124,y+11,81,33),idle+" idle",17,idle>0?Sea:Pale);
            float buttonWidth=rosterFolded?65:66;
            hud.Button("Fold",R(hudList.xMax-buttonWidth-11,y+10,buttonWidth,35),rosterFolded?"Show":"Hide");
            hudScroll=Rect.zero;
            if(rosterFolded)return;

            float cardWidth=width-21-(listLimit>0?14:0);
            RankingStrip(x,y,width);
            ranking.Refresh(Village);
            float first=y+header;
            int i=0;
            foreach(var entry in ranking.rows)
            {
                var p=entry.person;
                int row=i++-listStart;
                if(row<0)continue;
                if(row>=visibleRows)break;
                var r=R(x+10,first+step*row,cardWidth,step-3);
                bool selected=living.Includes(p.Id);
                string key="Person/"+p.Id;
                bool over=hud.Hot(key,r);
                bool linked=!hideTags && hoveredWorker==p.Id;
                if(selected || over || linked)hud.Skin(r,selected?"RosterActive":"Hover");
                else
                {
                    hud.Fill(r,row%2==0?0x112944:0x0e2139);
                    hud.Fill(R(r.x+6,r.yMax-1,r.width-12,1),Ice,.52f);
                }
                if(selected || linked)hud.Fill(R(r.x+3,r.y+6,3,r.height-12),selected?Sea:Amber);
                float tx=r.x+65;
                var state=StatusOf(p);
                int tone=ShadeOf(state);
                float faceY=r.center.y-25;
                Founder(p,R(r.x+9,faceY,50,50),selected?Amber:0x9e855a);
                hud.Disk(R(r.x+43,faceY+35,16,16),Night);
                hud.Disk(R(r.x+46,faceY+38,10,10),tone);
                string level=(p.bio.Level<100?"Lv ":"Lv")+p.bio.Level;
                float line=(r.height-4)/3;
                float levelWidth=Mathf.Clamp(hud.LabelWidth(level,16)+5,44,61);
                float scoreWidth=ranking.Active?57:0;
                float levelX=r.xMax-7-scoreWidth-levelWidth;
                hud.Text(R(tx,r.y-1,levelX-tx-3,line+6),p.Name,step<69?16:18,selected?Sea:Ivory,true);
                hud.Text(R(levelX,r.y-1,levelWidth,line+6),level,16,Pale,false,Right);
                if(ranking.Active)
                {
                    var mark=R(r.xMax-scoreWidth,r.y+2,scoreWidth-6,line);
                    hud.Fill(mark,Night);
                    hud.Text(R(mark.x,mark.y-3,mark.width,line+6),entry.score.ToString(),16,Sea,true,Center);
                }
                hud.Text(R(tx,r.y-1+line,r.width-71,line+6),SkilledRole(p),16,Amber);
                hud.Text(R(tx,r.y-1+2*line,r.width-71,line+6),ShortActivity(p),16,tone);
                if(over)
                {
                    Job job=ranking.Active?ranking.trade:p.Role;
                    hud.tip=job!=Job.Idle && (Settlement.Civilian(job)||Career.FoodMethod(job))?
                        SkillHint(p,job)+"\n"+Village.Action(p):$"{p.Name}   ·   {state}   ·   {Village.Action(p)}";
                }
                hud.Focus(key,r);
            }
            if(listLimit>0)
            {
                hudScroll=R(x+width-23,first,14,step*visibleRows-3);
                hud.Fill(R(hudScroll.x+4,first,6,hudScroll.height),Night);
                float thumb=Mathf.Max(23,hudScroll.height*visibleRows/live);
                hud.Fill(R(hudScroll.x+3,first+(hudScroll.height-thumb)*listStart/listLimit,8,thumb),Brass);
            }
            hud.Button("Compare",R(x+11,hudList.yMax-46,131,35),"Compare");
            hud.Button("Log",R(x+147,hudList.yMax-46,136,35),"Activity log");
        }

        string DisplayedRole(Person p)=>residents.TryGetValue(p.Id,out var view)?view.role:Career.Profession(p.Role);

        void DockUI()
        {
            var p=living.Selected;
            var b=p.bio;
            const float width=980,height=177;
            float x=(HudW-width)*.5f,y=HudH-height-Margin;
            if(Village.founded && !buildOpen && !living.Placing)CommandStrip(x,y-51,width);
            if(living.Selection.Count>1){GroupDock(x,y,width,height);return;}
            hud.Panel("Selected",R(x,y,width,height));
            hud.Fill(R(x+272,y+14,1,149),Brass,.75f);
            hud.Fill(R(x+567,y+14,1,149),Brass,.75f);
            bool committed=Village.DutyLeft(p)>0;
            hud.Text(R(x+17,y+8,committed?132:198,37),p.Name,24,Amber,true,Left,true);
            if(committed)
            {
                var timer=R(x+151,y+12,65,25);
                hud.Fill(timer,Night,.83f);
                hud.Outline(timer,Brass,1);
                hud.Text(timer,Village.DutyClock(p),16,Sea,true,Center);
                if(hud.Hot("Commitment",timer))hud.tip="Time to the next profession change or training. You may choose a new target within this job.";
                hud.Focus("Commitment",timer);
            }
            var jobInfo=R(x+18,y+39,201,28);
            hud.Text(jobInfo,SkilledRole(p),18,Ivory,true);
            if(p.Role!=Job.Idle && !p.Military)
            {
                if(hud.Hot("CurrentSkill",jobInfo))hud.tip=SkillHint(p,p.Role);
                hud.Focus("CurrentSkill",jobInfo);
            }
            var state=StatusOf(p);
            int shade=ShadeOf(state);
            string activity=Village.Action(p);
            if(p.load>0 && p.work!=Work.Hauling)activity=p.load+" "+p.cargo+"  ·  "+activity;
            hud.Disk(R(x+19,y+89,11,11),shade);
            hud.Text(R(x+38,y+69,222,54),activity,17,shade,false,Left,false,true);
            hud.Button("Deselect",R(x+222,y+14,37,37),"×",false,true,23);
            var career=R(x+14,y+122,126,41);
            bool hot=hud.Hot("Career",career);
            hud.Skin(career,hot?"Hover":"Button");
            hud.Badge(R(career.x+8,career.y+5,31,31),"Career");
            hud.Text(R(career.x+39,career.y,career.width-47,41),"Career",17,Ivory,true,Center);
            hud.Focus("Career",career);
            hud.Button("Follow",R(x+144,y+122,115,41),follow?"Unfollow":"Follow",follow,true,17);

            float cx=x+420;
            var ring=R(cx-58,y+14,116,116);
            hud.Disk(ring,Night);
            Founder(p,R(cx-52,y+20,104,104),Brass);
            hud.Experience(ring,(float)b.LevelXp/Career.XpPerLevel);
            var badge=R(cx-47,y+131,94,34);
            hud.Fill(badge,Night);
            hud.Outline(badge,Brass,1.35f);
            hud.Text(badge,"Lv "+b.Level,19,Amber,true,Center);
            var overview=R(cx-50,y+14,100,151);
            if(hud.Hot("Experience",overview))hud.tip=$"{b.xp} total XP  ·  {b.LevelXp} / {Career.XpPerLevel} this level. {Career.XpPerLevel-b.LevelXp} XP to level {b.Level+1}.";
            hud.Focus("Experience",overview);
            void Stat(int side,int row,string name,int number,string explanation)
            {
                string key="Stat"+name;
                float inset=row==1?0:12;
                float top=y+12+53*row;
                float left=side<0?cx-139+inset:cx+64-inset;
                var r=R(left,top,75,45);
                bool hover=hud.Hot(key,r);
                if(hover)
                {
                    hud.Fill(r,Denim,.8f);
                    hud.tip=name+"  ·  "+number+"     "+explanation;
                }
                float at=side<0?left:left+34;
                hud.Badge(R(at,top+2,41,41),name,hover?Sea:Brass);
                hud.Text(R(side<0?left+41:left-2,top,36,45),number.ToString(),18,hover?Sea:Ivory,true,Center);
                hud.Focus(key,r);
            }
            Stat(-1,0,"Strength",b.strength,"Each ten points add one unit to every load. Helps cutting, mining and building.");
            Stat(-1,1,"Intelligence",b.intelligence,"Improves trip estimates and Scout route selection.");
            Stat(-1,2,"Leadership",b.leadership,"Helps meet command rank requirements.");
            Stat(1,0,"Agility",b.agility,"Improves movement, harvesting, cutting and scouting.");
            Stat(1,1,"Wisdom",b.wisdom,"Aids surveying, gathering, farming and fishing.");
            Stat(1,2,"Potential",b.potential,"Personal potential for legendary paths.");
            if(!Village.founded)
            {
                hud.Badge(R(x+584,y+46,78,78),"Camp");
                hud.Text(R(x+675,y+26,284,37),"Found the campsite first",19,Amber,true,Left,true);
                hud.Text(R(x+675,y+66,278,88),"Professions become available when the wagon finishes unpacking.",17,Ivory,false,Left,false,true);
                return;
            }

            if(p.Military)
            {
                hud.Text(R(x+587,y+12,366,41),"Permanent service",23,Amber,true,Left,true);
                hud.Text(R(x+588,y+53,364,35),"Service level   "+b.MilitaryLevel+"     ·     "+b.militaryXP+" military XP",17,Sea,true);
                hud.Text(R(x+588,y+85,365,30),b.InheritanceApplied?"Career Inheritance    +"+b.graduation.Total:
                    b.service==ServiceOrigin.Hired?"Hired soldier":"Earlier service retained",17,Pale);
                hud.Button("Training",R(x+586,y+119,129,44),p.Enrolled?"Drill progress":"Training",false,!b.commanding);
                hud.Button("Gear",R(x+721,y+119,79,44),"Gear");
                hud.Button("ServiceHistory",R(x+806,y+119,152,44),hud.U<.76f?"Record":"Service record");
                return;
            }
            bool miner=p.Role==Job.Miner && !p.Enrolled;
            float step=miner?59:78;
            for(int i=0;i<=Trades.Length;i++)
            {
                bool course=i==Trades.Length;
                Job role=course?Job.Idle:Trades[i];
                string key=course?"Training":"Role/"+(int)role;
                float offset=i switch{0=>0,1=>72,2=>172,3=>300,4=>0,5=>124,6=>202,_=>292};
                float span=i switch{0=>69,1=>97,2=>125,3=>87,4=>121,5=>75,6=>87,_=>95};
                var r=R(x+578+offset,y+12+(i/4)*step,span,step-4);
                bool assigned=course?p.Enrolled || p.Military:p.Role==role && !p.Enrolled;
                string locked=course?"":Village.RoleGate(p,role);
                bool enabled=locked=="" && !b.commanding;
                bool over=hud.Hot(key,r,enabled);
                hud.Skin(r,!enabled?"Disabled":assigned?"Selected":over?"Hover":"Button");
                float size=miner?27:44;
                var image=R(r.center.x-size*.5f,r.y+4,size,size);
                if(course)hud.Badge(image,"Leadership",assigned?Night:Brass);
                else TradeIcon(image,role,assigned?Night:Brass);
                hud.Text(R(r.x+2,r.yMax-27,r.width-4,25),course?"Training":Career.Profession(role),16,!enabled?0x9baabc:assigned?Night:Ivory,true,Center);
                if(assigned)hud.Outline(R(r.x+1,r.y+1,r.width-2,r.height-2),Amber,2);
                if(over && course)hud.tip=committed?Village.DutyNotice(p)+". Training unlocks when the commitment ends.":"Melee or ranged service. Check facilities, cost and progress.";
                if(over && !course && !assigned)hud.tip=role==Job.Idle?"Finish the current delivery and rest.":
                    LastWorker(p,role)?"All civilians will have the same profession. You may have to wait up to 05:00 to change it.":
                    "Commit for 05:00. Right-click a resource or work site to choose the first task. "+SkillHint(p,role);
                if(over && assigned && !course && role!=Job.Idle)hud.tip=SkillHint(p,role);
                if(!enabled && hud.allowInput && r.Contains(hud.pointer))hud.tip=locked==""?"Stand down first":locked;
                hud.Focus(key,r);
            }
            if(miner)
            {
                hud.Text(R(x+581,y+130,88,34),"Priority",16,Amber,true);
                for(int i=0;i<3;i++)
                    hud.Button("Mining/"+i,R(x+675+i*98,y+130,94,34),((Mining)i).ToString(),
                        (int)p.priority==i,!b.commanding,16);
            }
        }

        void MapUI()
        {
            float x=Margin,y=HudH-234-Margin;
            hud.Panel("Map",R(x,y,200,234));
            hudMap=R(x+10,y+10,180,180);
            hud.Outline(R(x+9,y+9,182,182),Brass,1.5f);
            hud.Map(hudMap,mini);
            Vector2 Point(Vector3 p)=>hudMap.position+new Vector2(p.x,160-p.z)*(hudMap.width/160);
            Vector2 Corner(float u,float v)
            {
                var ray=cam.ViewportPointToRay(V(u,v,0));
                return Point(ray.GetPoint(-ray.origin.y/ray.direction.y));
            }
            void Segment(Vector2 a,Vector2 b)
            {
                Vector2 delta=b-a;
                float lo=0,hi=1;
                for(int j=0;j<2;j++)
                {
                    if(Mathf.Abs(delta[j])<.001f)
                    {
                        if(a[j]<hudMap.min[j] || a[j]>hudMap.max[j])return;
                        continue;
                    }
                    float p=(hudMap.min[j]-a[j])/delta[j],q=(hudMap.max[j]-a[j])/delta[j];
                    lo=Mathf.Max(lo,Mathf.Min(p,q)); hi=Mathf.Min(hi,Mathf.Max(p,q));
                }
                if(lo<hi)hud.Line(a+delta*lo,a+delta*hi,1.5f,Ivory);
            }
            var sw=Corner(0,0);var se=Corner(1,0);var nw=Corner(0,1);var ne=Corner(1,1);
            Segment(sw,se);Segment(se,ne);Segment(ne,nw);Segment(nw,sw);
            void Marker(Vector2 at,float size,int color)
            {
                hud.Fill(R(at.x-size*.5f,at.y-size*.5f,size,size),color,1,45);
            }
            if(Field!=null)
            {
                Marker(Point(w.Pos(Field.Center)),12,Night);
                Marker(Point(w.Pos(Field.Center)),8,Amber);
                foreach(var f in Field.Own.units)if(f.Alive)
                    Marker(Point(w.Pos(f.Cell)),living.Includes(f.id)?6:4,living.Includes(f.id)?Sea:Ivory);
                foreach(var f in Field.Opponent.units)if(f.Alive && Field.Own.Sees(f.Cell))
                    Marker(Point(w.Pos(f.Cell)),6,Hostile);
                DrawInstructions(true);
                hud.Button("Home",R(x+10,y+195,83,31),"Bank",false,true,16);
                hud.Button("Center",R(x+97,y+195,93,31),"Keep",false,true,16);
                if(hudMap.Contains(hud.pointer))hud.tip="Click to look. Right-click to move. A + click to advance.";
                return;
            }
            foreach(var store in Village.stores)if(store.active)Marker(Point(w.Pos(store.cell)),7,Amber);
            foreach(var v in residents.Values)Marker(Point(v.body.position),3,0xffffff);
            foreach(int id in living.Selection)if(residents.TryGetValue(id,out var chosen))Marker(Point(chosen.body.position),5,Sea);
            if(HasPerson){Marker(Point(scout),8,Night);Marker(Point(scout),6,Sea);}
            foreach(int i in Village.KnownSites)
            {
                int cell=w.Site(w.sites[i]);
                if(Village.KnownEncounter(cell)<0)continue;
                var a=Point(w.Pos(cell));
                Marker(a,8,Night);
                Marker(a,5,Village.Guarded(i)?Alert:Amber);
            }
            DrawInstructions(true);
            DrawOrders(true);
            hud.Button("Home",R(x+10,y+195,83,31),Village.wagon?"Wagon":Village.HomeTier==1?"Camp":Village.nation==Nation.Grove?"Grove":"Keep",false,true,16);
            hud.Button("Surveys",R(x+97,y+195,93,31),"Scouts",false,true,16);
            if(hudMap.Contains(hud.pointer) || hud.Find("Surveys").rect.Contains(hud.pointer) || hud.focus=="Surveys")
                hud.tip="Left-click to pan. Right-click to move. Shift adds a waypoint. Scouts can target an area here.";
        }
    }
}
