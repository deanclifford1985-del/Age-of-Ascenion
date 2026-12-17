using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        // One compact field of view per unresolved encounter. Never repopulate
        // it from the live world when reading a previous Scout's report.
        internal const int ViewRadius=8, ViewSide=2*ViewRadius+1;
        internal static int Sample(int x,int z)=>(z+ViewRadius)*ViewSide+x+ViewRadius;

        Decision ObserveEncounter(Person p,int index)
        {
            var site=map.sites[index];
            var c=new Decision{site=index,person=p.Id,kind=site.k,observedTick=ticks,
                observation=new byte[ViewSide*ViewSide],needsView=true};
            for(int dz=-ViewRadius;dz<=ViewRadius;dz++)
            for(int dx=-ViewRadius;dx<=ViewRadius;dx++)
            {
                int x=site.x+dx,z=site.z+dz;
                if((uint)x>=map.n || (uint)z>=map.n)continue;
                int i=map.ID(x,z);
                if(fog[i]==0)continue;
                c.observation[Sample(dx,dz)]=fog[i]==255 && SightLine(p.cell,i)?(byte)255:(byte)139;
            }
            return c;
        }

        // A view from above cannot confer vision beyond the Scout. Trace to
        // near ground level through known terrain, using the same elevation
        // samples as the rendered Crownmere surface. Unknown cover wins.
        bool SightLine(int eye,int target,bool observing=false,float height=1.55f)
        {
            int x=X(eye),z=Z(eye);
            int dx=X(target)-x,dz=Z(target)-z;
            int steps=2*Max(Abs(dx),Abs(dz));
            float start=map.elevation[eye]+height, end=map.elevation[target]+.28f;
            for(int k=1;k<steps;k++)
            {
                float t=(float)k/steps;
                int cell=map.ID((int)Round(x+t*dx),(int)Round(z+t*dz));
                if(cell==eye || cell==target)continue;
                if((!observing && fog[cell]!=255) || map.elevation[cell]>start+t*(end-start))return false;
            }
            return true;
        }

        internal static bool Observed(Decision c,int dx,int dz) =>
            c.observation?.Length==ViewSide*ViewSide && Abs(dx)<=ViewRadius && Abs(dz)<=ViewRadius &&
            c.observation[Sample(dx,dz)]==255;

        public static bool Limited(Decision c)
        {
            for(int z=-3;z<=3;z++)for(int x=-3;x<=3;x++)
                if(!Observed(c,x,z))return true;
            return false;
        }
    }
}
