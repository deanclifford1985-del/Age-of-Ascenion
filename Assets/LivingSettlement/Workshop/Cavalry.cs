using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
        // Four matching greaves share one mesh. Their long axis follows the
        // individual lower leg and the toe is free to turn during recovery.
        static void LegGuard(Sculpt s,Costume c)
        {
            float r=c.role=="Elder Centaur"?.046f:.032f;
            int enamel=c.grove?Violet:Blue;
            int rim=c.rank>=3?Gold:Bronze;
            float h=c.rank==2?.044f:.084f;
            s.Turn(O,Y*h,r*.98f,r,enamel,10);
            s.Band(O,.012f*Y,r*1.09f,rim);
            s.Band(Y*(h-.011f),Y*h,r*1.09f,rim);
            if(c.rank<3)return;
            var top=V(0,h+.026f,r*1.12f);
            s.Leaflet(V(0,-.012f,r*1.09f),top,X,r*.95f,c.rank==4?Gold:Ice,.32f);
            s.Leaflet(V(0,.015f,r*1.31f),top+Z*.002f,X,r*.54f,c.rank==4?Gilt:Gold,.28f);
            if(c.rank==4)
            {
                var setting=top-Y*.028f;
                s.Bead(setting,V(.014f,.017f,.013f),Gold,8,4);
                s.Oval(setting+Z*.011f,.009f,c.grove?Jade:Blue);
                for(int d=-1;d<=1;d+=2)
                    s.Leaflet(V(d*r,.028f,0),V(d*r*1.2f,h+.038f,-.026f),Z,.015f,Gold,.46f);
            }
        }

        static void Trapper(Sculpt s,Costume c)
        {
            bool paladin=c.role=="Royal Paladin";
            bool regent=c.rank==4;
            int cloth=c.rank==2?Blue:Navy;
            int trim=c.rank==2?Ice:Gold;
            float half=paladin?.175f:.155f;
            for(int sign=-1;sign<=1;sign+=2)
            {
                // Draped quarters hang behind the rider's heels. Scalloped
                // lappets are short enough to leave both hocks visible.
                Vector3 Panel(float u,float v)
                {
                    float lift=.035f*Abs(u)+.015f*Sin(PI*3*u);
                    float depth=-.219f+.129f*u-.038f*v;
                    float y=.075f-(.232f-lift+(regent?.05f:0))*v;
                    return V(sign*(half+.011f+.01f*Sin(PI*v)+.021f*v-.019f*u*u),y,depth);
                }
                int n=s.low?6:16;
                for(int k=0;k<n;k++)
                {
                    float a=k*2f/n-1,b=(k+1)*2f/n-1;
                    for(int j=0;j<4;j++)
                    {
                        float t=j*.25f;
                        int begin=s.Count;
                        s.Flat(Panel(a,t),Panel(a,t+.25f),Panel(b,t+.25f),Panel(b,t),cloth,.92f);
                        if(sign>0)s.Reverse(begin);
                    }
                    s.Cord(regent?.011f:.007f,trim,Panel(a,1),Panel(b,1));
                    if(c.rank>=3&&!s.low)s.Cord(.003f,Gilt,Panel(a,.91f),Panel(b,.91f));
                }
                for(int edge=-1;edge<=1;edge+=2)
                    s.Cord(.007f,trim,Panel(edge,0),Panel(edge,.4f),Panel(edge,.7f),Panel(edge,1));
                var center=Panel(0,.48f)+sign*X*.013f;
                if(!s.low)
                {
                    if(!paladin)Crest(s,center,Q(0,sign*90),.115f,false);
                    else
                    {
                        s.Bead(center,V(.009f,.038f,.038f),Gold);
                        for(int j=0;j<12;j++)
                        {
                            var axis=Q(30*j)*Y;
                            s.Leaflet(center+axis*.025f,center+axis*(j%2==0?.081f:.062f),
                                Vector3.Cross(X,axis),.011f,j%2==0?Gold:Gilt);
                        }
                    }
                }
            }

            // A narrow collar follows the existing barding at the breast.
            Vector3 Chest(float t,float a)=>V(.143f*t,-.015f-a*(.088f-.033f*Abs(t)),
                .33f-.057f*t*t+.023f*a);
            for(int k=0;k<12;k++)
            {
                float a=k/6f-1,b=(k+1)/6f-1;
                s.Flat(Chest(a,0),Chest(a,1),Chest(b,1),Chest(b,0),cloth);
                s.Cord(.005f,trim,Chest(a,1),Chest(b,1));
                if(c.rank>=3)s.Cord(.004f,Gold,Chest(a,.07f),Chest(b,.07f));
            }
            s.Bead(Chest(0,.47f),V(.031f,.033f,.012f),trim,8,4,Q(0,0,45));
            s.Bead(Chest(0,.47f)+Z*.012f,V(.016f,.019f,.009f),paladin?Gilt:Blue);
        }
    }

    public sealed partial class Performer
    {
        Transform trapper;
        Transform[] guards;
        static readonly int[] Ankles={11,19,23,27};
        void CavalryKit()
        {
            trapper=null;
            guards=null;
            if(!(Centaur||Mounted) || outfit.rank<2)return;
            if(Mounted)trapper=Add(Part.Trapper);
            if(Detail==2 || outfit.rank==2 && !Centaur)return;
            guards=new Transform[4];
            for(int i=0;i<guards.Length;i++)guards[i]=Add(Part.LegGuard);
        }

        void FitCavalry()
        {
            if(trapper)trapper.SetLocalPositionAndRotation(joints[0].localPosition,joints[0].localRotation);
            if(guards==null)return;
            for(int i=0;i<guards.Length;i++)
            {
                int lower=Ankles[i];
                var foot=root.InverseTransformPoint(joints[lower].position);
                var axis=root.InverseTransformPoint(joints[lower-1].position)-foot;
                guards[i].SetLocalPositionAndRotation(foot+.10f*axis,Quaternion.FromToRotation(Y,axis));
            }
        }
    }
}
