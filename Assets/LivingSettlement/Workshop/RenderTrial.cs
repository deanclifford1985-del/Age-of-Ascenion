#if UNITY_EDITOR || CROWNMERE_ACCEPTANCE
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    // Opt-in player diagnostics. Each sample fences the actual URP target with
    // one pixel of GPU readback. This works in a hidden window with no swap chain.
    internal sealed class RenderTrial : IDisposable
    {
        readonly RenderTexture target;
        readonly Texture2D probe;
        readonly UniversalRenderPipeline.SingleCameraRequest request;
        internal readonly string folder;
        internal static double Clock=>Time.realtimeSinceStartupAsDouble;
        const int MB=1024*1024;

        public RenderTrial(string name,int width=1920,int height=1080)
        {
            string output=Application.isEditor?"Builds/Production":Path.Combine(Application.dataPath,"..");
            folder=Path.GetFullPath(Path.Combine(output,name+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")));
            Directory.CreateDirectory(folder);
            target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32){antiAliasing=1};
            if(!target.Create())throw new InvalidOperationException("Could not create the profile target");
            request=new UniversalRenderPipeline.SingleCameraRequest{destination=target};
            probe=new Texture2D(1,1,TextureFormat.RGB24,false);
            File.WriteAllText(Path.Combine(folder,"Hardware.txt"),
                $"Unity {Application.unityVersion}\n{SystemInfo.operatingSystem}\n{SystemInfo.processorType}\n"+
                $"{SystemInfo.systemMemorySize} MiB RAM\n{SystemInfo.graphicsDeviceName}\n"+
                $"{SystemInfo.graphicsDeviceVersion}\n{SystemInfo.graphicsMemorySize} MiB graphics\n"+
                $"{width} x {height}, 24-bit depth, single sample\nVSync {QualitySettings.vSyncCount}, target {Application.targetFrameRate}\n");
            Debug.Log("TRIAL START "+folder);
        }

        internal void Draw(Camera camera)
        {
            var prior=RenderTexture.active;
            try
            {
                RenderPipeline.SubmitRenderRequest(camera,request);
                RenderTexture.active=target;
                probe.ReadPixels(new Rect(target.width/2,target.height/2,1,1),0,0,false);
            }
            finally{RenderTexture.active=prior;}
        }
        internal void Capture(string name)
        {
            var pix=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            var prior=RenderTexture.active;
            try
            {
                RenderTexture.active=target;
                pix.ReadPixels(new Rect(0,0,pix.width,pix.height),0,0,false);
                var colors=new HashSet<Color32>();
                for(int y=0;y<pix.height;y+=17)
                for(int x=0;x<pix.width;x+=17)
                    colors.Add(pix.GetPixel(x,y));
                if(colors.Count<90) throw new InvalidOperationException("Blank frame "+name);
                File.WriteAllBytes(Path.Combine(folder,name+".png"),pix.EncodeToPNG());
                Debug.Log($"TRIAL FRAME {name} {colors.Count} sampled colors");
            }
            finally
            {
                RenderTexture.active=prior;
                WorkshopLibrary.Drop(pix);
            }
        }
        public void Dispose()
        {
            target.Release();
            WorkshopLibrary.Drop(target);
            WorkshopLibrary.Drop(probe);
        }

        internal static string Row(FormattableString s)=>s.ToString(CultureInfo.InvariantCulture);
        internal static double Pct(double[] values,double fraction)
        {
            var sorted=(double[])values.Clone();
            Array.Sort(sorted);
            return sorted[(int)Math.Ceiling(fraction*values.Length)-1];
        }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        // The Mono player can return zero from Process.WorkingSet64. Query
        // the current process only. Keep Unity's allocator counters separate.
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct MemoryUse
        {
            public uint cb,faults;
            public UIntPtr peak,resident,peakPaged,paged,peakNonPaged,nonPaged,pagefile,peakFile;
        }
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        static extern IntPtr GetCurrentProcess();
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        static extern bool K32GetProcessMemoryInfo(IntPtr process,ref MemoryUse counters,uint size);
#endif
        internal static long Resident()
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            var m=new MemoryUse{cb=(uint)System.Runtime.InteropServices.Marshal.SizeOf<MemoryUse>()};
            if(K32GetProcessMemoryInfo(GetCurrentProcess(),ref m,m.cb))
                return (long)(m.resident.ToUInt64()/MB);
#endif
            using var proc=System.Diagnostics.Process.GetCurrentProcess();
            return proc.WorkingSet64>0?proc.WorkingSet64/MB:-1;
        }
        internal static long Allocated()=>Profiler.GetTotalAllocatedMemoryLong()/MB;
        internal static long Reserved()=>Profiler.GetTotalReservedMemoryLong()/MB;
        internal static IEnumerator Guard(IEnumerator playback,bool quit)
        {
            bool fault=false;
            void OnLog(string line,string trace,LogType kind)
            {
                if(kind is LogType.Error or LogType.Exception or LogType.Assert ||
                    line.Contains("Rendering stopped"))fault=true;
            }
            Application.logMessageReceived+=OnLog;
            try
            {
                while(!fault)
                {
                    bool next;
                    try { next=playback.MoveNext(); }
                    catch(Exception ex)
                    {
                        Debug.LogException(ex);
                        fault=true;
                        break;
                    }
                    if(!next)break;
                    yield return playback.Current;
                }
            }
            finally
            {
                (playback as IDisposable)?.Dispose();
                Application.logMessageReceived-=OnLog;
            }
            if(fault)Debug.LogError("TRIAL FAILED  See preceding player diagnostics");
            else Debug.Log("TRIAL PASS");
            if(quit)Application.Quit(fault?1:0);
        }

        static void Check(bool value,string label)
        {
            if(!value)throw new InvalidOperationException(label);
        }

        static (int seen,int meshes,long triangles,int materials) Count(UnitShowcase gallery)
        {
            int seen=0,drawables=0;
            long triangles=0;
            var materials=new HashSet<Material>();
            foreach(var actor in gallery.actors)
            {
                var at=actor.root.position;
                Vector3 pos=gallery.Lens.WorldToViewportPoint(at+Vector3.up*.94f);
                if(!actor.root.gameObject.activeInHierarchy||pos.z<=0||pos.x<0||pos.x>1||pos.y<0||pos.y>1)continue;
                seen++;
                foreach(var r in actor.root.GetComponentsInChildren<Renderer>())
                {
                    if(!r.enabled||r.name=="Contact"||r.name=="Cast shadow")continue;
                    Mesh mesh=r is SkinnedMeshRenderer skin?skin.sharedMesh:r.GetComponent<MeshFilter>().sharedMesh;
                    drawables++;
                    materials.Add(r.sharedMaterial);
                    for(int j=0;j<mesh.subMeshCount;j++)triangles+=mesh.GetIndexCount(j)/3;
                }
            }
            return (seen,drawables,triangles,materials.Count);
        }

        internal static IEnumerator Profile(UnitShowcase stage,int warmup=60,int samples=180)
        {
            stage.Manual=true;
            stage.labels=false;
            const float aspect=16f/9;
            string[] keys=UnitShowcase.Roster();
            using var trial=new RenderTrial("Workshop");
            var stats=new StringBuilder("units,visible,rankVariants,lod,meshes,triangles,materials,warmup,samples,animatedPerSample,poseP50ms,renderP50ms,frameP50ms,frameP95ms,frameP99ms,wallP50ms,wallP95ms,allocatedMiB,reservedMiB,residentMiB,setupMs\n");
            var data=new StringBuilder("units,frame,animated,poseMs,renderMs,frameMs,intervalMs\n");
            float t=0;
            foreach(int total in new[]{50,100,250,500})
            {
                var begin=Clock;
                stage.roles=new string[total];
                stage.ranks=new int[total];
                var unique=new HashSet<string>();
                for(int i=0;i<total;i++)
                {
                    // Alternate factions and distribute rank I to IV on each pass.
                    int role=(i%2)*18+(i/2)%18;
                    stage.roles[i]=keys[role];
                    stage.ranks[i]=1+(role+i/36)%4;
                    unique.Add(stage.roles[i]+stage.ranks[i]);
                }
                stage.columns=total switch {50=>10,100=>13,250=>20,_=>28};
                stage.allRanks=false;
                stage.preview=(int)ActionPose.Walk;
                stage.forceLod=-1;
                stage.Assemble();
                stage.Lens.enabled=false;
                stage.Lens.aspect=aspect;
                stage.View(aspect,44,1.085f);
                stage.Sample(0);
                double setup=(Clock-begin)*1000;
                yield return null;
                for(int i=0;i<warmup;i++)
                {
                    t+=Mathf.Max(.0001f,Time.unscaledDeltaTime);
                    stage.Animate(t,true);
                    trial.Draw(stage.Lens);
                    yield return null;
                }
                var counts=Count(stage);
                Check(counts.seen==total&&stage.Visible==total,"Crowd not fully in frame");
                Check(unique.Count==Math.Min(total,144),"Unexpected duplicate rank");
                int updated=0;
                double[] pose=new double[samples],render=new double[samples],whole=new double[samples],wall=new double[samples];
                int[] n=new int[samples];
                double last=Clock;
                yield return null;
                for(int i=0;i<samples;i++)
                {
                    double start=Clock;
                    t+=(float)(start-last);
                    wall[i]=1000*(start-last);
                    last=start;
                    stage.Animate(t,true);
                    double after=Clock;
                    trial.Draw(stage.Lens);
                    double end=Clock;
                    pose[i]=(after-start)*1000;
                    render[i]=(end-after)*1000;
                    whole[i]=(end-start)*1000;
                    n[i]=stage.Animated;
                    updated+=n[i];
                    yield return null;
                }
                string result=Row($"{total},{stage.Visible},{unique.Count},{stage.actors[0].Detail},{counts.meshes},{counts.triangles},{counts.materials},{warmup},{samples},{updated/(double)samples:F1},{Pct(pose,.5):F3},{Pct(render,.5):F3},{Pct(whole,.5):F3},{Pct(whole,.95):F3},{Pct(whole,.99):F3},{Pct(wall,.5):F3},{Pct(wall,.95):F3},{Allocated()},{Reserved()},{Resident()},{setup:F1}");
                stats.AppendLine(result);
                Debug.Log("TRIAL CROWD "+result);
                for(int i=0;i<samples;i++)
                    data.AppendLine(Row($"{total},{i},{n[i]},{pose[i]:F4},{render[i]:F4},{whole[i]:F4},{wall[i]:F4}"));
                File.WriteAllText(Path.Combine(trial.folder,"Summary.csv"),stats.ToString());
                File.WriteAllText(Path.Combine(trial.folder,"Frames.csv"),data.ToString());
                trial.Capture("Formation-"+total);
                yield return null;
            }
        }
    }
}
#endif
