using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Ascension.Workshop;
using static UnityEngine.Mathf;

namespace Ascension
{
    public partial class Survey
    {
        // These are alternative meshes for the same terrain slots. The simulation's
        // depleted bit and exact fog texel always win over a camera detail change.
        sealed class ForestBatch
        {
            internal Matrix4x4[] transforms=new Matrix4x4[384];
            internal int count, fade;
            internal Mesh mesh,shadow;
            internal void Push(Matrix4x4 instance)
            {
                if(count==transforms.Length)System.Array.Resize(ref transforms,count*2);
                transforms[count++]=instance;
            }
            internal void Submit(ref RenderParams settings)
            {
                if(count==0)return;
                settings.material=Woodland.Screen(fade);
                for(int offset=0;offset<count;offset+=500)
                {
                    int n=Min(500,count-offset);
                    if(SystemInfo.supportsInstancing) Graphics.RenderMeshInstanced(settings,mesh,0,transforms,n,offset);
                    else for(int i=offset;i<offset+n;i++)Graphics.RenderMesh(settings,mesh,0,transforms[i]);
                }
                if(shadow&&Sunlight.Ink)
                {
                    settings.material=Sunlight.Ink;
                    for(int offset=0;offset<count;offset+=500)
                    {
                        int n=Min(500,count-offset);
                        if(SystemInfo.supportsInstancing)Graphics.RenderMeshInstanced(settings,shadow,0,transforms,n,offset);
                        else for(int i=offset;i<offset+n;i++)Graphics.RenderMesh(settings,shadow,0,transforms[i]);
                    }
                }
                count=0;
            }
        }

        readonly HashSet<int> detailedTrees=new();
        readonly HashSet<int> detailedBerries=new();
        readonly ForestBatch[] woodland=new ForestBatch[60];
        static readonly Matrix4x4 buried=Matrix4x4.Translate(Vector3.down*1000);
        bool fieldBerries;
        int fruitFog=-1;
        readonly List<Vector3> visibleFeet=new();

        void Brush(int kind,Matrix4x4 matrix,bool low,int fade=0)
        {
            var key=kind+(low?6:0)+12*fade;
            var batch=woodland[key]??=new ForestBatch {mesh=Woodland.Mesh(kind,low),fade=fade,
                shadow=kind==Woodland.Roots?null:Woodland.Mesh(kind,true)};
            batch.Push(matrix);
        }

        void RefreshBerries(bool near)
        {
            detailedBerries.Clear();
            foreach(var site in w.sites)
            {
                if(site.k!="Berries")continue;
                int id=w.Site(site);
                if(Village.Node(id)?.complete==true)continue;
                if(near&&Village.fog[id]==255)
                {
                    detailedBerries.Add(id);
                    continue;
                }
                draw.anchor=new Vector2(site.x,site.z);
                BuildSite(site);
            }
            draw.anchor=new Vector2(-1,-1);
            draw.Apply(campBatch);
            fieldBerries=near;
            fruitFog=Village.fogRevision;
        }

        void NearWoodland(bool changed)
        {
            bool near=cam.orthographicSize<14;
            if(changed||fieldBerries!=near||near&&fruitFog!=Village.fogRevision)RefreshBerries(near);
            foreach(int id in detailedTrees)
            {
                var slot=forest[id];
                groups[slot.kind][slot.slot/512].matrices[slot.slot%512]=Village.Felled(id)?buried:slot.original;
            }
            detailedTrees.Clear();
            if(!near)return;

            var inverse=Quaternion.Inverse(cam.transform.rotation);
            bool low=cam.orthographicSize>6;
            float h=cam.orthographicSize,halfWidth=h*cam.aspect;
            Vector3 center=focus+Vector3.up*.48f;
            visibleFeet.Clear();
            foreach(var person in residents.Values)
                if(person.visible)visibleFeet.Add(inverse*(person.body.position-center));
            var settings=new RenderParams(WorkshopLibrary.Accessories(false))
            {
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false,
                lightProbeUsage=LightProbeUsage.Off, camera=cam
            };
            int r=CeilToInt(halfWidth+1.8f*h+8);
            for(int z=Max(0,(int)focus.z-r);z<=Min(w.n-1,(int)focus.z+r);z++)
            for(int x=Max(0,(int)focus.x-r);x<=Min(w.n-1,(int)focus.x+r);x++)
            {
                int id=w.ID(x,z);
                if(Village.fog[id]!=255||Village.Felled(id)||!forest.TryGetValue(id,out var info))continue;
                Vector3 where=info.original.GetColumn(3);
                var local=inverse*(where-center);
                if(Abs(local.x)>halfWidth+1.2f||local.y>h+1.7f||local.y<-h-5)continue;
                detailedTrees.Add(id);
                groups[info.kind][info.slot/512].matrices[info.slot%512]=buried;
                float scale=Clamp(info.original.GetColumn(0).magnitude,.87f,1.17f);
                Quaternion rotation=info.original.rotation;
                bool coarse=low||Abs(local.x)>halfWidth*.84f;
                // The original scout depth offset put a whole worker above foreground
                // foliage. Open only a small sightline to their feet at close range.
                float cut=0;
                foreach(var foot in visibleFeet)
                {
                    if(local.z-foot.z>1.15f)continue;
                    float dx=Abs(local.x-foot.x);
                    if(dx>1.48f)continue;
                    float diff=foot.y-local.y;
                    float amount=(1-SmoothStep(0,1,InverseLerp(.38f,1.48f,dx)))*
                        SmoothStep(0,1,InverseLerp(-.52f,.22f,diff))*
                        (1-SmoothStep(0,1,InverseLerp(2.45f,4.17f,diff)));
                    cut=Max(cut,amount);
                }
                var extent=Vector3.one*scale;
                bool cutting=Village.Node(id)?.owner>0;
                int fade=RoundToInt(4*cut);
                var frame=Matrix4x4.TRS(where,rotation,extent);
                Brush(Woodland.Trunk,frame,coarse,cutting?0:fade);
                Brush(Woodland.Roots,frame,coarse);
                int kind=info.kind==4?Woodland.Maple:info.kind==10?Woodland.Oak:Woodland.Pine;
                Brush(kind,frame,coarse,fade);
            }
            foreach(int id in detailedBerries)
            {
                var local=inverse*(w.Pos(id)-center);
                if(Abs(local.x)>halfWidth+1||Abs(local.y)>h+1.5f)continue;
                var t=Matrix4x4.TRS(w.Pos(id),Quaternion.Euler(0,id*31%360,0),Vector3.one);
                Brush(Woodland.Berry,t,low); Brush(Woodland.Roots,t,low);
            }
            foreach(var batch in woodland)batch?.Submit(ref settings);
        }
    }
}
