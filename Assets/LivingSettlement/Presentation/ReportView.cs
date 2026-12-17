using System;
using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ascension
{
    public partial class Survey
    {
        sealed class ReportView
        {
            public Texture2D image;
            public bool photo;
            public string defenders;
        }

        readonly Dictionary<int,ReportView> reportViews=new();
        readonly List<int> retiredViews=new();

        void ClearReportViews()
        {
            foreach(var view in reportViews.Values)if(view.image)Destroy(view.image);
            reportViews.Clear();
        }

        void CollectReportViews()
        {
            if(reportViews.Count==0 && Village.choices.Count==0)return;
            retiredViews.Clear();
            foreach(int id in reportViews.Keys)if(Village.DecisionAt(id-1)==null)retiredViews.Add(id);
            foreach(int id in retiredViews)
            {
                if(reportViews[id].image)Destroy(reportViews[id].image);
                reportViews.Remove(id);
            }

            // Capture *all* sites now, including queued ones. Do not substitute
            // a new live view on a later turn, after load or when the Scout moves.
            foreach(var c in Village.choices)
            {
                if(reportViews.ContainsKey(c.Id))continue;
                var view=new ReportView();
                reportViews.Add(c.Id,view);
                bool fresh=c.needsView && c.observedTick==Village.ticks && !c.deferred;
                c.needsView=false;
                if(fresh)
                {
                    try
                    {
                        var guards=ObservedGuards(c);
                        if(RecentlySeen(c,w.Site(w.sites[c.site])) && SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null)
                            view.image=Photograph(c,guards);
                        view.photo=view.image;
                    }
                    catch(Exception failure)
                    {
                        Debug.LogWarning("Scout view unavailable. Showing the known map. "+failure.Message);
                    }
                }
                if(!view.photo)view.image=KnownArea(c);
                view.defenders=DefenderSummary(c);
            }
        }

        bool RecentlySeen(Decision c,int id)
        {
            var site=w.sites[c.site];
            return Village.fog[id]==255 && Settlement.Observed(c,Village.X(id)-site.x,Village.Z(id)-site.z);
        }

        List<SiteDefender> ObservedGuards(Decision c)
        {
            var result=new List<SiteDefender>();
            var site=w.sites[c.site];
            c.seenSwords=c.seenBows=0;
            foreach(var guard in GetComponentsInChildren<SiteDefender>())
            {
                int id=w.At(guard.transform.position);
                if(!guard.isActiveAndEnabled || !RecentlySeen(c,id) ||
                    Mathf.Abs(Village.X(id)-site.x)>3 || Mathf.Abs(Village.Z(id)-site.z)>3)continue;
                bool visible=false;
                foreach(var r in guard.GetComponentsInChildren<Renderer>())
                    if(r.enabled && !r.forceRenderingOff){visible=true;break;}
                if(!visible)continue;
                if(guard.arm==SiteDefender.Arm.Archer)c.seenBows++;
                else c.seenSwords++;
                result.Add(guard);
            }
            return result;
        }

        static string DefenderSummary(Decision c)
        {
            string swords=c.seenSwords==0?"":c.seenSwords+(c.seenSwords==1?" swordsman":" swordsmen");
            string bows=c.seenBows==0?"":c.seenBows+(c.seenBows==1?" archer":" archers");
            if(swords!="" || bows!="")return "In sight   ·   "+swords+(swords!="" && bows!=""?" and ":"")+bows;
            if(c.kind=="Crypt")return "Guarded entrance   ·   Defenders unknown";
            return Settlement.Limited(c)?"Guard count unknown":"No guards in sight";
        }

        Texture2D KnownArea(Decision c)
        {
            // The terrain minimap contains no actor overlays. Always mask
            // unknown cells, including while using the developer's map tools.
            var site=w.sites[c.site];
            const int side=49,height=37;
            var data=new Color32[side*height];
            for(int j=0;j<height;j++)for(int i=0;i<side;i++)
            {
                int x=site.x+i-side/2,z=site.z+j-height/2;
                int id=w.ID(x,z);
                data[j*side+i]=(uint)x<w.n && (uint)z<w.n && Village.fog[id]!=0?
                    pixels[id]:new Color32(9,23,38,255);
            }
            var tex=new Texture2D(side,height,TextureFormat.RGBA32,false)
                {filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            tex.SetPixels32(data);
            tex.Apply(false,true);
            return tex;
        }

        // Submit only known terrain, observed scenery and visible actor meshes
        // to a private camera. Never toggle gameplay objects, lift main fog,
        // move the player's camera, or draw the normal selection halo.
        Texture2D Photograph(Decision c,List<SiteDefender> guards)
        {
            const int layer=30,width=512,height=384;
            var site=w.sites[c.site];
            var center=w.Pos(w.Site(site));
            var size=SiteSize(c.kind);
            var go=new GameObject("Scout observation "+c.Id);
            var lens=go.AddComponent<Camera>();
            lens.enabled=false;
            lens.orthographic=true;
            lens.allowHDR=false;
            lens.allowMSAA=false;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=cam.backgroundColor;
            lens.cullingMask=1<<layer;
            lens.aspect=(float)width/height;
            lens.nearClipPlane=.1f;
            lens.farClipPlane=65;
            var point=w.Pos(Village.Find(c.person).cell);
            var target=center+Vector3.up*(size.y*.34f)+(point-center)*.14f;
            // For a southward approach, offset the lens so the observer
            // and the archway do not line up in the same column.
            float bearing=Mathf.Abs(point.z-center.z)>Mathf.Abs(point.x-center.x)?38:18;
            go.transform.rotation=Quaternion.Euler(46,point.x>=center.x?-bearing:bearing,0);
            go.transform.position=target-go.transform.forward*32;
            lens.orthographicSize=Mathf.Max(2.85f,size.x*.84f);
            foreach(var guard in guards)
            {
                var local=Quaternion.Inverse(go.transform.rotation)*(guard.transform.position+Vector3.up-target);
                lens.orthographicSize=Mathf.Max(lens.orthographicSize,Mathf.Abs(local.y)+1.12f,
                    (Mathf.Abs(local.x)+.82f)/lens.aspect);
            }

            var prior=RenderTexture.active;
            var baked=new List<Mesh>();
            var mask=new Texture2D(w.n,w.n,TextureFormat.RGBA32,false,true)
                {filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            var terrain=new Material(mat);
            RenderTexture buffer=null;
            Texture2D photo=null;
            try
            {
                var sight=new Color32[Village.fog.Length];
                for(int i=0;i<sight.Length;i++)
                    if(RecentlySeen(c,i))sight[i]=new Color32(255,0,displayed[i].b,255);
                mask.SetPixels32(sight);
                mask.Apply(false,true);
                terrain.SetTexture("_FogMap",mask);
                terrain.SetFloat("_SoilToggle",0);
                terrain.SetVector("_Scout",new Vector4(point.x,point.z,1,0));
                var rp=new RenderParams(terrain){camera=lens,layer=layer,receiveShadows=false,
                    shadowCastingMode=ShadowCastingMode.Off,lightProbeUsage=LightProbeUsage.Off};
                void Draw(Mesh mesh,Matrix4x4 matrix)
                {
                    if(mesh && mesh.vertexCount>0)Graphics.RenderMesh(rp,mesh,0,matrix);
                }
                foreach(var patch in ground)Draw(patch,Matrix4x4.identity);
                Draw(sitesMesh,Matrix4x4.identity);
                Draw(campBatch,Matrix4x4.identity);
                for(int kind=0;kind<models.Length;kind++)
                for(int j=0;j<counts[kind];j++)
                {
                    var matrix=groups[kind][j/512].matrices[j%512];
                    Vector3 position=matrix.GetColumn(3);
                    if(position.y< -2 || !RecentlySeen(c,w.At(position)))continue;
                    Draw(models[kind],matrix);
                }
                foreach(int id in detailedTrees)
                {
                    if(!RecentlySeen(c,id) || Village.Felled(id))continue;
                    var tree=forest[id];
                    Draw(models[tree.kind],StandingTree(id,tree.original));
                }

                // Use the actual dressed mesh at this tick. Bakers write only
                // to temporary meshes, including for off-screen observers.
                void Actor(Transform root,float worldScale)
                {
                    var resize=Matrix4x4.Translate(root.position)*
                        Matrix4x4.Scale(Vector3.one/worldScale)*Matrix4x4.Translate(-root.position);
                    foreach(var renderer in root.GetComponentsInChildren<Renderer>())
                    {
                        if(!renderer.enabled || renderer.forceRenderingOff)continue;
                        Mesh mesh=null;
                        if(renderer is SkinnedMeshRenderer skin && skin.sharedMesh)
                        {
                            mesh=new Mesh();
                            baked.Add(mesh);
                            skin.BakeMesh(mesh);
                        }
                        else if(renderer.TryGetComponent(out MeshFilter mf))mesh=mf.sharedMesh;
                        if(!mesh)continue;
                        var materials=renderer.sharedMaterials;
                        var matrix=resize*renderer.localToWorldMatrix;
                        for(int i=0;i<Mathf.Min(mesh.subMeshCount,materials.Length);i++)
                        {
                            if(!materials[i])continue;
                            rp.material=materials[i];
                            Graphics.RenderMesh(rp,mesh,i,matrix);
                        }
                    }
                }
                foreach(var person in Village.people)
                    if(!person.bio.dead && RecentlySeen(c,person.cell) && residents.TryGetValue(person.Id,out var actor))
                        Actor(actor.body,actor.body.localScale.x);
                foreach(var guard in guards)Actor(guard.transform,1);
                buffer=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
                var request=new UniversalRenderPipeline.SingleCameraRequest{destination=buffer};
                if(!RenderPipeline.SupportsRenderRequest(lens,request))return null;
                RenderPipeline.SubmitRenderRequest(lens,request);
                RenderTexture.active=buffer;
                photo=new Texture2D(width,height,TextureFormat.RGB24,false){wrapMode=TextureWrapMode.Clamp};
                photo.ReadPixels(new Rect(0,0,width,height),0,0,false);
                var colors=new HashSet<Color32>();
                for(int y=16;y<height;y+=16)for(int x=16;x<width;x+=16)colors.Add(photo.GetPixel(x,y));
                if(colors.Count<16)return null;
                photo.Apply(false,true);
                var result=photo;
                photo=null;
                return result;
            }
            finally
            {
                RenderTexture.active=prior;
                if(buffer)RenderTexture.ReleaseTemporary(buffer);
                if(photo)Destroy(photo);
                foreach(var mesh in baked)Destroy(mesh);
                Destroy(terrain);
                Destroy(mask);
                Destroy(go);
            }
        }
    }
}
