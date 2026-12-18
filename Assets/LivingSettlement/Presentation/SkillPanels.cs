using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        readonly SkillRanking ranking=new();
        bool methodPicker;
        void SortResidents(Job job)
        {
            ranking.Toggle(job);
            methodPicker=false;
            listStart=0;
        }

        static string TradeLabel(Job job)=>Career.FoodMethod(job)?Career.SkillLabel(job):Career.Profession(job);
        static string ScoreLabel(int score)=>score+" / 100";
        string SkilledRole(Person p)
        {
            string label=DisplayedRole(p);
            if(p.Role==Job.Idle || p.work==Work.Drilling || p.Military)return label;
            return label+"  "+Village.JobSkill(p,p.Role)+"/100";
        }

        static string ToNext(Career b,Job job,bool brief)
        {
            int effort=b.NextWork(job);
            if(effort==0)return brief?"Max":"Maximum practice";
            if(job==Job.Scout)
            {
                int tiles=((effort+199)/200)*12-b.scoutRemainder;
                return brief?tiles+" tiles":tiles+" new tiles or discovery credit";
            }
            return ((effort+999)/1000)+(brief?" s":" s base work to next point");
        }

        string SkillHint(Person p,Job job,bool sorting=false)
        {
            var b=p.bio;
            var rates=Village.Rates;
            int xp=b.training[(int)job],score=Village.JobSkill(p,job);
            int practice=b.Skill(job);
            string next=ToNext(b,job,false);
            var apt=rates.Natural(b,job);
            int bonus=rates.Rate(b,job)-1000;
            string applied=job==Job.Scout?
                $"Walk +{(rates.Walk(b)-1000)/10f:0.#}%   ·   Sight +{(rates.Sight(b)-1000)/10f:0.#}%   ·   {Village.ScoutRange(p):0.##} tiles":
                rates.comparisonRates?"Earlier work rates enabled":$"Work rate +{bonus/10f:0.#}%";
            if(job==Job.Harvester || job==Job.Lumber || job==Job.Miner)
            {
                string capacity=job==Job.Miner?
                    $"{Village.CapacityFor(p,Goods.Stone)} stone or {Village.CapacityFor(p,Goods.Gold)} gold":
                    job==Job.Lumber?$"{Village.CapacityFor(p,Goods.Wood)} wood":$"{Village.CapacityFor(p,Goods.Food)} food";
                applied+="   ·   Carries "+capacity;
            }
            if(job==Job.Artisan)applied=$"Smith {b.CraftSkill(Craft.Blacksmithing)}   ·   Fletcher {b.CraftSkill(Craft.Fletching)}   ·   Armorer {b.CraftSkill(Craft.Armorsmithing)}";
            if(Career.FoodMethod(job))applied=$"Harvesting {rates.Score(b,Job.Harvester)}   ·   Task {rates.TaskScore(b,job)}/100   ·   "+applied;
            string top=TradeLabel(job)+(sorting?"   ↓   Rank everyone":"")+"   ·   "+p.Name+"   "+ScoreLabel(score);
            return top+"\n"+apt.Explanation+"\n"+
                $"Natural {apt.Hundredths/100f:0.##} × {rates.naturalPercent}%   +   Practice {practice} × {100-rates.naturalPercent}%\n"+
                $"{xp} earned XP   ·   {next}\n"+applied;
        }

        void RankingStrip(float x,float y,float width)
        {
            float step=(width-20)/(Trades.Length-1);
            for(int n=1;n<Trades.Length;n++)
            {
                var role=Trades[n];
                string key="Rank/"+(int)role;
                var r=R(x+11+(n-1)*step,y+48,step-3,47);
                bool selected=ranking.trade==role || role==Job.Harvester && ranking.Food;
                bool hot=hud.Hot(key,r);
                hud.Skin(r,selected?"Selected":hot?"Hover":"Button");
                TradeIcon(R(r.center.x-19,r.center.y-19,38,38),role,selected?Night:hot?Sea:Brass);
                if(hot)
                {
                    if(HasPerson)hud.tip=SkillHint(living.Selected,role,true);
                    else hud.tip=TradeLabel(role)+"   ↓   Highest skill first. Select again for normal order.";
                }
                hud.Focus(key,r);
            }
            if(!ranking.Active)return;
            float column=ranking.Food?width-145:width-30;
            hud.Text(R(x+16,y+98,column,34),"↓  "+TradeLabel(ranking.trade),17,Sea,true);
            if(!ranking.Food)return;
            hud.Button("Methods",R(x+width-125,y+98,113,34),methodPicker?"Close":"Methods",methodPicker,true,16);
            if(!methodPicker)return;
            float half=(width-20)/2;
            for(int n=0;n<Career.Methods.Length;n++)
            {
                var method=Career.Methods[n];
                string key="Rank/"+(int)method;
                var r=R(x+11+(n%2)*half,y+136+36*(n/2),half-3,33);
                hud.Button(key,r,Career.SkillLabel(method),ranking.trade==method,true,16);
                if(HasPerson && hud.allowInput && (r.Contains(hud.pointer)||hud.focus==key))
                    hud.tip=SkillHint(living.Selected,method,true);
            }
        }

        void TradeSheet(Person p,float x,float y)
        {
            var b=p.bio;
            var rates=Village.Rates;
            int blend=rates.methodPercent;
            hud.Text(R(x,y,880,31),$"Task score uses {100-blend}% Harvesting and {blend}% specialty. Focus any row for details.",17,Pale);
            string[] headings={"Skill","Natural","Practice","Score","Task","XP","Next","Availability"};
            int[] widths={143,95,101,76,73,96,105,191};
            int tradeRows=Trades.Length-1;
            for(int i=-1;i<tradeRows+Career.Methods.Length;i++)
            {
                float top=y+33+(i+1)*32;
                Job job=i<0?Job.Idle:i<tradeRows?Trades[i+1]:Career.Methods[i-tradeRows];
                string key="Skill/"+(int)job;
                var row=R(x,top,880,31);
                bool over=i>=0 && hud.Hot(key,row);
                bool food=Career.FoodMethod(job);
                if(i>=0)
                {
                    hud.Fill(row,over?Quiet:i%2==0?Denim:Night,.92f);
                    if(job==p.Role)hud.Fill(R(x,top,3,31),Sea);
                    if(over)hud.tip=SkillHint(p,job);
                }
                float left=x;
                for(int j=0;j<widths.Length;j++)
                {
                    string value=i<0?headings[j]:j switch
                    {
                        0=>Career.SkillLabel(job),
                        1=>(rates.Natural(b,job).Hundredths/100f).ToString("0.##"),
                        2=>b.Skill(job).ToString(),
                        3=>Village.JobSkill(p,job).ToString(),
                        4=>food?rates.TaskScore(b,job).ToString():"—",
                        5=>b.training[(int)job].ToString(),
                        6=>ToNext(b,job,true),
                        _=>food?Village.MethodStatus(job):p.Role==job?"Assigned":"Available"
                    };
                    int tint=i<0?Amber:j==3||j==4&&food?Sea:j==0?Ivory:Pale;
                    hud.Text(R(left+5,top,widths[j]-9,31),value,16,tint,j==0||j==3,j==0?Left:Center);
                    left+=widths[j];
                }
                if(i>=0)hud.Focus(key,row);
            }
            hud.Text(R(x,y+389,880,34),$"Artisan   ·   Blacksmithing {b.CraftSkill(Craft.Blacksmithing)}   ·   Fletching {b.CraftSkill(Craft.Fletching)}   ·   Armorsmithing {b.CraftSkill(Craft.Armorsmithing)}",17,Amber,true);
        }
    }
}
