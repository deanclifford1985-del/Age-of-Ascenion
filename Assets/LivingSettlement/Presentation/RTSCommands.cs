using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        void CommandStrip(float x,float y,float width)
        {
            hud.Panel("Orders",R(x,y,width,47));
            var p=living.Selected;
            bool scouts=HaveScout();
            string label=p.control.ToString();
            foreach(int id in living.Selection)
                if(Village.Find(id).control!=p.control){label="Mixed";break;}
            if(p.instructions.Count>1)label=p.instructions.Count+" orders";
            string radius="R "+searchRadius;
            float Measure(string caption)=>Mathf.Ceil(hud.LabelWidth(caption,16))+3;
            float span=Measure(label)+Measure("Move")+Measure("Stop")+Measure("Hold")+Measure("Return Home");
            span+=scouts?Measure("Auto Explore")+Measure("Investigate")+Measure("Explore Area")+Measure(radius):
                Measure("Resume work")+Measure("Shift + right-click to queue");
            float pad=(width-26-span)/(scouts?9:7);
            float at=x+13;
            void Item(string key,string caption,bool active,string tip)
            {
                float w=Measure(caption)+pad;
                var r=R(at+1,y+6,w-2,35);
                bool action=key.Length>0;
                bool hover=action && hud.Hot(key,r);
                if(active || hover)
                {
                    hud.Fill(r,hover?Denim:Quiet,.96f);
                    hud.Fill(R(r.x+2,r.yMax-2,r.width-4,2),active?Sea:Amber);
                }
                int ink=active?Sea:hover?Amber:action?Ivory:at==x+13?Amber:Pale;
                hud.Text(r,caption,16,ink,true,Center);
                if(r.Contains(hud.pointer))hud.tip=tip;
                if(action)hud.Focus(key,r);
                at+=w;
                if(at<x+width-15)hud.Fill(R(at,y+13,1,21),Brass,.66f);
            }
            Item("",label,false,"Movement orders take priority. After arrival work resumes unless you hold.");
            Item("Walk","Move",aiming==Aim.Move,"Pick ground or a minimap position. Shift queues another order.");
            Item("Stop","Stop",false,"S   ·   Clear the queue and briefly pause before returning to duty.");
            Item("Hold","Hold",p.control==Autonomy.Hold,"H   ·   Stay here with any cargo until released.");
            if(scouts)
            {
                Item("Autonomous","Auto Explore",false,"Resume automatic scouting. Other selected units return to duty.");
                Item("Examine","Investigate",aiming==Aim.Investigate,"Select a known encounter for investigation.");
                Item("SearchArea","Explore Area",aiming==Aim.Explore,"Choose a center on the map. Scouts share the search.");
                Item("SearchSize",radius,false,"Cycle through 12, 24 and 40 tiles.");
            }
            else
            {
                Item("Autonomous","Resume work",false,"Release orders and return to the current profession.");
                Item("","Shift + right-click to queue",false,"Work targets are checked again on arrival.");
            }
            Item("ReturnHome","Return Home",false,"Return to the closest free ground at camp. Shift queues the return.");
        }

        readonly Dictionary<Job,int> composition=new();
        readonly List<Job> categories=new();
        void GroupDock(float x,float y,float width,float height)
        {
            hud.Panel("Selected",R(x,y,width,height));
            int count=living.Selection.Count;
            composition.Clear();
            categories.Clear();
            foreach(int id in living.Selection)
            {
                var job=Village.Find(id).Role;
                if(!composition.TryGetValue(job,out int number))categories.Add(job);
                composition[job]=number+1;
            }
            hud.Text(R(x+19,y+11,235,36),count+" selected",24,Amber,true);
            hud.Button("CenterGroup",R(x+196,y+10,155,36),"Center group");
            hud.Button("Deselect",R(x+361,y+10,46,36),"×",false,true,23);
            hud.Fill(R(x+419,y+14,1,149),Brass,.75f);
            if(categories.Count<=6)
            {
                for(int i=0;i<categories.Count;i++)
                {
                    Job job=categories[i];
                    float col=x+18+i%3*131,line=y+54+54*(i/3);
                    TradeIcon(R(col,line+3,41,41),job);
                    hud.Text(R(col+43,line,87,23),Career.Profession(job),16,Ivory,true,Left,true);
                    hud.Text(R(col+46,line+21,73,26),"× "+composition[job],18,Sea,true);
                }
            }
            else
            {
                for(int i=0;i<categories.Count;i++)
                {
                    Job job=categories[i];
                    hud.Text(R(x+17+132*(i%3),y+52+22*(i/3),130,22),
                        composition[job]+" "+Career.Profession(job),16,Ivory,true,Left,true);
                }
            }
            hud.Text(R(x+439,y+9,469,35),"Assign eligible workers",19,Amber,true);
            for(int i=0;i<Trades.Length;i++)
            {
                Job role=Trades[i];
                int free=0;
                foreach(int id in living.Selection)
                {
                    var p=Village.Find(id);
                    if(!p.Enrolled && Village.RoleGate(p,role)=="")free++;
                }
                float buttonWidth=i<4?133:178;
                var r=R(x+433+(i<4?i:i-4)*buttonWidth,y+47+(i/4)*58,buttonWidth-5,52);
                string key="Role/"+(int)role;
                bool hover=hud.Hot(key,r,free>0);
                hud.Skin(r,free==0?"Disabled":hover?"Hover":"Button");
                TradeIcon(R(r.x+5,r.y+9,34,34),role);
                hud.Text(R(r.x+39,r.y,r.width-41,52),Career.Profession(role),16,free>0?Ivory:Pale,true,Left,true);
                if(r.Contains(hud.pointer))hud.tip=free+" eligible   ·   Current commitments are preserved.";
                hud.Focus(key,r);
            }
        }

        sealed class PreviewLeg
        {
            public int revision=-1,start,goal;
            public readonly List<int> tiles=new();
        }

        readonly List<PreviewLeg> previews=new();
        KnownPaths previewPaths;
        void DrawInstructions(bool chart)
        {
            if(Modal)return;
            Vector2 Point(int cell)
            {
                int x=Village.X(cell),z=Village.Z(cell);
                return chart?hudMap.position+new Vector2(x,160-z)*(hudMap.width/160):
                    ToUI(V(x,Village.fog[cell]==0?0:w.elevation[cell],z))*ProjectUnits;
            }
            void Dot(Vector2 at,float r,int tint)
            {
                hud.Fill(R(at.x-r,at.y-r,r*2,r*2),Night,.92f,45);
                hud.Fill(R(at.x-r+1,at.y-r+1,r*2-2,r*2-2),tint,1,45);
            }
            if(!chart && selecting && (anchor/hud.U-hud.pointer).sqrMagnitude>32)
            {
                var box=BoundsOf(anchor/hud.U,hud.pointer);
                hud.Fill(box,Sea,.1f);
                hud.Outline(box,Sea,1.8f);
            }
            if(ping>=0 && Time.unscaledTime-pingTime<1.35f)
            {
                var center=Point(ping);
                float r=(chart?7:22)*(1.37f-.37f*Mathf.Clamp01((Time.unscaledTime-pingTime)*3));
                Dot(center,chart?3:5,Amber);
                for(int i=0;i<4;i++)
                {
                    Vector2 off=i switch {0=>Vector2.left,1=>Vector2.right,2=>Vector2.up,_=>Vector2.down};
                    Vector2 cross=new Vector2(-off.y,off.x);
                    var point=center+off*r*.54f;
                    hud.Line(center+(off+cross*.4f)*r,point,chart?1.5f:3f,Sea);
                    hud.Line(center+(off-cross*.4f)*r,point,chart?1.5f:3f,Sea);
                }
            }
            int n=0;
            foreach(int id in living.Selection)
            {
                var p=Village.Find(id);
                if(!chart && living.Selection.Count>1 && residents.TryGetValue(id,out var v))
                {
                    var at=ToUI(v.body.position)*ProjectUnits;
                    float r=Mathf.Clamp(490/cam.orthographicSize,8,43);
                    if(p.Id!=living.SelectedId)
                    {
                        Vector2 edge=at+Vector2.left*r;
                        for(int k=1;k<=8;k++)
                        {
                            float theta=k*Mathf.PI/8;
                            Vector2 pt=at+new Vector2(-Mathf.Cos(theta)*r,Mathf.Sin(theta)*r*.57f);
                            hud.Line(edge,pt,2.4f,Sea);
                            edge=pt;
                        }
                    }
                }
                if(p.Current==null)continue;
                if(p.destination>=0)Dot(Point(p.destination),chart?3:5,Sea);
                if(p.Id!=living.SelectedId)continue;
                int from=p.Current.Travel?p.Current.slot:p.destination>=0?p.destination:p.cell;
                for(int i=1;i<p.instructions.Count;i++)
                {
                    var order=p.instructions[i];
                    int to=order.slot;
                    if(previews.Count<=n)previews.Add(new PreviewLeg());
                    var leg=previews[n++];
                    if(leg.revision!=Village.revision || leg.start!=from || leg.goal!=to)
                    {
                        leg.start=from;leg.goal=to;leg.revision=Village.revision;
                        leg.tiles.Clear();
                        if(Village.KnownWalkable(from) && Village.KnownWalkable(to))
                        {
                            previewPaths??=new KnownPaths(w.n);
                            previewPaths.Search(Village,from,toward:to);
                            if(previewPaths.Found(to))previewPaths.CopyRoute(to,leg.tiles);
                        }
                    }
                    // A dotted bearing in fog is an intention, never a hidden route.
                    if(leg.tiles.Count==0)
                    {
                        Vector2 a=Point(from),b=Point(to);
                        int count=Mathf.Clamp((int)(Vector2.Distance(a,b)/(chart?6:16)),1,44);
                        for(int k=0;k<count;k++)
                            hud.Line(Vector2.Lerp(a,b,(float)k/count),Vector2.Lerp(a,b,(k+.45f)/count),1.6f,Amber,.78f);
                    }
                    else
                    {
                        int last=from;
                        foreach(int tile in leg.tiles)
                        {
                            var a=Point(last);var b=Point(tile);
                            hud.Line(a,Vector2.Lerp(a,b,chart?1:.72f),chart?1:2,Sea,.81f);
                            last=tile;
                        }
                    }
                    Dot(Point(to),chart?3:6,Amber);
                    from=to;
                }
            }
        }
    }
}
