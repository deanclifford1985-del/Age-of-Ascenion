using Ascension.Settlers;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Ascension
{
    // Strategic zoom only. The shield is an inspection button in the HUD.
    // The complete 3D worker and the selection ring stay on the ground.
    public partial class Survey
    {
        const int PinWidth=24;
        static readonly Vector2[] PinDirections={
            new(0,-1), new(.8f,-.6f),new(-.8f,-.6f), new(1,0),new(-1,0),
            new(.8f,.6f),new(-.8f,.6f),new(0,1)
        };

        Rect RolePin(Vector2 point,Job trade,bool selected)
        {
            if(point.x<0||point.x>Wide||point.y<2||point.y>High)return Rect.zero;
            for(int ring=0;ring<4;ring++)
            foreach(var direction in PinDirections)
            {
                var target=point+direction*(27+ring*24);
                var r=new Rect(Round(target.x)-PinWidth/2,Round(target.y)-PinWidth/2,PinWidth,PinWidth);
                var padding=new Rect(r.x-1,r.y-1,r.width+2,r.height+2);
                if(!ClearForLabel(padding)) continue;
                occupied.Add(r);
                var a=(point+direction*3)*ProjectUnits;
                var b=(target-direction*7)*ProjectUnits;
                hud.Line(a,b,3,Deep,.78f);
                hud.Line(a,b,1,selected?Aqua:Gold);
                hud.Map(NameRect(r),living.Pins.Get(trade,selected));
                return r;
            }
            return Rect.zero;
        }

        // The hint has no input handler. If no adjacent space is free, the
        // roster row still lights up without covering a second selectable pin.
        void PinCard(Person p,Rect badge)
        {
            float width=Max(248,211/hud.U)/ProjectUnits, height=Max(66,53/hud.U)/ProjectUnits;
            for(int ring=0;ring<3;ring++)
            for(int side=0;side<8;side++)
            {
                float gap=7+ring*24;
                float x=side<4 ? ((side&1)==0?badge.xMax+gap:badge.x-width-gap) :
                    side<6 ? badge.center.x-width*.5f : badge.center.x-26;
                float y=side<2 ? badge.center.y-height*.5f : side<4 ? badge.y :
                    (side&1)==0 ? badge.y-height-gap : badge.yMax+gap;
                var r=new Rect(x,y,width,height);
                if(!ClearForLabel(r))continue;
                var box=NameRect(r);
                hud.Fill(box,CrownCanvas.Night,.97f);
                hud.Outline(box,CrownCanvas.Brass,1.4f);
                hud.Text(R(box.x+11,box.y+4,box.width-22,box.height*.44f),p.Name+"   ·   "+residents[p.Id].role,17,CrownCanvas.Amber,true);
                hud.Text(R(box.x+11,box.center.y,box.width-22,box.height*.44f),ShortActivity(p),16,ShadeOf(StatusOf(p)));
                return;
            }
        }
    }
}

namespace Ascension.Settlers
{
    internal sealed class ProfessionPins
    {
        // Cache a small, mipmapped icon for each active tool. Draw at four
        // samples per axis in the 24-unit design grid. No font dependencies.
        readonly Texture2D[] cache=new Texture2D[22];
        public void Clear()
        {
            foreach(var icon in cache)if(icon)Workshop.WorkshopLibrary.Drop(icon);
        }
        public Texture2D Get(Job job,bool selected)
        {
            int tool=job switch
            {
                Job.Lumber=>1,Job.Harvester or Job.Gatherer=>2,Job.Builder=>3,Job.Scout=>4,
                Job.Melee=>5,Job.Archer=>6,Job.Caster=>7,Job.Farmer=>8,Job.Miner=>9,Job.Artisan=>10,_=>0
            };
            int slot=tool+(selected?11:0);
            if(cache[slot])return cache[slot];
            const int size=96;
            var t=new Texture2D(size,size,TextureFormat.RGBA32,true)
            {
                name="Crown pin "+job,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp
            };
            var data=new Color32[size*size];
            for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                int rgb=Draw(tool,selected,(x+.5f)*.25f-12,(y+.5f)*.25f-12);
                if(rgb>=0)data[y*size+x]=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            }
            t.SetPixels32(data);
            t.Apply(true,true);
            return cache[slot]=t;
        }

        static int Draw(int tool,bool selected,float x,float y)
        {
            const int ivory=0xfff4d1,gold=0xffc455,ice=0xd7faf9;
            float edge=Max(Abs(x),Max(y+1,-y+.42f*Abs(x)));
            if(edge>11.8f)return -1;
            if(edge>10.7f)return 0x061220;
            if(edge>9.4f)return selected?0x72fffb:0xf2bc54;
            int field=selected?0x00797d:y>1?0x204c88:0x142f58;
            float u=.8f*x+.6f*y,v=.8f*y-.6f*x;
            float r=x*x+y*y;
            switch(tool)
            {
                case 1: // Cleaving axe
                    if(u>1&&u<5.2f&&v>-2.6f&&v<1.5f)return ivory;
                    if(v>0&&v<6.3f&&u>1-v*.41f&&u<5.2f+v*.32f)return v>4.3f?ice:ivory;
                    if(u>-7.8f&&u<5&&Abs(v)<1.35f)return gold;
                    break;
                case 2: // A cluster of berries and a double leaf
                    if(y>3&&Abs(Abs(x)-2.4f)<2.4f-Abs(y-5.2f)*.96f)return 0xb2ef81;
                    float a=Abs(x)-3;
                    if(a*a+(y-.5f)*(y-.5f)<8.3f)return y>1.5f?ivory:0xff8294;
                    if(x*x+(y+4.4f)*(y+4.4f)<8.4f)return y>-3.5f?ivory:0xff505d;
                    break;
                case 3: // Upright, flat-headed mallet, distinct from the angled axe.
                    if(Abs(y-4.2f)<2.7f&&Abs(x)<6.9f)return Abs(x)>5.1f?gold:ivory;
                    if(y>-7.7f&&y<2&&Abs(x)<1.55f)return gold;
                    break;
                case 4: // Compass
                    if(r>28&&r<43)return gold;
                    if(Abs(v)<3.45f-.394f*Abs(u))return u>0?ivory:0x54e4ef;
                    break;
                case 5:
                    if(Abs(u+3.7f)<.95f&&Abs(v)<4.6f||u< -3&&u> -7.7f&&Abs(v)<1.3f)return gold;
                    if(u> -3&&Abs(v)<Min(1.7f,8-u))return ivory;
                    break;
                case 6:
                    if(Abs(r-40)<12&&x> -3||Abs(x+3)<.75f&&Abs(y)<6)return gold;
                    if(Abs(y)<1&&Abs(x)<8||Abs(y)<x-4&&x<7)return ivory;
                    break;
                case 7:
                    if(Abs(x)+Abs(y-3.7f)*.76f<3.4f)return ice;
                    if(Abs(x)<1.3f&&y> -7.5f&&y<2||Abs(Abs(x)-4)<1&&Abs(y-2)<1.6f)return gold;
                    break;
                case 8:
                    if(Abs(x)<.9f && Abs(y)<7.5f)return gold;
                    for(int n=0;n<3;n++)
                        if(Abs(Abs(x)-2.7f)*.6f+Abs(y+3.4f-3.5f*n-.65f*Abs(x))<1.7f)return n==2?ivory:gold;
                    break;
                case 10: // Anvil and hot billet
                    if(y>2 && y<5.3f && x>-7.5f && x<3+y)return ice;
                    if(y<2.1f && y>-3.9f && Abs(x+1.3f)<2.6f+Abs(y+.9f)*.63f)return ivory;
                    if(y<-3.8f && y>-6 && Abs(x+1.3f)<5)return gold;
                    break;
                case 9:
                    if(Abs(v)<1.16f && u>-7.9f && u<5.5f)return gold;
                    if(Abs(v)<7.6f && Abs(u-4+v*v*.058f)<1.66f-Abs(v)*.124f)return ice;
                    break;
                default:
                    if(x*x+(y-3.8f)*(y-3.8f)<11)return ivory;
                    if(y<0&&y> -5.8f&&x*x+(y+7.1f)*(y+7.1f)<43)return ivory;
                    break;
            }
            return field;
        }
    }
}
