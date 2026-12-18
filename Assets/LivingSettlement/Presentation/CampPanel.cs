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
            string caption=Village.HomeTier==1?(active?"Camp":"Campfire"):Village.nation==Nation.Grove?(active?"Grove":"Sanctuary"):"Keep";
            int tint=sheet==Sheet.Camp?Night:Ivory;
            if(!active)hud.Text(R(x+53,r.y,126,52),caption,19,tint,true,Center,true);
            else
            {
                bool locked=Village.arrivalIssue!="";
                string next=locked?"Held":Village.order.SecondsLeft+"s";
                hud.Text(R(x+54,r.y+3,128,31),caption+" · "+next,16,locked?Warning:tint,true,Center);
                hud.Meter(R(x+61,r.y+36,113,7),Village.order.progress/(float)Village.order.duration,locked?Warning:Sea);
            }
            if(hot)hud.tip=active?$"{Village.order.name}   ·   "+(Village.arrivalIssue==""?$"Queue {Village.HeldBeds}/5   ·   {Village.HeldFood} Food reserved":Village.arrivalIssue):
                Village.HomeName+"   ·   Recruit a settler and review upgrades.";
            hud.Focus("Camp",r);
        }

        void ChangeAdmission(string action,int key=0)
        {
            if(sheet!=Sheet.Camp)return;
            switch(action)
            {
                case "Recruit": Village.RecruitBatch(1);break;
                case "RecruitFive": Village.RecruitBatch(Settlement.RecruitLimit);break;
                case "CancelRecruit": Village.CancelRecruit(key);break;
                case "AutoRecruit": Village.SetAutoRecruit(!Village.autoRecruit);break;
                case "Reserve":
                    if(key!=30 && key!=-30)return;
                    Village.SetRecruitReserve(Village.rules.growth.autoReserveSeconds+key);
                    break;
            }
        }

        void CampUI(Rect r)
        {
            float x=r.x,y=r.y;
            const int width=630;
            var q=Village.Quote;
            int count=Village.HeldBeds;
            int reserve=Village.rules.growth.autoReserveSeconds;
            int after=Village.Population+count;
            int demand=after*Village.rules.foodPerMinute;
            bool blocked=Village.arrivalIssue!="";
            bool low=demand>0 && Village.food<demand;
            string forecast=demand==0?"No upkeep":$"{60L*Village.food/demand}s of food";
            hud.Fill(R(x+651,y+3,1,r.height-12),Brass,.76f);
            hud.Text(R(x,y,width,37),"Recruit settlers",24,Amber,true,Left,true);
            hud.Text(R(x+252,y+2,width-252,34),q.priceFood+" Food   ·   "+q.duration/10+"s per settler",19,Sea,true,Right);

            void Ledger(int i,string label,string value,int ink)
            {
                float left=x+i*160;
                hud.Text(R(left,y+45,151,28),label,16,Pale);
                hud.Text(R(left,y+71,151,33),value,20,ink,true);
            }
            Ledger(0,"Population",$"{Village.Population} / {Village.Capacity}",after>Village.Capacity?Warning:Ivory);
            Ledger(1,"Food available",Village.food.ToString("N0"),low?Warning:Ivory);
            Ledger(2,"Last 60s",$"+{Village.RecentFood} Food",Sea);
            Ledger(3,"Upkeep",$"−{Village.Demand} / min",Ivory);
            hud.Fill(R(x,y+112,width,1),Ice,.85f);

            int batch=Mathf.Min(Settlement.RecruitLimit-count,Mathf.Min(Mathf.Max(0,q.beds),Village.food/q.priceFood));
            long seconds=q.demand>0?60L*q.Remainder/q.demand:0;
            string cover=q.demand==0?"No upkeep":(q.LowFood?"Low   ·   ":"")+seconds+"s of food";
            hud.Button("Recruit",R(x,y+125,162,48),"Recruit +1",false,q.Allowed,18);
            hud.Button("RecruitFive",R(x+172,y+125,162,48),"Recruit +5",false,q.Allowed,18);
            if(q.Allowed)
            {
                hud.Text(R(x+345,y+122,width-345,26),$"After +1    {q.Remainder} Food",17,Ivory,true,Right);
                hud.Text(R(x+345,y+149,width-345,26),cover,16,q.LowFood?Warning:Pale,true,Right);
            }
            else hud.Text(R(x+345,y+123,width-345,52),q.reason,17,Warning,true,Right,false,true);
            if(q.Allowed && hud.allowInput && R(x+172,y+125,162,48).Contains(hud.pointer))
                hud.tip=$"Queue {batch} now for {batch*q.priceFood} Food. Each order reserves one bed."+
                    (Village.food-batch*q.priceFood<(after+batch)*Village.rules.foodPerMinute?" Low food after this order.":"");
            if(q.Allowed && hud.allowInput && R(x,y+125,162,48).Contains(hud.pointer))
                hud.tip=$"{q.name}   ·   Potential {q.potential}. One bed and {q.priceFood} Food reserved immediately.";

            hud.Text(R(x,y+181,218,33),$"Queue   {count} / {Settlement.RecruitLimit}",20,Amber,true);
            hud.Text(R(x+195,y+181,width-195,33),$"Reserved   {count} {(count==1?"bed":"beds")}   ·   {Village.HeldFood} Food"+
                (Village.HeldGold>0?$"   ·   {Village.HeldGold} Gold":""),17,Pale,true,Right);
            if(count<=2)
            {
                float top=y+222+count*46;
                hud.Fill(R(x,top,width,103),Denim,.44f);
                hud.Badge(R(x+17,top+16,71,71),"Potential",Brass);
                hud.Text(R(x+105,top+12,width-120,37),$"Next   ·   {q.name}   ·   Potential {q.potential}",20,Ivory,true);
                hud.Text(R(x+105,top+51,width-120,39),"Arrives idle and ready for a profession.",17,Pale);
                if(count==0)hud.Text(R(x+1,y+341,width-2,32),$"A finished Cottage adds {Village.rules.cottageCapacity} beds.",18,Ivory,true);
                if(count<2)hud.Text(R(x+1,y+384,width-2,33),"Recruit +5 uses only the Food and beds you have.",17,Pale);
            }
            else if(count==3)
                hud.Text(R(x,y+369,width,49),"Residents arrive in order. Each keeps the quoted price.",17,Pale,true);
            int remainingTicks=0;
            for(int i=0;i<count;i++)
            {
                var item=Village.RecruitAt(i);
                bool head=i==0;
                float row=y+219+i*43;
                var ink=head?blocked?Warning:Sea:Ivory;
                hud.Fill(R(x,row,width,41),Denim,head?.82f:i%2==0?.33f:.16f);
                hud.Text(R(x+9,row,31,39),(i+1).ToString(),16,Brass,true,Center);
                hud.Text(R(x+40,row,111,39),item.name,18,ink,true);
                hud.Badge(R(x+155,row+7,26,26),"Potential",Brass);
                hud.Text(R(x+187,row,44,39),item.potential.ToString(),16,Pale,true);
                string price=item.food+" Food"+(item.gold>0?" + "+item.gold+" Gold":"");
                hud.Text(R(x+237,row,140,39),item.gold>0?$"{item.food} F + {item.gold} G":price,16,Pale);
                remainingTicks+=item.duration-item.progress;
                string time=((remainingTicks+9)/10)+"s";
                if(head)
                {
                    string state=blocked?"Held":living.Rate==0?"Paused":"Left";
                    hud.Text(R(x+382,row,128,30),state+"  "+time,16,ink,true,Center);
                    hud.Meter(R(x+386,row+30,120,6),item.progress/(float)item.duration,ink);
                }
                else hud.Text(R(x+382,row,128,39),blocked || Village.Population+i>=Village.Capacity?
                    "Waiting":"In  "+time,16,Pale,false,Center);
                if(hud.allowInput && R(x,row,512,41).Contains(hud.pointer))
                    hud.tip=$"{item.name}   ·   Potential {item.potential}   ·   {price}   ·   {item.duration/10}s training";
                var cancel=R(x+518,row+1,110,39);
                hud.Button("CancelRecruit/"+item.key,cancel,"Cancel",false,true,16);
                if(hud.allowInput && cancel.Contains(hud.pointer))
                    hud.tip=$"Return {price} and one bed."+(Village.autoRecruit?" Auto will switch off.":"");
            }

            string news=Village.arrivalNote;
            if(blocked)news=Village.arrivalIssue;
            if(news=="")news=count>0?"First in line trains first":"No orders yet";
            hud.Text(R(x,y+436,396,43),news,16,blocked?Warning:Ivory,true,Left,false,true);
            hud.Text(R(x+399,y+436,width-399,43),(low?"Low  ·  ":"")+forecast,16,low?Warning:Sea,true,Right);
            hud.Fill(R(x,y+481,width,1),Brass,.65f);
            hud.Button("AutoRecruit",R(x,y+495,171,44),Village.autoRecruit?"Auto on":"Auto off",Village.autoRecruit,true);
            hud.Text(R(x+178,y+494,225,46),"Auto reserve",17,Pale,true,Right);
            hud.Button("Reserve/-30",R(x+414,y+495,51,44),"−",false,reserve>0,21);
            hud.Text(R(x+469,y+495,103,44),reserve+"s",18,Ivory,true,Center);
            hud.Button("Reserve/30",R(x+579,y+495,51,44),"+",false,reserve<10000,21);
            string note=Village.autoRecruit && !q.Automatic?"Auto waiting   ·   "+q.automaticReason:
                $"Auto keeps {q.reserve} Food for {after+1} people after the next order.";
            hud.Text(R(x,y+546,width,34),note,17,Village.autoRecruit && !q.Automatic?Warning:Pale);
            CampGrowthUI(x+674,y);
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
            hud.Text(R(x,y+278,wide,32),terms.food[1]+" Food   ·   "+terms.seconds[1]+"s per settler",
                19,Sea,true);
            hud.Fill(R(x,y+484,wide,1),Brass,.65f);
            hud.ModelBadge(R(x,y+506,55,55),Facility.Cottage,Brass,Village.nation);
            hud.Text(R(x+66,y+493,wide-66,37),$"Cottage   ·   {Village.rules.cottageWood} Wood",17,Amber,true);
            string housing=Village.FreeBeds<0?(-Village.FreeBeds)+" beds short":
                Village.FreeBeds==0?"No free beds":Village.FreeBeds+" free beds";
            hud.Text(R(x+66,y+531,wide-66,39),housing+"   ·   +"+Village.rules.cottageCapacity+" per Cottage",16,
                Village.FreeBeds<=0?Warning:Pale,true);
            if(ready)
            {
                hud.Text(R(x,y+333,wide,83),Village.order.Active && Village.order.tier==1?
                    "Queued orders keep their original cost and duration. New orders use the Keep rate.":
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
                hud.Text(R(x,y+361,wide,50),reason!=""?reason:Village.order.Active?
                    "Queued prices stay locked":"The original entrance stays open",17,reason!=""?Alert:Sea,true,Left,false,true);
            }
            string legend=busy?(prompt?"Confirm refund of "+site.paid+" wood":"Cancel upgrade"):
                prompt?"Confirm "+terms.keepWood+" wood":"Upgrade to "+title;
            hud.Button(busy?"CancelUpgrade":"Upgrade",R(x,y+419,wide,54),legend,prompt,busy||reason=="",18);
        }
    }
}
