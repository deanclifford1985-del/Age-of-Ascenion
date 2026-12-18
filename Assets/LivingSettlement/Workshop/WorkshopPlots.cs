using UnityEngine;
using Ascension.Settlers;
using static UnityEngine.Mathf;
using static Ascension.Workshop.Sculpt;

namespace Ascension.Workshop
{
    internal static partial class CrownPlots
    {
        // The site ticket owns the footprint and south door. The miniature on
        // the construction card and the finished yard use this same model.
        static void TradeFront(Sculpt s,Facility f,bool grove)
        {
            int trim=grove?Jade:Gold,cloth=grove?Violet:Blue;
            if(grove)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    var p=V(i*.85f,.11f,.42f);
                    s.Turn(p,p+Y*1.41f,.44f,.19f,Bark,9);
                    for(int j=-1;j<=1;j++)
                    {
                        var b=p+V(i*.19f,1.64f+.21f*j,j*.79f);
                        s.Turn(p+Y*.67f,b,.171f,.084f,Ash);
                        s.Turn(p+Y*.34f,p+V(.42f*i,0,j*.8f),.18f,.04f,Bark);
                        s.Bead(b,V(.49f,.4f,.62f),j==0?Violet:Bud);
                        s.Leaflet(b-Y*.14f,b-V(.11f*i,.64f,.16f),X,.19f,Pine);
                        if(!s.low)s.Bead(b+V(-i*.12f,.17f,-.31f),V(.31f,.245f,.28f),0xf9c2ef);
                    }
                    s.Turn(p+Y*1.18f,V(0,1.76f,.2f),.117f,.041f,Gold,7);
                }
                s.Bead(V(0,1.79f,.49f),V(.94f,.34f,.9f),Pine);
                s.Bead(V(.12f,2.03f,.38f),V(.74f,.35f,.72f),Violet);
                s.Band(V(0,1.63f,-.08f),V(0,1.63f,-.33f),.18f,Jade,7);
            }
            s.Panel(V(0,.505f,-.21f),V(.64f,.86f,.184f),Ink);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.36f;
                s.Band(V(x,.1f,-.305f),V(x,.98f,-.305f),grove?.116f:.083f,Oak,8);
                s.Band(V(x,.79f,-.305f),V(x,.89f,-.305f),.121f,trim,8);
                if(!s.low)
                {
                    s.Panel(V(x,.671f,-.467f),V(.117f,.147f,.124f),grove?Jade:0xffdf6b);
                    s.Turn(V(x,.732f,-.467f),V(x,.823f,-.467f),.136f,.012f,Gold,5);
                }
            }
            s.Panel(V(0,1,-.28f),V(.94f,.14f,.153f),Ash);
            s.Panel(V(0,1.063f,-.374f),V(.29f,.29f,.07f),trim,Q(0,0,45));
            s.Panel(V(0,1.063f,-.419f),V(.218f,.218f,.047f),cloth,Q(0,0,45));
            if(Settlement.Workshop(f))
            {
                s.Panel(V(0,.66f,-1.19f),V(.904f,.121f,.387f),grove?Pine:Honey,Q(0,5));
                foreach(float x in new[]{-.348f,.348f})
                {
                    s.Panel(V(x,.33f,-1.2f),V(.133f,.61f,.252f),Oak);
                    s.Band(V(x,.512f,-1.2f),V(x,.58f,-1.2f),.142f,Gold,6);
                }
                s.Panel(V(-.143f,.756f,-1.174f),V(.385f,.072f,.149f),f==Facility.Fletcher?Ash:Steel,Q(0,9));
            }
            if(f==Facility.Blacksmith)
            {
                // Bell furnace, glowing firebox and two-tiered anvil.
                var c=V(-.79f,0,.13f);
                s.Turn(c,c+Y*1.39f,.552f,.339f,grove?Bark:Iron,9);
                s.Turn(c+Y*1.38f,c+Y*2.57f,.335f,.2f,grove?Ash:Slate,9);
                foreach(float y in new[]{1.47f,2.16f,2.41f})s.Band(c+Y*y,c+Y*(y+.096f),.292f,Gold,9);
                s.Band(c+Y*2.5f,c+Y*2.65f,.338f,Iron,9);
                s.Band(c+Y*2.64f,c+Y*2.658f,.231f,grove?Jade:0xff8331,9);
                var a=c+V(0,.46f,-.469f);
                s.Panel(a,V(.596f,.646f,.18f),Ink);
                s.Bead(a-Z*.071f,V(.233f,.271f,.118f),grove?Jade:0xff5d11);
                s.Bead(a-Z*.141f-Y*.063f,V(.152f,.182f,.107f),Gilt);
                var h=V(.84f,.54f,-.761f);
                s.Turn(h-Y*.482f,h,.261f,.212f,Oak);
                s.Band(h-Y*.11f,h-Y*.02f,.237f,Iron);
                s.Panel(h+Y*.144f,V(.255f,.266f,.261f),Iron);
                s.Panel(h+Y*.313f,V(.636f,.145f,.264f),Steel);
                s.Turn(h+V(-.283f,.312f),h+V(-.507f,.354f),.139f,.007f,Steel);
            }
            else if(f==Facility.Fletcher)
            {
                for(int j=-1;j<=1;j++)
                {
                    var a=V(.79f+j*.223f,.796f,-.74f);
                    s.Cord(.044f,Gold,a-Y*.617f,a+V(.151f,-.331f),a+X*.19f,
                        a+V(.151f,.331f),a+Y*.617f);
                    s.Band(a-Y*.623f,a+Y*.623f,.012f,Linen,5);
                }
                s.Panel(V(.81f,.351f,-.612f),V(.962f,.093f,.143f),Oak);
                for(int i=-1;i<=1;i+=2)
                {
                    var a=V(i*.67f,.413f,.387f);
                    for(int j=0;j<3;j++)
                    {
                        var tip=a+V(j*.177f-.18f,1.91f-(j%2)*.22f,0);
                        s.Band(a,tip,.039f,Oak);
                        s.Turn(tip-Y*.241f,tip+Y*.183f,.122f,.004f,trim,6);
                    }
                }
                for(int j=0;j<4;j++)
                    s.Band(V(-.847f,.681f,-.479f-j*.042f),V(-.847f,.681f,-.531f-j*.042f),
                        .438f-.102f*j,j%2==0?Linen:cloth,14);
            }
            else if(f==Facility.SiegeWorkshop)
            {
                s.Panel(V(.55f,.608f,-.662f),V(1.15f,.205f,.862f),Ash);
                for(int j=0;j<2;j++)s.Band(V(.15f+j*.814f,.4f,-.99f),V(.15f+j*.814f,.4f,-1.18f),.326f,Iron);
                s.Band(V(.22f,.33f,-.63f),V(.92f,2.18f,-.63f),.101f,Oak);
                s.Bead(V(.92f,2.18f,-.63f),V(.29f,.144f,.269f),Gold);
            }
            else
            {
                for(int side=-1;side<=1;side+=2)
                {
                    var p=V(side*.88f,.82f,-.792f);
                    if(f==Facility.Armory)
                    {
                        var foot=V(side*.99f,.09f,.065f);
                        s.Band(foot,foot+Y*1.35f,.382f,grove?Bark:Limestone,12);
                        if(!grove)Cone(s,foot+Y*1.36f,.463f,.719f);
                        s.Band(p,p-Z*.12f,.382f,Gold,10);
                        s.Band(p-Z*.123f,p-Z*.15f,.322f,cloth,10);
                        s.Panel(p-Z*.161f,V(.237f,.237f,.072f),trim,Q(0,0,45));
                        var handle=p-Y*.336f+Z*.081f;
                        s.Band(handle-Y*.41f,handle+Y*.175f,.047f,Oak);
                        s.Leaflet(handle,handle+Y*1.118f,X,.136f,Ice);
                        s.Band(handle-X*.27f,handle+X*.27f,.063f,Gold);
                    }
                    else
                    {
                        s.Band(p-Y*.709f,p+Y*.456f,.061f,Oak);
                        s.Turn(p-Y*.263f,p+Y*.245f,.208f,.31f,Steel,8);
                        s.Band(p-Y*.23f,p-Y*.16f,.25f,Gold);
                        s.Bead(p+Y*.434f,V(.213f,.254f,.199f),Ice);
                        s.Panel(p+V(0,.403f,-.201f),V(.31f,.079f,.08f),Iron);
                        s.Leaflet(p+Y*.59f,p+V(0,.889f,.18f),Z,.185f,cloth);
                        for(int arm=-1;arm<=1;arm+=2)
                            s.Bead(p+V(.281f*arm,.156f),V(.166f,.169f,.257f),trim);
                    }
                }
            }
        }
    }
}
