#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.Profiling;
using Ascension.Settlers;
using Timer=System.Diagnostics.Stopwatch;

namespace Ascension
{
    public partial class Survey
    {
        IEnumerator ProfileKingdoms(string folder,Action<string> photo)
        {
            var end=new WaitForEndOfFrame();
            string csv=Path.Combine(folder,"Performance.csv");
            File.WriteAllText(csv,PopulationTrial.Header+
                ",frames,mean_frame_ms,p95_frame_ms,max_frame_ms,unity_alloc_mib,visible_at_end\n");
            File.WriteAllText(Path.Combine(folder,"Machine.txt"),
                Application.unityVersion+"  "+SystemInfo.operatingSystem+"\n"+SystemInfo.processorType+
                "  "+SystemInfo.processorCount+" logical processors  "+SystemInfo.systemMemorySize+" MiB\n"+
                SystemInfo.graphicsDeviceName+"  "+SystemInfo.graphicsDeviceType+"  "+Screen.width+"x"+Screen.height+"\n");
            Application.targetFrameRate=-1;
            foreach(int n in new[]{50,100,250,500})
            {
                var trial=new PopulationTrial(w,n);
                living.Adopt(trial.game);
                living.SetRate(0);
                trial.Start();
                cam.orthographicSize=32;
                focus=w.Pos(Village.Home)+Vector3.right*17;
                for(int k=0;k<12;k++)yield return end;
                if(residents.Count!=n)throw new InvalidOperationException("Inactive roster at "+n);
                var frames=new double[PopulationTrial.Samples];
                for(int i=0;i<frames.Length;i++)
                {
                    long a=Timer.GetTimestamp();
                    RememberPositions();
                    trial.Sample();
                    yield return end;
                    frames[i]=(Timer.GetTimestamp()-a)*1000.0/Timer.Frequency;
                }
                double allocated=Profiler.GetTotalAllocatedMemoryLong()/1048576.0;
                int visible=residents.Values.Count(v=>v.visible);
                Array.Sort(frames);
                photo("Residents-"+n);
                string slow=trial.SlowParts;
                string line=trial.Finish()+FormattableString.Invariant($",{frames.Length},{frames.Average():F2},{frames[frames.Length*95/100-1]:F2},{frames.Last():F2},{allocated:F2},{visible}");
                File.AppendAllText(csv,line+"\n");
                File.AppendAllText(Path.Combine(folder,"Delays.txt"),n+"   "+(slow==""?"None":slow.Trim())+"\n");
                Debug.Log("M1C PROFILE "+line);
            }
            Debug.Log("M1C PROFILE PASS");
        }
    }
}
#endif
