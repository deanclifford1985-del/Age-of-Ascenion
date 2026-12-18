using System;
using System.IO;
using System.Linq;

namespace Ascension.Settlers
{
    public static partial class QualityChecks
    {
        static void VerifyService()
        {
            var m=Crownmere();
            var b=Exercise(m);
            Check(Crossing.Restore(m,b.Snapshot()).Snapshot()==b.Snapshot(),
                "An idle battle reloads into its own scenario");
            var a=b.crown.Find(1);
            var d=b.grove.Find(1);
            Stage(b,a,79,80);
            Stage(b,d,80,80);
            int[] career=a.Person.bio.training.ToArray();
            AdvanceField(b,25);
            var restored=Crossing.Restore(m,b.Snapshot());
            AdvanceField(b,300);
            AdvanceField(restored,300);
            Check(b.Snapshot()==restored.Snapshot() && !a.Alive && !d.Alive &&
                a.FieldXP==a.damage+35 && d.FieldXP==d.damage+35 &&
                a.Person.bio.Count(Deed.Strike)==a.hits && d.Person.bio.Count(Deed.Kill)==1,
                "Simultaneous death preserves both verified service awards once");
            Check(a.Person.bio.xp==0 && career.SequenceEqual(a.Person.bio.training) && a.Person.bio.MilitaryLevel>=2 &&
                a.Person.bio.title==Hero.None,"Combat leaves civilian progression and titles untouched");
            Check(!d.Person.bio.Claim(Deed.Kill,"foe-"+a.Key) && !a.Person.bio.Claim(Deed.Strike,"ford-1"),
                "The same strike or kill cannot create a second receipt");
            var saved=b.Snapshot();
            AdvanceField(b,200);
            Check(!a.Alive && a.FieldXP==d.stats.health+35 && d.FieldXP==a.stats.health+35 &&
                Crossing.Restore(m,saved).Snapshot()==saved,"The fallen can neither act nor collect another award");

            b=Exercise(m);
            a=b.crown.Find(6);
            d=b.grove.Find(1);
            Stage(b,a,73,80);
            Stage(b,d,81,80);
            AdvanceField(b,a.stats.windup+1);
            Check(b.flying.Count==1 && a.FieldXP==0 && d.FieldXP==0,"Launching and taking aim award no XP");
            var dir=Path.Combine(Path.GetTempPath(),"Crownmere-crossing-"+Guid.NewGuid().ToString("N"));
            string file=Path.Combine(dir,"Battle.sav");
            try
            {
                b.Save(file);
                var before=File.ReadAllText(file);
                restored=Crossing.Restore(m,before);
                AdvanceField(b,160);
                AdvanceField(restored,160);
                b.Save(file);
                Check(a.hits>0 && a.FieldXP==a.damage && a.FieldXP==d.received && d.FieldXP==0 &&
                    File.ReadAllText(file+".bak")==before && File.ReadAllText(file)==restored.Snapshot(),
                    "Save a flying arrow, match 160 ticks and preserve the first file as backup");
                bool rejected=false;
                try{Crossing.Restore(m,before+" ");}catch(InvalidDataException){rejected=true;}
                Check(rejected && restored.Snapshot()==b.Snapshot(),"Reject a changed file without altering the running field");
                int prior=a.Person.bio.militaryXP;
                a.Person.bio.militaryXP+=1;
                rejected=false;
                try{b.Snapshot();}catch(InvalidDataException){rejected=true;}
                a.Person.bio.militaryXP=prior;
                Check(rejected,"Reject military XP unsupported by effective hits or objectives");
            }
            finally
            {
                foreach(string f in new[]{file,file+".bak",file+".writing"})if(File.Exists(f))File.Delete(f);
                if(Directory.Exists(dir))Directory.Delete(dir);
            }

            b=Exercise(m);
            a=b.crown.Find(2);
            d=b.grove.Find(3);
            Stage(b,a,75,80);
            Stage(b,d,85,80);
            AdvanceField(b,299);
            Check(b.Contested && b.crown.control+b.grove.control==0 && a.FieldXP+d.FieldXP==0,
                "Two living opponents pause the clock and no premature credit appears");
            b.Tick();
            Check(a.FieldXP==100 && d.FieldXP==100 && a.Person.bio.Count(Deed.Hold)==1,
                "Each participant earns one hold after thirty continuous contested seconds");
            Stage(b,d,88,80);
            AdvanceField(b,100);
            Check(b.crown.control==100 && a.FieldXP==180 && d.FieldXP==100 &&
                a.Person.bio.deeds.Contains("Objective/crossing") && b.crown.Find(3).FieldXP==0,
                "Only the occupying veteran earns the challenged crossing after ten seconds");
            Stage(b,d,85,80);
            restored=Crossing.Restore(m,b.Snapshot());
            AdvanceField(restored,330);
            Stage(restored,restored.grove.Find(3),88,80);
            AdvanceField(restored,120);
            Check(restored.crown.Find(2).FieldXP==180 && restored.crown.control==220 &&
                restored.grove.Find(3).FieldXP==100 && restored.crown.Find(2).Person.bio.Count(Deed.Hold)==1,
                "A second contest, reload and recapture preserve the timer and do not farm deeds");
            restored.CheckBattle();
        }
    }
}
