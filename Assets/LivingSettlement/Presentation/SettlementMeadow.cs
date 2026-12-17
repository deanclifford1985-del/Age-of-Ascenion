using UnityEngine;
using UnityEngine.Rendering;
using Ascension.Workshop;
using static UnityEngine.Mathf;

namespace Ascension
{
    public partial class Survey
    {
        readonly ForestBatch[] grasses=new ForestBatch[4];
        bool yardDirty=true;
        int knownStores=-1,paidPlots=-1;

        void PaintClearing(bool changed)
        {
            int paid=0;
            foreach(int id in Village.projects)
                if(!Village.jobs[id].cancelled&&Village.jobs[id].paid>0)paid++;
            yardDirty|=changed||knownStores!=Village.stores.Count||paidPlots!=paid;
            if(soil||cam.orthographicSize>=27)return;
            var tint=Meadow.Surface(fog,land);
            if(yardDirty)
            {
                Meadow.Prepare(Village);
                yardDirty=false;
                knownStores=Village.stores.Count;
                paidPlots=paid;
            }
            var settings=new RenderParams(tint)
            {
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false,
                lightProbeUsage=LightProbeUsage.Off,camera=cam
            };
            foreach(var mesh in ground)Graphics.RenderMesh(settings,mesh,0,Matrix4x4.identity);

            float height=cam.orthographicSize;
            if(height>=15)return;
            float halfWidth=height*cam.aspect;
            var inverse=Quaternion.Inverse(cam.transform.rotation);
            int r=CeilToInt(halfWidth+height*2+6);
            int n=w.n;
            for(int z=Max(1,(int)focus.z-r);z<=Min(n-2,(int)focus.z+r);z++)
            for(int x=Max(1,(int)focus.x-r);x<=Min(n-2,(int)focus.x+r);x++)
            {
                int id=w.ID(x,z);
                uint h=unchecked((uint)id*0x9e3779b9u);
                h=unchecked((h^(h>>16))*0x7feb352du);
                if(h%8>2||w.tiles[id]!=0||Village.fog[id]!=255||Meadow.Worn(x,z))continue;
                if(Village.fog[id-1]!=255||Village.fog[id+1]!=255||Village.fog[id-n]!=255||Village.fog[id+n]!=255)continue;
                var p=w.Pos(id);
                Vector3 local=inverse*(p-focus);
                if(Abs(local.x)>halfWidth+.8f||Abs(local.y)>height+1.9f)continue;
                float size=.44f+.76f*((h>>8)%256)/255f;
                int kind=(int)((h>>16)%11);
                kind=kind<5?0:kind<9?1:kind-7;
                var batch=grasses[kind]??=new ForestBatch{mesh=Meadow.Tuft(kind)};
                p+=new Vector3(((h>>9)%16-7.5f)*.027f,-.003f,((h>>24)%16-7.5f)*.027f);
                batch.Push(Matrix4x4.TRS(p,Quaternion.Euler(0,h%360,0),Vector3.one*size));
            }
            foreach(var batch in grasses)batch?.Submit(ref settings);
        }
    }
}
