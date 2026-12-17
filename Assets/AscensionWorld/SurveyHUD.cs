using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        const int Ink=0x112331, Deep=0x091621, Gold=0xf3cb78, Edge=0xaf813d, Cream=0xfff2cf,
                  Muted=0xbad0cf, Aqua=0x65efef, Slate=0x233d4b;
        GUIStyle regular, bold;
        float Scale => Mathf.Min(Screen.width/1440f,Screen.height/810f);
        float Wide => Screen.width/Scale;
        float High => Screen.height/Scale;
        Rect Chart => new Rect(23,High-212,189,189);
        Rect Dock => new Rect(Wide*.5f-370,High-(pending==null?88:128),740,pending==null?73:113);

        bool OverHud(Vector2 p)
        {
            var q=new Vector2(p.x/Scale,High-p.y/Scale);
            return q.y<79 || Dock.Contains(q) || (q.x<226 && q.y>High-226) ||
                   (q.x>Wide-217 && q.y>High-87);
        }
        static void Bar(Rect r,int color,float alpha=1)
        {
            var c=Shapes.RGB(color);
            c.a=alpha;
            GUI.color=c;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        static void Frame(Rect r,int edge=Edge)
        {
            Bar(new Rect(r.x+2,r.y+4,r.width,r.height),0x061019,.39f);
            Bar(r,Deep);
            r=Rect.MinMaxRect(r.x+2,r.y+2,r.xMax-2,r.yMax-2);
            Bar(r,edge);
            Bar(new Rect(r.x,r.y,r.width,1),Gold);
            Bar(new Rect(r.x+1,r.y+2,r.width-2,r.height-3),Ink);
        }

        void Label(Rect r,string t,int size,int color=Cream,bool strong=false,TextAnchor align=TextAnchor.MiddleCenter)
        {
            var style=strong?bold:regular;
            style.fontSize=size;
            style.alignment=align;
            style.normal.textColor=Shapes.RGB(color);
            GUI.Label(r,t,style);
        }

        bool Button(Rect r,string t,bool lit=false)
        {
            bool hover=r.Contains(Event.current.mousePosition);
            Bar(r,hover||lit?Gold:0x80683f);
            Bar(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),hover?0x375366:lit?0x714c22:Slate);
            Label(r,t,14,lit||hover?Cream:Gold,true);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        static void Diamond(Vector2 p,float r,int color)
        {
            var prev=GUI.matrix;
            GUI.matrix=prev * Matrix4x4.TRS(p,Quaternion.Euler(0,0,45),Vector3.one)
                            * Matrix4x4.Translate(-p);
            Bar(new Rect(p.x-r,p.y-r,2*r,2*r),color);
            GUI.matrix=prev;
        }

        Vector2 ToUI(Vector3 p)
        {
            Vector3 q=cam.WorldToScreenPoint(p);
            return new Vector2(q.x/Scale,High-q.y/Scale);
        }

        void Bearings()
        {
            var point=ToUI(scout);
            if(cam.orthographicSize>16)
            {
                Diamond(point,8,Deep);
                Diamond(point,6,Aqua);
                Diamond(point,3,Blue);
            }
            else
            {
                var p=ToUI(scout+Vector3.up*(map==12?2.94f:2.07f)*Mathf.Max(1,cam.orthographicSize*.085f));
                Diamond(p,5,Deep);
                Diamond(p,3.6f,Aqua);
            }
            for(int i=0;i<route.Count;i+=Mathf.Max(1,(int)(cam.orthographicSize/11)))
            {
                if(i==0 || i==route.Count-1) continue;
                var p=ToUI(w.Pos(route[i]));
                Bar(new Rect(p.x-2,p.y-2,4,4),Cream,.82f);
            }
            if(route.Count>0)
            {
                Vector2 goal=ToUI(w.Pos(route[route.Count-1]));
                Diamond(goal,8,Deep); Diamond(goal,6,Gold); Diamond(goal,3,Ink);
            }
            var pointer=Event.current.mousePosition;
            foreach(var a in w.sites)
            {
                if(!all && seen[w.Site(a)].r==0) continue;
                Vector2 q=ToUI(w.Pos(w.Site(a))+Vector3.up*.9f);
                if(map==12 && cam.orthographicSize>=30)
                {
                    bool crown=a.k=="Island";
                    bool food=a.k=="Fish" || a.k=="Berries" || a.k=="Deer";
                    int rim=a.used?Muted:crown?Gold:food?0x87d6b0:0xe5ad76;
                    float radius=crown?12:9;
                    Bar(new Rect(q.x-radius-1,q.y-radius-1,2*radius+2,2*radius+2),Deep);
                    Bar(new Rect(q.x-radius,q.y-radius,2*radius,2*radius),rim);
                    Bar(new Rect(q.x-radius+1,q.y-radius+1,2*radius-2,2*radius-2),Ink);
                    if(crown)
                    {
                        for(int t=-1;t<=1;t++)
                            Bar(new Rect(q.x+5*t-2,q.y-(t==0?6:3),4,t==0?10:7),Gold);
                        Bar(new Rect(q.x-7,q.y+3,14,2),Gold);
                    }
                    else
                    {
                        // Seven rows of five pixels, most significant bit on the left.
                        string glyph=a.k switch
                        {
                            "Chest"    => "000E1F111B1F00",
                            "Crypt"    => "0E11151515151F",
                            "Ruins"    => "041F000A0A0A1F",
                            "Refugees" => "04040A0A151511",
                            "Fish"     => "0006091F190600",
                            "Deer"     => "11151F0A0E0404",
                            "Berries"  => "060C001B1B0E04",
                            "Gold"     => "00040E1F0E0400",
                            "Stone"    => "000E1211191F00",
                            _          => "0000040E040000"
                        };
                        for(int row=0;row<7;row++)
                        {
                            int bits=System.Int32.Parse(glyph.Substring(2*row,2),System.Globalization.NumberStyles.HexNumber);
                            for(int col=0;col<5;col++)
                                if((bits & (16>>col))!=0)
                                    Bar(new Rect(q.x-5+2*col,q.y-7+2*row,2,2),rim);
                        }
                    }
                }
                else if(cam.orthographicSize>=30)
                {
                    Diamond(q,5,Deep);
                    Diamond(q,3.6f,a.used?Muted:Gold);
                }
                if((q-pointer).sqrMagnitude>Mathf.Pow(Mathf.Clamp(470/cam.orthographicSize,14,68),2)) continue;
                var r=new Rect(q.x-69,q.y-61,138,31);
                Frame(r);
                Label(r,a.k+(a.used?"   /   Visited":""),14,Gold,true);
                break;
            }
        }

        void Header()
        {
            Frame(new Rect(14,14,275,65));
            Diamond(new Vector2(49,46),18,Gold);
            Diamond(new Vector2(49,46),16,0x1b4483);
            Label(new Rect(29,27,40,38),map.ToString("00"),17,Cream,true);
            Label(new Rect(85,19,199,31),w.lake?"CROWNMERE":"RIVERLANDS",19,Cream,true,TextAnchor.MiddleLeft);
            Label(new Rect(86,45,190,23),(east?"East":"West")+" bank   /   Seed "+w.seed,14,Gold,false,TextAnchor.MiddleLeft);

            float x=Wide*.5f-288;
            Frame(new Rect(x,14,395,46));
            Label(new Rect(x+6,16,95,41),"Gold   "+gold,15,Gold,true);
            Label(new Rect(x+101,16,95,41),"Party   +"+people,15,Cream,true);
            Label(new Rect(x+196,16,85,41),"Keys   "+token,15,Gold,true);
            Label(new Rect(x+281,16,109,41),relic==0?"No relic":relic==1?"Far sight":"Swift step",14,relic==0?Muted:Aqua);
            for(int i=1;i<=3;i++) Bar(new Rect(x+6+i*93,27,1,19),Edge);

            x=Wide-584;
            Frame(new Rect(x,14,570,49));
            if(Button(new Rect(x+8,22,99,33),"Next map")) { map=map%12+1; LoadMap(); }
            if(Button(new Rect(x+112,22,101,33),"Island #12",map==12)) { map=12; LoadMap(); }
            if(Button(new Rect(x+218,22,92,33),"Restart")) LoadMap();
            if(Button(new Rect(x+315,22,125,33),"Swap & reset")) { east=!east; LoadMap(); }
#if UNITY_EDITOR
            if(Button(new Rect(x+445,22,117,33),all?"Restore fog":"QA reveal",all)) ToggleReveal();
#endif
        }

        void PanChart(Vector2 fraction)
        {
            follow=false;
            focus=V(160*fraction.x,0,160*(1-fraction.y));
        }
        void Minimap()
        {
            Rect r=Chart;
            Frame(new Rect(r.x-9,r.y-9,r.width+18,r.height+18));
            GUI.DrawTexture(r,mini);
            for(int j=0;j<4;j++)
            {
                Vector2 corner=new Vector2((j%2==0?r.x:r.xMax),(j<2?r.y:r.yMax));
                Diamond(corner,6,Deep);
                Diamond(corner,4,Gold);
            }
            var ev=Event.current;
            if(ev.type==EventType.MouseDown && ev.button==0 && r.Contains(ev.mousePosition))
            {
                PanChart((ev.mousePosition-r.position)/r.width);
                ev.Use();
            }
            
            Vector2 MiniPoint(Vector3 p) => r.position+new Vector2(p.x,160-p.z)*(r.width/160);
            Vector2 Corner(float x,float y)
            {
                var ray=cam.ViewportPointToRay(V(x,y,0));
                return MiniPoint(ray.GetPoint(-ray.origin.y/ray.direction.y));
            }
            void Line(Vector2 a,Vector2 b)
            {
                Vector2 delta=b-a;
                float lo=0,hi=1;
                for(int j=0;j<2;j++)
                {
                    if(Mathf.Abs(delta[j])<.001f)
                    {
                        if(a[j]<r.min[j] || a[j]>r.max[j])return;
                        continue;
                    }
                    float x=(r.min[j]-a[j])/delta[j],y=(r.max[j]-a[j])/delta[j];
                    lo=Mathf.Max(lo,Mathf.Min(x,y)); hi=Mathf.Min(hi,Mathf.Max(x,y));
                }
                if(lo>=hi) return;
                var m=GUI.matrix;
                float angle=Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg;
                GUI.matrix=m*Matrix4x4.TRS(a+delta*lo,Quaternion.Euler(0,0,angle),Vector3.one);
                Bar(new Rect(0,0,delta.magnitude*(hi-lo),1.3f),Cream,.78f);
                GUI.matrix=m;
            }
            var sw=Corner(0,0); var ne=Corner(1,1); var nw=Corner(0,1); var se=Corner(1,0);
            Line(sw,se);Line(se,ne);Line(ne,nw);Line(nw,sw);
            if (living) { SettlementMarkers(r); return; }
            Diamond(MiniPoint(scout),5,Deep);
            Diamond(MiniPoint(scout),3.6f,Aqua);

        }

        void Actions()
        {
            var r=Dock;
            Frame(r);
            var caption=message;
            if(pending!=null) caption=pending.k.ToUpperInvariant()+"    /    "+caption;
            else if(route.Count>0) caption="Travelling    /    "+route.Count+(route.Count==1?" step":" steps")+" remaining";
            if(soil && pending==null)
            {
                int target=route.Count>0 ? route[route.Count-1] : cell;
                caption= w.tiles[target]==5 ? "Crossing    /    No soil" :
                    (route.Count>0?"Destination":"Scout position")+"    /    Fertility "+w.soil[target]+" of 100";
            }
            Label(new Rect(r.x+8,r.y+5,r.width-16,30),caption,16,Cream,true);
            if(pending!=null)
            {
                string left="Record site",right=null;
                switch(pending.k)
                {
                    case "Chest": left="Take 50 gold";right="Take key";break;
                    case "Refugees": left="Welcome three";break;
                    case "Ruins": left="Restore watch beacon";right="Recover 35 gold";break;
                    case "Crypt":
                        if(relic!=0 || token==0) left=null;
                        else { left="Far sight (18 tiles)";right="Swift step (+42%)"; }
                        break;
                }
                if(left!=null && Button(new Rect(r.center.x-(right==null?110:225),r.y+39,220,32),left)) Choose(0);
                if(right!=null && Button(new Rect(r.center.x+5,r.y+39,220,32),right)) Choose(1);
                if(left==null) Label(new Rect(r.x,r.y+37,r.width,33),"Right-click another clearing to leave.",15,Gold);
            }
            Bar(new Rect(r.x+25,r.yMax-35,r.width-50,1),0x4b5151);
            Label(new Rect(r.x,r.yMax-33,r.width,28),"RMB  Move      WASD  Pan      Q / E  Rotate      Wheel  Zoom      Space  Center      F  Fertility",14,Muted);
            var p=new Rect(Wide-207,High-74,193,59);
            Frame(p);
            if(soil)
            {
                Label(new Rect(p.x,p.y+3,p.width,25),"FERTILITY",14,Gold,true);
                for(int j=0;j<3;j++)
                {
                    Bar(new Rect(p.x+11+57*j,p.y+35,10,10),j==0?0xb85629:j==1?0xf0c652:0x19ca78);
                    Label(new Rect(p.x+24+57*j,p.y+27,43,25),j==0?"Low":j==1?"Mid":"70+",13);
                }
            }
            else
            {
                Label(new Rect(p.x,p.y+4,p.width,24),all?"QA   /   REVEALED":"SCOUT VISION",14,Gold,true);
                Label(new Rect(p.x,p.y+25,p.width,26),all?"Restart for blind play":Sight+" tiles    /    "+(follow?"Follow":"Free pan"),14,Muted);
            }
            if(GUI.Button(p,GUIContent.none,GUIStyle.none)) soil=!soil;
        }

        void OnGUI()
        {
            if(w==null) return;
            if(regular==null)
            {
                regular=new GUIStyle(GUI.skin.label);
                bold=new GUIStyle(regular){fontStyle=FontStyle.Bold};
            }
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(V(Scale,Scale,1));
            if (living) { SettlementHUD(); GUI.matrix=old; return; }
            if(Event.current.type==EventType.Repaint) Bearings();
            Header();
            Minimap();
            Actions();
            GUI.matrix=old;
        }
    }
}
