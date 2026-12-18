using System.Collections.Generic;
using System.Linq;
using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        int armoryTab,gearTier=1,workPage,guardPage,guardId;
        Kit product;
        string receipt="";
        readonly List<WorkshopOrder> benchRows=new();
        readonly List<Person> guards=new();
        void ResetArmory()
        {
            workPage=guardPage=guardId=armoryTab=0;
            product=Kit.Sword;
            gearTier=1;
            receipt="";
        }

        void OpenArmory(int id=0)
        {
            if(!Village.founded)return;
            OpenSheet(Sheet.Armory);
            receipt="";
            armoryTab=0;
            if(Village.Find(id) is {Military:true} p && !p.bio.dead)
            {
                armoryTab=3;
                guardId=id;
                guardPage=Village.people.Count(q=>q.Id<id && q.Military && !q.bio.dead)/6;
            }
        }

        string PolicyText=>Settlement.PolicyName(Village.policy)+(Village.policy==IssuePolicy.Army?" "+Village.preferredArmy:"");
        static string CostText(Recipe r)=>r.wood+" Wood"+(r.metal>0?" + "+r.metal+" Metal":"")+
            (r.stone>0?" + "+r.stone+" Stone":"");
        static string BonusName(Kit k)=>k is Kit.Sword or Kit.Bow?"Attack":"Armor";
        string BonusFor(Kit k,int tier)=>"+"+Village.Forge.Bonus(k,tier)+" "+BonusName(k);
        string EquippedName(int id)=>Village.Item(id) is Piece item?Settlement.ItemName(item.kind,item.tier):"Empty";

        void ArmoryUI(Rect r)
        {
            float x=r.x,y=r.y;
            var g=Village;
            int workers=g.people.Count(p=>!p.bio.dead && p.Role==Job.Artisan && !p.Enrolled);
            hud.Text(R(x+493,y-64,462,39),$"{g.wood} Wood     ·     {g.stone} Stone     ·     {g.metal} Metal",19,Ivory,true,Right);
            string[] tabs={"Production","Orders  ·  "+g.OpenOrders,"Distribution","Soldiers"};
            for(int i=0;i<tabs.Length;i++)
                hud.Button("ForgeTab/"+i,R(x+i*169,y,163,46),tabs[i],armoryTab==i);
            hud.Text(R(x+682,y,391,44),$"{workers} Artisan"+(workers==1?"":"s")+"   ·   "+
                (g.manualIssue?"Manual issue":PolicyText),17,Sea,true,Right);

            if(armoryTab==0)ProductionUI(x,y+64);
            if(armoryTab==1)OrdersUI(x,y+64);
            if(armoryTab==2)PoliciesUI(x,y+64);
            if(armoryTab==3)GearUI(x,y+64);
            hud.Fill(R(x,y+551,1075,1),Brass,.82f);
            string help=workers==0?"Assign an Artisan. Right-click a completed workshop to give it first priority.":
                g.HasArmory?"Study a tier, then make one piece per soldier. Research alone grants no equipment.":
                "Build an Armory to store and issue improved gear. Refining and research can start earlier.";
            hud.Text(R(x+2,y+557,920,44),receipt!=""?receipt:help,17,receipt==""?Pale:Amber,true,Left,false,true);
            hud.Button("HallPlans",R(x+930,y+558,144,42),"Workshops");
        }

        void ProductionUI(float x,float y)
        {
            var g=Village;
            var f=g.Forge;
            for(int i=0;i<4;i++)
            {
                var kind=(Kit)i;
                int tier=g.Unlocked(kind);
                string key="Product/"+i;
                var rect=R(x+270*i,y,264,78);
                bool sel=product==kind;
                bool hot=hud.Hot(key,rect);
                hud.Skin(rect,sel?"Selected":hot?"Hover":"Button");
                hud.GearBadge(R(rect.x+12,y+8,61,61),kind,Mathf.Max(1,tier),sel?Night:Brass);
                hud.Text(R(rect.x+84,y+5,168,36),kind==Kit.Armor?"Body armor":kind.ToString(),21,sel?Night:Ivory,true,Left,true);
                hud.Text(R(rect.x+84,y+40,170,29),tier==0?"Basic":Settlement.Quality(tier)+(tier==4 && hud.U<.85f?"":"  ·  "+tier+"/4"),17,sel?Night:Sea,true);
                hud.Focus(key,rect);
            }

            var plan=f.RecipeFor(RecipeStep.Make,product,gearTier);
            float right=x+541;
            hud.Text(R(x+2,y+94,315,37),"Equipment tiers",22,Amber,true,Left,true);
            hud.Text(R(x+317,y+94,189,37),g.DisplayName(plan.facility),17,Pale,true,Right);
            for(int n=1;n<=4;n++)
            {
                var row=R(x,y+137+(n-1)*61,510,56);
                string key="Tier/"+n;
                bool chosen=gearTier==n;
                bool hot=hud.Hot(key,row);
                bool known=n<=g.Unlocked(product);
                hud.Fill(row,chosen?0x294c71:hot?0x203d5f:n%2==0?Night:Denim,.93f);
                if(chosen)hud.Outline(row,Brass,1.7f);
                hud.GearBadge(R(x+9,row.y+6,44,44),product,n,chosen?Amber:Ice);
                hud.Text(R(x+64,row.y,158,56),Settlement.Quality(n),18,chosen?Amber:Ivory,true);
                hud.Text(R(x+222,row.y,139,56),BonusFor(product,n),17,Sea,true);
                hud.Text(R(x+352,row.y,143,56),known?"Unlocked":n==g.Unlocked(product)+1?"Study next":"Locked",16,known?Sea:Pale,false,Right);
                hud.Focus(key,row);
            }
            hud.Fill(R(x+524,y+99,1,278),Brass,.68f);
            var stats=g.SupplyReport(product,gearTier);
            string title=Settlement.ItemName(product,gearTier);
            hud.Text(R(right,y+94,377,37),title,22,Amber,true,Left,true);
            hud.Text(R(right+357,y+96,172,35),stats.orders+" queued",17,Pale,false,Right);
            hud.Text(R(right,y+138,309,32),$"{stats.equipped} equipped   /   {stats.eligible} eligible",18,Ivory,true);
            hud.Text(R(right+312,y+138,217,32),stats.stored+" stored",18,Sea,true,Right);
            hud.Meter(R(right,y+176,528,9),stats.eligible==0?0:(stats.eligible-stats.missing)/(float)stats.eligible,Sea);
            string estimate=stats.Seconds<0?"No output":stats.Seconds==0?"Covered":$"~{stats.Seconds/60}m {stats.Seconds%60}s";
            hud.Text(R(right,y+193,360,31),stats.missing+" below this tier   ·   "+stats.lost+" lost",16,Pale);
            hud.Text(R(right+318,y+193,211,31),$"{stats.perMinute}/min   ·   {estimate}",16,Sea,true,Right);
            string blocked=g.ProductionGate(RecipeStep.Research,product,gearTier);
            Recipe study=f.RecipeFor(RecipeStep.Research,product,gearTier);
            string studyLabel=gearTier<=g.Unlocked(product)?"Researched":blocked!=""?blocked:"Study  ·  "+CostText(study)+"  ·  "+study.seconds+"s";
            hud.Button("Study",R(right,y+235,530,43),studyLabel,false,blocked=="");
            hud.Text(R(right,y+283,530,33),CostText(plan)+"   ·   "+plan.seconds+"s base labor per piece",17,Ivory,true);
            string gate=g.ProductionGate(RecipeStep.Make,product,gearTier);
            hud.Button("Make",R(right,y+321,314,51),gate!=""?gate:"Make one",true,gate=="",18);
            hud.Button("MakeFive",R(right+322,y+321,208,51),"Up to five",false,gate=="");
            if(hud.pointer.y>y+131 && hud.pointer.y<y+227 && hud.pointer.x>right)
                hud.tip="Bar includes higher tiers. Estimated time uses stored items and output in the last 60 seconds.";
            hud.Fill(R(x,y+392,1075,86),Denim,.93f);
            hud.ModelBadge(R(x+14,y+402,66,66),Facility.Blacksmith,Brass,g.nation);
            Recipe smelt=f.RecipeFor(RecipeStep.Refine);
            hud.Text(R(x+95,y+397,570,39),"Refine   ·   "+smelt.output+" Metal",21,Amber,true,Left,true);
            hud.Text(R(x+96,y+435,609,34),CostText(smelt)+"   ·   "+smelt.seconds+"s base labor   ·   "+g.heldMetal+" Metal reserved",17,Pale);
            string stop=g.ProductionGate(RecipeStep.Refine,Kit.Sword,0);
            hud.Button("Refine",R(x+728,y+409,330,51),stop!=""?stop:"Refine metal",false,stop=="");
        }

        void OrdersUI(float x,float y)
        {
            benchRows.Clear();
            var g=Village;
            foreach(var q in g.commissions)if(q.Open)benchRows.Add(q);
            int pages=Mathf.Max(1,(benchRows.Count+5)/6);
            workPage=Mathf.Clamp(workPage,0,pages-1);
            hud.Text(R(x,y,709,42),"Workshop orders    ·    "+benchRows.Count+" / "+Settlement.MaxCommissions,23,Amber,true,Left,true);
            Pager("OrderPage",x+868,y,workPage,pages);
            if(benchRows.Count==0)
            {
                hud.ModelBadge(R(x+469,y+96,128,128),Facility.Blacksmith,Brass,g.nation);
                hud.Text(R(x,y+253,1072,42),"No open orders",23,Ivory,true,Center,true);
                hud.Text(R(x,y+299,1072,50),"Choose Production to commission research, metal or equipment.",18,Pale,false,Center);
            }
            for(int i=0;i<6 && workPage*6+i<benchRows.Count;i++)
            {
                var q=benchRows[workPage*6+i];
                var plan=q.Plan(g.Forge);
                float top=y+55+i*68;
                hud.Fill(R(x,top,1073,64),i%2==0?Denim:Night,.9f);
                hud.ModelBadge(R(x+9,top+6,52,52),plan.facility,Brass,g.nation);
                hud.Text(R(x+76,top+2,347,31),q.Name,18,Ivory,true);
                hud.Text(R(x+76,top+31,343,29),CostText(plan)+" held",16,Pale);
                string status=q.owner==0?q.step==RecipeStep.Make && !g.HasArmory?"Rebuild Armory":"Waiting for Artisan":
                    g.Find(q.owner).Name+(g.Find(q.owner).work==Work.ToWorkshop?"  ·  Walking":"  ·  Working");
                hud.Text(R(x+441,top+4,384,30),status,17,Sea,true);
                hud.Text(R(x+822,top+4,93,30),q.Percent(g.Forge)+"%",17,Amber,true,Right);
                hud.Meter(R(x+442,top+40,471,9),(float)q.effort/plan.Effort,Sea);
                hud.Button("CancelCommission/"+q.id,R(x+934,top+9,126,46),"Cancel");
            }
        }
    }
}
