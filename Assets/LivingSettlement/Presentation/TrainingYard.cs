using Ascension.Settlers;
using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        void TrainingUI(float x,float y)
        {
            Person p=living.Selected;
            bool grove=Village.nation==Nation.Grove;
            TextAt(x,y,430,p.Name+"    /    Training yard",18,Gold,true);
            TextAt(x,y+36,545,$"#{p.Id:00}   •   {p.Role}   •   Lv {p.bio.Level}   •   {p.bio.xp} XP   •   {p.bio.stars} command stars",15,Cream);
            Bar(new Rect(x,y+71,550,1),Rule);
            string status=p.bio.commanding?"Stand down before training."
                : p.work==Work.Discovering?"Resolve the discovery first."
                : p.Enrolled ? Village.Action(p)
                : p.Military?"Serving in reserve. Choose a civilian role to return."
                : "Choose a career. The trainee finds a place near camp.";
            TextAt(x,y+81,550,status,15,Aqua,true);
            if(p.Enrolled)Meter(x,y+113,550,p.drillTicks/(float)Settlement.CourseTicks,Gold);
            void Course(int row,Job course,string title)
            {
                float top=y+130+56*row;
                TextAt(x,top,164,title,15,Cream,true);
                TextAt(x+172,top,179,p.bio.training[(int)course]+" XP    /    "+p.bio.Skill(course)+" skill",14,Muted);
                if(p.Role==course) TextAt(x+381,top,154,"Current career",14,Jade,true);
                else if(p.Enrolled)
                {
                    if(p.course==course && Button(new Rect(x+369,top-5,180,34),"Cancel training"))
                        Village.CancelCourse(p.Id);
                }
                else if(!p.bio.commanding && p.work!=Work.Discovering &&
                    Button(new Rect(x+369,top-5,180,34),course==Job.Centaur?"Spirit bond":"Train "+course))
                {
                    if(!Village.BeginCourse(p.Id,course,course==Job.Centaur))living.Notice("Training unavailable");
                }
            }
            Course(0,Job.Melee,grove?"Wood Elf Warrior":"Swordsman");
            Course(1,Job.Archer,grove?"Dryad":"Longbowman");
            Course(2,Job.Caster,grove?"Druid":"Archmage");
            if(grove)Course(3,Job.Centaur,"Centaur");
            Bar(new Rect(x,y+356,550,1),Rule);
            TextAt(x,y+373,548,"PRACTICE SCENARIO",13,Gold,true);
            TextAt(x,y+401,545,"Trainees finish deliveries first. Each course takes 8 seconds at camp.",14,Cream);
            TextAt(x,y+428,545,"Your people keep their skills and titles. Practice grants no XP or stars.",14,Muted);
            TextAt(x,y+455,545,"Combat and field orders are unavailable.",14,Muted);
        }
    }
}
