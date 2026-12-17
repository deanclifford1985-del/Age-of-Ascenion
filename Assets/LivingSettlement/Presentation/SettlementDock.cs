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
            hud.Badge(rect,FaceKey(p.Id),border,view?.portrait,originalFaces);
        }
        void HeaderUI()
        {
            float width=Mathf.Min(1910,HudW-2*Margin);
            float x=(HudW-width)/2,y=TopY;
            hud.Panel("Resources",R(x,y,width,BarSize));
            hud.Badge(R(x+13,y+9,56,56),"Crown",Amber);
            hud.Text(R(x+79,y+6,152,35),"Crownmere",24,Amber,true,Left,true);
            hud.Text(R(x+80,y+39,151,26),living.Review==null?"Population  "+Village.Population:
                living.Review.Bank+"  ·  Pop. "+Village.Population,17,Ivory);
            float right=x+width-427;
            float start=x+234;
            float unit=(right-start)/5;
            float cursor=start;
            void Stock(int i,string label,string icon,int number,int color)
            {
                float left=cursor;
                // Keep both complete wood labels at 720p, even at 110%.
                float spread=unit*(i switch{0=>.92f,1=>1.30f,2=>1.13f,3=>.88f,_=>.77f});
                cursor+=spread;
                hud.Fill(R(left,y+15,1,44),Ice,.78f);
                float inset=spread>170?17:9;
                float tx=left+inset;
                if(icon!=null)
                {
                    hud.Badge(R(tx,y+15,44,44),icon);
                    tx+=53;
                }
                float span=left+spread-tx-4;
                hud.Text(R(tx,y+9,span,25),label,16,Pale);
                hud.Text(R(tx,y+32,span,34),number.ToString("N0"),22,color,true);
                if(hud.allowInput && R(left,y,spread,BarSize).Contains(hud.pointer))
                    hud.tip= i switch{
                        0=>"Food in storage. Berries still being carried are excluded.",
                        1=>"Available to spend. Reserved wood is already set aside.",
                        2=>"Wood held for construction. Cancellation releases the reservation.",
                        3=>"Gold received through discoveries.",
                        _=>"A key opens a guarded crypt."
                    };
            }
            Stock(0,"Food","Food",Village.food,Sea);
            Stock(1,"Available wood","Wood",Village.wood,Amber);
            Stock(2,"Reserved wood",null,Village.heldWood,Village.heldWood>0?Amber:Ivory);
            Stock(3,"Gold","Gold",Village.gold,Amber);
            Stock(4,"Keys","Key",Village.keys,Ivory);
            float a=right;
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
            if(Village.wagon || p.work==Work.Discovering || p.work==Work.Ready)return WorkerState.Waiting;
            if(p.work==Work.Idle && p.load==0)return WorkerState.Idle;
            if(IsBlocked(p))
            {
                string reason=Village.WaitReason(p);
                return reason=="Waiting for a blueprint" || reason=="Checking the building site" ||
                    reason.StartsWith("Waiting for a ") ? WorkerState.Waiting : WorkerState.Blocked;
            }
            return p.work==Work.Waiting?WorkerState.Waiting:WorkerState.Working;
        }
        static int ShadeOf(WorkerState state) => state switch{
            WorkerState.Idle=>0xc3d1f1,WorkerState.Waiting=>Amber,WorkerState.Blocked=>0xffaa91,_=>Sea
        };
        string ShortActivity(Person p)
        {
            if(p.work==Work.Building)return $"Building shed  ·  {Village.jobs[p.ticket].progress*100/Settlement.BuildUnits}%";
            if(p.work==Work.Hauling && Receiver(p)==null)return "Finding storage";
            if(p.work==Work.Discovering)return "Waiting for choice";
            if(p.work==Work.Idle && p.load==0 && !Village.wagon)return "Awaiting a role";
            if(p.work==Work.Exploring)return "Scouting "+Village.Direction(p.destination).Replace("ern","");
            if(p.work==Work.Planning)return p.load>0?"Finding storage":p.Enrolled?"Joining training":"Planning work";
            if(p.work==Work.SteppingAside)return "Clearing entrance";
            if(p.work==Work.Approach && p.Role==Job.Builder)return "Going to build";
            if(p.work==Work.Hauling && p.load>0 && Receiver(p) is { } depot)return p.load+(p.cargo==Goods.Food?" food":" wood")+" to "+(depot.Camp?"camp":"shed");
            if(p.Role==Job.Builder)
            {
                string wait=Village.WaitReason(p);
                if(wait=="Waiting for a blueprint")return "Waiting for plans";
                if(wait=="Checking the building site")return "Checking site";
            }
            if(StatusOf(p)==WorkerState.Blocked)
            {
                string reason=Village.WaitReason(p);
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
                if(p.Role==Job.Idle)idle++;
            }
            float x=Margin,y=TopY+BarSize+11;
            const float step=67;
            visibleRows=Mathf.Clamp(Mathf.FloorToInt((HudH-y-251-104)/step),1,Mathf.Max(1,live));
            listLimit=Mathf.Max(0,live-visibleRows);
            listStart=Mathf.Clamp(listStart,0,listLimit);
            float width=listLimit>0?308:294;
            float height=rosterFolded?56:104+visibleRows*step;
            hudList=R(x,y,rosterFolded?258:width,height);
            hud.Panel("Roster",hudList);
            hud.Text(R(x+15,y+8,107,38),"Settlers",23,Amber,true,Left,true);
            hud.Text(R(x+124,y+11,81,33),idle+" idle",17,idle>0?Sea:Pale);
            float buttonWidth=rosterFolded?65:66;
            hud.Button("Fold",R(hudList.xMax-buttonWidth-11,y+10,buttonWidth,35),rosterFolded?"Show":"Hide");
            hudScroll=Rect.zero;
            if(rosterFolded)return;

            float cardWidth=width-21-(listLimit>0?14:0);
            float first=y+54;
            int i=0;
            foreach(var p in Village.people)
            {
                if(p.bio.dead)continue;
                int row=i++-listStart;
                if(row<0)continue;
                if(row>=visibleRows)break;
                var r=R(x+10,first+step*row,cardWidth,step-3);
                bool selected=living.SelectedId==p.Id;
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
                Founder(p,R(r.x+9,r.y+7,50,50),selected?Amber:0x9e855a);
                hud.Disk(R(r.x+43,r.y+42,16,16),Night);
                hud.Disk(R(r.x+46,r.y+45,10,10),tone);
                hud.Text(R(tx,r.y+4,59,27),p.Name,18,selected?Sea:Ivory,true);
                string role=DisplayedRole(p);
                hud.Text(R(tx+61,r.y+4,cardWidth-188,27),role,16,Amber);
                hud.Text(R(r.xMax-61,r.y+4,54,27),(p.bio.Level<100?"Lv ":"Lv")+p.bio.Level,16,Pale,false,Right);
                hud.Text(R(tx,r.y+31,r.width-72,26),ShortActivity(p),16,tone);
                if(over)hud.tip=$"{p.Name}   ·   {state}   ·   {Village.Action(p)}";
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

        string DisplayedRole(Person p)=>residents.TryGetValue(p.Id,out var view)?view.role:p.Role.ToString();

        void DockUI()
        {
            var p=living.Selected;
            var b=p.bio;
            float roleStep=hud.U<.80f?106:95;
            float width=868+(roleStep-95)*5;
            const float height=156;
            float x=(HudW-width)*.5f,y=HudH-height-Margin;
            hud.Panel("Selected",R(x,y,width,height));
            Founder(p,R(x+16,y+13,78,78),Amber);
            hud.Text(R(x+105,y+9,140,34),p.Name,24,Amber,true,Left,true);
            hud.Text(R(x+244,y+11,70,30),"Lv "+b.Level,18,Ivory,true,Right);
            hud.Text(R(x+105,y+44,116,27),DisplayedRole(p),18,Sea,true);
            hud.Text(R(x+217,y+44,97,27),b.xp+" XP",16,Ivory,false,Right);
            hud.Meter(R(x+105,y+77,209,9),b.xp%100/100f,Amber);
            bool training=living.TrainingScenario && Village.founded;
            float careerWidth=training?111:hud.U<.86f?193:162;
            float cy=y+100;
            var career=R(x+14,cy,careerWidth,42);
            bool hot=hud.Hot("Career",career);
            hud.Skin(career,hot?"Hover":"Button");
            hud.Badge(R(career.x+7,cy+5,32,32),"Career");
            hud.Text(R(career.x+40,cy,careerWidth-46,42),training?"Career":"Career record",16,Ivory,true,Center);
            hud.Focus("Career",career);
            if(training)hud.Button("Training",R(x+130,cy,99,42),"Training",false,true,16);
            float followLeft=training?233:careerWidth+19;
            hud.Button("Follow",R(x+followLeft,cy,315-followLeft,42),follow?"Unfollow":"Follow",follow,true,16);
            hud.Fill(R(x+328,y+13,1,130),Brass,.7f);
            hud.Button("Deselect",R(x+width-50,y+12,38,36),"×",false,true,23);
            if(!Village.founded)
            {
                hud.Badge(R(x+352,y+36,83,83),"Camp");
                hud.Text(R(x+452,y+36,343,36),"Found the campsite first",21,Amber,true,Left,true);
                hud.Text(R(x+452,y+72,365,55),"Professions become available when the wagon finishes unpacking.",17,Ivory,false,Left,false,true);
                return;
            }
            for(int i=0;i<5;i++)
            {
                string key="Role/"+i;
                var r=R(x+341+i*roleStep,y+12,roleStep-4,94);
                bool selected=(int)p.Role==i && !p.Enrolled;
                bool enabled=!b.commanding;
                bool over=hud.Hot(key,r,enabled);
                hud.Skin(r,!enabled?"Disabled":selected?"Selected":over?"Hover":"Button");
                hud.Badge(R(r.center.x-27,r.y+7,54,54),Tools[i],selected?Night:Brass);
                hud.Text(R(r.x+3,r.y+61,r.width-6,29),JobNames[i],16,selected?Night:Ivory,true,Center);
                if(selected)
                {
                    hud.Outline(R(r.x+1,r.y+1,r.width-2,r.height-2),Amber,2);
                    var c=new Vector2(r.xMax-13,r.y+14);
                    hud.Disk(R(c.x-10,c.y-10,20,20),Night);
                    hud.Line(c+new Vector2(-5,0),c+new Vector2(-1,4),2.6f,Sea);
                    hud.Line(c+new Vector2(-1,4),c+new Vector2(6,-5),2.6f,Sea);
                }
                hud.Focus(key,r);
            }
            var state=StatusOf(p);
            string activity=state==WorkerState.Blocked?"Blocked  ·  "+Village.WaitReason(p):
                p.work==Work.Building?ShortActivity(p):Village.Action(p);
            if(p.load>0 && p.work!=Work.Hauling)activity+="  ·  "+p.load+" "+p.cargo+" carried";
            hud.Disk(R(x+345,y+123,10,10),ShadeOf(state));
            hud.Text(R(x+364,y+110,width-381,36),activity,17,ShadeOf(state),true);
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
            foreach(var store in Village.stores)if(store.active)Marker(Point(w.Pos(store.cell)),7,Amber);
            foreach(var v in residents.Values)Marker(Point(v.body.position),3,0xffffff);
            if(HasPerson){Marker(Point(scout),8,Night);Marker(Point(scout),6,Sea);}
            foreach(int i in Village.KnownSites)
            {
                int cell=w.Site(w.sites[i]);
                if(Village.KnownEncounter(cell)<0)continue;
                var a=Point(w.Pos(cell));
                Marker(a,8,Night);
                Marker(a,5,Village.Guarded(i)?Alert:Amber);
            }
            DrawOrders(true);
            hud.Button("Home",R(x+10,y+195,83,31),Village.wagon?"Wagon":"Camp",false,true,16);
            hud.Button("Surveys",R(x+97,y+195,93,31),"Scouts",false,true,16);
            if(hudMap.Contains(hud.pointer) || hud.Find("Surveys").rect.Contains(hud.pointer) || hud.focus=="Surveys")
                hud.tip="Left-click to pan. Right-click to mark a visit or search. Open Scouts for saved sites and orders.";
        }
    }
}
