using Ascension.Settlers;
using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        const int RowsPerPage=5;
        const int TradePicker=9;
        int sidePage,rosterPage,pressedResident,picker=-1;
        readonly RosterQuery roster=new();
        static readonly int[] ColWidth={141,85,62,55,60,70,63,86,82};
        static readonly string[] Headers={"Name","Role","Stars","Lv","STR","Speed","Skill","Potential","Eligible"};
        static readonly string[] EligibilityNames={"Everyone","Command","Title","Either"};
        static readonly string[] Meets={"—","Star","Title","Both"};
        static readonly int[] LevelChoices={0,2,3,4,5,8,10,12,15,18,20,25};
        static readonly int[] StarChoices={0,1,2,3,4};
        static readonly int[] RatingChoices={0,1,10,20,25,30,35,40,45,50,55,60,65,70,75,80,85,90,95,100};
        static readonly int[] PaceChoices={0,18,20,22,24,26,28,30,31,32,33,34,35,36,52,74};

        void RosterComparison(float x,float y)
        {
            roster.Refresh(Village);
            TextAt(x,y,300,"COMPARE SETTLERS",18,Gold,true);
            TextAt(x+224,y+2,246,$"{roster.rows.Count} of {roster.count} named residents",14,Muted);
            if(Button(new Rect(x+491,y,129,28),"Clear filters"))
            {
                roster.Clear();
                rosterPage=0;
                picker=-1;
                return;
            }
            void Menu(int id,float left,float width,string name,bool chosen)
            {
                if(Button(new Rect(x+left,y+41,width,32),name,picker==id||chosen))
                    picker=picker==id ? -1 : id;
            }
            Menu((int)Column.Role,0,223,"Role    /    "+(roster.role?.ToString()??"All"),roster.role.HasValue);
            Menu(TradePicker,230,223,"Skill    /    "+(roster.trade?.ToString()??"Current role"),roster.trade.HasValue);
            Menu((int)Column.Eligibility,460,244,"Show    /    "+EligibilityNames[(int)roster.eligibility],roster.eligibility!=Eligible.None);
            if(picker>=0) { ChooseRosterFilter(x,y); return; }
            float at=x;
            for(int i=0;i<Headers.Length;i++)
            {
                int width=ColWidth[i];
                var column=(Column)i;
                bool active=column==roster.sort;
                var rect=new Rect(at,y+87,width-2,29);
                bool over=rect.Contains(Event.current.mousePosition);
                Bar(rect,active?0x634727:over?Slate:Quiet);
                Label(rect,Headers[i]+(active ? roster.descending?" ↓":" ↑":""),13,active||over?Gold:Cream,true);
                if(GUI.Button(rect,GUIContent.none,GUIStyle.none))
                {
                    roster.descending=active ? !roster.descending : i>=(int)Column.Stars;
                    roster.sort=column;
                    rosterPage=0;
                }
                if(i>=(int)Column.Stars && i<roster.minimum.Length)
                {
                    var f=new Rect(at,y+119,width-2,25);
                    int min=roster.minimum[i];
                    Bar(f,min>0?0x29514c:f.Contains(Event.current.mousePosition)?Slate:Deep);
                    Label(f,min>0?min+"+":"Any",13,min>0?Aqua:Muted);
                    if(GUI.Button(f,GUIContent.none,GUIStyle.none))picker=i;
                }
                at+=width;
            }
            TextAt(x+7,y+120,211,"Filter by minimum",13,Muted);
            var rows=roster.rows;
            int pages=Mathf.Max(1,(rows.Count+RowsPerPage-1)/RowsPerPage);
            rosterPage=Mathf.Clamp(rosterPage,0,pages-1);
            int first=rosterPage*RowsPerPage;
            Person detail=null;
            for(int i=first;i<rows.Count && i<first+RowsPerPage;i++)
            {
                var data=rows[i];
                var p=data.person;
                var line=new Rect(x,y+153+(i-first)*48,704,45);
                bool selected=living.SelectedId==p.Id;
                bool over=line.Contains(Event.current.mousePosition);
                if(over||selected&&detail==null)detail=p;
                Bar(line,over?0x315564:selected?0x214759:Quiet);
                if(selected)Bar(new Rect(x,line.y,3,line.height),Aqua);
                Portrait(p.Id,new Rect(x+7,line.y+6,33,33),selected?Gold:Rule);
                TextAt(x+46,line.y+1,92,p.Name,14,selected?Aqua:Cream,true);
                TextAt(x+46,line.y+20,92,"#"+p.Id.ToString("00"),12,Muted);
                float start=x+ColWidth[0];
                for(int j=1;j<ColWidth.Length;j++)
                {
                    string caption=(Column)j switch
                    {
                        Column.Role=>p.Role.ToString(),
                        Column.Speed=>data.speed.ToString("0.00"),
                        Column.Eligibility=>Meets[(int)data.ready],
                        _=>((int)data.Value((Column)j)).ToString()
                    };
                    int shade=j==1 ? Gold : j==8 ? data.ready==Eligible.None?Muted:Jade :
                        j==(int)roster.sort ? Aqua:Cream;
                    Label(new Rect(start,line.y,ColWidth[j]-2,line.height),caption,14,shade,j==(int)roster.sort);
                    start+=ColWidth[j];
                }
                // A change in cargo or skill can reorder a live table while
                // the button is held. Never select the new occupant of a row.
                if(over && Event.current.type==EventType.MouseDown && Event.current.button==0)
                    pressedResident=p.Id;
                if(GUI.Button(line,GUIContent.none,GUIStyle.none) && pressedResident==p.Id)
                {
                    InspectPerson(p.Id,"comparison");
                    return;
                }
            }
            if(rows.Count==0)
            {
                Label(new Rect(x,y+206,704,29),"No settlers match these filters.",17,Cream,true);
                Label(new Rect(x,y+241,704,29),"Lower a minimum or clear the filters above.",14,Muted);
            }
            Bar(new Rect(x,y+402,704,1),Rule);
            if(detail==null && first<rows.Count)detail=rows[first].person;
            if(detail!=null)EligibilityDetail(x,y+410,detail);
            TextAt(x,y+492,704,"Stars show command rank. Speed is terrain cost per second at the current load.",13,Muted);
            TextAt(x,y+517,490,"Choose a name to inspect. Select a heading to sort.",13,Muted);
            if(pages<=1)return;
            if(Button(new Rect(x+526,y+513,42,28),"<"))rosterPage=(rosterPage+pages-1)%pages;
            Label(new Rect(x+568,y+513,92,28),$"{rosterPage+1} / {pages}",14,Cream);
            if(Button(new Rect(x+660,y+513,44,28),">"))rosterPage=(rosterPage+1)%pages;
        }

        void EligibilityDetail(float x,float y,Person p)
        {
            var b=p.bio;
            string command=b.stars==4?"Highest rank":b.CanPromote?"Requirements met":
                $"Requires level {b.CommandLevel} and Leadership {b.CommandLeadership}"+
                (b.CommandObjectives>0?$"    Objectives {b.Count(Deed.Objective)} / {b.CommandObjectives}":"");
            string name=Council.Name(b.preference);
            string title=Village.council.Requirement(b,b.preference);
            if(b.title!=Hero.None) { name=Council.Name(b.title);title="Title held"; }
            else if(b.offer!=Hero.None) { name=Council.Name(b.offer);title="Offer available"; }
            else if(b.Level>=20) title="All level checks spent";
            else if(title=="") title=$"Eligible for a check at level {(b.Level/5+1)*5} if nominated";
            TextAt(x,y,690,p.Name+"    /    "+Compact(p),14,Aqua,true);
            TextAt(x,y+25,690,"Command    /    "+command,14,Cream);
            TextAt(x,y+49,690,name+"    /    "+title,14,Cream);
        }

        void ChooseRosterFilter(float x,float y)
        {
            int id=picker;
            string prompt=id==TradePicker?"Compare experience in a profession":id==(int)Column.Role?"Filter by current role":
                id==(int)Column.Eligibility?"Filter by career eligibility":"Set a minimum for "+Headers[id];
            TextAt(x,y+102,664,prompt,18,Gold,true);
            int n=0;
            bool Option(string caption,bool selected)
            {
                int slot=n++;
                var rect=new Rect(x+177*(slot%4),y+153+56*(slot/4),170,43);
                if(!Button(rect,caption,selected))return false;
                rosterPage=0;
                picker=-1;
                return true;
            }
            if(id==TradePicker||id==(int)Column.Role)
            {
                bool skill=id==TradePicker;
                var active=skill?roster.trade:roster.role;
                if(Option(skill?"Current role":"All roles",!active.HasValue))
                {
                    if(skill)roster.trade=null;else roster.role=null;
                }
                for(int i=skill?1:0;i<12;i++)
                {
                    var job=(Job)i;
                    if(job>Job.Scout && !Village.people.Exists(p=>p.Role==job ||
                        skill && (p.bio.training[i]>0 || p.bio.history.Contains(job))))continue;
                    if(!Option(job.ToString(),job==active))continue;
                    if(skill)roster.trade=job;else roster.role=job;
                }
            }
            else if(id==(int)Column.Eligibility)
            {
                for(int i=0;i<EligibilityNames.Length;i++)
                    if(Option(EligibilityNames[i],(int)roster.eligibility==i))roster.eligibility=(Eligible)i;
                TextAt(x,y+225,699,"Command checks the next star. Title checks each person's preferred hero path.",14,Muted);
                TextAt(x,y+252,699,"Viewing eligibility spends no checks and grants no promotions.",14,Muted);
            }
            else
            {
                var options=(Column)id switch
                {
                    Column.Stars=>StarChoices, Column.Level=>LevelChoices,
                    Column.Speed=>PaceChoices, _=>RatingChoices
                };
                foreach(int value in options)
                    if(Option(value==0?"Any":value+"+",value==roster.minimum[id]))roster.minimum[id]=value;
            }
            if(Button(new Rect(x,y+502,175,32),"Back to roster"))picker=-1;
        }
    }
}
