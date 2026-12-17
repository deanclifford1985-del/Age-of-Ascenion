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
            hud.Text(R(x+474,y+5,404,30),$"{b.xp%100} / 100 XP to level {b.Level+1}",17,Pale,false,Right);
            hud.Meter(R(x+476,y+45,402,10),b.xp%100/100f,Amber);
            hud.Text(R(x+460,y+62,418,30),$"Command rank   {b.stars} / 4 stars",16,Pale,false,Right);
            hud.Button("CareerTab/0",R(x,y+106,280,44),"Overview",careerTab==0);
            hud.Button("CareerTab/1",R(x+290,y+106,292,44),"Career history",careerTab==1);
            hud.Button("CareerTab/2",R(x+592,y+106,288,44),"Hero eligibility",careerTab==2);
            if(careerTab==0)OverviewUI(p,x,y+167);
            else if(careerTab==1)HistoryUI(p,x,y+167);
            else HeroUI(p,x,y+167);
        }

        string DestinationFor(Person p)
        {
            var store=Receiver(p);
            if(p.load>0)return store!=null?store.Name:"Looking for storage";
            if(p.Enrolled)return "Training yard";
            if(p.work==Work.Building || p.Role==Job.Builder && p.work==Work.Approach)return "Lumber Shed site";
            if(p.work==Work.Harvesting || p.work==Work.Approach)
                return p.Role==Job.Gatherer?"Berry bushes":"Timber stand";
            if(p.work==Work.Exploring)return Village.Direction(p.destination)+" frontier";
            if(p.work==Work.Returning)return "Campsite";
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
            hud.Text(R(col,y,390,34),"Profession proficiency",22,Amber,true,Left,true);
            for(int i=1;i<=4;i++)
            {
                float top=y+42+49*(i-1);
                hud.Badge(R(col,top+1,40,40),Tools[i]);
                hud.Text(R(col+51,top,115,27),JobNames[i],17,Ivory,true);
                hud.Text(R(col+160,top,122,27),b.training[i]+" XP",16,Pale,false,Right);
                hud.Text(R(col+283,top,105,27),b.Skill((Job)i)+" / 100",17,Sea,true,Right);
                hud.Meter(R(col+51,top+32,336,6),b.Skill((Job)i)/100f,Sea);
            }
            hud.Fill(R(col,y+250,388,1),Ice);
            hud.Text(R(col,y+263,388,48),Village.Action(p),18,ShadeOf(StatusOf(p)),true,Left,false,true);
            hud.Text(R(col,y+316,388,32),"Destination    "+DestinationFor(p),17,Ivory);
            hud.Text(R(col,y+350,388,32),"Cargo    "+(p.load>0?$"{p.load} {p.cargo}":"Empty"),17,Ivory);
            hud.Text(R(col,y+385,388,44),IsBlocked(p)?"Waiting for conditions to change.":
                p.Role==Job.Idle?"Ready for assignment.":"Outfit stage   "+Stage[VisualRank(p)],16,Pale,false,Left,false,true);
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
                hud.Badge(R(x+8,top+4,41,41),id<=4?Tools[id]:"Career");
                hud.Text(R(x+62,top,157,49),role.ToString(),18,Ivory,true);
                hud.Text(R(x+200,top,214,49),j==b.history.Count-1?"Current role":j==0?"First role":"Assignment "+(j+1),17,j==b.history.Count-1?Sea:Pale,false,Right);
            }
            Pager("History",x+216,y+380,historyPage,pages);
            float col=x+465;
            hud.Text(R(col,y,415,38),"Lifetime accomplishments",23,Amber,true,Left,true);
            void Total(int row,string label,int count)
            {
                float top=y+48+row*47;
                hud.Text(R(col,top,318,38),label,17,Pale);
                hud.Text(R(col+316,top,90,38),count.ToString("N0"),20,Ivory,true,Right);
                hud.Fill(R(col,top+41,408,1),Ice,.72f);
            }
            Total(0,"Completed deliveries",p.trips);
            Total(1,"Wood delivered",p.lifetimeWood);
            Total(2,"Food delivered",p.lifetimeFood);
            Total(3,"Discovery types resolved",b.Count(Deed.Discovery));
            Total(4,"Objectives secured",b.Count(Deed.Objective));
            Total(5,"Allies saved",b.Count(Deed.Save));
            hud.Text(R(col,y+343,407,75),b.stars>=4?"Highest command rank reached.":
                b.CanPromote?"Eligible for the next command star.":
                $"Next star requires level {b.CommandLevel} and Leadership {b.CommandLeadership}"+
                (b.CommandObjectives>0?$" with {b.CommandObjectives} objectives.":"."),17,Pale,false,Left,false,true);
        }

        static string PathGoal(Hero h,Career b) => h switch
        {
            Hero.Mira=>$"Scout, Gatherer, Builder or Fisher. Resolve three discovery types ({b.Count(Deed.Discovery)}/3).",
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
            Condition("Current skill",b.SkillNow,legend?60:35);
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
                case "CancelCourse":if(living.TrainingScenario)Village.CancelCourse(p.Id);break;
                case "Course":
                    if(living.TrainingScenario && !Village.BeginCourse(p.Id,(Job)n,(Job)n==Job.Centaur))
                        living.Notice("Training unavailable.");
                    break;
            }
        }
    }
}
