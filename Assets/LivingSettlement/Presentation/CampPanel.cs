using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        Rect homeTag;
        string seenIntake="";
        void InspectCamp()
        {
            if(!Village.founded || Village.wagon)return;
            ClearSelection();
            OpenSheet(Sheet.Camp);
        }

        void CampButton(float x,float y)
        {
            bool active=Village.order.Active;
            var r=R(x,y-60,189,53);
            hud.panels.Add(new Target("Camp",r));
            bool hot=hud.Hot("Camp",r);
            hud.Skin(r,sheet==Sheet.Camp?"Selected":hot?"Hover":"Button");
            hud.Badge(R(x+10,r.y+6,41,41),"Camp",active?Sea:Amber);
            string caption=Village.HomeTier==1?"Camp":"Keep";
            int tint=sheet==Sheet.Camp?Night:Ivory;
            if(!active)hud.Text(R(x+53,r.y,126,52),caption,19,tint,true,Center,true);
            else
            {
                bool locked=Village.arrivalIssue!="";
                string next=locked?"Blocked":((Village.order.duration-Village.order.progress+9)/10)+"s";
                hud.Text(R(x+54,r.y+3,128,31),caption+" · "+next,16,locked?Warning:tint,true,Center);
                hud.Meter(R(x+61,r.y+36,113,7),Village.order.progress/(float)Village.order.duration,locked?Warning:Sea);
            }
            if(hot)hud.tip=active?$"{Village.order.name}   ·   "+(Village.arrivalIssue==""?"One bed reserved":Village.arrivalIssue):
                Village.HomeName+"   ·   Recruit a settler and review upgrades.";
            hud.Focus("Camp",r);
        }

        string RecruitRequest=>Village.order.Active?"CancelRecruit/"+Village.order.key:"Recruit/"+Village.HomeTier;
        void ChangeAdmission(bool cancel)
        {
            if(sheet!=Sheet.Camp || cancel!=Village.order.Active)return;
            if(!Confirm(RecruitRequest))return;
            if(cancel)Village.CancelRecruit(Village.order.key);
            else Village.Recruit();
        }

        void CampUI(Rect r)
        {
            float x=r.x,y=r.y;
            var q=Village.Quote;
            var pending=Village.order;
            bool held=pending.Active;
            bool prompt=confirmation==RecruitRequest;
            int price=held?pending.gold:q.priceGold;
            int provisions=held?pending.food:q.priceFood;
            int duration=held?pending.duration:q.duration;
            int extra=held?0:1;
            string name=held?pending.name:q.name;
            hud.Fill(R(x+462,y+3,1,479),Brass,.8f);
            hud.Text(R(x,y,439,39),held?"Recruitment in progress":"Recruit a settler",24,Amber,true,Left,true);
            hud.Badge(R(x+1,y+47,48,48),"Potential",Sea);
            hud.Text(R(x+61,y+44,365,30),name+"   ·   Potential "+q.potential,20,Ivory,true);
            hud.Text(R(x+61,y+75,371,27),held?"One bed reserved":"Arrives idle in "+(duration/10)+" seconds",17,Pale);

            void Fact(int i,string label,string value,bool ok=true)
            {
                float top=y+110+i*37;
                hud.Text(R(x,top,196,34),label,17,Pale);
                hud.Text(R(x+199,top,239,34),value,17,ok?Ivory:Warning,true,Right);
            }
            Fact(0,held?"Reserved":"Payment",price+" gold + "+provisions+" food");
            Fact(1,"Spendable",Village.gold+" gold · "+Village.food+" food");
            Fact(2,"Food needed",held?q.reserve+" at arrival":q.required+" incl. "+q.reserve+" buffer",
                Village.food>=(held?q.reserve:q.required));
            Fact(3,"Demand after",q.demand+" food/min");
            Fact(4,"Beds after",Mathf.Max(0,Village.FreeBeds-extra)+" of "+Village.Capacity+" free",Village.FreeBeds>=extra);
            Fact(5,"Residents",Village.Population+" now · "+(Village.Population+1)+" after");
            string action=held?"Cancel and refund":"Recruit settler";
            if(held)
            {
                hud.Meter(R(x+2,y+341,432,10),(float)pending.progress/duration,Sea);
                string info=Village.arrivalIssue!=""?Village.arrivalIssue:
                    (living.Rate==0?"Paused   ·   ":"")+((duration-pending.progress+9)/10)+" seconds left";
                hud.Text(R(x,y+363,437,41),info,18,Village.arrivalIssue!=""?Warning:Sea,true,Center);
            }
            else
            {
                string info=q.Allowed?"The food buffer remains available for meals.":q.reason;
                hud.Text(R(x,y+337,438,66),info,18,q.Allowed?Sea:Alert,true,Center,false,true);
            }
            if(prompt)action=held?"Confirm refund":"Confirm "+price+" gold + "+provisions+" food";
            hud.Button(held?"CancelRecruit":"Recruit",R(x,y+419,437,54),action,prompt,held||q.Allowed,18);
            CampGrowthUI(x+489,y);
        }

        void CampGrowthUI(float x,float y)
        {
            var terms=Village.rules.growth;
            hud.Text(R(x,y,398,39),"Settlement",24,Amber,true,Left,true);
            hud.Text(R(x,y+58,398,69),Village.HomeName+" · "+Village.Population+" residents",19,Ivory,true,Left,false,true);
            hud.Text(R(x,y+153,398,77),"At the "+Village.UpgradeName+", a new settler costs "+
                terms.gold[1]+" gold and "+terms.food[1]+" food.",18,Pale,false,Left,false,true);
            hud.Text(R(x,y+255,398,77),"An existing order keeps the price you confirmed.",18,Pale,false,Left,false,true);
        }
    }
}
