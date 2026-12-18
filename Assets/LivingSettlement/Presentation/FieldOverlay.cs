using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        Vector2 ProjectField(Vector3 p)=>ToUI(p)*ProjectUnits;
        void FieldOverlay()
        {
            DrawInstructions(false);
            int shade=Field.Contested?Amber:Field.Own.present?Sea:Field.Opponent.present?Hostile:Ivory;
            var center=w.Pos(Field.Center);
            Vector2 before=default;
            for(int i=0;i<=64;i++)
            {
                float theta=Mathf.PI*2*i/64;
                var point=center+V(Mathf.Cos(theta),0,Mathf.Sin(theta))*Crossing.Radius;
                point.y=w.elevation[w.At(point)]+.035f;
                var pixel=ProjectField(point);
                if(i>0 && InView(pixel))
                {
                    hud.Line(before,pixel,4.5f,Night,.7f);
                    hud.Line(before,pixel,2,shade,.92f);
                }
                before=pixel;
            }
            if(HasPerson)FormationPreview();
            FieldFlags(Field.Own,residents,true);
            FieldFlags(Field.Opponent,opposing,false);
            foreach(var shot in Field.flying)TraceShot(shot);
        }

        bool InView(Vector2 p)=>p.x>=-100 && p.x<=HudW+100 && p.y>=-100 && p.y<=HudH+100;

        void FieldFlags(FieldCompany side,Dictionary<int,PersonView> views,bool own)
        {
            float tick=Field.ticks+living.Interpolation;
            foreach(var f in side.units)
            {
                var v=views[f.id];
                if(!f.Alive || !v.visible || !own && !Field.Own.Sees(f.Cell))continue;
                bool active=own && living.Includes(f.id);
                int color=!own?Hostile:active?Sea:Ivory;
                float lift=f.Person.treewalker?.70f:f.Person.standardBearer?.74f:.32f;
                var pt=ProjectField(v.body.position+Vector3.up*(v.height*v.body.localScale.x+lift));
                if(!InView(pt))continue;
                float width=Mathf.Clamp(535/cam.orthographicSize,24,75);
                float left=pt.x-width*.5f;
                if(!own || active || f.hp<f.stats.health || !hideTags)
                {
                    hud.Meter(R(left,pt.y,width,7),f.hp/(float)f.stats.health,color);
                    if(active && f.nerve<f.stats.morale)
                        hud.Meter(R(left,pt.y+6,width,4),f.nerve/(float)f.stats.morale,Amber);
                }
                if(f.Person.bio.commanding)
                {
                    int stars=f.Person.bio.stars;
                    hud.Fill(R(pt.x-21,pt.y-16,42,15),Night,.96f);
                    for(int i=0;i<stars;i++)
                        hud.Fill(R(pt.x+9*(i-(stars-1)*.5f)-2.8f,pt.y-11,5.6f,5.6f),0xffffff,1,45);
                }
                if(!hideTags && (f.injured>0 && tick-f.injured<6 || f.lastMiss>0 && tick-f.lastMiss<6))
                {
                    bool miss=f.lastMiss>f.injured;
                    int at=miss?f.lastMiss:f.injured;
                    var r=R(pt.x-30,pt.y-37-(tick-at)*4,60,27);
                    hud.Fill(r,Night,.82f);
                    hud.Text(r,miss?"Miss":"−"+f.lastDamage,16,miss?Pale:own?Hostile:Amber,true,Center);
                }
                if(f.release>0)
                    hud.Meter(R(left,pt.y-4,width,4),1-(f.release-tick)/f.stats.windup,Amber);
            }
        }

        void TraceShot(Shot s)
        {
            var source=Field.AtKey(s.source);
            bool magic=source.stats.magic>0;
            float t=(Field.ticks+living.Interpolation-s.fire)/(s.land-s.fire);
            Vector3 Point(float a)
            {
                var point=Vector3.Lerp(w.Pos(s.from),w.Pos(s.to),a);
                point.y+=1.08f+(magic?.46f:1.35f)*Mathf.Sin(a*Mathf.PI);
                return point;
            }
            var missile=Point(t);
            var tail=Point(Mathf.Max(0,t-.16f));
            if(!Field.Own.Sees(w.At(missile)) || !Field.Own.Sees(w.At(tail)))return;
            var a=ProjectField(missile);
            if(!InView(a))return;
            var b=ProjectField(tail);
            int tint=source.Army==Field.Own?Sea:Hostile;
            hud.Line(a,b,magic?8:4,magic?tint:Night,.88f);
            hud.Line(a,b,magic?3:2,magic?Ivory:Amber);
            if(magic)
            {
                hud.Disk(R(a.x-8,a.y-8,16,16),tint);
                hud.Disk(R(a.x-4,a.y-4,8,8),Ivory);
            }
            else hud.Fill(R(a.x-2,a.y-2,4,4),tint,1,45);
        }

        void FormationPreview()
        {
            var f=Principal;
            if(f.Goal==null)return;
            int start=f.Cell;
            for(int i=0;i<f.orders.Count;i++)
            {
                var o=f.orders[i];
                if(previews.Count<=i)previews.Add(new PreviewLeg());
                var leg=previews[i];
                if(leg.revision!=Village.revision || leg.start!=start || leg.goal!=o.cell)
                {
                    leg.revision=Village.revision;
                    leg.start=start;
                    leg.goal=o.cell;
                    Field.Preview(Field.Own,start,o.cell,leg.tiles);
                }
                int color=o.action==FieldAction.Attack?Hostile:o.action==FieldAction.AttackMove?Amber:Sea;
                bool show=i>0 || f.orders.Count>1 || Time.unscaledTime-pingTime<3 || living.Rate==0;
                if(show)
                {
                    var prior=ProjectField(w.Pos(start));
                    foreach(int next in leg.tiles)
                    {
                        var point=ProjectField(w.Pos(next));
                        if(InView(point))hud.Line(prior,Vector2.Lerp(prior,point,.72f),2.4f,color,.8f);
                        prior=point;
                    }
                    var end=ProjectField(w.Pos(o.cell));
                    if(InView(end))hud.Fill(R(end.x-5,end.y-5,10,10),color,1,45);
                }
                start=o.cell;
            }
        }
    }
}
