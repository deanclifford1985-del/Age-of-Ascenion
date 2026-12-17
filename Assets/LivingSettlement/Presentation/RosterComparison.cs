using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        const int RowsPerPage=5;
        const int TradePicker=9;
        int rosterPage,picker=-1;
        readonly RosterQuery roster=new();
        static readonly int[] ColWidth={179,124,90,80,87,99,92,132,125};
        static readonly string[] Headers={"Name","Role","Stars","Lv","STR","Speed","Skill","Potential","Eligible"};
        static readonly string[] EligibilityNames={"Everyone","Command","Title","Either"};
        static readonly string[] Meets={"—","Star","Title","Both"};
        static readonly int[] LevelChoices={0,2,3,4,5,8,10,12,15,18,20,25};
        static readonly int[] StarChoices={0,1,2,3,4};
        static readonly int[] RatingChoices={0,1,10,20,25,30,35,40,45,50,55,60,65,70,75,80,85,90,95,100};
        static readonly int[] PaceChoices={0,18,20,22,24,26,28,30,31,32,33,34,35,36,52,74};

        void RosterComparison(Rect r)
        {
            roster.Refresh(Village);
            var rows=roster.rows;
            float x=r.x,y=r.y;
            hud.Text(R(x,y,521,34),$"{rows.Count} of {roster.count} named residents",19,Pale);
            hud.Button("ClearFilters",R(x+827,y,181,36),"Clear filters");
            hud.Button("Filter/1",R(x,y+49,319,44),"Role   ·   "+(roster.role.HasValue?Career.Profession(roster.role.Value):"All"),picker==1||roster.role.HasValue);
            hud.Button("Filter/9",R(x+331,y+49,337,44),"Skill   ·   "+(roster.trade.HasValue?Career.SkillLabel(roster.trade.Value):"Current role"),picker==9||roster.trade.HasValue);
            hud.Button("Filter/8",R(x+680,y+49,328,44),"Show   ·   "+EligibilityNames[(int)roster.eligibility],picker==8||roster.eligibility!=Eligible.None);
            if(picker>=0){ChooseRosterFilter(x,y);return;}
            float left=x;
            for(int i=0;i<Headers.Length;i++)
            {
                int width=ColWidth[i];
                bool active=(int)roster.sort==i;
                string label=Headers[i]+(active?roster.descending?" ↓":" ↑":"");
                hud.Button("Sort/"+i,R(left,y+110,width-3,39),label,active,true,16);
                if(i>=(int)Column.Stars && i<roster.minimum.Length)
                {
                    int min=roster.minimum[i];
                    hud.Button("Filter/"+i,R(left,y+154,width-3,32),min==0?"Any":min+"+",min>0,true,16);
                }
                left+=width;
            }
            hud.Text(R(x+9,y+154,245,32),"Filter by minimum",16,Pale);
            int pages=Mathf.Max(1,(rows.Count+RowsPerPage-1)/RowsPerPage);
            rosterPage=Mathf.Clamp(rosterPage,0,pages-1);
            int first=rosterPage*RowsPerPage;
            Person detail=null;
            for(int i=first;i<Mathf.Min(rows.Count,first+RowsPerPage);i++)
            {
                var data=rows[i];
                var p=data.person;
                bool selected=living.SelectedId==p.Id;
                var row=R(x,y+197+(i-first)*51,r.width,49);
                string key="Inspect/"+p.Id;
                bool over=hud.Hot(key,row);
                if(over || selected && detail==null)detail=p;
                if(selected||over)hud.Skin(row,over?"Hover":"RosterActive");
                else hud.Fill(row,i%2==0?Night:Denim,.64f);
                Founder(p,R(x+8,row.y+4,41,41),selected?Amber:Ice);
                hud.Text(R(x+58,row.y,ColWidth[0]-62,49),p.Name,18,selected?Sea:Ivory,true);
                float col=x+ColWidth[0];
                for(int j=1;j<ColWidth.Length;j++)
                {
                    string caption=(Column)j switch
                    {
                        Column.Role=>Career.Profession(p.Role),
                        Column.Speed=>data.speed.ToString("0.00"),
                        Column.Eligibility=>Meets[(int)data.ready],
                        _=>((int)data.Value((Column)j)).ToString()
                    };
                    int tint=j==1?Amber:j==8?data.ready==Eligible.None?Pale:Sea:j==(int)roster.sort?Sea:Ivory;
                    hud.Text(R(col,row.y,ColWidth[j]-3,49),caption,17,tint,j==(int)roster.sort,Center);
                    col+=ColWidth[j];
                }
                hud.Focus(key,row);
            }
            if(rows.Count==0)
            {
                hud.Text(R(x,y+266,r.width,45),"No settlers match these filters.",24,Ivory,true,Center,true);
                hud.Text(R(x,y+314,r.width,37),"Lower a minimum or clear your filters.",18,Pale,false,Center);
            }
            hud.Fill(R(x,y+460,r.width,1),Ice);
            if(detail==null && first<rows.Count)detail=rows[first].person;
            if(detail!=null)
            {
                var b=detail.bio;
                string command=b.stars==4?"Highest rank":!detail.Military?"Military service required":
                    b.CanPromote?"Requirements met":
                    $"Requires service level {b.CommandLevel} and Leadership {b.CommandLeadership}"+
                    (b.CommandObjectives>0?$"    Objectives {b.Count(Deed.Objective)} / {b.CommandObjectives}":"");
                string name=Council.Name(b.preference);
                string title=Village.council.Requirement(b,b.preference);
                if(b.title!=Hero.None){name=Council.Name(b.title);title="Title held";}
                else if(b.offer!=Hero.None){name=Council.Name(b.offer);title="Offer available";}
                else if(b.Level>=20)title="All level checks spent";
                else if(title=="")title=$"Eligible at level {(b.Level/5+1)*5} if nominated";
                hud.Text(R(x,y+469,764,28),detail.Name+"   ·   "+Compact(detail),17,Sea,true);
                hud.Text(R(x,y+498,r.width,27),"Command   ·   "+command,17,Ivory);
                hud.Text(R(x,y+526,r.width,27),name+"   ·   "+title,17,Ivory);
            }
            hud.Text(R(x,y+560,781,28),"Stars show command rank. Speed accounts for terrain and the current load.",16,Pale);
            Pager("RosterPage",r.xMax-205,y+546,rosterPage,pages);
        }

        void ChooseRosterFilter(float x,float y)
        {
            int id=picker;
            string title=id==TradePicker?"Compare experience in a profession":id==(int)Column.Role?"Filter by current role":
                id==(int)Column.Eligibility?"Filter by career eligibility":"Set a minimum for "+Headers[id];
            hud.Text(R(x,y+126,936,45),title,24,Amber,true,Left,true);
            int n=0;
            void Option(string caption,bool selected,int value)
            {
                int slot=n++;
                hud.Button("Option/"+value,R(x+254*(slot%4),y+190+62*(slot/4),244,47),caption,selected);
            }
            if(id==TradePicker || id==(int)Column.Role)
            {
                bool skill=id==TradePicker;
                var active=skill?roster.trade:roster.role;
                Option(skill?"Current role":"All roles",!active.HasValue,-1);
                for(int i=skill?1:0;i<Career.TradeCount;i++)
                {
                    var job=(Job)i;
                    if(!Settlement.Civilian(job) && !(skill && Career.FoodMethod(job)) && !Village.people.Exists(p=>p.Role==job ||
                        skill && (p.bio.training[i]>0 || p.bio.history.Contains(job))))continue;
                    Option(skill?Career.SkillLabel(job):Career.Profession(job),job==active,i);
                }
            }
            else if(id==(int)Column.Eligibility)
            {
                for(int i=0;i<EligibilityNames.Length;i++)
                    Option(EligibilityNames[i],(int)roster.eligibility==i,i);
                hud.Text(R(x,y+275,963,38),"Command checks the next star. Title checks each person's preferred hero path.",17,Pale);
                hud.Text(R(x,y+320,963,38),"Viewing eligibility spends no checks and grants no promotions.",17,Pale);
            }
            else
            {
                var options=(Column)id switch
                {
                    Column.Stars=>StarChoices,Column.Level=>LevelChoices,
                    Column.Speed=>PaceChoices,_=>RatingChoices
                };
                foreach(int value in options)Option(value==0?"Any":value+"+",value==roster.minimum[id],value);
            }
            hud.Button("BackToRoster",R(x,y+529,247,46),"Back to roster");
        }

        void CompareCommand(string key,int n)
        {
            switch(key)
            {
                case "Inspect":InspectPerson(n,"comparison");break;
                case "ClearFilters":roster.Clear();rosterPage=0;picker=-1;break;
                case "Sort":
                    roster.descending=roster.sort==(Column)n?!roster.descending:n>=(int)Column.Stars;
                    roster.sort=(Column)n;
                    rosterPage=0;
                    break;
                case "RosterPage":rosterPage=n;break;
                case "BackToRoster":picker=-1;break;
                case "Filter":picker=picker==n?-1:n;break;
                case "Option":
                    if(picker==TradePicker)roster.trade=n<0?(Job?)null:(Job)n;
                    else if(picker==(int)Column.Role)roster.role=n<0?(Job?)null:(Job)n;
                    else if(picker==(int)Column.Eligibility)roster.eligibility=(Eligible)n;
                    else if(picker>=0 && picker<roster.minimum.Length)roster.minimum[picker]=n;
                    picker=-1;
                    rosterPage=0;
                    break;
            }
        }
    }
}
