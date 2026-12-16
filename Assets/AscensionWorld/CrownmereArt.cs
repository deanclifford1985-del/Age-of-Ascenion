using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        Transform herald, originalScout, heraldLegs, originalLegs;

        void SelectScout()
        {
            figure=map==12?herald:originalScout;
            legs=map==12?heraldLegs:originalLegs;
            originalScout.gameObject.SetActive(map!=12);
            originalLegs.gameObject.SetActive(map!=12);
            herald.gameObject.SetActive(map==12);
            heraldLegs.gameObject.SetActive(map==12);
        }

        // A fitted doublet, leather boots, steel sallet and gold-edged mantle.
        void BuildHerald()
        {
            originalScout=figure;
            originalLegs=legs;
            draw.anchor=new Vector2(-2,-2);
            for(int side=-1;side<=1;side+=2)
            {
                var foot=V(.145f*side,.025f,side*.064f);
                draw.Box(foot+V(0,0,.042f),.188f,.133f,.315f,0x38252a);
                draw.Cone(foot,.097f,.35f,0x633824,9,.94f);
                draw.Cone(foot+V(0,.28f,0),.115f,.075f,0x995530,10,.95f);
                draw.Cone(foot+V(0,.35f,0),.101f,.35f,0x25274b,9,1.23f,1,-side*.048f);
            }
            draw.Apply(MakeMesh("Herald boots"));
            heraldLegs=transform.Find("Herald boots");
            draw.Cone(V(0,.52f,0),.314f,.33f,Blue,12,.71f,.76f);
            draw.Cone(V(0,.52f,0),.318f,.053f,Brass,12,.95f,.76f);
            draw.Cone(V(0,.80f,0),.225f,.43f,0x1859d3,12,1.27f,.77f);
            draw.Cone(V(0,.785f,0),.253f,.087f,0x522923,12,.99f,.84f);
            draw.Box(V(0,.79f,.218f),.127f,.081f,.03f,Brass);
            for(int side=-1;side<=1;side+=2)
            {
                draw.Cone(V(side*.37f,.91f,.037f),.098f,.28f,0xffedc6,10,1.27f,1,-side*.091f);
                draw.Cone(V(side*.375f,.73f,.11f),.093f,.226f,0x693824,9,1.13f);
                draw.Cone(V(side*.364f,.68f,.144f),.093f,.113f,0xcb8250,9,.94f);
                draw.Cone(V(side*.298f,1.13f,0),.153f,.135f,0xa4b5c2,10,.6f);
                draw.Cone(V(side*.298f,1.12f,0),.157f,.036f,Brass,10,.94f);
            }
            for(int j=0;j<10;j++)
            {
                Vector3 Cape(int k,float t)
                {
                    float u=k*.2f-1;
                    return V(u*(.25f+t*.19f),1.22f-t*(.78f-.13f*u*u),
                        -.15f-.27f*t+.12f*u*u+.043f*(k%2));
                }
                draw.Quad(Cape(j,0),Cape(j+1,0),Cape(j+1,1),Cape(j,1),
                    Shapes.RGB(j==0||j==9?Brass:j%2==0?0x103ea5:0x1d63d7));
                draw.Quad(Cape(j,.94f),Cape(j+1,.94f),Cape(j+1,1),Cape(j,1),Shapes.RGB(Brass));
            }
            draw.Cone(V(0,1.195f,0),.222f,.116f,0xf5d483,12,.81f);
            draw.Cone(V(0,1.26f,.029f),.148f,.31f,0xf0ac73,12,1.38f);
            draw.Cone(V(0,1.25f,.09f),.117f,.12f,0x713825,9,1.24f,1,.006f);
            for(int j=-1;j<=1;j+=2)
                draw.Box(V(.078f*j,1.407f,.207f),.041f,.043f,.024f,0x291c16);
            draw.Cone(V(0,1.47f,0),.285f,.056f,0x44516c,14,1);
            draw.Cone(V(0,1.51f,0),.246f,.19f,0xd0dfed,14,.52f);
            draw.Cone(V(0,1.698f,0),.131f,.069f,Brass,10,.4f);
            draw.Cone(V(0,1.765f,0),.07f,.18f,Blue,7,.29f,1,-.136f);
            Flag(V(.37f,.44f,.138f),1.86f);
            draw.Apply(MakeMesh("Crownmere herald"));
            herald=transform.Find("Crownmere herald");
            draw.anchor=new Vector2(-1,-1);
        }

        void Spire(Vector3 p,float radius,float height)
        {
            const int stone=0xe0c9a5;
            draw.Cone(p,radius*1.18f,.38f,0x908475,12,.88f);
            draw.Cone(p+V(0,.29f,0),radius,height-.29f,stone,12,.94f);
            Vector3 top=p+Vector3.up*height;
            for(int j=0;j<12;j++)
            {
                Vector3 ray=Quaternion.Euler(0,j*30,0)*Vector3.forward;
                if(j%2==0)
                {
                    var sill=top+ray*radius*.955f-V(0,.95f,0);
                    draw.Cone(sill,.079f,.42f,0x352d33,8,1);
                    draw.Cone(sill,.113f,.07f,0xb39164,8,.94f);
                }
                draw.Box(top+ray*radius,.17f,.22f,.17f,0xffe2b7);
            }
            draw.Cone(top-V(0,.29f,0),radius,.2f,0xa28e73,12,1.16f);
            draw.Cone(top-V(0,.09f,0),radius*1.17f,.13f,stone,12,.98f);
            draw.Cone(top,radius*.86f,.49f,0xb69b77,12,1);
            draw.Cone(top+V(0,.42f,0),radius*1.12f,.086f,Brass,12,.95f);
            for(int tier=0;tier<5;tier++)
            {
                float r=radius*(1.06f-.2f*tier);
                draw.Cone(top+V(0,.48f+tier*radius*.4f,0),r*1.02f,.048f,0x133572,12,.96f);
                draw.Cone(top+V(0,.5f+tier*radius*.4f,0),r,.434f*radius,
                    0x1346b5+tier*0x05100f,12,Mathf.Max(0,1-.25f*radius/r));
            }
            Vector3 tip=top+V(0,.49f+radius*2,0);
            draw.Cone(tip,.122f,.22f,Brass,9,.38f);
            Flag(tip,.91f);
        }

        void CrownKeep(Vector3 p)
        {
            Vector3 P(float x,float y,float z)=>p+V(x,y,z);
            draw.Box(P(0,-.23f,0),4.34f,.57f,3.38f,0x877c72);
            draw.Box(P(0,.31f,0),4.05f,1.39f,3.11f,0xd6bf9d);
            draw.Box(P(0,1.64f,0),4.23f,.21f,3.24f,0xa58c71);
            draw.Box(P(0,1.85f,0),4.33f,.12f,3.34f,0xf4ddba);
            for(int j=-5;j<=5;j++)
            for(int side=-1;side<=1;side+=2)
                draw.Box(P(j*.389f,1.96f,side*1.55f),.23f,.27f,.26f,0xe6cdaa);
            Spire(P(0,1.91f,.27f),.94f,1.86f);
            for(int side=-1;side<=1;side+=2)
            {
                Spire(P(side*1.86f,0,.95f),.63f,2.69f);
                Spire(P(side*1.79f,0,-1.33f),.56f,2.03f);
                draw.Box(P(side*.65f,.16f,-1.73f),.27f,1.61f,.48f,0xe0caaa);
                for(int i=0;i<4;i++)
                    draw.Box(P(side*.65f,.22f+i*.38f,-1.75f),.31f,.065f,.52f,0xb4956e);
            }
            for(int i=0;i<11;i++)
            {
                float x=(i-5)*.093f;
                draw.Box(P(x,.24f,-1.72f),.09f, .77f+Mathf.Sqrt(.25f-x*x),.15f,i%2==0?0x613929:0x754633);
            }
            for(int i=0;i<3;i++)
                draw.Box(P(0,i*.09f,-2.31f+i*.21f),1.41f,.11f,.31f,0xc9b89c);
            draw.Box(P(0,1.57f,-1.84f),1.57f,.16f,.53f,0xf6dfaf);
            for(int e=-1;e<=1;e+=2)
            {
                // Timber hoardings at the side of the gate and foundation shrubs.
                for(int i=0;i<3;i++)
                {
                    draw.Box(P(e*(.96f+i*.21f),.96f,-1.57f),.08f,.46f,.09f,0x584333);
                    var shrub=P(e*(2.13f+.36f*i),.02f,-1.7f+.28f*i);
                    draw.Cone(shrub,.37f,.53f,0x466432,8,.68f);
                    draw.Cone(shrub+V(0,.49f,0),.26f,.31f,0x799335,8,.23f);
                }
                draw.Box(P(e*1.04f,1.47f,-1.61f),.57f,.09f,.2f,0xffdda3);
            }
            // Pennant and gold lozenge over the gate.
            draw.Box(P(0,1.78f,-1.71f),.89f,1.21f,.07f,Brass);
            draw.Box(P(0,1.81f,-1.76f),.76f,1.17f,.05f,Blue);
            draw.Tri(P(-.39f,1.82f,-1.8f),P(.39f,1.82f,-1.8f),P(0,1.51f,-1.8f),Shapes.RGB(Blue));
            draw.Quad(P(0,2.84f,-1.8f),P(.25f,2.39f,-1.8f),P(0,1.94f,-1.8f),P(-.25f,2.39f,-1.8f),Shapes.RGB(0xffcf4a));
        }
    }
}
