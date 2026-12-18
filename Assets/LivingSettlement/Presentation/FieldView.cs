using System.Collections.Generic;
using Ascension.Settlers;
using Ascension.Workshop;
using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        Crossing Field=>living.Battle;
        readonly Dictionary<int,PersonView> opposing=new();
        bool viewingField,storedTownCamera;
        Vector3 townFocus;
        float townYaw,townZoom;
        bool townFollow,townSoil;
        int fieldOutcome;

        void RemoveFieldActors(Dictionary<int,PersonView> actors)
        {
            foreach(var v in actors.Values)
            {
                v.body.gameObject.SetActive(false);
                Destroy(v.body.gameObject);
            }
            actors.Clear();
        }

        bool SwitchFieldView()
        {
            living.FieldPause=false;
            if(Field==null && !viewingField)return false;
            RemoveFieldActors(residents);
            RemoveFieldActors(opposing);
            if(Field!=null && !viewingField)
            {
                townFocus=focus;
                townYaw=yaw;
                townZoom=cam.orthographicSize;
                townFollow=follow;
                townSoil=soil;
                storedTownCamera=true;
            }
            viewingField=Field!=null;
            if(!viewingField)return false;
            fieldOutcome=0;
            briefing=null;
            detail.Clear();
            marshal=guarded=0;
            hidePanels=hideTags=all=follow=soil=false;
            yaw=0;
            cam.orthographicSize=9;
            FocusHome();
            appliedFog=appliedTerrain=-1;
            ResetPanels();
            CreateCompany(Field.Own,residents);
            CreateCompany(Field.Opponent,opposing);
            CameraPose();
            RenderCompanies();
            Debug.Log($"Crownmere Crossing ready   {Field.player}   {Field.Own.Survivors} deployed   tick {Field.ticks}");
            return true;
        }

        void RestoreTownCamera()
        {
            if(!storedTownCamera)return;
            storedTownCamera=false;
            focus=townFocus;
            yaw=townYaw;
            cam.orthographicSize=townZoom;
            follow=townFollow;
            soil=townSoil;
        }

        void CreateCompany(FieldCompany side,Dictionary<int,PersonView> views)
        {
            foreach(var f in side.units)
            {
                var p=f.Person;
                string role=p.Role==Job.Archer && side.nation==Nation.Crown?"Longbowman":f.Title;
                int stage=p.standardBearer?4:p.Role==Job.Caster?3:2;
                var kit=new Costume(role,stage,0,side.nation==Nation.Grove);
                var root=WorkshopLibrary.Child(transform,side.nation+" "+p.Id+" "+p.Name);
                var figure=WorkshopLibrary.Child(root,role);
                float height=p.treewalker?2.68f:p.Role==Job.Centaur?1.91f:p.standardBearer?1.79f:
                    p.Role==Job.Caster?1.74f:p.Role==Job.Archer?1.52f:1.63f;
                figure.localScale=Vector3.one*height;
                Footing.Create(figure);
                var view=new PersonView{body=root,role=role,height=height,shownRank=stage,
                    portrait=null,
                    actor=new Performer(figure,kit,true)};
                views.Add(f.id,view);
                root.gameObject.SetActive(false);
            }
        }

        void RenderCompanies()
        {
            bool changed=appliedTerrain!=Village.visualRevision;
            if(changed)RefreshVillage();
            if(changed || appliedFog!=Village.fogRevision)VillageFog(changed);
            PoseArmy(Field.Own,residents,true);
            PoseArmy(Field.Opponent,opposing,false);
            if(!HasPerson)follow=false;
            bool ring=HasPerson && !hidePanels;
            if(halo.gameObject.activeSelf!=ring)halo.gameObject.SetActive(ring);
            if(HasPerson)
            {
                scout=residents[living.SelectedId].body.position;
                halo.position=scout+Vector3.up*.03f;
                halo.localScale=Vector3.one*Mathf.Max(1,cam.orthographicSize*.04f);
                if(follow)focus=Vector3.Lerp(focus,scout,1-Mathf.Exp(-Time.unscaledDeltaTime*9));
            }
            focus.x=Mathf.Clamp(focus.x,Crossing.LowX,Crossing.HighX);
            focus.z=Mathf.Clamp(focus.z,Crossing.LowZ,Crossing.HighZ);
            CameraPose();
            if(cam.orthographicSize<5)
            {
                float q=Mathf.InverseLerp(5,1.8f,cam.orthographicSize);
                cam.transform.rotation=Quaternion.Euler(Mathf.Lerp(45,23,q),yaw,0);
                cam.transform.position=focus+Vector3.up*(.92f*q)-cam.transform.forward*195;
            }
            NearWoodland(changed);
        }

        void PoseArmy(FieldCompany army,Dictionary<int,PersonView> views,bool own)
        {
            float size=Mathf.Clamp(cam.orthographicSize*.061f,.91f,1.17f);
            float tick=Field.ticks+living.Interpolation;
            float now=tick*Settlement.Step;
            foreach(var f in army.units)
            {
                var v=views[f.id];
                bool seen=own || Field.Own.Sees(f.Cell);
                bool fallen=!f.Alive;
                bool show=seen && (!fallen || tick-f.fellAt<6);
                if(show!=v.body.gameObject.activeSelf)v.body.gameObject.SetActive(show);
                v.visible=show;
                if(!show){v.positioned=false;continue;}
                OfficerFlag(f,v);
                bool moving=f.next>=0;
                Vector3 point=w.Pos(f.Cell);
                if(moving)
                {
                    float t=f.Fraction+living.Interpolation*f.stats.speed/(100*army.Roster.MoveCost(f.next));
                    point=Vector3.Lerp(point,w.Pos(f.next),t);
                }
                var forward=w.Pos(f.facing)-point;
                forward.y=0;
                if(forward.sqrMagnitude<.001f)forward=new Vector3(army.Sign,0,0);
                var q=Quaternion.LookRotation(forward);
                float dt=v.positioned?Mathf.Clamp(now-v.lastTime,0,.25f):0;
                v.body.rotation=v.positioned?Quaternion.RotateTowards(v.body.rotation,q,dt*860):q;
                v.body.localScale=Vector3.one*size;
                if(fallen)
                {
                    float t=Mathf.SmoothStep(0,1,(tick-f.fellAt)/6);
                    v.body.rotation=q*Quaternion.Euler(0,0,83*t);
                    point.y-=.22f*t;
                }
                else if(f.injured>0 && tick-f.injured<3)
                    v.body.rotation*=Quaternion.Euler(-8*Mathf.Sin((tick-f.injured)*Mathf.PI/3),0,0);
                v.body.position=point;
                bool run=f.stats.speed>210 || f.retreatUntil>tick || f.Goal?.action==FieldAction.FallBack;
                float step=f.Person.Role==Job.Centaur?Workshop.Motion.HoofStroke(run)/Workshop.Motion.HoofPlant(run):
                    Workshop.Motion.CycleLength(run,false);
                if(v.positioned && moving)v.phase=Mathf.Repeat(v.phase+
                    Vector3.Distance(point,v.last)/(size*v.height*step),1);
                v.last=point;
                v.positioned=true;
                v.lastTime=now;
                float release=f.release>0?f.release:f.castAt;
                float recovery=Mathf.Min(5,f.stats.period-f.stats.windup);
                bool strike=!moving && !fallen && (f.release>0 || f.castAt>0 && tick-f.castAt<recovery);
                float swing=tick<=release?.68f*(1-(release-tick)/f.stats.windup):
                    .68f+.32f*(tick-release)/recovery;
                var pose=strike?ActionPose.Engage:moving?run?ActionPose.Run:ActionPose.Walk:ActionPose.Idle;
                int detail=cam.orthographicSize<8?0:cam.orthographicSize<22?1:2;
                v.actor.Play(new Workshop.Motion(pose,now,v.phase,strike?Mathf.Clamp01(swing):0),detail);
            }
        }
    }
}
