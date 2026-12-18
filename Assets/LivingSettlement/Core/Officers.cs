using System;

namespace Ascension.Settlers
{
    public sealed partial class Career
    {
        public static string Rank(int number)=>number switch
        {
            1=>"Sergeant",2=>"Lieutenant",3=>"Captain",4=>"Field General",_=>"Soldier"
        };
        public string RankName=>Rank(stars);
        public string Qualification=>stars>=4?"Highest command rank":
            $"{Rank(stars+1)}   ·   Level {CommandLevel}   ·   Leadership {CommandLeadership}   ·   {CommandObjectives} objectives";
    }

    public sealed partial class Crossing
    {
        // Veteran companies arrive with prior service. Separate those records
        // from the deeds and XP actually earned in this battle.
        partial void ReadyOfficers()
        {
            foreach(var side in new[]{crown,grove})
            {
                Start(1,400,45,0,0);
                Start(2,900,55,2,1);
                Start(7,1400,73,5,2);
                Start(9,1900,83,9,3);
                Start(12,2120,88,10,4);
                var command=side.Find(12).Person.bio;
                command.intelligence=side==crown?82:77;
                command.wisdom=side==crown?68:81;
                side.Find(10).Person.bio.loyalty=26;
                foreach(var f in side.units)
                {
                    f.Person.bio.civilianBase=f.Person.bio.Attributes();
                    f.stats=side.Roster.Stats(f.Person);
                    f.hp=f.stats.health;
                    f.nerve=f.stats.morale;
                }
                side.moved=true;
                side.Sight();

                void Start(int id,int xp,int leadership,int victories,int rank)
                {
                    var f=side.Find(id);
                    var b=f.Person.bio;
                    b.militaryXP=f.priorXP=xp;
                    b.leadership=leadership;
                    for(int i=1;i<=victories;i++)b.Claim(Deed.Objective,"prior-"+i);
                    for(int i=0;i<rank;i++)
                        if(!side.Roster.ChangeCommand(id,false,true))
                            throw new InvalidOperationException("Veteran is missing a qualification");
                    if(rank>0 && rank<4)side.Roster.ChangeCommand(id,true,false);
                }
            }
        }

        partial void ReleaseCompany(Fighter leader);

        public bool Appoint(FieldCompany side,int id,bool standDown=false,bool recall=false)
        {
            if(Finished || standDown && recall || side.Find(id) is not {Alive:true} f ||
                !side.Roster.ChangeCommand(id,standDown,!recall))return false;
            if(standDown)ReleaseCompany(f);
            else Detach(f);
            return true;
        }
    }
}
