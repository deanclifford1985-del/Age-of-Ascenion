using System;
using System.Collections.Generic;
using System.Linq;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        string SideName=>Field.player.ToString();

        void FieldCanvas()
        {
            if(Field.Finished && fieldOutcome==0)
            {
                fieldOutcome=Field.victor;
                hidePanels=false;
                OpenSheet(Sheet.FieldResults);
            }
            if(hidePanels){hud?.Hide();return;}
            Preferences();
            EnsurePortraits();
            hud??=new CrownCanvas(transform);
            if(!HasPerson && sheet==Sheet.FieldDetails)OpenSheet(Sheet.Closed);
            if(Time.unscaledTime>=confirmUntil)ClearConfirmation();
            hud.Begin(scalePercent,TopLeft(Mouse.current));
            hud.allowInput=!Modal;
            if(!Modal)FieldOverlay();
            FieldHeader();
            FieldSelection();
            MapUI();
            if(HasPerson)FieldDock();
            if(Modal)
            {
                hud.allowInput=true;
                hud.modalStart=hud.controls.Count;
                hud.Fill(R(0,0,HudW,HudH),0x020b17,.64f);
                switch(sheet)
                {
                    case Sheet.Menu:BattleMenu(Dialog("Crownmere Crossing",724,640));break;
                    case Sheet.FieldList:CompanyList(Dialog(SideName+"   ·   Field roster",1128,714));break;
                    case Sheet.FieldDetails:ServiceDetails(Dialog("Service record",944,710));break;
                    case Sheet.FieldOrders:CouncilOfWar(Dialog("Council of war   ·   "+SideName,1168,734));break;
                    case Sheet.FieldResults:
                        string title=Field.Finished?Field.victor==3?"Draw":Field.Won?"Victory":"Defeat":"Battle record";
                        BattleResults(Dialog(title+"   ·   Crownmere Crossing",1006,675));
                        break;
                }
            }
            HudHint();
            hud.End();
        }

        void FieldHeader()
        {
            float width=Mathf.Min(1910,HudW-2*Margin);
            float x=(HudW-width)*.5f,y=TopY;
            hud.Panel("Battle",R(x,y,width,BarSize));
            hud.Badge(R(x+14,y+11,52,52),"Crown",Amber,residents[12].portrait,Field.player==Nation.Grove);
            hud.Text(R(x+79,y+6,300,34),"Crownmere Crossing",24,Amber,true,Left,true);
            hud.Text(R(x+79,y+39,300,26),SideName+"   ·   "+Field.Own.Survivors+" of 12 in the field",17,Ivory);
            float right=x+width-427;
            float center=(x+346+right)/2;
            float span=(right-x-346)/2-125;
            void Progress(FieldCompany side,int sign,int color)
            {
                float left=sign>0?center+105:center-105-span;
                hud.Text(R(left,y+10,span,30),side.nation+"   "+(side.control/10)+" / 180 s",18,color,true,Center);
                hud.Meter(R(left,y+47,span,10),side.control/(float)Crossing.WinTicks,color);
            }
            Progress(Field.crown,-1,Field.player==Nation.Crown?Sea:Hostile);
            Progress(Field.grove,1,Field.player==Nation.Grove?Sea:Hostile);
            hud.Button("Center",R(center-93,y+16,186,42),Field.Finished?"Crossing":Field.Banner,false,true,17);
            TimeButtons(right,y);
            if(Modal)return;
            string text=Field.Finished?Field.ending:aiming==Aim.Strategy?"Choose the "+taskForce+" marker on the field or map   ·   Esc cancels":
                aiming==Aim.Attack?"Choose a destination to attack-move   ·   Esc cancels":
                aiming==Aim.Move?"Choose a destination   ·   Esc cancels":living.Feedback;
            if(aiming==Aim.None && Field.Own.alertUntil>Field.ticks)text=Field.Own.alert;
            if(text.Length==0 && Field.ticks==0)text="Take the keep for 180 s or eliminate the enemy. P starts play.";
            if(text.Length==0 && Field.Own.orders.Count>0)
            {
                var o=(HasPerson?Field.Own.Serving(Principal.id):null)??Field.Own.orders[0];
                text=Field.Own.Find(o.leader).Person.Name+"   ·   "+o.task+"   ·   "+o.decision;
            }
            if(text.Length>0)
            {
                float w=Mathf.Min(HudW-490,hud.LabelWidth(text,17)+38);
                var note=R((HudW-w)*.5f,97,w,39);
                hud.Fill(note,Night,.93f);
                hud.Text(note,text,17,Ivory,true,Center);
            }
        }

        void FieldSelection()
        {
            float x=Margin,y=104;
            hud.Panel("Companies",R(x,y,201,388));
            hud.Button("FieldList",R(x+10,y+10,181,43),"Roster   ·   R");
            for(int i=0;i<5;i++)
            {
                bool Includes(Fighter f)=>f.Alive && (i==0 || i==1 && f.id<6 || i==2 && f.id is >=6 and <=10 ||
                    i==3 && f.id==11 || i==4 && f.id==12);
                var line=Field.Own.units;
                int alive=line.Count(Includes);
                string role=i switch
                {
                    0=>"All   ·   "+alive,1=>Field.player==Nation.Crown?"Swords   ·   "+alive:"Centaurs   ·   "+alive,
                    2=>Field.player==Nation.Crown?"Archers   ·   "+alive:"Dryads   ·   "+alive,
                    3=>line[10].Title,_=>"Commander"
                };
                bool whole=alive==living.Selection.Count && line.All(f=>!Includes(f) || living.Includes(f.id));
                hud.Button("Line/"+i,R(x+10,y+61+i*44,181,39),role,whole,alive>0);
            }
            hud.Button("Orders",R(x+10,y+285,181,43),"Orders   ·   O",Field.Own.orders.Count>0,!Field.Finished);
            hud.Button("Results",R(x+10,y+337,181,41),Field.Finished?"Results":"Record",Field.Finished);
        }

        void FieldDock()
        {
            var f=Principal;
            var p=f.Person;
            int n=living.Selection.Count;
            const float width=953;
            float x=(HudW-width)/2,y=HudH-161;
            hud.Panel("Field commands",R(x,y,width,147));
            Founder(p,R(x+15,y+15,78,78),Amber);
            hud.Experience(R(x+12,y+12,84,84),p.bio.militaryXP%100/100f);
            string name=n==1?p.Name+"   ·   "+f.Title:n+" selected";
            hud.Text(R(x+111,y+9,364,35),name,22,Ivory,true,Left,true);
            var order=Field.Own.Serving(f.id);
            string activity=order==null?f.reason:order.task+"   ·   "+f.reason;
            if(n>1)
            {
                int front=0,bows=0;
                foreach(int id in living.Selection)
                {
                    if(id<=5)front++;
                    else if(id<=10)bows++;
                }
                activity=front+" frontline   ·   "+bows+" bows   ·   "+(n-front-bows)+" support";
            }
            hud.Text(R(x+111,y+46,369,34),activity,17,Sea);
            if(n==1)
            {
                hud.Text(R(x+480,y+9,225,32),$"Health   {f.hp} / {f.stats.health}",17,Ivory,true);
                hud.Meter(R(x+480,y+45,192,11),f.hp/(float)f.stats.health,Sea);
                hud.Meter(R(x+480,y+62,192,7),f.nerve/(float)f.stats.morale,Amber);
            }
            else hud.Text(R(x+481,y+15,200,57),"Shift queues orders",17,Pale,true,Center,false,true);
            hud.Button("Dossier",R(x+697,y+17,129,49),"Record",false,n==1);
            hud.Button("Follow",R(x+834,y+17,104,49),"Follow",follow);
            hud.Fill(R(x+103,y+83,width-116,1),Ice);
            bool can=!Field.Finished;
            hud.Button("Walk",R(x+14,y+94,112,40),"Move",aiming==Aim.Move,can);
            hud.Button("AttackMove",R(x+134,y+94,191,40),"Attack move   A",aiming==Aim.Attack,can);
            hud.Button("Stop",R(x+333,y+94,120,40),"Stop   S",false,can);
            hud.Button("Hold",R(x+461,y+94,120,40),"Hold   H",f.hold,can);
            hud.Button("Withdraw",R(x+589,y+94,154,40),"Retreat",false,can);
            hud.Button("Deselect",R(x+751,y+94,187,40),"Clear   Esc");
        }

        void CompanyList(Rect r)
        {
            float x=r.x,y=r.y;
            hud.Text(R(x+10,y,352,34),"Person and company",18,Pale,true);
            hud.Text(R(x+365,y,260,34),"Health   ·   Morale",18,Pale,true);
            hud.Text(R(x+620,y,310,34),"Service and rank",18,Pale,true);
            foreach(var f in Field.Own.units)
            {
                var p=f.Person;
                float at=y+40+(f.id-1)*46;
                hud.Fill(R(x,at,1074,43),f.id%2==1?Denim:Night,.86f);
                Founder(p,R(x+6,at+2,39,39),f.Alive?Brass:Ice);
                hud.Button("Person/"+f.id,R(x+54,at+2,152,39),p.Name,living.Includes(f.id),f.Alive);
                hud.Text(R(x+221,at,140,43),f.Title,17,Ivory,true);
                hud.Meter(R(x+370,at+14,117,14),f.hp/(float)f.stats.health,Sea);
                hud.Text(R(x+500,at,119,43),f.Alive?f.hp+"   ·   "+f.nerve:"Fallen",17,f.Alive?Ivory:Hostile);
                hud.Text(R(x+620,at,265,43),"Lv "+p.bio.MilitaryLevel+"   ·   "+p.bio.RankName,17,p.bio.commanding?Amber:Pale);
                hud.Button("Inspect/"+f.id,R(x+898,at+2,166,39),p.bio.CanPromote?"Promotion":p.bio.commanding?"Command":"Inspect",p.bio.CanPromote && !Field.Finished,f.Alive);
            }
        }

        void ServiceDetails(Rect r)
        {
            var f=Principal;
            float x=r.x,y=r.y;
            Founder(f.Person,R(x,y+4,87,87),Amber);
            hud.Text(R(x+107,y+5,460,38),f.Person.Name+"   ·   "+f.Title,25,Ivory,true,Left,true);
            hud.Text(R(x+107,y+44,461,35),f.reason,18,Sea);
            hud.Button("FieldList",R(x+690,y+13,194,46),"View roster");
            CombatSheet(f.Person,x,y+101);
            RankButtons(f.Person,x,y+512);
        }

        void CombatSheet(Person p,float x,float y)
        {
            var b=p.bio;
            var s=Village.Stats(p);
            var f=Field?.Own.Find(p.Id);
            hud.Text(R(x,y,404,38),"Combat attributes",23,Amber,true,Left,true);
            hud.Text(R(x+454,y,414,38),"Service level "+b.MilitaryLevel+"   ·   "+b.militaryXP+" XP",21,Amber,true,Left,true);
            void Row(int i,int col,string key,string value)
            {
                float at=x+col*451f,top=y+44+i*43;
                hud.Fill(R(at,top,426,40),i%2==0?Denim:Night,.83f);
                hud.Text(R(at+14,top,235,40),key,17,Pale);
                hud.Text(R(at+233,top,180,40),value,18,Ivory,true,Right);
            }
            Row(0,0,"Health",f==null?s.health.ToString():f.hp+" / "+s.health);
            Row(1,0,"Physical attack",s.physical.ToString());
            Row(2,0,"Magic attack",s.magic.ToString());
            Row(3,0,"Armor",s.armor.ToString());
            Row(4,0,"Magic resistance",s.resistance.ToString());
            Row(5,0,"Morale",f==null?s.morale.ToString():f.nerve+" / "+s.morale);
            Row(0,1,"Attacks per second",s.AttacksPerSecond.ToString("0.00"));
            Row(1,1,"Range",(s.range*.1f).ToString("0.0")+" tiles");
            Row(2,1,"Movement",(s.speed*.01f).ToString("0.00")+" tiles/s");
            Row(3,1,"Accuracy",s.accuracy+"%");
            Row(4,1,"Evasion",s.evasion+"%");
            Row(5,1,"Leadership",b.leadership.ToString());
            hud.Text(R(x,y+317,873,36),f==null?
                $"Issued gear    +{Village.WeaponBonus(p)} attack    ·    +{Village.ArmorBonus(p)} armor    ·    {b.stars} command stars":
                $"This battle    {f.damage} damage    ·    {f.kills} kills    ·    +{f.FieldXP} military XP    ·    {f.withdrawals} withdrawals",
                18,Sea,true);
            hud.Text(R(x,y+357,875,44),$"Loyalty {b.loyalty}    ·    Intelligence {b.intelligence}    ·    Wisdom {b.wisdom}    ·    Will {b.willpower}",17,Pale);
        }

        void BattleResults(Rect r)
        {
            var own=Field.Own;
            bool complete=Field.Finished;
            float x=r.x,y=r.y;
            hud.Text(R(x,y,944,42),(complete?Field.ending:Field.Banner)+"   ·   "+(Field.ticks/600)+":"+((Field.ticks/10)%60).ToString("00"),21,Amber,true);
            void Ledger(FieldCompany side,float left)
            {
                string unit=side==own?"Your army":"Opponent";
                hud.Fill(R(left,y+64,463,378),Denim,.60f);
                hud.Text(R(left+17,y+73,420,42),side.nation+"   ·   "+unit,23,Ivory,true,Left,true);
                void Line(int i,string name,string value)
                {
                    float top=y+119+i*45;
                    hud.Text(R(left+18,top,225,40),name,18,Pale);
                    hud.Text(R(left+242,top,197,40),value,19,Ivory,true,Right);
                    hud.Fill(R(left+16,top+40,431,1),Ice);
                }
                Line(0,"Control",(side.control*.1f).ToString("0.0")+" / 180 s");
                if(!complete && side!=own)
                {
                    hud.Text(R(left+18,y+174,413,96),"Enemy records are sealed until the battle ends.",19,Pale,false,Left,false,true);
                    return;
                }
                Line(1,"Survived",side.Survivors+" / 12");
                Line(2,"Kills",side.units.Sum(f=>f.kills).ToString());
                Line(3,"Effective damage",side.units.Sum(f=>f.damage).ToString());
                Line(4,"Service XP gained",side.units.Sum(f=>f.FieldXP).ToString());
                Line(5,"Lost equipment",side.kit.Count(p=>p.lostWith!=0).ToString());
                Line(6,"Hits / attacks",side.units.Sum(f=>f.hits)+" / "+side.units.Sum(f=>f.strikes));
            }
            Ledger(own,x);
            Ledger(Field.Opponent,x+491);
            hud.Button("FieldList",R(x,y+490,209,53),"My roster");
            hud.Button("Menu",R(x+235,y+490,209,53),"Battle menu");
            hud.Button("Save",R(x+470,y+490,209,53),"Save battle");
            hud.Button(complete?"ReturnTown":"CloseRecord",R(x+705,y+490,244,53),complete?"Settlement":"Continue");
        }
    }
}
