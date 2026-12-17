using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        Rect dialogBounds;
        void NewsUI()
        {
            if(Modal)return;
            float right=HudW-Margin, top=TopY+BarSize+11;
            // A project drawer may reach the top-right corner. Reserve a
            // separate column for interruptions, keeping the toast clear.
            bool tight=buildOpen && !Village.wagon;
            if(tight)right-=DrawWidth+10;
            float leftEdge=right-326;
            if(seenSurveyNote!=Village.surveyNote)
            {
                seenSurveyNote=Village.surveyNote;
                if(!string.IsNullOrEmpty(seenSurveyNote) && living.Feedback=="")living.Notice(seenSurveyNote);
            }
            var pending=Village.choices.Find(d=>!d.deferred);
            bool banner=pending!=null;
            if(banner)
            {
                var c=pending;
                var box=R(right-326,top,326,83);
                hud.Panel("Decisions",box);
                string who=Village.Find(c.person).Name;
                hud.Text(R(box.x+13,top+9,294,27),who+" found "+c.kind,18,Amber,true);
                hud.Text(R(box.x+13,top+39,137,33),Village.choices.Count+" pending",16,Pale);
                hud.Button("Discovery",R(right-166,top+38,153,34),"Review choice",true,true,16);
                top+=91;
            }
            SurveyAlerts(right,ref top,ref banner);
            foreach(var p in Village.people)
                if(p.bio.offer!=Hero.None && !p.bio.dead)
                {
                    banner=true;
                    var box=R(right-326,top,326,48);
                    hud.panels.Add(new Target("Title",box));
                    hud.Button("Offer",box,"Hero offer  ·  "+p.bio.name,true);
                    break;
                }
            string message=living.Placing?Settlement.BuildingName(living.Planned)+(living.ClearTrees?"  ·  Clear trees":"")+"  ·  Gold marks the door  ·  Esc cancels":living.Feedback;
            if(message=="")return;
            float maxX=banner?leftEdge-12:tight?right-6:HudW-330;
            float wide=Mathf.Min(687,maxX-329);
            float h=wide<525?85:57;
            var toast=R(Mathf.Min((HudW-wide)*.5f,maxX-wide),TopY+BarSize+11,wide,h);
            hud.Panel("Notice",toast);
            hud.Text(R(toast.x+12,toast.y+4,wide-24,h-8),message,17,living.Placing?Amber:Ivory,true,Center,false,true);
        }

        string lastHint="";
        float hintAfter;

        void HudHint()
        {
            if(hud.tip!=lastHint || hud.pressed!="")
            {
                lastHint=hud.tip;
                hintAfter=Time.unscaledTime+.42f;
            }
            if(hud.tip=="" || Time.unscaledTime<hintAfter)return;
            // Place a non-interactive hint against the hovered item. It must
            // never cover the pointer or become an accidental hit target.
            float w=Mathf.Min(462,HudW-24),h=66;
            var p=hud.pointer;
            if(hud.focus!="" && hud.Find(hud.focus) is {key:not null} target)
                p=target.rect.center;
            float x=Mathf.Clamp(p.x+19,10,HudW-w-10);
            float y=p.y+h+32<HudH?p.y+18:p.y-h-18;
            hud.Fill(R(x,y,w,h),Night,.98f);
            hud.Outline(R(x,y,w,h),Brass,1.6f);
            hud.Text(R(x+11,y+4,w-22,h-8),hud.tip,17,Ivory,false,Left,false,true);
        }

        Rect Dialog(string title,float width,float height)
        {
            var r=R((HudW-width)*.5f,(HudH-height)*.5f,width,height);
            dialogBounds=r;
            hud.Panel("Dialog",r);
            hud.Text(R(r.x+25,r.y+12,width-152,45),title,28,Amber,true,Left,true);
            hud.Button("Close",R(r.xMax-109,r.y+15,89,38),"Close");
            hud.Fill(R(r.x+20,r.y+66,width-40,1.6f),Brass);
            return R(r.x+26,r.y+80,width-52,height-100);
        }

        void MiddleUI()
        {
            switch(sheet)
            {
                case Sheet.Menu:MenuUI(Dialog("Settlement menu",724,544));break;
                case Sheet.OrdersLog:LogUI(Dialog(diagnosticLog?"Planning log":"Settlement activity",804,633));break;
                case Sheet.Career:CareerUI(Dialog("Career record",932,706));break;
                case Sheet.Details:DiagnosticsUI(Dialog("Developer details",792,492));break;
                case Sheet.Discovery:
                    if(shownDecision.kind=="Refugees")WelcomeUI(Dialog("A family seeks shelter",754,531));
                    else DiscoveryUI(Dialog("Exploration decision",734,408));
                    break;
                case Sheet.Survey:SurveyMenuUI();break;
                case Sheet.ScoutLog:SurveyLog(Dialog("Scout log",916,652));break;
                case Sheet.Training:TrainingUI(Dialog("Training yard",748,574));break;
                case Sheet.Roster:RosterComparison(Dialog("Compare settlers",1060,691));break;
            }
        }

        void MenuUI(Rect r)
        {
            float x=r.x,y=r.y;
            string context=living.Review!=null?"First play  ·  "+living.Review.Bank+" bank":
                living.WagonScenario?living.TrainingScenario?"Wagon training":"Wagon camp":
                living.TrainingScenario?"Career training":"Crownmere";
            hud.Text(R(x,y,306,32),context,19,Ivory,true);
            hud.Text(R(x+307,y,365,32),living.Rate==0?"Paused":"Time is passing  ·  P to pause",17,Sea,false,Right);
            hud.Button("Save",R(x,y+45,211,47),"Save");
            hud.Button("Load",R(x+229,y+45,211,47),confirmation=="Load"?"Confirm load":"Load",confirmation=="Load");
            hud.Button("Reset",R(x+458,y+45,214,47),confirmation=="Reset"?"Confirm reset":"Reset",confirmation=="Reset");
            string note=confirmation=="Reset"?"Start over? Unsaved play will be lost. Your disk save stays intact.":
                confirmation=="Load"?"Replace this session with the saved settlement?":
                living.Feedback!=""?living.Feedback:"Save to the local slot for this opening.";
            hud.Text(R(x,y+100,r.width,48),note,17,confirmation!=""?Warning:Pale,false,Left,false,true);
            hud.Fill(R(x,y+160,r.width,1),Ice);
            hud.Text(R(x,y+184,190,40),"Interface scale",19,Amber,true);
            for(int i=0;i<Sizes.Length;i++)
                hud.Button("Scale/"+Sizes[i],R(x+202+i*119,y+181,112,44),Sizes[i]+"%",scalePercent==Sizes[i]);
            hud.Text(R(x,y+248,190,41),"Portraits",19,Amber,true);
            hud.Button("Portraits",R(x+202,y+246,469,43),originalFaces?"Original founders  ·  Use illustrated":"Illustrated founders  ·  Use original");
            hud.Fill(R(x,y+310,r.width,1),Ice);
            hud.Text(R(x,y+322,r.width,29),"WASD to pan    ·    Q / E to turn    ·    Wheel to zoom    ·    Home for camp",17,Ivory);
            hud.Text(R(x,y+354,r.width,29),"Space to follow    ·    H for labels    ·    F for soil    ·    F2 for interface",17,Pale);
            hud.Text(R(x,y+386,r.width,29),"Tab to focus    ·    Enter to choose    ·    Esc to dismiss    ·    F3 for details",17,Pale);
            if(living.Review!=null)hud.Text(R(x,y+418,r.width,25),"F8 saves a local report in Review Reports beside the game.",16,Sea);
        }

        // Keep the full planning trace in the save and F3. Translate old
        // journal entries on display so existing settlements benefit too.
        static string PlayerEntry(string line)
        {
            int split=line.IndexOf("  ",System.StringComparison.Ordinal);
            if(split<0)return line;
            string who=line.Substring(0,split);
            string action=line.Substring(split+2);
            int first=action.IndexOf(" recorded at ",System.StringComparison.Ordinal);
            if(action.StartsWith("Frontier "))action="Scouting new ground";
            else if(action.StartsWith("Wood at "))action="Chosen a tree for cutting";
            else if(action.StartsWith("Food at "))action="Chosen a berry patch";
            else if(action.StartsWith("Building at "))action="Started work on the Lumber Shed";
            else if(action.StartsWith("Lumber Shed opened at "))action="Lumber Shed opened";
            else if(first>0)action=action.Substring(0,first)+" recorded";
            return who+"    ·    "+action;
        }
        bool diagnosticLog;
        void LogUI(Rect r)
        {
            float x=r.x,y=r.y;
            var (logs,food,people)=CargoTotals();
            hud.Text(R(x,y,r.width,36),$"{logs} wood and {food} food in transit   ·   {people} carrying goods",19,Sea,true);
            hud.Text(R(x,y+36,r.width,33),$"{Village.wood} wood available   ·   {Village.heldWood} reserved   ·   {Village.food} food stored",18,Ivory);
            hud.Text(R(x,y+70,r.width,33),$"{Village.discovered:N0} tiles explored   ·   {Village.discoveries.Count} sites recorded   ·   {Village.Welcomed} welcomed",17,Pale);
            double haul=Village.woodTrips==0?0:(double)Village.haulSteps/Village.woodTrips;
            hud.Text(R(x,y+104,r.width,33),$"{Village.woodDelivered} wood delivered   ·   {Village.woodTrips} trips   ·   {haul:F2} loaded tiles per trip",17,Pale);
            hud.Fill(R(x,y+148,r.width,1),Brass);
            int pages=Mathf.Max(1,(Village.journal.Count+6)/7);
            journalPage=Mathf.Clamp(journalPage,0,pages-1);
            for(int i=0;i<7;i++)
            {
                int j=Village.journal.Count-1-i-7*journalPage;
                if(j<0)break;
                float top=y+160+i*45;
                if((i&1)==0)hud.Fill(R(x,top,r.width,44),Denim,.63f);
                hud.Text(R(x+8,top,r.width-16,44),diagnosticLog?Village.journal[j]:PlayerEntry(Village.journal[j]),16,journalPage==0&&i==0?Sea:Ivory,false,Left,false,true);
            }
            if(Village.journal.Count==0)hud.Text(R(x,y+185,r.width,39),"Assignments and deliveries will appear here.",18,Pale);
            Pager("Journal",r.xMax-205,r.yMax-41,journalPage,pages);
        }

        void Pager(string key,float x,float y,int page,int count)
        {
            if(count<=1)return;
            hud.Button(key+"/"+(page-1),R(x,y,46,38),"‹",false,page>0,24);
            hud.Text(R(x+49,y,106,38),$"{page+1} of {count}",17,Ivory,true,Center);
            hud.Button(key+"/"+(page+1),R(x+158,y,46,38),"›",false,page+1<count,24);
        }

        void WelcomeUI(Rect r)
        {
            var c=shownDecision;
            var quote=Village.WelcomeQuote;
            float x=r.x,y=r.y;
            hud.Badge(R(x,y,68,68),"Food");
            hud.Text(R(x+82,y,606,36),Village.Find(c.person).Name+" found "+quote.group+" hungry settlers",23,Ivory,true,Left,true);
            hud.Text(R(x+82,y+37,604,32),"Each arrival joins the roster, ready for a profession.",17,Pale);
            void Entry(int i,string label,string value,bool ok=true)
            {
                float top=y+82+i*42;
                hud.Fill(R(x,top,r.width,1),Ice,.67f);
                hud.Text(R(x+4,top+4,342,36),label,18,Ivory);
                hud.Text(R(x+345,top+4,346,36),value,18,ok?Sea:Warning,true,Right);
            }
            Entry(0,"Population after welcome",quote.after+" of "+quote.capacity+" beds",quote.after<=quote.capacity);
            Entry(1,"Food in storage",quote.stock+" of "+quote.Required+" required",quote.stock>=quote.Required);
            Entry(2,"Shared meal",quote.group+" × "+Village.rules.welcomePerPerson+" = "+quote.cost+" food");
            Entry(3,"Stock after sharing",quote.Remaining<0?"Short "+(-quote.Remaining)+" food":
                quote.Remaining+" left  ·  "+quote.reserve+" to keep",quote.Remaining>=quote.reserve);
            Entry(4,"Demand at "+quote.after+" residents",quote.demand+" per min  ·  "+Village.rules.coverageSeconds+" s cover");
            hud.Text(R(x,y+299,r.width,44),quote.Reason,19,quote.Allowed?Sea:Warning,true,Center);
            hud.Button("Choose/0",R(x,y+357,265,50),"Welcome",true,quote.Allowed);
            hud.Button("Later",R(x+274,y+357,203,50),"Later");
            hud.Button("Choose/1",R(x+486,y+357,215,50),"Decline");
        }

        void DiscoveryUI(Rect r)
        {
            var c=shownDecision;
            float x=r.x,y=r.y;
            hud.Text(R(x,y,r.width,44),Village.Find(c.person).Name+" found "+c.kind,24,Ivory,true,Left,true);
            hud.Text(R(x,y+44,r.width,53),c.Explanation,19,Pale,false,Left,false,true);
            hud.Text(R(x,y+101,r.width,36),c.deferred?"Saved for later. Answer whenever you are ready.":living.Rate==0?"Time is paused. The Scout resumes after your choice.":"The Scout will continue after you decide.",17,Sea);
            hud.Button("ViewChoice",R(x,y+160,154,48),"View site");
            hud.Button("Later",R(x,y+237,154,44),c.deferred?"Saved":"Later",false,!c.deferred);
            int count=Village.choices.Count;
            if(count>1)
            {
                hud.Button("ChangeChoice/-1",R(x+318,y+237,58,44),"‹",false,true,25);
                hud.Text(R(x+380,y+237,216,44),$"Decision {Village.choices.IndexOf(c)+1} of {count}",18,Pale,true,Center);
                hud.Button("ChangeChoice/1",R(x+600,y+237,58,44),"›",false,true,25);
            }
            hud.Button("Choose/0",R(x+164,y+160,c.Right==""?468:228,48),c.Left,true);
            if(c.Right!="")hud.Button("Choose/1",R(x+402,y+160,230,48),c.Right);
        }

        void DiagnosticsUI(Rect r)
        {
            var p=living.Selected;
            float x=r.x,y=r.y;
            string who=p==null?"No resident selected":$"Person #{p.Id}    {p.Name}    {p.Role}";
            hud.Text(R(x,y,r.width,39),who,22,Amber,true);
            if(p!=null)
            {
                hud.Text(R(x,y+42,r.width,36),$"Cell   {Village.Tile(p.cell)}    Destination   {Village.Tile(p.destination)}    Ticket   {p.ticket}",17,Ivory);
                hud.Text(R(x,y+82,r.width,36),$"Batch   {p.batch}    Paid   {p.lastPaid}    Store   {p.store}    Carried   {p.carriedSteps} tiles",17,Ivory);
                hud.Text(R(x,y+122,r.width,48),WorkDetail(p),17,Sea,false,Left,false,true);
            }
            hud.Fill(R(x,y+192,r.width,1),Ice);
            hud.Text(R(x,y+207,r.width,39),$"Tick   {Village.ticks}    Jobs   {Village.jobs.Count}    Reserved wood   {Village.heldWood}",17,Pale);
            hud.Text(R(x,y+248,r.width,39),$"Display   {Screen.width} × {Screen.height}    Interface   {scalePercent}%    Zoom   {cam.orthographicSize:F2}",17,Pale);
            hud.Text(R(x,y+289,r.width,39),$"Fonts   {hud.BodyName}   /   {hud.HeadingName}    Sprites   {hud.art.Count}",17,Pale);
            hud.Text(R(x,y+334,r.width-227,39),"F3 to return to play",17,Amber);
            hud.Button("Trace",R(r.xMax-215,y+334,215,41),"Planning log");
        }
    }
}
