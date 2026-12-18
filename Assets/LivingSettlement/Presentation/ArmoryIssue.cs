using System.Linq;
using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        void PoliciesUI(float x,float y)
        {
            var g=Village;
            hud.Text(R(x,y,471,38),"Issue equipment",23,Amber,true,Left,true);
            hud.Button("ToggleIssue",R(x+778,y,296,45),g.manualIssue?"Manual  ·  Enable auto":"Automatic  ·  Go manual",!g.manualIssue);
            string[] notes={
                "Share upgrades across control groups, then favor the least-equipped soldiers.",
                "Prefer higher officer rank, then military experience.",
                "Prefer soldiers with higher Strength, including inherited bonuses.",
                "Prefer melee fighters, then soldiers closest to the opposing bank.",
                "Equip one control group first. Other soldiers can receive spare equipment."
            };
            for(int i=0;i<notes.Length;i++)
            {
                var mode=(IssuePolicy)i;
                bool selected=g.policy==mode;
                float top=y+58+63*i;
                hud.Button("Policy/"+i,R(x,top,252,54),Settlement.PolicyName(mode),selected);
                hud.Text(R(x+271,top,794,54),notes[i],17,selected?Sea:Ivory,false,Left,false,true);
            }
            hud.Fill(R(x,y+382,1073,1),Brass,.75f);
            hud.Text(R(x,y+400,230,60),"Army priority",20,Amber,true,Left,true);
            for(int i=1;i<=9;i++)
            {
                var r=R(x+222+(i-1)*95,y+402,88,53);
                int n=g.RecallGroup(i).Count(id=>g.Find(id).Military);
                hud.Button("Army/"+i,r,i+"  ·  "+n,g.preferredArmy==i);
                if(r.Contains(hud.pointer))hud.tip="Group "+i+"   ·   "+n+" soldiers. Use Ctrl + "+i+" in the field to set this group.";
            }
        }

        void GearUI(float x,float y)
        {
            var g=Village;
            guards.Clear();
            foreach(var q in g.people)if(!q.bio.dead && q.Military)guards.Add(q);
            hud.Text(R(x,y,308,43),"Service roster   ·   "+guards.Count,22,Amber,true,Left,true);
            if(guards.Count==0)
            {
                hud.ModelBadge(R(x+452,y+104,151,151),Facility.TrainingGrounds,Brass,g.nation);
                hud.Text(R(x,y+282,1074,43),"No soldiers in service yet",22,Ivory,true,Center,true);
                hud.Text(R(x,y+340,1074,42),"Build Training Grounds or an Archery Range. Select a civilian and open Training.",18,Pale,false,Center);
                return;
            }
            int pages=(guards.Count+5)/6;
            guardPage=Mathf.Clamp(guardPage,0,pages-1);
            Pager("GuardPage",x+315,y+2,guardPage,pages);
            if(!guards.Skip(guardPage*6).Take(6).Any(q=>q.Id==guardId))guardId=guards[guardPage*6].Id;
            for(int i=0;i<6 && guardPage*6+i<guards.Count;i++)
            {
                var soldier=guards[guardPage*6+i];
                string key="Guard/"+soldier.Id;
                var r=R(x,y+58+69*i,520,64);
                bool hot=hud.Hot(key,r);
                bool selected=soldier.Id==guardId;
                hud.Fill(r,selected?0x294c71:hot?0x203d5f:i%2==0?Denim:Night,.92f);
                if(selected)hud.Outline(r,Brass,2);
                Founder(soldier,R(x+9,r.y+5,54,54),selected?Amber:Ice);
                hud.Text(R(x+80,r.y+4,285,30),soldier.Name,18,selected?Amber:Ivory,true);
                hud.Text(R(x+80,r.y+32,287,29),EquippedName(soldier.weapon),16,Pale);
                hud.Text(R(x+351,r.y,157,62),"+"+g.WeaponBonus(soldier)+" / +"+g.ArmorBonus(soldier),19,Sea,true,Right);
                hud.Focus(key,r);
            }
            hud.Fill(R(x+536,y,1,469),Brass,.6f);
            float at=x+556;
            var p=g.Find(guardId);
            hud.Text(R(at,y,250,43),p.Name,22,Amber,true,Left,true);
            hud.Button("ToggleIssue",R(at+266,y,252,45),g.manualIssue?"Enable auto issue":"Manage manually");
            for(int i=0;i<3;i++)
            {
                float top=y+59+i*103;
                var slot=(GearSlot)i;
                var item=g.Item(p.Worn(slot));
                var kind=slot==GearSlot.Weapon?Settlement.WeaponFor(p.Role):slot==GearSlot.Body?Kit.Armor:Kit.Helmet;
                hud.Fill(R(at,top,518,94),Denim,.95f);
                hud.GearBadge(R(at+12,top+13,68,68),kind,item?.tier??0,Brass);
                hud.Text(R(at+91,top+6,257,39),item==null?"No helmet":EquippedName(item.id),18,Ivory,true);
                hud.Text(R(at+91,top+47,253,32),item==null?"Optional":BonusFor(kind,item.tier),17,Sea,true);
                if(g.manualIssue)
                {
                    var spare=g.pieces.Where(q=>q.kind==kind && q.Stored && q.tier>(item?.tier??0))
                        .OrderByDescending(q=>q.tier).FirstOrDefault();
                    hud.Button("IssueItem/"+(spare?.id??0),R(at+350,top+5,157,39),spare==null?"No upgrades":spare.tier==4 && hud.U<.9f?"Issue best":"Issue "+Settlement.Quality(spare.tier),
                        false,spare!=null && g.HasArmory,16);
                    hud.Button("Reclaim/"+i,R(at+350,top+49,157,39),"Return",false,item!=null && item.tier!=0 && g.HasArmory,16);
                }
                else hud.Text(R(at+349,top+7,157,79),slot==GearSlot.Body?"Body armor":slot==GearSlot.Weapon?"Weapon":"Head",16,Pale,false,Center);
            }
            hud.Text(R(at,y+372,518,41),"Equipment bonus    +"+g.WeaponBonus(p)+" Attack    +"+g.ArmorBonus(p)+" Armor",17,Sea,true);
            hud.Button("VisitSoldier",R(at,y+424,518,47),"Select in the field");
        }

        void ArmoryCommand(string key,int n)
        {
            var g=Village;
            receipt="";
            void Order(RecipeStep step,int count)
            {
                Kit k=step==RecipeStep.Refine?Kit.Sword:product;
                int level=step==RecipeStep.Refine?0:gearTier;
                int made=0;
                while(made<count && g.CommissionWork(step,k,level)>0)made++;
                receipt=made>0?made+" order"+(made==1?"":"s")+" queued   ·   Materials reserved":"";
                if(made<count)receipt+=(made>0?"   ·   ":"")+g.ProductionGate(step,k,level);
            }
            switch(key)
            {
                case "ForgeTab":armoryTab=n;workPage=0;break;
                case "Product":product=(Kit)n;gearTier=Mathf.Max(1,g.Unlocked(product));break;
                case "Tier":gearTier=n;break;
                case "Refine":Order(RecipeStep.Refine,1);break;
                case "Study":Order(RecipeStep.Research,1);break;
                case "Make":Order(RecipeStep.Make,1);break;
                case "MakeFive":Order(RecipeStep.Make,5);break;
                case "OrderPage":workPage=n;break;
                case "CancelCommission":receipt=g.CancelWork(n)?"Cancelled. All reserved materials returned.":"This order has ended.";break;
                case "ToggleIssue":g.SetPolicy(g.policy,g.preferredArmy,!g.manualIssue);break;
                case "Policy":g.SetPolicy((IssuePolicy)n,Mathf.Max(1,g.preferredArmy),g.manualIssue);break;
                case "Army":g.SetPolicy(IssuePolicy.Army,n,g.manualIssue);break;
                case "GuardPage":guardPage=n;break;
                case "Guard":guardId=n;break;
                case "VisitSoldier":InspectPerson(guardId,"Armory");follow=false;focus=w.Pos(g.Find(guardId).cell);break;
                case "IssueItem":receipt=g.IssuePiece(guardId,n)?"Issued. The previous item returned to stores.":"Item unavailable.";break;
                case "Reclaim":receipt=g.ReturnPiece(guardId,(GearSlot)n)?"Item returned to stores.":"Item unavailable.";break;
                case "HallPlans":
                    OpenSheet(Sheet.Closed);
                    showSites=false;
                    buildOpen=true;
                    blueprint=g.Forge.RecipeFor(RecipeStep.Make,product,gearTier).facility;
                    break;
            }
            if(armoryTab==2 && receipt=="")receipt="Group · soldiers. Ctrl + number sets a group. Priority applies to new issues.";
            if(armoryTab==3 && receipt=="")receipt=g.manualIssue?"Issue the best available upgrade or return an improved item.":"Bonuses show Attack / Armor. Choose Manage manually to move a stored piece.";
        }
    }
}
