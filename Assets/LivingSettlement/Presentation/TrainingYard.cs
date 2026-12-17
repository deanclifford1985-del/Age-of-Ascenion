using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        void ServiceUI(Rect r)
        {
            var p=living.Selected;
            bool grove=Village.nation==Nation.Grove;
            float x=r.x,y=r.y;
            Founder(p,R(x,y,64,64),Amber);
            hud.Text(R(x+78,y,608,33),p.Name+"   ·   "+p.Role+"   ·   Level "+p.bio.Level,21,Ivory,true);
            string status=p.bio.commanding?"Stand down before training":p.work==Work.Discovering?"Resolve the discovery first":
                p.Enrolled?Village.Action(p):p.Military?"Permanent service  ·  Military XP "+p.bio.militaryXP+"  ·  Level "+p.bio.MilitaryLevel:
                Village.DutyLeft(p)>0?Village.DutyNotice(p)+" before training":
                Village.wood+" wood available  ·  "+Village.heldWood+" reserved";
            hud.Text(R(x+78,y+35,611,31),status,17,Sea,true);
            if(p.Enrolled)hud.Meter(R(x,y+73,690,8),p.drillTicks/(float)Village.TrainingTicks,Amber);
            void Row(float top,Job trade,string name)
            {
                Facility facility=Settlement.College(trade);
                hud.Fill(R(x,top,692,1),Ice);
                hud.ModelBadge(R(x,top+21,84,84),facility);
                hud.Text(R(x+100,top+12,354,36),name,22,Amber,true,Left,true);
                hud.Text(R(x+100,top+48,357,33),Settlement.BuildingName(facility)+"   ·   "+Village.Built(facility)+" open",17,Ivory);
                string locked=Village.DutyLeft(p)>0?"Committed  ·  "+Village.DutyClock(p):Village.CourseGate(trade);
                bool active=p.Enrolled && p.course==trade;
                string note=active?p.tuition+" wood held  ·  "+p.drillTicks*100/Village.TrainingTicks+"%":
                    locked!=""?locked:Village.Tuition+" wood  ·  "+Village.rules.trainingSeconds+" seconds";
                hud.Text(R(x+100,top+82,370,33),note,17,locked=="" || active?Sea:Warning,true);
                var slot=R(x+471,top+40,218,48);
                if(active)hud.Button("CancelCourse",slot,"Cancel training");
                else if(p.Role==trade)hud.Text(slot,"Current career",17,Sea,true,Center);
                else hud.Button("Course/"+(int)trade,slot,locked!=""?"Locked":"Train "+trade,false,
                    locked=="" && !p.Enrolled && !p.bio.commanding && p.work!=Work.Discovering);
            }
            Row(y+97,Job.Melee,grove?"Wood Elf Warrior":"Swordsman");
            Row(y+229,Job.Archer,grove?"Dryad":"Longbowman");
            hud.Fill(R(x,y+364,690,1),Ice);
            hud.Text(R(x,y+372,690,46),"Cargo is delivered first. Cancel training for a full wood refund.",17,Pale,false,Left,false,true);
            hud.Text(R(x,y+427,690,36),"Graduation is permanent. Review inheritance before you enroll.",17,Amber);
        }

        void TrainingUI(Rect r)
        {
            if(!Village.practice){ServiceUI(r);return;}
            var p=living.Selected;
            bool grove=Village.nation==Nation.Grove;
            float x=r.x,y=r.y;
            Founder(p,R(x,y,61,61),Amber);
            hud.Text(R(x+78,y,583,32),p.Name+"    ·    "+p.Role+"    ·    Level "+p.bio.Level,20,Ivory,true);
            hud.Text(R(x+78,y+31,582,32),p.bio.xp+" XP      ·      "+p.bio.stars+" command stars",17,Pale);
            bool allowed=!p.bio.commanding && p.work!=Work.Discovering && Village.DutyLeft(p)==0;
            string status=p.bio.commanding?"Stand down before training.":
                p.work==Work.Discovering?"Resolve the discovery first.":
                p.Enrolled?Village.Action(p):p.Military?"Reserve duty is permanent. Choose another class to retrain.":
                Village.DutyLeft(p)>0?Village.DutyNotice(p)+" before training":
                "Choose a career. The trainee finds a place near camp.";
            hud.Text(R(x,y+77,690,40),status,18,Sea,true);
            if(p.Enrolled)hud.Meter(R(x,y+122,690,8),p.drillTicks/(float)Settlement.CourseTicks,Amber);
            void Course(int row,Job role,string title)
            {
                float top=y+147+row*59;
                hud.Text(R(x,top,195,42),title,18,Ivory,true);
                hud.Text(R(x+200,top,243,42),p.bio.training[(int)role]+" XP    ·    "+p.bio.Skill(role)+" skill",17,Pale);
                var slot=R(x+473,top,217,43);
                if(p.Role==role)hud.Text(slot,"Current career",18,Sea,true,Center);
                else if(p.Enrolled && role==p.course)hud.Button("CancelCourse",slot,"Cancel training");
                else hud.Button("Course/"+(int)role,slot,role==Job.Centaur?"Spirit bond":"Train "+role,false,allowed && !p.Enrolled);
            }
            Course(0,Job.Melee,grove?"Wood Elf Warrior":"Swordsman");
            Course(1,Job.Archer,grove?"Dryad":"Longbowman");
            Course(2,Job.Caster,grove?"Druid":"Archmage");
            if(grove)Course(3,Job.Centaur,"Centaur");
            hud.Fill(R(x,y+386,690,1),Brass);
            hud.Text(R(x,y+393,690,35),"Trainees finish deliveries before eight seconds of training at camp.",17,Amber);
            hud.Text(R(x,y+429,690,39),"Practice preserves careers and titles. Combat orders are unavailable.",17,Pale);
        }
    }
}
