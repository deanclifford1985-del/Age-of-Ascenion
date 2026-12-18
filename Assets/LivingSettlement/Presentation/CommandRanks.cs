using System;
using Ascension.Settlers;
using Ascension.Workshop;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        void RankButtons(Person p,float x,float y)
        {
            var b=p.bio;
            int deeds=b.Count(Deed.Objective);
            hud.Fill(R(x,y,885,1),Brass);
            hud.Text(R(x,y+5,495,34),b.RankName+"   ·   "+(b.commanding?b.Capacity+" seats":b.stars>0?"Standby":"In service")+
                "   ·   "+deeds+" objectives",18,Amber,true);
            bool active=!Field.Finished && !p.Enrolled && !b.dead;
            if(b.stars<4)
                hud.Button("Appoint",R(x+497,y+15,193,48),"Promote",false,active && b.CanPromote);
            if(b.stars>0)
                hud.Button(b.commanding?"StandDown":"Recall",R(x+699,y+15,186,48),
                    b.commanding?"Stand down":"Recall",false,active);
            hud.Text(R(x,y+39,492,54),b.Qualification,17,Pale,false,Left,false,true);
        }

        void ChangeOfficer(string action)
        {
            if(!HasPerson)return;
            var p=living.Selected;
            bool step=action=="StandDown",recall=action=="Recall";
            bool ok=Field.Appoint(Field.Own,p.Id,step,recall);
            living.Notice(!ok?"Check service requirements":p.Name+"   ·   "+p.bio.RankName+
                (step?"  stood down":recall?"  recalled":"  promoted"));
        }

        void OfficerFlag(Fighter f,PersonView v)
        {
            var p=f.Person;
            int rank=p.bio.commanding && !p.standardBearer?p.bio.stars:0;
            if(v.standardRank==rank)return;
            if(v.standard)
            {
                v.standard.gameObject.SetActive(false);
                Destroy(v.standard.gameObject);
            }
            v.standardRank=rank;
            if(rank==0)return;
            var emblem=new Costume(v.actor.outfit.role,rank,0,p.bio.nation==Nation.Grove);
            v.standard=WorkshopLibrary.Attach(v.actor.root,"Company standard",true,
                Workshop.Equipment.Make(Part.Banner,emblem,false)).transform;
            v.standard.localScale=Vector3.one*.77f;
            v.standard.localPosition=V(-.118f,.865f,-.18f);
            v.standard.localRotation=Quaternion.Euler(-7,0,6);
        }
    }
}
