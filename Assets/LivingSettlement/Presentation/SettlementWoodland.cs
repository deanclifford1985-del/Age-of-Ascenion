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
        readonly ForestBatch[] woodland=new ForestBatch[Woodland.Types*2*6];
        readonly HashSet<int> workingTrees=new();
        static readonly Matrix4x4 buried=Matrix4x4.Translate(Vector3.down*1000);
        bool fieldBerries;
        int fruitFog=-1;
        readonly List<Vector3> visibleFeet=new();

        void Brush(int kind,Matrix4x4 matrix,bool low,int fade=0)
        {
            var key=kind+Woodland.Types*((low?1:0)+2*fade);
            var batch=woodland[key]??=new ForestBatch {mesh=Woodland.Mesh(kind,low),fade=fade,
                shadow=kind is Woodland.Roots or Woodland.Chip?null:Woodland.Mesh(kind,true)};
            batch.Push(matrix);
        }

        // Sample the same stroke as the rig. Scrubbing, pausing, rebuilding a
        // view or repeating a frame cannot emit or duplicate a gameplay reward.
        void Shavings(PersonView person)
        {
            bool log=person.cutting>=0;
            if(person.stroke<.51f)return;
            float age=(person.stroke-.51f)*(log?.967f:.72f);
            var right=person.body.right;
            var back=-person.body.forward;
            for(int i=0;i<(log?7:4);i++)
            {
                float v=age-i*.004f;
                if(v<0)continue;
                float spin=i*18.41f;
                float drift=(.48f+.65f*Abs(Sin(spin)))*(i%2==0?1:-1);
                float speed=.72f+.74f*Cos(17*i);
                var at=person.contact+right*(v*drift)+back*(v*(.52f+.28f*Sin(3*i)))+
                    Vector3.up*(v*(speed-4.905f*v));
                float shrink=1-SmoothStep(0,1,InverseLerp(.20f,.43f,v));
                if(at.y<.03f||shrink==0)continue;
                float scale=(log?1.15f:.82f)*shrink*(.83f+.26f*Cos(i*23));
                Brush(Woodland.Chip,Matrix4x4.TRS(at,Quaternion.Euler(i*109+v*762,i*43,v*573),Vector3.one*scale),false);
            }
        }

        void RefreshBerries(bool near)
        {
            detailedBerries.Clear();
            foreach(var site in w.sites)
            {
                if(site.k is not ("Stone" or "Gold" or "Deer" or "Fish"))continue;
                int id=w.Site(site);
                if(Village.Node(id)?.complete!=false || Village.Node(id).availableTick>Village.ticks)continue;
                draw.anchor=new Vector2(site.x,site.z);
                BuildSite(site);
            }
            foreach(int id in Village.fruitCells)
            {
                if(Village.Node(id)?.complete!=false || Village.Node(id).availableTick>Village.ticks)continue;
                if(near&&Village.fog[id]==255)
                {
                    detailedBerries.Add(id);
                    continue;
                }
                var site=new Landmark{k="Berries",x=id%w.n,z=id/w.n};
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
                groups[slot.kind][slot.slot/512].matrices[slot.slot%512]=StandingTree(id,slot.original);
            }
            detailedTrees.Clear();
            if(!near)return;

            var inverse=Quaternion.Inverse(cam.transform.rotation);
            bool low=cam.orthographicSize>6;
            float h=cam.orthographicSize,halfWidth=h*cam.aspect;
            Vector3 center=focus+Vector3.up*.48f;
            visibleFeet.Clear();
            workingTrees.Clear();
            foreach(var person in residents.Values)
            {
                if(!person.visible)continue;
                visibleFeet.Add(inverse*(person.body.position-center));
                if(person.cutting>=0)
                {
                    workingTrees.Add(person.cutting);
                    visibleFeet.Add(inverse*(person.contact-center-Vector3.up*.55f));
                }
                if(!low)Shavings(person);
            }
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
                if(Village.fog[id]!=255||!forest.TryGetValue(id,out var info))continue;
                Vector3 where=info.original.GetColumn(3);
                var local=inverse*(where-center);
                if(Abs(local.x)>halfWidth+1.2f||local.y>h+1.7f||local.y<-h-5)continue;
                float scale=Woodland.Size(info.original);
                Quaternion rotation=info.original.rotation;
                bool coarse=low||Abs(local.x)>halfWidth*.84f;
                var frame=Matrix4x4.TRS(where,rotation,Vector3.one*scale);
                if(Village.Felled(id))
                {
                    if(Village.KnownWalkable(id))Brush(Woodland.Stubble,frame,coarse);
                    continue;
                }
                float crownScale=ResourceScale(id);
                if(crownScale<1)frame=frame*Matrix4x4.Scale(Vector3.one*crownScale);
                detailedTrees.Add(id);
                groups[info.kind][info.slot/512].matrices[info.slot%512]=buried;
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
                bool cutting=workingTrees.Contains(id);
                int fade=RoundToInt(4*cut);
                Brush(Woodland.Trunk,frame,coarse,cutting?0:fade);
                Brush(Woodland.Roots,frame,coarse);
                int kind=info.kind==4?Woodland.Maple:info.kind==10?Woodland.Oak:Woodland.Pine;
                Brush(kind,frame,coarse,cutting&&fade<4?5:fade);
            }
            foreach(int id in detailedBerries)
            {
                var local=inverse*(w.Pos(id)-center);
                if(Abs(local.x)>halfWidth+1||Abs(local.y)>h+1.5f)continue;
                var t=Matrix4x4.TRS(w.Pos(id),Quaternion.Euler(0,id*31%360,0),Vector3.one);
                t=t*Matrix4x4.Scale(Vector3.one*(.78f*ResourceScale(id)));
                Brush(Woodland.Berry,t,low); Brush(Woodland.Roots,t,low);
            }
            foreach(var batch in woodland)batch?.Submit(ref settings);
        }
    }
}
