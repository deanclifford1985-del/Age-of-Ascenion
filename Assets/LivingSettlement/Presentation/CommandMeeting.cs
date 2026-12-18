using System;
using System.Collections.Generic;
using System.Linq;
using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        int marshal,guarded,objective,assemblySeconds,safety;
        Mission taskForce;
        readonly List<int> detail=new();
        FieldOrder briefing;
        Rect operationsMap;
        string dispatchNote="";
        static readonly string[] Instruction=
        {
            "Take a guard position near your marker. Hold the line and answer threats in reach.",
            "Move between the present rally point and a second marker. Turn back after each sweep.",
            "Enter the marked area and hold it. Only the circle around the keep scores control.",
            "Strike near the marker, prefer vulnerable bows and withdraw after the attack.",
            "Advance on the marker. Engage local resistance and press toward visible enemies.",
            "Keep close to the chosen ally. Cover the ally when it moves and engage threats nearby.",
            "Break contact immediately, move to the marker and hold at the fallback position.",
            "Bring the living company together at the marker and restore the formation."
        };

        void MeetCommand(int leader=0)
        {
            if(Field.Finished)return;
            var side=Field.Own;
            var active=side.Officers.OrderByDescending(f=>f.Person.bio.Capacity).ThenBy(f=>f.id);
            if(leader<=0 && HasPerson)leader=side.Serving(Principal.id)?.leader??Principal.id;
            var officer=active.FirstOrDefault(f=>f.id==leader)??active.FirstOrDefault();
            if(officer==null)
            {
                living.Notice("No officer on duty. Promote or recall a veteran from the roster.");
                OpenSheet(Sheet.FieldList);
                return;
            }
            marshal=officer.id;
            var serving=side.Leading(marshal);
            assemblySeconds=serving?.rally??3;
            safety=serving?.retreat??30;
            taskForce=serving?.task??Mission.Capture;
            objective=serving?.marker??Field.Center;
            guarded=serving?.ward??0;
            detail.Clear();
            if(serving!=null)detail.AddRange(serving.force);
            PlanCouncil(serving==null);
        }

        void PlanCouncil(bool recommend=false)
        {
            var side=Field.Own;
            if(side.Find(marshal) is not {Alive:true} leader || !leader.Person.bio.commanding)
            {
                OpenSheet(Sheet.Closed);
                living.Notice("Officer unavailable. Open the roster for a new appointment.");
                return;
            }
            if(taskForce!=Mission.Escort)guarded=0;
            else if(guarded==marshal || side.Find(guarded)?.Alive!=true)
                guarded=side.units.FirstOrDefault(f=>f.Alive && f.id!=marshal)?.id??0;
            if(recommend)
            {
                detail.Clear();
                detail.AddRange(Field.Recommend(side,marshal,taskForce,objective,guarded));
            }
            else detail.RemoveAll(id=>!Field.Eligible(side,marshal,id,guarded));
            briefing=Field.Propose(side,marshal,taskForce,objective,detail,assemblySeconds,taskForce==Mission.Retreat?0:safety,guarded);
            dispatchNote="";
            OpenSheet(Sheet.FieldOrders);
        }

        void ChooseGround(int cell)
        {
            if(!Field.OnField(cell))
            {
                aiming=Aim.Strategy;
                living.Notice("Choose a location inside the battlefield.");
                return;
            }
            objective=cell;
            PlanCouncil();
        }

        void CouncilCommand(string action,int number)
        {
            var side=Field.Own;
            switch(action)
            {
                case "Officer":
                    var officers=side.Officers.Select(f=>f.id).ToList();
                    MeetCommand(officers[(officers.IndexOf(marshal)+1)%officers.Count]);
                    return;
                case "Mission":
                    taskForce=(Mission)number;
                    if(taskForce==Mission.Capture)objective=Field.Center;
                    if(taskForce is Mission.Retreat or Mission.Regroup)objective=side.Home;
                    if(taskForce is Mission.Raid or Mission.Assault)objective=Field.Opponent.Home;
                    break;
                case "Detail":
                    if(!detail.Remove(number) && Field.Eligible(side,marshal,number,guarded) &&
                        detail.Count<side.Find(marshal).Person.bio.Capacity)detail.Add(number);
                    break;
                case "Advisers":PlanCouncil(true);return;
                case "ClearDetail":detail.Clear();break;
                case "Rally":assemblySeconds=number;break;
                case "Safety":safety=number;break;
                case "MarkHere":
                    if(!operationsMap.Contains(hud.pointer))return;
                    int x=Mathf.RoundToInt(Mathf.Lerp(Crossing.LowX,Crossing.HighX,
                        (hud.pointer.x-operationsMap.x)/operationsMap.width));
                    int z=Mathf.RoundToInt(Mathf.Lerp(Crossing.HighZ,Crossing.LowZ,
                        (hud.pointer.y-operationsMap.y)/operationsMap.height));
                    ChooseGround(w.ID(x,z));
                    return;
                case "Terrain":
                    OpenSheet(Sheet.Closed);
                    aiming=Aim.Strategy;
                    return;
                case "Point":ChooseGround(number==0?side.Home:number==1?Field.Center:Field.Opponent.Home);return;
                case "Ward":
                    var allies=side.units.Where(f=>f.Alive && f.id!=marshal).Select(f=>f.id).ToList();
                    if(allies.Count>0)guarded=allies[(allies.IndexOf(guarded)+1)%allies.Count];
                    break;
                case "Dismiss":
                    if(Field.RecallOrder(side,marshal))
                    {
                        OpenSheet(Sheet.Closed);
                        living.Notice("Order recalled. Hold until new instructions.");
                    }
                    return;
                case "Dispatch":
                    if(briefing==null)return;
                    bool confirm=taskForce!=Mission.Retreat && Field.NeedConsent(side,marshal,detail);
                    if(confirm && !Confirm("Loyalty"))return;
                    if(Field.Deploy(side,briefing,confirm))
                    {
                        var issued=side.Leading(marshal);
                        OpenSheet(Sheet.Closed);
                        living.SelectSet(new[]{marshal}.Concat(issued.force).ToList());
                        MarkDestination(issued.marker);
                        living.Notice(side.Find(marshal).Person.Name+"   ·   "+issued.task+"   ·   "+issued.count+
                            (living.Rate==0?"   ·   P to begin":""));
                    }
                    else
                    {
                        PlanCouncil();
                        dispatchNote="The company changed. Check the new roll before issuing orders.";
                    }
                    return;
            }
            PlanCouncil();
        }

        void BriefingMap(Rect r)
        {
            operationsMap=r;
            hud.Map(r,mini,new Rect(.20f,54f/160f,.6f,52f/160f));
            hud.Outline(r,Brass,1.5f);
            float sx=r.width/(Crossing.HighX-Crossing.LowX);
            float sy=r.height/(Crossing.HighZ-Crossing.LowZ);
            Vector2 Point(int k)=>new(r.x+sx*(k%w.n-Crossing.LowX),r.y+sy*(Crossing.HighZ-k/w.n));
            void Dot(int cell,float d,int tint)
            {
                var p=Point(cell);
                hud.Fill(R(p.x-d*.5f-1,p.y-d*.5f-1,d+2,d+2),Night,1,45);
                hud.Fill(R(p.x-d*.5f,p.y-d*.5f,d,d),tint,1,45);
            }
            if(taskForce!=Mission.Escort && hud.Hot("MarkHere",r))hud.tip="Click the map to choose a position.";
            var keep=Point(Field.Center);
            Vector2 corner=keep+new Vector2(sx*Crossing.Radius,0);
            for(int i=1;i<=36;i++)
            {
                float a=i*Mathf.PI/18;
                var point=keep+new Vector2(sx*Mathf.Cos(a),sy*Mathf.Sin(a))*Crossing.Radius;
                hud.Line(corner,point,1.5f,Ivory,.85f);
                corner=point;
            }
            hud.Fill(R(keep.x-6,keep.y-6,12,12),Night);
            hud.Outline(R(keep.x-6,keep.y-6,12,12),Brass,2);
            var plan=briefing;
            if(plan!=null)
            {
                int last=plan.anchor;
                // Draw long straight stretches in one pass.
                for(int i=0;i<plan.route.Count;i++)
                {
                    int k=plan.route[i];
                    if(i+1<plan.route.Count && plan.route[i+1]-k==k-(i==0?plan.anchor:plan.route[i-1]))continue;
                    hud.Line(Point(last),Point(k),5,Night,.85f);
                    hud.Line(Point(last),Point(k),2.5f,Amber);
                    last=k;
                }
            }
            foreach(var f in Field.Own.units)
                if(f.Alive)Dot(f.Cell,f.id==marshal?10:5,detail.Contains(f.id) || f.id==marshal?Sea:Ivory);
            foreach(var f in Field.Opponent.units)
                if(f.Alive && Field.Own.Sees(f.Cell))Dot(f.Cell,7,Hostile);
            if(plan!=null)Dot(plan.marker,12,Amber);
        }

        void CouncilOfWar(Rect area)
        {
            var side=Field.Own;
            var officer=side.Find(marshal);
            var career=officer.Person.bio;
            var current=side.Leading(marshal);
            float x=area.x,y=area.y,v=x+570;
            Founder(officer.Person,R(x,y+3,72,72),Amber);
            hud.Text(R(x+88,y,309,37),officer.Person.Name+"   ·   "+career.RankName,22,Amber,true,Left,true);
            hud.Text(R(x+88,y+38,455,34),$"Intellect {career.intelligence}    ·    Wisdom {career.wisdom}    ·    Leadership {career.leadership}",17,Pale);
            hud.Button("Officer",R(x+400,y+1,140,36),"Next officer",false,side.Officers.Count()>1,16);
            hud.Fill(R(x+554,y+3,1,538),Ice);
            for(int i=0;i<8;i++)
            {
                var order=(Mission)i;
                hud.Button("Mission/"+i,R(x+i%4*137,y+86+(i/4)*48,129,41),order.ToString(),order==taskForce,
                    order!=Mission.Escort || side.Survivors>=2);
            }
            hud.Text(R(x,y+180,541,58),Instruction[(int)taskForce],17,Ivory,false,Left,false,true);
            BriefingMap(R(x+1,y+244,538,238));
            if(taskForce==Mission.Escort)
            {
                var ward=side.Find(guarded);
                hud.Button("Ward",R(x,y+494,540,42),ward==null?"No escort available":
                    "Protect   ·   "+ward.Person.Name+"   ·   "+ward.Title+"     ›",true,ward!=null);
            }
            else
            {
                hud.Button("Point/0",R(x,y+494,106,42),"Bank");
                hud.Button("Point/1",R(x+112,y+494,100,42),"Keep");
                hud.Button("Point/2",R(x+218,y+494,133,42),"Far bank");
                hud.Button("Terrain",R(x+357,y+494,183,42),"Pick on field");
            }
            hud.Text(R(v,y,225,45),"Company   ·   "+detail.Count+" / "+career.Capacity,21,Amber,true,Left,true);
            hud.Button("Advisers",R(v+235,y+2,192,42),"Recommend");
            hud.Button("ClearDetail",R(v+435,y+2,106,42),"Clear");
            foreach(var f in side.units)
            {
                var p=f.Person;
                int i=f.id-1;
                float col=v+i%3*182,row=y+57+i/3*59;
                bool chosen=detail.Contains(f.id);
                bool can=Field.Eligible(side,marshal,f.id,guarded) && (chosen || detail.Count<career.Capacity);
                bool doubts=p.bio.loyalty<30;
                string key="Detail/"+f.id;
                var box=R(col,row,176,53);
                bool hover=hud.Hot(key,box,can);
                int border=chosen?Sea:f.id==marshal?Amber:hover?Ivory:Ice;
                hud.Fill(box,chosen?0x164755:Night);
                hud.Outline(box,border,chosen?1.8f:1);
                Founder(p,R(col+7,row+7,39,39),border);
                string state=!f.Alive?"Fallen":f.id==marshal?"Officer":f.id==guarded?"Protected":
                    !can?"Unavailable":doubts?"Loyalty "+p.bio.loyalty:f.Title;
                hud.Text(R(col+53,row+1,119,26),p.Name,17,chosen?Ivory:border,true);
                hud.Text(R(col+53,row+25,121,25),state,16,doubts && can?Warning:chosen?Sea:Pale);
                if(hover)hud.tip=p.Name+"   ·   "+f.Title+"   ·   "+f.HealthPercent+"% health   ·   Loyalty "+p.bio.loyalty;
            }
            bool immediate=taskForce is Mission.Retreat or Mission.Regroup;
            hud.Text(R(v,y+297,544,30),"Rally time limit",18,Amber,true);
            hud.Text(R(v,y+384,544,30),"Retreat at remaining company health",18,Amber,true);
            for(int i=0;i<5;i++)
            {
                int seconds=i switch { 0=>0,1=>3,2=>5,3=>10,_=>30 };
                int percent=i*15;
                hud.Button("Rally/"+seconds,R(v+i*110,y+333,101,40),seconds==0?"Now":seconds+" s",
                    (immediate?0:assemblySeconds)==seconds,!immediate || seconds==0);
                hud.Button("Safety/"+percent,R(v+i*110,y+420,101,40),percent==0?"Off":percent+"%",
                    (taskForce==Mission.Retreat?0:safety)==percent,taskForce!=Mission.Retreat || percent==0);
            }
            var orderPlan=briefing;
            if(orderPlan!=null)
            {
                int duration=Field.ArrivalSeconds(side,officer,orderPlan);
                var time=((orderPlan.depart-Field.ticks)*.1f).ToString("0.0");
                hud.Text(R(v,y+474,540,31),"Marker   "+Village.Tile(orderPlan.marker)+"    ·    "+orderPlan.route.Count+" tiles",17,Sea,true);
                hud.Text(R(v,y+505,544,31),"Rally   "+time+" s    ·    Estimated march   "+duration+" s",17,Pale);
            }
            hud.Fill(R(x,y+549,area.width,1.5f),Brass);
            bool doubt=taskForce!=Mission.Retreat && Field.NeedConsent(side,marshal,detail);
            string note=current==null?"Direct control. Give an order to entrust the company to this officer.":
                current.task+"   ·   "+current.decision;
            if(doubt)note=confirmation=="Loyalty"?"Low loyalty. Confirm to include the marked soldier.":
                "Low loyalty. Remove the marked soldier or confirm the risk.";
            if(dispatchNote!="")note=dispatchNote;
            hud.Text(R(x,y+561,662,63),note,17,doubt?Warning:Ivory,true,Left,false,true);
            hud.Button("Dismiss",R(v+110,y+567,161,51),"Recall",false,current!=null);
            hud.Button("Dispatch",R(v+284,y+567,256,51),confirmation=="Loyalty"?"Confirm order":
                current==null?"Issue order":"Replace order",true,briefing!=null);
        }
    }
}
