using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        Inheritance forecast;
        Job courseChoice;
        int promotionFrame=-1;
        bool amended,reviewRecord;
        string courseNote="";

        void ClearPromotion()
        {
            forecast=null;
            living.PromotionOpen=false;
            courseNote="";
            courseChoice=Job.Idle;
            promotionFrame=-1;
            amended=reviewRecord=false;
        }

        void ShowPromotion(Person p,Job target,bool changed,bool review=false)
        {
            if(p==null || p.bio.dead)return;
            OpenSheet(Sheet.Promotion);
            living.PromotionOpen=true;
            hidePanels=false;
            promotionFrame=Time.frameCount;
            courseChoice=target;
            amended=changed;
            reviewRecord=review;
            courseNote="";
            forecast=review?p.bio.graduation:Inheritance.Preview(p.bio);
        }

        void SyncPromotion()
        {
            if(ReportActive)return;
            if(sheet==Sheet.Promotion)
            {
                var trainee=forecast==null?null:Village.Find(forecast.person);
                if(trainee==null || trainee.bio.dead || amended && !trainee.confirmService)
                    OpenSheet(Sheet.Closed);
                else return;
            }
            // Only a changed award can interrupt an enrolled resident.
            // This intentionally leaves the player's existing selection alone.
            var candidate=Village.PendingApproval;
            if(candidate!=null)ShowPromotion(candidate,candidate.course,true);
        }

        void CancelPromotion()
        {
            var page=reviewRecord?Sheet.Career:amended?Sheet.Closed:Sheet.Training;
            if(amended && forecast!=null && Village.CancelCourse(forecast.person))
                living.Notice("Training cancelled. Reserved tuition returned.");
            OpenSheet(page);
            if(page==Sheet.Career)careerTab=1;
        }

        void SubmitPromotion()
        {
            if(forecast==null || reviewRecord)return;
            var p=Village.Find(forecast.person);
            if(p==null || p.bio.dead){OpenSheet(Sheet.Closed);return;}
            bool accepted=amended?Village.ConfirmService(p.Id,forecast):Village.Enroll(p.Id,courseChoice,forecast);
            if(!accepted)
            {
                var gate=Village.CourseGate(courseChoice);
                forecast=Inheritance.Preview(p.bio);
                courseNote=!amended && gate!=""?gate:"Check the updated offer and route before confirming.";
                hud.ClearInput();
                return;
            }
            string note=p.Name+(amended?"   ·   Training resumed":"   ·   Enrolled")+
                (p.tuition>0?"   ·   "+p.tuition+" wood reserved":"");
            OpenSheet(Village.practice && HasPerson && living.SelectedId==p.Id?Sheet.Training:Sheet.Closed);
            living.Notice(note);
        }

        void PromotionUI()
        {
            var q=forecast;
            var p=Village.Find(q.person);
            var b=p.bio;
            bool returning=p.Military && !reviewRecord;
            const float width=1048,height=744;
            float left=(HudW-width)*.5f, top=(HudH-height)*.5f;
            dialogBounds=R(left,top,width,height);
            hud.Panel("Dialog",dialogBounds);
            float x=left+28,y=top+17;
            float divider=x+459,right=divider+26;
            const float content=width-56,skills=434,stats=507;
            int tuition=reviewRecord?q.tuition:amended?p.tuition:Village.Tuition;
            int seconds=(Village.TrainingTicks-(amended?p.drillTicks:0)+9)/10;
            Founder(p,R(x,y,80,80),Amber);
            hud.Text(R(x+94,y,395,42),p.Name,27,Ivory,true,Left,true);
            string profession=reviewRecord?Career.Profession(b.history[q.historyLength-1]):Career.Profession(p.Role);
            hud.Text(R(x+94,y+40,395,36),profession+"   ·   Level "+(1+q.xp/Career.XpPerLevel),19,Sea,true);
            string course=courseChoice switch { Job.Archer=>"Archery",Job.Melee=>"Melee",Job.Centaur=>"Spirit bond",_=>"Caster" };
            string title=reviewRecord?"Graduation record":amended?"Updated inheritance":returning?"Change military class":"Career Inheritance";
            hud.Text(R(x+482,y,510,42),title,27,Amber,true,Right,true);
            string price=tuition==0?"Free practice":tuition+" wood"+(amended?" held":"");
            string timing=reviewRecord?"Graduated at "+(q.tick/600)+":"+((q.tick/10)%60).ToString("00"):
                seconds+" s"+(amended?" remaining":" drill");
            hud.Text(R(x+472,y+41,520,35),course+"   ·   "+price+"   ·   "+timing,18,Pale,true,Right);
            y+=90;
            hud.Fill(R(x,y,content,1.5f),Brass,.85f);
            hud.Fill(R(divider,y+16,1.5f,390),Ice,.88f);
            hud.Text(R(x,y+10,231,42),"Civilian skills",22,Amber,true,Left,true);
            hud.Text(R(x+232,y+12,105,39),"Earned",16,Pale,true,Center);
            hud.Text(R(x+339,y+12,95,39),"Used",16,Sea,true,Center);
            for(int i=0;i<Inheritance.Trades.Length;i++)
            {
                var role=Inheritance.Trades[i];
                int points=Career.FoodMethod(role)?b.MethodPractice(role):b.Skill(role);
                float at=y+59+i*39;
                hud.Fill(R(x,at,skills,37),i%2==0?Denim:Night,.77f);
                hud.Text(R(x+12,at,199,37),Career.SkillLabel(role),17,Ivory);
                hud.Text(R(x+232,at,105,37),points.ToString(),18,Pale,false,Center);
                hud.Text(R(x+339,at,95,37),q.earned[i].ToString(),18,q.earned[i]>0?Sea:Ice,true,Center);
                if(q.earned[i]>0)hud.Meter(R(x+11,at+33,191,3),q.earned[i]/100f,Sea);
            }
            hud.Text(R(x,y+372,skills,43),"Harvesting "+b.Skill(Job.Harvester)+"   ·   methods count once",16,Pale);
            hud.Text(R(right,y+10,197,42),"Attributes",22,Amber,true,Left,true);
            hud.Text(R(right+204,y+12,95,39),"Before",16,Pale,true,Center);
            hud.Text(R(right+303,y+12,95,39),"Bonus",16,Sea,true,Center);
            hud.Text(R(right+402,y+12,100,39),"After",16,Amber,true,Center);
            for(int i=0;i<Inheritance.Names.Length;i++)
            {
                float at=y+59+i*42;
                hud.Fill(R(right,at,stats,40),i%2==0?Denim:Night,.77f);
                hud.Text(R(right+12,at,189,40),Inheritance.Names[i],17,Ivory);
                hud.Text(R(right+204,at,95,40),q.before[i].ToString(),18,Pale,false,Center);
                hud.Text(R(right+303,at,95,40),q.bonus[i]==0?"—":"+"+q.bonus[i],18,q.bonus[i]==0?Ice:Sea,true,Center);
                hud.Text(R(right+402,at,100,40),q.After(i).ToString(),18,Amber,true,Center);
            }
            hud.Text(R(right,y+309,stats,37),"Leadership "+q.before[6]+"   ·   Willpower "+q.before[7]+"   ·   Loyalty "+b.loyalty,16,Pale);
            hud.Text(R(right,y+341,stats,33),"Potential "+q.before[8]+"   ·   These four stay unchanged",16,Pale);
            hud.Text(R(right,y+372,stats,43),"Total inherited    +"+q.Total+" / 45",19,Sea,true,Right);

            y+=418;
            hud.Fill(R(x,y,content,1.5f),Brass,.84f);
            if(reviewRecord)
            {
                hud.Text(R(x,y+14,content,47),"Civilian XP   "+q.xp+"        ·        Military XP   "+b.militaryXP+
                    "        ·        Service level   "+b.MilitaryLevel,21,Sea,true,Center);
                hud.Text(R(x,y+60,content,53),"Permanent service. Class changes, titles and command appointments keep this award.",17,Ivory,false,Center,false,true);
                hud.Button("CancelPromotion",R(x+content-206,y+143,206,49),"Back to career");
                return;
            }
            string people=returning?"Permanent service":"Others in this role   "+Village.WorkersLeft(p);
            hud.Text(R(x,y+8,412,42),people,18,Ivory,true);
            hud.Text(R(x+414,y+8,578,42),"Est. output lost   "+Village.EstimatedLoss(p),18,Ivory,true,Right);
            string note=courseNote!=""?courseNote:amended?"The award changed after work was credited. Confirm the new values or cancel for a full refund.":
                returning?"Changing class keeps military experience. Inheritance is awarded only at the first graduation.":
                p.load>0?"Cargo is delivered first. You will be asked again if the bonus changes.":
                b.legacyCareer?"Only practice earned after migration counts. The original attributes and skills are preserved.":
                "Estimates use the last minute of deliveries and require at least two loads.";
            hud.Text(R(x,y+46,content,56),note,17,amended || courseNote!=""?Warning:Pale,false,Left,false,true);
            hud.Fill(R(x,y+105,content,2),Ice);
            hud.Text(R(x,y+115,539,78),returning?"Military service is permanent. Civilian work remains closed.":
                "Permanent military service. After graduation this person cannot return to civilian work.",18,Warning,true,Left,false,true);
            hud.Button("CancelPromotion",R(x+550,y+127,155,56),"Cancel",false,true,19);
            hud.Button("BeginTraining",R(x+717,y+127,275,56),amended?"Confirm Training":"Begin Training",true,true,19);
            if(promotionFrame==Time.frameCount)hud.focus="CancelPromotion";
        }
    }
}
