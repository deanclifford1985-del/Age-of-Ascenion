#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ascension
{
    public partial class Survey
    {
        // Exercise the same buttons, world hit tests and fixed-step simulation
        // as the ordinary Windows game. No extra stock or pre-built facilities.
        IEnumerator IndustrialTrial(KingdomProbe t)
        {
            int home=Village.Home,d=Village.east?-1:1;
            var issues=new System.Collections.Generic.List<string>();
            IEnumerator See(string name)
            {
                foreach(int size in new[]{85,100,110,90})
                {
                    scalePercent=size;
                    yield return t.draw(3);
                    t.layout();
                    string cuts=string.Join(" / ",GetComponentsInChildren<UnityEngine.UI.Text>().Where(z=>z.text.EndsWith("…")).Select(z=>z.text));
                    if(hud.Clipped>0 || size==90)t.shot(name+(size==90?"":"-"+size));
                    string report=(name+" at "+size+"%, min "+hud.Minimum+"px "+cuts).TrimEnd();
                    if(hud.Minimum>=14 && hud.Clipped==0)t.check(true,report);
                    else issues.Add(report);
                }
            }
            IEnumerator Pick(int id)
            {
                if(hud.Find("Person/"+id).key==null)
                {
                    listStart=Mathf.Clamp(id-visibleRows,0,listLimit);
                    yield return t.draw(3);
                }
                yield return t.tap("Person/"+id);
            }
            IEnumerator Place(Facility kind,int near)
            {
                yield return t.build(kind,t.plot(kind,near),false);
                t.advance(()=>Village.Built(kind)>0,14000);
                yield return t.draw(4);
            }
            IEnumerator Train(int id,Job kind)
            {
                t.advance(()=>Village.wood>=Village.Tuition,3500);
                yield return Pick(id);
                yield return t.tap("Training");
                yield return t.tap("Course/"+(int)kind);
                yield return t.tap("BeginTraining");
                t.check(Village.Find(id).Enrolled && Village.Find(id).weapon==0,"Confirmed enrollment without early equipment");
                t.advance(()=>Village.Find(id).Military,1200);
                yield return t.draw(5);
                t.check(Village.WeaponBonus(Village.Find(id))==0 && Village.Find(id).bio.InheritanceApplied &&
                    Village.Item(Village.Find(id).weapon).tier==0,"Graduated "+kind+" with basic gear");
            }
            if(living.IndustryScenario)
            {
                t.check(Village.Population>5 && Village.Built(Facility.Armory)>0 &&
                    Village.people.Any(p=>p.Military) && Village.metal>0 && Village.Unlocked(Kit.Sword)>0,"Loaded a normally developed practice settlement");
                yield return t.Press(Key.I);
                yield return t.tap("Make");
                yield return t.tap("Close");
                t.advance(()=>Village.SupplyReport(Kit.Sword,1).equipped>0,1800);
                yield return t.save();
                yield return t.tap("Menu");
                yield return t.tap("Reset");
                yield return t.tap("Reset");
                t.check(Village.SupplyReport(Kit.Sword,1).equipped==0 && Village.Built(Facility.Blacksmith)>0 &&
                    Village.metal>0,"Reset practice only");
                yield break;
            }
            t.check(Village.Population==5 && Village.wood==0 && Village.metal==0 && Village.stone==0 &&
                Village.commissions.Count==0 && Village.pieces.Count==0,"Ordinary five-founder opening");
            yield return t.tap("Camp");
            yield return t.tap("Recruit");
            yield return t.tap("Close");
            yield return t.role(1,Job.Lumber);
            yield return t.role(2,Job.Lumber);
            yield return t.role(3,Job.Harvester);
            yield return t.role(4,Job.Builder);
            yield return t.role(5,Job.Scout);
            t.advance(()=>Village.Population==6,310);
            yield return t.draw(4);
            yield return t.role(6,Job.Miner);
            yield return t.tap("Mining/"+(int)Mining.Stone);
            yield return Place(Facility.LumberShed,home-6*d);
            yield return Place(Facility.Cottage,home+6*d);
            int farmland=home-d*(3+w.n*7);
            yield return Place(Facility.Farm,farmland);
            yield return Place(Facility.Granary,farmland-4*d);
            t.advance(()=>Village.DutyLeft(Village.Find(2))==0,3100);
            yield return t.draw(4);
            yield return t.role(2,Job.Harvester);
            t.advance(()=>Village.food>=175,9000);
            yield return t.tap("Camp");
            yield return t.tap("RecruitFive");
            yield return t.tap("Close");
            t.advance(()=>Village.Population>=7,330);
            yield return t.draw(6);
            yield return Place(Facility.Blacksmith,home+5*d-5*w.n);
            yield return Place(Facility.Armory,home+8*d-4*w.n);
            int hall=Village.jobs[Village.projects.Single(id=>Village.jobs[id].facility==Facility.Blacksmith)].cell;
            yield return Pick(7);
            follow=false;focus=w.Pos(hall);
            yield return t.draw(5);
            yield return t.AtPoint(ToUI(w.Pos(hall))*Scale,true);
            var smith=Village.Find(7);
            t.check(smith.Role==Job.Artisan && Village.DutyLeft(smith)==3000 &&
                residents[7].dressed==Job.Artisan && smith.Current?.kind==InstructionKind.Workshop,
                "Context on the Blacksmith assigns the new Artisan on the map");
            yield return t.tap("Rank/"+(int)Job.Artisan);
            t.check(ranking.trade==Job.Artisan,"Roster ranks by Artisan skill");
            yield return t.tap("Rank/"+(int)Job.Artisan);
            t.advance(()=>Village.wood>=40 && Village.stone>=12,12000);
            yield return t.draw(4);
            yield return t.tap("Build");
            if(!IndustryTab || showSites)yield return t.tap("Industries");
            t.shot("Workshops");
            yield return t.tap("Armory");
            yield return See("Study");
            int stone=Village.stone;
            yield return t.tap("Study");
            yield return t.tap("Refine");
            yield return t.tap("Refine");
            t.check(Village.OpenOrders==3 && Village.stone==stone-8 && Village.metal==0,"Production reserves inputs before work");
            yield return t.tap("ForgeTab/1");
            int last=Village.commissions.Last().id;
            var markers=Village.orders.Select(q=>q.id).ToArray();
            yield return t.tap("CancelCommission/"+last);
            t.check(Village.OpenOrders==2 && Village.stone==stone-4 && Village.heldStone==4 &&
                Village.Commission(last).cancelled && Village.orders.Select(q=>q.id).SequenceEqual(markers),
                "One refund from Orders without changing Scout directives");
            t.advance(()=>Village.commissions.Any(q=>q.effort>0),700);
            yield return See("Orders");
            yield return t.tap("Close");
            yield return t.save();
            t.advance(()=>Village.OpenOrders==0,1200);
            yield return t.draw(5);
            t.check(Village.metal==4 && Village.Unlocked(Kit.Sword)==1 && Village.pieces.Count==0 &&
                Village.Find(7).bio.CraftSkill(Craft.Blacksmithing)>0,"No gear before manufacture");
            yield return Pick(7);
            yield return t.tap("Career");
            yield return t.tap("CareerTab/3");
            yield return See("Techniques");
            yield return t.tap("Close");
            yield return Place(Facility.TrainingGrounds,home-5*d+6*w.n);
            yield return Place(Facility.ArcheryRange,home-6*d-4*w.n);
            yield return Place(Facility.Fletcher,home+4*d+5*w.n);
            yield return Place(Facility.Armorsmith,home+7*d+5*w.n);
            t.advance(()=>Village.Population==11,4000);
            yield return Train(8,Job.Melee);
            yield return Train(9,Job.Archer);
            yield return Train(10,Job.Melee);
            yield return t.role(11,Job.Artisan);
            t.advance(()=>Village.wood>=95 && Village.stone>=16,8500);
            if(Village.food<33)issues.Add("Practice stock below one minute. Food "+Village.food);
            yield return t.draw(6);
            t.check(Village.Find(11).Role==Job.Artisan && Village.people.Count(p=>p.Military)==3,
                "Second Artisan assigned from the roster and three permanent graduates. Food "+Village.food+", missed "+Village.shortfall);
            Village.Validate();
            File.WriteAllText(Path.Combine(t.folder,"Armory-Practice.json"),Village.DiskSnapshot());
            yield return t.tap("Home");
            yield return t.draw(8);
            t.shot("District");
            yield return Pick(10);
            yield return t.Press(Key.LeftCtrl,Key.Digit3);
            yield return t.tap("Camp");
            yield return t.tap("Armory");
            yield return t.tap("ForgeTab/2");
            yield return t.tap("Army/3");
            yield return See("Priority");
            yield return t.tap("ForgeTab/0");
            yield return t.tap("Make");
            yield return t.tap("Product/1");
            yield return t.tap("Study");
            yield return t.tap("Product/2");
            yield return t.tap("Study");
            t.advance(()=>Village.people.Count(p=>p.commission>0)==2,600);
            t.check(Village.Find(7).commission!=Village.Find(11).commission,"Two Artisans take distinct orders");
            t.advance(()=>Village.OpenOrders==0,2400);
            yield return t.draw(3);
            t.check(Village.WeaponBonus(Village.Find(10))==3 && Village.WeaponBonus(Village.Find(8))==0 &&
                Village.WeaponBonus(Village.Find(9))==0,"Only the priority group receives the first sword");
            yield return t.tap("Make");
            yield return t.tap("Product/1");
            yield return t.tap("Make");
            t.advance(()=>Village.OpenOrders==0,1600);
            yield return t.tap("Product/0");
            yield return See("Supply");
            yield return t.tap("ForgeTab/3");
            yield return t.tap("Guard/10");
            yield return t.tap("ToggleIssue");
            int blade=Village.Find(10).weapon;
            yield return t.tap("Reclaim/0");
            yield return t.tap("Guard/8");
            yield return t.tap("IssueItem/"+blade);
            t.check(Village.Item(blade).wearer==8 && Village.ArmorBonus(Village.Find(10))==2 &&
                Village.WeaponBonus(Village.Find(9))==3 && Village.pieces.Count==9,
                "Manual sword transfer, armor to the group and bow to the archer");
            yield return See("Issue");
            yield return t.tap("VisitSoldier");
            yield return t.draw(5);
            yield return t.tap("Career");
            yield return See("Veteran");
            yield return t.tap("CareerTab/5");
            yield return See("Combat");
            t.check(careerTab==5 && living.SelectedId==8 && Village.WeaponBonus(living.Selected)==3 &&
                Village.Stats(living.Selected).Armed,"Combat panel shows the equipped military career in the settlement");
            yield return t.tap("Gear");
            t.check(sheet==Sheet.Armory && guardId==8 && armoryTab==3,"Career opens the selected soldier's equipment");
            yield return t.tap("Close");
            yield return t.save();
            t.check(Village.Item(blade).wearer==8 && Village.manualIssue && Village.preferredArmy==3 &&
                Village.SupplyReport(Kit.Sword,1).total==1,"Manual assignment survives the normal menu");
            Village.Validate();
            File.WriteAllText(Path.Combine(t.folder,"Industry.json"),Village.DiskSnapshot());
            t.check(issues.Count==0,issues.Count==0?"All Armory screens and practice provisions passed":string.Join(" / ",issues));
        }
    }
}
#endif
