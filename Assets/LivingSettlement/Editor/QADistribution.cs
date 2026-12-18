using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        // The comparison supplies soldiers and space, never improved gear.
        // Use real harvested stock and the live manufacturing queue.
        static int[] Company(Settlement g,int count,Job job=Job.Melee)
        {
            var field=new KnownPaths(g.Map.n);
            field.Search(g,g.HomeDoor);
            var cells=field.reached.Where(c=>g.Taxicab(c,g.Home)>9 && !g.sitesByCell.ContainsKey(c) &&
                g.Node(c)==null && !g.Map.Water(c) && !g.people.Exists(p=>p.cell==c)).Take(count).ToArray();
            var ids=new int[count];
            for(int i=0;i<count;i++)
            {
                int key=800000+g.nextPersonId;
                if(!g.TryAdmit(key,"Guard "+key,false,out ids[i]))throw new Exception("Barracks allocation");
                var p=g.Find(ids[i]);
                p.cell=cells[i];
                p.bio.job=job;
                p.bio.history.Add(job);
                p.bio.service=ServiceOrigin.Hired;
                p.work=Work.Ready;
                g.Outfit(p);
            }
            g.UpdateSight();
            g.Validate();
            return ids;
        }

        static void CheckDistribution()
        {
            var seed=Foundry(true);
            var smith=seed.jobs[seed.projects[0]];
            Check(seed.OrderWork(5,smith.cell),"East smithy receives a contextual order");
            var research=Book(seed,RecipeStep.Research,Kit.Sword,1);
            Book(seed,RecipeStep.Refine);
            Book(seed,RecipeStep.Refine);
            Until(seed,()=>seed.OpenOrders==0);
            Check(research.finished>0 && seed.metal==8 && seed.pieces.Count==0,"Manufacturing fixture uses delivered inputs");
            int[] Produce(Settlement s,int n)
            {
                var ids=new int[n];
                for(int i=0;i<n;i++)ids[i]=Book(s,RecipeStep.Make,Kit.Sword,1).id;
                Until(s,()=>s.OpenOrders==0,1800);
                s.Validate();
                return ids;
            }
            Settlement Copy(Settlement s)=>Settlement.Restore(s.Map,s.DiskSnapshot());
            var mass=Copy(seed);
            var army=Company(mass,100);
            Check(army.All(id=>mass.WeaponBonus(mass.Find(id))==0),"One hundred basic weapons after Bronze research");
            Produce(mass,3);
            int enhanced=army.Count(id=>mass.WeaponBonus(mass.Find(id))==3);
            var total=mass.SupplyReport(Kit.Sword,1);
            Check(enhanced==3 && total.equipped==3 && total.stored==0 && total.missing==97 && total.eligible==100 &&
                army.Count(id=>mass.WeaponBonus(mass.Find(id))==0)==97,"Exactly 3 of 100 have +3 Attack and 97 keep basic weapons");
            log.Add($"MEASURE 100 swordsmen, {enhanced} Bronze, {total.missing} basic, bonus {army.Sum(id=>mass.WeaponBonus(mass.Find(id)))}");
            Check(Copy(mass).Snapshot()==mass.Snapshot(),"Large inventory and identities survive save and reload");
            var g=Copy(seed);
            var line=Company(g,20);
            for(int i=0;i<4;i++)g.RememberGroup(i+1,line.Skip(5*i).Take(5));
            var focus=Copy(g);
            Check(focus.SetPolicy(IssuePolicy.Army,3),"Give control group three first call on upgrades");
            Produce(g,5);Produce(focus,5);
            int[] Split(Settlement s)=>Enumerable.Range(1,4).Select(k=>s.RecallGroup(k).Count(id=>s.WeaponBonus(s.Find(id))>0)).ToArray();
            int[] balanced=Split(g),assault=Split(focus);
            Check(balanced.Max()-balanced.Min()==1 && balanced.Sum()==5 &&
                assault.SequenceEqual(new[]{0,0,5,0}) && focus.metal==g.metal,
                "Equal costs. Five swords concentrate into one formation or cover four groups");
            log.Add("MEASURE 20 soldiers, 5 swords. Balanced "+string.Join("/",balanced)+", army 3 "+string.Join("/",assault));
            Check(focus.SupplyReport(Kit.Sword,1).perMinute>0 && focus.SupplyReport(Kit.Sword,1).Seconds>0,
                "Output and demand estimate use recent finished items");
            Check(g.SetPolicy(IssuePolicy.Balanced,manual:true),"Suspend automatic issue");
            int current=line.First(id=>g.WeaponBonus(g.Find(id))>0),other=line.Last(id=>g.WeaponBonus(g.Find(id))==0);
            int serial=g.Find(current).weapon;
            Check(g.ReturnPiece(current,GearSlot.Weapon) && !g.ReturnPiece(current,GearSlot.Weapon) &&
                g.WeaponBonus(g.Find(current))==0 && !g.IssuePiece(5,serial) && g.IssuePiece(other,serial) &&
                !g.IssuePiece(current,serial) && g.Item(serial).wearer==other,"One item changes hands without duplication");
            Book(g,RecipeStep.Research,Kit.Sword,2);
            Until(g,()=>g.OpenOrders==0);
            var iron=Book(g,RecipeStep.Make,Kit.Sword,2);
            Until(g,()=>iron.finished>0);
            Check(g.IssuePiece(other,iron.serial) && g.Item(serial).Stored && g.WeaponBonus(g.Find(other))==6,
                "Iron replaces Bronze. Usable sword returns to stock");
            var victim=g.Find(other);
            int pop=g.Population;
            victim.bio.dead=true;
            g.LoseKit(victim);
            g.LoseKit(victim);
            Check(g.Population==pop-1 && g.SupplyReport(Kit.Sword,2).lost==1 &&
                g.Item(iron.serial).lostWith==other && !g.IssuePiece(current,iron.serial) &&
                g.pieces.Count(piece=>piece.lostWith==other)==2,"Record exactly one weapon and armor loss on death");
            Check(g.SetPolicy(IssuePolicy.Balanced) && g.SupplyReport(Kit.Sword,1).equipped==5,
                "Automatic issue uses the displaced Bronze piece");
            Check(Copy(g).Snapshot()==g.Snapshot(),"Reconcile all casualties, wearers, production and stored items on reload");
            CheckPriorities(seed);
        }

        static void CheckPriorities(Settlement g)
        {
            var bows=Company(g,2,Job.Archer);
            var ids=Company(g,4);
            Check(g.SetPolicy(IssuePolicy.Elite) && !g.SetPolicy(IssuePolicy.Army,10),"Choose Elite and reject an unknown group");
            g.Find(ids[1]).bio.militaryXP=700;
            var a=Book(g,RecipeStep.Make,Kit.Sword,1);
            Until(g,()=>a.finished>0);
            Check(g.Item(a.serial).wearer==ids[1],"Elite prioritizes military experience and ignores ineligible archers");
            g.SetPolicy(IssuePolicy.Strongest);
            int strongest=ids.Where(n=>n!=ids[1]).OrderByDescending(n=>g.Find(n).bio.strength).ThenBy(n=>n).First();
            var b=Book(g,RecipeStep.Make,Kit.Sword,1);
            Until(g,()=>b.finished>0);
            Check(g.Item(b.serial).wearer==strongest,"Strongest uses actual Strength");
            var fletcher=Construct(g,Facility.Fletcher);
            Construct(g,Facility.Armorsmith);
            Until(g,()=>g.wood>=50,2400);
            Book(g,RecipeStep.Research,Kit.Armor,1);
            Book(g,RecipeStep.Research,Kit.Helmet,1);
            Book(g,RecipeStep.Research,Kit.Bow,1);
            int until=g.Find(5).dutyUntil;
            Check(g.OrderWork(5,fletcher.cell) && g.Find(5).dutyUntil==until,"Swap technique without changing profession commitment");
            Until(g,()=>g.OpenOrders==0,1600);
            g.SetPolicy(IssuePolicy.Frontline);
            var armor=Book(g,RecipeStep.Make,Kit.Armor,1);
            var bow=Book(g,RecipeStep.Make,Kit.Bow,1);
            var helmet=Book(g,RecipeStep.Make,Kit.Helmet,1);
            Until(g,()=>g.OpenOrders==0,1600);
            int front=ids.OrderBy(n=>g.X(g.Find(n).cell)).ThenBy(n=>n).First();
            Check(g.Item(armor.serial).wearer==front && g.Item(helmet.serial).wearer==front &&
                g.ArmorBonus(g.Find(front))==3 && bows.Contains(g.Item(bow.serial).wearer),
                "Frontline armor and optional helmet reach the forward melee fighter. Bow reaches an archer");
            Check(g.Find(5).bio.craftMs.All(x=>x>0) && g.Item(armor.serial).tier==1 &&
                g.Find(5).bio.history.Count(j=>j==Job.Artisan)==1,"One career, all three specialties");
            Check(Settlement.Restore(g.Map,g.DiskSnapshot()).Snapshot()==g.Snapshot(),"Reconcile mixed gear and all three workshops");
        }
    }
}
