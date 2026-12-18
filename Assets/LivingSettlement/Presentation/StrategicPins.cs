using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        // Spatial summaries appear only at strategic zoom in large settlements.
        // Each one owns exactly the displayed IDs, never a remote roster slice.
        sealed class AreaPin
        {
            internal Vector2 sum;
            internal Job job;
            internal readonly List<int> ids=new();
            internal Rect rect;
            internal bool selected;
        }
        readonly List<AreaPin> pins=new();
        readonly Dictionary<(int x,int y,Job job),AreaPin> clusters=new();

        void ClearStacks()
        {
            clusters.Clear();
        }
        void CountAt(Person p,Job job,Vector2 center,bool active)
        {
            if(center.x<0 || center.x>Wide || center.y<0 || center.y>High)return;
            var key=(Mathf.FloorToInt(center.x/132),Mathf.FloorToInt(center.y/96),job);
            if(!clusters.TryGetValue(key,out var pin))
            {
                if(pins.Count==clusters.Count)pins.Add(new AreaPin());
                pin=pins[clusters.Count];
                pin.sum=Vector2.zero;
                pin.selected=false;
                pin.rect=Rect.zero;
                pin.ids.Clear();
                pin.job=job;
                clusters.Add(key,pin);
            }
            pin.sum+=center;
            pin.ids.Add(p.Id);
            pin.selected|=active;
        }

        void DrawStacks(Vector2 pointer)
        {
            for(int index=0;index<clusters.Count;index++)
            {
                var pin=pins[index];
                var center=pin.sum/pin.ids.Count;
                const int h=25;
                float width=pin.ids.Count>1?54:25;
                for(int j=0;j<4;j++)
                {
                    Vector2 off=j switch
                    {
                        0=>new Vector2(0,-27),1=>new Vector2(0,27),2=>new Vector2(33,-13),_=>new Vector2(-33,-13)
                    };
                    var r=R(center.x+off.x-width*.5f,center.y+off.y-h*.5f,width,h);
                    if(!ClearForLabel(r))continue;
                    pin.rect=r;
                    occupied.Add(r);
                    var box=NameRect(r);
                    bool hot=r.Contains(pointer);
                    int ink=hot || pin.selected?Sea:Amber;
                    if(pin.ids.Count>1)
                    {
                        hud.Fill(box,Night,.94f);
                        hud.Outline(box,ink,1f);
                        hud.Text(NameRect(R(r.x+24,r.y,28,h)),pin.ids.Count.ToString(),16,ink,true,Center);
                    }
                    hud.Map(NameRect(R(r.x,r.y,h,h)),living.Pins.Get(pin.job,pin.selected));
                    if(hot)hud.tip=Career.Profession(pin.job)+"   ·   "+pin.ids.Count+" here. Click to select this group.";
                    break;
                }
            }
        }

        bool SelectStack(Vector2 pointer)
        {
            if(cam.orthographicSize<=18 || Village.people.Count<=32)return false;
            for(int i=0;i<clusters.Count;i++)
            {
                var pin=pins[i];
                if(!pin.rect.Contains(pointer))continue;
                if(pin.ids.Count==1 || Keyboard.current?.ctrlKey.isPressed==true)
                    PickResident(pin.ids[0],"shield");
                else
                {
                    living.SelectSet(pin.ids,Keyboard.current?.shiftKey.isPressed==true);
                    follow=false;
                    OpenSheet(Sheet.Closed);
                }
                return true;
            }
            return false;
        }
    }
}
