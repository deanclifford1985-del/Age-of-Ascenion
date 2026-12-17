using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        int surveyCell=-1, searchRadius=24, logPage;
        string seenSurveyNote="";
        Vector2 targetPoint;
        readonly List<int> openSites=new();

        // The height of unknown terrain must not shift a marker or change a menu.
        int SurveyPoint(Vector2 point)
        {
            var uv=(point-hudMap.position)/hudMap.width;
            if(hudMap.Contains(point))return w.ID(Mathf.RoundToInt(uv.x*160),Mathf.RoundToInt((1-uv.y)*160));
            var pixel=point*hud.U;
            var ray=cam.ScreenPointToRay(new Vector2(pixel.x,Screen.height-pixel.y));
            // At a fog boundary, tracing the zero-height ground first can land in
            // an unknown cell below a clearly visible model. Pick only observed
            // encounter volumes, with dimensions matching SurveyModels.BuildSite.
            float nearest=float.PositiveInfinity;
            int landmark=-1;
            foreach(int index in Village.KnownSites)
            {
                var site=w.sites[index];
                int cell=w.Site(site);
                if(Village.KnownEncounter(cell)<0)continue;
                Vector3 size=site.k switch
                {
                    "Chest"=>V(1.45f,1.05f,1.04f),
                    "Refugees"=>V(4,1.8f,2.65f),
                    "Crypt"=>V(2.4f,3.25f,1.6f),
                    _=>V(2.4f,2.25f,1.6f)
                };
                var bounds=new Bounds(w.Pos(cell)+Vector3.up*(size.y*.5f),size);
                if(bounds.IntersectRay(ray,out float depth) && depth<nearest)
                {
                    nearest=depth;
                    landmark=cell;
                }
            }
            if(landmark>=0)return landmark;
            var hit=ray.GetPoint(-ray.origin.y/ray.direction.y);
            for(int i=0;i<3;i++)
            {
                int id=w.At(hit);
                if(Village.fog[id]==0)break;
                hit=ray.GetPoint((w.elevation[id]-ray.origin.y)/ray.direction.y);
            }
            return hit.x<0 || hit.z<0 || hit.x>160 || hit.z>160 ? -1 : w.At(hit);
        }

        void SurveyMenu(int cell, Vector2 point)
        {
            if(!Village.founded || cell<0)return;
            surveyCell=cell;
            targetPoint=point;
            OpenSheet(Sheet.Survey);
        }

        void ShowDecision(Decision decision)
        {
            if(decision==null)return;
            OpenSheet(Sheet.Discovery);
            shownDecision=decision;
        }

        int ScoutChoice => HasPerson && Settlement.CanScout(living.Selected)?living.SelectedId:0;

        void RequestMarker(SurveyGoal kind,int cell)
        {
            if(cell<0)return;
            int id=Village.Mark(kind,cell,ScoutChoice,searchRadius);
            var m=Village.Order(id);
            if(m!=null)
            {
                living.Review?.Note(Village,m.Label+" at "+Village.Tile(cell));
                living.Notice(m.Label+"  ·  "+Village.MarkerStatus(m));
                seenSurveyNote=Village.surveyNote;
            }
            else living.Notice("That objective is no longer available.");
            OpenSheet(Sheet.Closed);
        }

        void SurveyMenuUI()
        {
            int i=Village.KnownEncounter(surveyCell);
            Decision c=i<0?null:Village.DecisionAt(i);
            float width=364,height=i<0?299:351;
            float x=Mathf.Clamp(targetPoint.x+10,10,HudW-width-10);
            float y=Mathf.Clamp(targetPoint.y-22,10,HudH-height-10);
            dialogBounds=R(x,y,width,height);
            hud.Panel("SurveyMenu",dialogBounds);
            x+=16;y+=14;
            hud.Text(R(x,y,251,36),i<0?"Scout orders":w.sites[i].k,23,Amber,true,Left,true);
            hud.Button("Close",R(x+287,y,45,34),"×");
            y+=41;
            string who=ScoutChoice==0?"First available Scout":living.Selected.Name+
                (living.Selected.marker>0?"  ·  Replace order":"  ·  Selected Scout");
            hud.Text(R(x,y,332,31),who,17,Sea,true);
            y+=38;
            if(i>=0)
            {
                hud.Button(c==null?"Investigate/"+i:"ReviewSite/"+i,R(x,y,332,45),
                    c!=null?"Review decision":"Investigate "+w.sites[i].k,true);
                y+=52;
            }
            hud.Button("Visit",R(x,y,332,44),"Visit this point",i<0);
            y+=54;
            hud.Text(R(x,y,93,36),"Radius",17,Pale);
            for(int j=0;j<3;j++)
            {
                int radius=j==0?12:j==1?24:40;
                hud.Button("Radius/"+radius,R(x+96+j*80,y,75,36),radius.ToString(),radius==searchRadius);
            }
            hud.Button("Sweep",R(x,y+44,332,44),"Explore around here");
            hud.Button("Surveys",R(x,y+96,332,40),"Scout log and markers");
        }

        void SurveyLog(Rect r)
        {
            openSites.Clear();
            foreach(int i in Village.KnownSites)
                if(Settlement.IsEncounter(w.sites[i].k) && !Village.discoveries.Contains(i))openSites.Add(i);
            int jobs=Village.orders.Count;
            int count=jobs+openSites.Count;
            int pages=Mathf.Max(1,(count+5)/6);
            logPage=Mathf.Clamp(logPage,0,pages-1);
            float x=r.x,y=r.y;
            hud.Text(R(x,y,r.width,40),"Right-click terrain or the minimap to mark a visit or circular search.",18,Pale);
            if(count==0)hud.Text(R(x,y+155,r.width,44),"No outstanding markers or encounters",22,Amber,true,Center,true);
            y+=54;
            for(int j=logPage*6;j<Mathf.Min(count,logPage*6+6);j++,y+=70)
            {
                hud.Fill(R(x,y,r.width,65),Quiet);
                if(j<jobs)
                {
                    var m=Village.orders[j];
                    string progress=m.goal==SurveyGoal.Sweep?"   ·   "+m.Percent+"% explored":"";
                    hud.Text(R(x+12,y+3,475,30),m.Label+progress,19,Ivory,true);
                    hud.Text(R(x+12,y+32,475,28),Village.MarkerStatus(m),16,m.Inaccessible?Alert:Sea);
                    hud.Button("CenterOrder/"+m.id,R(x+493,y+11,98,43),"View");
                    if(m.Inaccessible)hud.Button("RetryOrder/"+m.id,R(x+598,y+11,117,43),"Retry");
                    hud.Button("DropOrder/"+m.id,R(x+722,y+11,125,43),"Cancel");
                }
                else
                {
                    int i=openSites[j-jobs];
                    var choice=Village.DecisionAt(i);
                    bool crypt=Village.Guarded(i);
                    string status=choice!=null?(choice.deferred?"Saved for later":"Awaiting a decision"):
                        crypt?(Village.farSight||Village.swiftStep?"Relic claimed":"Guarded  ·  Key required"):
                        Village.orders.Exists(o=>o.site==i)?"Investigation marked":"Sighted  ·  Awaiting visit";
                    hud.Text(R(x+12,y+3,480,30),w.sites[i].k,19,Amber,true);
                    hud.Text(R(x+12,y+32,480,28),status,16,crypt?Alert:Pale);
                    hud.Button("CenterSite/"+i,R(x+493,y+11,98,43),"View");
                    hud.Button(choice==null?"Investigate/"+i:"ReviewSite/"+i,R(x+598,y+11,249,43),
                        choice==null?"Investigate":"Review decision",choice!=null);
                }
            }
            hud.Text(R(x,r.yMax-49,590,42),jobs+" markers   ·   "+openSites.Count+" unresolved encounters",18,Pale);
            Pager("SurveyPage",r.xMax-212,r.yMax-46,logPage,pages);
        }

        void ShowMarker(int cell)
        {
            follow=false;
            focus=Village.fog[cell]==0?V(Village.X(cell),0,Village.Z(cell)):w.Pos(cell);
            OpenSheet(Sheet.Closed);
        }

        bool ScoutAction(string key,int value)
        {
            switch(key)
            {
                case "Visit":RequestMarker(SurveyGoal.Visit,surveyCell);break;
                case "Sweep":RequestMarker(SurveyGoal.Sweep,surveyCell);break;
                case "Radius":searchRadius=value;break;
                case "Surveys":logPage=0;OpenSheet(Sheet.ScoutLog);break;
                case "SurveyPage":logPage=value;break;
                case "CenterOrder":if(Village.Order(value) is Directive d)ShowMarker(d.cell);break;
                case "CenterSite":ShowMarker(w.Site(w.sites[value]));break;
                case "ReviewSite":ShowDecision(Village.DecisionAt(value));break;
                case "Investigate":RequestMarker(SurveyGoal.Investigate,w.Site(w.sites[value]));break;
                case "RetryOrder":Village.RetryMarker(value);break;
                case "DropOrder":Village.CancelMarker(value);break;
                case "Later":
                    if(shownDecision!=null && (shownDecision.deferred || Village.Later(shownDecision.site)))
                    {living.Notice("Decision kept in the Scout log");OpenSheet(Sheet.Closed);}
                    break;
                case "ChangeChoice":
                    int count=Village.choices.Count;
                    if(count>0)ShowDecision(Village.choices[(Village.choices.IndexOf(shownDecision)+count+value)%count]);
                    break;
                default:return false;
            }
            return true;
        }

        void DrawOrders(bool chart)
        {
            Vector2 At(float x,float z,float y=0)=>chart?
                hudMap.position+new Vector2(x,160-z)*(hudMap.width/160):
                ToUI(V(x,y,z))*ProjectUnits;
            foreach(var m in Village.orders)
            {
                int ink=m.Inaccessible?Alert:Sea;
                float x=Village.X(m.cell),z=Village.Z(m.cell);
                float y=Village.fog[m.cell]==0?0:w.elevation[m.cell];
                var a=At(x,z,y);
                if(m.goal==SurveyGoal.Sweep)
                {
                    int n=chart?32:64;
                    for(int i=0;i<n;i+=2)
                    {
                        Vector2 P(int part)
                        {
                            float rad=part*(2*Mathf.PI/n);
                            float xx=x+Mathf.Sin(rad)*m.radius,zz=z+Mathf.Cos(rad)*m.radius;
                            return At(xx,zz,y);
                        }
                        var start=P(i);var end=P(i+1);
                        if(chart && (!hudMap.Contains(start)||!hudMap.Contains(end)))continue;
                        hud.Line(start,end,chart?1.7f:2.6f,ink,.88f);
                    }
                }
                if(chart)
                {
                    hud.Fill(R(a.x-5,a.y-5,10,10),Night,1,45);
                    hud.Fill(R(a.x-3,a.y-3,6,6),ink,1,45);
                    continue;
                }
                hud.Line(a,a-Vector2.up*43,3,Amber);
                hud.Fill(R(a.x-10,a.y-50,20,20),Night,1,45);
                hud.Fill(R(a.x-7,a.y-47,14,14),ink,1,45);
                hud.Fill(R(a.x-3,a.y-43,6,6),Night,1,45);
                hud.Disk(R(a.x-4,a.y-4,8,8),Amber);
            }
        }

        void SurveyAlerts(float right,ref float top,ref bool banner)
        {
            if(Village.orders.Count==0)return;
            var d=(HasPerson?Village.Order(living.Selected.marker):null)??Village.orders[0];
            var rect=R(right-326,top,326,67);
            hud.Panel("MarkerStatus",rect);
            string progress=d.goal==SurveyGoal.Sweep?" · "+d.Percent+"%":"";
            hud.Text(R(rect.x+12,rect.y+5,223,27),d.Label+progress,17,Sea,true);
            hud.Text(R(rect.x+12,rect.y+32,225,29),Village.MarkerStatus(d),16,d.Inaccessible?Alert:Ivory);
            hud.Button("Surveys/1",R(right-85,top+12,73,42),"Log");
            top+=74;
            banner=true;
        }
    }
}
