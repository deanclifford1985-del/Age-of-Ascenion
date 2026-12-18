using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        Sheet beforeReport;
        bool hiddenBeforeReport,reviewingDeferred;
        int reportFrame=-1,reportNumber,reportTotal;
        bool ReportActive=>sheet==Sheet.Discovery && shownDecision!=null;

        // The persisted simulation queue is authoritative. Selection by decision
        // ID is independent of row order. A deferred case opens only on request.
        void SyncReports()
        {
            var next=Village.NextReport;
            if(ReportActive)
            {
                if(Village.Current(shownDecision) && (reviewingDeferred && shownDecision.deferred ||
                    next!=null && shownDecision.Id==next.Id))return;
                FinishReport();
            }
            else if(next!=null)ShowDecision(next);
        }

        void ShowDecision(Decision decision)
        {
            if(!Village.Current(decision))return;
            if(!ReportActive)
            {
                beforeReport=decision.deferred?Sheet.Closed:sheet;
                hiddenBeforeReport=hidePanels;
                reportNumber=0;
                hidePanels=false;
                living.ReportOpen=true;
            }
            if(decision.deferred)
            {
                reportNumber=Village.choices.IndexOf(decision)+1;
                reportTotal=Village.choices.Count;
            }
            else
            {
                reportTotal=reportNumber;
                foreach(var c in Village.choices)if(!c.deferred)reportTotal++;
                reportNumber++;
            }
            reviewingDeferred=decision.deferred;
            sheet=Sheet.Discovery;
            shownDecision=decision;
            reportFrame=Time.frameCount;
            mapDrag=scrollDrag=false;
            ClearConfirmation();
            hud?.ClearInput();
        }

        void PageReport(int direction)
        {
            if(!ReportActive || !shownDecision.deferred || Village.choices.Count<2)return;
            int n=Village.choices.Count;
            int index=Village.choices.IndexOf(shownDecision);
            ShowDecision(Village.choices[(index+direction+n)%n]);
        }

        void FinishReport()
        {
            if(Village.NextReport is Decision next)
            {
                if(reviewingDeferred)reportNumber=0;
                ShowDecision(next);
                return;
            }
            living.ReportOpen=false;
            hidePanels=hiddenBeforeReport;
            sheet=beforeReport;
            shownDecision=null;
            reportFrame=Time.frameCount;
            hud?.ClearInput();
        }

        void DeferReport()
        {
            if(!ReportActive || reportFrame==Time.frameCount)return;
            if(!shownDecision.deferred)Village.Later(shownDecision.site);
            living.Notice("Report saved in the Scout log");
            FinishReport();
        }

        void ConfirmReport(int value)
        {
            var c=shownDecision;
            if(!Village.Current(c) || reportFrame==Time.frameCount || (uint)value>1)return;
            bool accepted=Village.Resolve(c.site,value);
            if(accepted)
            {
                living.Review?.Note(Village,c.kind+"   "+(value==0?c.Left:c.Right));
                if(c.kind=="Refugees" && value==0)
                {
                    rosterFolded=false;
                    listStart=Mathf.Max(0,Village.people.Count-visibleRows);
                }
            }
            if(accepted || c.deferred)
            {
                FinishReport();
                living.Notice(Village.discoveryNote);
            }
        }

        static string ReportSite(Decision c)=>c.kind switch
        {
            "Refugees"=>"Refugee camp", "Crypt"=>"Guarded crypt",
            "Chest"=>"Treasure chest", "Ruins"=>"Ancient ruins", _=>c.kind
        };

        void ReportUI()
        {
            var c=shownDecision;
            bool camp=c.kind=="Refugees",crypt=c.kind=="Crypt";
            bool canEnter=!crypt || Village.keys>0 && !Village.farSight && !Village.swiftStep;
            var offer=Village.WelcomeQuote;
            var observer=Village.Find(c.person);
            int cell=w.Site(w.sites[c.site]);
            var view=reportViews[c.Id];
            bool limited=Settlement.Limited(c);
            bool stale=!view.photo || c.deferred || c.observedTick!=Village.ticks || Village.fog[cell]!=255;
            const float width=892;
            float height=camp?536:516;
            var panel=R((HudW-width)*.5f,(HudH-height)*.5f,width,height);
            dialogBounds=panel;
            hud.Panel("Dialog",panel);
            float x=panel.x+25,y=panel.y+16;
            float end=panel.xMax-25,span=end-x;
            hud.Badge(R(x,y+1,48,48),"Scout",Amber);
            hud.Text(R(x+62,y,289,47),"Scout Report",29,Amber,true,Left,true);
            if(reportTotal>1)
            {
                if(c.deferred)
                {
                    hud.Button("ChangeChoice/-1",R(x+333,y+4,43,39),"‹",false,true,24);
                    hud.Button("ChangeChoice/1",R(x+507,y+4,43,39),"›",false,true,24);
                }
                hud.Text(R(x+378,y+2,127,43),reportNumber+" of "+reportTotal,18,Ivory,true,Center);
            }
            hud.Text(R(end-258,y,256,47),living.Rate==0?"Game paused":"Game in progress",18,Sea,true,Right);
            hud.Fill(R(x,y+59,span,1.5f),Brass);
            y+=77;

            // A still at first contact, never a second live window into the fog.
            const float wide=352, tall=264;
            var frame=R(x,y,wide,tall);
            hud.Fill(frame,Night);
            if(view.image)hud.Map(frame,view.image);
            if(!view.photo)
            {
                var pin=frame.center;
                hud.Fill(R(pin.x-10,pin.y-10,20,20),Night,1,45);
                hud.Fill(R(pin.x-7,pin.y-7,14,14),Amber,1,45);
                hud.Fill(R(pin.x-3,pin.y-3,6,6),Night,1,45);
            }
            hud.Outline(frame,Brass,2);
            string when=c.observedTick>0?$"{c.observedTick/600:00}:{c.observedTick/10%60:00}":"Time unknown";
            string caption=view.photo?(stale?"Last seen":"Observed"):"Map  ·  Last seen";
            hud.Text(R(x,y+tall+3,wide,35),caption+"  ·  "+when+"     "+Village.Tile(cell),17,Pale,true,Center);

            float a=x+376,b=end-a;
            hud.Text(R(a,y-4,b,41),ReportSite(c),26,Ivory,true,Left,true);
            hud.Text(R(a,y+37,b,30),observer.Name+"   ·   "+(limited?"Visibility limited":stale?"Last observation":"In sight"),18,limited?Warning:Sea,true);
            var size=SiteSize(c.kind);
            string footprint=$"{size.x:0.##} × {size.z:0.##} tiles";
            string count=camp?offer.group+" people":crypt?"1 entrance":c.kind=="Chest"?"1 chest":"1 beacon";
            hud.Text(R(a,y+71,b,30),footprint+"   ·   "+count,17,Pale);
            hud.Text(R(a,y+104,b,32),view.defenders,17,crypt || limited?Warning:Pale,true);
            hud.Fill(R(a,y+147,b,1),Ice,.78f);
            if(camp)
            {
                void Fact(int row,string label,string value,bool ok=true)
                {
                    float top=y+155+row*36;
                    hud.Text(R(a,top,189,32),label,17,Pale);
                    hud.Text(R(a+190,top,b-190,32),value,18,ok?Ivory:Warning,true,Right);
                }
                Fact(0,Village.order.Active?Village.HeldBeds+(Village.HeldBeds==1?" bed held":" beds held"):"Housing",$"{Village.Population}/{offer.capacity} now   ·   {offer.after} after",offer.after<=offer.capacity);
                Fact(1,"Food in store",$"{offer.stock} of {offer.Required} required",offer.stock>=offer.Required);
                Fact(2,"Welcome cost",$"{offer.cost} food   ·   {offer.reserve} reserve");
                if(offer.Remaining<0)Fact(3,"Demand for "+offer.after,offer.demand+" food/min");
                else Fact(3,"After admission",offer.Remaining+" left   ·   "+offer.demand+" food/min",offer.Remaining>=offer.reserve);
            }
            else
            {
                string detail=c.kind switch
                {
                    "Crypt"=>canEnter?"Spend 1 key to enter. Far sight reveals more ground. Swift step speeds up exploration.":"You need a key and an unclaimed relic to enter.",
                    "Ruins"=>"Light the beacon to reveal the nearby valley, or recover 35 gold for Crownmere.",
                    _=>"Keep the gold, or take a key to unlock a guarded crypt."
                };
                hud.Text(R(a,y+164,b,90),detail,19,Ivory,false,Left,false,true);
            }

            float line=panel.yMax-(camp?130:104);
            string question=c.kind switch
            {
                "Refugees"=>"Welcome these "+offer.group+" people to Crownmere?",
                "Chest"=>"What should "+observer.Name+" bring home?",
                "Ruins"=>"What should "+observer.Name+" do at the ruins?",
                "Crypt"=>"Risk entry for a relic?",
                _=>"How should the Scout respond?"
            };
            hud.Fill(R(x,line-(camp?13:14),span,1.5f),Brass);
            hud.Text(R(x,line-8,span,39),question,22,Ivory,true,Center,true);
            if(camp)hud.Text(R(x,line+29,span,30),offer.Reason,18,offer.Allowed?Sea:Warning,true,Center);
            float bottom=panel.yMax-69,step=(span+11)/3;
            hud.Button("Choose/0",R(x,bottom,step-11,46),c.Left,!crypt,canEnter && (!camp || offer.Allowed),18);
            hud.Button("Later",R(x+step,bottom,step-11,46),"Decide later",false,true,18);
            hud.Button("Choose/1",R(x+2*step,bottom,step-11,46),c.Right,false,canEnter,18);
            if(Time.frameCount==reportFrame)hud.focus="Later";
        }
    }
}
