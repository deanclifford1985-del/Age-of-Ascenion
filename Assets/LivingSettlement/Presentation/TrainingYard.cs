using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        void TrainingUI(Rect r)
        {
            var p=living.Selected;
            bool grove=Village.nation==Nation.Grove;
            float x=r.x,y=r.y;
            Founder(p,R(x,y,61,61),Amber);
            hud.Text(R(x+78,y,583,32),p.Name+"    ·    "+p.Role+"    ·    Level "+p.bio.Level,20,Ivory,true);
            hud.Text(R(x+78,y+31,582,32),p.bio.xp+" XP      ·      "+p.bio.stars+" command stars",17,Pale);
            bool allowed=!p.bio.commanding && p.work!=Work.Discovering;
            string status=p.bio.commanding?"Stand down before training.":
                p.work==Work.Discovering?"Resolve the discovery first.":
                p.Enrolled?Village.Action(p):p.Military?"On reserve duty. Assign a civilian role to return.":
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
