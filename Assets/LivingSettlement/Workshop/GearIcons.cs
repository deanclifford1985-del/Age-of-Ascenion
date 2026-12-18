using Ascension.Settlers;
using UnityEngine;
using static Ascension.Workshop.Sculpt;

namespace Ascension.Workshop
{
    internal static class GearIcons
    {
        // Paint the same small sculpt from each tier into a mipmapped badge once.
        internal static Texture2D Draw(Kit kind,int tier)
        {
            var s=new Sculpt();
            int trim=tier switch {1=>0xd6823f,2=>Steel,3=>Ice,4=>Gilt,_=>Honey};
            void Blade(Vector3 basePoint,Vector3 along)
            {
                var side=Vector3.Cross(along,Z).normalized;
                var h=basePoint+along*.26f;
                s.Band(basePoint,h,.052f,Bark);
                s.Band(h-side*.233f,h+side*.233f,.051f,Gold,6);
                s.Leaflet(h,h+along*.84f,side,.126f,trim);
                s.Cord(.022f,Ice,h+Z*.052f,h+along*.646f+Z*.039f);
                s.Oval(h+Z*.074f,.071f,Blue);
                s.Oval(basePoint,.074f,Gold);
            }
            if(kind==Kit.Sword)Blade(V(.51f,-.66f),V(-.91f,1.31f));
            else if(kind==Kit.Bow)
            {
                var a=V(-.325f,-.775f);
                var b=V(.412f,.721f);
                s.Cord(.064f,trim,a,V(.133f,-.612f),V(.48f,-.232f),V(.612f,.215f),b);
                s.Band(a,b,.013f,Linen,5);
                s.Band(V(-.53f,.15f,.078f),V(.619f,-.25f,.078f),.038f,Honey);
                s.Turn(V(.548f,-.218f,.078f),V(.922f,-.356f,.078f),.123f,.003f,Ice);
                for(int j=0;j<3;j++)s.Band(V(-.675f+j*.077f,.238f-j*.024f,.075f),V(-.621f+j*.077f,.221f-j*.024f,.075f),.094f,Blue,6);
            }
            else if(kind==Kit.Armor)
            {
                s.Turn(V(0,-.548f),V(0,.418f),.37f,.56f,trim,10,.75f);
                s.Band(V(0,-.578f),V(0,-.476f),.428f,Gold);
                s.Band(V(0,.41f),V(0,.475f),.326f,Navy);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Bead(V(k*.512f,.28f),V(.302f,.273f,.395f),trim);
                    s.Band(V(.46f*k,.34f,.35f),V(0,-.13f,.536f),.053f,Gilt);
                }
                s.Panel(V(0,.07f,.532f),V(.211f,.211f,.124f),Blue,Q(0,0,45));
            }
            else if(kind==Kit.Helmet)
            {
                s.Bead(V(0,.1f),V(.515f,.566f,.514f),trim);
                s.Band(V(0,-.106f),V(0,.115f),.523f,Ink,11);
                s.Band(V(0,.103f),V(0,.162f),.538f,Gold);
                s.Panel(V(0,-.144f,.483f),V(.107f,.504f,.063f),Gold);
                for(int j=-1;j<=1;j+=2)
                    s.Panel(V(.356f*j,-.307f,.252f),V(.248f,.478f,.234f),trim,Q(0,j*24));
                s.Leaflet(Y*.494f,V(.416f,1.005f,-.257f),X,.214f,Blue);
            }
            else
            {
                s.Band(-Y*.875f,Y*.43f,.048f,Gold);
                s.Bead(Y*.57f,V(.19f,.299f,.2f),Jade);
            }
            return s.Icon(Settlement.ItemName(kind,tier),true);
        }
    }
}
