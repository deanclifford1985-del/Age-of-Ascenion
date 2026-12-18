using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        void CareerUI(Rect r)
        {
            var p=living.Selected;
            var b=p.bio;
            float x=r.x,y=r.y;
            Founder(p,R(x,y,86,86),Amber);
            bool longName=p.Name.Length>19;
            hud.Text(R(x+102,y,362,longName?60:40),p.Name,longName?18:27,Ivory,true,Left,true,longName);
            hud.Text(R(x+102,y+(longName?61:43),351,31),$"{DisplayedRole(p)}   ·   Level {b.Level}   ·   {b.xp} XP",18,Sea,true);
            hud.Text(R(x+474,y+5,404,30),$"{b.LevelXp} / {Career.XpPerLevel} XP to level {b.Level+1}",17,Pale,false,Right);
            hud.Meter(R(x+476,y+45,402,10),(float)b.LevelXp/Career.XpPerLevel,Amber);
            if(p.Military)
            {
                hud.Button("Gear",R(x+478,y+59,272,39),
                    "Gear  +"+Village.WeaponBonus(p)+" ATK  +"+Village.ArmorBonus(p)+" DEF");
                hud.Button("CareerTab/5",R(x+758,y+59,122,39),"Combat",careerTab==5);
            }
            else hud.Text(R(x+460,y+62,418,30),$"Command rank   {b.stars} / 4 stars",16,Pale,false,Right);
            hud.Button("CareerTab/0",R(x,y+106,138,44),"Overview",careerTab==0);
            hud.Button("CareerTab/4",R(x+145,y+106,199,44),"Current Thought",careerTab==4);
            hud.Button("CareerTab/3",R(x+351,y+106,145,44),"Job skills",careerTab==3);
            hud.Button("CareerTab/1",R(x+503,y+106,179,44),"Career history",careerTab==1);
            hud.Button("CareerTab/2",R(x+689,y+106,191,44),"Hero eligibility",careerTab==2);
            if(careerTab==0)OverviewUI(p,x,y+167);
            else if(careerTab==1)HistoryUI(p,x,y+167);
            else if(careerTab==3)TradeSheet(p,x,y+167);
            else if(careerTab==4)ThoughtUI(p,x,y+167);
            else if(careerTab==5 && p.Military)CombatSheet(p,x,y+167);
            else HeroUI(p,x,y+167);
        }

        void ThoughtUI(Person p,float x,float y)
        {
            var thought=Village.CurrentThought(p);
            hud.Fill(R(x,y+3,880,54),Quiet,.96f);
            hud.Badge(R(x+12,y+10,39,39),"Intelligence",Sea);
            hud.Text(R(x+65,y+5,373,50),p.trait.ToString(),23,Amber,true,Left,true);
            hud.Text(R(x+440,y+5,420,50),p.control+"   ·   "+Village.DutyClock(p)+" commitment",17,Sea,true,Right);
            void Row(int row,string label,string body,int ink)
            {
                float yy=y+74+row*114;
                hud.Fill(R(x,yy+3,3,93),ink,.85f);
                hud.Text(R(x+20,yy+4,197,87),label,20,ink,true,Left,true);
                hud.Text(R(x+218,yy,645,98),body,18,Ivory,false,Left,false,true);
                if(row<2)hud.Fill(R(x+18,yy+104,847,1),Rule);
            }
            Row(0,"Current action",thought.action,Sea);
            Row(1,"Reason",thought.reason,Amber);
            Row(2,"Next action",thought.next,Pale);
        }

        string DestinationFor(Person p)
        {
            if(p.work==Work.Moving)return Village.Tile(p.destination);
            if(p.control==Autonomy.Hold)return "Holding position";
            var store=Receiver(p);
            if(p.load>0)return store!=null?store.Name:"Looking for storage";
            if(p.Enrolled)return "Training yard";
            if(p.work==Work.Building || p.Role==Job.Builder && p.work==Work.Approach)return Village.DisplayName(Village.jobs[p.ticket].facility)+" site";
            if(p.work==Work.Harvesting || p.work==Work.Approach)
                return Village.jobs[p.ticket].type switch
                {
                    SiteType.Berries=>"Berry bushes",SiteType.Crop=>"Farm",
                    SiteType.Deer=>"Deer herd",SiteType.Fish=>"Fishing shore",
                    SiteType.Gold=>"Gold deposit",SiteType.Stone=>"Stone deposit",_=>"Timber stand"
                };
            if(p.work==Work.Exploring)return Village.Direction(p.destination)+" frontier";
            if(p.work==Work.Returning)return Village.HomeName;
            if(p.work==Work.Discovering)return "Discovery site";
            return "No active trip";
        }

        void OverviewUI(Person p,float x,float y)
        {
            var b=p.bio;
            hud.Text(R(x,y,463,34),"Attributes",22,Amber,true,Left,true);
            void Attribute(int i,string name,int value)
            {
                float left=x+(i%2)*230, top=y+46+(i/2)*75;
                hud.Badge(R(left,top,56,56),name);
                hud.Text(R(left+64,top,121,33),name,16,Ivory);
                hud.Text(R(left+183,top,35,33),value.ToString(),18,Sea,true,Right);
                hud.Meter(R(left+65,top+39,153,7),value/100f,Sea);
            }
            Attribute(0,"Strength",b.strength);Attribute(1,"Agility",b.agility);
            Attribute(2,"Intelligence",b.intelligence);Attribute(3,"Wisdom",b.wisdom);
            Attribute(4,"Leadership",b.leadership);Attribute(5,"Potential",b.potential);
            Attribute(6,"Constitution",b.constitution);Attribute(7,"Loyalty",b.loyalty);
            hud.Text(R(x+1,y+351,210,36),"Dexterity    "+b.dexterity,17,Pale);
            hud.Text(R(x+230,y+351,223,36),"Willpower    "+b.willpower,17,Pale);
            hud.Fill(R(x+467,y+6,1,398),Ice);
            float col=x+488;
            hud.Text(R(col,y,390,34),"Effective job skill",22,Amber,true,Left,true);
            for(int j=1;j<Trades.Length;j++)
            {
                var job=Trades[j];
                float top=y+42+43*(j-1);
                TradeIcon(R(col,top+1,36,36),job);
                hud.Text(R(col+47,top,125,26),Career.Profession(job),17,Ivory,true);
                hud.Text(R(col+172,top,110,26),b.training[(int)job]+" XP",16,Pale,false,Right);
                int value=Village.JobSkill(p,job);
                hud.Text(R(col+283,top,105,26),ScoreLabel(value),17,Sea,true,Right);
                hud.Meter(R(col+47,top+29,340,5),value/100f,Sea);
                string key="Skill/"+(int)job;
                var row=R(col,top,388,40);
                if(hud.Hot(key,row))hud.tip=SkillHint(p,job);
                hud.Focus(key,row);
            }
            hud.Fill(R(col,y+307,388,1),Ice);
            hud.Text(R(col,y+312,388,48),Village.Action(p),17,ShadeOf(StatusOf(p)),true,Left,false,true);
            hud.Text(R(col,y+364,388,29),"Destination    "+DestinationFor(p),17,Ivory);
            hud.Text(R(col,y+395,388,29),"Cargo    "+(p.load>0?$"{p.load} {p.cargo}":"Empty"),17,Ivory);
        }

        void HistoryUI(Person p,float x,float y)
        {
            var b=p.bio;
            hud.Text(R(x,y,410,36),"Career history",23,Amber,true,Left,true);
            int pages=Mathf.Max(1,(b.history.Count+5)/6);
            historyPage=Mathf.Clamp(historyPage,0,pages-1);
            for(int i=0;i<6;i++)
            {
                int j=b.history.Count-historyPage*6-1-i;
                if(j<0)break;
                var role=b.history[j];
                float top=y+47+i*53;
                hud.Fill(R(x,top,429,49),i%2==0?Denim:Night,.87f);
                int id=(int)role;
                TradeIcon(R(x+8,top+4,41,41),(Job)id);
                hud.Text(R(x+62,top,157,49),role.ToString(),18,Ivory,true);
                hud.Text(R(x+200,top,214,49),j==b.history.Count-1?"Current role":j==0?"First role":"Assignment "+(j+1),17,j==b.history.Count-1?Sea:Pale,false,Right);
            }
            Pager("History",x+216,y+380,historyPage,pages);
            float col=x+465;
            hud.Text(R(col,y,415,38),"Lifetime accomplishments",23,Amber,true,Left,true);
            void Total(int row,string label,int count)
            {
                float top=y+48+row*36;
                hud.Text(R(col,top,318,38),label,17,Pale);
                hud.Text(R(col+316,top,90,38),count.ToString("N0"),20,Ivory,true,Right);
                hud.Fill(R(col,top+35,408,1),Ice,.72f);
            }
            Total(0,"Completed deliveries",p.trips);
            Total(1,"Wood delivered",p.lifetimeWood);
            Total(2,"Food delivered",p.lifetimeFood);
            Total(3,"Discovery types resolved",b.Count(Deed.Discovery));
            Total(4,"Objectives secured",b.Count(Deed.Objective));
            Total(5,"Allies saved",b.Count(Deed.Save));
            Total(6,"Stone delivered",p.lifetimeStone);
            Total(7,"Gold delivered",p.lifetimeGold);
            if(b.InheritanceApplied)
            {
                hud.Button("Graduation",R(col,y+355,407,52),"Graduation record    ·    +"+b.graduation.Total+" inherited");
                return;
            }
            hud.Text(R(col,y+343,407,75),b.stars>=4?"Highest command rank reached.":
                !p.Military?"Military experience is required for command.":
                b.CanPromote?"Eligible for the next command star.":
                $"Next star requires service level {b.CommandLevel} and Leadership {b.CommandLeadership}"+
                (b.CommandObjectives>0?$" with {b.CommandObjectives} objectives.":"."),17,Pale,false,Left,false,true);
        }

        static string PathGoal(Hero h,Career b) => h switch
        {
            Hero.Mira=>$"Scout, Harvester or Builder. Resolve three discovery types ({b.Count(Deed.Discovery)}/3).",
            Hero.Michael=>$"Save five allies ({b.Count(Deed.Save)}/5) across two defenses ({b.Count(Deed.Objective)}/2).",
            Hero.Elara=>"Serve in melee or command and hold a contested site for 30 seconds.",
            Hero.Orin=>$"Train as a caster and interrupt two casts ({b.Count(Deed.Interrupt)}/2).",
            Hero.Thorn=>$"Serve as Centaur or General. Escort three civilians ({b.Count(Deed.Escort)}/3).",
            Hero.Ilyon=>$"Train as a caster and repel two attacks ({b.Count(Deed.ProtectGrove)}/2).",
            _=>""
        };
        void HeroUI(Person p,float x,float y)
        {
            var b=p.bio;
            var council=Village.council;
            Hero h=b.title!=Hero.None?b.title:b.offer!=Hero.None?b.offer:b.preference;
            bool legend=Council.Legendary(h);
            hud.Badge(R(x,y+1,64,64),legend?"Crown":"Leadership",Amber);
            hud.Text(R(x+78,y,521,36),Council.Name(h),25,Amber,true,Left,true);
            hud.Text(R(x+78,y+35,521,32),legend?"Legendary Hero":"Epic Hero",18,Ivory);
            if(b.title!=Hero.None)
            {
                hud.Text(R(x,y+103,870,69),"Title accepted. "+b.name+" keeps their career, skills and accomplishments.",20,Sea,true,Left,false,true);
                return;
            }
            if(b.offer!=Hero.None)
            {
                hud.Text(R(x,y+103,870,70),"A title has been offered. Your career and professional skills will carry forward.",20,Sea,true,Left,false,true);
                hud.Button("Accept",R(x,y+227,235,51),"Accept title",true);
                hud.Button("Decline",R(x+250,y+227,190,51),"Decline");
                return;
            }
            var paths=Council.Paths(Village.nation);
            var nextPath=paths[(System.Array.IndexOf(paths,h)+1)%paths.Length];
            var pathBox=R(x+609,y+9,271,45);
            hud.Button("NextPath",pathBox,Council.Legendary(nextPath)?"Next path  ·  Legendary":"Next path  ·  Epic");
            if(pathBox.Contains(hud.pointer))hud.tip="Change preferred title to "+Council.Name(nextPath)+".";
            float column=0;
            void Condition(string label,int value,int goal)
            {
                float at=x+column;
                int tint=value>=goal?Sea:Amber;
                hud.Text(R(at,y+92,138,33),label,18,Ivory,true);
                hud.Text(R(at+141,y+92,123,33),value+" / "+goal,19,tint,true,Right);
                hud.Meter(R(at,y+131,264,10),(float)value/goal,tint);
                column+=303;
            }
            Condition("Level",b.Level,legend?10:5);
            Condition("Practice",b.EligibilitySkill,legend?60:35);
            Condition("Potential",b.potential,legend?55:30);
            hud.Text(R(x,y+160,880,55),PathGoal(h,b),18,Ivory,false,Left,false,true);
            string reason=council.Requirement(b,h);
            int threshold=(b.Level/5+1)*5;
            bool spent=!council.ranked && threshold>20 && b.earned.Count==0;
            string next=council.ranked?"Ranked checks use the team meter.":spent?"All level checks spent":
                b.earned.Count>0?"A check is pending":"Next check at level "+threshold;
            string verdict=reason!=""?reason:spent?"No checks left":b.nominated?"Requirements met  ·  Nominated":"Ready to nominate";
            hud.Text(R(x,y+221,880,38),verdict,20,reason=="" && !spent?Sea:Warning,true);
            string odds=reason=="" && !spent?"    ·    Current chance "+(council.Chance(b,h)/100f).ToString("F2")+"%":"";
            hud.Text(R(x,y+263,880,35),next+odds,18,Pale);
            hud.Fill(R(x,y+313,880,1),Ice);
            int total=0;
            foreach(var other in Village.people)if(other.bio.nominated)total++;
            hud.Text(R(x,y+333,555,36),$"Nominations   {total} / 3      ·      Luck {council.luck}      ·      Development {council.development}",17,Ivory);
            hud.Text(R(x,y+372,570,50),living.Feedback!=""?living.Feedback:
                "Nomination lets the council check this path when eligible.",16,Pale,false,Left,false,true);
            hud.Button("Nominate",R(x+624,y+347,256,50),b.nominated?"Withdraw nomination":"Nominate",b.nominated);
        }

        void CareerCommand(string key,int n)
        {
            if(!HasPerson)return;
            var p=living.Selected;
            var b=p.bio;
            var council=Village.council;
            switch(key)
            {
                case "CareerTab":careerTab=n;break;
                case "History":historyPage=n;break;
                case "Nominate":
                    if(!council.Nominate(b,!b.nominated,Village.people))living.Notice("Up to three nominees per settlement.");
                    break;
                case "NextPath":
                    var paths=Council.Paths(Village.nation);
                    b.preference=paths[(System.Array.IndexOf(paths,b.preference)+1)%paths.Length];
                    break;
                case "Accept":case "Decline":
                    if(b.offer!=Hero.None)council.Resolve(b,key=="Accept");
                    break;
                case "Graduation":if(b.InheritanceApplied)ShowPromotion(p,b.graduation.course,false,true);break;
                case "CancelCourse":Village.CancelCourse(p.Id);break;
                case "Course":
                    ShowPromotion(p,(Job)n,false);
                    break;
            }
        }
    }
}
