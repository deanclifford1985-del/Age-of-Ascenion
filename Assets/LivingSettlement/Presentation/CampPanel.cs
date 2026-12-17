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
            string caption=Village.HomeTier==1?"Camp":Village.nation==Nation.Grove?(active?"Grove":"Sanctuary"):"Keep";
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

        string UpgradeRequest=>Village.UpgradeSite is Ticket site?"CancelUpgrade/"+site.id:"Upgrade/"+Village.HomeTier;
        void RequestUpgrade(bool cancel)
        {
            var site=Village.UpgradeSite;
            if(sheet!=Sheet.Camp || cancel!=(site!=null) || site?.complete==true || !Confirm(UpgradeRequest))return;
            if(cancel)
            {
                int cost=site.paid;
                if(Village.CancelProject(site.id))living.Notice("Upgrade cancelled  ·  "+cost+" wood returned");
            }
            else if(Village.StartUpgrade())
            {
                projectIndex=Village.projects.Count-1;
                living.Notice(Village.UpgradeName+" upgrade reserved");
            }
        }

        void CampGrowthUI(float x,float y)
        {
            const int wide=398;
            var terms=Village.rules.growth;
            var site=Village.UpgradeSite;
            bool ready=site?.complete==true,busy=site?.Open==true;
            bool prompt=confirmation==UpgradeRequest;
            int kinds=Village.DistinctWorks;
            bool house=Village.Earned(Facility.Cottage);
            string title=Village.UpgradeName;
            hud.Text(R(x,y,wide,39),"Settlement level "+Village.SettlementLevel,24,Amber,true,Left,true);
            hud.Text(R(x,y+44,wide,32),house?"Cottage complete":"Complete one Cottage",18,house?Sea:Ivory,true);
            string remaining=kinds>=2?"Two distinct buildings complete":kinds==1?"Build one other non-housing type":"Build two non-housing types";
            hud.Text(R(x,y+78,wide,32),remaining,18,kinds>=2?Sea:Ivory,true);
            hud.Meter(R(x,y+121,wide,7),((house?1:0)+Mathf.Min(2,kinds))/3f,Sea);
            hud.ModelBadge(R(x,y+150,76,76),Facility.Keep,Amber,Village.nation);
            hud.Text(R(x+89,y+147,wide-90,35),title,21,Amber,true,Left,true);
            string cost=ready?"Tier 2  ·  Storage open":terms.keepWood+" wood  ·  "+terms.keepSeconds+" s base labor";
            hud.Text(R(x+89,y+184,wide-90,33),cost,17,Ivory,true);
            hud.Text(R(x,y+244,wide,32),ready?"Recruitment price":"Future recruitment price",18,Pale);
            hud.Text(R(x,y+278,wide,32),terms.gold[1]+" gold + "+terms.food[1]+" food",
                19,Sea,true);
            if(ready)
            {
                hud.Text(R(x,y+333,wide,83),Village.order.Active && Village.order.tier==1?
                    "Your current order keeps its original price. The next settler costs less.":
                    "Your upgraded settlement accepts every delivery at the original entrance.",18,Ivory,false,Left,false,true);
                return;
            }
            string reason=Village.UpgradeLock;
            if(busy)
            {
                hud.Meter(R(x,y+332,wide,9),site.progress/(float)Settlement.BuildUnits,Amber);
                hud.Text(R(x,y+352,wide,49),Village.Progress(site),18,site.owner==0?Alert:Sea,true,Center);
            }
            else
            {
                hud.Text(R(x,y+324,wide,35),"Available wood   "+Village.wood,18,Ivory,true);
                hud.Text(R(x,y+361,wide,40),reason!=""?reason:Village.order.Active?
                    "Current order keeps its price":"The original entrance stays open",17,reason!=""?Alert:Sea,true);
            }
            string legend=busy?(prompt?"Confirm refund of "+site.paid+" wood":"Cancel upgrade"):
                prompt?"Confirm "+terms.keepWood+" wood":"Upgrade to "+title;
            hud.Button(busy?"CancelUpgrade":"Upgrade",R(x,y+419,wide,54),legend,prompt,busy||reason=="",18);
        }
    }
}
